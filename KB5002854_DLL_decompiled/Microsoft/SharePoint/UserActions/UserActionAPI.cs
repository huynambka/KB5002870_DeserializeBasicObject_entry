using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions;

[ClientCallableType(ServerTypeId = "CD7A3904-7390-4780-B7F3-2ED4481423AB", Name = "UserActionAPI", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal static class UserActionAPI
{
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
			dateTime = DateTime.UtcNow;
		}
		else
		{
			try
			{
				dateTime = DateTime.Parse(visitingTime).ToUniversalTime();
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(36714327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: Invalid format of input visitingTime", ex.ToString());
				throw new ArgumentException("visitingTime");
			}
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("User: SPListItem.VisitingTime()", TaggingUtilities.ReserveTag(36714328u), TaggingUtilities.ReserveTag(36714329u), TaggingUtilities.ReserveTag(36714330u), SPComponentId.SharePoint, SPFeatureId.SPActivities_Badging, SPOperationId.SPActivities_VisitingTime);
		try
		{
			item.CheckPermissions(SPBasePermissions.ViewListItems);
			SPUserActionsStorage sPUserActionsStorage = new SPUserActionsStorage(item);
			SPUserActionInformation sPUserActionInformation = new SPUserActionInformation(item.Web.CurrentUser);
			sPUserActionInformation.Type = SPUserActionType.UIView;
			sPUserActionInformation.Time = dateTime.Value;
			SPUserActionInformation userActionInfo = sPUserActionInformation;
			ULS.SendTraceTag(36714331u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserActionAPI:Visit:: Calling Upsert for the user's doc");
			sPUserActionsStorage.UpsertUserAction(userActionInfo);
			sPReliabilityMonitor.Success();
		}
		catch (NotSupportedException ex2)
		{
			ULS.SendTraceTag(36714332u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: NotSupportedException failure occurred: {0}", ex2);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36714333u), ex2);
			throw;
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(36714334u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: UnauthorizedAccessException failure occurred: {0}", ex3);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36714335u), ex3);
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(36714336u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserActionAPI:Visit:: Unexpected failure occurred: {0}", ex4);
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
	}
}
