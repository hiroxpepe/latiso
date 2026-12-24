// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Latiso.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the cut class.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Cut {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        int _x, _y;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Cut(int x, int y) {
            _x = x; _y = y;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public int X { get => _x; }
        public int Y { get => _y; }
        public int CountX { get => _x + 1; }
        public int CountY { get => _y + 1; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Cut NewCutBySlice(int slice_count_x, int slice_count_y) {
            return new(x: slice_count_x, y: slice_count_y);
        }

        public static Cut NewCutBySlice(int slice_count) {
            return NewCutBySlice(slice_count_x: slice_count, slice_count_y: slice_count);
        }

        public static Cut NewCutByPiece(int piece_count_x, int piece_count_y) {
            return new(x: piece_count_x - 1, y: piece_count_y - 1);
        }

        public static Cut NewCutByPiece(int piece_count) {
            return NewCutByPiece(piece_count_x: piece_count, piece_count_y: piece_count);
        }

        public static Cut NewCutDefault() {
            return new(x: 2, y: 2); // Represents 3 pieces * 3 pieces.
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        int getCountX() { return CountX; } // for UnitTest

        int getCountY() { return CountY; } // for UnitTest
    }
}
