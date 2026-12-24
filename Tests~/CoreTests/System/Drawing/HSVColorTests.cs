// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using static System.Drawing.Color;
using static System.Drawing.HSVColor;

namespace System.Drawing {
    [TestFixture]
    public class HSVColorTests {
        [Test(Description = "Red HSV: 355, 80, 100")]
        public void color_to_hsv_test1() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(255, 51, 68));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 355));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 100));
        }
        [Test(Description = "Orange HSV: 20, 80, 100")]
        public void color_to_hsv_test2() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(255, 119, 51));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 20));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 100));
        }
        [Test(Description = "Amber HSV: 45, 80, 100")]
        public void color_to_hsv_test3() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(255, 204, 51));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 45));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 100));
        }
        [Test(Description = "Yellow HSV: 60, 80, 100")]
        public void color_to_hsv_test4() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(255, 255, 51));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 60));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 100));
        }
        [Test(Description = "Lime HSV: 80, 80, 100")]
        public void color_to_hsv_test5() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(187, 255, 51));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 100));
        }
        [Test(Description = "Green HSV: 135, 80, 80")]
        public void color_to_hsv_test6() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(40, 204, 81));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 135));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 80));
        }
        [Test(Description = "Turquoise HSV: 180, 80, 70")]
        public void color_to_hsv_test7() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(35, 179, 179));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 180));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 70));
        }
        [Test(Description = "Azure HSV: 210, 80, 95")]
        public void color_to_hsv_test8() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(48, 145, 243));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 210));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 95));
        }
        [Test(Description = "Blue HSV: 240, 80, 100")]
        public void color_to_hsv_test9() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(51, 51, 255));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 240));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 100));
        }
        [Test(Description = "Purple HSV: 270, 80, 90")]
        public void color_to_hsv_test10() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(138, 46, 230));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 270));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 90));
        }
        [Test(Description = "Magenta HSV: 300, 80, 85")]
        public void color_to_hsv_test11() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(217, 43, 217));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 300));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 85));
        }
        [Test(Description = "Rose HSV: 330, 80, 95")]
        public void color_to_hsv_test12() {
            (float hue, float saturation, float value) = ToHSVForTest(color: FromArgb(243, 48, 145));
            Assert.That(actual: ToDegree(float_value: hue), expression: Is.EqualTo(expected: 330));
            Assert.That(actual: ToPercentage(float_value: saturation), expression: Is.EqualTo(expected: 80));
            Assert.That(actual: ToPercentage(float_value: value), expression: Is.EqualTo(expected: 95));
        }
        [Test(Description = "Red RGB: 255, 51, 68")]
        public void hsv_to_color_test1() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 355),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 100)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 68).Within(amount: 1.0f));
        }
        [Test(Description = "Orange RGB: 255, 119, 51")]
        public void hsv_to_color_test2() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 20),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 100)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 119).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
        }
        [Test(Description = "Amber RGB: 255, 204, 51")]
        public void hsv_to_color_test3() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 45),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 100)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 204).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
        }
        [Test(Description = "Yellow RGB: 255, 255, 51")]
        public void hsv_to_color_test4() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 60),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 100)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
        }
        [Test(Description = "Lime RGB: 187, 255, 51")]
        public void hsv_to_color_test5() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 80),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 100)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 187).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
        }
        [Test(Description = "Green RGB: 40, 204, 81")]
        public void hsv_to_color_test6() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 135),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 80)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 40).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 204).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 81).Within(amount: 1.0f));
        }
        [Test(Description = "Turquoise RGB: 35, 179, 179")]
        public void hsv_to_color_test7() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 180),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 70)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 35).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 179).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 179).Within(amount: 1.0f));
        }
        [Test(Description = "Azure RGB: 48, 145, 243")]
        public void hsv_to_color_test8() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 210),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 95)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 48).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 145).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 243).Within(amount: 1.0f));
        }
        [Test(Description = "Blue RGB: 51, 51, 255")]
        public void hsv_to_color_test9() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 240),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 100)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 51).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 255).Within(amount: 1.0f));
        }
        [Test(Description = "Purple RGB: 138, 46, 230")]
        public void hsv_to_color_test10() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 270),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 90)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 138).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 46).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 230).Within(amount: 1.0f));
        }
        [Test(Description = "Magenta RGB: 217, 43, 217")]
        public void hsv_to_color_test11() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 300),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 85)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 217).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 43).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 217).Within(amount: 1.0f));
        }
        [Test(Description = "Rose RGB: 243, 48, 145")]
        public void hsv_to_color_test12() {
            Color color = FromHSVForTest(
                hue: FromDegree(degree: 330),
                saturation: FromPercentage(percentage: 80),
                value: FromPercentage(percentage: 95)
            );
            Assert.That(actual: color.R, expression: Is.EqualTo(expected: 243).Within(amount: 1.0f));
            Assert.That(actual: color.G, expression: Is.EqualTo(expected: 48).Within(amount: 1.0f));
            Assert.That(actual: color.B, expression: Is.EqualTo(expected: 145).Within(amount: 1.0f));
        }
    }
}
