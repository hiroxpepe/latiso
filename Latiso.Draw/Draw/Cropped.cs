// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Drawing;

namespace Latiso.Draw {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the cropping class.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Cropped {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        Rectangle _source, _target;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Cropped(Rectangle source, Rectangle target) {
            _source = source; _target = target;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Cropped NewCropped(Rectangle source, Rectangle target) {
            return new(source: source, target: target);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        public Rectangle Do() {
            // Checks the point is zero.
            Point zero_point = new(x: 0, y: 0);
            if (_source.Location != zero_point && _target.Location != zero_point) {
                throw new ArgumentException(message: "Point must be zero.", paramName: nameof(Do));
            }
            // Checks dest is bigger than src.
            if (_target.Width < _source.Width || _target.Height < _source.Height) {
                throw new ArgumentException(message: "Dest must be bigger than src.", paramName: nameof(Do));
            }
            return cropping();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// cropping the dest rectangle by the src rectangle.
        /// </summary>
        Rectangle cropping() {
            // calculates cropped dimensions.
            int cropped_width = _target.Width - _source.Width;
            int cropped_height = _target.Height - _source.Height;
            // Calculates cropped position.
            int cropped_x = cropped_width / 2;
            int cropped_y = cropped_height / 2;
            // Returns the cropped rectangle.
            return new Rectangle(
                location: new Point(x: cropped_x, y: cropped_y), 
                size: new Size(width: _source.Width, height: _source.Height)
            );
        }
    }
}
