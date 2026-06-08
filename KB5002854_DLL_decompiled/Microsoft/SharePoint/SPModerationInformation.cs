using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPModerationInformation
{
	internal const string strModerationStatus = "_ModerationStatus";

	internal const string strModerationComments = "_ModerationComments";

	private SPListItem m_Item;

	public SPModerationStatusType Status
	{
		get
		{
			return (SPModerationStatusType)Convert.ToInt32(m_Item["_ModerationStatus"]);
		}
		set
		{
			m_Item["_ModerationStatus"] = (int)value;
		}
	}

	public string Comment
	{
		get
		{
			return (string)m_Item["_ModerationComments"];
		}
		set
		{
			m_Item["_ModerationComments"] = value;
		}
	}

	internal SPModerationInformation(SPListItem item)
	{
		m_Item = item;
	}
}
