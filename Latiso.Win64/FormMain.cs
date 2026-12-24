// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Latiso.Win64.Properties;

namespace Latiso.Win64 {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// main form.
    /// </summary>
    /// <company>STUDIO MeowToon</company>
    /// <author>Hiroyuki Adachi</author>
    public partial class FormMain : Form {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const int LAYER_1 = 0;
        const int LAYER_2 = 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        Rectangle _area;
        LayerSetting[] _setting_list;
        int _layer_index;
        Image _view_image;
        readonly string? _folder_path;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// default constructor.
        /// </summary>
        public FormMain() {
            InitializeComponent();
            setFields();
            _label_layer1.ForeColor = System.Drawing.Color.Lime;
            _comboBox_primary.DrawMode = DrawMode.OwnerDrawFixed;
            _comboBox_secondary.DrawMode = DrawMode.OwnerDrawFixed;
            _comboBox_accent.DrawMode = DrawMode.OwnerDrawFixed;
            _comboBox_language.DrawMode = DrawMode.OwnerDrawFixed;
            _folder_path = Path.GetDirectoryName(Application.ExecutablePath);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// The number in _numericUpDown_width was changed.
        /// </summary>
        void onWidthChanged(object sender, EventArgs e) {
            _area.Width = (int) _numericUpDown_width.Value;
        }

        /// <summary>
        /// The number in _numericUpDown_height was changed.
        /// </summary>
        void onHeightChanged(object sender, EventArgs e) {
            _area.Height = (int) _numericUpDown_height.Value;
        }

        /// <summary>
        /// The number in _numericUpDown_hue_range was changed.
        /// </summary>
        void onRangeHueChanged(object sender, EventArgs e) {
            Modify.Range.Hue = (float) _numericUpDown_range_hue.Value;
        }

        /// <summary>
        /// The number in _numericUpDown_saturation_range was changed.
        /// </summary>
        void onRangeSaturationChanged(object sender, EventArgs e) {
            Modify.Range.Saturation = (float) _numericUpDown_range_saturation.Value;
        }

        /// <summary>
        /// The number in _numericUpDown_value_range was changed.
        /// </summary>
        void onRangeValueChanged(object sender, EventArgs e) {
            Modify.Range.Value = (float) _numericUpDown_range_value.Value;
        }

        /// <summary>
        /// The number in _numericUpDown_adjust_saturation was changed.
        /// </summary>
        void onAdjustSaturationChanged(object sender, EventArgs e) {
            Modify.Adjust.Saturation = (float) _numericUpDown_adjust_saturation.Value;
        }

        /// <summary>
        /// The number in _numericUpDown_adjust_value was changed.
        /// </summary>
        void onAdjustValueChanged(object sender, EventArgs e) {
            Modify.Adjust.Value = (float) _numericUpDown_adjust_value.Value;
        }

        /// <summary>
        /// The mark in _checkBox_expand_mode was changed.
        /// </summary>
        void onModeExpandChanged(object sender, EventArgs e) {
            Modify.Mode.Expand = _checkBox_mode_expand.Checked;
            // initialize the value.
            _numericUpDown_range_hue.Value = 0;
            _numericUpDown_range_saturation.Value = 0;
            _numericUpDown_range_value.Value = 0;
            // reset the maximum and minimum range value.
            if (Modify.Mode.Expand) {
                _numericUpDown_range_hue.Maximum = 0.3m;
                _numericUpDown_range_saturation.Maximum = 0.3m;
                _numericUpDown_range_value.Maximum = 0.3m;
                _numericUpDown_range_hue.Minimum = -0.3m;
                _numericUpDown_range_saturation.Minimum = -0.3m;
                _numericUpDown_range_value.Minimum = -0.3m;
            } else {
                _numericUpDown_range_hue.Maximum = 0.25m;
                _numericUpDown_range_saturation.Maximum = 0.25m;
                _numericUpDown_range_value.Maximum = 0.25m;
                _numericUpDown_range_hue.Minimum = 0m;
                _numericUpDown_range_saturation.Minimum = 0m;
                _numericUpDown_range_value.Minimum = 0m;
            }
        }

        /// <summary>
        /// The mark in _checkBox_mode_rock was changed.
        /// </summary>
        void onModeRockChanged(object sender, EventArgs e) {
            Modify.Mode.Rock = _checkBox_mode_rock.Checked;
            // initialize the value.
            _numericUpDown_adjust_saturation.Value = 0;
            _numericUpDown_adjust_value.Value = 0;
            // reset the maximum and minimum adjust value.
            if (Modify.Mode.Rock) {
                _numericUpDown_adjust_saturation.Maximum = 0m;
                _numericUpDown_adjust_value.Maximum = 0m;
                _numericUpDown_adjust_saturation.Minimum = -0.75m;
                _numericUpDown_adjust_value.Minimum = -0.75m;
                _numericUpDown_adjust_saturation.Value = -0.5m;
                _numericUpDown_adjust_value.Value = -0.5m;
            } else {
                _numericUpDown_adjust_saturation.Maximum = 0.25m;
                _numericUpDown_adjust_value.Maximum = 0.25m;
                _numericUpDown_adjust_saturation.Minimum = -0.25m;
                _numericUpDown_adjust_value.Minimum = -0.25m;
            }
        }

        /// <summary>
        /// The mark in _checkBox_mode_line was changed.
        /// </summary>
        void onModeLineChanged(object sender, EventArgs e) {
            Modify.Mode.Line = _checkBox_mode_line.Checked;
        }

        /// <summary>
        /// The button _button_layer1 was pressed.
        /// </summary>
        void onLayer1Pressed(object sender, EventArgs e) {
            if (_layer_index is not LAYER_1) {
                bool result = saveLayer(index: _layer_index);
                if (!result) { return; }
                switchLayerIndex();
                loadLayer(index: _layer_index);
                _comboBox_accent.Enabled = true;
            }
        }

        /// <summary>
        /// The button _button_layer2 was pressed.
        /// </summary>
        void onLayer2Pressed(object sender, EventArgs e) {
            if (_layer_index is not LAYER_2) {
                bool result = saveLayer(index: _layer_index);
                if (!result) { return; }
                switchLayerIndex();
                loadLayer(index: _layer_index);
                _comboBox_accent.Enabled = false;
            }
        }

        /// <summary>
        /// The button _button_write was pressed.
        /// </summary>
        void onWritePressed(object sender, EventArgs e) {
            bool result = saveLayer(index: _layer_index);
            if (!result) { return; }
            write();
        }

        /// <summary>
        /// One line of _comboBox_primary is to be drawn.
        /// </summary>
        void onPrimaryDrawing(object sender, DrawItemEventArgs e) {
            if (e.Index == -1) { return; }
            // gets a color icon image.
            Image image = getColorImage(e: e);
            // draw combobox items by owner-draw.
            drawBoxItem(box: _comboBox_primary, e: e, image: image);
        }

        /// <summary>
        /// One line of _comboBox_secondary is to be drawn.
        /// </summary>
        void onSecondaryDrawing(object sender, DrawItemEventArgs e) {
            if (e.Index == -1) { return; }
            // gets a color icon image.
            Image image = getColorImage(e: e);
            // draw combobox items by owner-draw.
            drawBoxItem(box: _comboBox_secondary, e: e, image: image);
        }

        /// <summary>
        /// One line of _comboBox_accent is to be drawn.
        /// </summary>
        void onAccentDrawing(object sender, DrawItemEventArgs e) {
            if (e.Index == -1) { return; }
            // gets a color icon image.
            Image image = getColorImage(e: e);
            // draw combobox items by owner-draw.
            drawBoxItem(box: _comboBox_accent, e: e, image: image);
        }

        /// <summary>
        /// One line of _comboBox_language is to be drawn.
        /// </summary>
        void onLanguageDrawing(object sender, DrawItemEventArgs e) {
            if (e.Index == -1) { return; }
            // gets a language icon image.
            Image image = getLanguageImage(e: e);
            // draw combobox items by owner-draw.
            drawBoxItem(box: _comboBox_language, e: e, image: image);
        }

        /// <summary>
        /// Another line of _comboBox_language was taken.
        /// </summary>
        void onLanguageChanged(object sender, EventArgs e) {
            switch (_comboBox_language.Text) {
                case "日本語":
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo(name: "ja");
                    break;
                case "English":
                default:
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo(name: string.Empty);
                    break;
            }
            // changes language.
            changeLanguage();
        }

        /// <summary>
        /// initializes fields.
        /// </summary>
        void setFields() {
            // default size.
            _area = new(x: 0, y: 0, width: 256, height: 256);
            // layers are two.
            _setting_list = new LayerSetting[2];
            // defines init params.
            string[] layer1 = {"7", "0.9", "Green", "Lime", "Yellow", "1.0", "10"};
            string[] layer2 = {"6", "0.9", "Lime", "Yellow", "none", "0.475", "20"};
            string[][] layers = {layer1, layer2};
            // sets init params.
            for (int i = 0; i < 2; i++) {
                _setting_list[i] = new LayerSetting(
                    piece_count: int.Parse(layers[i][0]), 
                    crop: double.Parse(layers[i][1]), 
                    primary: layers[i][2], 
                    secondary: layers[i][3], 
                    accent: layers[i][4], 
                    alpha: float.Parse(layers[i][5]),
                    swing: int.Parse(layers[i][6])
                );
            }
            // sets layer index.
            _layer_index = 0;
            // sets init params to controls
            _numericUpDown_piece_count.Value = int.Parse(layers[0][0]);
            _numericUpDown_crop.Value = (decimal) double.Parse(layers[0][1]);
            _comboBox_primary.Text = layers[0][2];
            _comboBox_secondary.Text = layers[0][3];
            _comboBox_accent.Text = layers[0][4];
            _numericUpDown_alpha.Value = (decimal) float.Parse(layers[0][5]);
            _numericUpDown_swing.Value = int.Parse(layers[0][6]);
        }

        /// <summary>
        /// saves layer params of the index.
        /// </summary>
        bool saveLayer(int index) {
            try {
                _setting_list[index] = new LayerSetting(
                    piece_count: (int) _numericUpDown_piece_count.Value, 
                    crop: (double) _numericUpDown_crop.Value, 
                    primary: _comboBox_primary.Text, 
                    secondary: _comboBox_secondary.Text, 
                    accent: _comboBox_accent.Text, 
                    alpha: (float) _numericUpDown_alpha.Value,
                    swing: (int) _numericUpDown_swing.Value
                );
                return true;
            }
            catch (Exception ex) {
                MessageBox.Show(text: ex.Message, caption: "Error", buttons: MessageBoxButtons.OK, icon: MessageBoxIcon.Stop);
                return false;
            }
        }

        /// <summary>
        /// loads layer params of the index.
        /// </summary>
        bool loadLayer(int index) {
            try {
                _numericUpDown_piece_count.Value = _setting_list[index].PieceCount;
                _numericUpDown_crop.Value = (decimal) _setting_list[index].Crop;
                _comboBox_primary.Text = _setting_list[index].Primary;
                _comboBox_secondary.Text = _setting_list[index].Secondary;
                _comboBox_accent.Text = _setting_list[index].Accent;
                _numericUpDown_alpha.Value = (decimal) _setting_list[index].Alpha;
                _numericUpDown_swing.Value = _setting_list[index].Swing;
                return true;
            }
            catch (Exception ex) {
                MessageBox.Show(text: ex.Message, caption: "Error", buttons: MessageBoxButtons.OK, icon: MessageBoxIcon.Stop);
                return false;
            }
        }

        /// <summary>
        /// writes an image.
        /// </summary>
        bool write() {
            try {
                Context.OnFinished += (object sent, EvtArgs e) => {
                    using FileStream file_stream = new(
                        path: (string) sent, 
                        mode: FileMode.Open, 
                        access: FileAccess.Read
                    );
                    _view_image?.Dispose();
                    _view_image = Image.FromStream(stream: file_stream);
                    _pictureBox_view.Image = _view_image;
                };
                return Context.Do(area: _area, setting_list: _setting_list, use_layer2: _checkBox_layer2.Checked);
            }
            catch (Exception ex) {
                MessageBox.Show(text: ex.Message, caption: "Error", buttons: MessageBoxButtons.OK, icon: MessageBoxIcon.Stop);
                return false;
            }
        }

        /// <summary>
        /// switches layer index.
        /// </summary>
        void switchLayerIndex() {
            if (_layer_index == LAYER_1) {
                _layer_index = LAYER_2;
                _label_layer1.ForeColor = System.Drawing.Color.Gray;
                _label_layer2.ForeColor = System.Drawing.Color.Lime;
            }
            else if (_layer_index == LAYER_2) {
                _layer_index = LAYER_1;
                _label_layer2.ForeColor = System.Drawing.Color.Gray;
                _label_layer1.ForeColor = System.Drawing.Color.Lime;
            }
        }

        /// <summary>
        /// changes language.
        /// </summary>
        void changeLanguage() {
            Text = Resources.FormMain_Text;
            _groupBox_layer.Text = Resources._groupBox_layer_Text;
            _groupBox_rect.Text = Resources._groupBox_rect_Text;
            _groupBox_view.Text = Resources._groupBox_view_Text;
            _groupBox_modify.Text = Resources._groupBox_modify_Text;
            _groupBox_line.Text = Resources._groupBox_line_Text;
            _label_width.Text = Resources._label_width_Text;
            _label_height.Text = Resources._label_height_Text;
            _label_piece_count.Text = Resources._label_piece_count_Text;
            _label_crop.Text = Resources._label_crop_Text;
            _label_primary.Text = Resources._label_primary_Text;
            _label_secondary.Text = Resources._label_secondary_Text;
            _label_accent.Text = Resources._label_accent_Text;
            _label_alpha.Text = Resources._label_alpha_Text;
            _label_swing.Text = Resources._label_swing_Text;
            _label_language.Text = Resources._label_language_Text;
            _label_range_hue.Text = Resources._label_range_hue_Text;
            _label_range_saturation.Text = Resources._label_range_saturation_Text;
            _label_range_value.Text = Resources._label_range_value_Text;
            _label_adjust_saturation.Text = Resources._label_adjust_saturation_Text;
            _label_adjust_value.Text = Resources._label_adjust_value_Text;
            _label_pen_width.Text = Resources._label_pen_width_Text;
            _label_pen_alpha.Text = Resources._label_pen_alpha_Text;
            _button_write.Text = Resources._button_write_Text;
            _button_layer1.Text = Resources._button_layer1_Text;
            _button_layer2.Text = Resources._button_layer2_Text;
            _checkBox_layer2.Text = Resources._checkBox_layer2_Text;
            _checkBox_mode_expand.Text = Resources._checkBox_mode_expand_Text;
            _checkBox_mode_rock.Text = Resources._checkBox_mode_rock_Text;
            _checkBox_mode_line.Text = Resources._checkBox_mode_line_Text;
        }

        /// <summary>
        /// gets a color icon image.
        /// </summary>
        Image getColorImage(DrawItemEventArgs e) {
            Image image = e.Index switch {
                1 => Image.FromFile(filename: $"{_folder_path}\\Resources\\red_icon.png"),
                2 => Image.FromFile(filename: $"{_folder_path}\\Resources\\orange_icon.png"),
                3 => Image.FromFile(filename: $"{_folder_path}\\Resources\\amber_icon.png"),
                4 => Image.FromFile(filename: $"{_folder_path}\\Resources\\yellow_icon.png"),
                5 => Image.FromFile(filename: $"{_folder_path}\\Resources\\lime_icon.png"),
                6 => Image.FromFile(filename: $"{_folder_path}\\Resources\\green_icon.png"),
                7 => Image.FromFile(filename: $"{_folder_path}\\Resources\\turquoise_icon.png"),
                8 => Image.FromFile(filename: $"{_folder_path}\\Resources\\azure_icon.png"),
                9 => Image.FromFile(filename: $"{_folder_path}\\Resources\\blue_icon.png"),
                10 => Image.FromFile(filename: $"{_folder_path}\\Resources\\purple_icon.png"),
                11 => Image.FromFile(filename: $"{_folder_path}\\Resources\\magenta_icon.png"),
                12 => Image.FromFile(filename: $"{_folder_path}\\Resources\\rose_icon.png"),
                13 => Image.FromFile(filename: $"{_folder_path}\\Resources\\black_icon.png"),
                14 => Image.FromFile(filename: $"{_folder_path}\\Resources\\white_icon.png"),
                _ => Image.FromFile(filename: $"{_folder_path}\\Resources\\none_icon.png"),
            };
            return image;
        }

        /// <summary>
        /// gets a language icon image.
        /// </summary>
        Image getLanguageImage(DrawItemEventArgs e) {
            Image image = e.Index switch {
                1 => Image.FromFile(filename: $"{_folder_path}\\Resources\\japanese_icon.png"),
                _ => Image.FromFile(filename: $"{_folder_path}\\Resources\\english_icon.png"),
            };
            return image;
        }

        /// <summary>
        /// draw combobox items by owner-draw.
        /// </summary>
        void drawBoxItem(ComboBox box, DrawItemEventArgs e, Image image) {
            // draw background color.
            e.DrawBackground();
            // draw an icon image.
            e.Graphics.DrawImage(image: image, x: e.Bounds.X, y: e.Bounds.Y + 2);
            // draw a text.
            e.Graphics.DrawString(
                s: box.Items[e.Index].ToString(),
                font: new Font(familyName: box.Items[e.Index].ToString(), emSize: 10),
                brush: new SolidBrush(color: System.Drawing.Color.Black),
                x: e.Bounds.X + (image.Width / 2),
                y: e.Bounds.Y
            );
            // draw the focused rectangle.
            e.DrawFocusRectangle();
            // disposes the icon image.
            image.Dispose();
        }
    }
}
