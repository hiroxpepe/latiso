// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using static System.Math;

namespace System.Drawing {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Represents the HSVColor class.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public static class HSVColor {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        public static Color ToColor(Color color, float modifying_hue = 0f, float modifying_saturation = 0f, float modifying_value = 0f) {
            (float hue, float saturation, float value) = toHSV(color: color);
            Color modified_color = fromHSV(
                hue: hue += modifying_hue, 
                saturation: saturation += modifying_saturation, 
                value: value += modifying_value
            );
            return modified_color;
        }

        /// <summary>
        /// Converts to range 0 to 360.
        /// </summary>
        public static int ToDegree(float float_value) {
            if (float_value < 0.0f || float_value > 1.0f) {
                throw new ArgumentException("The argument must be in the range 0 to 1.0f.");
            }
            int degree = (int) Round(float_value * 360.0f);
            return degree;
        }

        /// <summary>
        /// Converts to range 0 to 100.
        /// </summary>
        public static int ToPercentage(float float_value) {
            if (float_value < 0.0f || float_value > 1.0f) {
                throw new ArgumentException("The argument must be in the range 0 to 1.0f.");
            }
            int percentage = (int) (float_value * 100.0f);
            return percentage;
        }

        /// <summary>
        /// Converts from range 0 to 360 to a float value.
        /// </summary>
        public static float FromDegree(int degree) {
            if (degree < 0 || degree > 360) {
                throw new ArgumentException("The argument must be in the range 0 to 360.");
            }
            float float_value = degree / 360.0f;
            return float_value;
        }

        /// <summary>
        /// Converts from range 0 to 100 to a float value.
        /// </summary>
        public static float FromPercentage(int percentage) {
            if (percentage < 0 || percentage > 100) {
                throw new ArgumentException("The argument must be in the range 0 to 100.");
            }
            float float_value = percentage / 100.0f;
            return float_value;
        }

        /// <summary>
        /// Provides functionality for test.
        /// </summary>
        public static (float hue, float saturation, float value) ToHSVForTest(Color color) {
            return toHSV(color: color);
        }

        /// <summary>
        /// Provides functionality for test.
        /// </summary>
        public static Color FromHSVForTest(float hue, float saturation, float value) {
            return fromHSV(hue: hue, saturation: saturation, value: value);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Converts Color to HSV.
        /// </summary>
        static (float hue, float saturation, float value) toHSV(Color color) {
            // Converts RGB values to range 0 to 1.
            float red = color.R / 255.0f;
            float green = color.G / 255.0f;
            float blue = color.B / 255.0f;
            // Gets the maximum and minimum RGB value.
            float high = Max(val1: red, val2: Max(val1: green, val2: blue));
            float low = Min(val1: red, val2: Min(val1: green, val2: blue));
            // Hue calculation.
            float hue = 0; // Initialization.
            float gap = high - low; // Gets the difference used for hue calculation.
            // Calculates hue if maximum and minimum values are different.
            if (high != low) {
                // When red is the maximum.
                if (high == red) {
                    hue = (green - blue) / gap + (green < blue ? 6 : 0); // Calculates the hue of red.
                }
                // When green is the maximum.
                else if (high == green) {
                    hue = (blue - red) / gap + 2; // Calculates the hue of green.
                }
                // When blue is the maximum.
                else {
                    hue = (red - green) / gap + 4; // Calculates the hue of blue.
                }
                hue /= 6; // Normalizes hue.
            }
            // Saturation calculation.
            float saturation = high == 0 ? 0 : gap / high;
            // Value calculation.
            float value = high;
            // Returns calculation results.
            return (hue, saturation, value);
        }

        /// <summary>
        /// Converts HSV to Color.
        /// </summary>
        static Color fromHSV(float hue, float saturation, float value) {
            hue = (hue % 1.0f + 1.0f) % 1.0f; // Constrains hue to the range 0 to 1.
            saturation = Max(val1: 0.0f, val2: Min(val1: 1.0f, val2: saturation)); // Constrains saturation to range 0 to 1.
            value = Max(val1: 0.0f, val2: Min(val1: 1.0f, val2: value)); // Constrains value to the range 0 to 1.
            // Divides the hue into 6 equal parts and gets the standard value of the corresponding color.
            int part = (int) (hue * 6) % 6;
            // Calculates the decimal part.
            float rest = hue * 6 - part;
            // Multiplies the brightness by 255 and converts it to an integer.
            value *= 255;
            int upper = (int) Round(value: value, mode: MidpointRounding.ToEven);
            // Calculates each ingredient.
            int lower = (int) Round(value: value * (1.0f - saturation), mode: MidpointRounding.ToEven);
            int down = (int) Round(value: value * (1.0f - rest * saturation), mode: MidpointRounding.ToEven);
            int up = (int) Round(value: value * (1.0f - (1.0f - rest) * saturation), mode: MidpointRounding.ToEven);
            // Calculates each RGB component based on hue and returns a color object.
            switch (part) {
                case 0: return Color.FromArgb(alpha: 255, red: upper, green: up, blue: lower);
                case 1: return Color.FromArgb(alpha: 255, red: down, green: upper, blue: lower);
                case 2: return Color.FromArgb(alpha: 255, red: lower, green: upper, blue: up);
                case 3: return Color.FromArgb(alpha: 255, red: lower, green: down, blue: upper);
                case 4: return Color.FromArgb(alpha: 255, red: up, green: lower, blue: upper);
                case 5: return Color.FromArgb(alpha: 255, red: upper, green: lower, blue: down);
                default: return Color.Black;
            }
        }
    }
}
