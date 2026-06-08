using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public sealed class RasterPageRequest
{
	private string id;

	private RasterPageTag entityTag;

	private Uri fileUrl;

	private long pageId;

	private DataMode dataMode;

	private AddonDataSource[] dataSources;

	private string refreshCookie;

	private string fileGuid;

	private HighContrastSettings highContrastSettings;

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
	internal string RefreshCookie
	{
		get
		{
			return refreshCookie;
		}
		set
		{
			refreshCookie = value;
		}
	}

	[DataMember]
	internal string FileGuid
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
	public long PageId
	{
		get
		{
			return pageId;
		}
		set
		{
			pageId = value;
		}
	}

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

	[DataMember]
	public HighContrastSettings HighContrastSettings
	{
		get
		{
			return highContrastSettings;
		}
		set
		{
			highContrastSettings = value;
		}
	}

	internal string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	internal string PageIdString
	{
		get
		{
			if (PageId == -1)
			{
				return "default page ID";
			}
			return PageId.ToString(CultureInfo.InvariantCulture);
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
			if (value == DataMode.Static || value == DataMode.DynamicSafe || value == DataMode.Dynamic)
			{
				dataMode = value;
				return;
			}
			throw new ArgumentException(null, "value");
		}
	}

	internal static bool IsValid(RasterPageRequest instance)
	{
		if (instance == null)
		{
			return false;
		}
		if (instance.entityTag == null || (!instance.entityTag.IsEmpty && !RasterPageTag.IsValid(instance.entityTag)))
		{
			return false;
		}
		if (instance.fileUrl == null || !instance.fileUrl.IsAbsoluteUri)
		{
			return false;
		}
		return true;
	}
}
