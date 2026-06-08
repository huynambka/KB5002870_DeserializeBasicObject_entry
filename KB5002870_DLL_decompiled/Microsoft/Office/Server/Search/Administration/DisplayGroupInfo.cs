using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public class DisplayGroupInfo
{
	private string name;

	private string description;

	private string siteUrl;

	private string consumerName;

	private bool displayInAdminUI;

	private bool isUndeletable;

	private int id;

	private int defaultScopeID;

	private DateTime lastModifiedTime;

	private string lastModifiedBy;

	private bool isDeleted;

	[DataMember]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[DataMember]
	public string SiteUrl
	{
		get
		{
			return siteUrl;
		}
		set
		{
			siteUrl = value;
		}
	}

	[DataMember]
	public string ConsumerName
	{
		get
		{
			return consumerName;
		}
		set
		{
			consumerName = value;
		}
	}

	[DataMember]
	public bool DisplayInAdminUI
	{
		get
		{
			return displayInAdminUI;
		}
		set
		{
			displayInAdminUI = value;
		}
	}

	[DataMember]
	public bool IsUndeletable
	{
		get
		{
			return isUndeletable;
		}
		set
		{
			isUndeletable = value;
		}
	}

	[DataMember]
	public int Id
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

	[DataMember]
	public int DefaultScopeID
	{
		get
		{
			return defaultScopeID;
		}
		set
		{
			defaultScopeID = value;
		}
	}

	[DataMember]
	public DateTime LastModifiedTime
	{
		get
		{
			return lastModifiedTime;
		}
		set
		{
			lastModifiedTime = value;
		}
	}

	[DataMember]
	public string LastModifiedBy
	{
		get
		{
			return lastModifiedBy;
		}
		set
		{
			lastModifiedBy = value;
		}
	}

	[DataMember]
	public bool IsDeleted
	{
		get
		{
			return isDeleted;
		}
		set
		{
			isDeleted = value;
		}
	}

	public DisplayGroupInfo()
	{
	}

	internal DisplayGroupInfo(ScopeDisplayGroup displayGroup)
	{
		if (displayGroup == null)
		{
			throw new ArgumentNullException("displayGroup");
		}
		DefaultScopeID = displayGroup.defaultScopeID;
		Description = displayGroup.Description;
		DisplayInAdminUI = displayGroup.DisplayInAdminUI;
		Id = displayGroup.ID;
		LastModifiedBy = displayGroup.LastModifiedBy;
		LastModifiedTime = displayGroup.LastModifiedTime;
		Name = displayGroup.Name;
		SPSite owningSite = displayGroup.OwningSite;
		try
		{
			SiteUrl = owningSite.Url;
			ConsumerName = Consumer.GetAsConsumerName(owningSite);
		}
		finally
		{
			((IDisposable)owningSite)?.Dispose();
		}
		IsUndeletable = displayGroup.IsUndeletable;
	}
}
