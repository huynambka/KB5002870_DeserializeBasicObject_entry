using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.Build.Tasks.Deployment.ManifestUtilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class AppMan
{
	public delegate void LockedFileReporter(string filePath);

	public delegate void UpdateProgressEventHandler(object sender, UpdateProgressEventArgs args);

	internal enum Action
	{
		Begin,
		AlreadyPresent,
		Added,
		Updated,
		SearchComplete,
		Renaming,
		Complete
	}

	internal class UpdateProgressEventArgs : EventArgs
	{
		private Action action;

		private string path;

		private ArrayList errors;

		public Action Action => action;

		public string Path => path;

		public ArrayList Errors => errors;

		public UpdateProgressEventArgs(Action action, string path)
		{
			this.action = action;
			this.path = path;
			errors = new ArrayList();
		}

		public UpdateProgressEventArgs(Action action, string path, ArrayList errors)
		{
			this.action = action;
			this.path = path;
			this.errors = errors;
		}
	}

	internal delegate bool OverwriteEventHandler(string fileName);

	internal static void AddReferences(ApplicationManifest manifest, bool addDeploy, string fromDirectory, List<string> filesToIgnore, LockedFileReporter lockedFileReporter, object sender, UpdateProgressEventHandler updateProgress, OverwriteEventHandler overwrite, ArrayList errors)
	{
		if (manifest != null && fromDirectory != null)
		{
			if (fromDirectory.Length >= 2 && fromDirectory.Substring(0, 2) == ".\\")
			{
				fromDirectory = fromDirectory.Substring(2);
			}
			if (string.IsNullOrEmpty(fromDirectory))
			{
				fromDirectory = ".";
			}
			if (fromDirectory.LastIndexOf('\\') != fromDirectory.Length - 1)
			{
				fromDirectory += '\\';
			}
			string text = (manifest.AssemblyIdentity.Name + ".manifest").ToLowerInvariant();
			filesToIgnore.Add(text);
			filesToIgnore.Add(manifest.SourcePath + text);
			if (addDeploy)
			{
				filesToIgnore.Add(text + ".deploy");
				filesToIgnore.Add(manifest.SourcePath + text + ".deploy");
			}
			manifest.SourcePath = fromDirectory;
			updateProgress?.Invoke(sender, new UpdateProgressEventArgs(Action.Begin, ""));
			AddReferences(manifest, addDeploy, fromDirectory, fromDirectory, "", filesToIgnore, lockedFileReporter, sender, updateProgress, overwrite, errors);
			updateProgress?.Invoke(sender, new UpdateProgressEventArgs(Action.SearchComplete, ""));
		}
	}

	internal static string[] AppendDeploy(List<string> filesToIgnore, string[] files, OverwriteEventHandler overwrite, ArrayList errors)
	{
		ArrayList arrayList = new ArrayList();
		string[] array = new string[files.Length];
		for (int i = 0; i < files.Length; i++)
		{
			string text = files[i];
			if (text == null || !File.Exists(text))
			{
				continue;
			}
			if (!text.ToLowerInvariant().EndsWith(".deploy", StringComparison.OrdinalIgnoreCase) && !filesToIgnore.Contains(text.ToLowerInvariant()))
			{
				try
				{
					string text2 = text + ".deploy";
					if (!File.Exists(text2))
					{
						goto IL_0080;
					}
					if (overwrite != null && overwrite(text2))
					{
						File.Delete(text2);
						arrayList.Add(text2);
						goto IL_0080;
					}
					goto end_IL_0049;
					IL_0080:
					File.Move(text, text2);
					array[i] = text2;
					end_IL_0049:;
				}
				catch (IOException)
				{
					errors.Add(text);
				}
			}
			else if (!arrayList.Contains(text))
			{
				array[i] = text;
			}
		}
		return array;
	}

	internal static void AddReferences(ApplicationManifest manifest, bool addDeploy, string root, string searchDirectory, string relativePath, List<string> filesToIgnore, LockedFileReporter lockedFileReporter, object sender, UpdateProgressEventHandler updateProgress, OverwriteEventHandler overwrite, ArrayList errors)
	{
		if (manifest == null || searchDirectory == null)
		{
			return;
		}
		string[] array = Directory.GetFiles(searchDirectory);
		if (addDeploy)
		{
			array = AppendDeploy(filesToIgnore, array, overwrite, errors);
		}
		List<BaseReference> list = new List<BaseReference>();
		List<BaseReference> list2 = new List<BaseReference>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			bool flag = false;
			string text2 = text;
			string text3 = Path.GetExtension(text2).ToUpperInvariant();
			if (text2 == null)
			{
				continue;
			}
			if (text2.Length >= 2 && text2.Substring(0, 2) == ".\\")
			{
				flag = true;
				text2 = text2.Substring(2);
			}
			if (filesToIgnore.Contains(text2.ToLowerInvariant()) || (flag && text3 == ".manifest" && filesToIgnore.Contains(Path.GetFullPath(text2).ToLowerInvariant())))
			{
				continue;
			}
			if (text2.StartsWith(root, StringComparison.Ordinal))
			{
				text2 = text2.Substring(root.Length);
			}
			if (filesToIgnore.Contains(text2.ToLowerInvariant()) || Path.GetExtension(text2).ToLowerInvariant() == ".netmodule" || (Path.GetExtension(text2).ToLowerInvariant() == ".deploy" && Path.GetExtension(text2.Substring(0, text2.Length - 7)).ToLowerInvariant() == ".netmodule"))
			{
				continue;
			}
			Microsoft.Build.Tasks.Deployment.ManifestUtilities.AssemblyIdentity assemblyIdentity = null;
			try
			{
				assemblyIdentity = Microsoft.Build.Tasks.Deployment.ManifestUtilities.AssemblyIdentity.FromFile(text);
			}
			catch (BadImageFormatException)
			{
			}
			bool flag2 = assemblyIdentity != null;
			try
			{
				FileInfo fileInfo = new FileInfo(text);
				Stream stream = fileInfo.OpenRead();
				stream.Close();
			}
			catch (Exception)
			{
				lockedFileReporter?.Invoke(text);
				continue;
			}
			Action action = Action.AlreadyPresent;
			if (flag2)
			{
				if (!CollectionContains(manifest.AssemblyReferences, text2, addDeploy, list))
				{
					AssemblyReference assemblyReference = new AssemblyReference();
					assemblyReference.TargetPath = text2;
					manifest.AssemblyReferences.Add(assemblyReference);
					action = Action.Added;
					string text4 = text2;
					if (text4.ToLowerInvariant().EndsWith(".deploy", StringComparison.Ordinal))
					{
						text4 = text4.Substring(0, text2.Length - 7).ToLowerInvariant();
					}
					if (manifest.EntryPoint != null && string.Compare(manifest.EntryPoint.TargetPath, text4, StringComparison.OrdinalIgnoreCase) == 0)
					{
						manifest.EntryPoint = assemblyReference;
					}
				}
			}
			else if (!CollectionContains(manifest.FileReferences, text2, addDeploy, list2))
			{
				FileReference fileReference = new FileReference();
				fileReference.TargetPath = text2;
				manifest.FileReferences.Add(fileReference);
				action = Action.Added;
			}
			updateProgress?.Invoke(sender, new UpdateProgressEventArgs(action, text2));
		}
		foreach (BaseReference item in list)
		{
			manifest.AssemblyReferences.Remove(item as AssemblyReference);
		}
		foreach (BaseReference item2 in list2)
		{
			manifest.FileReferences.Remove(item2 as FileReference);
		}
		string[] directories = Directory.GetDirectories(searchDirectory);
		string[] array3 = directories;
		foreach (string text5 in array3)
		{
			string fileName = Path.GetFileName(text5);
			string text6 = null;
			text6 = ((relativePath.Length != 0 && !(relativePath == ".")) ? (relativePath + "\\" + fileName) : fileName);
			AddReferences(manifest, addDeploy, root, text5, text6, filesToIgnore, lockedFileReporter, sender, updateProgress, overwrite, errors);
		}
	}

	private static bool CollectionContains(IEnumerable collection, string targetPath, bool addDeploy, List<BaseReference> renamed)
	{
		string text = null;
		if (targetPath.ToLowerInvariant().EndsWith(".deploy", StringComparison.Ordinal) && renamed != null)
		{
			text = targetPath.Substring(0, targetPath.Length - 7).ToLowerInvariant();
		}
		foreach (object item in collection)
		{
			if (item is BaseReference { TargetPath: not null } baseReference)
			{
				if (text != null && baseReference.TargetPath.ToLowerInvariant() == text)
				{
					renamed.Add(baseReference);
				}
				if (baseReference.TargetPath.ToLowerInvariant() == targetPath.ToLowerInvariant())
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool ResolveReferences(Manifest manifest, string basePath)
	{
		bool result = true;
		foreach (FileReference fileReference in manifest.FileReferences)
		{
			EnsurePath(fileReference);
			fileReference.SourcePath = Path.Combine(basePath, fileReference.SourcePath);
		}
		foreach (AssemblyReference assemblyReference in manifest.AssemblyReferences)
		{
			EnsurePath(assemblyReference);
			assemblyReference.SourcePath = Path.Combine(basePath, assemblyReference.SourcePath);
		}
		manifest.OutputMessages.Clear();
		try
		{
			manifest.ResolveFiles();
		}
		catch (ArgumentException)
		{
			result = false;
		}
		try
		{
			manifest.UpdateFileInfo();
		}
		catch (ArgumentException)
		{
			result = false;
		}
		if (manifest.OutputMessages.ErrorCount > 0)
		{
			result = false;
		}
		return result;
	}

	internal static void UpdateReferenceInfo(Manifest manifest, string basePath, object sender, UpdateProgressEventHandler updateProgress)
	{
		ResolveReferences(manifest, basePath);
		manifest.UpdateFileInfo();
	}

	internal static void EnsurePath(BaseReference reference)
	{
		if (reference.SourcePath == null)
		{
			reference.SourcePath = reference.TargetPath;
		}
		if (reference.TargetPath == null)
		{
			reference.TargetPath = reference.SourcePath;
		}
		if (reference.TargetPath == null)
		{
			string targetPath = (reference.SourcePath = "");
			reference.TargetPath = targetPath;
		}
	}
}
