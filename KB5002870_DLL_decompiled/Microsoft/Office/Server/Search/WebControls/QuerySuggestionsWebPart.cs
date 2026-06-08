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
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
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
[XmlRoot(Namespace = "urn:schemas-microsoft-com:QuerySuggestionsWebPart")]
public class QuerySuggestionsWebPart : SearchResultsBaseWebPart, IDesignerEventAccessor
{
	private const string QuerySuggestionsIDPrefix = "QS_";

	private const string QuerySuggestionsDivPrefix = "QS_Div_";

	internal const int QuerySuggestionQueryLoggingLocationId = -1;

	private bool _LoadAsync = true;

	private bool _ShowLoadingImage = true;

	private string _LoadingImageUrl = "/_layouts/images/gears_an.gif";

	private string _LoadingImageToolTip = StringResourceManager.GetString(LocStringId.QuerySuggestions_LoadingQuerySuggestions_Link);

	private string _QueryUrl = string.Empty;

	private bool _IsCallback;

	private string _WebpartEncompassingDivId = string.Empty;

	private string _WebpartQualifierId = string.Empty;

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

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string QueryUrl
	{
		get
		{
			return _QueryUrl;
		}
		set
		{
			_QueryUrl = value;
		}
	}

	protected override ToolPart ToolPart => (ToolPart)(object)new QuerySuggestionsToolPart();

	protected bool ShouldGetResults
	{
		get
		{
			if (!LoadAsynchronously || (LoadAsynchronously && _IsCallback))
			{
				return true;
			}
			return false;
		}
	}

	public QuerySuggestionsWebPart()
	{
		base.CharactersInUrl = 25;
		base.ResultsPerPage = 5;
		base.ShowMoreLink = false;
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		XPathNavigator xPathNavigator = null;
		try
		{
			EnsureWebpartReady();
			if (!ShouldGetResults)
			{
				return null;
			}
			QuerySuggestionsDatasource querySuggestionsDatasource = ((DataFormWebPart)this).DataSource as QuerySuggestionsDatasource;
			xPathNavigator = querySuggestionsDatasource.GetView().GetXPathNavigator(null);
			if (xPathNavigator != null)
			{
				RecordDataXmlAsInfo(xPathNavigator);
			}
			base.ShouldRender = true;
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
		return xPathNavigator;
	}

	protected override void CreateDataSource()
	{
		((DataFormWebPart)this).DataSource = new QuerySuggestionsDatasource(this);
	}

	protected override void SetVisualization()
	{
		if (string.IsNullOrEmpty(((DataFormWebPart)this).Xsl))
		{
			((DataFormWebPart)this).Xsl = FederationUtility.SharepointQuerySuggestionsXsl;
		}
		((DataFormWebPart)this).SampleData = FederationUtility.SharepointQuerySuggestionsSampleData;
	}

	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		_IsInDesigner = true;
		((Control)(object)this).OnLoad(e);
	}

	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			_WebpartEncompassingDivId = "QS_Div_" + base.WebpartId;
			_WebpartQualifierId = "QS_" + base.WebpartId;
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
		try
		{
			EnsureWebpartReady();
			if (LoadAsynchronously)
			{
				base.IsWireSRBLinksSuppressed = true;
				if (!_IsCallback)
				{
					((Control)(object)this).Page.ClientScript.RegisterStartupScript(((Control)(object)this).Page.GetType(), _WebpartQualifierId + "_QuerySuggestionsClientCallBack", GetScriptForCallBack(), addScriptTags: true);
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
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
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
					string text = "<center><img src='" + SPHttpUtility.HtmlUrlAttributeEncode(LoadingImageUrl) + "' alt='" + HttpEncodingUtility.HtmlAttributeEncode(LoadingImageToolTip) + "' style='border-width:0px; height: 15px; width: 15px;' /></center>";
					LiteralControl literalControl2 = new LiteralControl(text);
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
	}

	protected string InvokeCallbackEvent(string eventArgument)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		_IsCallback = true;
		((Control)(object)this).EnsureChildControls();
		((Control)(object)this).OnPreRender((EventArgs)null);
		((Control)(object)this).RenderControl(writer);
		return stringWriter.ToString();
	}

	private string GetScriptForCallBack()
	{
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "arg", _WebpartQualifierId + "_QuerySuggestionsClientCallBack", "context", "OnError", useAsync: true);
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
		stringBuilder.Append("_QuerySuggestionsClientCallBack(htmlToRender, context) \r\n                        {\r\n                            var displayDiv = document.getElementById('");
		stringBuilder.Append(_WebpartEncompassingDivId);
		stringBuilder.Append("');\r\n                            if(displayDiv != null)\r\n                            {\r\n                                displayDiv.innerHTML=htmlToRender;\r\n                            }\r\n                            if (typeof(");
		stringBuilder.Append(value);
		stringBuilder.Append(") != 'undefined')\r\n                           {\r\n                               ");
		stringBuilder.Append(value);
		stringBuilder.Append("();\r\n                           }\r\n                        }\r\n                        ");
		stringBuilder.Append(_WebpartQualifierId + "_pageReady();");
		return stringBuilder.ToString();
	}

	private static string GetScriptForOnError()
	{
		return "\r\n                function OnError(message, context) \r\n                {\r\n                    alert(message);\r\n                }";
	}
}
