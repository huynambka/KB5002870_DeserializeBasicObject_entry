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

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class WebPartPreview : Control
{
	private System.Web.UI.WebControls.WebParts.WebPart m_webPart;

	private string m_rootWebUrl;

	private string m_importErrorMessage;

	public System.Web.UI.WebControls.WebParts.WebPart WebPart
	{
		get
		{
			if (m_webPart == null && string.IsNullOrEmpty(m_importErrorMessage))
			{
				if (Context == null)
				{
					return null;
				}
				SPSite contextSite = SPControl.GetContextSite(Context);
				SPWeb rootWeb = contextSite.RootWeb;
				m_rootWebUrl = rootWeb.Url;
				Utility.SetThreadCulture(rootWeb);
				SPUtility.EnsureAuthentication(rootWeb);
				Utility.RegisterBrowserScriptFile(this, Page);
				int? value = SPRequestParameterUtility.GetValue<int?>(Page.Request, "ID");
				if (!value.HasValue)
				{
					return null;
				}
				SPList catalog = contextSite.GetCatalog(SPListTemplateType.WebPartCatalog);
				SPListItem itemById = catalog.GetItemById(value.Value);
				SPFile file = itemById.File;
				string url = m_rootWebUrl + "/" + SPResourcePath.GetDecodedUrlOrDefault(file.Path);
				string fileAsString = rootWeb.GetFileAsString(url);
				SPWebPartManager sPWebPartManager = new SPWebPartManager();
				SPWeb web = sPWebPartManager.Web;
				Uri webPartPageUri = null;
				if (Utility.IsLayoutsRequest())
				{
					webPartPageUri = SPAlternateUrl.GetOriginalUriFromRequest(Page.Request);
				}
				using StringReader input = new StringReader(fileAsString);
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				WebPartImporter webPartImporter = WebPartImporter.Import(sPWebPartManager, xmlTextReader, clearConnections: true, webPartPageUri, web);
				m_importErrorMessage = webPartImporter.ErrorMessage;
				if (!string.IsNullOrEmpty(m_importErrorMessage))
				{
					throw new SPException(m_importErrorMessage);
				}
				m_webPart = webPartImporter.ImportedWebPart;
				LocalizePersonalizedProperties();
			}
			return m_webPart;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		try
		{
			if (WebPart != null)
			{
				Controls.Add(WebPart);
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer2 = new HtmlTextWriter(stringWriter);
		bool flag = false;
		try
		{
			if (WebPart != null)
			{
				if (WebPart is WebPart)
				{
					RenderChildren(writer2);
				}
				else
				{
					SPWebPartManager sPWebPartManager = new SPWebPartManager();
					SPWeb web = sPWebPartManager.Web;
					SPChrome.SPChromeHelper sPChromeHelper = null;
					sPChromeHelper = new SPChrome.SPChromeHelper(null, sPWebPartManager, web, designTimeHtml: true);
					sPChromeHelper.SetupForRender(WebPart);
					sPChromeHelper.RenderHeader(writer2);
					RenderChildren(writer2);
					sPChromeHelper.RenderFooter(writer2);
				}
			}
		}
		catch (Exception ex)
		{
			flag = true;
			ULS.SendTraceTag(1701474103u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "An Exception occured rendering Preview for WebPart Type {0}. {1}", WebPart.GetType(), ex.ToString());
		}
		if (flag)
		{
			writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartPreviewNotSupported")));
		}
		else
		{
			writer.Write(stringWriter.ToString());
		}
	}

	private void LocalizePersonalizedProperties()
	{
		Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(m_webPart.GetType());
		foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> item in personalizableProperties)
		{
			SPPersonalizablePropertyEntry value = item.Value;
			object value2 = value.GetValue(m_webPart);
			string text = null;
			XmlNode xmlNode = value2 as XmlNode;
			text = ((xmlNode == null) ? (value2 as string) : xmlNode.InnerText);
			if (!string.IsNullOrEmpty(text) && text.Contains("$Resources"))
			{
				text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
				if (xmlNode != null)
				{
					xmlNode.InnerText = text;
					value2 = xmlNode;
				}
				else
				{
					value2 = text;
				}
				value.SetValue(m_webPart, value2);
			}
		}
	}
}
