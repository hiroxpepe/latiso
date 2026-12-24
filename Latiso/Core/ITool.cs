// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Latiso.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// Represents the tool interface.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public interface ITool {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        public void Draw(Point[] points);

        public void Draw(Point[] points, Color color);

        public void Fill(Point[] points);

        public void Fill(Point[] points, Color color);

        public void Fill(Point[] points, Color color, int layer_index);

        public void Fill(Point[] points, Color color, int layer_index, int cell_index);

        public void Fill(Point[] points, Color color, int layer_index, int cell_index, bool show_number);

        public void Write(int layer_index, float alpha = 1f, double angle = 0);
    }
}
