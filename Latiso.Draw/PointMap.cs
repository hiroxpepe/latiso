// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Linq;
using System.Drawing;
using TexPoint = Latiso.Core.Point;

namespace Latiso {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Provides utility methods for the application.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class PointMap {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Maps an array of TexPoint objects to an array of PointF objects.
        /// </summary>
        public static PointF[] MapPoints(TexPoint[] points) {
            return points.Select(selector: x => new PointF(x: x.X, y: x.Y)).ToArray();
        }

        /// <summary>
        /// Maps a single TexPoint object to a PointF object.
        /// </summary>
        public static PointF MapPoint(TexPoint point) {
            return new(x: point.X, y: point.Y);
        }
    }
}
