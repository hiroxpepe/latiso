// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Windows.Forms;

namespace Latiso.Win64 {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // internal Classes

    /// <summary>
    /// the application
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    static class Program {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        [STAThread]
        public static void Main() {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain());
        }
    }
}       
