using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageTag
{
	internal static RasterPageTag Empty = new RasterPageTag();

	private DataMode dataMode;

	private string fileETag;

	private string outputETag;

	private string sequenceId;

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

	[DataMember]
	public string OutputETag
	{
		get
		{
			return outputETag;
		}
		set
		{
			outputETag = value;
		}
	}

	[DataMember]
	public string SequenceId
	{
		get
		{
			return sequenceId;
		}
		set
		{
			sequenceId = value;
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

	internal RasterPageTag(DataMode dataMode, string fileETag, string outputETag, string sequenceId)
	{
		if (string.IsNullOrEmpty(fileETag))
		{
			throw new ArgumentException(null, "fileETag");
		}
		if (string.IsNullOrEmpty(outputETag))
		{
			throw new ArgumentException(null, "outputETag");
		}
		if (string.IsNullOrEmpty(sequenceId))
		{
			throw new ArgumentException(null, "sequenceId");
		}
		DataMode = dataMode;
		this.fileETag = fileETag;
		this.outputETag = outputETag;
		this.sequenceId = sequenceId;
	}

	private RasterPageTag()
	{
	}

	internal static RasterPageTag Parse(string stringValue)
	{
		if (string.IsNullOrEmpty(stringValue))
		{
			return Empty;
		}
		string[] array = stringValue.Split('_');
		if (array.Length != 4)
		{
			throw new FormatException();
		}
		string value = array[0];
		if (!Enum.TryParse<DataMode>(value, out var result))
		{
			throw new FormatException();
		}
		return new RasterPageTag(result, array[1], array[2], array[3]);
	}

	internal static bool IsValid(RasterPageTag instance)
	{
		if (instance == null || instance.IsEmpty)
		{
			return false;
		}
		if (string.IsNullOrEmpty(instance.fileETag))
		{
			return false;
		}
		if (string.IsNullOrEmpty(instance.outputETag))
		{
			return false;
		}
		if (string.IsNullOrEmpty(instance.sequenceId))
		{
			return false;
		}
		return true;
	}

	internal static void Validate(RasterPageRequest request)
	{
		if (request.EntityTag == null || request.EntityTag.FileETag == null || request.EntityTag.OutputETag == null || request.EntityTag.SequenceId == null)
		{
			request.EntityTag = Empty;
		}
	}

	internal new string ToString()
	{
		if (IsEmpty)
		{
			return string.Empty;
		}
		return DataModeName + '_' + fileETag + '_' + outputETag + '_' + sequenceId;
	}
}
