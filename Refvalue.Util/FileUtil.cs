using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using Microsoft.Win32;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace Refvalue.Util
{
    /// <summary>
    /// File-system utilities.
    /// </summary>
    public static class FileUtil
    {
        /// <summary>
        /// Check whether a path is absoulte on the local disk.
        /// </summary>
        /// <param name="path">The path</param>
        /// <returns>True if the path is absolute on the local disk; otherwise false</returns>
        public static bool IsAbsoluateLocalDiskPath(string? path)
        {
            return !string.IsNullOrWhiteSpace(path) &&
                !Path.GetInvalidPathChars().Any(a => path.Contains(a, StringComparison.Ordinal)) &&
                Path.IsPathRooted(path) &&
                path.Contains(Path.VolumeSeparatorChar, StringComparison.Ordinal);
        }

        /// <summary>
        /// Browses a file.
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="filter">The filter</param>
        /// <param name="initialDirectory">The initial directory</param>
        /// <returns>The file</returns>
        public static string BrowseFile(string title, string filter, string? initialDirectory = default)
        {
            var dialog = CreateOpenFileDialog(title, filter, initialDirectory, false);

            return dialog.ShowDialog().GetValueOrDefault() ? dialog.FileName : string.Empty;
        }

        /// <summary>
        /// Browses files.
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="filter">The filter</param>
        /// <param name="initialDirectory">The initial directory</param>
        /// <returns>The files</returns>
        public static string[] BrowseFiles(string title, string filter, string? initialDirectory = default)
        {
            var dialog = CreateOpenFileDialog(title, filter, initialDirectory, true);

            return dialog.ShowDialog().GetValueOrDefault() ? dialog.FileNames : Array.Empty<string>();
        }

        /// <summary>
        /// Browses a file for saving.
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="filter">The filter</param>
        /// <param name="initialDirectory">The initial directory</param>
        /// <returns>The file</returns>
        public static string BrowseSaveFile(string title, string filter, string? initialDirectory = default)
        {
            var dialog = new SaveFileDialog()
            {
                Title = title,
                Filter = filter,
                AddExtension = true,
                CheckPathExists = true
            };

            if (!string.IsNullOrWhiteSpace(initialDirectory))
            {
                dialog.InitialDirectory = initialDirectory;
            }

            return dialog.ShowDialog().GetValueOrDefault() ? dialog.FileName : string.Empty;
        }

        /// <summary>
        /// Browses a directory.
        /// </summary>
        /// <param name="title">The title</param>
        /// <param name="initialDirectory">The initial directory</param>
        /// <returns>The directory</returns>
        public static string BrowseDirectory(string title, string? initialDirectory = default)
        {
            using (var dialog = new CommonOpenFileDialog()
            {
                Title = title,
                IsFolderPicker = true,
                EnsureFileExists = true,
                EnsurePathExists = true,
                EnsureValidNames = true
            })
            {
                if (!string.IsNullOrEmpty(initialDirectory))
                {
                    dialog.InitialDirectory = initialDirectory;
                }

                return dialog.ShowDialog() == CommonFileDialogResult.Ok ? dialog.FileName : string.Empty;
            }
        }

        /// <summary>
        /// Retrieves all the files in a top directory.
        /// </summary>
        /// <param name="directory">The directory</param>
        /// <param name="patterns">The search patterns</param>
        /// <returns>The files</returns>
        public static List<string> GetFiles(string directory, params string[] patterns) => GetFiles(directory, SearchOption.TopDirectoryOnly, patterns);

        /// <summary>
        /// Retrieves all the files in a directory.
        /// </summary>
        /// <param name="directory">The directory</param>
        /// <param name="option">The search option</param>
        /// <param name="patterns">The search patterns</param>
        /// <returns>The files</returns>
        public static List<string> GetFiles(string directory, SearchOption option, params string[] patterns)
        {
            var files = new List<string>();

            if (option == SearchOption.TopDirectoryOnly)
            {
                GetFilesTopOnlyInternal(files, directory, patterns);
            }
            else
            {
                GetFilesInternal(files, directory, patterns);
            }

            return files;
        }

        /// <summary>
        /// Show a folder within the explorer.
        /// </summary>
        /// <param name="path">The folder path</param>
        public static void ShowFileInExplorer(string path)
        {
            try
            {
                var explorerPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Explorer.exe");
                using var process = Process.Start(explorerPath, @$"/select,""{path}""");
            }
            catch (Exception ex)
            when (ex is Win32Exception || ex is FileNotFoundException || ex is ObjectDisposedException)
            {
                // Ignores well-known exceptions.
            }
        }

        private static OpenFileDialog CreateOpenFileDialog(string title, string filter, string? initialDirectory, bool multiselect)
        {
            var dialog = new OpenFileDialog()
            {
                Title = title,
                Filter = filter,
                CheckFileExists = true,
                Multiselect = multiselect
            };

            if (!string.IsNullOrWhiteSpace(initialDirectory))
            {
                dialog.InitialDirectory = initialDirectory;
            }

            return dialog;
        }

        private static void GetFilesTopOnlyInternal(List<string> result, string directory, params string[] patterns)
        {
            var files = patterns.SelectMany(item =>
            {
                try
                {
                    return Directory.GetFiles(directory, item);
                }
                catch (Exception ex)
                when (ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException)
                {
                    return Array.Empty<string>();
                }
            });

            result.AddRange(files);
        }

        private static void GetFilesInternal(List<string> result, string directory, params string[] patterns)
        {
            var directories = new List<string>() { directory };

            for (int i = 0; i < directories.Count; i++)
            {
                try
                {
                    // Gets the files in the top directory.
                    GetFilesTopOnlyInternal(result, directories[i], patterns);

                    var subDirectories = Directory.GetDirectories(directories[i]);

                    directories.AddRange(subDirectories);
                }
                catch (Exception ex)
                when (ex is UnauthorizedAccessException || ex is SecurityException || ex is IOException)
                {
                    continue;
                }
            }
        }
    }
}
