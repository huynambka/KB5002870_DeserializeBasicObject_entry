using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class InplaceViewEditor : LayoutsPageBase, IContextInitialize
{
	private SPWeb m_web;

	private SPList m_list;

	private SPView m_view;

	private Guid m_viewGuid = Guid.Empty;

	private string m_strCmd = string.Empty;

	private string m_viewId;

	private string m_strPage = string.Empty;

	private string m_strViewCount = string.Empty;

	private string m_strItem = string.Empty;

	private bool? m_bIsXslView;

	private bool? m_bIsCSR;

	private bool? m_bIsRibbon;

	private bool? m_shouldGetCascadeDeleteWarningMessage;

	protected FormField fldEdit;

	protected Literal closeScript;

	protected SiteMapPath inplContentMap;

	private static readonly Guid s_guidJsonContentTypeResponseKillSwitch = new Guid("76968FB7-2398-4EE0-90F7-E534A4E5A3AD");

	private SPList List
	{
		get
		{
			if (m_list == null)
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Context.Request, "List").Value;
				SPWeb privateWeb = PrivateWeb;
				if (m_list == null)
				{
					m_list = privateWeb.Lists.GetListById(value, true);
				}
			}
			return m_list;
		}
	}

	private string PageLastRow
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "PageLastRow");
			if (value != null)
			{
				return value;
			}
			return string.Empty;
		}
	}

	private string PageFirstRow
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "PageFirstRow");
			if (value != null)
			{
				return value;
			}
			return string.Empty;
		}
	}

	public override RequestResources RequestResources => (RequestResources)(((UnsecuredLayoutsPageBase)this).RequestResources | 0x10);

	public bool IsXslView
	{
		get
		{
			if (m_bIsXslView.HasValue)
			{
				return m_bIsXslView.Value;
			}
			if (SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Context.Request, "IsXslView", "TRUE", StringComparison.Ordinal))
			{
				m_bIsXslView = true;
			}
			else
			{
				m_bIsXslView = false;
			}
			return m_bIsXslView.Value;
		}
	}

	private bool IsCSR
	{
		get
		{
			if (m_bIsCSR.HasValue)
			{
				return m_bIsCSR.Value;
			}
			if (SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Context.Request, "IsCSR", "TRUE", StringComparison.Ordinal))
			{
				m_bIsCSR = true;
			}
			else
			{
				m_bIsCSR = false;
			}
			return m_bIsCSR.Value;
		}
	}

	private bool IsRibbon
	{
		get
		{
			if (m_bIsRibbon.HasValue)
			{
				return m_bIsRibbon.Value;
			}
			if (SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Context.Request, "IsRibbon", "TRUE", StringComparison.Ordinal))
			{
				m_bIsRibbon = true;
			}
			else
			{
				m_bIsRibbon = false;
			}
			return m_bIsRibbon.Value;
		}
	}

	public override Guid RequestViewGuid
	{
		get
		{
			if (m_viewGuid == Guid.Empty && IsXslView)
			{
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Context.Request, "View", (SPRequestParameterSource)2);
				if (value.HasValue)
				{
					m_viewGuid = value.Value;
				}
			}
			return m_viewGuid;
		}
	}

	private string ViewId
	{
		get
		{
			if (m_viewId != null)
			{
				return m_viewId;
			}
			return View.InternalName;
		}
	}

	private SPView View
	{
		get
		{
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Expected O, but got Unknown
			if (m_view == null)
			{
				if (SPContext.Current != null && SPContext.Current.HasRemoteContext)
				{
					m_view = List.DefaultView;
					m_view.IsXslView = true;
					SPList.SetViewFlags(m_view, ((Control)(object)this).Context);
					return m_view;
				}
				Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Control)(object)this).Context.Request, "View", (SPRequestParameterSource)2);
				if (value.HasValue)
				{
					if (value.Value != Guid.Empty)
					{
						m_view = List.Views[value.Value];
					}
					else
					{
						m_viewId = Guid.Empty.ToString("B");
					}
				}
				if (m_view == null)
				{
					string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "ListViewPageUrl");
					if (string.IsNullOrEmpty(value2))
					{
						m_view = List.DefaultView;
					}
					else
					{
						value2 = SPHttpUtility.UrlKeyValueDecode(value2);
						if (value2.StartsWith("http://", StringComparison.InvariantCultureIgnoreCase))
						{
							value2 = value2.Substring(7);
						}
						else if (value2.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase))
						{
							value2 = value2.Substring(8);
						}
						value2 = value2.Substring(value2.IndexOf('/'));
						foreach (SPView item in (SPBaseCollection)List.Views)
						{
							SPView val = item;
							if (val.ServerRelativeUrl == value2)
							{
								m_view = val;
								break;
							}
						}
						if (m_view == null)
						{
							m_view = List.DefaultView;
						}
					}
				}
				m_view.IsXslView = SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Context.Request, "IsXslView", "TRUE", StringComparison.Ordinal);
				SPList.SetViewFlags(m_view, ((Control)(object)this).Context);
			}
			return m_view;
		}
	}

	private string Cmd
	{
		get
		{
			if (string.IsNullOrEmpty(m_strCmd))
			{
				m_strCmd = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Cmd");
			}
			return m_strCmd;
		}
	}

	private string ItemId
	{
		get
		{
			if (string.IsNullOrEmpty(m_strItem))
			{
				m_strItem = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "ID");
			}
			return m_strItem;
		}
	}

	private string ListViewPageUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_strPage))
			{
				m_strPage = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "ListViewPageUrl");
			}
			return m_strPage;
		}
	}

	private string ViewCount
	{
		get
		{
			if (string.IsNullOrEmpty(m_strViewCount))
			{
				m_strViewCount = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "ViewCount");
			}
			return m_strViewCount;
		}
	}

	private bool ShouldGetCascadeDeleteWarningMessage
	{
		get
		{
			if (!m_shouldGetCascadeDeleteWarningMessage.HasValue)
			{
				m_shouldGetCascadeDeleteWarningMessage = SPRequestParameterUtility.QueryStringEquals(((Control)(object)this).Context.Request, "CascDelWarnMessage", "1", StringComparison.Ordinal);
			}
			return m_shouldGetCascadeDeleteWarningMessage.Value;
		}
	}

	private string FieldName => SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "Field");

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)65536;

	protected override bool RequireDefaultLayoutsRights => false;

	private SPWeb PrivateWeb
	{
		get
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			if (m_web != null)
			{
				return m_web;
			}
			SPContext val = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : null);
			if (val != null)
			{
				SPReliabilityMonitor val2 = new SPReliabilityMonitor("InplviewAspxEnsureRemoteContext", TaggingUtilities.ReserveTag(6046356u), TaggingUtilities.ReserveTag(6046357u), TaggingUtilities.ReserveTag(6046358u), (SPLogType)0, (Dictionary<string, object>)null);
				try
				{
					if (val.List != null)
					{
						m_list = val.List;
						m_web = val.Web;
						((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
					}
					else
					{
						string text = string.Format(CultureInfo.InvariantCulture, "InplviewAspxEnsureRemoteContext: missing remoteFolder. QueryString:({0}). InplRootFolder:({1})", new object[1] { (HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query) });
						((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(6046359u), text, (Dictionary<string, object>)null);
					}
				}
				catch (Exception ex)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "InplviewAspxEnsureRemoteContext: exception thrown. QueryString:({0}). InplRootFolder:({1}). e:({2})", new object[3]
					{
						(HttpContext.Current == null) ? "[HttpContext is null]" : ((HttpContext.Current.Request.Url == null) ? "[Uri is null]" : HttpContext.Current.Request.Url.Query),
						SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "InplRootFolder", (SPRequestParameterSource)1),
						ex
					});
					((SPReliabilityMonitorBase)val2).UnexpectedFailure(text2, (Dictionary<string, object>)null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			if (m_web == null)
			{
				m_web = ((UnsecuredLayoutsPageBase)this).Web;
			}
			return m_web;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected InplaceViewEditor()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	private bool Execute(string strCmd)
	{
		if (!string.IsNullOrEmpty(ListViewPageUrl))
		{
			string text = SPEncode.UrlDecodeAsUrl(ListViewPageUrl);
			if (SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, text))
			{
				PrivateWeb.Request.SetVar(PrivateWeb.Url, "ListViewPageUrl", text);
			}
		}
		if (!string.IsNullOrEmpty(ViewCount))
		{
			PrivateWeb.Request.SetVar(PrivateWeb.Url, "ViewCount", ViewCount);
		}
		PrivateWeb.Request.SetVar(PrivateWeb.Url, "MasterVersion", PrivateWeb.UIVersion.ToString(CultureInfo.InvariantCulture));
		((Page)this).Response.Cache.SetCacheability(HttpCacheability.NoCache);
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "InplRootFolder", (SPRequestParameterSource)1);
		if (value != null)
		{
			PrivateWeb.Request.SetVar(PrivateWeb.Url, "RootFolder", value);
		}
		switch (Cmd)
		{
		case "EcbView":
			List.RenderEcbView(View, ViewId, IsXslView, ShouldGetCascadeDeleteWarningMessage, ((Page)this).Response.Output);
			break;
		case "Ctx":
			List.RenderCtxMenuView(View, ViewId, FieldName, ItemId, ShouldGetCascadeDeleteWarningMessage, IsXslView, IsCSR, ((Page)this).Response.Output);
			break;
		case "ClosePopUI":
			((Page)this).Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			break;
		case "Schema":
			if (!SPKillSwitch.IsActivated(s_guidJsonContentTypeResponseKillSwitch, "12/01/2017", "Set response content type to application/json") && HttpContext.Current != null)
			{
				HttpContext.Current.Response.ContentType = "application/json";
			}
			RenderListSchema();
			break;
		default:
			RenderListView();
			break;
		}
		return true;
	}

	private void RenderListView()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		PageImpressionManager current = PageImpressionManager.GetCurrent(((Control)(object)this).Page);
		List.PageImpressionManager = current;
		if (IsCSR && List.HasExternalDataSource)
		{
			string viewXml = View.GetViewXml();
			SPView view = View;
			XsltListViewWebPart val = List.InstantiateViewWithProperty(view, PrivateWeb, viewXml, false, false, false);
			IDataSource dataSource = ((DataFormWebPart)val).GetDataSource();
			if (dataSource != null && !string.IsNullOrEmpty(view.OverrideSelectCommand))
			{
				SPDataSource val2 = (SPDataSource)((dataSource is SPDataSource) ? dataSource : null);
				if (val2 != null)
				{
					val2.SelectCommand = view.OverrideSelectCommand;
					val2.Scope = view.Scope;
					val.HasOverrideSelectCommand = true;
				}
			}
			((DataFormWebPart)val).PrepareAndPerformTransform();
			List.RenderListData(val, View, ((Page)this).Response.Output);
		}
		else
		{
			empty = List.RenderAsHtml((SPQuery)null, View);
			((Page)this).Response.Write(empty);
		}
		if (current != null)
		{
			current.WriteData(((Control)(object)this).Page);
		}
	}

	private void RenderListSchema()
	{
		string viewXml = View.GetViewXml();
		XsltListViewWebPart val = List.InstantiateViewWithProperty(View, PrivateWeb, viewXml, false, false, false);
		((DataFormWebPart)val).PrepareAndPerformTransform();
		List.RenderListSchema(val, View, ((Page)this).Response.Output);
	}

	protected override void OnInitComplete(EventArgs e)
	{
		((Page)this).OnInitComplete(e);
		HttpContext current = HttpContext.Current;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAppCache) && current != null && current.Request != null && current.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
		{
			current.Request.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] = "t";
		}
		try
		{
			if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "List")))
			{
				((LayoutsPageBase)this).PageTargetSecurableObject = (SPSecurableObject)(object)List;
			}
		}
		catch (SPException)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAppCache))
			{
				((LayoutsPageBase)this).CheckRights();
			}
			throw;
		}
		((LayoutsPageBase)this).CheckRights();
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (IsCSR && !IsRibbon)
		{
			((Control)(object)this).Context.Response.ContentType = "application/json";
			HttpContext current = HttpContext.Current;
			if (current != null && current.Request != null && !current.Request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
			{
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentCulture, "JsonOnGetNotAllowed", new object[0]));
			}
		}
		bool flag = true;
		try
		{
			flag = Execute(Cmd);
		}
		catch (Exception ex)
		{
			((Page)this).Response.StatusCode = 601;
			string s = default(string);
			if (!DataFormWebPart.HandleGeneralExceptionInner(PrivateWeb, List, ex, ref s))
			{
				s = string.Format(CultureInfo.InvariantCulture, "<div class=\"{0}\">{1}</div>", new string[2]
				{
					"ms-vb",
					SPResource.GetString("CallbackDataBadJSONText", new object[0])
				});
				s = s + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
			}
			int num = 1;
			for (Exception innerException = ex.InnerException; innerException != null; innerException = innerException.InnerException)
			{
				ULS.SendTraceTag(1942980u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WebParts, (ULSTraceLevel)20, "{0}", new object[1] { "InnerException " + num + ": " + innerException.ToString() });
				num++;
			}
			((Page)this).Response.Write(s);
		}
		if (flag)
		{
			((Page)this).Response.Flush();
			((Page)this).Response.End();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void OnPreContextInitialized(SPWeb web)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, "InplRootFolder", (SPRequestParameterSource)1);
		if (value != null)
		{
			PrivateWeb.Request.SetVar(PrivateWeb.Url, "RootFolder", value);
		}
	}
}
