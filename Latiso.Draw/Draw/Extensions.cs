// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Drawing;
using Latiso.Core;

namespace Latiso.Draw {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// generic extension method
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class Extensions {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// creates a Face object by the rectangle.
        /// </summary>
        public static Face NewFace(Rectangle area, Cut cut, double crop = 1d) {
            return Face.NewFace(width: area.Width, height: area.Height, cut: cut, crop: crop);
        }
    }
}
