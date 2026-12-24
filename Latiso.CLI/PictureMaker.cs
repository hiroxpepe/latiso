// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Latiso.Core;
using Latiso.Draw;
using static Latiso.Core.Cut;
using static Latiso.Core.Face;
using static Latiso.Core.Swing;
using static Latiso.Draw.Palette;
using static Latiso.Draw.Switch;

namespace Latiso.CLI {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Makes one picture from one recipe. The order of the work is that of Latiso.Context.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class PictureMaker {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int LEFT_TOP = 0, RIGHT_TOP = 1, RIGHT_BOTTOM = 2, LEFT_BOTTOM = 3; // As in Latiso.Core.Cell.

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Picture Paint(Recipe recipe) {
            Random random = new(Seed: recipe.seed);
            Face[] faces = recipe.layers.Select(selector: x => NewFace(
                width: recipe.width, height: recipe.height,
                cut: NewCutByPiece(piece_count_x: x.pieces_x, piece_count_y: x.pieces_y), crop: x.crop
            )).ToArray();
            Canvas canvas = new(recipe: recipe, faces: faces, random: random);
            for (int i = 0; i < faces.Length; i++) {
                paintLayer(recipe: recipe, layer: recipe.layers[i], face: faces[i], canvas: canvas, layer_index: i, random: random);
            }
            return canvas.Picture;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static void paintLayer(Recipe recipe, LayerRecipe layer, Face face, Canvas canvas, int layer_index, Random random) {
            Palette palette = NewPalette(primary: layer.primary, secondary: layer.secondary, accent: layer.accent, alpha: layer.alpha);
            face.OnPrepared += () => {
                List<Point[]> cell_list = face.AllPoint;
                move(cell_list: cell_list, swing: NewSwing(value: layer.swing), random: random);
                if (recipe.tile) { joinEdges(cell_list: cell_list, count_x: face.CountX, count_y: face.CountY); }
                StartIndex(count_x: face.CountX, count_y: face.CountY);
                for (int i = 0; i < cell_list.Count; i++) {
                    canvas.Fill(points: cell_list[i], color: NextIndex() % 2 == 0 ? palette.Primary : palette.Secondary, layer_index: layer_index, cell_index: i);
                    if (palette.Accent is not Color.None && random.Next(minValue: 0, maxValue: Math.Max(val1: 1, val2: cell_list.Count / 2)) == 0) {
                        canvas.Fill(points: cell_list[i], color: palette.Accent, layer_index: layer_index, cell_index: i);
                    }
                }
                if (recipe.line && layer_index is 0) { cell_list.ForEach(action: x => canvas.Draw(points: x)); }
            };
            face.OnWriting += () => canvas.Write(layer_index: layer_index, alpha: palette.Alpha);
            face.Make();
        }

        static void move(List<Point[]> cell_list, Swing swing, Random random) {
            foreach (Point point in cell_list.SelectMany(selector: x => x)) {
                if (!point.FixedX && !point.MovedX) {
                    point.X += random.Next(minValue: swing.LowX, maxValue: swing.HighX); point.MovedX = true;
                }
                if (!point.FixedY && !point.MovedY) {
                    point.Y += random.Next(minValue: swing.LowY, maxValue: swing.HighY); point.MovedY = true;
                }
            }
        }

        static void joinEdges(List<Point[]> cell_list, int count_x, int count_y) {
            for (int y = 0; y < count_y; y++) {
                Point[] left = cell_list[y * count_x], right = cell_list[y * count_x + count_x - 1];
                right[RIGHT_TOP].Y = left[LEFT_TOP].Y; right[RIGHT_BOTTOM].Y = left[LEFT_BOTTOM].Y;
            }
            for (int x = 0; x < count_x; x++) {
                Point[] top = cell_list[x], bottom = cell_list[(count_y - 1) * count_x + x];
                bottom[LEFT_BOTTOM].X = top[LEFT_TOP].X; bottom[RIGHT_BOTTOM].X = top[RIGHT_TOP].X;
            }
        }
    }
}
