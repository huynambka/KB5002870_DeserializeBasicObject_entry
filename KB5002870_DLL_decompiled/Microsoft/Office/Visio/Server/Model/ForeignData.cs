using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

[TypeConverter(typeof(ExpandableObjectConverter))]
internal sealed class ForeignData
{
	private ForeignDataType type;

	private byte[] dataStream;

	private object info;

	private Shape ownerShape;

	public ForeignDataType Type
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

	public byte[] DataStream
	{
		get
		{
			return dataStream;
		}
		set
		{
			dataStream = value;
		}
	}

	[TypeConverter(typeof(ExpandableObjectConverter))]
	public object Info
	{
		get
		{
			return info;
		}
		set
		{
			if ((IsMetaFile && value.GetType() != typeof(MetaFileInfo)) || (type == ForeignDataType.Bitmap && value.GetType() != typeof(BitmapInfo)))
			{
				throw new ArgumentException(null, "value");
			}
			if (type == ForeignDataType.Object || type == ForeignDataType.Ink)
			{
				throw new NotImplementedException();
			}
			info = value;
		}
	}

	public bool IsMetaFile
	{
		get
		{
			if (type != ForeignDataType.MetaFile)
			{
				return type == ForeignDataType.EnhancedMetaFile;
			}
			return true;
		}
	}

	public Shape OwnerShape => ownerShape;

	public ForeignData(ForeignDataType type, Shape owner)
	{
		if (type == ForeignDataType.Invalid)
		{
			throw new ArgumentException(null, "type");
		}
		this.type = type;
		ownerShape = owner;
	}

	public static ForeignDataType ParseForeignDataType(string value)
	{
		return value switch
		{
			"MetaFile" => ForeignDataType.MetaFile, 
			"EnhMetaFile" => ForeignDataType.EnhancedMetaFile, 
			"Bitmap" => ForeignDataType.Bitmap, 
			"Object" => ForeignDataType.Object, 
			"Ink" => ForeignDataType.Ink, 
			_ => ForeignDataType.Invalid, 
		};
	}

	public static BitmapCompressionType ParseBitmapCompressionType(string value)
	{
		return value switch
		{
			"BMP" => BitmapCompressionType.Bmp, 
			"JPEG" => BitmapCompressionType.Jpeg, 
			"GIF" => BitmapCompressionType.Gif, 
			"TIFF" => BitmapCompressionType.Tiff, 
			"PNG" => BitmapCompressionType.Png, 
			_ => BitmapCompressionType.Undefined, 
		};
	}
}
