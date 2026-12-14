// Python Tools for Visual Studio
// Copyright(c) Microsoft Corporation
// All rights reserved.
//
// Licensed under the Apache License, Version 2.0 (the License); you may not use
// this file except in compliance with the License. You may obtain a copy of the
// License at http://www.apache.org/licenses/LICENSE-2.0
//
// THIS CODE IS PROVIDED ON AN  *AS IS* BASIS, WITHOUT WARRANTIES OR CONDITIONS
// OF ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING WITHOUT LIMITATION ANY
// IMPLIED WARRANTIES OR CONDITIONS OF TITLE, FITNESS FOR A PARTICULAR PURPOSE,
// MERCHANTABILITY OR NON-INFRINGEMENT.
//
// See the Apache Version 2.0 License for specific language governing
// permissions and limitations under the License.

using System.IO;
using Microsoft.PythonTools.LanguageServerClient.FileWatcher;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestUtilities;

namespace PythonToolsTests {
    [TestClass]
    public class FileWatcherListenerTests {
        [TestMethod, Priority(UnitTestPriority.P0)]
        public void UnpairedRenameDoesNotTreatWatchedDirectoryAsFile() {
            var root = @"C:\Solution\";

            // FileSystemWatcher raises an unpaired rename with a null Name, so FullPath is the watched directory.
            var rename = new RenamedEventArgs(WatcherChangeTypes.Renamed, root, null, "module.py");

            Assert.IsFalse(Listener.IsFileUnderRoot(rename.FullPath, root));
            Assert.IsTrue(Listener.IsFileUnderRoot(rename.OldFullPath, root));
        }
    }
}
