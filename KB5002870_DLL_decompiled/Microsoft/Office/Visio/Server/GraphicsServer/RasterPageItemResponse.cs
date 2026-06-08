using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageItemResponse
{
	private RasterPageItemResponseCode responseCode;

	private RasterPageItemTag entityTag;

	private byte[] itemData;

	[DataMember]
	public RasterPageItemResponseCode ResponseCode
	{
		get
		{
			return responseCode;
		}
		set
		{
			responseCode = value;
		}
	}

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
	public byte[] ItemData
	{
		get
		{
			return itemData;
		}
		set
		{
			itemData = value;
		}
	}

	private RasterPageItemResponse(RasterPageItemResponseCode responseCode)
	{
		this.responseCode = responseCode;
	}

	internal static RasterPageItemResponse CreateResponseNotModified(RasterPageItemRequest request)
	{
		if (!RasterPageItemRequest.IsValid(request))
		{
			throw new ArgumentException(null, "request");
		}
		RasterPageItemResponse rasterPageItemResponse = new RasterPageItemResponse(RasterPageItemResponseCode.NotModified);
		rasterPageItemResponse.entityTag = request.EntityTag;
		return rasterPageItemResponse;
	}

	internal static RasterPageItemResponse CreateResponseOK(RasterPageItemTag entityTag, byte[] itemData)
	{
		if (!RasterPageItemTag.IsValid(entityTag))
		{
			throw new ArgumentNullException("entityTag");
		}
		if (itemData == null)
		{
			throw new ArgumentNullException("itemData");
		}
		RasterPageItemResponse rasterPageItemResponse = new RasterPageItemResponse(RasterPageItemResponseCode.OK);
		rasterPageItemResponse.entityTag = entityTag;
		rasterPageItemResponse.itemData = itemData;
		return rasterPageItemResponse;
	}

	internal static bool IsValid(RasterPageItemResponse instance)
	{
		if (instance == null)
		{
			return false;
		}
		switch (instance.responseCode)
		{
		case RasterPageItemResponseCode.NotModified:
			if (!RasterPageItemTag.IsValid(instance.entityTag) || instance.itemData != null)
			{
				return false;
			}
			break;
		case RasterPageItemResponseCode.OK:
			if (!RasterPageItemTag.IsValid(instance.entityTag) || instance.itemData == null)
			{
				return false;
			}
			break;
		default:
			return false;
		}
		return true;
	}
}
