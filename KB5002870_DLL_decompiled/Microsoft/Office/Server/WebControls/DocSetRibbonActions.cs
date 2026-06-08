using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocSetRibbonActions : DocSetControl, IPostBackEventHandler
{
	[DataContract]
	internal class JsonDocSetHomePageData
	{
		[DataMember]
		internal bool bCreateVersion;

		[DataMember]
		internal bool bVersionHistory;

		[DataMember]
		internal bool bDeletePermissions;

		[DataMember]
		internal bool bEditPropertiesPermissions;

		[DataMember]
		internal bool bEditPermissionsPermissions;

		[DataMember]
		internal bool bWorkflowPermissions;

		[DataMember]
		internal bool bSendToPermissions;

		[DataMember]
		internal bool bManageVideoRenditions;

		[DataMember]
		internal string urlCreateVersion;

		[DataMember]
		internal string urlVersionHistory;

		[DataMember]
		internal string urlWorkflows;

		[DataMember]
		internal string urlManageVideoRenditions;

		[DataMember]
		internal string urlDownloadCopy;

		[DataMember]
		internal string urlSendToRC;

		[DataMember]
		internal string urlWelcomePage;

		[DataMember]
		internal string idDocSet;

		[DataMember]
		internal string urlDocSet;

		[DataMember]
		internal string fnDeleteSet;

		[DataMember]
		internal string pbFnDeleteSet;

		[DataMember]
		internal string DeleteConfirmation;
	}

	private const string DeleteSetPostBackEventArgument = "_DeleteSet";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (SPContext.Current.Web.UIVersion >= 4)
		{
			RegisterClientData();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "_DeleteSet" && base.DocumentSetItem != null && base.DocumentSetFolder != null)
		{
			SPFolder parentFolder = base.DocumentSetFolder.ParentFolder;
			string serverRelativeUrl = parentFolder.ServerRelativeUrl;
			base.DocumentSetItem.Recycle();
			SPUtility.Redirect(serverRelativeUrl, (SPRedirectFlags)1, Context);
		}
	}

	internal string DeleteSetPostBack()
	{
		return Page.ClientScript.GetPostBackEventReference(this, "_DeleteSet");
	}

	private static bool ShouldManageVideoRenditionsEnabled(SPListItem listItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (listItem != null)
		{
			SPContentTypeId contentTypeId = listItem.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(DlcContentTypeIds.VideoSet))
			{
				string urlFieldValue = CommonUtilities.GetUrlFieldValue(listItem, FieldId.VideoSetDefaultEncoding);
				result = !string.IsNullOrEmpty(urlFieldValue) & ((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)4) & ((SPSecurableObject)listItem).DoesUserHavePermissions((SPBasePermissions)2);
			}
		}
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public void RegisterClientData()
	{
		string text = "/" + SPUtility.ContextLayoutsFolder + "/";
		JsonDocSetHomePageData jsonDocSetHomePageData = new JsonDocSetHomePageData();
		string text2 = ((SPItem)base.DocumentSetItem).ID.ToString(CultureInfo.InvariantCulture);
		jsonDocSetHomePageData.bCreateVersion = base.DocumentSetParentList.EnableVersioning & ((SPSecurableObject)base.DocumentSetItem).DoesUserHavePermissions((SPBasePermissions)4);
		jsonDocSetHomePageData.bVersionHistory = base.DocumentSetParentList.EnableVersioning & ((SPSecurableObject)base.DocumentSetItem).DoesUserHavePermissions((SPBasePermissions)1);
		jsonDocSetHomePageData.bEditPropertiesPermissions = ((SPSecurableObject)base.DocumentSetItem).DoesUserHavePermissions((SPBasePermissions)4);
		jsonDocSetHomePageData.bEditPermissionsPermissions = ((SPSecurableObject)base.DocumentSetItem).DoesUserHavePermissions((SPBasePermissions)33554432);
		jsonDocSetHomePageData.bDeletePermissions = ((SPSecurableObject)base.DocumentSetItem).DoesUserHavePermissions((SPBasePermissions)8);
		jsonDocSetHomePageData.bManageVideoRenditions = ShouldManageVideoRenditionsEnabled(base.DocumentSetItem);
		jsonDocSetHomePageData.bWorkflowPermissions = true;
		jsonDocSetHomePageData.bSendToPermissions = true;
		string text3 = SPHttpUtility.EcmaScriptStringLiteralEncode(SPContext.Current.Web.Url);
		string text4 = "?List=" + base.DocumentSetParentList.ID.ToString("B") + "&ID=" + text2 + "&" + SPHttpUtility.UrlKeyValueEncode("Source", CommonUtility.CurrentUri.ToString());
		string urlCreateVersion = "SP.UI.ModalDialog.ShowPopupDialog(\"" + SPUrlUtility.CombineUrl(text3, text + "CreateDocSetVersion.aspx") + text4 + "\");";
		jsonDocSetHomePageData.urlCreateVersion = urlCreateVersion;
		string urlVersionHistory = "SP.UI.ModalDialog.ShowPopupDialog(\"" + SPUrlUtility.CombineUrl(text3, text + "DocSetVersions.aspx") + text4 + "\");";
		jsonDocSetHomePageData.urlVersionHistory = urlVersionHistory;
		string urlWorkflows = "STSNavigate(\"" + SPUrlUtility.CombineUrl(text3, text + "workflow.aspx") + text4 + "\");";
		jsonDocSetHomePageData.urlWorkflows = urlWorkflows;
		jsonDocSetHomePageData.urlManageVideoRenditions = GetManageRenditionsClientCodeNavigation(base.DocumentSetItem, null);
		string urlDownloadCopy = "STSNavigate(\"" + SPUrlUtility.CombineUrl(text3, text + "DocSetExport.aspx") + text4 + "\");";
		jsonDocSetHomePageData.urlDownloadCopy = urlDownloadCopy;
		string urlSendToRC = "STSNavigate(\"" + SPUrlUtility.CombineUrl(text3, text + "DocSetSend.aspx") + text4 + "\");";
		jsonDocSetHomePageData.urlSendToRC = urlSendToRC;
		jsonDocSetHomePageData.idDocSet = text2;
		jsonDocSetHomePageData.urlDocSet = SPHttpUtility.UrlPathEncode(base.DocumentSetFolder.ServerRelativeUrl, true);
		jsonDocSetHomePageData.urlWelcomePage = CommonUtility.CurrentUri.AbsoluteUri;
		jsonDocSetHomePageData.fnDeleteSet = "DeleteSet()";
		jsonDocSetHomePageData.pbFnDeleteSet = DeleteSetPostBack();
		jsonDocSetHomePageData.DeleteConfirmation = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetDeleteConfirmation, CultureInfo.CurrentUICulture);
		CommonUtilities.OutputJson<JsonDocSetHomePageData>(jsonDocSetHomePageData, Page, "docsetHomePageData");
	}

	internal static string GetManageRenditionsClientCodeNavigation(SPListItem videoSetItem, string sourceQueryParamValue)
	{
		return "STSNavigate(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, SPUtility.ContextLayoutsFolder), "managevideorenditions.aspx" + GetQueryParamsForManageVideoRenditions(videoSetItem, sourceQueryParamValue))) + "\");";
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private static string GetQueryParamsForManageVideoRenditions(SPListItem videoSetItem, string sourceQueryParamValue)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection.Add("List", videoSetItem.ParentList.ID.ToString("B"));
		nameValueCollection.Add("ID", ((SPItem)videoSetItem).ID.ToString(CultureInfo.InvariantCulture));
		nameValueCollection.Add("FolderCTID", ((object)videoSetItem.ContentTypeId/*cast due to .constrained prefix*/).ToString());
		nameValueCollection.Add("RootFolder", videoSetItem.Folder.ServerRelativeUrl);
		if (!string.IsNullOrEmpty(sourceQueryParamValue))
		{
			nameValueCollection.Add("Source", sourceQueryParamValue);
		}
		return CommonUtilities.ToQueryString(nameValueCollection, false);
	}
}
