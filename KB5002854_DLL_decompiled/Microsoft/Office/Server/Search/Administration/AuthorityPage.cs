using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AuthorityPage
{
	private Uri url;

	private float level;

	private AuthorityPageStatus status;

	internal AuthorityPageCollection parent;

	[DataMember]
	public Uri Url
	{
		get
		{
			return url;
		}
		private set
		{
			url = value;
		}
	}

	[DataMember]
	public float Level
	{
		get
		{
			return level;
		}
		set
		{
			level = value;
		}
	}

	[DataMember]
	public AuthorityPageStatus Status
	{
		get
		{
			return status;
		}
		private set
		{
			status = value;
		}
	}

	internal AuthorityPage(AuthorityPageCollection parent, string urlString, float level)
	{
		this.parent = parent;
		url = new Uri(urlString);
		this.level = level;
		status = AuthorityPageStatus.StatusNotInitialized;
	}

	internal void UpdateInternal(float lvl, AuthorityPageStatus stat)
	{
		level = lvl;
		status = stat;
	}

	internal void UpdateStatus(AuthorityPageStatus stat)
	{
		status = stat;
	}

	public void Delete()
	{
		parent.Remove(this);
	}
}
