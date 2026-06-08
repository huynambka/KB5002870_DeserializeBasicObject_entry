using System;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
public abstract class BaseRequestContract
{
	private Uri fileUri;

	private DateTime timeLastModified;

	private int pageNumber;

	private AddonDataSource[] dataSources;

	private bool disableRefresh;

	[DataMember]
	public Uri FileUri
	{
		get
		{
			return fileUri;
		}
		set
		{
			fileUri = value;
		}
	}

	[DataMember(IsRequired = false)]
	public DateTime TimeLastModified
	{
		get
		{
			return timeLastModified;
		}
		set
		{
			timeLastModified = value;
		}
	}

	[DataMember]
	public int PageNumber
	{
		get
		{
			return pageNumber;
		}
		set
		{
			pageNumber = value;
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
	internal bool DisableRefresh
	{
		get
		{
			return disableRefresh;
		}
		set
		{
			disableRefresh = value;
		}
	}

	internal virtual void ValidateRequest()
	{
		if (PageNumber < 1)
		{
			throw new FaultException<VisioGraphicsServiceFault>(ErrorHandler.GenerateException(FaultCode.InvalidPageNumber));
		}
	}
}
