using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Utilities.Cab;

[Serializable]
internal sealed class CabinetInfo : FileSystemInfo
{
	internal DirectoryInfo Directory => new DirectoryInfo(Path.GetDirectoryName(FullName));

	internal string DirectoryName => Path.GetDirectoryName(FullName);

	internal long Length => new FileInfo(FullName).Length;

	public override string Name => Path.GetFileName(FullName);

	public override bool Exists => File.Exists(FullName);

	internal CabinetInfo(string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		OriginalPath = path;
		FullPath = Path.GetFullPath(path);
	}

	private CabinetInfo(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public override string ToString()
	{
		return FullName;
	}

	public override void Delete()
	{
		File.Delete(FullName);
	}

	internal void CopyTo(string destFileName)
	{
		File.Copy(FullName, destFileName);
	}

	internal void CopyTo(string destFileName, bool overwrite)
	{
		File.Copy(FullName, destFileName, overwrite);
	}

	internal void MoveTo(string destFileName)
	{
		File.Move(FullName, destFileName);
		FullPath = Path.GetFullPath(destFileName);
	}

	internal bool IsValid()
	{
		using Stream stream = File.OpenRead(FullName);
		using CabinetExtractor cabinetExtractor = new CabinetExtractor();
		return cabinetExtractor.FindCabinetOffset(stream) >= 0;
	}

	internal IList<CabinetFileInfo> GetFiles()
	{
		return InternalGetFiles(null);
	}

	internal void ExtractAll(string destDirectory)
	{
		ExtractAll(destDirectory, null);
	}

	internal void ExtractAll(string destDirectory, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		using CabinetExtractor cabinetExtractor = new CabinetExtractor();
		cabinetExtractor.Progress += progressHandler;
		CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(FullName, destDirectory, null);
		cabinetFileStreamContext.EnableOffsetOpen = true;
		Predicate<string> predicate = null;
		predicate = delegate(string file)
		{
			string path = Path.Combine(destDirectory, file);
			string fullPath = Path.GetFullPath(path);
			return fullPath.StartsWith(destDirectory, StringComparison.OrdinalIgnoreCase);
		};
		cabinetExtractor.Extract(cabinetFileStreamContext, chain: false, predicate);
	}

	internal void ExtractFile(string fileName, string destFileName)
	{
		if (fileName == null)
		{
			throw new ArgumentNullException("fileName");
		}
		if (destFileName == null)
		{
			throw new ArgumentNullException("destFileName");
		}
		ExtractFiles(new string[1] { fileName }, null, new string[1] { destFileName });
	}

	internal void ExtractFiles(IList<string> fileNames, string destDirectory, IList<string> destFileNames)
	{
		ExtractFiles(fileNames, destDirectory, destFileNames, null);
	}

	internal void ExtractFiles(IList<string> fileNames, string destDirectory, IList<string> destFileNames, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		if (fileNames == null)
		{
			throw new ArgumentNullException("fileNames");
		}
		if (destFileNames == null)
		{
			if (destDirectory == null)
			{
				throw new ArgumentNullException("destFileNames");
			}
			destFileNames = fileNames;
		}
		if (destFileNames.Count != fileNames.Count)
		{
			throw new ArgumentOutOfRangeException("destFileNames");
		}
		IDictionary<string, string> fileNames2 = CreateStringDictionary(fileNames, destFileNames);
		ExtractFileSet(fileNames2, destDirectory, progressHandler);
	}

	internal void ExtractFileSet(IDictionary<string, string> fileNames, string destDirectory)
	{
		ExtractFileSet(fileNames, destDirectory, null);
	}

	internal void ExtractFileSet(IDictionary<string, string> fileNames, string destDirectory, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		if (fileNames == null)
		{
			throw new ArgumentNullException("fileNames");
		}
		using CabinetExtractor cabinetExtractor = new CabinetExtractor();
		cabinetExtractor.Progress += progressHandler;
		CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(FullName, destDirectory, fileNames);
		cabinetFileStreamContext.EnableOffsetOpen = true;
		cabinetExtractor.Extract(cabinetFileStreamContext, chain: false, (string match) => fileNames.ContainsKey(match));
	}

	internal void CompressDirectory(string sourceDirectory)
	{
		CompressDirectory(sourceDirectory, includeSubdirectories: false, CabinetCompressionLevel.MsZip, null);
	}

	internal void CompressDirectory(string sourceDirectory, bool includeSubdirectories, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		IList<string> relativeFilePathsInDirectoryTree = GetRelativeFilePathsInDirectoryTree(sourceDirectory, includeSubdirectories);
		CompressFiles(sourceDirectory, relativeFilePathsInDirectoryTree, relativeFilePathsInDirectoryTree, compLevel, progressHandler);
	}

	internal void CompressFiles(string sourceDirectory, IList<string> sourceFileNames, IList<string> fileNames)
	{
		CompressFiles(sourceDirectory, sourceFileNames, fileNames, CabinetCompressionLevel.MsZip, null);
	}

	internal void CompressFiles(string sourceDirectory, IList<string> sourceFileNames, IList<string> fileNames, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		if (sourceFileNames == null)
		{
			throw new ArgumentNullException("sourceFileNames");
		}
		if (fileNames == null)
		{
			string[] array = new string[sourceFileNames.Count];
			for (int i = 0; i < sourceFileNames.Count; i++)
			{
				array[i] = Path.GetFileName(sourceFileNames[i]);
			}
			fileNames = array;
		}
		else if (fileNames.Count != sourceFileNames.Count)
		{
			throw new ArgumentOutOfRangeException("fileNames");
		}
		using CabinetCreator cabinetCreator = new CabinetCreator();
		cabinetCreator.Progress += progressHandler;
		IDictionary<string, string> files = CreateStringDictionary(fileNames, sourceFileNames);
		CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(FullName, sourceDirectory, files);
		cabinetFileStreamContext.EnableOffsetOpen = true;
		cabinetCreator.CompressionLevel = compLevel;
		cabinetCreator.Create(cabinetFileStreamContext, fileNames);
	}

	internal void CompressFileSet(string sourceDirectory, IDictionary<string, string> fileNames)
	{
		CompressFileSet(sourceDirectory, fileNames, CabinetCompressionLevel.MsZip, null);
	}

	internal void CompressFileSet(string sourceDirectory, IDictionary<string, string> fileNames, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		if (fileNames == null || fileNames.Keys == null)
		{
			throw new ArgumentNullException("fileNames");
		}
		string[] array = new string[fileNames.Count];
		fileNames.Keys.CopyTo(array, 0);
		using CabinetCreator cabinetCreator = new CabinetCreator();
		cabinetCreator.Progress += progressHandler;
		CabinetFileStreamContext cabinetFileStreamContext = new CabinetFileStreamContext(FullName, sourceDirectory, fileNames);
		cabinetFileStreamContext.EnableOffsetOpen = true;
		cabinetCreator.CompressionLevel = compLevel;
		cabinetCreator.Create(cabinetFileStreamContext, array);
	}

	internal IList<string> GetRelativeFilePathsInDirectoryTree(string dir, bool includeSubdirectories)
	{
		IList<string> list = new List<string>();
		RecursiveGetRelativeFilePathsInDirectoryTree(dir, string.Empty, includeSubdirectories, list);
		return list;
	}

	internal CabinetFileInfo GetFile(string path)
	{
		IList<CabinetFileInfo> list = InternalGetFiles((string match) => string.Compare(match, path, StringComparison.OrdinalIgnoreCase) == 0);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	private static IDictionary<string, string> CreateStringDictionary(IList<string> keys, IList<string> values)
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < keys.Count; i++)
		{
			dictionary.Add(keys[i], values[i]);
		}
		return dictionary;
	}

	private void RecursiveGetRelativeFilePathsInDirectoryTree(string dir, string relativeDir, bool includeSubdirectories, IList<string> fileList)
	{
		string[] files = System.IO.Directory.GetFiles(dir);
		foreach (string path in files)
		{
			string fileName = Path.GetFileName(path);
			fileList.Add(Path.Combine(relativeDir, fileName));
		}
		if (includeSubdirectories)
		{
			string[] directories = System.IO.Directory.GetDirectories(dir);
			foreach (string path2 in directories)
			{
				string fileName2 = Path.GetFileName(path2);
				RecursiveGetRelativeFilePathsInDirectoryTree(Path.Combine(dir, fileName2), Path.Combine(relativeDir, fileName2), includeSubdirectories, fileList);
			}
		}
	}

	private IList<CabinetFileInfo> InternalGetFiles(Predicate<string> fileFilter)
	{
		using CabinetExtractor cabinetExtractor = new CabinetExtractor();
		CabinetFileStreamContext streamContext = new CabinetFileStreamContext(FullName, null, null);
		IList<CabinetFileInfo> fileInfo = cabinetExtractor.GetFileInfo(streamContext, chain: false, fileFilter);
		for (int i = 0; i < fileInfo.Count; i++)
		{
			fileInfo[i].Cabinet = this;
		}
		return fileInfo;
	}
}
