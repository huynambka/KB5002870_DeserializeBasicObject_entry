using System;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DataFile : ICloneable
{
	[DataMember]
	private string name;

	internal static readonly MethodInfo M_GetName = OpUtil.GetMethodOperator(() => new DataFile().GetName());

	[DataMember]
	internal MemoryStream WriteStream { get; set; }

	[DataMember]
	internal SPFile File { get; set; }

	public event EventHandler OnChanged;

	public event EventHandler OnChanging;

	public string GetName()
	{
		return name;
	}

	public void SetName(string name)
	{
		SetName(name, fireEvents: true);
	}

	internal void SetName(string name, bool fireEvents)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (this.name != name)
		{
			if (fireEvents && this.OnChanging != null)
			{
				this.OnChanging(this, null);
			}
			this.name = name;
			if (fireEvents && this.OnChanged != null)
			{
				this.OnChanged(this, null);
			}
		}
	}

	public Stream GetWriteStream()
	{
		return GetWriteStream(fireEvents: true);
	}

	internal Stream GetWriteStream(bool fireEvents)
	{
		if (fireEvents && this.OnChanging != null)
		{
			this.OnChanging(this, null);
		}
		if (WriteStream == null || !WriteStream.CanWrite)
		{
			WriteStream = new MemoryStream();
		}
		if (fireEvents && this.OnChanged != null)
		{
			this.OnChanged(this, null);
		}
		return WriteStream;
	}

	public Stream GetReadStream()
	{
		if (File != null)
		{
			return File.OpenBinaryStream();
		}
		return null;
	}

	public object Clone()
	{
		DataFile dataFile = new DataFile();
		dataFile.File = File;
		dataFile.WriteStream = WriteStream;
		dataFile.name = name;
		return dataFile;
	}
}
