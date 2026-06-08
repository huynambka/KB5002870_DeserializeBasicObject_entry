using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
[Serializable]
public class TrustedLocation : SPPersistedObject
{
	[Persisted]
	private string url = string.Empty;

	[Persisted]
	private string displayUrl;

	[Persisted]
	private RepositoryLocationType repositoryLocationType;

	[Persisted]
	private TrustedFileType fileType;

	[Persisted]
	private Guid siteCollectionGuid;

	[Persisted]
	private Guid listID;

	[Persisted]
	private Guid siteID;

	[Persisted]
	private string description;

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
		}
	}

	public string DisplayUrl
	{
		get
		{
			return displayUrl;
		}
		set
		{
			displayUrl = value;
		}
	}

	public string UrlPath
	{
		get
		{
			Uri uri = new Uri(Url);
			return uri.AbsolutePath;
		}
	}

	public RepositoryLocationType RepositoryLocationType
	{
		get
		{
			return repositoryLocationType;
		}
		set
		{
			repositoryLocationType = value;
		}
	}

	public TrustedFileType FileType
	{
		get
		{
			return fileType;
		}
		set
		{
			fileType = value;
		}
	}

	public Guid SiteCollectionGuid
	{
		get
		{
			return siteCollectionGuid;
		}
		set
		{
			siteCollectionGuid = value;
		}
	}

	public Guid ListID
	{
		get
		{
			return listID;
		}
		set
		{
			listID = value;
		}
	}

	public Guid SiteID
	{
		get
		{
			return siteID;
		}
		set
		{
			siteID = value;
		}
	}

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

	public override string TypeName
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return "PerformancePoint Services Trusted Location";
		}
	}

	public TrustedLocation()
	{
	}

	internal TrustedLocation(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}
}
