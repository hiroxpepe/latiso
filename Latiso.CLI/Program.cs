// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Latiso.CLI {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Entry point of the command line. It has no window.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class Program {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int DONE = 0, WRONG = 1, HOW_TO_USE = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static int Main(string[] args) { return Run(args: args, said: Console.Out); }

        public static int Run(string[] args, TextWriter said) {
            if (args.Length != 2) {
                said.WriteLine(value: "latiso <recipes.json> <out folder>");
                return HOW_TO_USE;
            }
            List<Recipe>? recipe_list;
            try {
                JsonSerializerOptions options = new() { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
                recipe_list = JsonSerializer.Deserialize<List<Recipe>>(json: File.ReadAllText(path: args[0]), options: options);
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) {
                said.WriteLine(value: $"{Path.GetFileName(path: args[0])}: {ex.Message}");
                return WRONG;
            }
            List<string> wrong_list = (recipe_list ?? new()).SelectMany(selector: x => wrongs(recipe: x)).ToList();
            wrong_list.AddRange(collection: (recipe_list ?? new()).GroupBy(keySelector: x => x.name).Where(predicate: x => x.Count() > 1).Select(selector: x => $"{x.Key}: the name is there two times"));
            if (recipe_list is null || recipe_list.Count is 0) { wrong_list.Add(item: "there is no recipe"); }
            if (wrong_list.Count > 0) {
                wrong_list.ForEach(action: x => said.WriteLine(value: x));
                return WRONG;
            }
            Directory.CreateDirectory(path: args[1]);
            foreach (Recipe recipe in recipe_list!) {
                string path = Path.Combine(path1: args[1], path2: $"{recipe.name}.png");
                File.WriteAllBytes(path: path, bytes: PictureMaker.Paint(recipe: recipe).ToPNG());
                said.WriteLine(value: path);
            }
            return DONE;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static IEnumerable<string> wrongs(Recipe recipe) {
            string at = recipe.name;
            if (recipe.name.Length is 0 || !recipe.name.All(predicate: x => char.IsAsciiLetterOrDigit(c: x) || x is '_' or '-')) {
                yield return $"\"{at}\": the name may have letters, numbers, _ and - only";
            }
            if (recipe.width is < 1 or > 4096 || recipe.height is < 1 or > 4096) { yield return $"{at}: width and height have to be 1 to 4096"; }
            if (recipe.layers.Count is 0) { yield return $"{at}: there is no layer"; }
            foreach (LayerRecipe layer in recipe.layers) {
                if (layer.pieces_x is < 1 or > 256 || layer.pieces_y is < 1 or > 256) { yield return $"{at}: pieces_x and pieces_y have to be 1 to 256"; }
                if (!(layer.crop is > 0d and <= 1d)) { yield return $"{at}: crop has to be over 0, and 1 at the most"; }
                if (!(layer.alpha is >= 0f and <= 1f)) { yield return $"{at}: alpha has to be 0 to 1"; }
                if (layer.swing < 0) { yield return $"{at}: swing has to be 0 or more"; }
                foreach (string color in new[] { layer.primary, layer.secondary }.Where(predicate: x => !isColor(name: x) || x == "none")) { yield return $"{at}: there is no color \"{color}\""; }
                if (!isColor(name: layer.accent)) { yield return $"{at}: there is no color \"{layer.accent}\""; }
                if (recipe.tile && (layer.pieces_x % 2 is 1 || layer.pieces_y % 2 is 1 || layer.crop != 1d)) {
                    yield return $"{at}: with tile, pieces_x and pieces_y have to be even, and crop has to be 1";
                }
            }
        }

        static bool isColor(string name) { // The JSON file says "none", the code says None.
            return name == "none" || (name != nameof(Color.None) && Enum.GetNames<Color>().Contains(value: name));
        }
    }
}
