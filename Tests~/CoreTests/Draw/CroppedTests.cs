// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using System.Drawing;
using static Latiso.Draw.Cropped;

namespace Latiso.Draw {
    [TestFixture]
    public class CroppedTests {
        [Test(Description = "Handles same rectangle")]
        public void sliceTest1() {
            Rectangle source = new(x: 0, y: 0, width: 256, height: 256);
            Rectangle target = new(x: 0, y: 0, width: 256, height: 256);
            Cropped ob = NewCropped(source: source, target: target);
            Rectangle result = ob.Do();
            Rectangle expected = new(x: 0, y: 0, width: 256, height: 256);
            Assert.That(actual: result, expression: Is.EqualTo(expected: expected));
        }

        [Test(Description = "Crops destination by source")]
        public void sliceTest2() {
            Rectangle source = new(x: 0, y: 0, width: 256, height: 256);
            Rectangle target = new(x: 0, y: 0, width: 384, height: 384);
            Cropped ob = NewCropped(source: source, target: target);
            Rectangle result = ob.Do();
            Rectangle expected = new(x: 64, y: 64, width: 256, height: 256);
            Assert.That(actual: result, expression: Is.EqualTo(expected: expected));
        }
    }
}
