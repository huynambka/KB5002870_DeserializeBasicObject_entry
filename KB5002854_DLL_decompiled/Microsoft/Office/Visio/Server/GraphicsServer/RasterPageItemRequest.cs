using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageItemRequest
{
	private RasterPageItemTag entityTag;

	private Uri fileUrl;

	private string sequenceId;

	private RasterPageItem item;

	private string fileGuid;

	[DataMember]
	public RasterPageItemTag EntityTag
	{
		get
		{
			return entityTag;
		}
		set
		{
			entityTag = value;
		}
	}

	[DataMember]
	public Uri FileUrl
	{
		get
		{
			return fileUrl;
		}
		set
		{
			fileUrl = value;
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

	[DataMember]
	public string FileGuid
	{
		get
		{
			return fileGuid;
		}
		set
		{
			fileGuid = value;
		}
	}

	[DataMember]
	public string ItemName
	{
		get
		{
			return item.ToString();
		}
		set
		{
			item = (RasterPageItem)Enum.Parse(typeof(RasterPageItem), value);
		}
	}

	internal RasterPageItem Item
	{
		get
		{
			return item;
		}
		set
		{
			item = value;
		}
	}

	internal static bool IsValid(RasterPageItemRequest instance)
	{
		if (instance == null)
		{
			return false;
		}
		if (instance.entityTag == null || (!instance.entityTag.IsEmpty && !RasterPageItemTag.IsValid(instance.entityTag)))
		{
			return false;
		}
		if (instance.fileUrl == null || !instance.fileUrl.IsAbsoluteUri)
		{
			return false;
		}
		if (string.IsNullOrEmpty(instance.sequenceId))
		{
			return false;
		}
		return true;
	}
}
