// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Linq;
using Rgb = System.Drawing.Color;
using Latiso.Core;

namespace Latiso.CLI {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the drawing part with no Windows library. It takes the place of Latiso.Draw.Tool.
    /// </summary>
    /// <remarks>
    /// Edges are hard: a dot has the color of one piece only, never a mix of two.
    /// </remarks>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Canvas : ITool {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float LINE_WIDTH = 2f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Recipe _recipe;
        readonly Random _random;
        readonly Rgb?[][] _layers; // null is a dot with nothing on it.
        readonly int[] _shifts_x, _shifts_y;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        public Canvas(Recipe recipe, Face[] faces, Random random) {
            _recipe = recipe; _random = random;
            Picture = new(width: recipe.width, height: recipe.height);
            Array.Fill(array: Picture.Dots, value: (byte) 255);
            _layers = faces.Select(selector: x => new Rgb?[recipe.width * recipe.height]).ToArray();
            // The picture is cut out of the middle of the face.
            _shifts_x = faces.Select(selector: x => (x.Width - recipe.width) / 2).ToArray();
            _shifts_y = faces.Select(selector: x => (x.Height - recipe.height) / 2).ToArray();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public Picture Picture { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        public void Draw(Point[] points) { Draw(points: points, color: Color.Black); }

        public void Draw(Point[] points, Color color) {
            Rgb paint = toPaint(color: color);
            eachDot(points: points, layer_index: 0, margin: LINE_WIDTH, action: (x, y, at) => {
                if (isOnLine(points: points, x: x, y: y)) { _layers[0][at] = paint; }
            });
        }

        public void Fill(Point[] points) { Fill(points: points, color: Color.Red); }

        public void Fill(Point[] points, Color color) { Fill(points: points, color: color, layer_index: 0); }

        public void Fill(Point[] points, Color color, int layer_index) { Fill(points: points, color: color, layer_index: layer_index, cell_index: 0); }

        public void Fill(Point[] points, Color color, int layer_index, int cell_index) { Fill(points: points, color: color, layer_index: layer_index, cell_index: cell_index, show_number: false); }

        public void Fill(Point[] points, Color color, int layer_index, int cell_index, bool show_number) {
            Rgb paint = modify(color: toPaint(color: color), is_plain: color is Color.Black or Color.White);
            eachDot(points: points, layer_index: layer_index, margin: 0f, action: (x, y, at) => {
                if (isInside(points: points, x: x, y: y)) { _layers[layer_index][at] = paint; }
            });
        }

        public void Write(int layer_index, float alpha = 1f, double angle = 0) {
            if (angle != 0) { throw new NotSupportedException(message: "The angle can not be used here."); }
            for (int at = 0; at < _layers[layer_index].Length; at++) {
                if (_layers[layer_index][at] is not Rgb dot) { continue; }
                Picture.Dots[at * 3] = mix(under: Picture.Dots[at * 3], over: dot.R, alpha: alpha);
                Picture.Dots[at * 3 + 1] = mix(under: Picture.Dots[at * 3 + 1], over: dot.G, alpha: alpha);
                Picture.Dots[at * 3 + 2] = mix(under: Picture.Dots[at * 3 + 2], over: dot.B, alpha: alpha);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static byte mix(byte under, byte over, float alpha) {
            return (byte) MathF.Round(x: under + (over - under) * alpha);
        }

        static bool isInside(Point[] points, float x, float y) {
            bool result = false;
            for (int i = 0, j = points.Length - 1; i < points.Length; j = i++) {
                // The two ends are put in one order, so two pieces with the same edge give the same answer.
                Point low = points[i].Y < points[j].Y ? points[i] : points[j];
                Point high = points[i].Y < points[j].Y ? points[j] : points[i];
                if (low.Y > y || high.Y <= y) { continue; }
                if (x < low.X + (high.X - low.X) * (y - low.Y) / (high.Y - low.Y)) { result = !result; }
            }
            return result;
        }

        static bool isOnLine(Point[] points, float x, float y) {
            for (int i = 1; i < points.Length; i++) {
                float way_x = points[i].X - points[i - 1].X, way_y = points[i].Y - points[i - 1].Y;
                float length = way_x * way_x + way_y * way_y;
                float t = length is 0f ? 0f : Math.Clamp(value: ((x - points[i - 1].X) * way_x + (y - points[i - 1].Y) * way_y) / length, min: 0f, max: 1f);
                float off_x = points[i - 1].X + way_x * t - x, off_y = points[i - 1].Y + way_y * t - y;
                if (off_x * off_x + off_y * off_y <= LINE_WIDTH * LINE_WIDTH / 4f) { return true; }
            }
            return false;
        }

        static Rgb toPaint(Color color) { // The same values as in Latiso.Draw.Tool.
            return color switch {
                Color.Red => Rgb.FromArgb(red: 255, green: 51, blue: 68),
                Color.Orange => Rgb.FromArgb(red: 255, green: 119, blue: 51),
                Color.Amber => Rgb.FromArgb(red: 255, green: 204, blue: 51),
                Color.Yellow => Rgb.FromArgb(red: 255, green: 255, blue: 51),
                Color.Lime => Rgb.FromArgb(red: 187, green: 255, blue: 51),
                Color.Green => Rgb.FromArgb(red: 40, green: 204, blue: 81),
                Color.Turquoise => Rgb.FromArgb(red: 35, green: 179, blue: 179),
                Color.Azure => Rgb.FromArgb(red: 48, green: 145, blue: 243),
                Color.Blue => Rgb.FromArgb(red: 51, green: 51, blue: 255),
                Color.Purple => Rgb.FromArgb(red: 138, green: 46, blue: 230),
                Color.Magenta => Rgb.FromArgb(red: 217, green: 43, blue: 217),
                Color.Rose => Rgb.FromArgb(red: 243, green: 48, blue: 145),
                Color.White => Rgb.FromArgb(red: 255, green: 255, blue: 255),
                _ => Rgb.FromArgb(red: 0, green: 0, blue: 0),
            };
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        void eachDot(Point[] points, int layer_index, float margin, Action<float, float, int> action) {
            int shift_x = _shifts_x[layer_index], shift_y = _shifts_y[layer_index];
            int from_x = Math.Max(val1: 0, val2: (int) MathF.Floor(x: points.Min(selector: dot => dot.X) - margin) - shift_x);
            int to_x = Math.Min(val1: _recipe.width - 1, val2: (int) MathF.Ceiling(x: points.Max(selector: dot => dot.X) + margin) - shift_x);
            int from_y = Math.Max(val1: 0, val2: (int) MathF.Floor(x: points.Min(selector: dot => dot.Y) - margin) - shift_y);
            int to_y = Math.Min(val1: _recipe.height - 1, val2: (int) MathF.Ceiling(x: points.Max(selector: dot => dot.Y) + margin) - shift_y);
            for (int y = from_y; y <= to_y; y++) {
                for (int x = from_x; x <= to_x; x++) {
                    action(arg1: x + shift_x + 0.5f, arg2: y + shift_y + 0.5f, arg3: y * _recipe.width + x);
                }
            }
        }

        Rgb modify(Rgb color, bool is_plain) {
            if (is_plain) { return color; } // The window leaves black and white as they are.
            return System.Drawing.HSVColor.ToColor(
                color: color,
                modifying_hue: randomValue(range: _recipe.range_hue),
                modifying_saturation: randomValue(range: _recipe.range_saturation) + _recipe.adjust_saturation,
                modifying_value: randomValue(range: _recipe.range_value) + _recipe.adjust_value
            );
        }

        float randomValue(float range) {
            int size = (int) MathF.Round(x: range * 100f);
            int low = _recipe.expand ? Math.Min(val1: 0, val2: size) : -Math.Abs(value: size);
            int high = _recipe.expand ? Math.Max(val1: 0, val2: size) : Math.Abs(value: size);
            return _random.Next(minValue: low, maxValue: high + 1) / 100f;
        }
    }
}
