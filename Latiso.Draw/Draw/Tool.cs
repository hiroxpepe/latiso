// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using static System.Environment;
using static System.Drawing.Color;
using static System.Drawing.Graphics;
using static System.Drawing.Imaging.ImageFormat;
using Point = System.Drawing.Point;
using Latiso.Core;
using static Latiso.PointMap;
using static Latiso.Draw.Cropped;
using TPoint = Latiso.Core.Point;

namespace Latiso.Draw {
#pragma warning disable CA1416

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// tool class
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Tool : ITool, IDisposable {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        public const int LAYER_MAX = 4;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Rectangle _area;
        readonly Face[] _faces;
        Bitmap?[] _layer_images;
        Bitmap? _output_image;
        Graphics? _surface;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Fields

        public readonly string OutputFolder = GetFolderPath(SpecialFolder.DesktopDirectory);
        public readonly string OutputName = "blcb_basic.png";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        static Random _random = new Random();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Tool(Rectangle area, Face[] faces) {
            _area = area;
            _faces = faces;
            _layer_images = new Bitmap[LAYER_MAX];
            createImages();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public string FilePath { get => $"{OutputFolder}\\{OutputName}"; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Tool NewTool(Rectangle area, Face[] faces) {
            return new(area, faces);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        public void Draw(TPoint[] points) {
            draw(points: points, color: Color.Black);
        }

        public void Draw(TPoint[] points, Color color) {
            draw(points: points, color: color);
        }

        public void Fill(TPoint[] points) {
            fill(points: points, color: Color.Red);
        }

        public void Fill(TPoint[] points, Color color) {
            fill(points: points, color: color);
        }

        public void Fill(TPoint[] points, Color color, int layer_index = 0) {
            fill(points: points, color: color, layer_index: layer_index);
        }

        public void Fill(TPoint[] points, Color color, int layer_index = 0, int cell_index = 0) {
            fill(points: points, color: color, layer_index: layer_index, cell_index: cell_index);
        }

        public void Fill(TPoint[] points, Color color, int layer_index = 0, int cell_index = 0, bool show_number = false) {
            fill(points: points, color: color, layer_index: layer_index, cell_index: cell_index, show_number: show_number);
        }

        public void Write(int layer_index, float alpha = 1f, double angle = 0) {
            // gets ImageAttributes object.
            ImageAttributes image_attributes = getImageAttributes(alpha: alpha);
            // gets cropped rectangle.
            Rectangle cropped_area = getCroppedArea(layer_index: layer_index);
            // creates Graphics object.
            _surface = FromImage(image: _output_image);
            // no rotation.
            if (angle is 0) {
                _surface.DrawImage(
                    image: _layer_images[layer_index],
                    destRect: new Rectangle(
                        x: 0, y: 0, width: _area.Width, height: _area.Height
                    ),
                    srcX: cropped_area.X, srcY: cropped_area.Y,
                    srcWidth: cropped_area.Width, srcHeight: cropped_area.Height,
                    srcUnit: GraphicsUnit.Pixel,
                    imageAttrs: image_attributes
                );
            }
            // with rotation.
            else {
                if (_layer_images[layer_index] is null) { return; }

                Point[] turned_points = getTurnedPoints(
                    area: new Rectangle(
                        x: 0,
                        y: 0,
                        width: _layer_images[layer_index].Width,
                        height: _layer_images[layer_index].Height
                    ),
                    center_x: _layer_images[layer_index].Width / 2,
                    center_y: _layer_images[layer_index].Height / 2,
                    angle: angle
                );

                using Graphics? layer_surface = FromImage(image: _layer_images[layer_index]);
                layer_surface.DrawImage(
                    image: _layer_images[layer_index],
                    destPoints: turned_points,
                    srcRect: new Rectangle(
                        x: 0, y: 0,
                        width: _layer_images[layer_index].Width,
                        height: _layer_images[layer_index].Height
                    ),
                    srcUnit: GraphicsUnit.Pixel,
                    imageAttr: image_attributes
                );

                _layer_images[layer_index]?.Save(filename: $"{OutputFolder}\\tmp_{OutputName}", format: Png);
                using Image turned_image = Image.FromFile(filename: $"{OutputFolder}\\tmp_{OutputName}");

                _surface.DrawImage(
                    image: turned_image,
                    destRect: new Rectangle(
                        x: 0, y: 0, width: _area.Width, height: _area.Height
                    ),
                    srcX: cropped_area.X, srcY: cropped_area.Y,
                    srcWidth: cropped_area.Width, srcHeight: cropped_area.Height,
                    srcUnit: GraphicsUnit.Pixel,
                    imageAttrs: image_attributes
                );
            }
            // saves as a PNG file.
            _output_image?.Save(filename: $"{OutputFolder}\\{OutputName}", format: Png);
        }

        public void Dispose() {
            _surface?.Dispose(); _surface = null;
            _layer_images.ToList().ForEach(action: x => x?.Dispose());
            _output_image?.Dispose();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// creates ImageAttributes object.
        /// </summary>
        static ImageAttributes getImageAttributes(float alpha) {
            ColorMatrix color_table = new();
            color_table.Matrix33 = alpha;
            ImageAttributes image_attributes = new();
            image_attributes.SetColorMatrix(newColorMatrix: color_table);
            return image_attributes;
        }

        /// <summary>
        /// creates a System.Drawing.Brush object.
        /// </summary>
        static Brush createBrush(Color color) {
            return color switch {
                Color.Red => brushFromColor(color: FromArgb(255, 51, 68)), // HSV: 355,80,100
                Color.Orange => brushFromColor(color: FromArgb(255, 119, 51)), // HSV: 20,80,100
                Color.Amber => brushFromColor(color: FromArgb(255, 204, 51)), // HSV: 45,80,100
                Color.Yellow => brushFromColor(color: FromArgb(255, 255, 51)), // HSV: 60,80,100
                Color.Lime => brushFromColor(color: FromArgb(187, 255, 51)), // HSV: 80,80,100
                Color.Green => brushFromColor(color: FromArgb(40, 204, 81)), // HSV: 135,80,80
                Color.Turquoise => brushFromColor(color: FromArgb(35, 179, 179)), // HSV: 180,80,70
                Color.Azure => brushFromColor(color: FromArgb(48, 145, 243)), // HSV: 210,80,95
                Color.Blue => brushFromColor(color: FromArgb(51, 51, 255)), // HSV: 240,80,100
                Color.Purple => brushFromColor(color: FromArgb(138, 46, 230)), // HSV: 270,80,90
                Color.Magenta => brushFromColor(color: FromArgb(217, 43, 217)), // HSV: 300,80,85
                Color.Rose => brushFromColor(color: FromArgb(243, 48, 145)), // HSV: 330,80,95
                Color.Black => Brushes.Black,
                Color.White => Brushes.White,
                _ => Brushes.Black,
            };
        }

        /// <summary>
        /// creates a System.Drawing.SolidBrush object.
        /// </summary>
        static SolidBrush brushFromColor(System.Drawing.Color color) {
            // get random values to modify hue, saturation, and value.
            float modifying_hue = randomValue(range: Modify.Range.Hue);
            float modifying_saturation = randomValue(range: Modify.Range.Saturation);
            float modifying_value = randomValue(range: Modify.Range.Value);
            // add correction values to saturation and value.
            modifying_saturation += Modify.Adjust.Saturation;
            modifying_value += Modify.Adjust.Value;
            // generate a new color and create a SolidBrush object from it.
            return new SolidBrush(HSVColor.ToColor(
                color: color, 
                modifying_hue: modifying_hue,
                modifying_saturation: modifying_saturation,
                modifying_value: modifying_value
            ));
        }

        /// <summary>
        /// create random value
        /// </summary>
        static float randomValue(float range) {
            int low = 0;
            int high = 0;
            if (Modify.Mode.Expand) {
                if (range >= 0) {
                    low = 0;
                    high = (int) (range * 100);
                }
                else if (range < 0) {
                    low = (int) (range * 100);
                    high = 0;
                }
            }
            else {
                low = -(int) (range * 100);
                high = (int) (range * 100);
            }
            int random_value = _random.Next(minValue: low, maxValue: high + 1);
            return random_value / 100.0f;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        void fill(TPoint[] points, Color color, int layer_index = 0, int cell_index = 0, bool show_number = false) {
            // creates the graphics.
            _surface = FromImage(image: _layer_images[layer_index]);
            _surface?.FillPolygon(brush: createBrush(color: color), points: MapPoints(points: points));
            // writes cell numbers as debug.
            if (show_number) {
                const string FONT_NAME = "MS UI Gothic"; const int FONT_SIZE = 10;
                using (Font letter_style = new Font(familyName: FONT_NAME, emSize: FONT_SIZE)) {
                    _surface?.DrawString(cell_index.ToString(), letter_style, Brushes.Black, MapPoints(points: points)[0]);
                }
            }
            // disposes of the graphics.
            if (_surface is not null) { _surface.Dispose(); _surface = null; }
        }

        void draw(TPoint[] points, Color color, int layer_index = 0) {
            // creates the graphics.
            _surface = FromImage(image: _layer_images[layer_index]);
            _surface?.DrawPolygon(pen: new Pen(color: Black, width: 2), points: MapPoints(points: points));
            // disposes of the graphics.
            if (_surface is not null) { _surface.Dispose(); _surface = null; }
        }

        void createImages() {
            int index = 0;
            // creates an array of images for the number of Face objects.
            _faces.ToList().ForEach(action: x => { 
                _layer_images[index++] = new(width: x.Width, height: x.Height); 
            });
            // the final output image size is from by rect object.
            _output_image = new Bitmap(
                width: _area.Width, 
                height: _area.Height
            );
        }

        /// <summary>
        /// creates cropped rectangle.
        /// </summary>
        Rectangle getCroppedArea(int layer_index) {
            Rectangle source = new(x: 0, y: 0, width: _area.Width, height: _area.Height);
            Rectangle target = new(x: 0, y: 0, width: _faces[layer_index].Width, height: _faces[layer_index].Height);
            Cropped cropped = NewCropped(source: source, target: target);
            Rectangle cropped_area = cropped.Do();
            return cropped_area;
        }

        /// <summary>
        /// gets rotate points
        /// </summary>
        Point[] getTurnedPoints(Rectangle area, int center_x, int center_y, double angle) {
            int width = area.Width / 2;
            int height = area.Height / 2;
            double along = Math.Cos(angle * Math.PI / 180);
            double across = Math.Sin(angle * Math.PI / 180);
            Point[] points = new Point[] {
                new Point((int) (-along * width + across * height + center_x), (int) (-across * width - along * height + center_y)),
                new Point((int) (along * width + across * height + center_x), (int) (across * width - along * height + center_y)),
                new Point((int) (-along * width - across * height + center_x), (int) (-across * width + along * height + center_y)),
            };
            return points;
        }
    }
#pragma warning restore CA1416
}
