// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using static Latiso.Draw.Switch;

namespace Latiso.Draw {
    [TestFixture]
    public class SwitchTests {
        [Test(Description = "Cycles through indices with 5x5 grid")]
        public void NextTest1() {
            StartIndex(count_x: 5, count_y: 5);
            int value;
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  0
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  1
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  2
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  3
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  4
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  5
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  6
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  7
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  8
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  9
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); // 10
        }

        [Test(Description = "Cycles through indices with 4x4 grid")]
        public void NextTest2() {
            StartIndex(count_x: 4, count_y: 4);
            int value;
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  0
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  1
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  2
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  3
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  4
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  5
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  6
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  7
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  8
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 1)); //  9
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); // 10
        }

        [Test(Description = "Cycles through indices with 1x1 grid")]
        public void NextTest3() {
            StartIndex(count_x: 1, count_y: 1);
            int value;
            value = NextIndex(); Assert.That(actual: value, expression: Is.EqualTo(expected: 0)); //  0
        }
    }
}
