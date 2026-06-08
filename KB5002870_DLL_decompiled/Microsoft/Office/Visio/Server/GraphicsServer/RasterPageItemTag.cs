using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageItemTag
{
	internal static RasterPageItemTag Empty = new RasterPageItemTag();

	private DataMode dataMode;

	private string fileETag;

	[DataMember]
	public string DataModeName
	{
		get
		{
			return dataMode.ToString();
		}
		set
		{
			DataMode = (DataMode)Enum.Parse(typeof(DataMode), value);
		}
	}

	[DataMember]
	public string FileETag
	{
		get
		{
			return fileETag;
		}
		set
		{
			fileETag = value;
		}
	}

	internal DataMode DataMode
	{
		get
		{
			return dataMode;
		}
		set
		{
			dataMode = ((value != DataMode.Static) ? DataMode.Dynamic : DataMode.Static);
		}
	}

	internal bool IsEmpty => object.ReferenceEquals(this, Empty);

	internal RasterPageItemTag(DataMode dataMode, string fileETag)
	{
		if (string.IsNullOrEmpty(fileETag))
		{
			throw new ArgumentException(null, "fileETag");
		}
		DataMode = dataMode;
		this.fileETag = fileETag;
	}

	private RasterPageItemTag()
	{
	}

	public static RasterPageItemTag Parse(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return Empty;
		}
		string[] array = value.Split('_');
		if (array.Length != 2)
		{
			throw new FormatException();
		}
		string value2 = array[0];
		if (!Enum.TryParse<DataMode>(value2, out var result))
		{
			throw new FormatException();
		}
		return new RasterPageItemTag(result, array[1]);
	}

	public override string ToString()
	{
		if (IsEmpty)
		{
			return string.Empty;
		}
		return DataModeName + '_' + fileETag;
	}

	internal static bool IsValid(RasterPageItemTag instance)
	{
		if (instance == null || instance.IsEmpty)
		{
			return false;
		}
		if (string.IsNullOrEmpty(instance.fileETag))
		{
			return false;
		}
		return true;
	}

	internal static void Validate(RasterPageItemRequest request)
	{
		if (request.EntityTag == null || request.EntityTag.FileETag == null)
		{
			request.EntityTag = Empty;
		}
	}
}
