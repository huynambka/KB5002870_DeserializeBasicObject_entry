using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("09AEB310-E5ED-4ba2-A58B-440FA42CB09C")]
public sealed class ClrAssemblyFile : ICloneable
{
	private const int DataLoadingBufferSize = 1024;

	private string name;

	private ClrAssemblyFileType type;

	private StringCollection data = new StringCollection();

	[XmlElement(IsNullable = false)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public ClrAssemblyFileType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[Browsable(false)]
	[XmlArrayItem("Block")]
	[XmlArray]
	public StringCollection Data => data;

	object ICloneable.Clone()
	{
		return Clone();
	}

	public ClrAssemblyFile()
	{
	}

	public ClrAssemblyFile(string name)
	{
		Name = name;
	}

	public ClrAssemblyFile(string name, ClrAssemblyFileType type)
	{
		Name = name;
		Type = type;
	}

	public ClrAssemblyFile CopyTo(ClrAssemblyFile obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		obj.Name = Name;
		obj.Type = Type;
		Utils.Copy(Data, obj.Data);
		return obj;
	}

	public ClrAssemblyFile Clone()
	{
		return CopyTo(new ClrAssemblyFile());
	}

	public void LoadData(string path)
	{
		if (path == null)
		{
			throw new ArgumentNullException("path");
		}
		if (!File.Exists(path))
		{
			throw new FileNotFoundException(SR.ClrAssemblyFile_FileNotFound(path));
		}
		FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		byte[] array = new byte[1024];
		int num = 0;
		try
		{
			data.Clear();
			for (num = fileStream.Read(array, 0, 1024); num > 0; num = fileStream.Read(array, 0, 1024))
			{
				data.Add(Convert.ToBase64String(array, 0, num));
			}
		}
		finally
		{
			fileStream.Close();
		}
	}
}
