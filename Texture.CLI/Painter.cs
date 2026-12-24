// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the GPL v2.0 license. See LICENSE text in the project root for license information.

using System;
using System.Collections.Generic;
using System.Linq;

using Texture.Core;
using Texture.Draw;
using static Texture.Core.Cut;
using static Texture.Core.Face;
using static Texture.Core.Swing;
using static Texture.Draw.Palette;
using static Texture.Draw.Switch;

namespace Texture.CLI {
    /// <summary>
    /// Makes one picture from one recipe. The order of the work is that of Texture.Context.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class Painter {

        const int LEFT_TOP = 0, RIGHT_TOP = 1, RIGHT_BOTTOM = 2, LEFT_BOTTOM = 3; // As in Texture.Core.Cell.

        public static Picture Paint(Recipe recipe) {
            Random random = new(Seed: recipe.seed);
            Face[] face_array = recipe.layers.Select(selector: x => NewFace(
                width: recipe.width, height: recipe.height,
                cut: NewCutByPiece(piece_count_x: x.pieces_x, piece_count_y: x.pieces_y), crop: x.crop
            )).ToArray();
            Canvas canvas = new(recipe: recipe, face_array: face_array, random: random);
            for (int i = 0; i < face_array.Length; i++) {
                paint_layer(recipe: recipe, layer: recipe.layers[i], face: face_array[i], canvas: canvas, img_idx: i, random: random);
            }
            return canvas.Picture;
        }

        static void paint_layer(Recipe recipe, LayerRecipe layer, Face face, Canvas canvas, int img_idx, Random random) {
            Palette palette = NewPalette(primary: layer.primary, secondary: layer.secondary, accent: layer.accent, alpha: layer.alpha);
            face.OnReady += () => {
                List<Point[]> cell_list = face.AllPoint;
                move(cell_list: cell_list, swing: NewSwing(value: layer.swing), random: random);
                if (recipe.tile) { join_edges(cell_list: cell_list, count_x: face.CountX, count_y: face.CountY); }
                InitIndex(count_x: face.CountX, count_y: face.CountY);
                for (int i = 0; i < cell_list.Count; i++) {
                    canvas.Fill(points: cell_list[i], color: NextIndex() % 2 == 0 ? palette.Primary : palette.Secondary, img_idx: img_idx, cell_idx: i);
                    if (palette.Accent is not Color.none && random.Next(minValue: 0, maxValue: Math.Max(val1: 1, val2: cell_list.Count / 2)) == 0) {
                        canvas.Fill(points: cell_list[i], color: palette.Accent, img_idx: img_idx, cell_idx: i);
                    }
                }
                if (recipe.line && img_idx is 0) { cell_list.ForEach(action: x => canvas.Draw(points: x)); }
            };
            face.OnWrite += () => canvas.Write(img_idx: img_idx, alpha: palette.Alpha);
            face.Make();
        }

        static void move(List<Point[]> cell_list, Swing swing, Random random) {
            foreach (Point point in cell_list.SelectMany(selector: x => x)) {
                if (!point.FixedX && !point.MovedX) {
                    point.X += random.Next(minValue: swing.MinValueX, maxValue: swing.MaxValueX); point.MovedX = true;
                }
                if (!point.FixedY && !point.MovedY) {
                    point.Y += random.Next(minValue: swing.MinValueY, maxValue: swing.MaxValueY); point.MovedY = true;
                }
            }
        }

        static void join_edges(List<Point[]> cell_list, int count_x, int count_y) {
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
