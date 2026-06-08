using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class HybridPersonalSiteLinksList : Microsoft.Office.Server.UserProfiles.ProfileLinkList
{
	internal HybridPersonalSiteLinksList(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal void SetLoneListDataRow(string url, string targetTo)
	{
	}

	internal override void AddListData(string url, string title, string description, string imageUrl, string owner, string targetTo, long type)
	{
	}
}
