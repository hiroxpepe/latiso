// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using static Latiso.Core.Cell;
using static Latiso.Core.Height;
using static Latiso.Core.Width;

namespace Latiso.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the face class.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Face {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        Edge _width, _height;
        Cut _cut;
        List<Point> _point_list;
        List<Cell> _cell_list;
        double _crop;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Face(int width, int height, Cut cut, double crop = 1d) {
            // Validates crop parameter.
            if (crop < 0d || crop > 1d) {
                throw new ArgumentOutOfRangeException(
                    message:"Crop parameter must be between 0 and 1 inclusive.", paramName: nameof(crop)
                );
            }
            // Scales along the value of the crop parameter.
            if (crop is not 1d) {
                double scale = 1 / crop;
                width = (int) (width * scale);
                height = (int) (height * scale);
            }
            _width = NewWidth(length: width);
            _height = NewHeight(length: height);
            _cut = cut;
            _point_list = new();
            _cell_list = new();
            _crop = crop;
        }

        Face(int width, int height) : this(width, height, cut: Cut.NewCutDefault()) {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Events [verb, verb phrase]

        public event Action? OnPrepared, OnWriting;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public int Width { get => (int) _width.Length; }
        public int Height { get => (int) _height.Length; }
        public int CountX { get => _cut.CountX; }
        public int CountY { get => _cut.CountY; }
        public List<Point[]> AllPoint {
            get {
                List<Point[]> result = new();
                _cell_list.ForEach(action: x => result.Add(item: x.AllPoint));
                return result;
            }
        }
        public double Crop { get => _crop; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Face NewFace(int width, int height, Cut cut, double crop = 1d) {
            return new(width, height, cut, crop);
        }

        public static Face NewFace(int width, int height) {
            return new(width, height);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        public void Make() {
            extend();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        void extend() {
            // creates point list.
            const int TO_END = 1;
            float[] x_sliced = slice(direction: Direction.X);
            float[] y_sliced = slice(direction: Direction.Y);
            for (int index_y = 0; index_y < _cut.CountY + TO_END; index_y++) {
                for (int index_x = 0; index_x < _cut.CountX + TO_END; index_x++) {
                    Point point = new(x_sliced[index_x], y_sliced[index_y]);
                    _point_list.Add(item: point);
                }
            }
            setFixed();
            // creates cell list.
            for (int index_y = 0; index_y < _cut.CountY; index_y++) {
                for (int index_x = 0; index_x < _cut.CountX; index_x++) {
                    Point point = _point_list.Where(predicate: x => x.X == x_sliced[index_x] && x.Y == y_sliced[index_y]).First();
                    Cell cell = NewCell(column: index_x, row: index_y, left_top_point: point);
                    _cell_list.Add(item: cell);
                }
            }
            // Finds and sets remaining points.
            const int TO_NEXT = 1;
            float last_x, last_y, step_x, step_y; last_x = last_y = step_x = step_y = 0;
            int cell_index = 0;
            for (int index_y = 0; index_y < _cut.CountY; index_y++) {
                step_y = y_sliced[index_y + TO_NEXT] - last_y;
                last_x = 0;
                for (int index_x = 0; index_x < _cut.CountX; index_x++) {
                    step_x = x_sliced[index_x + TO_NEXT] - last_x;
                    Cell cell = _cell_list[cell_index];
                    Point left_top = cell.LeftTopPoint;
                    float left_top_x = left_top.X;
                    float left_top_y = left_top.Y;
                    Point right_top_point = _point_list.Where(predicate: x => x.X == (left_top_x + step_x) && x.Y == left_top_y).First();
                    cell.RightTopPoint = right_top_point;
                    Point left_bottom_point = _point_list.Where(predicate:x => x.X == left_top_x && x.Y == (left_top_y + step_y)).First();
                    cell.LeftBottomPoint = left_bottom_point;
                    Point right_bottom_point = _point_list.Where(predicate:x => x.X == (left_top_x + step_x) && x.Y == (left_top_y + step_y)).First();
                    cell.RightBottomPoint = right_bottom_point;
                    last_x = x_sliced[index_x + TO_NEXT];
                    cell_index++;
                }
                last_y = y_sliced[index_y + TO_NEXT];
            }
            OnPrepared?.Invoke();
            OnWriting?.Invoke();
        }

        float[] slice(Direction direction) {
            const int TO_END = 1;
            int count, length; count = length = 0;
            switch (direction) {
                case Direction.X: count = _cut.CountX; length = Width; break;
                case Direction.Y: count = _cut.CountY; length = Height; break;
            }
            float step = (float) length / count;
            float[] result = new float[count + TO_END];
            for (int index = 0; index < count + TO_END; index++) {
                result[index] = (float) step * index;
            }
            return result;
        }

        void setFixed() {
            float low_x = 0f; float high_x = _width.Length; float low_y = 0f; float high_y = _height.Length;
            _point_list.Where(predicate: x => x.X == low_x || x.X == high_x).ToList().ForEach(action: x => x.FixedX = true);
            _point_list.Where(predicate: x => x.Y == low_y || x.Y == high_y).ToList().ForEach(action: x => x.FixedY = true);
        }

        /// <note>
        /// Provides functionality for UnitTest.
        /// </note>
        List<Point> extendAndGetList() {
            extend();
            return _point_list;
        }
    }
}
