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

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000259 RID: 601
	[ClientCallableType(ServerTypeId = "7b440ce1-d11b-4288-8fb3-eb49ae764a34", Name = "ActivityExtensions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static class SPActivityExtensions
	{
		// Token: 0x06001EDC RID: 7900 RVA: 0x001D1E44 File Offset: 0x001D0044
		[ClientCallableMethod(Name = "GetRecentEditors", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, RESTfulExtensionMethod = true, OperationType = OperationType.Read)]
		internal static IEnumerable<Microsoft.SharePoint.Sharing.Principal> GetRecentEditors(this SPListItem listItem, int daysToSearch, bool checkPermissions = true)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetRecentEditors))
			{
				throw new SPExperimentalFeatureException();
			}
			if (daysToSearch <= 0 || daysToSearch > SPActivityExtensions.MaxDaysBack)
			{
				throw new ArgumentOutOfRangeException("Number Of days should be greater than 0 and less than or equal to " + SPActivityExtensions.MaxDaysBack);
			}
			List<Microsoft.SharePoint.Sharing.Principal> list = new List<Microsoft.SharePoint.Sharing.Principal>();
			SPOperationId spoperationId = SPOperationId.SPActivities_GetRecentEditors;
			if (!SPKillSwitch.IsActivated(SPActivityExtensions.GetRecentEditorsNoAclKillSwitchId, "1/30/2018", "GetRecentEditorsNoAcl"))
			{
				spoperationId = (checkPermissions ? SPOperationId.SPActivities_GetRecentEditors : SPOperationId.SPActivities_GetRecentEditorsNoAcl);
			}
			else
			{
				checkPermissions = true;
			}
			IEnumerable<Microsoft.SharePoint.Sharing.Principal> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPListItem.GetRecentEditors", TaggingUtilities.ReserveTag(24405892U), TaggingUtilities.ReserveTag(24405893U), TaggingUtilities.ReserveTag(24405894U), SPComponentId.SPActivities, SPScenarioId.SharePoint, spoperationId, SPLogType.Diagnostic, null))
			{
				try
				{
					TimeSpan timeSpan = new TimeSpan(daysToSearch, 0, 0, 0);
					listItem.CheckPermissions(SPBasePermissions.EditListItems);
					IList<SPUser> editors = ItemEditorsHelper.GetEditors(listItem, DateTime.UtcNow.Subtract(timeSpan), checkPermissions);
					foreach (SPUser spuser in editors)
					{
						Microsoft.SharePoint.Sharing.Principal principal = new Microsoft.SharePoint.Sharing.Principal(spuser);
						list.Add(principal);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (UnauthorizedAccessException ex)
				{
					ULS.SendTraceTag(24405895U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityExtensions.GetRecentEditors: Exception while getting recent editors. Exception: [{0}]", new object[] { ex });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405896U), ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(24405897U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityExtensions.GetRecentEditors: Exception while getting recent editors. Exception: [{0}]", new object[] { ex2 });
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
				enumerable = list;
			}
			return enumerable;
		}

		// Token: 0x04001546 RID: 5446
		private static readonly int MaxDaysBack = 60;

		// Token: 0x04001547 RID: 5447
		private static readonly Guid GetRecentEditorsNoAclKillSwitchId = new Guid("4491e9aa-6716-4864-b9d0-4acb83d5550d");
	}
}
