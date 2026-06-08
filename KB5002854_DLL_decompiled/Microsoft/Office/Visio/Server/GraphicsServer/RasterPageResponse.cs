using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageResponse
{
	private RasterPageResponseCode responseCode;

	private RasterPageTag entityTag;

	private RasterPageInfo pageInfo;

	private AddonDataSource[] dataSources;

	[DataMember]
	public RasterPageResponseCode ResponseCode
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
	public RasterPageTag EntityTag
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
	public RasterPageInfo PageInfo
	{
		get
		{
			return pageInfo;
		}
		set
		{
			pageInfo = value;
		}
	}

	[DataMember]
	public AddonDataSource[] DataSources
	{
		get
		{
			return dataSources;
		}
		set
		{
			dataSources = value;
		}
	}

	private RasterPageResponse(RasterPageResponseCode responseCode)
	{
		this.responseCode = responseCode;
	}

	internal static RasterPageResponse CreateResponseNotModified(RasterPageRequest request)
	{
		if (!RasterPageRequest.IsValid(request))
		{
			throw new ArgumentException(null, "request");
		}
		RasterPageResponse rasterPageResponse = new RasterPageResponse(RasterPageResponseCode.NotModified);
		rasterPageResponse.entityTag = request.EntityTag;
		return rasterPageResponse;
	}

	internal static RasterPageResponse CreateResponseOK(RasterPageTag entityTag, RasterPageInfo pageInfo)
	{
		if (!RasterPageTag.IsValid(entityTag))
		{
			throw new ArgumentException(null, "entityTag");
		}
		if (!RasterPageInfo.IsValid(pageInfo))
		{
			throw new ArgumentException(null, "pageInfo");
		}
		RasterPageResponse rasterPageResponse = new RasterPageResponse(RasterPageResponseCode.OK);
		rasterPageResponse.EntityTag = entityTag;
		rasterPageResponse.pageInfo = pageInfo;
		return rasterPageResponse;
	}

	internal static RasterPageResponse CreateDataSourcesResponse(AddonDataSource[] dataSources)
	{
		if (dataSources == null || dataSources.Length == 0)
		{
			throw new ArgumentException(null, "dataSources");
		}
		RasterPageResponse rasterPageResponse = new RasterPageResponse(RasterPageResponseCode.DataSources);
		rasterPageResponse.dataSources = dataSources;
		return rasterPageResponse;
	}

	internal static bool IsValid(RasterPageResponse instance)
	{
		if (instance == null)
		{
			return false;
		}
		switch (instance.responseCode)
		{
		case RasterPageResponseCode.NotModified:
			if (!RasterPageTag.IsValid(instance.entityTag) || instance.pageInfo != null || instance.dataSources != null)
			{
				return false;
			}
			break;
		case RasterPageResponseCode.OK:
			if (!RasterPageTag.IsValid(instance.entityTag) || !RasterPageInfo.IsValid(instance.pageInfo) || instance.dataSources != null)
			{
				return false;
			}
			break;
		case RasterPageResponseCode.DataSources:
			if (instance.entityTag != null || instance.pageInfo != null || instance.dataSources == null || instance.dataSources.Length == 0)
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
