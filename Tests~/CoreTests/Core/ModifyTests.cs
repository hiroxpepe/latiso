// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

namespace Latiso.Core {
    [TestFixture]
    public class ModifyTests {
        [Test(Description = "Sets and gets static properties")]
        public void Modify_StaticProperties_ShouldSetAndGetValues() {
            Modify.Range.Hue = 0.5f;
            Modify.Range.Saturation = 0.6f;
            Modify.Range.Value = 0.7f;
            Modify.Adjust.Saturation = 0.8f;
            Modify.Adjust.Value = 0.9f;
            Modify.Mode.Expand = true;
            Modify.Mode.Rock = false;
            Modify.Mode.Line = true;
            Modify.Pen.Alpha = 0.4f;
            Modify.Pen.Width = 2.0f;
            Assert.That(actual: Modify.Range.Hue, expression: Is.EqualTo(expected: 0.5f));
            Assert.That(actual: Modify.Range.Saturation, expression: Is.EqualTo(expected: 0.6f));
            Assert.That(actual: Modify.Range.Value, expression: Is.EqualTo(expected: 0.7f));
            Assert.That(actual: Modify.Adjust.Saturation, expression: Is.EqualTo(expected: 0.8f));
            Assert.That(actual: Modify.Adjust.Value, expression: Is.EqualTo(expected: 0.9f));
            Assert.That(actual: Modify.Mode.Expand, expression: Is.True);
            Assert.That(actual: Modify.Mode.Rock, expression: Is.False);
            Assert.That(actual: Modify.Mode.Line, expression: Is.True);
            Assert.That(actual: Modify.Pen.Alpha, expression: Is.EqualTo(expected: 0.4f));
            Assert.That(actual: Modify.Pen.Width, expression: Is.EqualTo(expected: 2.0f));
        }
    }
}
