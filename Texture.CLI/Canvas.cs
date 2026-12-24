// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the GPL v2.0 license. See LICENSE text in the project root for license information.

using System;
using System.Linq;

using Texture.Core;
using Rgb = System.Drawing.Color;

namespace Texture.CLI {
    /// <summary>
    /// Represents the drawing part with no Windows library. It takes the place of Texture.Draw.Tool.
    /// </summary>
    /// <remarks>
    /// Edges are hard: a dot has the color of one piece only, never a mix of two.
    /// </remarks>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Canvas : ITool {

        const float LINE_WIDTH = 2f;

        readonly Recipe _recipe;
        readonly Random _random;
        readonly Rgb?[][] _layer_array; // null is a dot with nothing on it.
        readonly int[] _offset_x_array, _offset_y_array;

        public Canvas(Recipe recipe, Face[] face_array, Random random) {
            _recipe = recipe; _random = random;
            Picture = new(width: recipe.width, height: recipe.height);
            Array.Fill(array: Picture.Pixels, value: (byte) 255);
            _layer_array = face_array.Select(selector: x => new Rgb?[recipe.width * recipe.height]).ToArray();
            // The picture is cut out of the middle of the face.
            _offset_x_array = face_array.Select(selector: x => (x.Width - recipe.width) / 2).ToArray();
            _offset_y_array = face_array.Select(selector: x => (x.Height - recipe.height) / 2).ToArray();
        }

        public Picture Picture { get; }

        public void Draw(Point[] points) { Draw(points: points, color: Color.Black); }

        public void Draw(Point[] points, Color color) {
            Rgb paint = to_rgb(color: color);
            each_dot(points: points, img_idx: 0, margin: LINE_WIDTH, action: (x, y, at) => {
                if (is_on_line(points: points, x: x, y: y)) { _layer_array[0][at] = paint; }
            });
        }

        public void Fill(Point[] points) { Fill(points: points, color: Color.Red); }

        public void Fill(Point[] points, Color color) { Fill(points: points, color: color, img_idx: 0); }

        public void Fill(Point[] points, Color color, int img_idx) { Fill(points: points, color: color, img_idx: img_idx, cell_idx: 0); }

        public void Fill(Point[] points, Color color, int img_idx, int cell_idx) { Fill(points: points, color: color, img_idx: img_idx, cell_idx: cell_idx, debug: false); }

        public void Fill(Point[] points, Color color, int img_idx, int cell_idx, bool debug) {
            Rgb paint = modify(color: to_rgb(color: color), is_plain: color is Color.Black or Color.White);
            each_dot(points: points, img_idx: img_idx, margin: 0f, action: (x, y, at) => {
                if (is_inside(points: points, x: x, y: y)) { _layer_array[img_idx][at] = paint; }
            });
        }

        public void Write(int img_idx, float alpha = 1f, double angle = 0) {
            if (angle != 0) { throw new NotSupportedException(message: "The angle can not be used here."); }
            for (int at = 0; at < _layer_array[img_idx].Length; at++) {
                if (_layer_array[img_idx][at] is not Rgb dot) { continue; }
                Picture.Pixels[at * 3] = mix(under: Picture.Pixels[at * 3], over: dot.R, alpha: alpha);
                Picture.Pixels[at * 3 + 1] = mix(under: Picture.Pixels[at * 3 + 1], over: dot.G, alpha: alpha);
                Picture.Pixels[at * 3 + 2] = mix(under: Picture.Pixels[at * 3 + 2], over: dot.B, alpha: alpha);
            }
        }

        static byte mix(byte under, byte over, float alpha) {
            return (byte) MathF.Round(x: under + (over - under) * alpha);
        }

        void each_dot(Point[] points, int img_idx, float margin, Action<float, float, int> action) {
            int offset_x = _offset_x_array[img_idx], offset_y = _offset_y_array[img_idx];
            int from_x = Math.Max(val1: 0, val2: (int) MathF.Floor(x: points.Min(selector: p => p.X) - margin) - offset_x);
            int to_x = Math.Min(val1: _recipe.width - 1, val2: (int) MathF.Ceiling(x: points.Max(selector: p => p.X) + margin) - offset_x);
            int from_y = Math.Max(val1: 0, val2: (int) MathF.Floor(x: points.Min(selector: p => p.Y) - margin) - offset_y);
            int to_y = Math.Min(val1: _recipe.height - 1, val2: (int) MathF.Ceiling(x: points.Max(selector: p => p.Y) + margin) - offset_y);
            for (int y = from_y; y <= to_y; y++) {
                for (int x = from_x; x <= to_x; x++) {
                    action(arg1: x + offset_x + 0.5f, arg2: y + offset_y + 0.5f, arg3: y * _recipe.width + x);
                }
            }
        }

        static bool is_inside(Point[] points, float x, float y) {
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

        static bool is_on_line(Point[] points, float x, float y) {
            for (int i = 1; i < points.Length; i++) {
                float dx = points[i].X - points[i - 1].X, dy = points[i].Y - points[i - 1].Y;
                float length = dx * dx + dy * dy;
                float t = length is 0f ? 0f : Math.Clamp(value: ((x - points[i - 1].X) * dx + (y - points[i - 1].Y) * dy) / length, min: 0f, max: 1f);
                float px = points[i - 1].X + dx * t - x, py = points[i - 1].Y + dy * t - y;
                if (px * px + py * py <= LINE_WIDTH * LINE_WIDTH / 4f) { return true; }
            }
            return false;
        }

        Rgb modify(Rgb color, bool is_plain) {
            if (is_plain) { return color; } // The window leaves black and white as they are.
            return System.Drawing.HSVColor.ToColor(
                color: color,
                modifying_hue: random_value(range: _recipe.range_hue),
                modifying_saturation: random_value(range: _recipe.range_saturation) + _recipe.adjust_saturation,
                modifying_value: random_value(range: _recipe.range_value) + _recipe.adjust_value
            );
        }

        float random_value(float range) {
            int size = (int) MathF.Round(x: range * 100f);
            int min = _recipe.expand ? Math.Min(val1: 0, val2: size) : -Math.Abs(value: size);
            int max = _recipe.expand ? Math.Max(val1: 0, val2: size) : Math.Abs(value: size);
            return _random.Next(minValue: min, maxValue: max + 1) / 100f;
        }

        static Rgb to_rgb(Color color) { // The same values as in Texture.Draw.Tool.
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
    }
}
