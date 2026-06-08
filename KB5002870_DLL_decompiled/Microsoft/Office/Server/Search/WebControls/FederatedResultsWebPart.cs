using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[Designer(typeof(SPControlDesigner))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:FederatedResultsWebPart")]
public class FederatedResultsWebPart : SearchResultsBaseWebPart, IDesignerEventAccessor
{
	private const string SummaryIDPrefix = "Summary_";

	private const string SummaryDivPrefix = "Summary_Div_";

	private string _Location;

	private bool _LoadAsync = true;

	private bool _ShowLoadingImage = true;

	private string _LoadingImageUrl = "/_layouts/images/gears_an.gif";

	private string _LoadingImageToolTip = StringResourceManager.GetString(LocStringId.SummaryResults_LoadingSummaryResults_Link);

	private bool _IsCallback;

	private string _WebpartEncompassingDivId = string.Empty;

	private string _WebpartQualifierId = string.Empty;

	internal QueryManager _Qdra;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Location
	{
		get
		{
			return _Location;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_Location = string.Empty;
			}
			else
			{
				_Location = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool LoadAsynchronously
	{
		get
		{
			return _LoadAsync;
		}
		set
		{
			_LoadAsync = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowLoadingImage
	{
		get
		{
			return _ShowLoadingImage;
		}
		set
		{
			_ShowLoadingImage = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string LoadingImageUrl
	{
		get
		{
			return _LoadingImageUrl;
		}
		set
		{
			_LoadingImageUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string LoadingImageToolTip
	{
		get
		{
			return _LoadingImageToolTip;
		}
		set
		{
			_LoadingImageToolTip = value;
		}
	}

	protected override ToolPart ToolPart => (ToolPart)(object)new SummaryResultsToolPart();

	protected bool ShouldGetResults
	{
		get
		{
			if (!base.IsLocationTriggered)
			{
				return false;
			}
			if (!LoadAsynchronously || (LoadAsynchronously && _IsCallback))
			{
				return true;
			}
			return false;
		}
	}

	public FederatedResultsWebPart()
	{
		base.CharactersInUrl = 25;
		base.ResultsPerPage = 3;
		base.ShowMoreLink = true;
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		try
		{
			EnsureWebpartReady();
			if (!ShouldGetResults)
			{
				return null;
			}
			FederatedResultsDatasource federatedResultsDatasource = ((DataFormWebPart)this).DataSource as FederatedResultsDatasource;
			XPathNavigator xPathNavigator = federatedResultsDatasource.GetView().GetXPathNavigator(null);
			if (xPathNavigator != null)
			{
				RecordDataXmlAsInfo(xPathNavigator);
			}
			base.ShouldRender = true;
			return xPathNavigator;
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
		return null;
	}

	protected override void CreateDataSource()
	{
		((DataFormWebPart)this).DataSource = new FederatedResultsDatasource(this);
	}

	protected override void ConfigureDataSourceProperties()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		base.ConfigureDataSourceProperties();
		if (!(((DataFormWebPart)this).DataSource is FederatedResultsDatasource federatedResultsDatasource))
		{
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		federatedResultsDatasource.Location = Location;
	}

	protected override void SetVisualization()
	{
		if (!base.UseLocationVisualization)
		{
			return;
		}
		if (SearchContext.Current == null)
		{
			ULS.SendTraceTag(1684944238u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsWebPart: SearchContext.Current is null. Not setting visualisation");
		}
		else
		{
			if (string.IsNullOrEmpty(Location))
			{
				return;
			}
			LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
			LocationConfiguration configuration = null;
			locationConfigurations.TryGetLocationConfigurationByInternalName(Location, out configuration);
			if (configuration == null)
			{
				ULS.SendTraceTag(1684944239u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsWebPart: Couldnt find location with internal name {0}", Location);
				return;
			}
			try
			{
				configuration?.ThrowIfRestrictedAccess();
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1684944240u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsWebPart: Site restriction exists on location with internal name {0}", Location);
				return;
			}
			if (configuration.SummaryVisualization == null)
			{
				ULS.SendTraceTag(1684944241u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FederatedResultsWebPart: Couldnt find summary visualisation for location: {0}", Location);
				return;
			}
			if (!string.Equals(((DataFormWebPart)this).Xsl, configuration.SummaryVisualization.Xsl, StringComparison.Ordinal))
			{
				((DataFormWebPart)this).Xsl = configuration.SummaryVisualization.Xsl;
			}
			base.PropertiesToRetrieve = configuration.SummaryVisualization.Properties;
			((DataFormWebPart)this).SampleData = configuration.SummaryVisualization.SampleData;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		_IsInDesigner = true;
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnInit";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				_Qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page).QueryManager;
				base.OnInit(e);
			}
			catch (SrhdcException ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
				if (ex.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "FederatedResults::OnInit", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnLoad";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			_WebpartEncompassingDivId = "Summary_Div_" + base.WebpartId;
			_WebpartQualifierId = "Summary_" + base.WebpartId;
			base.OnLoad(e);
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " CreateChildControls";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			base.CreateChildControls();
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "FederatedResults::CreateChildControls", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetCallbackResult()
	{
		string text = ((DataFormWebPart)this).GetCallbackResult();
		if (string.IsNullOrEmpty(text))
		{
			text = InvokeCallbackEvent(((DataFormWebPart)this).eventArgument);
		}
		return text;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnPreRender";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				EnsureWebpartReady();
				if (!base.IsLocationTriggered)
				{
					return;
				}
				if (LoadAsynchronously)
				{
					base.IsWireSRBLinksSuppressed = true;
					if (base.IsQueryLoggingEnabled)
					{
						SetQueryInfoValues();
					}
					if (!_IsCallback)
					{
						((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), _WebpartQualifierId + "_SummaryClientCallBack", GetScriptForCallBack(), addScriptTags: true);
						((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), "OnError", GetScriptForOnError(), addScriptTags: true);
					}
				}
				if (LoadAsynchronously && _IsCallback)
				{
					base.IsQueryLoggingInitSuppressed = true;
				}
				base.OnPreRender(e);
			}
			catch (SrhdcException ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
				if (ex.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "FederatedResults::OnPreRender", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " RenderWebPart";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				EnsureWebpartReady();
				if (!base.ShouldRender)
				{
					return;
				}
				if (LoadAsynchronously && !_IsCallback)
				{
					LiteralControl literalControl = new LiteralControl("<div id=\"" + _WebpartEncompassingDivId + "\" aria-live=\"polite\" style=\"padding-top:5px;\">");
					literalControl.RenderControl(output);
					if (ShowLoadingImage)
					{
						string text2 = "<center><img src='" + SPHttpUtility.HtmlUrlAttributeEncode(LoadingImageUrl) + "' alt='" + HttpEncodingUtility.HtmlAttributeEncode(LoadingImageToolTip) + "' style='border-width:0px; height: 15px; width: 15px;' /></center>";
						LiteralControl literalControl2 = new LiteralControl(text2);
						literalControl2.RenderControl(output);
					}
					LiteralControl literalControl3 = new LiteralControl("</div>");
					literalControl3.RenderControl(output);
				}
				else
				{
					base.RenderWebPart(output);
				}
			}
			catch (SrhdcException ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
				if (ex.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			}
			if (_Qdra != null)
			{
				_Qdra.TraceLog.Report((WebPart)(object)this, "FederatedResults::Render", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void SetQueryInfoValues()
	{
		base.SetQueryInfoValues();
		if (!(((DataFormWebPart)this).DataSource is FederatedResultsDatasource federatedResultsDatasource))
		{
			ULS.SendTraceTag(1684944242u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Data source is null. Setting ShouldLogQuery to false");
			base.ShouldLogQuery = false;
			return;
		}
		if (string.IsNullOrEmpty(federatedResultsDatasource.Location))
		{
			ULS.SendTraceTag(1684944243u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Location is null or empty. Setting ShouldLogQuery to false");
			base.ShouldLogQuery = false;
		}
		base.QueryInfo.Location = federatedResultsDatasource.Location;
	}

	protected string InvokeCallbackEvent(string eventArgument)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		_IsCallback = true;
		SearchStatsControl searchStatsControl = new SearchStatsControl(_Qdra, DateTime.Now);
		searchStatsControl.RenderInUI = false;
		((Control)(object)this).EnsureChildControls();
		((Control)(object)this).Page.Controls.AddAt(((Control)(object)this).Page.Controls.Count, searchStatsControl);
		((Control)(object)this).OnPreRender((EventArgs)null);
		((Control)(object)this).RenderControl(writer);
		string text = string.Empty;
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		if (base.QueryInfo != null)
		{
			stringBuilder = base.QueryInfo.GetEncodedQueryInfoSoapEnvelop(((Control)(object)this).Page);
			text = "<input type=\"hidden\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(QueryInfo.QueryLoggingEnvHiddenFieldNameUpdated(base.WebpartId)) + "\" value=\"" + HttpEncodingUtility.HtmlAttributeEncode(stringBuilder.ToString()) + "\" />";
		}
		searchStatsControl.LogTimingsToETW();
		return stringWriter.ToString() + text;
	}

	private string GetScriptForCallBack()
	{
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "arg", _WebpartQualifierId + "_SummaryClientCallBack", "context", "OnError", useAsync: true);
		string value = _WebpartQualifierId + "_PrepareForQueryLogging";
		StringBuilder stringBuilder = new StringBuilder();
		string text = "IsPost=TRUE";
		stringBuilder.Append("var aspnetForm = document.forms[0];");
		stringBuilder.Append("var formAction = (aspnetForm == null)? null : aspnetForm.action;");
		stringBuilder.Append("if (formAction != null && formAction.indexOf('?') > -1 && formAction.indexOf('" + text + "') == -1) {");
		stringBuilder.Append("aspnetForm.action += '&" + text + "'");
		stringBuilder.Append("}");
		stringBuilder.Append("function ");
		stringBuilder.Append(_WebpartQualifierId);
		stringBuilder.Append("_pageReady()\r\n                        {\r\n                             var arg=''; \r\n                             var context='';\r\n                             if(document.getElementById('");
		stringBuilder.Append(_WebpartEncompassingDivId);
		stringBuilder.Append("') != null)\r\n                             {\r\n                                 ");
		stringBuilder.Append(callbackEventReference);
		stringBuilder.Append(";\r\n                             }\r\n                        }\r\n                        function ");
		stringBuilder.Append(_WebpartQualifierId);
		stringBuilder.Append("_SummaryClientCallBack(htmlToRender, context) \r\n                        {\r\n                            var displayDiv = document.getElementById('");
		stringBuilder.Append(_WebpartEncompassingDivId);
		stringBuilder.Append("');\r\n                            if(displayDiv != null)\r\n                            {\r\n                                displayDiv.innerHTML=htmlToRender;\r\n                            }\r\n                            if (typeof(");
		stringBuilder.Append(value);
		stringBuilder.Append(") != 'undefined')\r\n                           {\r\n                               ");
		stringBuilder.Append(value);
		stringBuilder.Append("();\r\n                           }\r\n                        }\r\n                        ");
		if (base.QueryInfo != null)
		{
			stringBuilder.Append("\r\n                        function ");
			stringBuilder.Append(value);
			stringBuilder.Append("()\r\n                        {\r\n                            var envId = '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(QueryInfo.QueryLoggingEnvHiddenFieldName(base.WebpartId)));
			stringBuilder.Append("';\r\n                            var updatedQLogEnv = document.getElementById('");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(QueryInfo.QueryLoggingEnvHiddenFieldNameUpdated(base.WebpartId)));
			stringBuilder.Append("');\r\n                            if (updatedQLogEnv && updatedQLogEnv.value)\r\n                            {\r\n                                envId = '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(QueryInfo.QueryLoggingEnvHiddenFieldNameUpdated(base.WebpartId)));
			stringBuilder.Append("';\r\n                            }\r\n                            ");
			stringBuilder.Append(base.QueryInfo.GetWireSRBLinksCall(((Control)(object)this).Page, "1", base.WebpartId));
			stringBuilder.Append("\r\n                        } \r\n                        ");
		}
		stringBuilder.Append(_WebpartQualifierId + "_pageReady();");
		return stringBuilder.ToString();
	}

	private static string GetScriptForOnError()
	{
		return "\r\n                function OnError(message, context) \r\n                {\r\n                    alert(message);\r\n                }";
	}
}
