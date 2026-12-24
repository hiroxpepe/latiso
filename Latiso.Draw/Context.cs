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
    /// Provides the context object for the application.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class Context {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int LAYER_1 = 0;
        const int LAYER_2 = 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        static Random _random = new();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Events [verb, verb phrase]

        public static event Changed? OnFinished;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Executes the main operation with the given parameters.
        /// </summary>
        public static bool Do(Rectangle area, LayerSetting[] setting_list, bool use_layer2 = true) {
            try {
                // Initializes layer 1.
                Cut cut1 = NewCutByPiece(piece_count: setting_list[LAYER_1].PieceCount);
                Face face1 = NewFace(area: area, cut: cut1, crop: setting_list[LAYER_1].Crop);
                Palette palette1 = NewPalette(
                    primary: setting_list[LAYER_1].Primary,
                    secondary: setting_list[LAYER_1].Secondary,
                    accent: setting_list[LAYER_1].Accent,
                    alpha: setting_list[LAYER_1].Alpha
                );
                Swing swing1 = NewSwing(value: setting_list[LAYER_1].Swing);

                // Initializes layer 2.
                Cut cut2 = NewCutByPiece(piece_count: setting_list[LAYER_2].PieceCount);
                Face face2 = NewFace(area: area, cut: cut2, crop: setting_list[LAYER_2].Crop);
                Palette palette2 = NewPalette(
                    primary: setting_list[LAYER_2].Primary,
                    secondary: setting_list[LAYER_2].Secondary,
                    accent: setting_list[LAYER_2].Accent,
                    alpha: setting_list[LAYER_2].Alpha
                );
                Swing swing2 = NewSwing(value: setting_list[LAYER_2].Swing);

                // Creates the tool.
                string file_path;
                using (Tool tool = NewTool(area: area, faces: new Face[] { face1, face2 })) {
                    file_path = tool.FilePath;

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
                                if (palette1.Accent is not Color.None) {
                                    tool.Fill(points: x, color: palette1.Accent, layer_index: layer_index, cell_index: count);
                                }
                            }
                            if (Modify.Mode.Line) {
                                tool.Draw(points: x);
                            }
                            count++;
                        });
                    };
                    face1.OnWriting += () => {
                        tool.Write(layer_index: layer_index, alpha: palette1.Alpha, angle: 0);
                    };

                    // Executes layer 1.
                    face1.Make();

                    if (use_layer2) {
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

                // Calls the event.
                OnFinished?.Invoke(sender: file_path, e: new EvtArgs(name: "file_path"));
                return true;
            }
            catch (Exception ex) {
                throw new Exception(message: ex.Message);
            }
        }
    }

    /// <summary>
    /// Provides modification values for the application.
    /// </summary>
    public static class Modify {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public inner Classes

        public static class Range {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // public static Properties [noun, adjective]

            public static float Hue { get; set; } = 0.0f;
            public static float Saturation { get; set; } = 0.0f;
            public static float Value { get; set; } = 0.0f;
        }
        public static class Adjust {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // public static Properties [noun, adjective]

            public static float Saturation { get; set; } = 0.0f;
            public static float Value { get; set; } = 0.0f;
        }
        public static class Mode {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // public static Properties [noun, adjective]

            public static bool Expand { get; set; } = false;
            public static bool Rock { get; set; } = false;
            public static bool Line { get; set; } = false;
        }
        public static class Pen {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // public static Properties [noun, adjective]

            public static float Alpha { get; set; } = 1.0f;
            public static float Width { get; set; } = 1.0f;
        }
    }
}
