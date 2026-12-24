// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Latiso.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the swing class.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Swing {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        int _low_x, _high_x, _low_y, _high_y;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Swing(int low_x, int high_x, int low_y, int high_y) {
            _low_x = low_x; _high_x = high_x;
            _low_y = low_y; _high_y = high_y;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public int LowX { get => -_low_x; }
        public int HighX { get => _high_x; }
        public int LowY { get => -_low_y; }
        public int HighY { get => _high_y; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Swing NewSwing(int low_x, int high_x, int low_y, int high_y) {
            return new(low_x, high_x, low_y, high_y);
        }

        public static Swing NewSwing(int low, int high) {
            return new(low_x: low, high_x: high, low_y: low, high_y: high);
        }

        public static Swing NewSwing(int value) {
            return new(low_x: value, high_x: value, low_y: value, high_y: value);
        }
    }
}
