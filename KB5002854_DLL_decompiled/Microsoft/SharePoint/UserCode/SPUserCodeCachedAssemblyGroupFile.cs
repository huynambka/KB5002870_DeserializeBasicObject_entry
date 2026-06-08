using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUserCodeCachedAssemblyGroupFile : ISerializable
{
	private const string SerializedGroupRoot = "GroupRoot";

	private const string SerializedFileNameKey = "FileName";

	private const string SerializedStrongNameKey = "StrongName";

	private const string SerializedFileSizeKey = "FileSize";

	private string fileName;

	private string strongName;

	private string groupRoot;

	private long fileSize;

	public string FullFileName => Path.Combine(groupRoot, fileName);

	public string FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
		}
	}

	public string StrongName
	{
		get
		{
			return strongName;
		}
		set
		{
			strongName = value;
		}
	}

	public string GroupRoot
	{
		get
		{
			return groupRoot;
		}
		set
		{
			groupRoot = value;
		}
	}

	public long FileSize
	{
		get
		{
			return fileSize;
		}
		set
		{
			fileSize = value;
		}
	}

	private SPUserCodeCachedAssemblyGroupFile()
	{
	}

	public SPUserCodeCachedAssemblyGroupFile(string groupRoot, string fileName, string strongName, long fileSize)
	{
		this.groupRoot = groupRoot;
		this.fileName = fileName;
		this.strongName = strongName;
		this.fileSize = fileSize;
	}

	public SPUserCodeCachedAssemblyGroupFile(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		groupRoot = info.GetString("GroupRoot");
		fileName = info.GetString("FileName");
		strongName = info.GetString("StrongName");
		fileSize = info.GetInt64("FileSize");
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("GroupRoot", GroupRoot);
		info.AddValue("FileName", FileName);
		info.AddValue("StrongName", StrongName);
		info.AddValue("FileSize", FileSize);
	}
}
