using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FriendlyUrlBasedWeb
{
	private Guid siteIdField;

	private Guid webIdField;

	private string serverRelativeWebUrlField;

	private ChangeType typeOfChangeField;

	public Guid SiteId
	{
		get
		{
			return siteIdField;
		}
		set
		{
			siteIdField = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webIdField;
		}
		set
		{
			webIdField = value;
		}
	}

	public string ServerRelativeWebUrl
	{
		get
		{
			return serverRelativeWebUrlField;
		}
		set
		{
			serverRelativeWebUrlField = value;
		}
	}

	public ChangeType TypeOfChange
	{
		get
		{
			return typeOfChangeField;
		}
		set
		{
			typeOfChangeField = value;
		}
	}
}
