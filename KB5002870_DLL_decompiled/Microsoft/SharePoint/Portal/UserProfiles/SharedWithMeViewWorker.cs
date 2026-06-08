using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Text;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[ClientCallableType(Name = "DocumentsSharedWithMe", ServerTypeId = "{1118EF92-5F52-4DE7-853F-EDF3F1229990}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SharedWithMeViewWorker
{
	[ClientCallable]
	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, bool includeCacheData, bool includeRSIData, int searchOffset)
	{
		return GetListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit);
	}

	[ClientCallable]
	public static string GetListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit)
	{
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		return SharedWithViewWorker.GetListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, ((SPPrincipal)currentUser).LoginName, isHighlightsView: false, excludeFolders: false, excludeDocuments: false);
	}

	[ClientCallable]
	public static string GetListData(string sortFieldName, bool isAscendingSort, int offset, int rowLimit)
	{
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		return SharedWithViewWorker.GetListData(sortFieldName, isAscendingSort, offset, rowLimit, ((SPPrincipal)currentUser).LoginName);
	}

	[ClientCallable]
	internal static string GetFoldersSharedWithMeListDataScript(string webPartQualifier, string sortFieldName, bool isAscendingSort, int offset, int rowLimit, bool renderEmptyList)
	{
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		return SharedWithViewWorker.GetListDataScript(webPartQualifier, sortFieldName, isAscendingSort, offset, rowLimit, ((SPPrincipal)currentUser).LoginName, isHighlightsView: false, excludeFolders: false, excludeDocuments: true);
	}

	internal static IEnumerable<SharedWithMeDocument> GetSharedWithMeDocs(SPRequestUserContext context, SPUser user, int offset, int rowLimit = 10, string sortFieldName = "LastModifiedTime", bool isAscending = false, bool allowExternal = false, bool allowInaccessible = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0104: Expected O, but got Unknown
		bool onlyReadFromIR = false;
		NullableEnum val = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPScenarioId.SharePoint);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPComponentId.ItemReference);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPFeatureId.ItemReference_SWMViewWorker);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPOperationId.ItemReference_SWMViewWorker_GetSharedWithMeDocs);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)null);
		string text = null;
		IncomingRequestQosEvent val6 = new IncomingRequestQosEvent(val4, val, val2, val3, val5, NullableEnum.op_Implicit((Enum)null), true, text, GetSiteSubscriptionIdOrDefault(), ULS.CorrelationGetVisibleID());
		try
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SWMExcludeRSI))
			{
				List<SharedWithMeDocument> swmDocList = SharedWithViewWorker.GetSharedWithResultsAsSharedWithMeDocs(SharedWithViewWorker.GetSearchSortFieldName(sortFieldName), isAscending, offset, rowLimit, user, allowExternal, allowInaccessible, allowRSI: false, onlyReadFromIR).ToList();
				LogSWMItemsMissingFromItemReferencePostMigration(user, swmDocList);
				List<SharedWithMeDocument> result = SortSWMDocs(sortFieldName, isAscending, swmDocList);
				((QosEventBase)val6).SetResult((QosErrorType)0, "Success", 0, (string)null);
				return result;
			}
			List<SharedWithMeDocument> swmDocList2 = SharedWithViewWorker.GetSharedWithResultsAsSharedWithMeDocs(SharedWithViewWorker.GetSearchSortFieldName(sortFieldName), isAscending, offset, rowLimit, user, allowExternal, allowInaccessible, allowRSI: true, onlyReadFromIR).ToList();
			LogSWMItemsMissingFromItemReferencePostMigration(user, swmDocList2);
			List<SharedWithMeDocument> result2 = SortSWMDocs(sortFieldName, isAscending, swmDocList2);
			((QosEventBase)val6).SetResult((QosErrorType)0, (string)null, 0, (string)null);
			return result2;
		}
		catch (InvalidPropertyException ex)
		{
			InvalidPropertyException ex2 = ex;
			ClientServiceException ex3 = new ClientServiceException(((Exception)(object)ex2).Message, (Exception)(object)ex2);
			ex3.ErrorInformation = new ErrorInformation();
			ex3.ErrorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
			((QosEventBase)val6).SetResult((QosErrorType)2, ((object)ex2).ToString(), 0, (string)null);
			throw ex3;
		}
		catch (Exception ex4)
		{
			((QosEventBase)val6).SetResult((QosErrorType)2, ex4.ToString(), 0, (string)null);
			throw;
		}
		finally
		{
			SPLogger.LogEvent((object)val6, (SPLogLevel)4, "GetSharedWithMeDocs", "d:\\dbs\\el\\zlt\\dev\\sps\\Portal\\OM\\Profile\\SharedWithMeViewWorker.cs", 257);
		}
	}

	internal static Guid GetSiteSubscriptionIdOrDefault()
	{
		Guid result = default(Guid);
		if (SPContext.Current.SiteSubscription != null)
		{
			return SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.SiteSubscription.Id);
		}
		return result;
	}

	private static IRMigrationStatus GetIRMigrationStatus(string userLoginName)
	{
		SPServiceContext context = SPServiceContext.GetContext(SPContext.Current.Site);
		UserProfile userProfile = ProfileLoader.GetProfileLoader(context).GetUserProfileManager().GetUserProfile(userLoginName);
		IRMigrationStatus result = null;
		if (userProfile != null && userProfile.PersonalSite != null && userProfile.PersonalSite.RootWeb != null)
		{
			result = IRMigrationStatus.GetIRMigrationStatus(userProfile.PersonalSite.RootWeb);
		}
		return result;
	}

	private static void LogSWMItemsMissingFromItemReferencePostMigration(SPUser user, List<SharedWithMeDocument> swmDocList)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(new Guid("{77ACA41A-EC9A-4718-8BE9-B7E851F42EDD}"), "3/2/2018", "LogSWMItemsMissingFromItemReferencePostMigration") || !ServerApplication.IsSPO || SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SWMIRMigration) || swmDocList == null || swmDocList.Count() == 0)
		{
			return;
		}
		if (user == null)
		{
			user = SPContext.Current.Web.CurrentUser;
		}
		NullableEnum val = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPScenarioId.SharePoint);
		NullableEnum val2 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPComponentId.ItemReference);
		NullableEnum val3 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPFeatureId.ItemReference_SWMViewWorker);
		NullableEnum val4 = NullableEnum.op_Implicit((Enum)Microsoft.SharePoint.GlobalEnums.SPOperationId.ItemReference_SWMViewWorker_LogSWMItemsMissingFromItemReferencePostMigration);
		NullableEnum val5 = NullableEnum.op_Implicit((Enum)null);
		string loginName = ((SPPrincipal)user).LoginName;
		IncomingRequestQosEvent val6 = new IncomingRequestQosEvent(val4, val, val2, val3, val5, NullableEnum.op_Implicit((Enum)null), true, loginName, GetSiteSubscriptionIdOrDefault(), ULS.CorrelationGetVisibleID());
		try
		{
			IRMigrationStatus iRMigrationStatus = null;
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (SharedWithMeDocument swmDoc in swmDocList)
			{
				if ((swmDoc.SWMSourceFlag & 4) != 0)
				{
					continue;
				}
				if (iRMigrationStatus == null)
				{
					iRMigrationStatus = GetIRMigrationStatus(((SPPrincipal)user).LoginName);
					if (iRMigrationStatus == null || iRMigrationStatus.MigrationState != IRMigrationState.Finished)
					{
						((QosEventBase)val6).SetResult((QosErrorType)1, (iRMigrationStatus == null) ? string.Empty : iRMigrationStatus.ToString(), 0, (string)null);
						return;
					}
				}
				if ((num = checked(num + 1)) <= 10)
				{
					string value = $"Counter={num}, TenantId={swmDoc.TenantId}, SiteId={swmDoc.SiteId}, WebId={swmDoc.WebId}, ListId={swmDoc.ListId}, Id={swmDoc.Id}, IRMigrationStatus={((iRMigrationStatus == null) ? string.Empty : iRMigrationStatus.ToString())}, SWMSourceFlag={swmDoc.SWMSourceFlag}";
					stringBuilder.AppendLine(value);
				}
			}
			stringBuilder.AppendLine("Total number of items missing from IR:" + num);
			if (num == 0)
			{
				((QosEventBase)val6).SetResult((QosErrorType)0, "Success", 0, (string)null);
			}
			else
			{
				((QosEventBase)val6).SetResult((QosErrorType)2, "MissingFromIR", 0, stringBuilder.ToString());
			}
		}
		catch (Exception ex)
		{
			((QosEventBase)val6).SetResult((QosErrorType)2, "UnexpectedFailure", 0, ex.ToString());
		}
		finally
		{
			SPLogger.LogEvent((object)val6, (SPLogLevel)4, "LogSWMItemsMissingFromItemReferencePostMigration", "d:\\dbs\\el\\zlt\\dev\\sps\\Portal\\OM\\Profile\\SharedWithMeViewWorker.cs", 376);
		}
	}

	private static List<SharedWithMeDocument> SortSWMDocs(string sortFieldName, bool isAscending, List<SharedWithMeDocument> swmDocList)
	{
		if (swmDocList == null || swmDocList.Count() <= 1)
		{
			return swmDocList;
		}
		List<SharedWithMeDocument> result = swmDocList;
		try
		{
			if (isAscending)
			{
				switch (sortFieldName)
				{
				case "LinkFilename":
					result = swmDocList.OrderBy((SharedWithMeDocument x) => x.FileLeafRef).ToList();
					break;
				case "ModifiedBy":
					result = swmDocList.OrderBy((SharedWithMeDocument x) => (x.Editors != null && x.Editors.FirstOrDefault() != null) ? x.Editors.FirstOrDefault().Title : "").ToList();
					break;
				case "Modified":
					result = swmDocList.OrderBy((SharedWithMeDocument x) => x.Modified).ToList();
					break;
				default:
					result = swmDocList.OrderBy((SharedWithMeDocument x) => x.Modified).ToList();
					ULS.SendTraceTag(23453967u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker::SortSWMDocs: unexpected sortFieldName: {0}", sortFieldName);
					break;
				}
			}
			else
			{
				switch (sortFieldName)
				{
				case "LinkFilename":
					result = swmDocList.OrderByDescending((SharedWithMeDocument x) => x.FileLeafRef).ToList();
					break;
				case "ModifiedBy":
					result = swmDocList.OrderByDescending((SharedWithMeDocument x) => (x.Editors != null && x.Editors.FirstOrDefault() != null) ? x.Editors.FirstOrDefault().Title : "").ToList();
					break;
				case "Modified":
					result = swmDocList.OrderByDescending((SharedWithMeDocument x) => x.Modified).ToList();
					break;
				default:
					result = swmDocList.OrderByDescending((SharedWithMeDocument x) => x.Modified).ToList();
					ULS.SendTraceTag(23453968u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker::SortSWMDocs: unexpected sortFieldName: {0}", sortFieldName);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23453969u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker::SortSWMDocs: Fail to sort SharedWithMeDocument list. Exception Message: {0}", ex.Message);
		}
		return result;
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read)]
	internal static IEnumerable<SharedWithMeDocument> GetSharedWithMeDocs(SPRequestUserContext context, int offset, int rowLimit = 10, string sortFieldName = "LastModifiedTime", bool isAscending = false, bool allowExternal = false, bool allowInaccessible = false)
	{
		return GetSharedWithMeDocs(context, null, offset, rowLimit, sortFieldName, isAscending, allowExternal, allowInaccessible);
	}

	[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read, IsBeta = true)]
	internal static string GetSharedWithMeDiagnostics(SPRequestUserContext context, int offset, int rowLimit = 10, string sortFieldName = "LastModifiedTime", bool isAscendingSort = false, bool isVerbose = true)
	{
		string empty = string.Empty;
		SharedWithMeDiagnostics sharedWithMeDiagnostics = new SharedWithMeDiagnostics();
		return sharedWithMeDiagnostics.ConductDiagnostics(offset, rowLimit, sortFieldName, isAscendingSort, isVerbose);
	}
}
