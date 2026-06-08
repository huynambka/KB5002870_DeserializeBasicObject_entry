using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public class ScopeInfo
{
	private string siteUrl;

	private string consumerName;

	private string name;

	private string description;

	private bool displayInAdminUI;

	private string alternateResultsPage;

	private ScopeCompilationType compilationType;

	private int id;

	private ScopeCompilationState compilationState;

	private DateTime lastCompilationTime;

	private DateTime lastModifiedTime;

	private string lastModifiedBy;

	private bool isDeleted;

	private string filter;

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
	public string AlternateResultsPage
	{
		get
		{
			return alternateResultsPage;
		}
		set
		{
			alternateResultsPage = value;
		}
	}

	[DataMember]
	public ScopeCompilationType CompilationType
	{
		get
		{
			return compilationType;
		}
		set
		{
			compilationType = value;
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
	public ScopeCompilationState CompilationState
	{
		get
		{
			return compilationState;
		}
		set
		{
			compilationState = value;
		}
	}

	[DataMember]
	public DateTime LastCompilationTime
	{
		get
		{
			return lastCompilationTime;
		}
		set
		{
			lastCompilationTime = value;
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

	[DataMember]
	public string Filter
	{
		get
		{
			return filter;
		}
		set
		{
			filter = value;
		}
	}

	public ScopeInfo()
	{
	}

	internal ScopeInfo(Scope scope)
	{
		Name = scope.Name;
		Description = scope.Description;
		SPSite owningSite = scope.OwningSite;
		try
		{
			SiteUrl = ((owningSite != null) ? owningSite.Url : null);
			ConsumerName = Consumer.GetAsConsumerName(owningSite);
		}
		finally
		{
			((IDisposable)owningSite)?.Dispose();
		}
		DisplayInAdminUI = !scope.isHidden;
		AlternateResultsPage = scope.AlternateResultsPage;
		CompilationType = scope.CompilationType;
		LastModifiedBy = scope.LastModifiedBy;
		Id = scope.ID;
		Filter = scope.Filter;
	}
}
