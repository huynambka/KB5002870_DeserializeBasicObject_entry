using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FBD RID: 12221
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class WebPartPreview : Control
	{
		// Token: 0x17009832 RID: 38962
		// (get) Token: 0x0601D95B RID: 121179 RVA: 0x00A31198 File Offset: 0x00A2F398
		public WebPart WebPart
		{
			get
			{
				if (this.m_webPart == null && string.IsNullOrEmpty(this.m_importErrorMessage))
				{
					if (this.Context == null)
					{
						return null;
					}
					SPSite contextSite = SPControl.GetContextSite(this.Context);
					SPWeb rootWeb = contextSite.RootWeb;
					this.m_rootWebUrl = rootWeb.Url;
					Utility.SetThreadCulture(rootWeb);
					SPUtility.EnsureAuthentication(rootWeb);
					Utility.RegisterBrowserScriptFile(this, this.Page);
					int? value = SPRequestParameterUtility.GetValue<int?>(this.Page.Request, "ID");
					if (value == null)
					{
						return null;
					}
					SPList catalog = contextSite.GetCatalog(SPListTemplateType.WebPartCatalog);
					SPListItem itemById = catalog.GetItemById(value.Value);
					SPFile file = itemById.File;
					string text = this.m_rootWebUrl + "/" + SPResourcePath.GetDecodedUrlOrDefault(file.Path);
					string fileAsString = rootWeb.GetFileAsString(text);
					SPWebPartManager spwebPartManager = new SPWebPartManager();
					SPWeb web = spwebPartManager.Web;
					Uri uri = null;
					if (Utility.IsLayoutsRequest())
					{
						uri = SPAlternateUrl.GetOriginalUriFromRequest(this.Page.Request);
					}
					using (StringReader stringReader = new StringReader(fileAsString))
					{
						WebPartImporter webPartImporter = WebPartImporter.Import(spwebPartManager, new XmlTextReader(stringReader)
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, true, uri, web);
						this.m_importErrorMessage = webPartImporter.ErrorMessage;
						if (!string.IsNullOrEmpty(this.m_importErrorMessage))
						{
							throw new SPException(this.m_importErrorMessage);
						}
						this.m_webPart = webPartImporter.ImportedWebPart;
						this.LocalizePersonalizedProperties();
					}
				}
				return this.m_webPart;
			}
		}

		// Token: 0x0601D95C RID: 121180 RVA: 0x00A31320 File Offset: 0x00A2F520
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			try
			{
				if (this.WebPart != null)
				{
					this.Controls.Add(this.WebPart);
				}
			}
			catch (Exception ex)
			{
				if (ex is SPException || ex is WebPartPageUserException)
				{
					throw;
				}
				throw new SPException(WebPartPageResource.GetString("WebPartPreviewError"));
			}
		}

		// Token: 0x0601D95D RID: 121181 RVA: 0x00A3137C File Offset: 0x00A2F57C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			bool flag = false;
			try
			{
				if (this.WebPart != null)
				{
					if (this.WebPart is WebPart)
					{
						this.RenderChildren(htmlTextWriter);
					}
					else
					{
						SPWebPartManager spwebPartManager = new SPWebPartManager();
						SPWeb web = spwebPartManager.Web;
						SPChrome.SPChromeHelper spchromeHelper = new SPChrome.SPChromeHelper(null, spwebPartManager, web, true);
						spchromeHelper.SetupForRender(this.WebPart);
						spchromeHelper.RenderHeader(htmlTextWriter);
						this.RenderChildren(htmlTextWriter);
						spchromeHelper.RenderFooter(htmlTextWriter);
					}
				}
			}
			catch (Exception ex)
			{
				flag = true;
				ULS.SendTraceTag(1701474103U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "An Exception occured rendering Preview for WebPart Type {0}. {1}", new object[]
				{
					this.WebPart.GetType(),
					ex.ToString()
				});
			}
			if (flag)
			{
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartPreviewNotSupported")));
				return;
			}
			writer.Write(stringWriter.ToString());
		}

		// Token: 0x0601D95E RID: 121182 RVA: 0x00A31474 File Offset: 0x00A2F674
		private void LocalizePersonalizedProperties()
		{
			Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(this.m_webPart.GetType());
			foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> keyValuePair in personalizableProperties)
			{
				SPPersonalizablePropertyEntry value = keyValuePair.Value;
				object obj = value.GetValue(this.m_webPart);
				XmlNode xmlNode = obj as XmlNode;
				string text;
				if (xmlNode != null)
				{
					text = xmlNode.InnerText;
				}
				else
				{
					text = obj as string;
				}
				if (!string.IsNullOrEmpty(text) && text.Contains("$Resources"))
				{
					text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
					if (xmlNode != null)
					{
						xmlNode.InnerText = text;
						obj = xmlNode;
					}
					else
					{
						obj = text;
					}
					value.SetValue(this.m_webPart, obj);
				}
			}
		}

		// Token: 0x04018BEF RID: 101359
		private WebPart m_webPart;

		// Token: 0x04018BF0 RID: 101360
		private string m_rootWebUrl;

		// Token: 0x04018BF1 RID: 101361
		private string m_importErrorMessage;
	}
}
