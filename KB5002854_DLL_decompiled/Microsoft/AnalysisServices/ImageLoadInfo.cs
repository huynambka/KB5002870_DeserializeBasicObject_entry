using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("9ECB4262-D3DF-4d08-8C17-E29DD49A42F6")]
public sealed class ImageLoadInfo
{
	private string databaseId;

	private string databaseName;

	private ReadWriteMode readWriteMode;

	private Stream sourceDbStream;

	public string DatabaseId
	{
		get
		{
			return databaseId;
		}
		set
		{
			value = Utils.Trim(value);
			if (value != null && !Utils.IsSyntacticallyValidID(value, typeof(Database), out var error))
			{
				throw new ArgumentException(error);
			}
			databaseId = value;
		}
	}

	public string DatabaseName
	{
		get
		{
			return databaseName;
		}
		set
		{
			value = Utils.Trim(value);
			if (value != null && !Utils.IsSyntacticallyValidName(value, typeof(Database), out var error))
			{
				throw new ArgumentException(error);
			}
			databaseName = value;
		}
	}

	public ReadWriteMode DatabaseReadWriteMode
	{
		get
		{
			return readWriteMode;
		}
		set
		{
			readWriteMode = value;
		}
	}

	public Stream SourceDbStream
	{
		get
		{
			return sourceDbStream;
		}
		set
		{
			sourceDbStream = value;
		}
	}

	public ImageLoadInfo()
		: this(null, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public ImageLoadInfo(string databaseId, string databaseName, Stream sourceDbStream, ReadWriteMode readWriteMode)
	{
		DatabaseId = databaseId;
		DatabaseName = databaseName;
		DatabaseReadWriteMode = readWriteMode;
		SourceDbStream = sourceDbStream;
	}
}
