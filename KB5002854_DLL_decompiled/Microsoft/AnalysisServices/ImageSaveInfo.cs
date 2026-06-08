using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("C30C4ED9-32DA-4a46-9366-C05D8A1D8796")]
public sealed class ImageSaveInfo
{
	private string databaseId;

	private Stream targetDbStream;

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

	public Stream TargetDbStream
	{
		get
		{
			return targetDbStream;
		}
		set
		{
			targetDbStream = value;
		}
	}

	public ImageSaveInfo()
	{
	}

	public ImageSaveInfo(string databaseId, Stream targetDbStream)
	{
		DatabaseId = databaseId;
		TargetDbStream = targetDbStream;
	}
}
