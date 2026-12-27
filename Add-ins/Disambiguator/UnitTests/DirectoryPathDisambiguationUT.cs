using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TabsStudioDisambiguator;

namespace UnitTests
{
    [TestClass]
    public class DirectoryPathDisambiguationUT
    {
        [TestMethod]
        public void Split()
        {
            Assert.IsNull(DirectoryPathDisambiguation.Split(null));
            Assert.IsNull(DirectoryPathDisambiguation.Split(""));
            Assert.IsNull(DirectoryPathDisambiguation.Split(" "));
            Assert.IsNull(DirectoryPathDisambiguation.Split("/"));

            CollectionAssert.AreEqual(new List<string> { "1" }, DirectoryPathDisambiguation.Split("1"));
            CollectionAssert.AreEqual(new List<string> { "1" }, DirectoryPathDisambiguation.Split(@"\1"));
            CollectionAssert.AreEqual(new List<string> { "2", "1" }, DirectoryPathDisambiguation.Split(@"2\1"));
            CollectionAssert.AreEqual(new List<string> { "2", "1" }, DirectoryPathDisambiguation.Split(@"2/1"));
            CollectionAssert.AreEqual(new List<string> { @"c:", "2", "1" }, DirectoryPathDisambiguation.Split(@"c:\2\1"));
        }

        [TestMethod]
        public void GetDirectoryPath()
        {
            Assert.IsNull(DirectoryPathDisambiguation.GetDirectoryPath(null, 1, '\\'));
            Assert.IsNull(DirectoryPathDisambiguation.GetDirectoryPath("1", 0, '\\'));

            Assert.AreEqual("1", DirectoryPathDisambiguation.GetDirectoryPath("1", 1, '\\'));
            Assert.AreEqual("2", DirectoryPathDisambiguation.GetDirectoryPath(@"1\2", 1, '\\'));
            Assert.AreEqual(@"1\2", DirectoryPathDisambiguation.GetDirectoryPath(@"1\2", 2, '\\'));
            Assert.AreEqual(@"1\2", DirectoryPathDisambiguation.GetDirectoryPath(@"1\2", 3, '\\'));
            Assert.AreEqual(@"1/2", DirectoryPathDisambiguation.GetDirectoryPath(@"1\2", 2, '/'));
        }

        [TestMethod]
        public void SelectDisambiguationLevel()
        {
            Assert.AreEqual(0u, DirectoryPathDisambiguation.SelectDisambiguationLevel(new List<string> { "1", "1" }));
            Assert.AreEqual(1u, DirectoryPathDisambiguation.SelectDisambiguationLevel(new List<string> { "1", "2" }));
            Assert.AreEqual(2u, DirectoryPathDisambiguation.SelectDisambiguationLevel(new List<string> { @"1\2", @"2\2" }));
            Assert.AreEqual(3u, DirectoryPathDisambiguation.SelectDisambiguationLevel(new List<string> {
                @"1\2\3", @"1\2\4", @"2\2\3" }));
            Assert.AreEqual(2u, DirectoryPathDisambiguation.SelectDisambiguationLevel(new List<string> {
                @"1\2\3", @"1\2\3", @"1\4\3" }));
        }
    }
}
