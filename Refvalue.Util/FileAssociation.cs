using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using Microsoft.Win32;

namespace Refvalue.Util
{
    /// <summary>
    /// Describles a file association.
    /// </summary>
    public class FileAssociation
    {
        private const string _operationIconName = "icon";
        private const string _classesSubKeyPath = @"SOFTWARE\Classes";
        private const string _defaultIconSubKeyPath = @"DefaultIcon";
        private const string _operationOperationSubKeyPath = @"Shell\{0}";
        private const string _operationCommandSubKeyPath = @"Shell\{0}\Command";

        /// <summary>
        /// Indicates the unique program ID.
        /// </summary>
        public string? ProgId { get; set; }

        /// <summary>
        /// Indicates supported extensions.
        /// </summary>
        public List<string> Extensions { get; }

        /// <summary>
        /// Indicates the default icon.
        /// </summary>
        public FileAssociationIcon? DefaultIcon { get; set; }

        /// <summary>
        /// Indicates the operation type.
        /// </summary>
        public List<FileAssociationOperation> Operations { get; }

        /// <summary>
        /// Creates an instance.
        /// </summary>
        public FileAssociation()
        {
            Extensions = new List<string>();
            Operations = new List<FileAssociationOperation>();
        }

        /// <summary>
        /// Registers the association.
        /// </summary>
        /// <returns>True if the operation succeeds; otherwise false</returns>
        public bool Register()
        {
            if (string.IsNullOrEmpty(ProgId))
            {
                return false;
            }

            try
            {
                CreateProgId();
                CreateExtensions();

                return true;
            }
            catch (Exception ex)
            when (ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException)
            {
                return false;
            }
            finally
            {
                NativeMethods.SHChangeNotify(NativeMethods.SHCNE_ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero);
            }
        }

        /// <summary>
        /// Unregisters the association.
        /// </summary>
        /// <returns>True if the operation succeeds; otherwise false</returns>
        public bool Unregister()
        {
            if (string.IsNullOrEmpty(ProgId))
            {
                return false;
            }

            try
            {
                // Deletes the ProgId.
                Registry.CurrentUser.DeleteSubKeyTree(Path.Combine(_classesSubKeyPath, ProgId));

                // Deletes the extensions.
                foreach (var item in Extensions.Where(a => !string.IsNullOrEmpty(a)))
                {
                    Registry.CurrentUser.DeleteSubKeyTree(Path.Combine(_classesSubKeyPath, item));
                }

                return true;
            }
            catch (Exception ex)
            when (ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                // If the sub-key does not exist, we consider it as true.
                return true;
            }
            finally
            {
                NativeMethods.SHChangeNotify(NativeMethods.SHCNE_ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero);
            }
        }

        private void CreateProgId()
        {
            var keyPath = Path.Combine(_classesSubKeyPath, ProgId!);

            // Creates the ProgID key.
            using (var key = Registry.CurrentUser.CreateSubKey(keyPath))
            {
                // Sets the default icon.
                if (!string.IsNullOrEmpty(DefaultIcon?.FilePath))
                {
                    key.SetSubKeyDefaultValue(_defaultIconSubKeyPath, DefaultIcon.ToString());
                }

                // Adds the operations.
                foreach (var item in Operations.Where(a => !a.Empty))
                {
                    // Sets the command.
                    key.SetSubKeyDefaultValue(string.Format(CultureInfo.CurrentCulture, _operationCommandSubKeyPath, item.Name), item.Command ?? string.Empty);

                    // Sets the command icon.
                    if (!string.IsNullOrEmpty(item.Icon?.FilePath))
                    {
                        key.SetSubKeyValue(string.Format(CultureInfo.CurrentCulture, _operationOperationSubKeyPath, item.Name), _operationIconName, item.Icon.ToString());
                    }
                }
            }
        }

        private void CreateExtensions()
        {
            foreach (var item in Extensions.Where(a => !string.IsNullOrEmpty(a)))
            {
                var keyPath = Path.Combine(_classesSubKeyPath, item);

                // Creates the extension key.
                Registry.CurrentUser.SetSubKeyDefaultValue(keyPath, ProgId!);
            }
        }
    }
}
