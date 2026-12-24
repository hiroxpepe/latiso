// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

namespace Latiso.CLI {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the settings of one picture. The names are the keys of the JSON file.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    [Serializable]
    public class Recipe {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public string name { get; set; } = string.Empty;
        public int width { get; set; } = 256;
        public int height { get; set; } = 256;
        public int seed { get; set; } = 1;

        /// <summary>
        /// The right edge goes together with the left one, and the lower edge with the upper one.
        /// </summary>
        public bool tile { get; set; } = false;

        public bool line { get; set; } = false;

        /// <summary>
        /// The range goes one way only, from 0 to the value.
        /// </summary>
        public bool expand { get; set; } = false;

        public float range_hue { get; set; } = 0f;
        public float range_saturation { get; set; } = 0f;
        public float range_value { get; set; } = 0f;
        public float adjust_saturation { get; set; } = 0f;
        public float adjust_value { get; set; } = 0f;
        public List<LayerRecipe> layers { get; set; } = new();
    }

    /// <summary>
    /// Represents the settings of one layer. These are the ones the window has.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    [Serializable]
    public class LayerRecipe {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public int pieces_x { get; set; } = 8;
        public int pieces_y { get; set; } = 8;
        public double crop { get; set; } = 1d;
        public string primary { get; set; } = string.Empty;
        public string secondary { get; set; } = string.Empty;
        public string accent { get; set; } = "none";
        public float alpha { get; set; } = 1f;
        public int swing { get; set; } = 0;
    }
}
