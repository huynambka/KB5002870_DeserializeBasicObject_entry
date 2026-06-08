using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E19 RID: 11801
	internal sealed class ClientSideAppCatalogReader
	{
		// Token: 0x17009462 RID: 37986
		// (get) Token: 0x0601C916 RID: 117014 RVA: 0x009C0A4C File Offset: 0x009BEC4C
		private static SPQuery AllWebPartsQuery
		{
			get
			{
				return new SPQuery
				{
					Query = "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith></Where>",
					ViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='087d3e0a-922f-4609-ab41-e89d1675dce7' />",
					RowLimit = 100U,
					ViewFieldsOnly = true
				};
			}
		}

		// Token: 0x0601C917 RID: 117015 RVA: 0x009C0A88 File Offset: 0x009BEC88
		private SPQuery GetWebPartManifestsQuery(string[] cswpIds)
		{
			if (cswpIds == null || cswpIds.Length == 0)
			{
				throw new ArgumentNullException("cswpIds");
			}
			SPQuery spquery = new SPQuery();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where><And>");
			stringBuilder.Append("<BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith>");
			stringBuilder.Append("<In><FieldRef Name='ClientSideId' /><Values>");
			foreach (string text in cswpIds)
			{
				stringBuilder.Append("<Value Type='Text'>");
				stringBuilder.Append(text);
				stringBuilder.Append("</Value>");
			}
			stringBuilder.Append("</Values></In></And></Where>");
			spquery.Query = stringBuilder.ToString();
			spquery.ViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='37736e18-86e0-4d45-ada5-04fb30d33584' />";
			spquery.RowLimit = 100U;
			spquery.ViewFieldsOnly = true;
			return spquery;
		}

		// Token: 0x0601C918 RID: 117016 RVA: 0x009C0C38 File Offset: 0x009BEE38
		internal XmlDocument[] GetAllWebPartXml()
		{
			List<XmlDocument> cswpList = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ClientSideAppCatalogReader_GetAllWebPartXml", TaggingUtilities.ReserveTag(17066018U), TaggingUtilities.ReserveTag(17066019U), TaggingUtilities.ReserveTag(17066048U), SPLogType.Engagement, null))
			{
				this.ExecuteQueryAndProcessResults(ClientSideAppCatalogReader.AllWebPartsQuery, delegate(SPListItemCollection items)
				{
					cswpList = new List<XmlDocument>();
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						try
						{
							string text;
							string text2;
							string text3;
							string text4;
							if (this.TryExtractCommonFields(splistItem, out text, out text2, out text3, out text4))
							{
								string text5 = splistItem[ClientSideAppCatalogReader.WebPartPropertiesXMLFieldIdGuid] as string;
								if (text5 == null)
								{
									text5 = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>MISSING-ERROR-MESSAGE</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">MISSING-TITLE</property>\r\n        <property name=\"Description\" type=\"string\"></property>\r\n        <property name=\"ClientSideWebPartId\" type=\"string\">MISSING-CLIENTSIDEID</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\"></property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>";
								}
								cswpList.Add(this.CreateXmlDocument(text5, text, text2, text3));
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(17066049U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:GetAllWebPartXml:: Error while processing query results. Exception = " + ex.ToString());
						}
					}
				}, spreliabilityMonitor);
			}
			if (cswpList == null)
			{
				return null;
			}
			return cswpList.ToArray();
		}

		// Token: 0x0601C919 RID: 117017 RVA: 0x009C0E24 File Offset: 0x009BF024
		internal Dictionary<string, string> GetWebPartManifests(string[] ids)
		{
			if (ids == null || ids.Length <= 0)
			{
				return null;
			}
			Dictionary<string, string> manifests = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ClientSideAppCatalogReader_GetWebPartManifests", TaggingUtilities.ReserveTag(17066050U), TaggingUtilities.ReserveTag(17066051U), TaggingUtilities.ReserveTag(17066052U), SPLogType.Engagement, null))
			{
				this.ExecuteQueryAndProcessResults(this.GetWebPartManifestsQuery(ids), delegate(SPListItemCollection items)
				{
					manifests = new Dictionary<string, string>();
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						try
						{
							string text;
							string text2;
							string text3;
							string text4;
							if (this.TryExtractCommonFields(splistItem, out text, out text2, out text3, out text4))
							{
								string text5 = splistItem[ClientSideAppCatalogReader.WebPartManifestJsonFieldIdGuid] as string;
								if (string.IsNullOrWhiteSpace(text5))
								{
									throw new ArgumentNullException(("Manifest cannot be null or empty. WebPartId = " + text3 != null) ? text3 : "<NULL>");
								}
								JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
								Dictionary<string, object> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>(text5);
								dictionary["title"] = text;
								dictionary["description"] = text2;
								dictionary["version"] = text4;
								dictionary["id"] = text3;
								manifests[text3] = javaScriptSerializer.Serialize(dictionary);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(17066053U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:GetWebPartManifests:: Error while processing query results. Exception = " + ex.ToString());
						}
					}
				}, spreliabilityMonitor);
			}
			return manifests;
		}

		// Token: 0x0601C91A RID: 117018 RVA: 0x009C0EC0 File Offset: 0x009BF0C0
		private void ExecuteQueryAndProcessResults(SPQuery query, Action<SPListItemCollection> processResultsDelegate, SPReliabilityMonitor monitor)
		{
			try
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems | SPBasePermissions.Open))
				{
					using (SPSite clientSideAppCatalogSite = this.GetClientSideAppCatalogSite())
					{
						SPListItemCollection splistItemCollection = this.RunClientSideAppCatalogQuery(clientSideAppCatalogSite, query);
						if (splistItemCollection != null)
						{
							processResultsDelegate(splistItemCollection);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17066054U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:ExecuteQueryAndProcessResults:: Error while executing the query or processing the results. Exception = " + ex.ToString());
				monitor.UnexpectedFailure(ex, null);
			}
		}

		// Token: 0x0601C91B RID: 117019 RVA: 0x009C0F64 File Offset: 0x009BF164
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

		// Token: 0x0601C91C RID: 117020 RVA: 0x009C0FC0 File Offset: 0x009BF1C0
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
			SPList splist = catalogSite.RootWeb.Lists[new Guid(text)];
			if (splist == null)
			{
				throw new InvalidOperationException(string.Format("Unable to find the ClientSideAppCatalog list in the corporate app catalog. Corporate AppCatalog ID = {0}, Url = {1}, Id = {2}", catalogSite.ID, catalogSite.RootWeb.Url, text));
			}
			SPListItemCollection items = splist.GetItems(query);
			if (items == null || items.Count <= 0)
			{
				ULS.SendTraceTag(17066055U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:RunClientSideAppCatalogQuery:: no results returned. Query = {0}", new object[] { query.Query });
			}
			return items;
		}

		// Token: 0x0601C91D RID: 117021 RVA: 0x009C10A4 File Offset: 0x009BF2A4
		private bool TryExtractCommonFields(SPListItem item, out string title, out string description, out string clientSideId, out string version)
		{
			bool flag = true;
			title = item["Title"] as string;
			if (string.IsNullOrEmpty(title))
			{
				ULS.SendTraceTag(17066056U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:TryExtractCommonFields:: Title empty. Value = {0}", new object[] { (title != null) ? title : "<NULL>" });
				flag = false;
			}
			description = item["Description"] as string;
			clientSideId = item[ClientSideAppCatalogReader.ClientSideIdFieldIdGuid] as string;
			Guid guid;
			if (string.IsNullOrEmpty(clientSideId) || !Guid.TryParse(clientSideId, out guid))
			{
				ULS.SendTraceTag(17066057U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:TryExtractCommonFields:: Invalid ClientSideId. Value = {0}", new object[] { (clientSideId != null) ? clientSideId : "<NULL>" });
				flag = false;
			}
			version = item[ClientSideAppCatalogReader.VersionFieldIdGuid] as string;
			if (string.IsNullOrEmpty(version))
			{
				ULS.SendTraceTag(17066058U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "ClientSideAppCatalogReader:TryExtractCommonFields:: Invalid Version. Value = {0}", new object[] { (version != null) ? version : "<NULL>" });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601C91E RID: 117022 RVA: 0x009C11C0 File Offset: 0x009BF3C0
		private XmlDocument CreateXmlDocument(string cswpXml, string title, string description, string clientSideId)
		{
			XmlDocument xmlDocument2;
			using (StringReader stringReader = new StringReader(cswpXml))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(xmlTextReader);
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
					xmlNamespaceManager.AddNamespace("wp", "http://schemas.microsoft.com/WebPart/v3");
					XmlNode xmlNode = xmlDocument.SelectSingleNode("/webParts/wp:webPart", xmlNamespaceManager);
					XmlNode xmlNode2 = xmlNode.SelectSingleNode("wp:metaData/wp:importErrorMessage", xmlNamespaceManager);
					xmlNode2.InnerText = WebPartPageResource.GetString("ClientSideWebPartXmlLoadError");
					foreach (object obj in xmlNode.SelectNodes("wp:data/wp:properties/wp:property", xmlNamespaceManager))
					{
						XmlNode xmlNode3 = (XmlNode)obj;
						string value = xmlNode3.Attributes["name"].Value;
						string text;
						if ((text = value) != null)
						{
							if (!(text == "Title"))
							{
								if (!(text == "Description"))
								{
									if (text == "ClientSideId")
									{
										xmlNode3.InnerText = clientSideId;
									}
								}
								else
								{
									xmlNode3.InnerText = description;
								}
							}
							else
							{
								xmlNode3.InnerText = title;
							}
						}
					}
					xmlDocument2 = xmlDocument;
				}
			}
			return xmlDocument2;
		}

		// Token: 0x04017CDE RID: 97502
		private const string ClientSideCatalogListId = "ClientSideAppCatalogListId";

		// Token: 0x04017CDF RID: 97503
		private const string TitleField = "Title";

		// Token: 0x04017CE0 RID: 97504
		private const string DescriptionField = "Description";

		// Token: 0x04017CE1 RID: 97505
		private const string ClientSideIdFieldId = "454c9834-e233-487d-8def-3e37c862dd64";

		// Token: 0x04017CE2 RID: 97506
		private const string VersionFieldId = "8258787c-b921-4048-8ce5-fbb6996cfafb";

		// Token: 0x04017CE3 RID: 97507
		private const string WebPartPropertiesXMLFieldId = "087d3e0a-922f-4609-ab41-e89d1675dce7";

		// Token: 0x04017CE4 RID: 97508
		private const string WebPartManifestJsonFieldId = "37736e18-86e0-4d45-ada5-04fb30d33584";

		// Token: 0x04017CE5 RID: 97509
		private const string ClientSideDefinitionContentTypeId = "0x01009A7010AE2D284B2D9CD0F7133FDB35BA";

		// Token: 0x04017CE6 RID: 97510
		private const string ClientSideWebPartContentTypeId = "0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1";

		// Token: 0x04017CE7 RID: 97511
		private const string AllWebPartsQueryPart = "<BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith>";

		// Token: 0x04017CE8 RID: 97512
		private const string AllWebPartsQueryString = "<Where><BeginsWith><FieldRef Name='ContentTypeId'/><Value Type='ContentTypeId'>0x01009A7010AE2D284B2D9CD0F7133FDB35BA0056C15BF9A0E9495C9D83F7BAAD3E98E1</Value></BeginsWith></Where>";

		// Token: 0x04017CE9 RID: 97513
		private const string CommonViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' />";

		// Token: 0x04017CEA RID: 97514
		private const string WebPartXmlQueryViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='087d3e0a-922f-4609-ab41-e89d1675dce7' />";

		// Token: 0x04017CEB RID: 97515
		private const string WebPartManifestQueryViewFields = "<FieldRef Name='Title' /><FieldRef Name='Description' /><FieldRef ID='454c9834-e233-487d-8def-3e37c862dd64' /><FieldRef ID='8258787c-b921-4048-8ce5-fbb6996cfafb' /><FieldRef ID='37736e18-86e0-4d45-ada5-04fb30d33584' />";

		// Token: 0x04017CEC RID: 97516
		private const string ClientSideWebPartXmlDefinition = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<webParts>\r\n  <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n    <metaData>\r\n      <type name=\"Microsoft.SharePoint.WebPartPages.ClientSideWebPart, Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n      <importErrorMessage>MISSING-ERROR-MESSAGE</importErrorMessage>\r\n    </metaData>\r\n    <data>\r\n      <properties>\r\n        <property name=\"Title\" type=\"string\">MISSING-TITLE</property>\r\n        <property name=\"Description\" type=\"string\"></property>\r\n        <property name=\"ClientSideWebPartId\" type=\"string\">MISSING-CLIENTSIDEID</property>\r\n        <property name=\"ClientSideWebPartData\" type=\"string\"></property>\r\n      </properties>\r\n    </data>\r\n  </webPart>\r\n</webParts>";

		// Token: 0x04017CED RID: 97517
		private const int MaxQueryRowLimit = 100;

		// Token: 0x04017CEE RID: 97518
		private static Guid ClientSideIdFieldIdGuid = new Guid("454c9834-e233-487d-8def-3e37c862dd64");

		// Token: 0x04017CEF RID: 97519
		private static Guid VersionFieldIdGuid = new Guid("8258787c-b921-4048-8ce5-fbb6996cfafb");

		// Token: 0x04017CF0 RID: 97520
		private static Guid WebPartPropertiesXMLFieldIdGuid = new Guid("087d3e0a-922f-4609-ab41-e89d1675dce7");

		// Token: 0x04017CF1 RID: 97521
		private static Guid WebPartManifestJsonFieldIdGuid = new Guid("37736e18-86e0-4d45-ada5-04fb30d33584");
	}
}
