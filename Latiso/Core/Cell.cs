// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Latiso.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the cell class.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Cell {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int LEFT_TOP = 0;
        const int RIGHT_TOP = 1;
        const int LEFT_BOTTOM = 3;
        const int RIGHT_BOTTOM = 2;
        const int END_POINT = 4;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        Point[] _points;
        int _column, _row;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Cell(int column, int row, Point origin) {
            _points = new Point[5];
            _column = column; _row = row; _points[LEFT_TOP] = _points[END_POINT] = origin;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public Point LeftTopPoint { get => _points[LEFT_TOP]; }
        public Point RightTopPoint { set => _points[RIGHT_TOP] = value; }
        public Point LeftBottomPoint { set => _points[LEFT_BOTTOM] = value; }
        public Point RightBottomPoint { set => _points[RIGHT_BOTTOM] = value; }
        public Point[] AllPoint { get => _points; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Cell NewCell(int column, int row, Point left_top_point) {
            return new(column, row, left_top_point);
        }
    }
}
