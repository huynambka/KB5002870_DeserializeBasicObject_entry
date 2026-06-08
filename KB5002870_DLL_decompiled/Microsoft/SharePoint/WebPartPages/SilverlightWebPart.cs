using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SilverlightWebPart : ClientApplicationWebPartBase
{
	private const string CheckIfSilverlightIsLoadedOnBodyTemplate = "\r\n                window.setTimeout(\"_spCheckIfSilverlightPluginIsLoaded_{0}();\", 5000);\r\n        ";

	private const string MinRuntimeVersionTemplate = "<param name=\"minRuntimeVersion\" value=\"{0}\" />";

	private const string SilverlightTemplateScript = "\r\n                var g_errorEncountered_{0} = false;\r\n                function _spOnSilverlightError_{0}(sender, args) \r\n                {{\r\n                    g_errorEncountered_{0} = true;\r\n                    return _spOnSilverlightError('{0}', sender,args);\r\n                }}\r\n                function _spCheckIfSilverlightPluginIsLoaded_{0}() \r\n                {{\r\n                    var pluginHost = document.getElementById('SilverlightObjectTag_{0}');\r\n                    if (g_errorEncountered_{0} == false && \r\n                        pluginHost != null && \r\n                        typeof(pluginHost.IsLoaded) != \"undefined\" &&\r\n                        !pluginHost.IsLoaded)\r\n                    {{\r\n                        _spSetSLPluginNotLoadedErrorMessage('{0}');\r\n                    }}\r\n                }}\r\n        ";

	private const string SilverlightTemplateMarkup = "\r\n            <div id=\"SilverlightRuntimeErrorMessage_{0}\" class=\"UserGeneric\" style=\"display:none\"></div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\" style=\"display:none\">\r\n                {1}\r\n            </div>\r\n            <div id=\"SilverlightObjectDiv_{0}\" style=\"display:block\">\r\n                <object id=\"SilverlightObjectTag_{0}\" data=\"data:application/x-silverlight-2,\" type=\"application/x-silverlight-2\" style=\"display:block\" height=\"{2}\" width=\"{3}\" class=\"ms-dlgDisable\">\r\n                    <param name=\"source\" value=\"{4}\"/>\r\n                    <param name=\"onerror\" value=\"_spOnSilverlightError_{0}\" />\r\n                    <param name=\"background\" value=\"white\" />\r\n                    <param name=\"initParams\" value=\"{5}\" />\r\n                    <param name=\"windowless\" value=\"{6}\" />\r\n                    {7}\r\n\r\n                    {8}\r\n                </object>\r\n                <iframe id=\"_sl_historyFrame\" style='visibility:hidden;height:0;width:0;border:0px;display:block'></iframe>\r\n            </div>\r\n";

	private const string SilverlightDownloadBadgeTemplate = "\r\n                <a href=\"https://go.microsoft.com/fwlink/?LinkID=149156&v=3.0.40624.0\" style=\"text-decoration: none;\">\r\n                <img src=\"https://go.microsoft.com/fwlink/?LinkId=108181\" alt=\"{0}\" style=\"border-style: none\"/>\r\n                </a>\r\n        ";

	private const string SilverlightErrorTemplate = "\r\n            <div id=\"ServerErrorMessage_{0}\" class=\"UserGeneric\" {1}>\r\n                {2}\r\n            </div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\">\r\n                {3}\r\n            </div>\r\n";

	private const string SilverlightPreviewTemplate = "\r\n            <div id=\"PreviewMessage\" class=\"UserGeneric\">\r\n                {0}\r\n            </div>\r\n";

	private bool m_windowlessMode = true;

	private string m_MinRuntimeVersion;

	private string m_CustomInitParams;

	private string m_CustomProperties;

	public override Unit Height
	{
		get
		{
			return base.Height;
		}
		set
		{
			if (value == Unit.Empty)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("EmptyHeightInvalidForSilverlightWebPart"));
			}
			base.Height = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	public bool WindowlessMode
	{
		get
		{
			return m_windowlessMode;
		}
		set
		{
			m_windowlessMode = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	public string MinRuntimeVersion
	{
		get
		{
			return m_MinRuntimeVersion;
		}
		set
		{
			m_MinRuntimeVersion = value;
		}
	}

	[DefaultValue(null)]
	[LocalizedWebCategoryName("SilverlightWebPartCustomInitParamsCategory")]
	[LocalizedWebDescription("SilverlightWebPartCustomInitParamsDesc")]
	[LocalizedWebDisplayName("SilverlightWebPartCustomInitParamsLabel")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string CustomInitParameters
	{
		get
		{
			return m_CustomInitParams;
		}
		set
		{
			m_CustomInitParams = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string CustomProperties
	{
		get
		{
			return m_CustomProperties;
		}
		set
		{
			m_CustomProperties = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Parent is WebPartPreview || base.DesignMode || Utility.CheckForCustomToolpane(Page))
		{
			Literal literal = new Literal();
			literal.Text = GetPreviewContent();
			Controls.Add(literal);
			return;
		}
		string strServerErrorMessage = null;
		bool flag = false;
		SPExternalApplicationRequestResult sPExternalApplicationRequestResult = null;
		try
		{
			sPExternalApplicationRequestResult = GetExternalApplicationRequestResult();
		}
		catch (InvalidOperationException)
		{
			flag = true;
			strServerErrorMessage = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightWebPartApplicationXmlAndSourceUrlNotSpecified"));
		}
		catch (SPExternalApplicationRegistrationException ex2)
		{
			flag = true;
			strServerErrorMessage = SPHttpUtility.HtmlEncode(ex2.Message);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(963869040u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Exception thrown while getting properties from the External Application Provider. Details: {0}", ex3.Message);
			flag = true;
			strServerErrorMessage = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightApplicationExternalApplicationError"));
		}
		if (flag)
		{
			Literal literal2 = new Literal();
			literal2.Text = GetErrorContent(strServerErrorMessage);
			Controls.Add(literal2);
		}
		else if (sPExternalApplicationRequestResult != null)
		{
			Control contentControl = sPExternalApplicationRequestResult.GetContentControl(GetInitParameters());
			if (contentControl != null)
			{
				Controls.Add(contentControl);
			}
		}
		else
		{
			string[] content = GetContent();
			SPPageContentManager.RegisterStartupScript((Control)Page, GetType(), "SilverlightTemplate_" + SPWebPartManager.GetDomObjectID(this), content[0]);
			Literal literal3 = new Literal();
			literal3.Text = content[1];
			Controls.Add(literal3);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		SPWebPartManager sPWebPartManager = base.WebPartManager as SPWebPartManager;
		if (sPWebPartManager != null && !sPWebPartManager.IsAllowedToScript(this))
		{
			return null;
		}
		if ((sPWebPartManager != null && sPWebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(Page) || (sPWebPartManager != null && sPWebPartManager.ForWebPartRender) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
		{
			List<EditorPart> list = new List<EditorPart>();
			SilverlightToolPart silverlightToolPart = new SilverlightToolPart();
			silverlightToolPart.ID = ID + "_editorPart1";
			list.Add(silverlightToolPart);
			return new EditorPartCollection(list);
		}
		return null;
	}

	private string[] GetContent()
	{
		if (!string.IsNullOrEmpty(base.SourceUrl))
		{
			string text = null;
			try
			{
				text = GetInitParameters();
			}
			catch (SPException ex)
			{
				return new string[2]
				{
					string.Empty,
					GetErrorContent(ex.Message)
				};
			}
			string defaultErrorMessageHtml = GetDefaultErrorMessageHtml();
			string key = string.Format(CultureInfo.InvariantCulture, "CheckIfSilverlightPluginIsLoadedScriptKey_{0}", new object[1] { SPWebPartManager.GetDomObjectID(this) });
			string script = string.Format(CultureInfo.InvariantCulture, "\r\n                window.setTimeout(\"_spCheckIfSilverlightPluginIsLoaded_{0}();\", 5000);\r\n        ", new object[1] { SPWebPartManager.GetDomObjectID(this) });
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), GetType(), key, script);
			string empty = string.Empty;
			empty = ((!SPContext.Current.Web.Site.WebApplication.AllowSilverlightPrompt) ? SPHttpUtility.HtmlEncode(SPResource.GetString("SilverlightNotInstalledBadgeMessage")) : string.Format(CultureInfo.InvariantCulture, "\r\n                <a href=\"https://go.microsoft.com/fwlink/?LinkID=149156&v=3.0.40624.0\" style=\"text-decoration: none;\">\r\n                <img src=\"https://go.microsoft.com/fwlink/?LinkId=108181\" alt=\"{0}\" style=\"border-style: none\"/>\r\n                </a>\r\n        ", new object[1] { SPResource.GetString("GetSilverlightImageAlt") }));
			string text2 = string.Empty;
			if (!string.IsNullOrEmpty(MinRuntimeVersion))
			{
				text2 = string.Format(CultureInfo.InvariantCulture, "<param name=\"minRuntimeVersion\" value=\"{0}\" />", new object[1] { MinRuntimeVersion });
			}
			string domObjectID = SPWebPartManager.GetDomObjectID(this);
			string text3 = string.Format(CultureInfo.InvariantCulture, "\r\n                var g_errorEncountered_{0} = false;\r\n                function _spOnSilverlightError_{0}(sender, args) \r\n                {{\r\n                    g_errorEncountered_{0} = true;\r\n                    return _spOnSilverlightError('{0}', sender,args);\r\n                }}\r\n                function _spCheckIfSilverlightPluginIsLoaded_{0}() \r\n                {{\r\n                    var pluginHost = document.getElementById('SilverlightObjectTag_{0}');\r\n                    if (g_errorEncountered_{0} == false && \r\n                        pluginHost != null && \r\n                        typeof(pluginHost.IsLoaded) != \"undefined\" &&\r\n                        !pluginHost.IsLoaded)\r\n                    {{\r\n                        _spSetSLPluginNotLoadedErrorMessage('{0}');\r\n                    }}\r\n                }}\r\n        ", new object[1] { domObjectID });
			string text4 = string.Format(CultureInfo.InvariantCulture, "\r\n            <div id=\"SilverlightRuntimeErrorMessage_{0}\" class=\"UserGeneric\" style=\"display:none\"></div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\" style=\"display:none\">\r\n                {1}\r\n            </div>\r\n            <div id=\"SilverlightObjectDiv_{0}\" style=\"display:block\">\r\n                <object id=\"SilverlightObjectTag_{0}\" data=\"data:application/x-silverlight-2,\" type=\"application/x-silverlight-2\" style=\"display:block\" height=\"{2}\" width=\"{3}\" class=\"ms-dlgDisable\">\r\n                    <param name=\"source\" value=\"{4}\"/>\r\n                    <param name=\"onerror\" value=\"_spOnSilverlightError_{0}\" />\r\n                    <param name=\"background\" value=\"white\" />\r\n                    <param name=\"initParams\" value=\"{5}\" />\r\n                    <param name=\"windowless\" value=\"{6}\" />\r\n                    {7}\r\n\r\n                    {8}\r\n                </object>\r\n                <iframe id=\"_sl_historyFrame\" style='visibility:hidden;height:0;width:0;border:0px;display:block'></iframe>\r\n            </div>\r\n", domObjectID, SPHttpUtility.NoEncode(defaultErrorMessageHtml), Height.IsEmpty ? "100%" : Height.ToString(), Width.IsEmpty ? "100%" : Width.ToString(), SPHttpUtility.HtmlEncode(base.SourceUrl), text, WindowlessMode ? "true" : "false", text2, empty);
			return new string[2] { text3, text4 };
		}
		return new string[2]
		{
			string.Empty,
			string.Empty
		};
	}

	private static string GetPreviewContent()
	{
		return string.Format(CultureInfo.InvariantCulture, "\r\n            <div id=\"PreviewMessage\" class=\"UserGeneric\">\r\n                {0}\r\n            </div>\r\n", new object[1] { SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightWebPartPreviewMessage")) });
	}

	private string GetErrorContent(string strServerErrorMessage)
	{
		string defaultErrorMessageHtml = GetDefaultErrorMessageHtml();
		return string.Format(CultureInfo.InvariantCulture, "\r\n            <div id=\"ServerErrorMessage_{0}\" class=\"UserGeneric\" {1}>\r\n                {2}\r\n            </div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\">\r\n                {3}\r\n            </div>\r\n", SPWebPartManager.GetDomObjectID(this), string.IsNullOrEmpty(strServerErrorMessage) ? "style=\"display:none\"" : "", SPHttpUtility.NoEncode(strServerErrorMessage), SPHttpUtility.NoEncode(defaultErrorMessageHtml));
	}

	private string GetDefaultErrorMessageHtml()
	{
		string result = string.Empty;
		SPWebPartManager sPWebPartManager = base.WebPartManager as SPWebPartManager;
		WebPartZone webPartZone = base.Zone as WebPartZone;
		if (sPWebPartManager != null && webPartZone != null && ID != null && WSSProps.GetStorageKey(this, sPWebPartManager.AttachedProperties) != Guid.Empty && SmartControl.GetBrowserType(sPWebPartManager) != BrowserType.Type3 && FrameworkClassesToolPart.ShouldCreateDefaultMessageCore(this, sPWebPartManager, webPartZone))
		{
			result = FrameworkClassesToolPart.CreateDefaultMessage(this, sPWebPartManager, "SilverlightWebPartDefaultMessage");
		}
		return result;
	}

	private string GetInitParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string initParams = GetInitParams();
		stringBuilder.Append(initParams);
		if (!string.IsNullOrEmpty(CustomInitParameters))
		{
			Dictionary<string, string> dictionary = ProcessCustomInitParameters(CustomInitParameters);
			foreach (string key in dictionary.Keys)
			{
				stringBuilder.Append(",");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(key));
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(dictionary[key]));
			}
		}
		return stringBuilder.ToString();
	}

	private Dictionary<string, string> ProcessCustomInitParameters(string strCustomInitParameters)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = strCustomInitParameters.Split(',');
		string[] array2 = array;
		foreach (string text in array2)
		{
			int num = text.IndexOf('=');
			string text2;
			string text3;
			if (num == -1)
			{
				text2 = text.Trim();
				text3 = string.Empty;
			}
			else
			{
				text2 = text.Substring(0, num).Trim();
				text3 = ((num < text.Length - 1) ? text.Substring(num + 1).Trim() : string.Empty);
				if (string.Compare(text3, "{webpartid}", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text3 = ((SPWebPartManager)base.WebPartManager).GetStorageKey(this).ToString("B").ToUpperInvariant();
				}
				else if (string.Compare(text3, "{pageurl}", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text3 = ((SPWebPartManager)base.WebPartManager).ServerRelativeUrl;
					if (text3 == null)
					{
						text3 = string.Empty;
					}
				}
			}
			if (text2.Length != 0 && string.Compare(text2, "MS.SP.url", StringComparison.Ordinal) != 0 && string.Compare(text2, "MS.SP.formDigest", StringComparison.Ordinal) != 0 && string.Compare(text2, "MS.SP.formDigestTimeoutSeconds", StringComparison.Ordinal) != 0 && string.Compare(text2, "MS.SP.requestToken", StringComparison.Ordinal) != 0 && string.Compare(text2, "MS.SP.viaUrl", StringComparison.Ordinal) != 0 && !dictionary.ContainsKey(text2))
			{
				dictionary.Add(text2, text3);
			}
		}
		return dictionary;
	}
}
