using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(ServerTypeId = "7b440ce1-d11b-4288-8fb3-eb49ae764a34", Name = "ActivityExtensions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
internal static class SPActivityExtensions
{
	private static readonly int MaxDaysBack = 60;

	private static readonly Guid GetRecentEditorsNoAclKillSwitchId = new Guid("4491e9aa-6716-4864-b9d0-4acb83d5550d");

	[ClientCallableMethod(Name = "GetRecentEditors", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, RESTfulExtensionMethod = true, OperationType = OperationType.Read)]
	internal static IEnumerable<Principal> GetRecentEditors(this SPListItem listItem, int daysToSearch, bool checkPermissions = true)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetRecentEditors))
		{
			throw new SPExperimentalFeatureException();
		}
		if (daysToSearch <= 0 || daysToSearch > MaxDaysBack)
		{
			throw new ArgumentOutOfRangeException("Number Of days should be greater than 0 and less than or equal to " + MaxDaysBack);
		}
		IList<SPUser> list = null;
		List<Principal> list2 = new List<Principal>();
		SPOperationId sPOperationId = SPOperationId.SPActivities_GetRecentEditors;
		if (!SPKillSwitch.IsActivated(GetRecentEditorsNoAclKillSwitchId, "1/30/2018", "GetRecentEditorsNoAcl"))
		{
			sPOperationId = (checkPermissions ? SPOperationId.SPActivities_GetRecentEditors : SPOperationId.SPActivities_GetRecentEditorsNoAcl);
		}
		else
		{
			checkPermissions = true;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPListItem.GetRecentEditors", TaggingUtilities.ReserveTag(24405892u), TaggingUtilities.ReserveTag(24405893u), TaggingUtilities.ReserveTag(24405894u), SPComponentId.SPActivities, SPScenarioId.SharePoint, sPOperationId, SPLogType.Diagnostic);
		try
		{
			TimeSpan value = new TimeSpan(daysToSearch, 0, 0, 0);
			listItem.CheckPermissions(SPBasePermissions.EditListItems);
			list = ItemEditorsHelper.GetEditors(listItem, DateTime.UtcNow.Subtract(value), checkPermissions);
			foreach (SPUser item2 in list)
			{
				Principal item = new Principal(item2);
				list2.Add(item);
			}
			sPReliabilityMonitor.Success();
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(24405895u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityExtensions.GetRecentEditors: Exception while getting recent editors. Exception: [{0}]", ex);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405896u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24405897u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityExtensions.GetRecentEditors: Exception while getting recent editors. Exception: [{0}]", ex2);
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
		return list2;
	}
}
