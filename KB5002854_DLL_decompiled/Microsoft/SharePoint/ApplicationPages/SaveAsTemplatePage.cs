using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SaveAsTemplatePage : WebAdminPageBase
{
	protected TextBox TxtSaveAsTemplateName;

	protected TextBox TxtSaveAsTemplateTitle;

	protected TextBox TxtSaveAsTemplateDescription;

	protected CheckBox CbSaveData;

	protected Button BtnSaveAsTemplate;

	protected PlaceHolder PanelIncludeContent;

	private SPList m_ListSel;

	public SPList ListSel => m_ListSel;

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (m_ListSel != null)
			{
				return (SPBasePermissions)264192;
			}
			return (SPBasePermissions)138622013440L;
		}
	}

	internal void HandleAccessDeniedForListTemplate(Guid rootWebId, Guid listTemplateCatalogId)
	{
		HttpContext current = HttpContext.Current;
		current.Items["AccessDeniedOnDiffWeb"] = true;
		current.Items["AccessDeniedAgainstExternalWebId"] = rootWebId.ToString("B");
		current.Items["AccessDeniedAgainstExternalListId"] = listTemplateCatalogId.ToString("B");
		SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
	}

	internal void HandleAccessDeniedForListTemplate(Guid rootWebId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string siteUrl = contextWeb.Site.Url;
		SPList listTemplateCatalog = null;
		Guid listTemplateCatalogId = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteUrl);
			try
			{
				listTemplateCatalog = val.RootWeb.GetCatalog((SPListTemplateType)114);
				listTemplateCatalogId = ((listTemplateCatalog == null) ? Guid.Empty : listTemplateCatalog.ID);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		HandleAccessDeniedForListTemplate(rootWebId, listTemplateCatalogId);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		base.OnLoad(e);
		TxtSaveAsTemplateName.MaxLength = 123;
		TxtSaveAsTemplateTitle.MaxLength = 255;
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2);
		if (valueCheckType != null && valueCheckType != "")
		{
			SPListCollection lists = contextWeb.Lists;
			Guid guid = new Guid(valueCheckType);
			m_ListSel = lists[guid];
			SPWeb rootWeb = contextWeb.Site.RootWeb;
			Guid iD = rootWeb.ID;
			SPList val = null;
			Guid empty = Guid.Empty;
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				val = rootWeb.GetCatalog((SPListTemplateType)114);
				empty = ((val == null) ? Guid.Empty : val.ID);
				if (val == null)
				{
					HandleAccessDeniedForListTemplate(iD);
				}
				else if (!val.DoesUserHavePermissionsForUI((SPBasePermissions)264194))
				{
					HandleAccessDeniedForListTemplate(iD, empty);
				}
			}
			catch (UnauthorizedAccessException)
			{
				HandleAccessDeniedForListTemplate(iD);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (m_ListSel.ExcludeFromTemplate || (m_ListSel.IsThrottled && !contextWeb.Site.WebApplication.CurrentUserIgnoreThrottle()))
			{
				CbSaveData.Checked = false;
				CbSaveData.Enabled = false;
			}
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_ListSel;
		}
		else if (!((Control)(object)this).Page.IsPostBack)
		{
			SPSolutionExporter.ThrowIfCantExportSite(contextWeb);
			SPList catalog = contextWeb.GetCatalog((SPListTemplateType)121);
			if (catalog != null)
			{
				((SPSecurableObject)catalog).CheckPermissions((SPBasePermissions)264194);
			}
			bool flag = SPMeeting.IsMeetingWorkspaceWeb(contextWeb) || contextWeb.WebTemplateId == 4;
			if (flag)
			{
				CbSaveData.Checked = false;
				CbSaveData.Enabled = false;
			}
			PanelIncludeContent.Visible = !flag;
		}
	}

	protected void BtnSaveAsTemplate_Click(object sender, EventArgs e)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Invalid comparison between Unknown and I4
		string text = TxtSaveAsTemplateName.Text.Trim();
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string serverUrl = ((UnsecuredLayoutsPageBase)this).Site.ServerUrl;
		string layoutsFolder = SPUtility.GetLayoutsFolder(contextWeb);
		if (m_ListSel == null)
		{
			text += ".wsp";
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			val.Begin();
			SPWeb rootWeb = contextWeb.Site.RootWeb;
			bool flag = rootWeb != null && ((SPSecurableObject)rootWeb).DoesUserHavePermissions((SPBasePermissions)1073741824);
			string text2 = SPHttpUtility.UrlKeyValueEncode(SPSolutionExporter.ExportWebToGallery(contextWeb, text, TxtSaveAsTemplateTitle.Text.Trim(), TxtSaveAsTemplateDescription.Text.Trim(), (ExportMode)0, CbSaveData.Checked, (Action<string>)null, flag));
			string text3 = SPHttpUtility.UrlKeyValueEncode(serverUrl + contextWeb.Site.GetCatalog((SPListTemplateType)121).DefaultViewUrl);
			string text4 = "Success.aspx";
			string text5 = "SaveSiteAsTemplate" + (flag ? "" : "NotActivated");
			string text6 = "?NextUrl=/" + layoutsFolder + "/settings.aspx&Msg=" + text5 + "&LinkUrl=" + text3 + "&SolUrl=" + text2;
			val.End(text4, (SPRedirectFlags)5, ((Control)(object)this).Context, text6);
		}
		else
		{
			text += ".stp";
			m_ListSel.SaveAsTemplate(text, (TxtSaveAsTemplateTitle.Text == "") ? null : TxtSaveAsTemplateTitle.Text.Trim(), (TxtSaveAsTemplateDescription.Text == "") ? null : TxtSaveAsTemplateDescription.Text.Trim(), CbSaveData.Checked);
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2);
			string text7 = (((int)m_ListSel.BaseType == 4) ? "survedit" : "listedit");
			string text8 = SPHttpUtility.UrlKeyValueEncode("/" + layoutsFolder + "/" + text7 + ".aspx?List=" + value);
			string text9 = SPHttpUtility.UrlKeyValueEncode(serverUrl + contextWeb.Site.GetCatalog((SPListTemplateType)114).DefaultViewUrl);
			SPUtility.Redirect("Success.aspx?NextUrl=" + text8 + "&Msg=SaveListAsTemplate&LinkUrl=" + text9, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}
}
