// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.IO;

using NUnit.Framework;

namespace Latiso.CLI {
    /// <summary>
    /// Tests of the command line.
    /// </summary>
    [TestFixture]
    public class ProgramTests {

        string _dir = string.Empty;

        [SetUp]
        public void SetUp() {
            _dir = Path.Combine(path1: TestContext.CurrentContext.WorkDirectory, path2: TestContext.CurrentContext.Test.ID);
            Directory.CreateDirectory(path: _dir);
        }

        string write(string text) {
            string path = Path.Combine(path1: _dir, path2: "recipes.json");
            File.WriteAllText(path: path, contents: text);
            return path;
        }

        [Test]
        public void Run_TwoRecipes_MakesTwoFiles() {
            string path = write(text: "[{\"name\":\"a\",\"layers\":[{\"primary\":\"Red\",\"secondary\":\"Blue\"}]},{\"name\":\"b\",\"layers\":[{\"primary\":\"Lime\",\"secondary\":\"Green\"}]}]");
            StringWriter said = new();
            Assert.That(actual: Program.Run(args: new[] { path, _dir }, said: said), expression: Is.EqualTo(expected: 0));
            Assert.That(actual: File.Exists(path: Path.Combine(path1: _dir, path2: "a.png")), expression: Is.True);
            Assert.That(actual: File.Exists(path: Path.Combine(path1: _dir, path2: "b.png")), expression: Is.True);
        }

        [TestCase("[{\"name\":\"a\",\"layers\":[]}]", "layer")]
        [TestCase("[{\"name\":\"a\",\"layers\":[{\"primary\":\"Brown\",\"secondary\":\"Blue\"}]}]", "Brown")]
        [TestCase("[{\"name\":\"../a\",\"layers\":[{\"primary\":\"Red\",\"secondary\":\"Blue\"}]}]", "name")]
        [TestCase("[{\"name\":\"a\",\"tile\":true,\"layers\":[{\"pieces_x\":7,\"primary\":\"Red\",\"secondary\":\"Blue\"}]}]", "tile")]
        [TestCase("[{\"name\":\"a\",\"color\":1,\"layers\":[{\"primary\":\"Red\",\"secondary\":\"Blue\"}]}]", "color")]
        [TestCase("[{\"name\":\"a\",\"layers\":[{\"primary\":\"None\",\"secondary\":\"Blue\"}]}]", "None")]
        [TestCase("not json", "recipes.json")]
        public void Run_WrongRecipe_SaysWhatIsWrongAndMakesNothing(string text, string word) {
            StringWriter said = new();
            Assert.That(actual: Program.Run(args: new[] { write(text: text), _dir }, said: said), expression: Is.EqualTo(expected: 1));
            Assert.That(actual: said.ToString(), expression: Does.Contain(expected: word));
            Assert.That(actual: Directory.GetFiles(path: _dir, searchPattern: "*.png"), expression: Is.Empty);
        }

        [Test]
        public void Run_NoArguments_ShowsHowToUse() {
            StringWriter said = new();
            Assert.That(actual: Program.Run(args: System.Array.Empty<string>(), said: said), expression: Is.EqualTo(expected: 2));
            Assert.That(actual: said.ToString(), expression: Does.Contain(expected: "latiso <recipes.json> <out folder>"));
        }
    }
}
