// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

namespace Latiso {
    /// <summary>
    /// Represents common classes.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Shortens the name of Dictionary to Map.
    /// </summary>
    /// <note>
    /// + Used in the Latiso namespace. <br/>
    /// </note>
    public class Map<K, V> : Dictionary<K, V> {
    }

    /// <summary>
    /// Represents changed event arguments.
    /// </summary>
    /// <note>
    /// + Used in the Latiso namespace. <br/>
    /// </note>
    public class EvtArgs : EventArgs {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        public EvtArgs(string name) {
            Name = name;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        public string Name { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Delegate

    /// <summary>
    /// Represents a changed event handler.
    /// </summary>
    /// <note>
    /// + Used in the Latiso namespace. <br/>
    /// </note>
    public delegate void Changed(object sender, EvtArgs e);
}
