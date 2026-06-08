using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x0200027C RID: 636
	[ClientCallableType(ServerTypeId = "CD7A3904-7390-4780-B7F3-2ED4481423AB", Name = "UserActionAPI", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static class UserActionAPI
	{
		// Token: 0x06002008 RID: 8200 RVA: 0x001D5BF0 File Offset: 0x001D3DF0
		[ClientCallableMethod(RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static void Visit(this SPListItem item, string visitingTime = null)
		{
			DateTime? dateTime = null;
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (string.IsNullOrEmpty(visitingTime))
			{
				dateTime = new DateTime?(DateTime.UtcNow);
			}
			else
			{
				try
				{
					dateTime = new DateTime?(DateTime.Parse(visitingTime).ToUniversalTime());
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(36714327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: Invalid format of input visitingTime", new object[] { ex.ToString() });
					throw new ArgumentException("visitingTime");
				}
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("User: SPListItem.VisitingTime()", TaggingUtilities.ReserveTag(36714328U), TaggingUtilities.ReserveTag(36714329U), TaggingUtilities.ReserveTag(36714330U), SPComponentId.SharePoint, SPFeatureId.SPActivities_Badging, SPOperationId.SPActivities_VisitingTime, SPLogType.Engagement, null))
			{
				try
				{
					item.CheckPermissions(SPBasePermissions.ViewListItems);
					SPUserActionsStorage spuserActionsStorage = new SPUserActionsStorage(item);
					SPUserActionInformation spuserActionInformation = new SPUserActionInformation(item.Web.CurrentUser)
					{
						Type = SPUserActionType.UIView,
						Time = dateTime.Value
					};
					ULS.SendTraceTag(36714331U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserActionAPI:Visit:: Calling Upsert for the user's doc");
					spuserActionsStorage.UpsertUserAction(spuserActionInformation);
					spreliabilityMonitor.Success(null);
				}
				catch (NotSupportedException ex2)
				{
					ULS.SendTraceTag(36714332U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: NotSupportedException failure occurred: {0}", new object[] { ex2 });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36714333U), ex2, null);
					throw;
				}
				catch (UnauthorizedAccessException ex3)
				{
					ULS.SendTraceTag(36714334U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: UnauthorizedAccessException failure occurred: {0}", new object[] { ex3 });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36714335U), ex3, null);
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(36714336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: Unexpected failure occurred: {0}", new object[] { ex4 });
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
			}
		}
	}
}
