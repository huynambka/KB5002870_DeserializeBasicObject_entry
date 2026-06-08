using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(Name = "DocumentsSharedWithGroup", ServerTypeId = "{FD1C076C-AD38-4EDE-BA3E-C1604793F5E6}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SharedWithGroupViewWorker
{
	[ClientCallable]
	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, Guid groupId, bool includeCacheData, bool includeRSIData)
	{
		return GetListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, groupId);
	}

	[ClientCallable]
	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, Guid groupId)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharedWithGroupViewWorker.GetListDataScript", TaggingUtilities.ReserveTag(7915469u), TaggingUtilities.ReserveTag(7886942u), TaggingUtilities.ReserveTag(7886943u), (SPLogType)0))
		{
			try
			{
				if (SPContext.Current == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18948682u), "SharedWithGroupViewWorker.GetListDataScript: SPContext.Current is null");
					return null;
				}
				bool allowRSI = true;
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupSharedWithUsMembership))
				{
					bool success = false;
					allowRSI = IsGroupMemberOrOwner(groupId, out success);
					if (!success)
					{
						allowRSI = false;
					}
				}
				string groupLinkLoginName = SPUnifiedGroup.GetGroupLinkLoginName((UserToGroupLinkType)0, groupId);
				if (!string.IsNullOrEmpty(groupLinkLoginName))
				{
					return SharedWithViewWorker.GetGroupsSharedWithUsListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, groupLinkLoginName, excludeFolders: false, excludeDocuments: false, allowRSI, sPReliabilityMonitor);
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7886944u), "SharedWithGroupViewWorker.GetListDataScript: ListDataScript result null or empty");
			}
			catch (UserProfileApplicationNotAvailableException ex)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8704129u), ex);
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7886945u), ex2);
			}
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
	internal static IEnumerable<SharedWithMeDocument> GetSharedWithGroupDocs(Guid groupId, string sortFieldName = "Modified", bool isAscendingSort = false, int offset = 0, int rowLimit = 30)
	{
		//IL_00eb: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharedWithGroupViewWorker.GetSharedWithGroupDocs", TaggingUtilities.ReserveTag(17896905u), TaggingUtilities.ReserveTag(17896906u), TaggingUtilities.ReserveTag(17896907u), (SPLogType)0);
		try
		{
			if (SPContext.Current == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18948683u), "SharedWithGroupViewWorker.GetListDataScript: SPContext.Current is null");
				throw new InvalidOperationException("SPContext.Current is null");
			}
			bool allowRSI = true;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupSharedWithUsMembership))
			{
				bool success = false;
				allowRSI = IsGroupMemberOrOwner(groupId, out success);
				if (!success)
				{
					allowRSI = false;
				}
			}
			string groupLinkLoginName = SPUnifiedGroup.GetGroupLinkLoginName((UserToGroupLinkType)0, groupId);
			if (!string.IsNullOrEmpty(groupLinkLoginName))
			{
				int totalRows;
				List<SharedWithMeViewListItem> groupsSharedWithUsItems = SharedWithViewWorker.GetGroupsSharedWithUsItems(sortFieldName, isAscendingSort, offset, rowLimit, groupLinkLoginName, excludeFolders: false, excludeDocuments: false, allowRSI, out totalRows);
				IEnumerable<SharedWithMeDocument> result = SharedWithViewWorker.ConvertListItemsToSharedWithMeDocs(groupsSharedWithUsItems, offset);
				sPReliabilityMonitor.Success();
				return result;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17896908u), "SharedWithGroupViewWorker.GetSharedWithGroupDocs: Login name for group link claim is null or empty");
			throw new InvalidOperationException("Login name for group link claim invalid");
		}
		catch (UserProfileApplicationNotAvailableException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17896909u), ex);
			throw;
		}
		catch (SearchServiceNotFoundException ex2)
		{
			SearchServiceNotFoundException ex3 = ex2;
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17896910u), (Exception)(object)ex3);
			throw;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17896911u), ex4);
			throw;
		}
	}

	[ClientCallable]
	public static string GetListHighlightsDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit)
	{
		return null;
	}

	[ClientCallable]
	public static string GetListHighlightsData(int offset, int rowLimit)
	{
		return null;
	}

	private static bool IsGroupMemberOrOwner(Guid groupId, out bool success)
	{
		bool isMember = false;
		bool isOwner = false;
		success = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SharedWithGroupViewWorker.IsGroupMemberOrOwner", TaggingUtilities.ReserveTag(18948684u), TaggingUtilities.ReserveTag(18948685u), TaggingUtilities.ReserveTag(18948686u), (SPLogType)0);
		if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18948687u), "SharedWithViewWorker.IsGroupMemberOrOwner: Current User missing");
			return false;
		}
		string loginName = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
		if (string.IsNullOrEmpty(loginName))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18948688u), "SharedWithViewWorker.IsGroupMemberOrOwner: Current User has null or empty loginName");
			return false;
		}
		if (SPGroupsUtility.GetMembershipStatus(loginName, groupId, out isMember, out isOwner))
		{
			success = true;
			sPReliabilityMonitor.Success();
			return isMember || isOwner;
		}
		sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18948689u), "SharedWithViewWorker.IsGroupMemberOrOwner: Failure occurred in SPGroupsUtility.GetMembershipStatus");
		return false;
	}
}
