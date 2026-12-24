// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

using NUnit.Framework;

namespace Latiso.CLI {
    /// <summary>
    /// Tests of the pictures the CLI makes.
    /// </summary>
    [TestFixture]
    public class PictureMakerTests {

        static Recipe plain(int seed = 1, int swing = 0, bool tile = false, int pieces_x = 8, int pieces_y = 8) {
            return new Recipe {
                name = "plain", width = 128, height = 128, seed = seed, tile = tile,
                layers = new() {
                    new LayerRecipe {
                        pieces_x = pieces_x, pieces_y = pieces_y, crop = 1d,
                        primary = "Red", secondary = "Blue", swing = swing
                    }
                }
            };
        }

        static HashSet<(byte, byte, byte)> colors(Picture picture) {
            HashSet<(byte, byte, byte)> result = new();
            for (int y = 0; y < picture.Height; y++) {
                for (int x = 0; x < picture.Width; x++) { result.Add(item: picture.At(x: x, y: y)); }
            }
            return result;
        }

        [Test]
        public void Paint_NoSwing_GivesFlatCheckOfTwoColors() {
            Picture picture = PictureMaker.Paint(recipe: plain());
            Assert.That(actual: colors(picture: picture).Count, expression: Is.EqualTo(expected: 2));
            for (int y = 0; y < 128; y++) {
                for (int x = 0; x < 128; x++) {
                    bool is_primary = (x / 16 + y / 16) % 2 == 0;
                    (byte, byte, byte) expected = is_primary ? ((byte) 255, (byte) 51, (byte) 68) : ((byte) 51, (byte) 51, (byte) 255);
                    Assert.That(actual: picture.At(x: x, y: y), expression: Is.EqualTo(expected: expected), message: $"{x},{y}");
                }
            }
        }

        [Test]
        public void Paint_PiecesNotTheSame_GivesLongPieces() {
            Picture picture = PictureMaker.Paint(recipe: plain(pieces_x: 8, pieces_y: 2));
            Assert.That(actual: picture.At(x: 2, y: 2), expression: Is.EqualTo(expected: picture.At(x: 2, y: 60)));
            Assert.That(actual: picture.At(x: 2, y: 2), expression: Is.Not.EqualTo(expected: picture.At(x: 2, y: 66)));
            Assert.That(actual: picture.At(x: 2, y: 2), expression: Is.Not.EqualTo(expected: picture.At(x: 18, y: 2)));
        }

        [Test]
        public void Paint_SameSeed_GivesSamePicture() {
            Assert.That(
                actual: PictureMaker.Paint(recipe: plain(seed: 7, swing: 6)).Dots,
                expression: Is.EqualTo(expected: PictureMaker.Paint(recipe: plain(seed: 7, swing: 6)).Dots)
            );
        }

        [Test]
        public void Paint_OtherSeed_GivesOtherPicture() {
            Assert.That(
                actual: PictureMaker.Paint(recipe: plain(seed: 7, swing: 6)).Dots,
                expression: Is.Not.EqualTo(expected: PictureMaker.Paint(recipe: plain(seed: 8, swing: 6)).Dots)
            );
        }

        [Test]
        public void Paint_Swing_LeavesNoHole() {
            Assert.That(actual: colors(picture: PictureMaker.Paint(recipe: plain(seed: 3, swing: 6))).Count, expression: Is.EqualTo(expected: 2));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Paint_Tile_EdgesGoTogether(int seed) {
            Picture picture = PictureMaker.Paint(recipe: plain(seed: seed, swing: 6, tile: true));
            // The check goes on over the edge, so the color on the other side is always the other one.
            for (int i = 0; i < 128; i++) {
                Assert.That(actual: picture.At(x: 0, y: i), expression: Is.Not.EqualTo(expected: picture.At(x: 127, y: i)), message: $"row {i}");
                Assert.That(actual: picture.At(x: i, y: 0), expression: Is.Not.EqualTo(expected: picture.At(x: i, y: 127)), message: $"column {i}");
            }
        }

        [Test]
        public void Paint_SecondLayer_IsMixedByAlpha() {
            Recipe recipe = plain();
            recipe.layers.Add(item: new LayerRecipe { pieces_x = 2, pieces_y = 2, crop = 1d, primary = "White", secondary = "White", alpha = 0.5f });
            (byte r, byte g, byte b) = PictureMaker.Paint(recipe: recipe).At(x: 2, y: 2);
            Assert.That(actual: (int) r, expression: Is.EqualTo(expected: 255));
            Assert.That(actual: (int) g, expression: Is.EqualTo(expected: 153).Within(amount: 1));
            Assert.That(actual: (int) b, expression: Is.EqualTo(expected: 162).Within(amount: 1));
        }

        [Test]
        public void Paint_Accent_GivesThirdColor() {
            Recipe recipe = plain(seed: 4);
            recipe.layers[0].accent = "Yellow";
            Assert.That(actual: colors(picture: PictureMaker.Paint(recipe: recipe)), expression: Does.Contain(expected: ((byte) 255, (byte) 255, (byte) 51)));
        }

        [Test]
        public void Paint_Adjust_MakesItDark() {
            Recipe recipe = plain();
            recipe.adjust_value = -0.5f;
            Assert.That(actual: (int) PictureMaker.Paint(recipe: recipe).At(x: 2, y: 2).Item1, expression: Is.EqualTo(expected: 128).Within(amount: 1));
        }

        [Test]
        public void Paint_Line_DrawsBlackBetweenThePieces() {
            Recipe recipe = plain();
            recipe.line = true;
            Picture picture = PictureMaker.Paint(recipe: recipe);
            Assert.That(actual: picture.At(x: 16, y: 8), expression: Is.EqualTo(expected: ((byte) 0, (byte) 0, (byte) 0)));
            Assert.That(actual: picture.At(x: 8, y: 8), expression: Is.Not.EqualTo(expected: ((byte) 0, (byte) 0, (byte) 0)));
        }

        [Test]
        public void Paint_Expand_ChangesOneWayOnly() {
            Recipe recipe = plain(seed: 9);
            recipe.expand = true; recipe.range_value = -0.3f;
            Picture picture = PictureMaker.Paint(recipe: recipe);
            Assert.That(actual: colors(picture: picture).Count, expression: Is.GreaterThan(expected: 2));
            Assert.That(actual: colors(picture: picture).All(predicate: x => Math.Max(x.Item1, x.Item3) >= 178), expression: Is.True);
        }

        [Test]
        public void ToPng_ReadBack_GivesSamePixels() {
            Picture picture = PictureMaker.Paint(recipe: plain(seed: 5, swing: 6));
            byte[] picture_data = picture.ToPNG();
            Assert.That(actual: picture_data.Take(count: 8), expression: Is.EqualTo(expected: new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }));
            int at = 8; byte[] packed = Array.Empty<byte>();
            while (at < picture_data.Length) {
                int length = (picture_data[at] << 24) | (picture_data[at + 1] << 16) | (picture_data[at + 2] << 8) | picture_data[at + 3];
                string kind = System.Text.Encoding.ASCII.GetString(bytes: picture_data, index: at + 4, count: 4);
                if (kind == "IDAT") { packed = picture_data.Skip(count: at + 8).Take(count: length).ToArray(); }
                at += length + 12;
            }
            using ZLibStream stream = new(stream: new MemoryStream(buffer: packed), mode: CompressionMode.Decompress);
            using MemoryStream raw = new(); stream.CopyTo(destination: raw);
            byte[] rows = raw.ToArray(); List<byte> pixels = new();
            for (int y = 0; y < 128; y++) { pixels.AddRange(collection: rows.Skip(count: y * (128 * 3 + 1) + 1).Take(count: 128 * 3)); }
            Assert.That(actual: pixels.ToArray(), expression: Is.EqualTo(expected: picture.Dots));
        }
    }
}
