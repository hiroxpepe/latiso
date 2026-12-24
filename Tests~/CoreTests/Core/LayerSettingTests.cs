// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using System;

namespace Latiso.Core {
    [TestFixture]
    public class LayerSettingTests {
        [Test(Description = "Initializes properties in constructor")]
        public void Param_Constructor_ShouldInitializeProperties() {
            int pieceCount = 5;
            double crop = 0.5;
            string primary = "Red";
            string secondary = "Blue";
            string accent = "Green";
            float alpha = 0.8f;
            int swing = 10;
            LayerSetting param = new LayerSetting(pieceCount, crop, primary, secondary, accent, alpha, swing);
            Assert.That(actual: param.PieceCount, expression: Is.EqualTo(expected: pieceCount));
            Assert.That(actual: param.Crop, expression: Is.EqualTo(expected: crop));
            Assert.That(actual: param.Primary, expression: Is.EqualTo(expected: primary));
            Assert.That(actual: param.Secondary, expression: Is.EqualTo(expected: secondary));
            Assert.That(actual: param.Accent, expression: Is.EqualTo(expected: accent));
            Assert.That(actual: param.Alpha, expression: Is.EqualTo(expected: alpha));
            Assert.That(actual: param.Swing, expression: Is.EqualTo(expected: swing));
        }

        [Test(Description = "Throws exception for invalid values in constructor")]
        public void Param_Constructor_ShouldThrowExceptionForInvalidValues() {
            int pieceCount = -1; // Invalid value
            double crop = -0.5;  // Invalid value
            string primary = ""; // Invalid value
            string secondary = ""; // Invalid value
            string accent = ""; // Invalid value
            float alpha = -0.8f; // Invalid value
            int swing = -10; // Invalid value
            Assert.Throws<ArgumentException>(code: () => new LayerSetting(pieceCount, crop, primary, secondary, accent, alpha, swing));
        }
    }
}
