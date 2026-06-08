using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPStandardRightsName
{
	internal static readonly SPStandardRightsName FullControl = new SPStandardRightsName("FullControlAccess");

	internal static readonly SPStandardRightsName Modify = new SPStandardRightsName("ModifyAccess");

	internal static readonly SPStandardRightsName Read = new SPStandardRightsName("ReadAccess");

	private string m_ResourceId;

	internal string ResourceId => m_ResourceId;

	private SPStandardRightsName(string resourceId)
	{
		if (string.IsNullOrEmpty(resourceId))
		{
			throw new ArgumentNullException("resourceId");
		}
		m_ResourceId = resourceId;
	}

	public override string ToString()
	{
		return SPResource.GetString(m_ResourceId);
	}
}
