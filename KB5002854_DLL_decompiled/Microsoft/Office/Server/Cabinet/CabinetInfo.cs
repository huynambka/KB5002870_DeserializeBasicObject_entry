using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Cabinet;

[Serializable]
internal sealed class CabinetInfo : FileSystemInfo
{
	public DirectoryInfo Directory => new DirectoryInfo(Path.GetDirectoryName(FullName));

	public string DirectoryName => Path.GetDirectoryName(FullName);

	public long Length => new FileInfo(FullName).Length;

	public override string Name => Path.GetFileName(FullName);

	public override bool Exists => File.Exists(FullName);

	public CabinetInfo(string path)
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

	public void CopyTo(string destFileName)
	{
		File.Copy(FullName, destFileName);
	}

	public void CopyTo(string destFileName, bool overwrite)
	{
		File.Copy(FullName, destFileName, overwrite);
	}

	public void MoveTo(string destFileName)
	{
		File.Move(FullName, destFileName);
		FullPath = Path.GetFullPath(destFileName);
	}

	public bool IsValid()
	{
		using Stream stream = File.OpenRead(FullName);
		using CabinetExtractor cabinetExtractor = new CabinetExtractor();
		return cabinetExtractor.FindCabinetOffset(stream) >= 0;
	}

	public IList<CabinetFileInfo> GetFiles()
	{
		return InternalGetFiles(null);
	}

	public IList<CabinetFileInfo> GetFiles(string searchPattern)
	{
		if (searchPattern == null)
		{
			throw new ArgumentNullException();
		}
		string pattern = string.Format(CultureInfo.InvariantCulture, "^{0}$", new object[1] { Regex.Escape(searchPattern).Replace("\\*", ".*").Replace("\\?", ".") });
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		return InternalGetFiles((string match) => regex.IsMatch(match));
	}

	public void ExtractAll(string destDirectory)
	{
		ExtractAll(destDirectory, null);
	}

	public void ExtractAll(string destDirectory, EventHandler<CabinetProgressEventArgs> progressHandler)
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

	public void ExtractFile(string fileName, string destFileName)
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

	public void ExtractFiles(IList<string> fileNames, string destDirectory, IList<string> destFileNames)
	{
		ExtractFiles(fileNames, destDirectory, destFileNames, null);
	}

	public void ExtractFiles(IList<string> fileNames, string destDirectory, IList<string> destFileNames, EventHandler<CabinetProgressEventArgs> progressHandler)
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

	public void ExtractFileSet(IDictionary<string, string> fileNames, string destDirectory)
	{
		ExtractFileSet(fileNames, destDirectory, null);
	}

	public void ExtractFileSet(IDictionary<string, string> fileNames, string destDirectory, EventHandler<CabinetProgressEventArgs> progressHandler)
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

	public void CompressDirectory(string sourceDirectory)
	{
		CompressDirectory(sourceDirectory, includeSubdirectories: false, CabinetCompressionLevel.Max, null);
	}

	public void CompressDirectory(string sourceDirectory, bool includeSubdirectories, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		IList<string> relativeFilePathsInDirectoryTree = GetRelativeFilePathsInDirectoryTree(sourceDirectory, includeSubdirectories);
		CompressFiles(sourceDirectory, relativeFilePathsInDirectoryTree, relativeFilePathsInDirectoryTree, compLevel, progressHandler);
	}

	public void CompressFiles(string sourceDirectory, IList<string> sourceFileNames, IList<string> fileNames)
	{
		CompressFiles(sourceDirectory, sourceFileNames, fileNames, CabinetCompressionLevel.Max, null);
	}

	public void CompressFiles(string sourceDirectory, IList<string> sourceFileNames, IList<string> fileNames, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
	{
		if (sourceFileNames == null)
		{
			throw new ArgumentNullException("sourceFileNames");
		}
		if (fileNames == null)
		{
			string[] array = new string[sourceFileNames.Count];
			for (int i = 0; i < sourceFileNames.Count; i = checked(i + 1))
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

	public void CompressFileSet(string sourceDirectory, IDictionary<string, string> fileNames)
	{
		CompressFileSet(sourceDirectory, fileNames, CabinetCompressionLevel.Max, null);
	}

	public void CompressFileSet(string sourceDirectory, IDictionary<string, string> fileNames, CabinetCompressionLevel compLevel, EventHandler<CabinetProgressEventArgs> progressHandler)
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
		IList<CabinetFileInfo> list = InternalGetFiles((string match) => string.Compare(match, path, ignoreCase: true, CultureInfo.InvariantCulture) == 0);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list[0];
	}

	private static IDictionary<string, string> CreateStringDictionary(IList<string> keys, IList<string> values)
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < keys.Count; i = checked(i + 1))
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
		for (int i = 0; i < fileInfo.Count; i = checked(i + 1))
		{
			fileInfo[i].Cabinet = this;
		}
		return fileInfo;
	}
}
