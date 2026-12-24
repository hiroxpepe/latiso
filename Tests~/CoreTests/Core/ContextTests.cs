// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

using System.Drawing;

namespace Latiso.Core {
    [TestFixture]
    public class ContextTests {
        [Test(Description = "Invokes OnDo event")]
        public void Context_Do_ShouldInvokeOnDoEvent() {
            Rectangle area = new Rectangle(0, 0, 256, 256);
            LayerSetting[] paramArray = {
                new LayerSetting(5, 0.5, "Red", "Blue", "Green", 0.8f, 10),
                new LayerSetting(6, 0.6, "Yellow", "Purple", "Orange", 0.9f, 15)
            };
            bool eventInvoked = false;
            Context.OnFinished += (sender, e) => {
                eventInvoked = true;
                Assert.That(actual: e.Name, expression: Is.EqualTo(expected: "file_path"));
            };
            bool result = Context.Do(area, paramArray, use_layer2: true);
            Assert.That(actual: result, expression: Is.True);
            Assert.That(actual: eventInvoked, expression: Is.True);
        }

        [Test(Description = "Throws exception for invalid rectangle")]
        public void Context_Do_ShouldThrowExceptionForInvalidRectangle() {
            Rectangle area = new Rectangle(-1, -1, -256, -256); // Invalid rectangle
            LayerSetting[] paramArray = {
                new LayerSetting(5, 0.5, "Red", "Blue", "Green", 0.8f, 10),
                new LayerSetting(6, 0.6, "Yellow", "Purple", "Orange", 0.9f, 15)
            };
            Assert.Throws<System.Exception>(code: () => Context.Do(area, paramArray, use_layer2: true));
        }

        [Test(Description = "Handles single layer")]
        public void Context_Do_ShouldHandleSingleLayer() {
            Rectangle area = new Rectangle(0, 0, 256, 256);
            LayerSetting[] paramArray = {
                new LayerSetting(5, 0.5, "Red", "Blue", "Green", 0.8f, 10),
                new LayerSetting(6, 0.6, "Yellow", "Purple", "Orange", 0.9f, 15)
            };
            bool result = Context.Do(area, paramArray, use_layer2: false);
            Assert.That(actual: result, expression: Is.True);
        }
    }
}
