// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using static Latiso.Core.Cut;

namespace Latiso.Core {
    [TestFixture]
    public class CutTests {
        [Test(Description = "Gets count X for default cut")]
        public void CountXTest1() {
            Cut ob = NewCutDefault();
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountX");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 3));
        }

        [Test(Description = "Gets count Y for default cut")]
        public void CountYTest1() {
            Cut ob = NewCutDefault();
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountY");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 3));
        }

        [Test(Description = "Gets count X for slice cut with zero slices")]
        public void CountXTest2() {
            Cut ob = NewCutBySlice(slice_count_x: 0, slice_count_y: 0);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountX");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 1));
        }

        [Test(Description = "Gets count Y for slice cut with zero slices")]
        public void CountYTest2() {
            Cut ob = NewCutBySlice(slice_count_x: 0, slice_count_y: 0);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountY");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 1));
        }

        [Test(Description = "Gets count X for slice cut with one slice")]
        public void CountXTest3() {
            Cut ob = NewCutBySlice(slice_count_x: 1, slice_count_y: 1);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountX");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 2));
        }

        [Test(Description = "Gets count Y for slice cut with one slice")]
        public void CountYTest3() {
            Cut ob = NewCutBySlice(slice_count_x: 1, slice_count_y: 1);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountY");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 2));
        }

        [Test(Description = "Gets count X for piece cut with zero pieces")]
        public void CountXTest4() {
            Cut ob = NewCutByPiece(piece_count_x: 0, piece_count_y: 0);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountX");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 0));
        }

        [Test(Description = "Gets count Y for piece cut with zero pieces")]
        public void CountYTest4() {
            Cut ob = NewCutByPiece(piece_count_x: 0, piece_count_y: 0);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountY");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 0));
        }

        [Test(Description = "Gets count X for piece cut with one piece")]
        public void CountXTest5() {
            Cut ob = NewCutByPiece(piece_count_x: 1, piece_count_y: 1);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountX");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 1));
        }

        [Test(Description = "Gets count Y for piece cut with one piece")]
        public void CountYTest5() {
            Cut ob = NewCutByPiece(piece_count_x: 1, piece_count_y: 1);
            object? result = new PrivateObject(ob: ob).Invoke(method_name: "getCountY");
            Assert.That(actual: result, expression: Is.EqualTo(expected: 1));
        }
    }
}
