using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Utilities.Cab;

[Serializable]
internal sealed class CabinetFileInfo : FileSystemInfo
{
	private CabinetInfo cabinetInfo;

	private string name;

	private string path;

	private bool initialized;

	private bool exists;

	private int cabFolder;

	private int cabStart;

	private int cabEnd;

	private FileAttributes attributes;

	private DateTime lastWriteTime;

	private long length;

	internal CabinetInfo Cabinet
	{
		get
		{
			return cabinetInfo;
		}
		set
		{
			cabinetInfo = value;
			OriginalPath = value.FullName;
			FullPath = value.FullName;
		}
	}

	internal string CabinetName
	{
		get
		{
			if (Cabinet == null)
			{
				return null;
			}
			return Cabinet.FullName;
		}
	}

	internal int StartCabinetNumber => cabStart;

	internal int EndCabinetNumber
	{
		get
		{
			return cabEnd;
		}
		set
		{
			cabEnd = value;
		}
	}

	internal int CabinetFolderNumber
	{
		get
		{
			if (!initialized)
			{
				Refresh();
			}
			return cabFolder;
		}
	}

	public override string Name => name;

	internal string Path => path;

	public override string FullName
	{
		get
		{
			if (Cabinet != null)
			{
				return System.IO.Path.Combine(CabinetName, System.IO.Path.Combine(Path, Name));
			}
			return null;
		}
	}

	public override bool Exists
	{
		get
		{
			if (!initialized)
			{
				Refresh();
			}
			return exists;
		}
	}

	internal long Length
	{
		get
		{
			if (!initialized)
			{
				Refresh();
			}
			return length;
		}
	}

	internal new FileAttributes Attributes
	{
		get
		{
			if (!initialized)
			{
				Refresh();
			}
			return attributes;
		}
	}

	internal new DateTime LastWriteTime
	{
		get
		{
			if (!initialized)
			{
				Refresh();
			}
			return lastWriteTime;
		}
	}

	internal CabinetFileInfo(CabinetInfo cabinetInfo, string filePath)
	{
		if (cabinetInfo == null)
		{
			throw new ArgumentNullException("cabinetInfo");
		}
		if (filePath == null)
		{
			throw new ArgumentNullException("filePath");
		}
		Cabinet = cabinetInfo;
		name = System.IO.Path.GetFileName(filePath);
		path = System.IO.Path.GetDirectoryName(filePath);
		attributes = FileAttributes.Normal;
		lastWriteTime = DateTime.MinValue;
		cabEnd = -1;
	}

	internal CabinetFileInfo(string name, string path, int cabFolder, int cabStart, int cabEnd, FileAttributes attributes, DateTime lastWriteTime, long length)
	{
		this.name = name;
		this.path = path;
		exists = true;
		this.cabFolder = cabFolder;
		this.cabStart = cabStart;
		this.cabEnd = cabEnd;
		this.attributes = attributes;
		this.lastWriteTime = lastWriteTime;
		this.length = length;
		initialized = true;
	}

	private CabinetFileInfo(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		cabinetInfo = (CabinetInfo)info.GetValue("cabinetInfo", typeof(CabinetInfo));
		name = info.GetString("name");
		path = info.GetString("path");
		initialized = info.GetBoolean("initialized");
		exists = info.GetBoolean("exists");
		cabFolder = info.GetInt32("cabFolder");
		cabStart = info.GetInt32("cabStart");
		cabEnd = info.GetInt32("cabEnd");
		attributes = (FileAttributes)info.GetValue("attributes", typeof(FileAttributes));
		lastWriteTime = info.GetDateTime("lastWriteTime");
		length = info.GetInt64("length");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("cabinetInfo", cabinetInfo);
		info.AddValue("name", name);
		info.AddValue("path", path);
		info.AddValue("initialized", initialized);
		info.AddValue("exists", exists);
		info.AddValue("cabFolder", cabFolder);
		info.AddValue("cabStart", cabStart);
		info.AddValue("cabEnd", cabEnd);
		info.AddValue("attributes", attributes);
		info.AddValue("lastWriteTime", lastWriteTime);
		info.AddValue("length", length);
	}

	public override string ToString()
	{
		return FullName;
	}

	public override void Delete()
	{
		throw new NotSupportedException();
	}

	internal new void Refresh()
	{
		base.Refresh();
		if (Cabinet != null)
		{
			string fileName = System.IO.Path.Combine(Path, Name);
			CabinetFileInfo file = Cabinet.GetFile(fileName);
			if (file == null)
			{
				throw new FileNotFoundException("File not found in cabinet.", fileName);
			}
			exists = file.exists;
			length = file.length;
			attributes = file.attributes;
			lastWriteTime = file.lastWriteTime;
			cabFolder = file.cabFolder;
		}
	}

	internal void CopyTo(string destFileName)
	{
		CopyTo(destFileName, overwrite: false);
	}

	internal void CopyTo(string destFileName, bool overwrite)
	{
		if (destFileName == null)
		{
			throw new ArgumentNullException("destFileName");
		}
		if (!overwrite && File.Exists(destFileName))
		{
			throw new IOException();
		}
		if (Cabinet == null)
		{
			throw new InvalidOperationException();
		}
		Cabinet.ExtractFile(System.IO.Path.Combine(Path, Name), destFileName);
	}
}
