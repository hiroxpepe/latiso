// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Latiso.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// edge class
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public class Edge {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        float _length;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        protected Edge(int length) {
            _length = (float) length;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public float Length { get => _length; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Edge NewEdge(int length) {
            return new(length);
        }
    }

    public class Width : Edge {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Width(int length) : base(length) {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Edge NewWidth(int length) {
            return new Width(length: length);
        }
    }

    public class Height : Edge {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        Height(int length) : base(length) {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Edge NewHeight(int length) {
            return new Height(length: length);
        }
    }
}
