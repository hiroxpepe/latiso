// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Drawing;
using System.Linq;
using Latiso.Core;
using Latiso.Draw;
using static Latiso.Core.Cut;
using static Latiso.Core.Face;
using static Latiso.Core.Swing;
using static Latiso.Draw.Extensions;
using static Latiso.Draw.Palette;
using static Latiso.Draw.Switch;
using static Latiso.Draw.Tool;

namespace Latiso {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Provides one sample run with fixed settings.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class Sample {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        static Random _random = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Makes the sample picture.
        /// </summary>
        public static void Run() {
            // Defines the output size.
            Rectangle area = new(x: 0, y: 0, width: 256, height: 256);

            // Initializes layer 1.
            Cut cut1 = NewCutByPiece(piece_count: 7);
            Face face1 = NewFace(area: area, cut: cut1, crop: 0.9d);
            Palette palette1 = NewPalette(
                primary: Color.Green, 
                secondary: Color.Yellow,
                accent: Color.Lime,
                alpha: 1.0f
            );
            Swing swing1 = NewSwing(value: 2);

            // Initializes layer 2.
            Cut cut2 = NewCutByPiece(piece_count: 6);
            Face face2 = NewFace(area: area, cut: cut2, crop: 0.9d);
            Palette palette2 = NewPalette(
                primary: Color.Lime,
                secondary: Color.Azure,
                alpha: 0.5f
            );
            Swing swing2 = NewSwing(value: 3);

            // Creates the tool.
            using Tool tool = NewTool(area: area, faces: new Face[] { face1, face2 });

            // Sets up callbacks for layer 1.
            int count = 0; int layer_index = 0;
            face1.OnPrepared += () => {
                // Randomizes points.
                face1.AllPoint.ForEach(action: x => {
                    x.Where(predicate: x => !x.FixedX).ToList().ForEach(action: x => {
                        if (!x.MovedX) { 
                            x.X += _random.Next(minValue: swing1.LowX, maxValue: swing1.HighX);
                            x.MovedX = true;
                        }
                    });
                    x.Where(predicate: x => !x.FixedY).ToList().ForEach(action: x => {
                        if (!x.MovedY) {
                            x.Y += _random.Next(minValue: swing1.LowY, maxValue: swing1.HighY);
                            x.MovedY = true;
                        }
                    });
                });

                // Fills points with color.
                StartIndex(count_x: face1.CountX, count_y: face1.CountY);
                face1.AllPoint.ForEach(action: x => {
                    Color color = NextIndex() % 2 == 0 ? palette1.Primary : palette1.Secondary;
                    tool.Fill(points: x, color: color, layer_index: layer_index, cell_index: count, show_number: false);
                    int random_number = _random.Next(1, (face1.AllPoint.Count / 2) + 1);
                    if (random_number == 1) {
                        tool.Fill(points: x, color: palette1.Accent, layer_index: layer_index, cell_index: count);
                    }
                    count++;
                });
            };
            face1.OnWriting += () => {
                tool.Write(layer_index: layer_index, alpha: palette1.Alpha, angle: 0);
            };

            // Executes layer 1.
            face1.Make();

            // Sets up callbacks for layer 2.
            count = 0; layer_index++;
            face2.OnPrepared += () => {
                // Randomizes points.
                face2.AllPoint.ForEach(action: x => {
                    x.Where(predicate: x => !x.FixedX).ToList().ForEach(action: x => {
                        if (!x.MovedX) {
                            x.X += _random.Next(minValue: swing2.LowX, maxValue: swing2.HighX);
                            x.MovedX = true;
                        }
                    });
                    x.Where(predicate: x => !x.FixedY).ToList().ForEach(action: x => {
                        if (!x.MovedY) {
                            x.Y += _random.Next(minValue: swing2.LowY, maxValue: swing2.HighY);
                            x.MovedY = true;
                        }
                    });
                });

                // Fills points with color.
                StartIndex(count_x: face2.CountX, count_y: face2.CountY);
                face2.AllPoint.ForEach(action: x => {
                    Color color = NextIndex() % 2 == 0 ? palette2.Primary : palette2.Secondary;
                    tool.Fill(points: x, color: color, layer_index: layer_index, cell_index: count);
                    count++;
                });
            };
            face2.OnWriting += () => {
                tool.Write(layer_index: layer_index, alpha: palette2.Alpha, angle: 0);
            };

            // Executes layer 2.
            face2.Make();
        }
    }
}
