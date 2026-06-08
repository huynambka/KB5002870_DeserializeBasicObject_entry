using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Cab;

internal class CabinetFileStreamContext : ICabinetCreateStreamContext, ICabinetExtractStreamContext
{
	private IList<string> cabinetFiles;

	private string directory;

	private IDictionary<string, string> files;

	private bool extractOnlyNewerFiles;

	private bool enableOffsetOpen;

	internal IList<string> CabinetFiles
	{
		get
		{
			return cabinetFiles;
		}
		set
		{
			if (value == null || value.Count == 0)
			{
				throw new ArgumentNullException("value");
			}
			cabinetFiles = value;
		}
	}

	internal string Directory
	{
		get
		{
			return directory;
		}
		set
		{
			directory = value;
		}
	}

	internal IDictionary<string, string> Files
	{
		get
		{
			return files;
		}
		set
		{
			files = value;
		}
	}

	internal bool ExtractOnlyNewerFiles
	{
		get
		{
			return extractOnlyNewerFiles;
		}
		set
		{
			extractOnlyNewerFiles = value;
		}
	}

	internal bool EnableOffsetOpen
	{
		get
		{
			return enableOffsetOpen;
		}
		set
		{
			enableOffsetOpen = value;
		}
	}

	internal CabinetFileStreamContext(string cabinetFile)
		: this(cabinetFile, null, null)
	{
	}

	internal CabinetFileStreamContext(string cabinetFile, string directory, IDictionary<string, string> files)
		: this(new string[1] { cabinetFile }, directory, files)
	{
		if (cabinetFile == null)
		{
			throw new ArgumentNullException("cabinetFile");
		}
	}

	internal CabinetFileStreamContext(IList<string> cabinetFiles, string directory, IDictionary<string, string> files)
	{
		if (cabinetFiles == null || cabinetFiles.Count == 0)
		{
			throw new ArgumentNullException("cabinetFiles");
		}
		this.cabinetFiles = cabinetFiles;
		this.directory = directory;
		this.files = files;
	}

	public virtual string GetCabinetName(int cabinetNumber)
	{
		if (cabinetNumber < cabinetFiles.Count)
		{
			return Path.GetFileName(cabinetFiles[cabinetNumber]);
		}
		return string.Empty;
	}

	public virtual Stream OpenCabinetWriteStream(int cabinetNumber, string cabinetName)
	{
		if (cabinetNumber >= cabinetFiles.Count)
		{
			return null;
		}
		string path = cabinetFiles[cabinetNumber];
		Stream stream = File.Open(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
		if (enableOffsetOpen)
		{
			using CabinetExtractor cabinetExtractor = new CabinetExtractor();
			long num = cabinetExtractor.FindCabinetOffset(new DuplicateStream(stream));
			if (num < 0)
			{
				num = stream.Length;
			}
			if (num > 0)
			{
				stream = new OffsetStream(stream, num);
			}
		}
		stream.SetLength(0L);
		return stream;
	}

	public virtual void CloseCabinetWriteStream(int cabinetNumber, string cabinetName, Stream stream)
	{
		stream?.Close();
	}

	public virtual Stream OpenFileReadStream(string path, out FileAttributes attributes, out DateTime lastWriteTime)
	{
		string text = TranslateFilePath(path);
		if (text == null)
		{
			attributes = FileAttributes.Normal;
			lastWriteTime = DateTime.Now;
			return null;
		}
		attributes = File.GetAttributes(text);
		lastWriteTime = File.GetLastWriteTime(text);
		return File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	public virtual void CloseFileReadStream(string path, Stream stream)
	{
		stream?.Close();
	}

	public virtual Stream OpenCabinetReadStream(int cabinetNumber, string cabinetName)
	{
		if (cabinetNumber >= cabinetFiles.Count)
		{
			return null;
		}
		string path = cabinetFiles[cabinetNumber];
		Stream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		if (enableOffsetOpen)
		{
			using CabinetExtractor cabinetExtractor = new CabinetExtractor();
			long num = cabinetExtractor.FindCabinetOffset(new DuplicateStream(stream));
			if (num > 0)
			{
				stream = new OffsetStream(stream, num);
			}
		}
		return stream;
	}

	public virtual void CloseCabinetReadStream(int cabinetNumber, string cabinetName, Stream stream)
	{
		stream?.Close();
	}

	public virtual Stream OpenFileWriteStream(string path, long fileSize, DateTime lastWriteTime)
	{
		string text = TranslateFilePath(path);
		if (text == null)
		{
			return null;
		}
		FileInfo fileInfo = new FileInfo(text);
		if (fileInfo.Exists)
		{
			if (extractOnlyNewerFiles && lastWriteTime != DateTime.MinValue && fileInfo.LastWriteTime >= lastWriteTime)
			{
				return null;
			}
			if ((fileInfo.Attributes & FileAttributes.ReadOnly) != 0)
			{
				fileInfo.Attributes &= ~FileAttributes.ReadOnly;
			}
		}
		if (!fileInfo.Directory.Exists)
		{
			fileInfo.Directory.Create();
		}
		return File.Open(text, FileMode.Create, FileAccess.Write, FileShare.None);
	}

	public virtual void CloseFileWriteStream(string path, Stream stream, FileAttributes attributes, DateTime lastWriteTime)
	{
		stream?.Close();
		string text = TranslateFilePath(path);
		if (text == null)
		{
			return;
		}
		FileInfo fileInfo = new FileInfo(text);
		if (lastWriteTime != DateTime.MinValue)
		{
			try
			{
				fileInfo.LastWriteTime = lastWriteTime;
			}
			catch (ArgumentException)
			{
			}
			catch (IOException)
			{
			}
		}
		try
		{
			fileInfo.Attributes = attributes;
		}
		catch (IOException)
		{
		}
	}

	private string TranslateFilePath(string path)
	{
		string text = ((files == null) ? path : files[path]);
		if (text != null && directory != null)
		{
			text = Path.Combine(directory, text);
		}
		return text;
	}
}
