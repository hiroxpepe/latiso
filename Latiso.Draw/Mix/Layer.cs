// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Drawing;
using Latiso.Core;

namespace Latiso.Mix {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Provides the Layer class for mixing operations.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Layer : ILayer {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        Bitmap? _image;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Initializes a Layer object with a bitmap.
        /// </summary>
        Layer(Bitmap? image) {
            _image = image;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Creates a new Layer object with specified dimensions and cut.
        /// </summary>
        public static Layer NewLayer(int width, int height, Cut cut) {
            return null; // new(width, height, cut);
        }
    }
}
