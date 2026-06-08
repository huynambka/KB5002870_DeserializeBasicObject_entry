using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TouchAppPage : LayoutsPageBase
{
	private class TouchAppHostSettings
	{
		public string Mode { get; set; }

		public string Title { get; set; }

		public string SignoutUrl { get; set; }

		public string TouchAppSpRequestGuid { get; set; }

		public string WebAbsoluteUrl { get; set; }

		public string WebServerRelativeUrl { get; set; }

		public string InitialRequestDigest { get; set; }

		public int RequestDigestUpdateInterval { get; set; }

		public int CurrentUserLCID { get; set; }

		public string LayoutsFolder { get; set; }

		public Dictionary<string, object> Flights { get; set; }

		public Dictionary<string, object> ModeSettings { get; set; }
	}

	private interface IHostSettingsBuilder
	{
		void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request);
	}

	private class OneDriveModeSettingsBuilder : IHostSettingsBuilder
	{
		private const string MyDocsUrlModeSettingsKey = "MyDocsUrl";

		private const string SharingFollowedDocsModeSettingsKey = "SharingFollowedDocs";

		private const string ShowSiteDocsModeSettingsKey = "ShowSiteDocs";

		private const string DocCreationFlightModeSettingsKey = "DocCreationEnabled";

		private const string OneDriveSortingFlightModeSettingsKey = "OneDriveSortingEnabled";

		private const string SLVFlightModeSettingsKey = "SLVRenderingEnabled";

		private const string FolderCreationFlightModeSettingsKey = "FolderCreationEnabled";

		private const string UploadFileFlightModeSettingsKey = "UploadFileEnabled";

		private const string OneDriveSearchFlightModeSettingsKey = "OneDriveSearchEnabled";

		private const string OilScriptUrlSettingsKey = "OilScriptUrl";

		private const string DisableRecentPivotModeSettingsKey = "DisableRecentPivot";

		public void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request)
		{
			settings.Title = ((SPContext.Current.Web.CurrentUser != null) ? ((SPPrincipal)SPContext.Current.Web.CurrentUser).Name : null);
			settings.ModeSettings.Add("MyDocsUrl", settings.WebServerRelativeUrl + "/documents");
			settings.ModeSettings.Add("SharingFollowedDocs", VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppSharingFollowedDocs));
			settings.ModeSettings.Add("ShowSiteDocs", VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SitesDocuments) && SPTouchAppHelper.IsDocLibsEverywhereFlightEnabled);
			settings.ModeSettings.Add("OneDriveSortingEnabled", SPTouchAppHelper.IsOneDriveSortingFlightEnabled);
			settings.ModeSettings.Add("SLVRenderingEnabled", SPTouchAppHelper.IsSLVFlightEnabled);
			settings.ModeSettings.Add("DocCreationEnabled", SPTouchAppHelper.IsDocCreationFlightEnabled);
			settings.ModeSettings.Add("OneDriveSearchEnabled", SPTouchAppHelper.IsOneDriveSearchFlightEnabled);
			settings.ModeSettings.Add("FolderCreationEnabled", SPTouchAppHelper.IsFolderCreationFlightEnabled);
			settings.ModeSettings.Add("UploadFileEnabled", SPTouchAppHelper.IsUploadFileFlightEnabled);
			if (SPTouchAppHelper.IsOneDriveSearchFlightEnabled)
			{
				settings.ModeSettings.Add("OilScriptUrl", ScriptLink.GetScriptUrl("odm.js", false));
			}
			settings.ModeSettings.Add("DisableRecentPivot", SPTouchAppHelper.IsDisableRecentPivotFlightEnabled);
		}
	}

	private class SitesModeSettingsBuilder : IHostSettingsBuilder
	{
		public void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request)
		{
			settings.Title = ((SPContext.Current.Web.CurrentUser != null) ? ((SPPrincipal)SPContext.Current.Web.CurrentUser).Name : null);
		}
	}

	private class DocLibsModeSettingsBuilder : IHostSettingsBuilder
	{
		private class ClientDocLibInfo
		{
			public string Title { get; set; }

			public string ServerRelativeUrl { get; set; }

			public string InternalName { get; set; }
		}

		private const string DocLibInfoModeSettingsKey = "DocLibInfo";

		private const string DocCreationFlightModeSettingsKey = "DocCreationEnabled";

		private const string FolderCreationFlightModeSettingsKey = "FolderCreationEnabled";

		private const string UploadFileFlightModeSettingsKey = "UploadFileEnabled";

		public void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request)
		{
			SPWeb web = SPContext.Current.Web;
			settings.Title = web.Title;
			ClientDocLibInfo value = null;
			string value2 = SPRequestParameterUtility.GetValue<string>(request, SPTouchAppHelper.PageQueryParamKey);
			if (!string.IsNullOrEmpty(value2))
			{
				value = getDocLibInfoByInternalName(web, value2);
			}
			settings.ModeSettings.Add("DocLibInfo", value);
			settings.ModeSettings.Add("DocCreationEnabled", SPTouchAppHelper.IsDocCreationFlightEnabled);
			settings.ModeSettings.Add("FolderCreationEnabled", SPTouchAppHelper.IsFolderCreationFlightEnabled);
			settings.ModeSettings.Add("UploadFileEnabled", SPTouchAppHelper.IsUploadFileFlightEnabled);
		}

		private ClientDocLibInfo getDocLibInfoByInternalName(SPWeb web, string docLibInternalName)
		{
			ClientDocLibInfo clientDocLibInfo = null;
			try
			{
				SPList val = web.Lists[new Guid(docLibInternalName)];
				clientDocLibInfo = new ClientDocLibInfo();
				clientDocLibInfo.Title = val.Title;
				clientDocLibInfo.ServerRelativeUrl = val.RootFolder.ServerRelativeUrl;
				clientDocLibInfo.InternalName = val.InternalName;
			}
			catch (Exception)
			{
				clientDocLibInfo = null;
				ULS.SendTraceTag(5022615u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Document Library not found for ID: {0}", new object[1] { docLibInternalName });
			}
			return clientDocLibInfo;
		}
	}

	private class TeamSiteModeSettingsBuilder : IHostSettingsBuilder
	{
		public void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request)
		{
			settings.Title = ((SPContext.Current.Web.Title != null) ? SPContext.Current.Web.Title : null);
		}
	}

	private class SharingModeSettingsBuilder : IHostSettingsBuilder
	{
		public void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request)
		{
		}
	}

	private class ListModeSettingsBuilder : IHostSettingsBuilder
	{
		private class ClientListInfo
		{
			public string Title { get; set; }

			public string ServerRelativeUrl { get; set; }

			public string InternalName { get; set; }

			public List<ClientViewInfo> Views { get; set; }
		}

		private class ClientViewInfo
		{
			public string ID { get; set; }

			public string Title { get; set; }

			public uint RowLimit { get; set; }
		}

		private const string SettingsKey = "ListInfo";

		public void BuildHostSettings(TouchAppHostSettings settings, HttpRequest request)
		{
			ClientListInfo value = null;
			SPWeb web = SPContext.Current.Web;
			string value2 = SPRequestParameterUtility.GetValue<string>(request, SPTouchAppHelper.PageQueryParamKey);
			Guid guid = default(Guid);
			Guid guid2 = default(Guid);
			if (SPTouchAppHelper.TryParseListModePageValue(value2, ref guid, ref guid2))
			{
				SPList listById = web.Lists.GetListById(guid, false);
				if (listById != null)
				{
					value = GetListInfo(listById);
					settings.Title = listById.Title;
				}
				else
				{
					ULS.SendTraceTag(5646027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "List not found for ID: {0}", new object[1] { guid.ToString() });
				}
			}
			settings.ModeSettings.Add("ListInfo", value);
		}

		private ClientListInfo GetListInfo(SPList list)
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			ClientListInfo clientListInfo = new ClientListInfo();
			clientListInfo.Title = list.Title;
			clientListInfo.ServerRelativeUrl = list.RootFolder.ServerRelativeUrl;
			clientListInfo.InternalName = list.InternalName;
			clientListInfo.Views = new List<ClientViewInfo>();
			foreach (SPView item in (SPBaseCollection)list.Views)
			{
				SPView view = item;
				ClientViewInfo viewInfo = GetViewInfo(view);
				if (viewInfo != null)
				{
					clientListInfo.Views.Add(viewInfo);
				}
			}
			return clientListInfo;
		}

		private ClientViewInfo GetViewInfo(SPView view)
		{
			ClientViewInfo clientViewInfo = null;
			if (SPTouchAppHelper.IsListViewSupportedByTouchApp(view))
			{
				clientViewInfo = new ClientViewInfo();
				clientViewInfo.ID = view.ID.ToString("B");
				clientViewInfo.Title = view.Title;
				clientViewInfo.RowLimit = view.RowLimit;
			}
			return clientViewInfo;
		}
	}

	private const string HostSettingsJavaScriptVariableName = "_TouchAppHostSettings";

	private static readonly Dictionary<TouchAppMode, IHostSettingsBuilder> HostSettingsBuilders = new Dictionary<TouchAppMode, IHostSettingsBuilder>
	{
		{
			(TouchAppMode)1,
			new OneDriveModeSettingsBuilder()
		},
		{
			(TouchAppMode)2,
			new SitesModeSettingsBuilder()
		},
		{
			(TouchAppMode)3,
			new DocLibsModeSettingsBuilder()
		},
		{
			(TouchAppMode)4,
			new TeamSiteModeSettingsBuilder()
		},
		{
			(TouchAppMode)6,
			new SharingModeSettingsBuilder()
		},
		{
			(TouchAppMode)5,
			new ListModeSettingsBuilder()
		}
	};

	protected Literal PageScriptBlock;

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!SPMobileUtility.IsMobileShellNavBarEnabled())
		{
			SPMobileUtility.RegisterV1AppBarFiles((Control)(object)this, ((Control)(object)this).Page);
		}
		TouchAppMode val = TouchAppModeResolver.ResolveMode(((Page)this).Request);
		EnsureMobileClientRequest(val);
		InitializePageContextInfoScript();
		InitializeSLAPIGlobalScriptVariables();
		WriteHostSettingsScriptBlock(val);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, "touchappstrings.js", true);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, "touchapp.js", false);
		CssRegistration.Register((Control)(object)this, "fabric.css");
		CssRegistration.Register((Control)(object)this, "touchapp.css");
	}

	private void EnsureMobileClientRequest(TouchAppMode touchAppMode)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		string text2 = string.Empty;
		if (SPRequestParameterUtility.IsNotNull(((Page)this).Request))
		{
			text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, SPTouchAppHelper.PageQueryParamKey);
			text2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, SPTouchAppHelper.PathQueryParamKey);
		}
		if (!SPTouchAppHelper.IsClientSupportedByTouchApp(((Control)(object)this).Context, SPContext.Current.Web) || !SPTouchAppHelper.IsTouchAppModeActive(touchAppMode, SPContext.Current.Web))
		{
			string desktopUrlFromTouchAppPage = SPTouchAppHelper.GetDesktopUrlFromTouchAppPage(SPContext.Current.Web, touchAppMode, text, text2);
			if (!string.IsNullOrEmpty(desktopUrlFromTouchAppPage))
			{
				ULS.SendTraceTag(3978768u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "Redirected a client away from TouchApp.aspx, TouchApp mode was '{0}', new URL is '{1}'", new object[2] { touchAppMode, desktopUrlFromTouchAppPage });
				SPUtility.Redirect(desktopUrlFromTouchAppPage, (SPRedirectFlags)0, ((Control)(object)this).Context);
			}
		}
		else
		{
			ULS.SendTraceTag(3978769u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "A supported mobile client navigated to TouchApp.aspx, mode was '{0}'", new object[1] { touchAppMode });
		}
	}

	private void InitializePageContextInfoScript()
	{
		ScriptLink.SharePointClientJs_Register(((Control)(object)this).Page);
		PageScriptBlock.Text += BuildScriptBlock(SPPageContextInfo.GetPageContextInfoJs(false, false, -1));
	}

	private void InitializeSLAPIGlobalScriptVariables()
	{
		string jsCode = "    \r\nvar g_wsaEnabled = " + (ScriptLink.BrowserCEIPEnabled(SPDiagnosticsService.Local) ? "true" : "false") + ";";
		string text = BuildScriptBlock(jsCode);
		PageScriptBlock.Text += text;
	}

	private void WriteHostSettingsScriptBlock(TouchAppMode mode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		TouchAppHostSettings obj = BuildHostSettings(mode);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string text = javaScriptSerializer.Serialize(obj);
		string jsCode = string.Format(CultureInfo.InvariantCulture, "var {0} = {1};", new object[2] { "_TouchAppHostSettings", text });
		string text2 = BuildScriptBlock(jsCode);
		PageScriptBlock.Text += text2;
	}

	private TouchAppHostSettings BuildHostSettings(TouchAppMode mode)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		TouchAppHostSettings touchAppHostSettings = new TouchAppHostSettings();
		touchAppHostSettings.Mode = ((object)mode).ToString();
		touchAppHostSettings.Title = string.Empty;
		touchAppHostSettings.SignoutUrl = SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "signout.aspx";
		touchAppHostSettings.TouchAppSpRequestGuid = ULS.CorrelationGetVisibleID().ToString();
		touchAppHostSettings.WebAbsoluteUrl = SPContext.Current.Web.Url;
		touchAppHostSettings.WebServerRelativeUrl = SPContext.Current.Web.ServerRelativeUrl;
		touchAppHostSettings.InitialRequestDigest = GetRequestDigest();
		touchAppHostSettings.RequestDigestUpdateInterval = GetRequestDigestUpdateInterval();
		touchAppHostSettings.CurrentUserLCID = CultureInfo.CurrentUICulture.LCID;
		touchAppHostSettings.LayoutsFolder = SPUtility.GetLayoutsFolder(SPContext.Current.Web);
		touchAppHostSettings.Flights = new Dictionary<string, object>();
		BuildFlightsInfo(touchAppHostSettings.Flights);
		if (HostSettingsBuilders.ContainsKey(mode))
		{
			touchAppHostSettings.ModeSettings = new Dictionary<string, object>();
			HostSettingsBuilders[mode].BuildHostSettings(touchAppHostSettings, ((Page)this).Request);
		}
		return touchAppHostSettings;
	}

	private void BuildFlightsInfo(Dictionary<string, object> flights)
	{
		flights.Add("VisualAlignment", VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppVisualAlignment));
	}

	private string BuildScriptBlock(string jsCode)
	{
		return string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">{0}</script>", new object[1] { jsCode });
	}

	private string GetRequestDigest()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPStringCallback val = new SPStringCallback();
		SPContext.Current.Web.Request.RenderFormDigest(SPContext.Current.Web.Url, (ISPDataCallback)(object)val);
		return val.StringResult;
	}

	private int GetRequestDigestUpdateInterval()
	{
		double num = SPContext.Current.Site.WebApplication.FormDigestSettings.Timeout.TotalMilliseconds;
		if (num > 2147483647.0)
		{
			num = 2147483647.0;
		}
		return Convert.ToInt32(num * 0.75);
	}
}
