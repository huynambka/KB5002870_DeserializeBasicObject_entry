using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PublicSitesUpload : UploadPage
{
	protected HtmlInputButton btnUploadAndPublish;

	protected HtmlInputButton btnOK;

	private bool uploadAndPublish;

	private bool ShowPublishDialog
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ShowPublishDialog"];
			if (obj == null || !(obj is bool))
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ShowPublishDialog"] = value;
		}
	}

	private SPLongOperation CurrentLongOperation
	{
		get
		{
			object obj = ((Control)(object)this).Context.Items[typeof(SPLongOperation)];
			return (SPLongOperation)((obj is SPLongOperation) ? obj : null);
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		base.customPage = true;
		((UploadPage)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((UploadPage)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			if (((UploadPage)this).CurrentList != null && ((SPList)((UploadPage)this).CurrentList).EnableVersioning && ((SPSecurableObject)((UploadPage)this).CurrentList).DoesUserHavePermissions((SPBasePermissions)4))
			{
				btnUploadAndPublish.Visible = true;
				btnOK.Value = Resources.GetString("PublicSitesUploadPageUploadButtonText");
				ShowPublishDialog = false;
				ULS.SendTraceTag(4282565u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublicSitesFileSharing: OnLoad, upload file on publishing enabled library on site {0}.", ((UnsecuredLayoutsPageBase)this).Web.Url);
			}
			else
			{
				ShowPublishDialog = true;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterOnSubmitStatement(((Control)(object)this).Page, typeof(PublicSitesUpload), "restoreform", "ForceRestoreToOriginalFormAction();");
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected void OnBtnUploadAndPublishClick(object o, EventArgs e)
	{
		ULS.SendTraceTag(4282566u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublicSitesFileSharing: OnBtnUploadAndPublishClick, Upload and Publish on site {0}.", ((UnsecuredLayoutsPageBase)this).Web.Url);
		uploadAndPublish = true;
		((UploadPage)this).OnSubmit(o, e);
	}

	protected override void PostProcessOfSingleFileUpload()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		if (!((UploadPage)this).IsFileSuccessfullyUploaded || (!ShowPublishDialog && !uploadAndPublish) || (((UploadPage)this).CurrentList != null && (!((SPList)((UploadPage)this).CurrentList).EnableMinorVersions || (int)((SPList)((UploadPage)this).CurrentList).DraftVersionVisibility == 0)))
		{
			return;
		}
		if (((Page)this).Request.Files.Count == 0)
		{
			ULS.SendTraceTag(4282567u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublicSitesFileSharing: PostProcessOfSingleFileUpload, file to process is null.");
			return;
		}
		HttpPostedFile httpPostedFile = ((Page)this).Request.Files[0];
		string fileName = GetFileName(httpPostedFile.FileName);
		string url = CommonUtilities.ConcatUrls(((UploadPage)this).CurrentFolderServerRelativeUrl, fileName);
		SPFile file = null;
		if (((UnsecuredLayoutsPageBase)this).Web.TryGetFile(url, out file))
		{
			if ((int)file.Level == 1)
			{
				return;
			}
			if (uploadAndPublish)
			{
				file.Publish(string.Empty);
				return;
			}
			string text = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, SPUtility.ContextLayoutsFolder, string.Format(CultureInfo.CurrentCulture, "publicsitespublishdialog.aspx?file={0}&path={1}", new object[2]
			{
				SPHttpUtility.UrlKeyValueEncode(file.Name),
				SPHttpUtility.UrlKeyValueEncode(file.ServerRelativeUrl)
			}));
			if (CurrentLongOperation != null)
			{
				CurrentLongOperation.End(text);
			}
		}
		else
		{
			ULS.SendTraceTag(4282568u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublicSitesFileSharing: PostProcessOfSingleFileUpload, file to process doesn't exist.");
		}
	}

	private static string GetFileName(string s)
	{
		int num = s.LastIndexOf('\\');
		if (num >= 0)
		{
			return s.Substring(checked(num + 1));
		}
		return s;
	}
}
