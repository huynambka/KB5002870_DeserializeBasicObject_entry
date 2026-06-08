using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:ScriptWebPart")]
public abstract class ScriptWebPart : WebPart, IScriptControl
{
	public delegate void BeforeSerializeToClientEventHandler(object sender, BeforeSerializeToClientEventArgs e);

	public delegate void AfterSerializeToClientEventHandler(object sender, AfterSerializeToClientEventArgs e);

	private class SerializableCultureInfo
	{
		public string name;

		public NumberFormatInfo numberFormat;

		public DateTimeFormatInfo dateTimeFormat;

		public SerializableCultureInfo(CultureInfo cultureInfo)
		{
			name = cultureInfo.Name;
			numberFormat = cultureInfo.NumberFormat;
			dateTimeFormat = cultureInfo.DateTimeFormat;
		}
	}

	public class BeforeSerializeToClientEventArgs : EventArgs
	{
		private ScriptWebPart scriptWebPart;

		public ScriptWebPart ScriptWebPart => scriptWebPart;

		public BeforeSerializeToClientEventArgs(ScriptWebPart scriptWebPart)
		{
			this.scriptWebPart = scriptWebPart;
		}
	}

	public class AfterSerializeToClientEventArgs : EventArgs
	{
		private ScriptWebPart scriptWebPart;

		public ScriptWebPart ScriptWebPart => scriptWebPart;

		public AfterSerializeToClientEventArgs(ScriptWebPart scriptWebPart)
		{
			this.scriptWebPart = scriptWebPart;
		}
	}

	private const string CacheKey = "ScriptWebPart";

	private const string SiteCollectionPlaceHolder = "~sitecollection";

	private static readonly Guid SearchWebpartsFeatureId = new Guid("EAF6A128-0482-4F71-9A2F-B1C650680E77");

	private static readonly Guid SqlRTPerfKillSwitch = new Guid("{365C6C44-1A5F-4C2C-8BA2-39443D1E6CBD}");

	private JavaScriptSerializer scriptSerializer;

	private bool emitStyleReference = true;

	private string renderTemplateId = "";

	private Dictionary<string, object> states;

	private List<ControlMessage> messages;

	private bool showDataErrors;

	private string alternateErrorMessage;

	private ScriptManager scriptManager;

	private List<ServerIncludeScript> serverIncludeScripts;

	internal bool RenderOnServer;

	protected JavaScriptSerializer ScriptSerializer
	{
		get
		{
			if (scriptSerializer == null)
			{
				scriptSerializer = new JavaScriptSerializer();
			}
			return scriptSerializer;
		}
	}

	protected virtual string ClientControlType
	{
		get
		{
			ScriptDescriptorComponentTypeAttribute scriptDescriptorComponentTypeAttribute = TypeDescriptor.GetAttributes(this)[typeof(ScriptDescriptorComponentTypeAttribute)] as ScriptDescriptorComponentTypeAttribute;
			return scriptDescriptorComponentTypeAttribute.ComponentType;
		}
	}

	internal bool SkipUserPreferenceFetching { get; set; }

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EmitStyleReference
	{
		get
		{
			return emitStyleReference;
		}
		set
		{
			emitStyleReference = value;
		}
	}

	[ClientPropertyName("renderTemplateId")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string RenderTemplateId
	{
		get
		{
			return renderTemplateId;
		}
		set
		{
			value = RevertSiteCollectionToken(value);
			if (IsTemplateLocationValid(value))
			{
				renderTemplateId = value;
			}
		}
	}

	[ClientPropertyName("delayLoadTemplateScripts")]
	[ExtenderControlProperty]
	public virtual bool DelayLoadTemplateScripts => true;

	[ClientPropertyName("states")]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ExtenderControlProperty]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public Dictionary<string, object> States
	{
		get
		{
			if (states == null)
			{
				states = new Dictionary<string, object>();
			}
			return states;
		}
		set
		{
			states = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string StatesJson
	{
		get
		{
			return ScriptSerializer.Serialize(States);
		}
		set
		{
			States = ScriptDeserialize<Dictionary<string, object>>(value);
		}
	}

	[ClientPropertyName("messages")]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	public List<ControlMessage> Messages
	{
		get
		{
			if (messages == null)
			{
				messages = new List<ControlMessage>();
			}
			return messages;
		}
	}

	[ClientPropertyName("showDataErrors")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	public bool ShowDataErrors
	{
		get
		{
			return showDataErrors;
		}
		set
		{
			showDataErrors = value;
		}
	}

	[ClientPropertyName("alternateErrorMessage")]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	[Multilingual]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string AlternateErrorMessage
	{
		get
		{
			return alternateErrorMessage;
		}
		set
		{
			alternateErrorMessage = value;
		}
	}

	protected ScriptApplicationManager AppManager => ScriptApplicationManager.GetCurrent(((Control)(object)this).Page);

	protected bool IsPageInEditMode
	{
		get
		{
			if (((WebPart)this).WebPartManager != null)
			{
				return ((WebPart)this).WebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode;
			}
			return false;
		}
	}

	protected string CsrContainerId => ((Control)(object)this).ClientID + "_csr";

	private ScriptManager ScriptManager
	{
		get
		{
			if (scriptManager == null)
			{
				scriptManager = ScriptManager.GetCurrent(((Control)(object)this).Page);
			}
			return scriptManager;
		}
	}

	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public List<ServerIncludeScript> ServerIncludeScripts
	{
		get
		{
			return serverIncludeScripts;
		}
		set
		{
			if (value != null)
			{
				foreach (ServerIncludeScript item in value)
				{
					if (item != null)
					{
						string text = RevertSiteCollectionToken(item.path);
						if (!IsTemplateLocationValid(text))
						{
							text = string.Empty;
						}
						item.path = text;
					}
				}
			}
			serverIncludeScripts = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ServerIncludeScriptsJson
	{
		get
		{
			return ScriptSerializer.Serialize(ServerIncludeScripts);
		}
		set
		{
			ServerIncludeScripts = ScriptDeserialize<List<ServerIncludeScript>>(value);
		}
	}

	public event BeforeSerializeToClientEventHandler BeforeSerializeToClient;

	public event AfterSerializeToClientEventHandler AfterSerializeToClient;

	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return ((WebPart)this).LoadResource(strId);
	}

	protected override void OnInit(EventArgs e)
	{
		if (AppManager != null)
		{
			AppManager.RegisterScriptWebPart(this);
		}
		((WebPart)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ScriptWebPart.OnLoad", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			bool flag = SPKillSwitch.IsActivated(SqlRTPerfKillSwitch, "3/20/2017", "Process arguments in a pay for play model to reduce round trips");
			bool flag2 = flag && PublishingHttpModule.IsContextPageForOutputCache() && !SearchCommon.IsUserAnonymous;
			if (IsWebCrawler() || RenderOnServer || (((Control)(object)this).Page != null && ((Control)(object)this).Page.Request != null && ((Control)(object)this).Page.Request.QueryString["RenderOnServer"] != null && ((Control)(object)this).Page.Request.QueryString["RenderOnServer"] == "true" && ((flag && !flag2) || (!flag && (SearchCommon.IsUserAnonymous || !PublishingHttpModule.IsContextPageForOutputCache())))))
			{
				ULS.SendTraceTag(2409414u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ScriptWebPart with id of '{0}' is in server rendering mode.", ((Control)(object)this).ClientID);
				RenderOnServer = true;
			}
			if (!RenderOnServer)
			{
				RegisterFrameworkScript();
			}
			if (EmitStyleReference)
			{
				CssRegistration.Register("Themable/searchv15.css");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!RenderOnServer)
		{
			if (ScriptManager != null)
			{
				ScriptManager.RegisterScriptControl<ScriptWebPart>(this);
			}
			ScriptLink.EnableScriptGlobalization = true;
			RegisterTemplateScript(RenderTemplateId);
			if (ServerIncludeScripts != null)
			{
				foreach (ServerIncludeScript serverIncludeScript in ServerIncludeScripts)
				{
					serverIncludeScript?.Register(((Control)(object)this).Page);
				}
			}
		}
		((WebPart)this).OnPreRender(e);
		OnBeforeSerializeToClient(new BeforeSerializeToClientEventArgs(this));
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (!RenderOnServer)
		{
			if (ScriptManager != null)
			{
				ScriptManager.RegisterScriptDescriptors(this);
			}
			output.Write("<div componentid=\"{0}\" id=\"{0}\"></div>", CsrContainerId);
		}
		AddNoScriptWarningMessage(output);
		((WebPart)this).RenderWebPart(output);
	}

	public override string[] GetThemedImages()
	{
		return new string[2] { "searchresultui.png", "ecbarw.png" };
	}

	protected virtual bool IsTemplateLocationValid(string templateLink)
	{
		return true;
	}

	public virtual IEnumerable<ScriptReference> GetScriptReferences()
	{
		return null;
	}

	public virtual IEnumerable<ScriptDescriptor> GetScriptDescriptors()
	{
		ScriptBehaviorDescriptor scriptBehaviorDescriptor = new ScriptBehaviorDescriptor(ClientControlType, CsrContainerId);
		ScriptObjectBuilder.DescribeSimpleComponent(this, scriptBehaviorDescriptor);
		OnAfterSerializeToClient(new AfterSerializeToClientEventArgs(this));
		return new ScriptDescriptor[1] { scriptBehaviorDescriptor };
	}

	protected virtual void OnAfterSerializeToClient(AfterSerializeToClientEventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ScriptWebPart.OnAfterSerializeToClient");
		try
		{
			if (this.AfterSerializeToClient != null)
			{
				this.AfterSerializeToClient(this, e);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected virtual void OnBeforeSerializeToClient(BeforeSerializeToClientEventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ScriptWebPart.OnBeforeSerializeToClient");
		try
		{
			if (this.BeforeSerializeToClient != null)
			{
				this.BeforeSerializeToClient(this, e);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected virtual void AddNoScriptWarningMessage(HtmlTextWriter output)
	{
		string arg = SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.ScriptWebPart_ErrorMessage_NoJavascript));
		output.Write("<noscript><div id=\"{0}\">{1}</div></noscript>", ((Control)(object)this).ClientID + "_noscript", arg);
	}

	protected virtual void ShowMissingFeatureMessageIfNeeded()
	{
		if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.Features[SearchWebpartsFeatureId] == null)
		{
			ULS.SendTraceTag(1669318u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Search 'Web Parts and Support Files' feature '{0}' is no activated.", SearchWebpartsFeatureId);
			Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, null, WebPartPlatform.Current.GetLocResourceString(LocStringId.ScriptWebPart_ErrorMessage_SearchFeatureNotActivated), "", "", ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
		}
	}

	protected static IEnumerable<T> Union<T>(IEnumerable<IEnumerable<T>> all, IEqualityComparer<T> comparer)
	{
		IEnumerable<T> enumerable = Enumerable.Empty<T>();
		if (all != null)
		{
			foreach (IEnumerable<T> item in all)
			{
				if (item != null)
				{
					enumerable = ((comparer != null) ? enumerable.Union(item) : enumerable.Union(item, comparer));
				}
			}
		}
		return enumerable;
	}

	protected void LogWebPartEventForAllResultsQuery(string eventName, string stateName)
	{
		if (SPAlternateUrl.ContextUri != null && SPAlternateUrl.ContextUri.AbsolutePath.EndsWith("results.aspx", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(17892166u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "{0}::{1}:{2} for results.aspx at {3}", ((object)this).GetType().Name, eventName, stateName, DateTime.UtcNow.Ticks / 10000);
		}
	}

	protected virtual void RegisterTemplateScript(string path)
	{
		if (DelayLoadTemplateScripts || string.IsNullOrEmpty(path))
		{
			return;
		}
		string[] array = path.Split('?');
		if (array != null && array.Length > 0)
		{
			path = array[0];
		}
		if (!string.IsNullOrEmpty(path) && path.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
		{
			string text = null;
			if (path.StartsWith("~", StringComparison.OrdinalIgnoreCase) && SPContext.Current != null && SPContext.Current.Web != null)
			{
				text = SPContext.Current.Web.SiteClientTag.ToString(CultureInfo.InvariantCulture);
			}
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, path, false, (string)null, text);
		}
	}

	internal string RevertSiteCollectionToken(string path)
	{
		if (!string.IsNullOrEmpty(path) && SPUrlUtility.IsUrlRelative(path) && SPContext.Current != null && SPContext.Current.Site != null && path.StartsWith(SPContext.Current.Site.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
		{
			path = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
			{
				"~sitecollection",
				SPContext.Current.Site.ServerRelativeUrl.Equals("/", StringComparison.OrdinalIgnoreCase) ? "/" : string.Empty,
				path.Remove(0, SPContext.Current.Site.ServerRelativeUrl.Length)
			});
		}
		return path;
	}

	internal void UpdateWebPartProperty()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			return;
		}
		Guid siteId = SPContext.Current.Site.ID;
		Guid webId = SPContext.Current.Web.ID;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			SPSite val = new SPSite(siteId);
			try
			{
				SPWeb val2 = val.OpenWeb(webId);
				try
				{
					if (val2 != null)
					{
						val2.AllowUnsafeUpdates = true;
						if (((WebPart)this).WebPartManager != null)
						{
							((SPWebPartManager)((WebPart)this).WebPartManager).SaveChanges(((WebPart)this).StorageKey);
						}
						val2.Update();
					}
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
		});
	}

	protected virtual void RegisterFrameworkScript()
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.ClientControls.js", false);
	}

	private bool IsWebCrawler()
	{
		if (((Control)(object)this).Page != null && ((Control)(object)this).Page.Request != null)
		{
			return ((Control)(object)this).Page.Request.Browser.Crawler;
		}
		return false;
	}

	protected T ScriptDeserialize<T>(string propertyJson)
	{
		try
		{
			return ScriptSerializer.Deserialize<T>(propertyJson);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1417988u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Deserializing JSON string {0} failed: {1}", propertyJson, ex.GetType());
			Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
			throw ex;
		}
	}

	protected bool IsSharePointCrawler()
	{
		if (!((Control)this).DesignMode && ((Control)(object)this).Page != null && ((Control)(object)this).Page.Request != null)
		{
			return SPUtility.IsSearchRequest(((Control)(object)this).Page.Request);
		}
		return false;
	}

	internal static bool IsFlightEnabled(SPContext ctx, ExpFeatureId flight)
	{
		bool flag = false;
		string text = flight.ToString("g");
		string text2 = HttpContext.Current.Request.QueryString[text];
		try
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(37267484u), ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "IsFlightEnabled - Using FlightOverride {0} = {1}", text, text2);
				flag = Convert.ToBoolean(text2);
			}
			else
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(ctx, flight);
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(37267485u), ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "IsFlightEnabled {0} = {1}", text, flag);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(37267486u), ULSCat.msoulscat_SEARCH_Query, ex, "Unexpected Failure during IsFlightEnabled: flightname:{0} flightOverrideValue:{1} flightValue:{2}", text, text2, flag);
			flag = false;
		}
		return flag;
	}
}
