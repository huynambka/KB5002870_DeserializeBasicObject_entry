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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EDC RID: 11996
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SilverlightWebPart : ClientApplicationWebPartBase
	{
		// Token: 0x0601D00D RID: 118797 RVA: 0x009ED1E4 File Offset: 0x009EB3E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Parent is WebPartPreview || base.DesignMode || Utility.CheckForCustomToolpane(this.Page))
			{
				Literal literal = new Literal();
				literal.Text = SilverlightWebPart.GetPreviewContent();
				this.Controls.Add(literal);
				return;
			}
			string text = null;
			bool flag = false;
			SPExternalApplicationRequestResult spexternalApplicationRequestResult = null;
			try
			{
				spexternalApplicationRequestResult = base.GetExternalApplicationRequestResult();
			}
			catch (InvalidOperationException)
			{
				flag = true;
				text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightWebPartApplicationXmlAndSourceUrlNotSpecified"));
			}
			catch (SPExternalApplicationRegistrationException ex)
			{
				flag = true;
				text = SPHttpUtility.HtmlEncode(ex.Message);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(963869040U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Exception thrown while getting properties from the External Application Provider. Details: {0}", new object[] { ex2.Message });
				flag = true;
				text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightApplicationExternalApplicationError"));
			}
			if (flag)
			{
				Literal literal2 = new Literal();
				literal2.Text = this.GetErrorContent(text);
				this.Controls.Add(literal2);
				return;
			}
			if (spexternalApplicationRequestResult != null)
			{
				Control contentControl = spexternalApplicationRequestResult.GetContentControl(this.GetInitParameters());
				if (contentControl != null)
				{
					this.Controls.Add(contentControl);
					return;
				}
			}
			else
			{
				string[] content = this.GetContent();
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "SilverlightTemplate_" + SPWebPartManager.GetDomObjectID(this), content[0]);
				Literal literal3 = new Literal();
				literal3.Text = content[1];
				this.Controls.Add(literal3);
			}
		}

		// Token: 0x0601D00E RID: 118798 RVA: 0x009ED368 File Offset: 0x009EB568
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override EditorPartCollection CreateEditorParts()
		{
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			if (spwebPartManager != null && !spwebPartManager.IsAllowedToScript(this))
			{
				return null;
			}
			if ((spwebPartManager != null && spwebPartManager.CustomizationMode) || (Utility.CheckForCustomToolpane(this.Page) || (spwebPartManager != null && spwebPartManager.ForWebPartRender)) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe)
			{
				return new EditorPartCollection(new List<EditorPart>
				{
					new SilverlightToolPart
					{
						ID = this.ID + "_editorPart1"
					}
				});
			}
			return null;
		}

		// Token: 0x0601D00F RID: 118799 RVA: 0x009ED3F0 File Offset: 0x009EB5F0
		private string[] GetContent()
		{
			if (!string.IsNullOrEmpty(base.SourceUrl))
			{
				string text = null;
				try
				{
					text = this.GetInitParameters();
				}
				catch (SPException ex)
				{
					return new string[]
					{
						string.Empty,
						this.GetErrorContent(ex.Message)
					};
				}
				string defaultErrorMessageHtml = this.GetDefaultErrorMessageHtml();
				string text2 = string.Format(CultureInfo.InvariantCulture, "CheckIfSilverlightPluginIsLoadedScriptKey_{0}", new object[] { SPWebPartManager.GetDomObjectID(this) });
				string text3 = string.Format(CultureInfo.InvariantCulture, "\r\n                window.setTimeout(\"_spCheckIfSilverlightPluginIsLoaded_{0}();\", 5000);\r\n        ", new object[] { SPWebPartManager.GetDomObjectID(this) });
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), base.GetType(), text2, text3);
				string text4 = string.Empty;
				if (SPContext.Current.Web.Site.WebApplication.AllowSilverlightPrompt)
				{
					text4 = string.Format(CultureInfo.InvariantCulture, "\r\n                <a href=\"https://go.microsoft.com/fwlink/?LinkID=149156&v=3.0.40624.0\" style=\"text-decoration: none;\">\r\n                <img src=\"https://go.microsoft.com/fwlink/?LinkId=108181\" alt=\"{0}\" style=\"border-style: none\"/>\r\n                </a>\r\n        ", new object[] { SPResource.GetString("GetSilverlightImageAlt", new object[0]) });
				}
				else
				{
					text4 = SPHttpUtility.HtmlEncode(SPResource.GetString("SilverlightNotInstalledBadgeMessage", new object[0]));
				}
				string text5 = string.Empty;
				if (!string.IsNullOrEmpty(this.MinRuntimeVersion))
				{
					text5 = string.Format(CultureInfo.InvariantCulture, "<param name=\"minRuntimeVersion\" value=\"{0}\" />", new object[] { this.MinRuntimeVersion });
				}
				string domObjectID = SPWebPartManager.GetDomObjectID(this);
				string text6 = string.Format(CultureInfo.InvariantCulture, "\r\n                var g_errorEncountered_{0} = false;\r\n                function _spOnSilverlightError_{0}(sender, args) \r\n                {{\r\n                    g_errorEncountered_{0} = true;\r\n                    return _spOnSilverlightError('{0}', sender,args);\r\n                }}\r\n                function _spCheckIfSilverlightPluginIsLoaded_{0}() \r\n                {{\r\n                    var pluginHost = document.getElementById('SilverlightObjectTag_{0}');\r\n                    if (g_errorEncountered_{0} == false && \r\n                        pluginHost != null && \r\n                        typeof(pluginHost.IsLoaded) != \"undefined\" &&\r\n                        !pluginHost.IsLoaded)\r\n                    {{\r\n                        _spSetSLPluginNotLoadedErrorMessage('{0}');\r\n                    }}\r\n                }}\r\n        ", new object[] { domObjectID });
				string text7 = string.Format(CultureInfo.InvariantCulture, "\r\n            <div id=\"SilverlightRuntimeErrorMessage_{0}\" class=\"UserGeneric\" style=\"display:none\"></div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\" style=\"display:none\">\r\n                {1}\r\n            </div>\r\n            <div id=\"SilverlightObjectDiv_{0}\" style=\"display:block\">\r\n                <object id=\"SilverlightObjectTag_{0}\" data=\"data:application/x-silverlight-2,\" type=\"application/x-silverlight-2\" style=\"display:block\" height=\"{2}\" width=\"{3}\" class=\"ms-dlgDisable\">\r\n                    <param name=\"source\" value=\"{4}\"/>\r\n                    <param name=\"onerror\" value=\"_spOnSilverlightError_{0}\" />\r\n                    <param name=\"background\" value=\"white\" />\r\n                    <param name=\"initParams\" value=\"{5}\" />\r\n                    <param name=\"windowless\" value=\"{6}\" />\r\n                    {7}\r\n\r\n                    {8}\r\n                </object>\r\n                <iframe id=\"_sl_historyFrame\" style='visibility:hidden;height:0;width:0;border:0px;display:block'></iframe>\r\n            </div>\r\n", new object[]
				{
					domObjectID,
					SPHttpUtility.NoEncode(defaultErrorMessageHtml),
					this.Height.IsEmpty ? "100%" : this.Height.ToString(),
					this.Width.IsEmpty ? "100%" : this.Width.ToString(),
					SPHttpUtility.HtmlEncode(base.SourceUrl),
					text,
					this.WindowlessMode ? "true" : "false",
					text5,
					text4
				});
				return new string[] { text6, text7 };
			}
			return new string[]
			{
				string.Empty,
				string.Empty
			};
		}

		// Token: 0x0601D010 RID: 118800 RVA: 0x009ED680 File Offset: 0x009EB880
		private static string GetPreviewContent()
		{
			return string.Format(CultureInfo.InvariantCulture, "\r\n            <div id=\"PreviewMessage\" class=\"UserGeneric\">\r\n                {0}\r\n            </div>\r\n", new object[] { SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SilverlightWebPartPreviewMessage")) });
		}

		// Token: 0x0601D011 RID: 118801 RVA: 0x009ED6B8 File Offset: 0x009EB8B8
		private string GetErrorContent(string strServerErrorMessage)
		{
			string defaultErrorMessageHtml = this.GetDefaultErrorMessageHtml();
			return string.Format(CultureInfo.InvariantCulture, "\r\n            <div id=\"ServerErrorMessage_{0}\" class=\"UserGeneric\" {1}>\r\n                {2}\r\n            </div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\">\r\n                {3}\r\n            </div>\r\n", new object[]
			{
				SPWebPartManager.GetDomObjectID(this),
				string.IsNullOrEmpty(strServerErrorMessage) ? "style=\"display:none\"" : "",
				SPHttpUtility.NoEncode(strServerErrorMessage),
				SPHttpUtility.NoEncode(defaultErrorMessageHtml)
			});
		}

		// Token: 0x0601D012 RID: 118802 RVA: 0x009ED718 File Offset: 0x009EB918
		private string GetDefaultErrorMessageHtml()
		{
			string text = string.Empty;
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			WebPartZone webPartZone = base.Zone as WebPartZone;
			if (spwebPartManager != null && webPartZone != null && this.ID != null && WSSProps.GetStorageKey(this, spwebPartManager.AttachedProperties) != Guid.Empty && SmartControl.GetBrowserType(spwebPartManager) != BrowserType.Type3 && FrameworkClassesToolPart.ShouldCreateDefaultMessageCore(this, spwebPartManager, webPartZone))
			{
				text = FrameworkClassesToolPart.CreateDefaultMessage(this, spwebPartManager, "SilverlightWebPartDefaultMessage");
			}
			return text;
		}

		// Token: 0x0601D013 RID: 118803 RVA: 0x009ED78C File Offset: 0x009EB98C
		private string GetInitParameters()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string initParams = base.GetInitParams();
			stringBuilder.Append(initParams);
			if (!string.IsNullOrEmpty(this.CustomInitParameters))
			{
				Dictionary<string, string> dictionary = this.ProcessCustomInitParameters(this.CustomInitParameters);
				foreach (string text in dictionary.Keys)
				{
					stringBuilder.Append(",");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(dictionary[text]));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601D014 RID: 118804 RVA: 0x009ED848 File Offset: 0x009EBA48
		private Dictionary<string, string> ProcessCustomInitParameters(string strCustomInitParameters)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = strCustomInitParameters.Split(new char[] { ',' });
			foreach (string text in array)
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

		// Token: 0x170095F7 RID: 38391
		// (get) Token: 0x0601D015 RID: 118805 RVA: 0x009ED9AD File Offset: 0x009EBBAD
		// (set) Token: 0x0601D016 RID: 118806 RVA: 0x009ED9B5 File Offset: 0x009EBBB5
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

		// Token: 0x170095F8 RID: 38392
		// (get) Token: 0x0601D017 RID: 118807 RVA: 0x009ED9DB File Offset: 0x009EBBDB
		// (set) Token: 0x0601D018 RID: 118808 RVA: 0x009ED9E3 File Offset: 0x009EBBE3
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue(true)]
		public bool WindowlessMode
		{
			get
			{
				return this.m_windowlessMode;
			}
			set
			{
				this.m_windowlessMode = value;
			}
		}

		// Token: 0x170095F9 RID: 38393
		// (get) Token: 0x0601D019 RID: 118809 RVA: 0x009ED9EC File Offset: 0x009EBBEC
		// (set) Token: 0x0601D01A RID: 118810 RVA: 0x009ED9F4 File Offset: 0x009EBBF4
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue(null)]
		public string MinRuntimeVersion
		{
			get
			{
				return this.m_MinRuntimeVersion;
			}
			set
			{
				this.m_MinRuntimeVersion = value;
			}
		}

		// Token: 0x170095FA RID: 38394
		// (get) Token: 0x0601D01B RID: 118811 RVA: 0x009ED9FD File Offset: 0x009EBBFD
		// (set) Token: 0x0601D01C RID: 118812 RVA: 0x009EDA05 File Offset: 0x009EBC05
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue(null)]
		[LocalizedWebDisplayName("SilverlightWebPartCustomInitParamsLabel")]
		[LocalizedWebDescription("SilverlightWebPartCustomInitParamsDesc")]
		[LocalizedWebCategoryName("SilverlightWebPartCustomInitParamsCategory")]
		[WebBrowsable(true)]
		public string CustomInitParameters
		{
			get
			{
				return this.m_CustomInitParams;
			}
			set
			{
				this.m_CustomInitParams = value;
			}
		}

		// Token: 0x170095FB RID: 38395
		// (get) Token: 0x0601D01D RID: 118813 RVA: 0x009EDA0E File Offset: 0x009EBC0E
		// (set) Token: 0x0601D01E RID: 118814 RVA: 0x009EDA16 File Offset: 0x009EBC16
		[DefaultValue(null)]
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string CustomProperties
		{
			get
			{
				return this.m_CustomProperties;
			}
			set
			{
				this.m_CustomProperties = value;
			}
		}

		// Token: 0x04018212 RID: 98834
		private const string CheckIfSilverlightIsLoadedOnBodyTemplate = "\r\n                window.setTimeout(\"_spCheckIfSilverlightPluginIsLoaded_{0}();\", 5000);\r\n        ";

		// Token: 0x04018213 RID: 98835
		private const string MinRuntimeVersionTemplate = "<param name=\"minRuntimeVersion\" value=\"{0}\" />";

		// Token: 0x04018214 RID: 98836
		private const string SilverlightTemplateScript = "\r\n                var g_errorEncountered_{0} = false;\r\n                function _spOnSilverlightError_{0}(sender, args) \r\n                {{\r\n                    g_errorEncountered_{0} = true;\r\n                    return _spOnSilverlightError('{0}', sender,args);\r\n                }}\r\n                function _spCheckIfSilverlightPluginIsLoaded_{0}() \r\n                {{\r\n                    var pluginHost = document.getElementById('SilverlightObjectTag_{0}');\r\n                    if (g_errorEncountered_{0} == false && \r\n                        pluginHost != null && \r\n                        typeof(pluginHost.IsLoaded) != \"undefined\" &&\r\n                        !pluginHost.IsLoaded)\r\n                    {{\r\n                        _spSetSLPluginNotLoadedErrorMessage('{0}');\r\n                    }}\r\n                }}\r\n        ";

		// Token: 0x04018215 RID: 98837
		private const string SilverlightTemplateMarkup = "\r\n            <div id=\"SilverlightRuntimeErrorMessage_{0}\" class=\"UserGeneric\" style=\"display:none\"></div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\" style=\"display:none\">\r\n                {1}\r\n            </div>\r\n            <div id=\"SilverlightObjectDiv_{0}\" style=\"display:block\">\r\n                <object id=\"SilverlightObjectTag_{0}\" data=\"data:application/x-silverlight-2,\" type=\"application/x-silverlight-2\" style=\"display:block\" height=\"{2}\" width=\"{3}\" class=\"ms-dlgDisable\">\r\n                    <param name=\"source\" value=\"{4}\"/>\r\n                    <param name=\"onerror\" value=\"_spOnSilverlightError_{0}\" />\r\n                    <param name=\"background\" value=\"white\" />\r\n                    <param name=\"initParams\" value=\"{5}\" />\r\n                    <param name=\"windowless\" value=\"{6}\" />\r\n                    {7}\r\n\r\n                    {8}\r\n                </object>\r\n                <iframe id=\"_sl_historyFrame\" style='visibility:hidden;height:0;width:0;border:0px;display:block'></iframe>\r\n            </div>\r\n";

		// Token: 0x04018216 RID: 98838
		private const string SilverlightDownloadBadgeTemplate = "\r\n                <a href=\"https://go.microsoft.com/fwlink/?LinkID=149156&v=3.0.40624.0\" style=\"text-decoration: none;\">\r\n                <img src=\"https://go.microsoft.com/fwlink/?LinkId=108181\" alt=\"{0}\" style=\"border-style: none\"/>\r\n                </a>\r\n        ";

		// Token: 0x04018217 RID: 98839
		private const string SilverlightErrorTemplate = "\r\n            <div id=\"ServerErrorMessage_{0}\" class=\"UserGeneric\" {1}>\r\n                {2}\r\n            </div>\r\n            <div id=\"WebPartDefaultConfigurationMessage_{0}\">\r\n                {3}\r\n            </div>\r\n";

		// Token: 0x04018218 RID: 98840
		private const string SilverlightPreviewTemplate = "\r\n            <div id=\"PreviewMessage\" class=\"UserGeneric\">\r\n                {0}\r\n            </div>\r\n";

		// Token: 0x04018219 RID: 98841
		private bool m_windowlessMode = true;

		// Token: 0x0401821A RID: 98842
		private string m_MinRuntimeVersion;

		// Token: 0x0401821B RID: 98843
		private string m_CustomInitParams;

		// Token: 0x0401821C RID: 98844
		private string m_CustomProperties;
	}
}
