using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public class EcmDocumentRouter
{
	private const string s_strTargetListCurrentFolder = "dlc_CurrentFolder";

	private const string s_strTargetListCurrentFileCount = "dlc_CurrentFileCount";

	private const int MAX_FILES_PER_FOLDER = 2000;

	private const string SendToRecordCenterEvent = "SendToRecordCenter";

	private const string RecordTypeParam = "Type";

	private const string FileType = "File";

	private const string DocSetType = "DocSet";

	internal const string ContentTypeFieldName = "_ComparableContentTypeName";

	internal const string FileNameParam = "FileName";

	internal const string FinalUrlParam = "Fnl";

	internal const string LinkUrlParam = "Lnk";

	internal const string RootFolderParam = "RootFolder";

	internal const string DisplayTypeParam = "MType";

	internal const string IsDocSetParam = "IsDocSet";

	internal const string MessageSuccess = "Success";

	internal const string MessageNoRulesMatched = "NoRulesMatched";

	internal const string MessageTargetNotFound = "TargetNotFound";

	internal const string MessageNotYetApproved = "NotYetApproved";

	internal const string DocumentMissingProperties = "MissingProps";

	internal const uint MAX_ROUTING_MILLISECONDS = 3000u;

	internal const string UniversalContentType = "*";

	internal static string PropagatedPropertiesXmlKey = RouterFieldNames.RoutingExistingProperties;

	internal EcmDocumentRoutingWeb edrWeb;

	private SPWeb parentWeb;

	private EcmDocumentRouterRuleCollection routingRules;

	private TaxonomySession taxSession;

	private static Guid RetryUpdateTargetFileKillSwitch = new Guid("B3C1CC5C-626B-46D7-8BEB-640FEFBD3CD5");

	private static Guid DoNotUpdateDocsFieldKillSwitch = new Guid("033A747A-095E-49B0-85F7-B148FC451D59");

	internal TaxonomySession RouterTaxonomySession
	{
		get
		{
			if (taxSession == null)
			{
				taxSession = new TaxonomySession(parentWeb.Site);
			}
			return taxSession;
		}
	}

	internal EcmDocumentRouterRuleCollection RoutingRules
	{
		get
		{
			if (routingRules == null)
			{
				routingRules = edrWeb.ElevatedCachedRuleList;
			}
			return routingRules;
		}
	}

	internal EcmDocumentRouter(EcmDocumentRoutingWeb edrWeb)
	{
		this.edrWeb = edrWeb;
		parentWeb = edrWeb.ContextWeb;
		parentWeb.Lists.IncludeRootFolder = true;
	}

	private static bool UseRetryUpdateTargetFile()
	{
		return !SPKillSwitch.IsActivated(RetryUpdateTargetFileKillSwitch, "3/20/2017", "UseRetryUpdateTargetFile");
	}

	public string GetFinalRoutingDestinationFolderUrl(SPListItem itemToRoute)
	{
		EcmDocumentRouterResultProperties resultProps;
		return GetFinalRoutingDestinationFolderUrl(itemToRoute, null, out resultProps);
	}

	private string GetFinalRoutingDestinationFolderUrl(SPListItem itemToRoute, Hashtable properties, out EcmDocumentRouterResultProperties resultProps)
	{
		if (properties == null)
		{
			properties = GetHashtableForListItemProperties(itemToRoute, dropSharePointGroups: false);
		}
		return GetFinalRoutingDestinationFolderUrl(properties, out resultProps);
	}

	public string GetFinalRoutingDestinationFolderUrl(RecordsRepositoryProperty[] rrpProperties, string contentTypeName)
	{
		Hashtable hashtableForRecordsRepositoryProperties = GetHashtableForRecordsRepositoryProperties(rrpProperties, contentTypeName);
		EcmDocumentRouterResultProperties resultProps;
		return GetFinalRoutingDestinationFolderUrl(hashtableForRecordsRepositoryProperties, out resultProps);
	}

	public bool RouteFileToFinalDestination(SPListItem itemToRoute, out string finalDestination, out bool wasRoutedToOtherSite)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		((SPSecurableObject)edrWeb.DropOffZone).CheckPermissions((SPBasePermissions)6);
		string finalDestination2 = string.Empty;
		bool wasRoutedToOtherSite2 = false;
		bool routeSucceeded = false;
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Expected O, but got Unknown
			SPWeb web = itemToRoute.Web;
			SPSite site = web.Site;
			SPSite val = new SPSite(site.ID, site.SystemAccount.UserToken);
			try
			{
				SPWeb web2 = val.OpenWeb(web.ServerRelativeUrl);
				try
				{
					EcmDocumentRoutingWeb elevatedRoutingWeb = new EcmDocumentRoutingWeb(web2);
					CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web2, (CodeToRun)delegate
					{
						SPListItem listItem = web2.GetListItem(CommonUtilities.ConcatUrls(web2.ServerRelativePath.DecodedUrl, itemToRoute.Path.DecodedUrl));
						routeSucceeded = elevatedRoutingWeb.Router.RouteFileToFinalLocationNowAsSystem(listItem, web2, currentUser, string.Empty, out finalDestination2, out var externalRouterProperties);
						wasRoutedToOtherSite2 = externalRouterProperties.IsExternalRouter;
					});
				}
				finally
				{
					if (web2 != null)
					{
						((IDisposable)web2).Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		finalDestination = finalDestination2;
		wasRoutedToOtherSite = wasRoutedToOtherSite2;
		return routeSucceeded;
	}

	public static Hashtable GetHashtableForRecordsRepositoryProperties(RecordsRepositoryProperty[] properties, string contentTypeName)
	{
		Hashtable routingMetaData = null;
		Hashtable fileMetaData = null;
		GetHashtableForRecordsRepositoryProperties(properties, contentTypeName, out fileMetaData, out routingMetaData);
		return routingMetaData;
	}

	public static SPFile SaveFileToFinalLocation(EcmDocumentRoutingWeb edrWeb, SPFolder targetFolder, Stream fileStream, string fileName, string originalFilePath, Hashtable fileProperties, SPUser fileAuthor, bool overrideVersioning, string checkInComment)
	{
		//IL_0140: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		CodeToRun val = null;
		CommonUtilities.ConfirmNotNull((object)edrWeb, "edrWeb");
		CommonUtilities.ConfirmNotNull((object)targetFolder, "targetFolder");
		CommonUtilities.ConfirmNotNull((object)fileStream, "fileStream");
		CommonUtilities.ConfirmNotNull((object)fileProperties, "fileProperties");
		CommonUtilities.ConfirmNotNullOrEmptyString(fileName, "fileName");
		string value = (string)fileProperties["ContentType"];
		Hashtable hashtable = fileProperties;
		Guid contentType = SPBuiltInFieldId.ContentType;
		string value2 = (string)hashtable[contentType.ToString()];
		if (string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
		{
			fileProperties["ContentType"] = value2;
		}
		bool resetLookupIDs = false;
		SPFile fileFinal = null;
		try
		{
			SPWeb contextWeb = edrWeb.ContextWeb;
			if (val == null)
			{
				val = (CodeToRun)delegate
				{
					fileFinal = SaveFileToFinalLocation(edrWeb, targetFolder, originalFilePath, fileName, fileProperties, fileStream, fileAuthor, fileAuthor, DateTime.Now, DateTime.Now, checkInComment, overrideVersioning, 1, resetLookupIDs);
				};
			}
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(contextWeb, val);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			fileFinal = null;
			ULS.SendTraceTag(1667642984u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: File {0} could not be routed to {1} : {2}", originalFilePath, targetFolder.ServerRelativePath, ((object)ex2).ToString());
		}
		return fileFinal;
	}

	internal bool RouteFileToFinalLocationNowAsSystem(SPListItem itemToRoute, SPWeb currentParentWeb, SPUser originalUser, string checkInComment, out string routedDestination, out ExternalRoutingResultProperties externalRouterProperties)
	{
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		if (itemToRoute == null)
		{
			throw new ArgumentNullException("itemToRoute");
		}
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("Route File Now", 3000u, 20, 16);
		SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
		try
		{
			externalRouterProperties = default(ExternalRoutingResultProperties);
			Hashtable hashtableForListItemProperties = GetHashtableForListItemProperties(itemToRoute, dropSharePointGroups: false);
			EcmDocumentRouterResultProperties resultProps;
			string finalRoutingDestinationFileUrlAsSystem = GetFinalRoutingDestinationFileUrlAsSystem(itemToRoute, hashtableForListItemProperties, itemToRoute.Name, out resultProps);
			bool isExternalRouter = resultProps.IsExternalRouter;
			routedDestination = finalRoutingDestinationFileUrlAsSystem;
			ULS.SendTraceTag(17609244u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: ItemToRoute {0} is routing to {1}. ExternalRouter: {2}.", itemToRoute.Url, finalRoutingDestinationFileUrlAsSystem, isExternalRouter);
			if (string.IsNullOrEmpty(finalRoutingDestinationFileUrlAsSystem) && !isExternalRouter)
			{
				if (resultProps.Result == DocumentRoutingResultType.MissingRequiredProperties)
				{
					string text = ((itemToRoute != null) ? itemToRoute.Url : "<null>");
					ULS.SendTraceTag(1647539052u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Did not route item {0} because item was missing required properties.", text);
				}
				else
				{
					string text2 = ((itemToRoute != null) ? itemToRoute.Url : "<null>");
					ULS.SendTraceTag(1902537323u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Did not route item {0} because no destination was returned from the evalutated rules.", text2);
				}
				return false;
			}
			SPFile file = itemToRoute.File;
			if (file == null)
			{
				ULS.SendTraceTag(17609245u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: The file to route is null.");
				throw new Exception("Routing Engine: The file to route is null.");
			}
			Stream fileContentStream = file.OpenBinaryStream();
			try
			{
				if (resultProps.ICustomRouter != null)
				{
					SPUser fileModifiedBy = Utility.GetFileModifiedBy(file);
					if (ExecuteCustomRouter(itemToRoute, (fileModifiedBy != null) ? ((SPPrincipal)fileModifiedBy).LoginName : string.Empty, fileContentStream, ref resultProps) != CustomRouterResult.SuccessContinueProcessing)
					{
						routedDestination = string.Empty;
						return true;
					}
				}
				if (isExternalRouter)
				{
					SPOfficialFileHost matchingHost = GetMatchingHost(currentParentWeb.Site, resultProps.ExternalRouterName);
					if (matchingHost == null)
					{
						ULS.SendTraceTag(17609246u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: There is no external routing connection matching name {0}", resultProps.ExternalRouterName);
						throw new Exception($"Routing Engine: There is no external routing connection matching name {resultProps.ExternalRouterName}");
					}
					matchingHost.Action = (SPOfficialFileAction)1;
					SPUser fileModifiedBy2 = Utility.GetFileModifiedBy(file);
					externalRouterProperties.IsExternalRouter = isExternalRouter;
					externalRouterProperties.ExternalRouterResult = RouteFileNowExternalToWeb(matchingHost, (fileModifiedBy2 != null) ? ((SPPrincipal)fileModifiedBy2).LoginName : string.Empty, itemToRoute, file, currentParentWeb, () => fileContentStream, ref routedDestination, out var _);
					return RouteSucceeded(externalRouterProperties.ExternalRouterResult);
				}
				return RouteFileNowInternalToWeb(itemToRoute, file, fileContentStream, hashtableForListItemProperties, finalRoutingDestinationFileUrlAsSystem, resultProps, originalUser, checkInComment, ref routedDestination);
			}
			finally
			{
				if (fileContentStream != null)
				{
					((IDisposable)fileContentStream).Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private CustomRouterResult ExecuteCustomRouter(SPListItem itemToRoute, string fileEditor, Stream fileContentStream, ref EcmDocumentRouterResultProperties resultProps)
	{
		if (resultProps == null || resultProps.ICustomRouter == null)
		{
			return CustomRouterResult.SuccessContinueProcessing;
		}
		if (fileContentStream == null)
		{
			throw new ArgumentNullException("fileContentStream");
		}
		SPList val = null;
		Guid empty = Guid.Empty;
		string resultDetails = string.Empty;
		CustomRouterResult customRouterResult = CustomRouterResult.SuccessCancelFurtherProcessing;
		string url = itemToRoute.Url;
		ULS.SendTraceTag(1667642986u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Routing item {0} through a custom router (ICustomRouter)", itemToRoute.Url);
		List<RecordsRepositoryProperty> rgofp = null;
		RgofpFromListItem(itemToRoute, (SPOfficialFileAction)1, ref rgofp);
		customRouterResult = resultProps.ICustomRouter.OnSubmitFile(edrWeb, resultProps.TargetContentType.LocalizedName, fileEditor, fileContentStream, rgofp.ToArray(), resultProps.FolderFinal, ref resultDetails);
		switch (customRouterResult)
		{
		case CustomRouterResult.SuccessCancelFurtherProcessing:
			ULS.SendTraceTag(1667642989u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Routing item {0}: Item was passed through a custom router and saved successfully. {1}. Copy in the drop off library deleted.", url, resultDetails);
			try
			{
				((SPItem)itemToRoute).Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1731426930u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Deleting item {0} failed with {1}", url, ex.Message);
			}
			break;
		case CustomRouterResult.SuccessContinueProcessing:
			if (val != null && !empty.Equals(val.ID))
			{
				resultProps.FolderUrl = val.RootFolder.ServerRelativePath.DecodedUrl;
			}
			ULS.SendTraceTag(1667642990u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Routing item {0}: Item was passed through a custom router will be saved to {1}. {2}", itemToRoute.Url, resultProps.FolderUrl, resultDetails);
			break;
		}
		return customRouterResult;
	}

	private static bool IsDocumentSetItemForRouting(SPListItem itemToRoute)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = itemToRoute.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
		{
			return true;
		}
		SPContentType docSetContentTypeFromShadow = DocumentSet.GetDocSetContentTypeFromShadow(itemToRoute.Web, itemToRoute.ContentType);
		return docSetContentTypeFromShadow != null;
	}

	private static OfficialFileResult TryRouteFileLocally(SPOfficialFileHost host, string submitter, SPListItem itemToRoute, string fileUrl, SPWeb currentParentWeb, Func<Stream> getFileStream, ref List<RecordsRepositoryProperty> rgofp, ref string routedDestination, out string customInfo)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		customInfo = null;
		if ((rgofp == null || rgofp.Count == 0) && IsDocumentSetItemForRouting(itemToRoute))
		{
			rgofp = DocumentSet.RgofpFromListItem(itemToRoute, host.Action);
		}
		OfficialFileResult result;
		if (IsOfficialFileHostLocal(host, currentParentWeb, itemToRoute, out var hostSite, out var hostWeb))
		{
			SPSite val = hostSite;
			try
			{
				SPWeb val2 = hostWeb;
				try
				{
					RgofpFromListItem(itemToRoute, host.Action, ref rgofp);
					result = OfficialFileCore.SubmitFileCore(hostWeb, getFileStream(), itemToRoute, rgofp.ToArray(), itemToRoute.ContentType.Name, currentParentWeb.Site.MakeFullUrl(fileUrl), submitter, fViaSMTP: false, out var strResultInfo, out customInfo);
					routedDestination = strResultInfo;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			result = (OfficialFileResult)13;
		}
		return result;
	}

	private static OfficialFileResult RouteFileNowExternalToWeb(SPOfficialFileHost host, string submitter, SPListItem itemToRoute, SPFile fileToRoute, SPWeb currentParentWeb, Func<Stream> getFileStream, ref string routedDestination, out string customInfo)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(17609247u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Routing file externally ...");
		List<RecordsRepositoryProperty> rgofp = null;
		OfficialFileResult val = TryRouteFileLocally(host, submitter, itemToRoute, fileToRoute.ServerRelativePath.DecodedUrl, currentParentWeb, getFileStream, ref rgofp, ref routedDestination, out customInfo);
		if (RouteSucceeded(val))
		{
			SPFile file = itemToRoute.File;
			if ((int)file.CheckOutType != 2)
			{
				file.UndoCheckOut();
			}
			file.Delete();
		}
		else if ((int)val == 13)
		{
			string text = default(string);
			val = fileToRoute.SendToOfficialFile(itemToRoute.ContentType.Name, host, rgofp?.ToArray(), submitter, (SPOfficialFileSubmissionMode)0, ref text);
			if ((int)val == 0)
			{
				Utility.ParseSubmissionResult(text, out var finalUrl);
				if (!string.IsNullOrEmpty(finalUrl))
				{
					routedDestination = finalUrl;
				}
			}
			else
			{
				routedDestination = text;
			}
		}
		return val;
	}

	internal static bool RouteSucceeded(OfficialFileResult routerResult)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)routerResult != 0)
		{
			return (int)routerResult == 1;
		}
		return true;
	}

	internal static SPUser GetUserFromItem(SPListItem itemToRoute)
	{
		SPUser val = null;
		if (itemToRoute != null && itemToRoute.File != null)
		{
			val = Utility.GetFileModifiedBy(itemToRoute.File);
		}
		if (val == null)
		{
			val = itemToRoute.Web.CurrentUser;
		}
		return val;
	}

	private bool RouteDocSetNowInternalToWeb(SPListItem itemToRoute, Stream fileStream, SPFolder folderFinal, SPUser originalUser, ref string routedDestination)
	{
		//IL_0185: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		SPContentType docSetContentTypeFromShadow = DocumentSet.GetDocSetContentTypeFromShadow(parentWeb, itemToRoute.ContentType);
		if (docSetContentTypeFromShadow != null)
		{
			try
			{
				string text = Path.GetFileNameWithoutExtension(itemToRoute.Url);
				if (SPFolderHierarchy.TryGetFolderByUrl(folderFinal.ParentWeb, SPUrlUtility.CombineUrl(folderFinal.ServerRelativePath.DecodedUrl, text), fCheckIfExists: true, out var _))
				{
					string uniqueExtension = UniqueExtension.GetUniqueExtension();
					text += uniqueExtension;
				}
				Hashtable hashtable = new Hashtable();
				foreach (SPField item in (SPBaseCollection)itemToRoute.ContentType.Fields)
				{
					SPField val = item;
					if (!(val.Id == SPBuiltInFieldId.ContentTypeId) && !(val.Id == SPBuiltInFieldId.ContentType) && itemToRoute[val.Id] != null)
					{
						hashtable.Add(val.Id, itemToRoute[val.Id]);
					}
				}
				if (itemToRoute.Properties["_dlc_KeepDocIdForItems"] != null)
				{
					hashtable.Add("_dlc_KeepDocIdForItems", bool.TrueString);
				}
				DocumentSet documentSet = DocumentSet.Import(fileStream, text, folderFinal, docSetContentTypeFromShadow.Id, hashtable, originalUser);
				if (documentSet != null)
				{
					if (edrWeb.SaveAuditLogs)
					{
						OfficialFileCore.SaveOriginalPropertiesAfterRouting(itemToRoute, documentSet.Item, originalUser);
					}
					routedDestination = itemToRoute.Web.Site.MakeFullUrl(SPUrlUtility.CombineUrl(folderFinal.ServerRelativePath.DecodedUrl, text));
					SPFile file = itemToRoute.File;
					file.Delete();
					return true;
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(943092528u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Unexpected, "Routing docset package {0} from web {1} to the final destination failed with exception {2}", itemToRoute.Url, parentWeb.Url, ((Exception)(object)ex2).Message);
			}
		}
		return false;
	}

	internal bool RouteFileNowInternalToWeb(SPListItem itemToRoute, SPFile fileToRoute, Stream fileContent, Hashtable itemProps, string finalDestUrl, EcmDocumentRouterResultProperties resultProps, SPUser originalUser, string checkInComment, ref string routedDestination)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		if (itemToRoute == null)
		{
			throw new ArgumentNullException("itemToRoute");
		}
		ULS.SendTraceTag(17609248u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Routing file internally ...");
		SPWeb web = itemToRoute.Web;
		try
		{
			object obj = ((SPItem)itemToRoute)["_dlc_DocIdPersistId"];
			string a = obj as string;
			if ((obj is bool) ? ((bool)obj) : string.Equals(a, bool.TrueString, StringComparison.OrdinalIgnoreCase))
			{
				((SPItem)itemToRoute)["_dlc_DocIdPersistId"] = bool.TrueString;
			}
		}
		catch (ArgumentException ex)
		{
			if (DocumentId.IsFeatureEnabled(web.Site))
			{
				ULS.SendTraceTag(1630893429u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Unexpected, "The Persist ID field (DocId Feature) is not present on the new item even though the feature is active.  Item URL: {0}, Exception: {1}", itemToRoute.Path, ex.Message);
			}
			else
			{
				ULS.SendTraceTag(1651404592u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Medium, "The Persist ID field (Document Id Feature) is not present on the new item. Feature is not enabled.  Item URL: {0}, Exception: {1}", itemToRoute.Path, ex.Message);
			}
		}
		if (fileToRoute != null && !string.IsNullOrEmpty(finalDestUrl))
		{
			SPUser val = Utility.GetFileAuthor(fileToRoute) ?? itemToRoute.Web.CurrentUser;
			if (fileToRoute.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
			{
				SPContentTypeId val2 = default(SPContentTypeId);
				((SPContentTypeId)(ref val2))._002Ector(resultProps.TargetContentType.ID);
				bool flag = ((SPContentTypeId)(ref val2)).IsChildOf(DlcContentTypeIds.DocumentSet);
				if (!flag && fileToRoute.Item != null)
				{
					SPContentTypeId contentTypeId = fileToRoute.Item.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.DocumentSet))
					{
						ULS.SendTraceTag(2396826u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Moving unpacked docset");
						flag = true;
					}
					else
					{
						SPContentType docSetContentTypeFromShadow = DocumentSet.GetDocSetContentTypeFromShadow(parentWeb, fileToRoute.Item.ContentType);
						flag = docSetContentTypeFromShadow != null;
					}
				}
				if (flag)
				{
					if (resultProps.Result != DocumentRoutingResultType.MissingRequiredProperties && RouteDocSetNowInternalToWeb(itemToRoute, fileContent, resultProps.FolderFinal, val, ref routedDestination))
					{
						return true;
					}
					return false;
				}
			}
			if (itemProps == null || itemProps.Count <= 0)
			{
				itemProps = GetHashtableForListItemProperties(itemToRoute, dropSharePointGroups: false);
			}
			bool resetLookupIDs = false;
			if (SaveFileToFinalLocation(web, resultProps, SPResourcePath.GetDecodedUrlOrDefault(itemToRoute.Path), itemProps, fileContent, val, originalUser, fileToRoute.TimeCreated, fileToRoute.TimeLastModified, checkInComment, 1, resetLookupIDs, out var fileFinal))
			{
				if (edrWeb.SaveAuditLogs)
				{
					OfficialFileCore.SaveOriginalPropertiesAfterRouting(itemToRoute, fileFinal.Item, originalUser);
				}
				if (SPResourcePath.GetDecodedUrlOrDefault(fileFinal.Path) != SPResourcePath.GetDecodedUrlOrDefault(itemToRoute.Path))
				{
					fileToRoute.Delete();
				}
				else
				{
					ULS.SendTraceTag(8947097u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Not deleting the file since it is routed to same file");
				}
				SPResourcePath val3 = web.Site.MakeFullUrl(fileFinal.ServerRelativePath);
				routedDestination = val3.DecodedUrl;
				if (OfficialFileCore.IsCustomProcessingRequired(itemProps, out var arrCustomProperties))
				{
					SPListItem item = fileFinal.Item;
					OfficialFileCore.DoCustomProcessing(item, bInDropOffZone: false, arrCustomProperties);
				}
				return true;
			}
		}
		return false;
	}

	internal bool SaveFileToFinalLocation(SPWeb contextWeb, EcmDocumentRouterResultProperties resultProps, string originalSrcUrl, Hashtable itemProps, Stream fileStream, SPUser author, SPUser originalUser, DateTime timeCreated, DateTime timeLastModified, string checkInComment, int uniqueFileTrialCount, bool resetLookupIDs, out SPFile fileFinal)
	{
		//IL_0086: Expected O, but got Unknown
		if (resultProps == null)
		{
			throw new ArgumentNullException("resultProps");
		}
		SPFolder folderFinal = resultProps.FolderFinal;
		if (folderFinal == null)
		{
			throw new ArgumentNullException("targetFolder");
		}
		fileFinal = null;
		string fileName = Path.GetFileName(originalSrcUrl);
		try
		{
			if (resultProps.TargetContentType != null && !string.IsNullOrEmpty(resultProps.TargetContentType.LocalizedName))
			{
				itemProps["ContentType"] = resultProps.TargetContentType.LocalizedName;
			}
			fileFinal = SaveFileToFinalLocation(edrWeb, folderFinal, originalSrcUrl, fileName, itemProps, fileStream, author, originalUser, timeCreated, timeLastModified, checkInComment, overrideVersioning: false, uniqueFileTrialCount, resetLookupIDs);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			fileFinal = null;
			ULS.SendTraceTag(1667642991u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: File {0} could not be routed to {1} in site {2} : {3}", originalSrcUrl, folderFinal.ServerRelativePath, contextWeb.Path, ((object)ex2).ToString());
		}
		if (fileFinal != null)
		{
			return fileFinal.Exists;
		}
		return false;
	}

	private static SPFile SaveFileToFinalLocation(EcmDocumentRoutingWeb edrWeb, SPFolder targetFolder, string originalSrcUrl, string fileName, Hashtable fileProperties, Stream fileStream, SPUser author, SPUser originalUser, DateTime timeCreated, DateTime timeLastModified, string checkInComment, bool overrideVersioning, int uniqueFileTrialCount, bool resetLookupIDs)
	{
		//IL_0314: Expected O, but got Unknown
		//IL_023a: Expected O, but got Unknown
		SPFile val = null;
		SPWeb contextWeb = edrWeb.ContextWeb;
		Hashtable hashtable = new Hashtable();
		hashtable[Utility.RouterMarkedRecord] = true;
		using (EventReceiverUtility.GetEnabledEventFiringScope("Save file to final location: " + SPResourcePath.GetDecodedUrlOrDefault(targetFolder.ServerRelativePath)))
		{
			try
			{
				val = targetFolder.Files.Add(fileName, fileStream, hashtable, author, originalUser, timeCreated, timeLastModified, checkInComment, false);
				ULS.SendTraceTag(830043702u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Successfully routed item {0} to {1} in site {2}", originalSrcUrl, val.Path, contextWeb.Url);
			}
			catch (DirectoryNotFoundException)
			{
				ULS.SendTraceTag(1647928696u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Routing failed because the target library could not be found.  Intended final destination: {0}", targetFolder.ServerRelativePath);
				val = null;
			}
			catch (SPException)
			{
				if (overrideVersioning || edrWeb.Versioning == EcmDocumentRoutingWeb.EcmDocumentRouterVersioningOptions.AppendUniqueSuffixes)
				{
					string text = OfficialFileCore.MakeUniqueName(fileName, targetFolder, contextWeb, bIsDocSet: false, uniqueFileTrialCount);
					val = targetFolder.Files.Add(text, fileStream, hashtable, author, originalUser, timeCreated, timeLastModified, checkInComment, false);
					ULS.SendTraceTag(1651404593u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Successfully routed item {0} to {1} after a name conflict", originalSrcUrl, val.Path);
				}
				else if (edrWeb.Versioning == EcmDocumentRoutingWeb.EcmDocumentRouterVersioningOptions.UseSharePointVersioning)
				{
					SPList list = contextWeb.GetList(targetFolder.ServerRelativePath);
					bool flag = list.EnableVersioning;
					if (flag && IsFileCheckedOut(contextWeb, targetFolder, fileName, originalUser, out var checkedOutToSubmitter))
					{
						flag = checkedOutToSubmitter;
					}
					if (flag)
					{
						val = targetFolder.Files.Add(fileName, fileStream, hashtable, author, originalUser, timeCreated, timeLastModified, checkInComment, true);
						ULS.SendTraceTag(1651404594u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Successfully routed item {0} to {1}. A new version was added to existing file of same name", originalSrcUrl, val.Path);
					}
					else
					{
						string text2 = OfficialFileCore.MakeUniqueName(fileName, targetFolder, contextWeb, bIsDocSet: false, uniqueFileTrialCount);
						val = targetFolder.Files.Add(text2, fileStream, hashtable, author, originalUser, timeCreated, timeLastModified, checkInComment, false);
						ULS.SendTraceTag(1651404595u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Successfully routed item {0} to {1} after a name conflict. Unique suffix appended since list does not allow versions", originalSrcUrl, val.Path);
					}
				}
			}
			try
			{
				return UpdateProperties(val, fileProperties, resetLookupIDs, targetFolder.ParentWeb.Site.WebApplication.UseClaimsAuthentication);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				if (ex4.ErrorCode == -2130575276)
				{
					string text3 = contextWeb.Site.MakeFullUrl(SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(targetFolder.ServerRelativePath), fileName));
					ULS.SendMappedEventTag(1735157299u, ULSEvent.eventDlcPolUserFieldResolveFailed_ss, originalSrcUrl, text3);
					throw;
				}
				if (UseRetryUpdateTargetFile() && SPUtility.IsSaveConflictException((Exception)(object)ex4))
				{
					int num = 0;
					while (num < 3)
					{
						try
						{
							num++;
							ULS.SendTraceTag(22143202u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Retrying update properties for file {0}.", originalSrcUrl);
							val = CommonUtilities.GetListItemFromWeb(targetFolder.ParentWeb, val.Url).File;
							return UpdateProperties(val, fileProperties, resetLookupIDs, targetFolder.ParentWeb.Site.WebApplication.UseClaimsAuthentication);
						}
						catch (SPException ex5)
						{
							SPException ex6 = ex5;
							ULS.SendTraceTag(22143203u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Failed to update properties for file {0} when retrying. Exception:{1}.", originalSrcUrl, ((object)ex6).ToString());
							if (!SPUtility.IsSaveConflictException((Exception)(object)ex6))
							{
								throw;
							}
							if (num >= 3)
							{
								ULS.SendTraceTag(22143232u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Routing Engine: Failed to update properties for file {0} after a couple of retries. Exception:{1}.", originalSrcUrl, ((object)ex6).ToString());
								throw;
							}
						}
					}
					throw;
				}
				ULS.SendTraceTag(21857246u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Failed to update properties for file {0}. Exception:{1}.", originalSrcUrl, ((object)ex4).ToString());
				throw;
			}
			catch (Exception ex7)
			{
				ULS.SendTraceTag(21857247u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Failed to update properties for file {0}. Exception:{1}.", originalSrcUrl, ex7.ToString());
				throw;
			}
		}
	}

	private static bool DoNotUpdateDocsField()
	{
		return !SPKillSwitch.IsActivated(DoNotUpdateDocsFieldKillSwitch, "1/05/2018", "DoNotUpdateDocsField");
	}

	private static SPFile UpdateProperties(SPFile fileFinal, Hashtable properties, bool resetLookupIDs, bool isDestWebAppClaims)
	{
		//IL_0248: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Invalid comparison between Unknown and I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		if (fileFinal == null)
		{
			return fileFinal;
		}
		SPListItem item = fileFinal.Item;
		string text = properties["ContentType"] as string;
		string strB = item[SPBuiltInFieldId.ContentType] as string;
		if (string.IsNullOrEmpty(text))
		{
			Guid contentType = SPBuiltInFieldId.ContentType;
			text = properties[contentType.ToString()] as string;
		}
		if (!string.IsNullOrEmpty(text) && string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) != 0)
		{
			item[SPBuiltInFieldId.ContentType] = text;
		}
		if (properties.ContainsKey("_dlc_KeepDocIdForItems"))
		{
			item.Properties["_dlc_KeepDocIdForItems"] = properties["_dlc_KeepDocIdForItems"];
		}
		item.Properties.Remove(Utility.RouterMarkedRecord);
		foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
		{
			SPField val = item2;
			if ((val.ReadOnlyField && val.FromBaseType) || (int)val.Type == 28 || (int)val.Type == 18 || (int)val.Type == 12 || (int)val.Type == 26 || val.Id.Equals(SPBuiltInFieldId.MetaInfo))
			{
				continue;
			}
			SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
			if (val2 != null && ((DoNotUpdateDocsField() && ((SPField)val2).IsLookupToDocsField) || val2.IsDependentLookup))
			{
				continue;
			}
			bool forceClearValue = false;
			object obj = GetFieldValue(val, properties, resetLookupIDs, isDestWebAppClaims, ref forceClearValue);
			if (((int)val.Type == 10 || (int)val.Type == 9) && obj != null)
			{
				object obj2 = obj;
				try
				{
					obj = Convert.ToDouble(obj, item.Web.Locale);
				}
				catch (Exception)
				{
					ULS.SendTraceTag(6944843u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Fail to convert value to currency/number");
					obj = obj2;
				}
			}
			if (!forceClearValue && (obj == null || string.IsNullOrEmpty(obj.ToString())))
			{
				ULS.SendTraceTag(1731426931u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: Field {0} was not set because there was no value", val.Title);
				continue;
			}
			try
			{
				item[val.Id] = obj;
				ULS.SendTraceTag(1731426932u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: Field {0} of type {1} was set with value", val.Title, val.TypeAsString);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(1731426933u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Value could not be set for Field type {0}, title: {1}: {2}.", val.TypeAsString, val.Title, ((object)ex3).ToString());
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1731426934u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Value could not be set for Field Type:{0} Title:{1}: {2}.", val.TypeAsString, val.Title, ex4.ToString());
			}
		}
		item.SystemUpdate();
		return item.File;
	}

	private static object GetFieldValue(SPField field, Hashtable properties, bool resetLookupIDs, bool isDestWebAppClaims, ref bool forceClearValue)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		forceClearValue = false;
		if (field == null || properties == null || properties.Count <= 0)
		{
			return null;
		}
		if ((field.InternalName == "_dlc_DocId" || field.InternalName == "_dlc_DocIdUrl") && !properties.ContainsKey(field.InternalName))
		{
			return null;
		}
		object propertyObject = null;
		string key = field.Id.ToString();
		if (properties.ContainsKey(key))
		{
			propertyObject = properties[key];
		}
		else if (properties.ContainsKey(field.InternalName))
		{
			propertyObject = properties[field.InternalName];
		}
		else if (properties.ContainsKey(field.Title))
		{
			propertyObject = properties[field.Title];
		}
		if (propertyObject != null && (int)field.Type == 20 && string.IsNullOrEmpty(propertyObject.ToString()))
		{
			forceClearValue = true;
		}
		ResetLookupValue(field.TypeAsString, field.InternalName, isDestWebAppClaims, resetLookupIDs, ref propertyObject);
		return propertyObject;
	}

	private static bool IsFileCheckedOut(SPWeb contextWeb, SPFolder parentFolder, string fileName, SPUser submittingUser, out bool checkedOutToSubmitter)
	{
		//IL_0073: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		bool flag = true;
		checkedOutToSubmitter = false;
		if (parentFolder == null || string.IsNullOrEmpty(fileName) || contextWeb == null)
		{
			return false;
		}
		string text = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(parentFolder.ServerRelativePath), fileName);
		try
		{
			SPFile file = contextWeb.GetFile(text);
			if (file != null && file.Exists)
			{
				flag = (int)file.CheckOutType != 2;
				if (flag && submittingUser != null)
				{
					SPUser checkedOutByUser = file.CheckedOutByUser;
					checkedOutToSubmitter = checkedOutByUser != null && ((SPMember)checkedOutByUser).ID == ((SPMember)submittingUser).ID;
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1718973497u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "IsFileCheckedOut: User who checked out the file {0} in folder {1} may no longer exist. Version will not be appended. SPException: {2}", fileName, parentFolder.ServerRelativePath, ((Exception)(object)ex2).Message);
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(1718973744u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "IsFileCheckedOut: Error accessing file {0} in folder {1}. Version will not be appended. FileNotFound: {2}", fileName, parentFolder.ServerRelativePath, ex3.Message);
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(1718973745u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "IsFileCheckedOut: Error accessing file {0} in folder {1}. Version will not be appended. Invalid Argument: {2}", fileName, parentFolder.ServerRelativePath, ex4.Message);
		}
		return flag;
	}

	internal static bool IsOfficialFileHostLocal(SPOfficialFileHost host, SPWeb contextWeb, SPListItem srcItem, out SPSite hostSite, out SPWeb hostWeb)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		bool flag = false;
		hostSite = null;
		hostWeb = null;
		if (!SPSite.ValidateDomainCompatibility(host.OfficialFileUrl.AbsoluteUri, contextWeb.Url))
		{
			return false;
		}
		try
		{
			hostSite = new SPSite(host.OfficialFileUrl.AbsoluteUri);
			hostWeb = hostSite.OpenWeb();
			flag = EcmDocumentRoutingWeb.IsCurrentUserAllowedToSubmit(hostWeb, srcItem);
		}
		catch (FileNotFoundException)
		{
			flag = false;
		}
		catch (SqlException)
		{
			flag = false;
		}
		finally
		{
			if (!flag)
			{
				if (hostWeb != null)
				{
					hostWeb.Close();
					hostWeb = null;
				}
				if (hostSite != null)
				{
					hostSite.Close();
					hostSite = null;
				}
			}
		}
		return flag;
	}

	internal static SPOfficialFileHost GetMatchingHost(SPSite site, string name)
	{
		ICollection<SPOfficialFileHost> collection = null;
		collection = Microsoft.Office.DocumentManagement.CommonUtility.GetOfficialFileHosts(site);
		if (collection == null || collection.Count == 0)
		{
			ULS.SendTraceTag(17609249u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Getting the host info without cacche ...");
			collection = Microsoft.Office.DocumentManagement.CommonUtility.GetOfficialFileHostsWithoutCache(site);
		}
		foreach (SPOfficialFileHost item in collection)
		{
			if (item.OfficialFileName == name)
			{
				return item;
			}
		}
		return null;
	}

	internal string GetFinalRoutingDestinationFolderUrl(Hashtable properties, out EcmDocumentRouterResultProperties resultProps)
	{
		GetFinalRoutingDestinationFolder(properties, out resultProps);
		if (!resultProps.TargetFound || resultProps.IsExternalRouter)
		{
			return null;
		}
		return parentWeb.Site.MakeFullUrl(resultProps.FolderUrl);
	}

	internal string GetFinalRoutingDestinationFileUrlAsSystem(SPListItem itemToRoute, Hashtable properties, string fileName, out EcmDocumentRouterResultProperties resultProps)
	{
		string finalRoutingDestinationFolderUrl = GetFinalRoutingDestinationFolderUrl(itemToRoute, properties, out resultProps);
		if (string.IsNullOrEmpty(finalRoutingDestinationFolderUrl))
		{
			return null;
		}
		return GetUniqueDestinationUrlForFile(finalRoutingDestinationFolderUrl, fileName);
	}

	internal SPFolder GetFinalRoutingDestinationFolderWithoutCustomRouters(RecordsRepositoryProperty[] rrpProperties, string contentTypeName)
	{
		Hashtable hashtableForRecordsRepositoryProperties = GetHashtableForRecordsRepositoryProperties(rrpProperties, contentTypeName);
		GetFinalRoutingDestinationFolder(hashtableForRecordsRepositoryProperties, out var resultProps);
		if (!resultProps.TargetFound || resultProps.ICustomRouter != null)
		{
			return null;
		}
		return resultProps.FolderFinal;
	}

	public SPFolder GetFinalRoutingDestinationFolder(RecordsRepositoryProperty[] rrpProperties, string contentTypeName)
	{
		Hashtable hashtableForRecordsRepositoryProperties = GetHashtableForRecordsRepositoryProperties(rrpProperties, contentTypeName);
		GetFinalRoutingDestinationFolder(hashtableForRecordsRepositoryProperties, out var resultProps);
		if (!resultProps.TargetFound)
		{
			return null;
		}
		return resultProps.FolderFinal;
	}

	internal void GetFinalRoutingDestinationFolder(Hashtable properties, out EcmDocumentRouterResultProperties resultProps)
	{
		resultProps = new EcmDocumentRouterResultProperties();
		ULS.SendTraceTag(2004449649u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: GetFinalRoutingDestinationFolder invoked");
		if (RoutingRules == null || RoutingRules.Count <= 0)
		{
			ULS.SendTraceTag(1701144880u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: No rules were configured for site {0}", parentWeb.ServerRelativeUrl);
			return;
		}
		SortedDictionary<string, EcmDocumentRouterRule> sortedDictionary = new SortedDictionary<string, EcmDocumentRouterRule>();
		object obj = properties["_ComparableContentTypeName"];
		RoutableContentType routableContentType = null;
		string text = string.Empty;
		if (obj != null)
		{
			text = obj.ToString();
			routableContentType = RoutableContentType.GetFromString(text);
		}
		SPContentType val = null;
		if (routableContentType != null)
		{
			val = routableContentType.GetMatchingContentTypeFromWeb(parentWeb);
		}
		if (val != null && !HasAllRequiredProperties(properties, val))
		{
			resultProps.Result = DocumentRoutingResultType.MissingRequiredProperties;
			ULS.SendTraceTag(21041668u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: items has missing required properties");
			return;
		}
		bool allowUniversalCT = true;
		sortedDictionary = GetSortedRuleList(RoutingRules, text, ref allowUniversalCT);
		foreach (EcmDocumentRouterRule value in sortedDictionary.Values)
		{
			if (value.Enabled && EcmDocumentRouterRuleEvaluator.EvaluateRule(edrWeb, value, allowUniversalCT, properties, resultProps))
			{
				ULS.SendTraceTag(1902537594u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: A rule succeeded, the rule destination is: {0}", resultProps.FolderUrl);
				resultProps.TargetFound = true;
				return;
			}
		}
		resultProps.Result = DocumentRoutingResultType.NoMatchingRules;
		ULS.SendTraceTag(1902537825u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: None of the rules in the set succeeded");
	}

	internal static SortedDictionary<string, EcmDocumentRouterRule> GetSortedRuleList(EcmDocumentRouterRuleCollection rules, string incomingCtName, ref bool allowUniversalCT)
	{
		SortedDictionary<string, EcmDocumentRouterRule> sortedDictionary = new SortedDictionary<string, EcmDocumentRouterRule>();
		for (int i = 0; i < rules.Count; i++)
		{
			EcmDocumentRouterRule ecmDocumentRouterRule = rules[i];
			try
			{
				sortedDictionary.Add(rules[i].Priority + ecmDocumentRouterRule.Name, ecmDocumentRouterRule);
				if (allowUniversalCT && ecmDocumentRouterRule.RoutableSubmittedContentType.Matches(incomingCtName))
				{
					allowUniversalCT = false;
				}
			}
			catch (ArgumentException)
			{
				Guid guid = Guid.NewGuid();
				sortedDictionary.Add(rules[i].Priority + ecmDocumentRouterRule.Name + guid.ToString(), ecmDocumentRouterRule);
				ULS.SendTraceTag(1902537593u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "{0}", "Routing Engine: Multiple rules with the same name and priority exist in the set");
			}
		}
		return sortedDictionary;
	}

	internal static bool HasAllRequiredProperties(Hashtable properties, SPContentType ct)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		foreach (SPField item in (SPBaseCollection)ct.Fields)
		{
			SPField val = item;
			if (val.Required)
			{
				RoutableField routableField = new RoutableField(val);
				object matchingPropertyIfAny = routableField.GetMatchingPropertyIfAny(properties);
				if (matchingPropertyIfAny == null || string.IsNullOrEmpty(matchingPropertyIfAny.ToString()))
				{
					ULS.SendTraceTag(21041669u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: required field {0} is missing", val.InternalName);
					return false;
				}
			}
		}
		return true;
	}

	internal unsafe static void GetHashtableForRecordsRepositoryProperties(RecordsRepositoryProperty[] properties, string contentTypeName, out Hashtable fileMetaData, out Hashtable routingMetaData)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		fileMetaData = new Hashtable();
		routingMetaData = new Hashtable();
		if (properties == null || properties.Length <= 0)
		{
			return;
		}
		SPContentTypeId empty = SPContentTypeId.Empty;
		foreach (RecordsRepositoryProperty val in properties)
		{
			string text = val.Name;
			string text2 = string.Empty;
			if (Utility.TryDeserializeFileSubmissionProperty(val.Name, out var propertyIdentifiers))
			{
				text = propertyIdentifiers[0];
				text2 = propertyIdentifiers[1];
			}
			if (string.IsNullOrEmpty(text) || IfFieldPurged(text))
			{
				continue;
			}
			if (!routingMetaData.ContainsKey(text))
			{
				routingMetaData.Add(text, val.Value);
			}
			if (!string.IsNullOrEmpty(text2) && !routingMetaData.ContainsKey(text2))
			{
				routingMetaData.Add(text2, val.Value);
			}
			if (!string.IsNullOrEmpty(val.DisplayName) && !routingMetaData.ContainsKey(val.DisplayName))
			{
				routingMetaData.Add(val.DisplayName, val.Value);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				string strA = text2.Trim();
				Guid contentTypeId = SPBuiltInFieldId.ContentTypeId;
				if (string.Compare(strA, contentTypeId.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					((SPContentTypeId)(ref empty))._002Ector(val.Value);
				}
			}
			object propertyObject = GetPropertyObject(val.Type, val.Value);
			if (!fileMetaData.ContainsKey(text))
			{
				fileMetaData.Add(text, propertyObject);
			}
			if (!string.IsNullOrEmpty(val.DisplayName) && !fileMetaData.ContainsKey(val.DisplayName))
			{
				fileMetaData.Add(val.DisplayName, propertyObject);
			}
		}
		if (!routingMetaData.ContainsKey("_ComparableContentTypeName"))
		{
			object obj = SPContentTypeId.Empty;
			SPContentTypeId id = ((!((object)(*(SPContentTypeId*)(&empty))/*cast due to .constrained prefix*/).Equals(obj)) ? ((SPContentTypeId)(ref empty)).Parent : SPContentTypeId.Empty);
			RoutableContentType routableContentType = new RoutableContentType(contentTypeName, id);
			routingMetaData.Add("_ComparableContentTypeName", routableContentType.ToString());
		}
	}

	private static bool IfFieldPurged(string propertyName)
	{
		bool result = false;
		if (string.Equals(propertyName, "_dlc_ItemScheduleId", StringComparison.OrdinalIgnoreCase) || string.Equals(propertyName, "_dlc_ItemStageId", StringComparison.OrdinalIgnoreCase) || string.Equals(propertyName, Expiration.ItemRetentionFormulaProperty, StringComparison.OrdinalIgnoreCase) || Hold.HoldRecordProperties.Contains(propertyName))
		{
			result = true;
		}
		return result;
	}

	private static void ResetLookupValue(string propertyType, string internalName, bool isDestWebAppClaims, bool resetUserIds, ref object propertyObject)
	{
		if (propertyObject == null)
		{
			return;
		}
		bool flag = propertyType == "UserMulti" || propertyType == "TaxonomyFieldTypeMulti";
		string fieldValue = propertyObject.ToString();
		switch (propertyType)
		{
		case "User":
		case "UserMulti":
		case "TaxonomyFieldType":
		case "TaxonomyFieldTypeMulti":
		{
			bool flag2 = propertyType == "TaxonomyFieldTypeMulti";
			bool flag3 = propertyType == "TaxonomyFieldType";
			if (resetUserIds || flag2 || flag3)
			{
				if (OfficialFileCore.FieldShouldBeCopied(internalName))
				{
					propertyObject = (flag ? Microsoft.Office.DocumentManagement.CommonUtility.ResetMultiLookupValue(fieldValue, flag2, isDestWebAppClaims) : Microsoft.Office.DocumentManagement.CommonUtility.ResetLookupFieldValue(fieldValue, flag3, isDestWebAppClaims));
				}
				else
				{
					propertyObject = null;
				}
			}
			break;
		}
		}
	}

	private static object GetPropertyObject(string pType, string pValue)
	{
		object result = pValue;
		if (string.IsNullOrEmpty(pType) || string.IsNullOrEmpty(pValue))
		{
			return result;
		}
		switch (pType)
		{
		case "DateTime":
		{
			result = ((!DateTime.TryParse(pValue, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeLocal, out var result3)) ? null : result3.ToString("r", DateTimeFormatInfo.InvariantInfo));
			break;
		}
		case "Integer":
		case "Counter":
		case "Number":
		{
			if (int.TryParse(pValue, out var result2))
			{
				result = result2;
			}
			break;
		}
		}
		return result;
	}

	private static void LogSendToRecordCenterUsage(string recordType)
	{
		SPUserEngagement.WriteLog("SendToRecordCenter", new Dictionary<string, object> { { "Type", recordType } });
	}

	internal static Hashtable GetHashtableForListItemProperties(SPListItem item, bool dropSharePointGroups)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		Hashtable hashtable = new Hashtable();
		object obj = item[SPBuiltInFieldId.ContentType];
		object obj2 = item[SPBuiltInFieldId.ContentTypeId];
		string localNameString = ((obj != null) ? obj.ToString() : string.Empty);
		SPContentTypeId val;
		if (obj2 == null)
		{
			val = SPContentTypeId.Empty;
		}
		else
		{
			SPContentTypeId val2 = (SPContentTypeId)obj2;
			val = ((SPContentTypeId)(ref val2)).Parent;
		}
		SPContentTypeId id = val;
		RoutableContentType routableContentType = new RoutableContentType(localNameString, id);
		hashtable.Add("_ComparableContentTypeName", routableContentType.ToString());
		foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
		{
			SPField val3 = item2;
			if (val3.Hidden)
			{
				continue;
			}
			RoutableField routableField = new RoutableField(val3);
			if (!hashtable.ContainsKey(routableField.Guid))
			{
				object fieldValueAsString = Microsoft.Office.DocumentManagement.CommonUtility.GetFieldValueAsString(item, val3, dropSharePointGroups);
				hashtable.Add(routableField.Guid, fieldValueAsString);
				if (!hashtable.ContainsKey(routableField.InternalName))
				{
					hashtable.Add(routableField.InternalName, fieldValueAsString);
				}
			}
		}
		IDictionaryEnumerator enumerator2 = item.Properties.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			if (!hashtable.ContainsKey(enumerator2.Key.ToString()))
			{
				hashtable.Add(enumerator2.Key.ToString(), enumerator2.Value.ToString());
			}
		}
		return hashtable;
	}

	private static void RgofpFromListItem(SPListItem item, SPOfficialFileAction action, ref List<RecordsRepositoryProperty> rgofp)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (rgofp == null || rgofp.Count == 0)
		{
			rgofp = SPOfficialFileHost.GetPropertiesForSubmission(item, action, true, (bool?)false);
		}
		SPContentType parent = item.ContentType.Parent;
		RoutableContentType routableContentType = new RoutableContentType(parent);
		RecordsRepositoryProperty val = new RecordsRepositoryProperty();
		val.Name = "_ComparableContentTypeName";
		val.Value = routableContentType.ToString();
		val.Type = "String";
		val.Other = string.Empty;
		rgofp.Add(val);
	}

	private static string GetUniqueDestinationUrlForFile(string folderUrl, string fileName)
	{
		return CommonUtilities.ConcatUrls(folderUrl, fileName);
	}

	private static OfficialFileResult SendToOfficialFile15(SPListItem item, string fileUrl, SPOfficialFileHost targetHost, Func<Stream> getFileStream, string submitter, Func<Tuple<OfficialFileResult, string>> preHandler, Func<string, Tuple<OfficialFileResult, string>> postHandler, Func<Exception, Tuple<OfficialFileResult, string>> errorHandler, Func<List<RecordsRepositoryProperty>, Tuple<OfficialFileResult, string>> fallbackHandler, out string additionalInfo)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Invalid comparison between Unknown and I4
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Invalid comparison between Unknown and I4
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Invalid comparison between Unknown and I4
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (targetHost == null)
		{
			throw new ArgumentNullException("targetHost");
		}
		if (getFileStream == null)
		{
			throw new ArgumentNullException("getFileStream");
		}
		if (preHandler == null)
		{
			throw new ArgumentNullException("preHandler");
		}
		if (postHandler == null)
		{
			throw new ArgumentNullException("postHandler");
		}
		if (errorHandler == null)
		{
			throw new ArgumentNullException("errorHandler");
		}
		if (fallbackHandler == null)
		{
			throw new ArgumentNullException("fallbackHandler");
		}
		OfficialFileResult val = (OfficialFileResult)6;
		additionalInfo = null;
		SPWeb web = item.Web;
		List<RecordsRepositoryProperty> rgofp = null;
		bool flag = Utility.GetCachedWebApplicationProperty(web.Site.WebApplication, "UseLocalSendTo", (SPWebApplication webapp, string propertyName) => (SPPersistedObject)(object)webapp != (SPPersistedObject)null && (Utility.GetWebApplicationFlag(webapp, propertyName) || (SPPersistedObject)(object)((SPPersistedObject)webapp).Farm.FeatureDefinitions[DlcFeatureIds.SPOMarker] != (SPPersistedObject)null));
		if (flag)
		{
			try
			{
				Tuple<OfficialFileResult, string> tuple = preHandler();
				val = tuple.Item1;
				additionalInfo = tuple.Item2;
				if ((int)val == 0)
				{
					string routedDestination = null;
					val = TryRouteFileLocally(targetHost, submitter, item, fileUrl, web, getFileStream, ref rgofp, ref routedDestination, out var customInfo);
					if ((int)val == 13)
					{
						flag = false;
					}
					else
					{
						string arg = OfficialFileCore.StrSubmitResult(val, routedDestination, customInfo);
						tuple = postHandler(arg);
						val = tuple.Item1;
						additionalInfo = tuple.Item2;
					}
				}
			}
			catch (Exception arg2)
			{
				Tuple<OfficialFileResult, string> tuple = errorHandler(arg2);
				val = tuple.Item1;
				additionalInfo = tuple.Item2;
			}
		}
		if (!flag)
		{
			Tuple<OfficialFileResult, string> tuple = fallbackHandler(rgofp);
			val = tuple.Item1;
			additionalInfo = tuple.Item2;
		}
		if ((int)val == 0)
		{
			ULS.SendTraceTag(4035522u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Successfully sent file {0}.", fileUrl);
		}
		else if ((int)val == 4 || (int)val == 10 || (int)val == 12 || (int)val == 6)
		{
			ULS.SendTraceTag(4035523u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Failed to send file {0}.", fileUrl);
		}
		return val;
	}

	internal static OfficialFileResult SubmitFile15(SPFile file, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode submissionMode, string submitter, out string additionalInfo)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (targetHost == null)
		{
			throw new ArgumentNullException("targetHost");
		}
		Stream fileContentStream = null;
		try
		{
			if (!((object)targetHost.Action).Equals((object)(SPOfficialFileAction)0) && Records.IsRecord(file.Item) && Records.IsDeleteBlocked(file.Item))
			{
				ULS.SendTraceTag(17359128u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "File {0} is not moved because it's a record and deleteblocked.", file.ServerRelativePath);
				additionalInfo = $"Moving file {SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath)} is blocked because it's a record and deleteblocked.";
				return (OfficialFileResult)10;
			}
			ULS.SendTraceTag(4035524u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Sending file {0}.", file.Path);
			LogSendToRecordCenterUsage("File");
			return SendToOfficialFile15(file.Item, SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath), targetHost, delegate
			{
				fileContentStream = file.OpenBinaryStream();
				return fileContentStream;
			}, submitter, delegate
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				string item2 = default(string);
				OfficialFileResult item = targetHost.PrepareForSubmission(file, submissionMode, ref item2);
				return new Tuple<OfficialFileResult, string>(item, item2);
			}, delegate(string resultXmlFragment)
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0021: Unknown result type (might be due to invalid IL or missing references)
				string item2 = default(string);
				OfficialFileResult item = targetHost.RunStandardPostProcessing(file, submissionMode, submitter, resultXmlFragment, ref item2);
				return new Tuple<OfficialFileResult, string>(item, item2);
			}, delegate(Exception e)
			{
				ULS.SendTraceTag(1344269u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Local submission failed for file {0}. Exception:\n{1}", file.ServerRelativePath, e.ToString());
				return new Tuple<OfficialFileResult, string>((OfficialFileResult)6, null);
			}, delegate
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				string item2 = default(string);
				OfficialFileResult item = file.SendToOfficialFile(string.Empty, targetHost, submitter, submissionMode, ref item2);
				return new Tuple<OfficialFileResult, string>(item, item2);
			}, out additionalInfo);
		}
		finally
		{
			if (fileContentStream != null)
			{
				fileContentStream.Close();
				fileContentStream = null;
			}
		}
	}

	internal static OfficialFileResult SubmitDocset15(DocumentSet docset, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode submissionMode, string submitter, out string additionalInfo)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		if (docset == null)
		{
			throw new ArgumentNullException("docset");
		}
		if (targetHost == null)
		{
			throw new ArgumentNullException("targetHost");
		}
		Stream contentStream = null;
		try
		{
			SPListItem item = docset.Item;
			uint maxDocSetSizeMB = (uint)item.Web.Site.WebApplication.MaximumFileSize;
			ULS.SendTraceTag(4035525u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Sending document set item {0}.", docset.Item.Url);
			LogSendToRecordCenterUsage("DocSet");
			return SendToOfficialFile15(item, docset.SubmissionServerRelativeUrl, targetHost, delegate
			{
				contentStream = docset.ExportInternal(maxDocSetSizeMB);
				return contentStream;
			}, submitter, () => DocumentSet.PrepareForSubmission(targetHost), delegate(string resultXmlFragment)
			{
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				XmlDocument xmlDocument = new XmlDocument();
				Microsoft.Office.DocumentManagement.CommonUtility.LoadXmlString(xmlDocument, "<root>" + resultXmlFragment + "</root>");
				string strTempAdditionalInfo;
				OfficialFileResult item2 = docset.HandleSubmissionPostProcessing(xmlDocument, targetHost, submissionMode, submitter, out strTempAdditionalInfo);
				return new Tuple<OfficialFileResult, string>(item2, strTempAdditionalInfo);
			}, (Exception e) => docset.HandleSubmissionError(e), delegate(List<RecordsRepositoryProperty> rgofp)
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				string strAdditionalInfo;
				OfficialFileResult item2 = docset.SendToOfficialFile(targetHost, submissionMode, submitter, string.Empty, rgofp, out strAdditionalInfo);
				return new Tuple<OfficialFileResult, string>(item2, strAdditionalInfo);
			}, out additionalInfo);
		}
		finally
		{
			if (contentStream != null)
			{
				contentStream.Close();
				contentStream = null;
			}
		}
	}
}
