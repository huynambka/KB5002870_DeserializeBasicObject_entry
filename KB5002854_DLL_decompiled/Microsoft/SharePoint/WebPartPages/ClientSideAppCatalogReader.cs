using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class ClientSideAppCatalogReader
{
	private const string ClientSideCatalogListId = "ClientSideAppCatalogListId";

	private const string TitleField = "Title";

	private const string DescriptionField = "Description";

	private const string ClientSideIdFieldId = "454c9834-e233-487d-8def-3e37c862dd64";

	private const string VersionFieldId = "8258787c-b921-4048-8ce5-fbb6996cfafb";

	private const string WebPartPropertiesXMLFieldId = "087d3e0a-922f-4609-ab41-e89d1675dce7";

	private const string WebPartManifestJsonFieldId = "37736e18-86e0-4d45-ada5-04fb30d33584";

	private const string ClientSideDefinitionContentTypeId = "0x01009A7010AE2D284B2D9CD0F7133FDB35BA";

	private const string ClientSideWebPartContentTypeId = "0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1";

	private const string AllWebPartsQueryPart = "<BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith>";

	private const string AllWebPartsQueryString = "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith></Where>";

	private const string CommonViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' />";

	private const string WebPartXmlQueryViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='087d3e0a-922f-4609-ab41-e89d1675dce7' />";

	private const string WebPartManifestQueryViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='37736e18-86e0-4d45-ada5-04fb30d33584' />";

	private const string ClientSideWebPartXmlDefinition = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>MISSING-ERROR-MESSAGE</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">MISSING-TITLE</property>\r\n        <property name=\"Description\" type=\"string\"></property>\r\n        <property name=\"ClientSideWebPartId\" type=\"string\">MISSING-CLIENTSIDEID</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\"></property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>";

	private const int MaxQueryRowLimit = 100;

	private static Guid ClientSideIdFieldIdGuid = new Guid("454c9834-e233-487d-8def-3e37c862dd64");

	private static Guid VersionFieldIdGuid = new Guid("8258787c-b921-4048-8ce5-fbb6996cfafb");

	private static Guid WebPartPropertiesXMLFieldIdGuid = new Guid("087d3e0a-922f-4609-ab41-e89d1675dce7");

	private static Guid WebPartManifestJsonFieldIdGuid = new Guid("37736e18-86e0-4d45-ada5-04fb30d33584");

	private static SPQuery AllWebPartsQuery
	{
		get
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith></Where>";
			sPQuery.ViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='087d3e0a-922f-4609-ab41-e89d1675dce7' />";
			sPQuery.RowLimit = 100u;
			sPQuery.ViewFieldsOnly = true;
			return sPQuery;
		}
	}

	private SPQuery GetWebPartManifestsQuery(string[] cswpIds)
	{
		if (cswpIds == null || cswpIds.Length == 0)
		{
			throw new ArgumentNullException("cswpIds");
		}
		SPQuery sPQuery = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><And>");
		stringBuilder.Append("<BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith>");
		stringBuilder.Append("<In><FieldRef Name='ClientSideId' /><Values>");
		foreach (string value in cswpIds)
		{
			stringBuilder.Append("<Value Type='Text'>");
			stringBuilder.Append(value);
			stringBuilder.Append("</Value>");
		}
		stringBuilder.Append("</Values></In></And></Where>");
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='37736e18-86e0-4d45-ada5-04fb30d33584' />";
		sPQuery.RowLimit = 100u;
		sPQuery.ViewFieldsOnly = true;
		return sPQuery;
	}

	internal XmlDocument[] GetAllWebPartXml()
	{
		List<XmlDocument> cswpList = null;
		using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("ClientSideAppCatalogReader_GetAllWebPartXml", TaggingUtilities.ReserveTag(17066018u), TaggingUtilities.ReserveTag(17066019u), TaggingUtilities.ReserveTag(17066048u)))
		{
			ExecuteQueryAndProcessResults(AllWebPartsQuery, delegate(SPListItemCollection items)
			{
				cswpList = new List<XmlDocument>();
				foreach (SPListItem item in items)
				{
					try
					{
						if (TryExtractCommonFields(item, out var title, out var description, out var clientSideId, out var _))
						{
							string text = item[WebPartPropertiesXMLFieldIdGuid] as string;
							if (text == null)
							{
								text = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>MISSING-ERROR-MESSAGE</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">MISSING-TITLE</property>\r\n        <property name=\"Description\" type=\"string\"></property>\r\n        <property name=\"ClientSideWebPartId\" type=\"string\">MISSING-CLIENTSIDEID</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\"></property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>";
							}
							cswpList.Add(CreateXmlDocument(text, title, description, clientSideId));
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17066049u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:GetAllWebPartXml:: Error while processing query results. Exception = " + ex.ToString());
					}
				}
			}, monitor);
		}
		if (cswpList == null)
		{
			return null;
		}
		return cswpList.ToArray();
	}

	internal Dictionary<string, string> GetWebPartManifests(string[] ids)
	{
		if (ids == null || ids.Length <= 0)
		{
			return null;
		}
		Dictionary<string, string> manifests = null;
		using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("ClientSideAppCatalogReader_GetWebPartManifests", TaggingUtilities.ReserveTag(17066050u), TaggingUtilities.ReserveTag(17066051u), TaggingUtilities.ReserveTag(17066052u)))
		{
			ExecuteQueryAndProcessResults(GetWebPartManifestsQuery(ids), delegate(SPListItemCollection items)
			{
				manifests = new Dictionary<string, string>();
				foreach (SPListItem item in items)
				{
					try
					{
						if (TryExtractCommonFields(item, out var title, out var description, out var clientSideId, out var version))
						{
							string text = item[WebPartManifestJsonFieldIdGuid] as string;
							if (string.IsNullOrWhiteSpace(text))
							{
								throw new ArgumentNullException(("Manifest cannot be null or empty. WebPartId = " + clientSideId != null) ? clientSideId : "<NULL>");
							}
							JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
							Dictionary<string, object> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>(text);
							dictionary["title"] = title;
							dictionary["description"] = description;
							dictionary["version"] = version;
							dictionary["id"] = clientSideId;
							manifests[clientSideId] = javaScriptSerializer.Serialize(dictionary);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17066053u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:GetWebPartManifests:: Error while processing query results. Exception = " + ex.ToString());
					}
				}
			}, monitor);
		}
		return manifests;
	}

	private void ExecuteQueryAndProcessResults(SPQuery query, Action<SPListItemCollection> processResultsDelegate, SPReliabilityMonitor monitor)
	{
		try
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open))
			{
				using SPSite catalogSite = GetClientSideAppCatalogSite();
				SPListItemCollection sPListItemCollection = RunClientSideAppCatalogQuery(catalogSite, query);
				if (sPListItemCollection != null)
				{
					processResultsDelegate(sPListItemCollection);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17066054u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:ExecuteQueryAndProcessResults:: Error while executing the query or processing the results. Exception = " + ex.ToString());
			monitor.UnexpectedFailure(ex);
		}
	}

	private SPSite GetClientSideAppCatalogSite()
	{
		if (SPContext.Current == null)
		{
			throw new ArgumentNullException("SPContext.Current");
		}
		if (SPContext.Current.Site == null)
		{
			throw new ArgumentNullException("SPContext.Current.Site");
		}
		SPWeb rootWeb = SPContext.Current.Site.RootWeb;
		SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(rootWeb);
		Guid hostSiteId = settings.HostSiteId;
		return new SPSite(hostSiteId);
	}

	private SPListItemCollection RunClientSideAppCatalogQuery(SPSite catalogSite, SPQuery query)
	{
		if (catalogSite == null)
		{
			throw new ArgumentNullException("catalogSite");
		}
		string text = catalogSite.RootWeb.Properties["ClientSideAppCatalogListId"];
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException(string.Format("Unable to find the ClientSideAppCatalog list id the corporate app catalog rootweb propertybag. Corporate AppCatalog ID = {0}, Url = {1}, ClientSideAppCatalogListId = {2}", catalogSite.ID, catalogSite.RootWeb.Url, "ClientSideAppCatalogListId"));
		}
		SPList sPList = catalogSite.RootWeb.Lists[new Guid(text)];
		if (sPList == null)
		{
			throw new InvalidOperationException($"Unable to find the ClientSideAppCatalog list in the corporate app catalog. Corporate AppCatalog ID = {catalogSite.ID}, Url = {catalogSite.RootWeb.Url}, Id = {text}");
		}
		SPListItemCollection items = sPList.GetItems(query);
		if (items == null || items.Count <= 0)
		{
			ULS.SendTraceTag(17066055u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:RunClientSideAppCatalogQuery:: no results returned. Query = {0}", query.Query);
		}
		return items;
	}

	private bool TryExtractCommonFields(SPListItem item, out string title, out string description, out string clientSideId, out string version)
	{
		bool result = true;
		title = item["Title"] as string;
		if (string.IsNullOrEmpty(title))
		{
			ULS.SendTraceTag(17066056u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:TryExtractCommonFields:: Title empty. Value = {0}", (title != null) ? title : "<NULL>");
			result = false;
		}
		description = item["Description"] as string;
		clientSideId = item[ClientSideIdFieldIdGuid] as string;
		if (string.IsNullOrEmpty(clientSideId) || !Guid.TryParse(clientSideId, out var _))
		{
			ULS.SendTraceTag(17066057u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:TryExtractCommonFields:: Invalid ClientSideId. Value = {0}", (clientSideId != null) ? clientSideId : "<NULL>");
			result = false;
		}
		version = item[VersionFieldIdGuid] as string;
		if (string.IsNullOrEmpty(version))
		{
			ULS.SendTraceTag(17066058u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:TryExtractCommonFields:: Invalid Version. Value = {0}", (version != null) ? version : "<NULL>");
			result = false;
		}
		return result;
	}

	private XmlDocument CreateXmlDocument(string cswpXml, string title, string description, string clientSideId)
	{
		using StringReader input = new StringReader(cswpXml);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(xmlTextReader);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/webParts/wp:webPart", xmlNamespaceManager);
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("wp:metaData/wp:importErrorMessage", xmlNamespaceManager);
		xmlNode2.InnerText = WebPartPageResource.GetString("ClientSideWebPartXmlLoadError");
		foreach (XmlNode item in xmlNode.SelectNodes("wp:data/wp:properties/wp:property", xmlNamespaceManager))
		{
			switch (item.Attributes["name"].Value)
			{
			case "Title":
				item.InnerText = title;
				break;
			case "Description":
				item.InnerText = description;
				break;
			case "ClientSideId":
				item.InnerText = clientSideId;
				break;
			}
		}
		return xmlDocument;
	}
}
