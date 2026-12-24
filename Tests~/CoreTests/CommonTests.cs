// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using NUnit.Framework;

namespace Latiso {
    [TestFixture]
    public class MapTests {
        [Test(Description = "Behaves like a dictionary")]
        public void Map_ShouldBehaveLikeDictionary() {
            Map<string, int> map = new Map<string, int>();
            map.Add("Key1", 1);
            map.Add("Key2", 2);
            Assert.That(actual: map["Key1"], expression: Is.EqualTo(expected: 1));
            Assert.That(actual: map["Key2"], expression: Is.EqualTo(expected: 2));
            Assert.That(actual: map.ContainsKey("Key1"), expression: Is.True);
            Assert.That(actual: map.ContainsKey("Key2"), expression: Is.True);
            map.Remove("Key1");
            Assert.That(actual: map.ContainsKey("Key1"), expression: Is.False);
        }
    }

    [TestFixture]
    public class EvtArgsTests {
        [Test(Description = "Initializes name in constructor")]
        public void EvtArgs_Constructor_ShouldInitializeName() {
            string name = "TestEvent";
            EvtArgs evtArgs = new EvtArgs(name);
            Assert.That(actual: evtArgs.Name, expression: Is.EqualTo(expected: name));
        }
    }
}
