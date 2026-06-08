using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeploymentStatus
{
	private SPDeploymentObjectType objectType = (SPDeploymentObjectType)1;

	private string objectUrl;

	private Guid objectId = Guid.Empty;

	private string exportChangeToken;

	private SPIncludeDescendants includeDescendants = (SPIncludeDescendants)2;

	public SPDeploymentObjectType ObjectType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return objectType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			objectType = value;
		}
	}

	public string Url
	{
		get
		{
			return objectUrl;
		}
		set
		{
			objectUrl = value;
		}
	}

	public Guid Id
	{
		get
		{
			return objectId;
		}
		set
		{
			objectId = value;
		}
	}

	public string LastExportChangeToken
	{
		get
		{
			return exportChangeToken;
		}
		set
		{
			exportChangeToken = value;
		}
	}

	public SPIncludeDescendants IncludeDescendants
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return includeDescendants;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			includeDescendants = value;
		}
	}
}
