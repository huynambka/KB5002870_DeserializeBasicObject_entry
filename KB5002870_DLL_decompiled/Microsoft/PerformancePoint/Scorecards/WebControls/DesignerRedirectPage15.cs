using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.Extensions;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.PerformancePoint.Scorecards.Store;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class DesignerRedirectPage15 : LayoutsPageBase
{
	private const string InPopUpParameterName = "InPopUp";

	private const string SourceParameterName = "Source";

	private const string NewContentParametersParameterName = "NewContentParameters";

	private const string ContentTypeIdParameterName = "ContentTypeId";

	private const string RootFolderParameterName = "RootFolder";

	private const string DataSourceContentType = "DataSource";

	private const string KPIContentType = "Kpi";

	private const string ScorecardContentType = "Scorecard";

	private const string IndicatorContentType = "Indicator";

	private const string ReportViewContentType = "ReportView";

	private const string FilterContentType = "Filter";

	private const string DataSourceContentTypeId = "0x0101004C06BE72B56941358D9BD0B31603EC4D";

	private const string KPIContentTypeId = "0x01002DDC53CB1D5F4520BE0568558051291F01";

	private const string ScorecardTypeId = "0x01002DDC53CB1D5F4520BE0568558051291F02";

	private const string IndicatorTypeId = "0x01002DDC53CB1D5F4520BE0568558051291F03";

	private const string ReportTypeId = "0x01002DDC53CB1D5F4520BE0568558051291F04";

	private const string FilterTypeId = "0x01002DDC53CB1D5F4520BE0568558051291F05";

	private const string DashboardTypeId = "0x01002DDC53CB1D5F4520BE0568558051291F06";

	private const string DataSourceExtension = ".ppsdc";

	private static readonly string SubTypeIdParameterName = "SubTypeId";

	private static readonly string ActionParameterName = "Operation";

	private static readonly string SiteCollectionParameterName = "SiteCollection";

	private static readonly string TypeParameterName = "ItemType";

	private static readonly string ListLocationParameterName = "ListLocation";

	private static readonly string ItemLocationParameterName = "ItemLocation";

	private static readonly string SiteLocationParameterName = "SiteLocation";

	private static readonly string DashboardContentType = ClickOnceLaunchValues.DashboardType;

	private static readonly string ActionOpen = "OpenWebsite";

	private static readonly string ActionEdit = "OpenItem";

	private static readonly string ActionNew = "CreateItem";

	private IBIMonitoringServiceApplicationProxy proxy;

	private IBIMonitoringStore store;

	public IBIMonitoringServiceApplicationProxy Proxy
	{
		get
		{
			if (proxy == null)
			{
				proxy = (IBIMonitoringServiceApplicationProxy)(object)BIMonitoringServiceApplicationProxy.Default;
			}
			return proxy;
		}
		set
		{
			proxy = value;
		}
	}

	public IBIMonitoringStore Store
	{
		get
		{
			if (store == null)
			{
				store = (IBIMonitoringStore)(object)SPDataStore.GlobalDataStore;
			}
			return store;
		}
		set
		{
			store = value;
		}
	}

	public string ItemType { get; set; }

	public string SubType { get; set; }

	public string Action { get; set; }

	public string SiteCollection { get; set; }

	public string ListLocation { get; set; }

	public string ItemLocation { get; set; }

	public string SiteLocation { get; set; }

	public string LoadingMessage { get; set; }

	public string LoadingTitle { get; set; }

	public string RedirectString { get; set; }

	public string LoadingImageUrl { get; set; }

	public bool InPopUp { get; set; }

	private RepositoryLocation ItemRepositoryLocation { get; set; }

	public DesignerRedirectPage15()
	{
		ServerUtils.SetThreadCultures();
	}

	public void ReadParameters(NameValueCollection parms)
	{
		if (parms != null && parms.Count > 0)
		{
			parms = GetCustomParameters(parms);
			InPopUp = GetInPopUp(parms);
			Action = GetAction(parms);
			if (string.IsNullOrEmpty(Action))
			{
				Action = ActionOpen;
			}
			SiteCollection = GetParameterAsString(parms, SiteCollectionParameterName, GetCurrentSiteUrl());
			SiteLocation = GetSiteLocation(parms);
			ItemLocation = GetItemLocation(parms);
			ItemType = GetItemType(parms);
			ListLocation = GetListLocation(parms);
			ItemRepositoryLocation = GetItemRepositoryLocation(parms);
			SubType = GetSubType(parms);
		}
		else
		{
			Action = ActionOpen;
			SiteCollection = GetCurrentSiteUrl();
			SiteLocation = GetSiteLocation(null);
		}
	}

	private bool GetInPopUp(NameValueCollection paramCollection)
	{
		bool flag = GetParameterAsBoolean(paramCollection, "InPopUp", defaultValue: false);
		if (!flag)
		{
			string parameterAsString = GetParameterAsString(paramCollection, "IsEmail", null);
			if (parameterAsString != null)
			{
				flag = true;
			}
			string parameterAsString2 = GetParameterAsString(paramCollection, "IsDlg", null);
			if (parameterAsString2 != null)
			{
				flag = true;
			}
		}
		string parameterAsString3 = GetParameterAsString(paramCollection, "source", null);
		if (parameterAsString3 != null)
		{
			flag = false;
		}
		return flag;
	}

	private static string GetCurrentSiteUrl()
	{
		if (SPContext.Current != null && SPContext.Current.Site != null)
		{
			return SPContext.Current.Site.Url;
		}
		return string.Empty;
	}

	private static NameValueCollection GetCustomParameters(NameValueCollection paramCollection)
	{
		NameValueCollection nameValueCollection = paramCollection;
		string[] values = nameValueCollection.GetValues("NewContentParameters");
		if (values != null && values.Length > 0)
		{
			nameValueCollection = HttpUtility.ParseQueryString(values[0]);
		}
		return nameValueCollection;
	}

	private string GetItemLocation(NameValueCollection paramCollection)
	{
		string text = GetParameterAsString(paramCollection, ItemLocationParameterName, null);
		if (string.IsNullOrEmpty(text))
		{
			string parameterAsString = GetParameterAsString(paramCollection, "ItemLocationPartial", null);
			if (!string.IsNullOrEmpty(parameterAsString))
			{
				string text2 = "";
				if (SPContext.Current != null && SPContext.Current.Site != null)
				{
					text2 = SPContext.Current.Site.ServerRelativeUrl;
				}
				text = Helper.CombineUrls(text2, SiteLocation);
				text = Helper.CombineUrls(text, parameterAsString);
			}
		}
		return text;
	}

	private string GetItemType(NameValueCollection paramCollection)
	{
		string text = GetParameterAsString(paramCollection, TypeParameterName, null);
		if (string.IsNullOrEmpty(text))
		{
			string parameterAsString = GetParameterAsString(paramCollection, "ContentTypeId", null);
			if (!string.IsNullOrEmpty(parameterAsString))
			{
				if (parameterAsString.IndexOf("0x0101004C06BE72B56941358D9BD0B31603EC4D", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = "DataSource";
				}
				else if (parameterAsString.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F01", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = "Kpi";
				}
				else if (parameterAsString.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F02", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = "Scorecard";
				}
				else if (parameterAsString.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F03", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = "Indicator";
				}
				else if (parameterAsString.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F04", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = "ReportView";
				}
				else if (parameterAsString.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F05", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = "Filter";
				}
				else if (parameterAsString.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F06", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = DashboardContentType;
				}
			}
			else if (!string.IsNullOrEmpty(ItemLocation) && ItemLocation.EndsWith(".ppsdc", StringComparison.OrdinalIgnoreCase))
			{
				text = "DataSource";
			}
		}
		return text;
	}

	private static bool IsDocLibItem(string contentTypeId)
	{
		if (contentTypeId.IndexOf("0x0101004C06BE72B56941358D9BD0B31603EC4D", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	private static bool IsListItem(string contentTypeId)
	{
		if (contentTypeId.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F02", StringComparison.OrdinalIgnoreCase) >= 0 || contentTypeId.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F03", StringComparison.OrdinalIgnoreCase) >= 0 || contentTypeId.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F04", StringComparison.OrdinalIgnoreCase) >= 0 || contentTypeId.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F05", StringComparison.OrdinalIgnoreCase) >= 0 || contentTypeId.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F06", StringComparison.OrdinalIgnoreCase) >= 0 || contentTypeId.IndexOf("0x01002DDC53CB1D5F4520BE0568558051291F01", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return false;
	}

	private string GetAction(NameValueCollection paramCollection)
	{
		string text = GetParameterAsString(paramCollection, ActionParameterName, null);
		if (string.IsNullOrEmpty(text))
		{
			string parameterAsString = GetParameterAsString(paramCollection, "ContentTypeId", null);
			if (!string.IsNullOrEmpty(parameterAsString) && (IsDocLibItem(parameterAsString) || IsListItem(parameterAsString)))
			{
				text = "CreateItem";
			}
		}
		return text;
	}

	private string GetListLocation(NameValueCollection paramCollection)
	{
		string text = GetParameterAsString(paramCollection, ListLocationParameterName, null);
		if (string.IsNullOrEmpty(text))
		{
			text = GetParameterAsString(paramCollection, "RootFolder", "");
			if (string.IsNullOrEmpty(text) && SPContext.Current != null && SPContext.Current.List != null)
			{
				string defaultViewUrl = SPContext.Current.List.DefaultViewUrl;
				if (defaultViewUrl != null)
				{
					text = defaultViewUrl.Substring(0, defaultViewUrl.LastIndexOf("/", StringComparison.OrdinalIgnoreCase));
				}
			}
		}
		return text;
	}

	private string GetSiteLocation(NameValueCollection paramCollection)
	{
		string text = null;
		if (paramCollection != null)
		{
			text = GetParameterAsString(paramCollection, SiteLocationParameterName, text);
		}
		if (text == null && SPContext.Current != null && SPContext.Current.Web != null)
		{
			if (string.IsNullOrEmpty(SPContext.Current.Web.Url))
			{
				text = SPContext.Current.Web.Name;
			}
			else
			{
				text = SPContext.Current.Web.Url;
				text = text.Replace(SiteCollection, "");
			}
		}
		return text;
	}

	private string GetSubType(NameValueCollection parms)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		string text = GetParameterAsString(parms, SubTypeIdParameterName, null);
		CustomFCOType resolvedType = GetResolvedType(ItemType);
		if (string.IsNullOrEmpty(text) && (int)resolvedType != 0 && ItemRepositoryLocation != null && !ItemRepositoryLocation.IsEmpty() && string.Equals(Action, ActionEdit, StringComparison.OrdinalIgnoreCase))
		{
			ICustomizableFCO val = null;
			if ((int)resolvedType == 2)
			{
				val = (ICustomizableFCO)(object)Store.GetFilter(ItemRepositoryLocation);
			}
			else if ((int)resolvedType == 1)
			{
				val = GetDataSource();
			}
			else if ((int)resolvedType == 4)
			{
				val = (ICustomizableFCO)(object)Store.GetReportView(ItemRepositoryLocation);
			}
			if (val == null)
			{
				throw new ArgumentException(InternalHelper.GetString("RedirectPage_FCONotFound"));
			}
			text = val.SubTypeId;
		}
		return text;
	}

	private ICustomizableFCO GetDataSource()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		ICustomizableFCO result = null;
		if (!RepositoryLocation.IsNullOrEmpty(ItemRepositoryLocation))
		{
			FirstClassElementCollection listItems = Proxy.GetListItems(ItemRepositoryLocation.GetListUrl());
			foreach (FirstClassElement item in (Collection<FirstClassElement>)(object)listItems)
			{
				if ((int)item.ContentType != 512)
				{
					continue;
				}
				string text = ((object)item.Location).ToString();
				if (text.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) > 0)
				{
					string text2 = text.Substring(0, text.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1) + ((Element)item).Name.Text + ".ppsdc";
					if (text2.Equals(((object)ItemRepositoryLocation).ToString()))
					{
						result = (ICustomizableFCO)(object)((item is DataSource) ? item : null);
						break;
					}
				}
			}
		}
		return result;
	}

	private RepositoryLocation GetItemRepositoryLocation(NameValueCollection parms)
	{
		if (!string.IsNullOrEmpty(ItemLocation))
		{
			return RepositoryLocation.CreateFromUriString(ItemLocation);
		}
		return RepositoryLocation.Empty();
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ReadParameters(((Page)this).Request.QueryString);
		RedirectString = GetRedirectUrl();
		LoadingImageUrl = ServerUrl.LoadingImagePath;
		if (!DesignerCompatibility.PlatformSupportsDesigner(((Page)this).Request))
		{
			SPUtility.TransferToErrorPage(WebControlsResources.GetString("DesignerUnsupported"));
			return;
		}
		if ((IsCustomFCO() || !InPopUp) && !SPUtility.Redirect(RedirectString, (SPRedirectFlags)0, ((Control)(object)this).Context))
		{
			throw new ArgumentException(InternalHelper.GetString("RedirectPage_EditorUrlNotAllowed"));
		}
		InternalHelper.AddScript(((Control)(object)this).Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.ScriptResources.js", typeof(ScriptDependency).Assembly.FullName);
		PlaceholderHider.HideSuperfluousPlaceholders(((Page)this).Master.Controls, new List<string> { "PlaceHolderPageTitle", "PlaceHolderMain" });
	}

	private bool IsCustomFCO()
	{
		if (!string.IsNullOrEmpty(SubType))
		{
			return !IsNativeFCO();
		}
		return false;
	}

	public string GetRedirectUrl()
	{
		if (string.IsNullOrEmpty(SubType) || IsNativeFCO())
		{
			return GetDashBoardDesignerRedirectString();
		}
		return GetCustomDesignerRedirectString();
	}

	private string GetCustomDesignerRedirectString()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CustomFCOType resolvedType = GetResolvedType(ItemType);
			CustomFCODefinitionCollection registeredCustomFCOs = Proxy.GetRegisteredCustomFCOs(resolvedType);
			CustomFCODefinition val = LookUpCustomFCO(registeredCustomFCOs);
			if (val != null)
			{
				if (!string.IsNullOrEmpty(val.EditorUri))
				{
					return GetCustomDesignerRedirectString(val);
				}
				throw new ArgumentException(InternalHelper.GetString("RedirectPage_EditorNotFound"));
			}
			throw new ArgumentException(InternalHelper.GetString("RedirectPage_SubTypeNotFound"));
		}
		catch
		{
			throw;
		}
	}

	private CustomFCODefinition LookUpCustomFCO(CustomFCODefinitionCollection fcoCol)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (CustomFCODefinition item in (CollectionBase)(object)fcoCol)
		{
			CustomFCODefinition val = item;
			if (string.Equals(val.SubType, SubType, StringComparison.OrdinalIgnoreCase))
			{
				return val;
			}
		}
		return null;
	}

	private string ValidateEditorUri(string editorUriString)
	{
		if (string.IsNullOrEmpty(editorUriString))
		{
			return string.Empty;
		}
		Uri uri = new Uri(editorUriString, UriKind.RelativeOrAbsolute);
		if (!uri.IsAbsoluteUri)
		{
			return Helper.CombineUrls(GetCurrentSiteUrl(), editorUriString);
		}
		return uri.OriginalString;
	}

	private string GetCustomDesignerRedirectString(CustomFCODefinition fcoDefinition)
	{
		string designerUrl = ValidateEditorUri(fcoDefinition.EditorUri);
		return GetRedirectUrl(designerUrl, GetDesignerQueryString());
	}

	private string ResolveDirectoryLCID()
	{
		string result = "1033";
		LoadingMessage = "Loading Dashboard Designer...";
		LoadingTitle = "Dashboard Designer";
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		string text = "ppsma.Client." + currentUICulture;
		string value = string.Format(CultureInfo.InvariantCulture, "$Resources:{0},{1}", new object[2] { text, "Dashboard_Designer_Loading_Message" });
		string text2;
		try
		{
			text2 = ServerGlobalResources.GetString(text, "Dashboard_Designer_Loading_Message");
			if (text2.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				text2 = null;
			}
		}
		catch (Exception)
		{
			text2 = null;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			result = currentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
			LoadingMessage = text2.Replace("'", "\\'");
		}
		string text3;
		try
		{
			text3 = ServerGlobalResources.GetString(text, "Dashboard_Designer_Loading_Title");
			if (text3.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				text3 = null;
			}
		}
		catch (Exception)
		{
			text3 = null;
		}
		if (!string.IsNullOrEmpty(text3))
		{
			LoadingTitle = text3.Replace("'", "\\'");
		}
		return result;
	}

	private string GetDashBoardDesignerRedirectString()
	{
		return GetRedirectUrl(string.Format(CultureInfo.InvariantCulture, "/" + SPUtility.ContextLayoutsFolder + "/ppsma/{0}/designer.application", new object[1] { ResolveDirectoryLCID() }), GetDesignerQueryString());
	}

	private string GetRedirectUrl(string designerUrl, string queryString)
	{
		string text = "?";
		if (designerUrl.Contains("?"))
		{
			text = "&";
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { designerUrl, text, queryString });
	}

	private string GetDesignerQueryString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (Action.Equals(ActionOpen))
		{
			stringBuilder.AppendFormat("{0}={1}", "Operation", Action);
			stringBuilder.AppendFormat("&{0}={1}", "SiteCollection", SPHttpUtility.UrlPathEncode(SiteCollection, false, true));
			stringBuilder.AppendFormat("&{0}={1}", "SiteLocation", SPHttpUtility.UrlKeyValueEncode(SiteLocation));
		}
		else if (Action.Equals(ActionEdit))
		{
			stringBuilder.AppendFormat("{0}={1}", "Operation", Action);
			stringBuilder.AppendFormat("&{0}={1}", "SiteCollection", SPHttpUtility.UrlPathEncode(SiteCollection, false, true));
			stringBuilder.AppendFormat("&{0}={1}", "SiteLocation", SPHttpUtility.UrlKeyValueEncode(SiteLocation));
			stringBuilder.AppendFormat("&{0}={1}", "ItemLocation", SPHttpUtility.UrlPathEncode(ItemLocation, false, true));
		}
		else if (Action.Equals(ActionNew))
		{
			stringBuilder.AppendFormat("{0}={1}", "Operation", Action);
			stringBuilder.AppendFormat("&{0}={1}", "SiteCollection", SPHttpUtility.UrlPathEncode(SiteCollection, false, true));
			stringBuilder.AppendFormat("&{0}={1}", "SiteLocation", SPHttpUtility.UrlKeyValueEncode(SiteLocation));
			stringBuilder.AppendFormat("&{0}={1}", "ListLocation", SPHttpUtility.UrlKeyValueEncode(ListLocation));
			stringBuilder.AppendFormat("&{0}={1}", "ItemType", SPHttpUtility.UrlKeyValueEncode(ItemType));
		}
		return stringBuilder.ToString();
	}

	private string GetParameterAsString(NameValueCollection parameters, string name, string defaultValue)
	{
		string[] values = parameters.GetValues(name);
		if (values != null && values.Length > 0)
		{
			return values[0];
		}
		return defaultValue;
	}

	private bool GetParameterAsBoolean(NameValueCollection parameters, string name, bool defaultValue)
	{
		string[] values = parameters.GetValues(name);
		if (values != null && values.Length > 0)
		{
			return values[0].Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		return defaultValue;
	}

	private CustomFCOType GetResolvedType(string contentType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CustomFCOType result = (CustomFCOType)0;
		if (!string.IsNullOrEmpty(contentType))
		{
			if (string.Equals(contentType, "DataSource", StringComparison.OrdinalIgnoreCase))
			{
				result = (CustomFCOType)1;
			}
			else if (string.Equals(contentType, "Filter", StringComparison.OrdinalIgnoreCase))
			{
				result = (CustomFCOType)2;
			}
			else if (string.Equals(contentType, "ReportView", StringComparison.OrdinalIgnoreCase))
			{
				result = (CustomFCOType)4;
			}
		}
		return result;
	}

	private bool IsNativeFCO()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		CustomFCOType resolvedType = GetResolvedType(ItemType);
		if ((int)resolvedType != 0 && ((int)resolvedType != 2 || !Filter.IsNativeFCO(SubType)) && ((int)resolvedType != 1 || !DataSource.IsNativeFCO(SubType)))
		{
			if ((int)resolvedType == 4)
			{
				return ReportView.IsNativeFCO(SubType);
			}
			return false;
		}
		return true;
	}
}
