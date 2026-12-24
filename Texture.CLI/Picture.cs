// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the GPL v2.0 license. See LICENSE text in the project root for license information.

using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace Texture.CLI {
    /// <summary>
    /// Represents a picture in memory, and writes it as PNG with no other library.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Picture {

        const int BYTES = 3;

        public Picture(int width, int height) {
            Width = width; Height = height; Pixels = new byte[width * height * BYTES];
        }

        public int Width { get; }

        public int Height { get; }

        /// <summary>
        /// Red, green and blue of each dot, row by row.
        /// </summary>
        public byte[] Pixels { get; }

        public (byte, byte, byte) At(int x, int y) {
            int at = (y * Width + x) * BYTES;
            return (Pixels[at], Pixels[at + 1], Pixels[at + 2]);
        }

        public byte[] ToPng() {
            using MemoryStream png = new();
            png.Write(buffer: new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            byte[] header = new byte[13];
            put(target: header, at: 0, value: (uint) Width);
            put(target: header, at: 4, value: (uint) Height);
            header[8] = 8; header[9] = 2; // 8 bits, red green blue.
            write_chunk(png: png, kind: "IHDR", data: header);
            write_chunk(png: png, kind: "IDAT", data: pack());
            write_chunk(png: png, kind: "IEND", data: Array.Empty<byte>());
            return png.ToArray();
        }

        byte[] pack() {
            using MemoryStream packed = new();
            using (ZLibStream stream = new(stream: packed, compressionLevel: CompressionLevel.Optimal, leaveOpen: true)) {
                for (int y = 0; y < Height; y++) {
                    stream.WriteByte(value: 0); // No filter.
                    stream.Write(buffer: Pixels, offset: y * Width * BYTES, count: Width * BYTES);
                }
            }
            return packed.ToArray();
        }

        static void write_chunk(Stream png, string kind, byte[] data) {
            byte[] body = new byte[4 + data.Length];
            Encoding.ASCII.GetBytes(s: kind).CopyTo(array: body, index: 0);
            data.CopyTo(array: body, index: 4);
            byte[] number = new byte[4];
            put(target: number, at: 0, value: (uint) data.Length); png.Write(buffer: number);
            png.Write(buffer: body);
            put(target: number, at: 0, value: crc(data: body)); png.Write(buffer: number);
        }

        static void put(byte[] target, int at, uint value) {
            for (int i = 0; i < 4; i++) { target[at + i] = (byte) (value >> (24 - i * 8)); }
        }

        static uint crc(byte[] data) {
            uint value = 0xFFFFFFFF;
            foreach (byte one in data) {
                value ^= one;
                for (int i = 0; i < 8; i++) { value = (value & 1) == 1 ? (value >> 1) ^ 0xEDB88320 : value >> 1; }
            }
            return value ^ 0xFFFFFFFF;
        }
    }
}
