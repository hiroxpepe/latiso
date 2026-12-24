// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

namespace Latiso {
    [TestFixture]
    public class SampleTests {
        [Test(Description = "Runs the sample")]
        public void ExecuteTest() {
            Sample.Run();
        }
    }
}
