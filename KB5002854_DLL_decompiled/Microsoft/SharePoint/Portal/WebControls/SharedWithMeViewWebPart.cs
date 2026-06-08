using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SharedWithMeViewWebPart")]
public class SharedWithMeViewWebPart : WebPart, IWebPartPageComponentProvider
{
	private XsltListViewWebPart m_xlvWebPart;

	private bool isDocumentsWeHaveInCommonView;

	public WebPartContextualInfo WebPartContextualInfo
	{
		get
		{
			try
			{
				if (m_xlvWebPart == null)
				{
					return null;
				}
				WebPartContextualInfo webPartContextualInfo = ((BaseXsltListWebPart)m_xlvWebPart).WebPartContextualInfo;
				if (webPartContextualInfo != null)
				{
					webPartContextualInfo.ConvertableToNormalTab = true;
				}
				return webPartContextualInfo;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680985u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:SharedWithMeViewWebPart.WebPartContextualInfo:Exception", ex.ToString());
				throw;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		((WebPart)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.DocumentsSharedWithMe.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "followingcommon.js", false);
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			((Ribbon)(object)current).TrimById("Ribbon.Document");
			((Ribbon)(object)current).TrimById("Ribbon.Library");
		}
		isDocumentsWeHaveInCommonView = SPRequestParameterUtility.TryGetValue<bool>(((Control)(object)this).Page.Request, "DocumentsWeHaveInCommon");
		Control control = ((Control)(object)this).Page.Master.FindControl("PlaceHolderPageTitleInTitleArea");
		checked
		{
			if (control != null)
			{
				if (((Control)(object)this).Page is PersonalWebPartPage { ShouldRegisterProfileHeaderScript: not false } && !SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "SharedWithMe_UpdateMySiteDocumentsTitleLinks"))
				{
					string text = (isDocumentsWeHaveInCommonView ? "true" : "false");
					string text2 = "SP.SOD.executeFunc('portal.js', 'MySite_UpdateMySiteDocumentsTitleLinks', function () {\r\n                                MySite_UpdateMySiteDocumentsTitleLinks(" + text + ");});";
					SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "SharedWithMe_UpdateMySiteDocumentsTitleLinks", text2);
				}
				EncodedLiteral val = new EncodedLiteral();
				if (isDocumentsWeHaveInCommonView)
				{
					((Literal)(object)val).Text = SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:spscore,DocumentsWeHaveInCommon_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
				}
				else
				{
					((Literal)(object)val).Text = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_DocumentsSharedWithMeView_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				control.Controls.Clear();
				control.Controls.Add((Control)(object)val);
			}
		}
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		try
		{
			((WebPart)this).RenderWebPart(writer);
			RenderListData();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680986u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:SharedWithMeViewWebPart.RenderWebPart:Exception", ex.ToString());
			throw;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			((Control)(object)this).EnsureChildControls();
			((Control)this).OnLoad(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680987u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:SharedWithMeViewWebPart.OnLoad:Exception", ex.ToString());
			throw;
		}
	}

	protected override void CreateChildControls()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		try
		{
			((Control)this).CreateChildControls();
			if (SPContext.Current != null && m_xlvWebPart == null)
			{
				SPList list = SPContext.Current.List;
				SPView viewByBaseViewId = list.Views.GetViewByBaseViewId("54");
				XsltListViewWebPart val = (XsltListViewWebPart)SPWebPartManager.CreateWebPartFromList(list);
				((Control)(object)val).ID = "idSharedWithMeViewWebPart";
				val.ViewFlag = "1";
				((DataFormWebPart)val).XmlDefinition = viewByBaseViewId.HtmlSchemaXml;
				((BaseXsltListWebPart)val).ViewGuid = viewByBaseViewId.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				((DataFormWebPart)val).ListDisplayName = list.Title;
				((DataFormWebPart)val).ListUrl = SPUrlUtility.CombineUrl(list.ParentWeb.ServerRelativeUrl, list.RootFolder.Url);
				((Part)(object)val).ChromeType = PartChromeType.None;
				val.DisableColumnFiltering = true;
				val.InplaceSearchEnabled = false;
				val.DisableViewSelectorMenu = true;
				((Control)(object)this).Controls.Add((Control)(object)val);
				m_xlvWebPart = val;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1680988u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "{0}:{1}", "MySiteDocLib:SharedWithMeViewWebPart.CreateChildControls:Exception", ex.ToString());
			throw;
		}
	}

	private void RenderListData()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SharedWithMeViewWebPart.RenderListData");
		try
		{
			string text = null;
			text = ((!isDocumentsWeHaveInCommonView) ? SharedWithMeViewWorker.GetListDataScript(((WebPart)m_xlvWebPart).Qualifier, "Modified", isAscendingSort: false, 0, 30) : GetListDataScriptForDocumentsWeHaveInCommonView(0, 30, isAscendingSort: false));
			string text2 = "document.getElementById('WebPart' + '" + ((WebPart)m_xlvWebPart).Qualifier + "').style.display = 'block';";
			string text3 = "document.getElementById('WebPart' + '" + ((WebPart)this).Qualifier + "').style.display = 'block';";
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(XsltListViewWebPart), ((BaseXsltListWebPart)m_xlvWebPart).ViewGuid, text);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(XsltListViewWebPart), ((BaseXsltListWebPart)m_xlvWebPart).ViewGuid, text2);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(XsltListViewWebPart), ((BaseXsltListWebPart)m_xlvWebPart).ViewGuid, text3);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetListDataScriptForDocumentsWeHaveInCommonView(int startRow, int rowLimit, bool isAscendingSort)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		if (((Control)(object)this).Page is IPersonalPage { Profile: not null } personalPage)
		{
			text = personalPage.Profile.DisplayName;
			if (SPContext.Current != null && SPContext.Current.Web != null && string.Equals(personalPage.Profile.AccountName, ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(7899289u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.High, "The 2 DocumentsWeHaveInCommon users are the same user! Tenant: {0}", SPContext.Current.SiteSubscription.Id.Id);
			}
		}
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			text2 = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryListUrl(SPContext.Current.Web);
		}
		string text3 = "\r\n                        var _sharedWitMeViewCtx;\r\n                        for (var ctxName in g_ctxDict)\r\n                        {\r\n                            if (g_ctxDict[ctxName].wpq == '" + ((WebPart)m_xlvWebPart).Qualifier + "')\r\n                            {\r\n                                _sharedWitMeViewCtx = g_ctxDict[ctxName];\r\n                                break;\r\n                            }\r\n                        }\r\n                        var _sharedWithPersonCtx = {};\r\n                        _sharedWithPersonCtx.PersonName = '" + text + "';\r\n                        _sharedWithPersonCtx.DocumentLibraryUrl = '" + text2 + "'\r\n                        _sharedWitMeViewCtx.SharedWithPersonContext = _sharedWithPersonCtx;\r\n                        ";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(XsltListViewWebPart), "SharedWithPersonView_" + ((BaseXsltListWebPart)m_xlvWebPart).ViewGuid, text3);
		return SharedWithPersonViewWorker.GetListDataScript(((WebPart)m_xlvWebPart).Qualifier, "Modified", isAscendingSort, startRow, rowLimit, text, text2, onlyDocuments: false);
	}
}
