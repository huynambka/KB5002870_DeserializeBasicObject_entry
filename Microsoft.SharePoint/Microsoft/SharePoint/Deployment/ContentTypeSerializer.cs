using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001769 RID: 5993
	internal class ContentTypeSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F835 RID: 63541 RVA: 0x0060E808 File Offset: 0x0060CA08
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
			{
				return null;
			}
			string @string = info.GetString("ContentType");
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				Guid guid = new Guid(xmlTextReader.GetAttribute("ParentWebId"));
				string attribute = xmlTextReader.GetAttribute("Scope");
				string attribute2 = xmlTextReader.GetAttribute("ListId");
				string attribute3 = xmlTextReader.GetAttribute("Name");
				string attribute4 = xmlTextReader.GetAttribute("NextChildByte");
				byte b = 0;
				if (!string.IsNullOrEmpty(attribute4))
				{
					b = byte.Parse(attribute4, CultureInfo.InvariantCulture);
					if (b < 0)
					{
						b = 0;
					}
				}
				bool flag = false;
				SPContentType spcontentType;
				if (attribute2 != null)
				{
					Guid guid2 = new Guid(attribute2);
					SPList targetList = this.GetTargetList(guid2, guid, attribute, attribute3);
					flag = base.ImportObjectManager.IsSystemObject(guid2, SPObjectType.List);
					if (!SecurityCheck.OnContentTypeImport(base.ImportContext, targetList))
					{
						return null;
					}
					if (targetList == null)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot find list with ID {0}.", new object[] { guid2 }));
						return null;
					}
					spcontentType = new SPContentType();
					spcontentType.List = targetList;
					spcontentType.Web = targetList.ParentWeb;
					spcontentType.Load(xmlTextReader);
				}
				else
				{
					SPWeb parentWeb = this.GetParentWeb(guid, attribute, attribute3);
					if (!SecurityCheck.OnContentTypeImport(base.ImportContext, parentWeb))
					{
						return null;
					}
					spcontentType = new SPContentType();
					spcontentType.Web = parentWeb;
					spcontentType.Load(xmlTextReader);
				}
				if (b > spcontentType.NextChildByte || b == 0)
				{
					spcontentType.NextChildByte = b;
				}
				try
				{
					bool flag2;
					SPContentType spcontentType2 = ContentTypeSerializer.ProcessContentType(spcontentType, @string, base.ImportObjectManager, flag, out flag2);
					this.UpdateEventReceivers(spcontentType2, @string, context, selector, flag2);
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != 183 && ex.ErrorCode != -2146232832 && ex.ErrorCode != 327754)
					{
						throw;
					}
				}
			}
			return null;
		}

		// Token: 0x0600F836 RID: 63542 RVA: 0x0060EA5C File Offset: 0x0060CC5C
		internal static SPContentType ProcessContentType(SPContentType sourceContentType, string contentTypeXml, ImportObjectManager importObjectManager, bool IsParentSystemObject)
		{
			bool flag;
			return ContentTypeSerializer.ProcessContentType(sourceContentType, contentTypeXml, importObjectManager, IsParentSystemObject, out flag);
		}

		// Token: 0x0600F837 RID: 63543 RVA: 0x0060EA74 File Offset: 0x0060CC74
		private static SPContentType ProcessContentType(SPContentType sourceContentType, string contentTypeXml, ImportObjectManager importObjectManager, bool IsParentSystemObject, out bool needPushdown)
		{
			SPContentType spcontentType = ContentTypeSerializer.GetContentType(sourceContentType, importObjectManager, IsParentSystemObject);
			if (spcontentType == null)
			{
				spcontentType = ContentTypeSerializer.CreateContentType(sourceContentType);
				ContentTypeSerializer.UpdateContentTypeFields(sourceContentType, spcontentType, contentTypeXml, importObjectManager);
				needPushdown = false;
			}
			else
			{
				ContentTypeSerializer.UpdateContentType(sourceContentType, spcontentType, contentTypeXml, importObjectManager, out needPushdown);
			}
			return spcontentType;
		}

		// Token: 0x0600F838 RID: 63544 RVA: 0x0060EAB4 File Offset: 0x0060CCB4
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			SPExportSettings settings = ((ExportStreamingContext)context.Context).Settings;
			ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
			SPSite site = ((ExportStreamingContext)context.Context).Site;
			DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
			SPWeb web = objectManager.GetWeb(exportObject.ParentWebId);
			Guid guid = Guid.Empty;
			if (web == null || !SecurityCheck.OnContentTypeExport((ExportStreamingContext)context.Context, web))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			if (!(dataRow.ItemArray[5] is DBNull))
			{
				guid = (Guid)dataRow.ItemArray[5];
			}
			SPContentTypeId spcontentTypeId = new SPContentTypeId(dataRow.ItemArray[3] as byte[]);
			SPContentType spcontentType = null;
			if (guid == Guid.Empty)
			{
				spcontentType = web.ContentTypes[spcontentTypeId];
				if (spcontentType != null)
				{
					spcontentType = spcontentType.NotLocalizedContentType;
				}
			}
			else
			{
				spcontentType = web.Lists[guid].ContentTypes[spcontentTypeId];
			}
			if (spcontentType == null)
			{
				settings.Logger.Log(DeploymentLogSeverity.Warning, spcontentTypeId.ToString() + " - " + SPResource.GetString("ItemGone", new object[0]));
				exportObject.IgnoreForExport = true;
				return;
			}
			info.AddValue("ID", spcontentType.Id.ToString());
			info.AddValue("ParentWebId", web.ID.ToString());
			if (guid != Guid.Empty)
			{
				info.AddValue("ListId", guid.ToString());
			}
			if (CultureInfo.CurrentUICulture == web.UICulture)
			{
				info.AddValue("Name", spcontentType.Name);
				info.AddValue("Group", spcontentType.Group);
				info.AddValue("Description", spcontentType.Description);
			}
			else
			{
				using (new ThreadCultureScope(web))
				{
					info.AddValue("Name", spcontentType.Name);
					info.AddValue("Group", spcontentType.Group);
					info.AddValue("Description", spcontentType.Description);
				}
			}
			if (spcontentType.Hidden)
			{
				info.AddValue("Hidden", "TRUE");
			}
			info.AddValue("NewDocumentControl", spcontentType.NewDocumentControl);
			info.AddValue("RequireClientRenderingOnNew", spcontentType.RequireClientRenderingOnNew ? "TRUE" : "FALSE");
			info.AddValue("Scope", spcontentType.Scope);
			if (spcontentType.Sealed)
			{
				info.AddValue("Sealed", "TRUE");
			}
			if (spcontentType.ReadOnly)
			{
				info.AddValue("ReadOnly", "TRUE");
			}
			if (spcontentType.HasLocs)
			{
				info.AddValue("Locs", "1");
			}
			if (spcontentType.FeatureId != Guid.Empty)
			{
				info.AddValue("FeatureId", spcontentType.FeatureId.ToString("B"));
			}
			info.AddValue("Version", spcontentType.Version.ToString(SPCodeReader.FormatProvider));
			info.AddValue("NextChildByte", spcontentType.NextChildByte);
			if (spcontentType.FolderPath.DecodedUrl.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
				{
					xmlTextWriter.WriteStartElement("Folder");
					xmlTextWriter.WriteAttributeString("TargetName", spcontentType.FolderPath.DecodedUrl);
					xmlTextWriter.WriteEndElement();
				}
				info.AddValue("Folder", new XmlString(stringBuilder.ToString(), XmlStringType.Element), typeof(XmlString));
			}
			if (spcontentType.TemplatePath.Length > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				using (XmlTextWriter xmlTextWriter2 = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture)))
				{
					xmlTextWriter2.WriteStartElement("DocumentTemplate");
					xmlTextWriter2.WriteAttributeString("TargetName", spcontentType.TemplatePath);
					xmlTextWriter2.WriteEndElement();
				}
				info.AddValue("Template", new XmlString(stringBuilder2.ToString(), XmlStringType.Element), typeof(XmlString));
			}
			if (guid != Guid.Empty)
			{
				info.AddValue("Fields", new XmlString(spcontentType.Fields.SchemaXmlWithResourceTokens, XmlStringType.Element), typeof(XmlString));
				ContentTypeSerializer.ParseLookups(spcontentType, objectManager);
			}
			StringBuilder stringBuilder3 = new StringBuilder();
			using (XmlTextWriter xmlTextWriter3 = new XmlTextWriter(new StringWriter(stringBuilder3, CultureInfo.InvariantCulture)))
			{
				spcontentType.FieldLinks.Save(xmlTextWriter3);
				if (spcontentType.XmlDocuments.Count > 0)
				{
					spcontentType.XmlDocuments.Save(xmlTextWriter3);
				}
			}
			info.AddValue("XmlDocuments", new XmlString(stringBuilder3.ToString(), XmlStringType.Element), typeof(XmlString));
			if (guid == Guid.Empty)
			{
				info.AddValue("EventReceivers", spcontentType.EventReceivers, typeof(SPEventReceiverDefinitionCollection));
			}
		}

		// Token: 0x0600F839 RID: 63545 RVA: 0x0060F034 File Offset: 0x0060D234
		private static void ParseLookups(SPContentType contentType, ExportObjectManager objectManager)
		{
			foreach (object obj in contentType.Fields)
			{
				SPField spfield = (SPField)obj;
				if (ImportObjectManager.IsLookupField(spfield))
				{
					string lookupList = ((SPFieldLookup)spfield).LookupList;
					if (!string.IsNullOrEmpty(lookupList) && ContentTypeSerializer.IsPossibleListGuidLookup(lookupList))
					{
						Guid guid = new Guid(lookupList);
						if (!objectManager.LookupListMap.ContainsKey(guid))
						{
							string text = null;
							if (objectManager.ListToRootFolderMap.ContainsKey(guid))
							{
								text = objectManager.ListToRootFolderMap[guid];
							}
							objectManager.LookupListMap.Add(guid, new DeploymentLookupList(guid, text, text != null));
						}
					}
				}
			}
		}

		// Token: 0x0600F83A RID: 63546 RVA: 0x0060F104 File Offset: 0x0060D304
		private SPList GetTargetList(Guid listId, Guid parentWebId, string scope, string contentTypeName)
		{
			SPList splist = null;
			if (base.ImportSettings.RetainObjectIdentity)
			{
				if (base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web))
				{
					scope = base.ImportObjectManager.SystemObjectMap[parentWebId].Url;
				}
				SPWeb parentWeb = this.GetParentWeb(parentWebId, scope, contentTypeName);
				if (base.ImportObjectManager.IsSystemObject(listId, SPObjectType.List))
				{
					string url = base.ImportObjectManager.SystemObjectMap[listId].Url;
					splist = this.GetListByUrl(url);
				}
				else
				{
					splist = base.ImportObjectManager.GetList(parentWeb, listId);
				}
			}
			else
			{
				bool flag = false;
				foreach (KeyValuePair<Guid, SPImportObject> keyValuePair in base.ImportObjectManager.RootObjectMap)
				{
					SPImportObject value = keyValuePair.Value;
					if (value.Type == SPDeploymentObjectType.ListItem && value.ParentId == listId)
					{
						splist = this.GetListByUrl(value.TargetParentUrl);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					splist = this.GetListByUrl(base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(scope));
				}
			}
			return splist;
		}

		// Token: 0x0600F83B RID: 63547 RVA: 0x0060F22C File Offset: 0x0060D42C
		private SPList GetListByUrl(string parentUrl)
		{
			SPWeb spweb = null;
			SPList splist = null;
			spweb = base.ImportObjectManager.GetParentWeb(parentUrl, typeof(SPFolder));
			if (spweb == null)
			{
				spweb = base.ImportObjectManager.CurrentWeb;
				if (!parentUrl.StartsWith(spweb.ServerRelativeUrl))
				{
					parentUrl = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentUrl);
				}
				else if (spweb.IsRootWeb)
				{
					try
					{
						parentUrl = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentUrl);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			SPFolder folder = spweb.GetFolder(parentUrl);
			Guid parentListId = folder.ParentListId;
			if (parentListId != Guid.Empty)
			{
				splist = base.ImportObjectManager.GetList(spweb, parentListId);
			}
			return splist;
		}

		// Token: 0x0600F83C RID: 63548 RVA: 0x0060F2D8 File Offset: 0x0060D4D8
		private SPWeb GetParentWeb(Guid parentWebId, string parentWebUrl, string contentTypeName)
		{
			string text = null;
			SPWeb spweb;
			if (!base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
			}
			else
			{
				spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
				if (spweb == null)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
					spweb = base.ImportObjectManager.GetWeb(text);
				}
			}
			if (spweb == null)
			{
				string @string = SPResource.GetString("ContentTypeObject", new object[0]);
				if (text == null)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
				}
				SPImportObject spimportObject = new SPImportObject();
				spimportObject.SourceUrl = contentTypeName;
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[] { @string, contentTypeName, text }));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, spimportObject, ex, false);
				throw ex;
			}
			return spweb;
		}

		// Token: 0x0600F83D RID: 63549 RVA: 0x0060F3C8 File Offset: 0x0060D5C8
		private static SPContentType GetContentType(SPContentType sourceContentType, ImportObjectManager importObjectManager, bool isParentSystemObject)
		{
			SPContentTypeCollection spcontentTypeCollection;
			if (sourceContentType.List == null)
			{
				spcontentTypeCollection = sourceContentType.Web.AvailableContentTypes;
			}
			else
			{
				spcontentTypeCollection = sourceContentType.List.ContentTypes;
			}
			SPContentType spcontentType = spcontentTypeCollection[sourceContentType.Id];
			if (spcontentType == null && (!importObjectManager.ImportSettings.RetainObjectIdentity || isParentSystemObject))
			{
				spcontentType = spcontentTypeCollection[sourceContentType.Name];
				if (spcontentType == null && sourceContentType.List != null)
				{
					SPContentTypeId spcontentTypeId = spcontentTypeCollection.BestMatch(sourceContentType.Id);
					if (spcontentTypeId.Parent == sourceContentType.Id.Parent)
					{
						spcontentType = spcontentTypeCollection[spcontentTypeId];
					}
					else
					{
						spcontentType = null;
					}
				}
			}
			return spcontentType;
		}

		// Token: 0x0600F83E RID: 63550 RVA: 0x0060F469 File Offset: 0x0060D669
		private static SPContentType CreateContentType(SPContentType sourceContentType)
		{
			if (sourceContentType.List != null)
			{
				sourceContentType.List.ContentTypes.AddContentType(sourceContentType, false, false, true);
			}
			else
			{
				sourceContentType.Web.ContentTypes.AddContentType(sourceContentType, false, false, true);
			}
			return sourceContentType;
		}

		// Token: 0x0600F83F RID: 63551 RVA: 0x0060F4A0 File Offset: 0x0060D6A0
		private static void UpdateContentType(SPContentType sourceContentType, SPContentType targetContentType, string contentTypeXml, ImportObjectManager importObjectManager, out bool pushDownChanges)
		{
			pushDownChanges = false;
			if (sourceContentType.List == null)
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.MoveToContent();
					string attribute = xmlTextReader.GetAttribute("PushDownChanges");
					if (attribute != null)
					{
						pushDownChanges = bool.Parse(attribute);
					}
				}
			}
			bool flag = false;
			flag = ContentTypeSerializer.UpdateContentTypeMetaData(sourceContentType, targetContentType, contentTypeXml, pushDownChanges, importObjectManager) || flag;
			flag = ContentTypeSerializer.UpdateContentTypeFieldLinks(sourceContentType, targetContentType, contentTypeXml, pushDownChanges) || flag;
			if (sourceContentType.List != null)
			{
				flag = ContentTypeSerializer.UpdateContentTypeFields(sourceContentType, targetContentType, contentTypeXml, importObjectManager) || flag;
			}
			if (sourceContentType.List != null && flag)
			{
				targetContentType.List.ContentTypes.RefreshListVersion();
				targetContentType.List.ContentTypes.UpdateContentType(targetContentType, true);
				return;
			}
			targetContentType.SchemaXmlWithResourceTokens = string.Empty;
			targetContentType.UpdateOnWeb(pushDownChanges, true, true, sourceContentType.NextChildByte == 0);
		}

		// Token: 0x0600F840 RID: 63552 RVA: 0x0060F594 File Offset: 0x0060D794
		private static bool UpdateContentTypeMetaData(SPContentType sourceContentType, SPContentType targetContentType, string contentTypeXml, bool pushDownChanges, ImportObjectManager importObjectManager)
		{
			bool flag = false;
			if (!importObjectManager.ImportSettings.SkipContentTypeMetaDataNameUpdate)
			{
				if (CultureInfo.CurrentUICulture == targetContentType.Web.UICulture)
				{
					if (targetContentType.Name != sourceContentType.Name)
					{
						targetContentType.Name = sourceContentType.Name;
						flag = true;
					}
					if (targetContentType.Description != sourceContentType.Description)
					{
						targetContentType.Description = sourceContentType.Description;
						flag = true;
					}
				}
				else
				{
					using (new ThreadCultureScope(targetContentType.Web))
					{
						if (targetContentType.Name != sourceContentType.Name)
						{
							targetContentType.Name = sourceContentType.Name;
							flag = true;
						}
						if (targetContentType.Description != sourceContentType.Description)
						{
							targetContentType.Description = sourceContentType.Description;
							flag = true;
						}
					}
				}
			}
			if (targetContentType.Group != sourceContentType.Group)
			{
				targetContentType.Group = sourceContentType.Group;
			}
			if (targetContentType.ReadOnly != sourceContentType.ReadOnly)
			{
				targetContentType.ReadOnly = sourceContentType.ReadOnly;
			}
			if (targetContentType.Hidden != sourceContentType.Hidden)
			{
				targetContentType.Hidden = sourceContentType.Hidden;
			}
			if (targetContentType.DocumentTemplate != sourceContentType.DocumentTemplate)
			{
				targetContentType.DocumentTemplate = sourceContentType.DocumentTemplate;
				flag = true;
			}
			SPResourcePath spresourcePath = null;
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.ReadToDescendant("Folder");
				if (xmlTextReader.Name == "Folder" && xmlTextReader.MoveToAttribute("TargetName"))
				{
					spresourcePath = SPResourcePath.FromDecodedUrl(xmlTextReader.Value);
				}
			}
			if (!SPResourcePath.IsNullOrEmpty(spresourcePath) && targetContentType.FolderPath != spresourcePath)
			{
				targetContentType.SetResourceFolder(spresourcePath);
			}
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(contentTypeXml)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader2.MoveToContent();
				xmlTextReader2.ReadToDescendant("XmlDocuments");
				if (xmlTextReader2.Name == "XmlDocuments")
				{
					if (!pushDownChanges)
					{
						targetContentType.XmlDocuments.Load(xmlTextReader2);
					}
					else
					{
						SPXmlDocumentCollection spxmlDocumentCollection = new SPXmlDocumentCollection();
						spxmlDocumentCollection.Parent = targetContentType;
						spxmlDocumentCollection.Load(xmlTextReader2);
						List<string> list = new List<string>();
						XmlDocument xmlDocument = null;
						foreach (object obj in targetContentType.XmlDocuments)
						{
							string text = (string)obj;
							xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(text)))
							{
								xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader3);
							}
							string namespaceURI = xmlDocument.DocumentElement.NamespaceURI;
							if (!namespaceURI.Equals(SPEventReceiverDefinitionCollection.NameSpace, StringComparison.OrdinalIgnoreCase))
							{
								if (!spxmlDocumentCollection.Contains(namespaceURI))
								{
									list.Add(namespaceURI);
								}
								else if (!string.Equals(spxmlDocumentCollection[namespaceURI], targetContentType.XmlDocuments[namespaceURI], StringComparison.Ordinal))
								{
									list.Add(namespaceURI);
								}
							}
						}
						foreach (string text2 in list)
						{
							targetContentType.XmlDocuments.Delete(text2);
							flag = true;
						}
						foreach (object obj2 in spxmlDocumentCollection)
						{
							string text3 = (string)obj2;
							xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader4 = new XmlTextReader(new StringReader(text3)))
							{
								xmlTextReader4.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader4);
							}
							if (!xmlDocument.DocumentElement.NamespaceURI.Equals(SPEventReceiverDefinitionCollection.NameSpace, StringComparison.OrdinalIgnoreCase) && !targetContentType.XmlDocuments.Contains(xmlDocument.DocumentElement.NamespaceURI))
							{
								targetContentType.XmlDocuments.Add(xmlDocument);
								flag = true;
							}
						}
					}
				}
			}
			using (XmlTextReader xmlTextReader5 = new XmlTextReader(new StringReader(contentTypeXml)))
			{
				xmlTextReader5.MoveToContent();
				xmlTextReader5.ReadToDescendant("XmlDocuments");
				if (xmlTextReader5.Name == "XmlDocuments")
				{
					SPXmlDocumentCollection spxmlDocumentCollection2 = new SPXmlDocumentCollection();
					spxmlDocumentCollection2.Parent = targetContentType;
					spxmlDocumentCollection2.Load(xmlTextReader5);
					XmlDocument xmlDocument2 = null;
					foreach (object obj3 in spxmlDocumentCollection2)
					{
						string text4 = (string)obj3;
						xmlDocument2 = new XmlDocument();
						using (XmlTextReader xmlTextReader6 = new XmlTextReader(new StringReader(text4)))
						{
							xmlTextReader6.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument2.Load(xmlTextReader6);
						}
						if (!targetContentType.XmlDocuments.Contains(xmlDocument2.DocumentElement.NamespaceURI))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						foreach (object obj4 in targetContentType.XmlDocuments)
						{
							string text5 = (string)obj4;
							xmlDocument2 = new XmlDocument();
							using (XmlTextReader xmlTextReader7 = new XmlTextReader(new StringReader(text5)))
							{
								xmlTextReader7.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument2.Load(xmlTextReader7);
							}
							string namespaceURI2 = xmlDocument2.DocumentElement.NamespaceURI;
							if (!spxmlDocumentCollection2.Contains(namespaceURI2))
							{
								flag = true;
								break;
							}
							if (!string.Equals(spxmlDocumentCollection2[namespaceURI2], targetContentType.XmlDocuments[namespaceURI2], StringComparison.Ordinal))
							{
								flag = true;
								break;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0600F841 RID: 63553 RVA: 0x0060FC78 File Offset: 0x0060DE78
		private static bool UpdateContentTypeFieldLinks(SPContentType sourceContentType, SPContentType targetContentType, string contentTypeXml, bool pushDownChanges)
		{
			bool flag = false;
			XmlTextReader xmlTextReader = null;
			try
			{
				xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				xmlTextReader.ReadToDescendant("Fields");
				if (xmlTextReader.Name == "Fields")
				{
					xmlTextReader.ReadToNextSibling("FieldRefs");
				}
				else
				{
					xmlTextReader.Close();
					xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.MoveToContent();
					xmlTextReader.ReadToDescendant("FieldRefs");
				}
				if (xmlTextReader.Name == "FieldRefs")
				{
					if (!pushDownChanges)
					{
						targetContentType.FieldLinks.Load(xmlTextReader);
					}
					else
					{
						SPFieldLinkCollection spfieldLinkCollection = new SPFieldLinkCollection();
						spfieldLinkCollection.Parent = targetContentType;
						spfieldLinkCollection.Load(xmlTextReader);
						List<Guid> list = new List<Guid>();
						foreach (object obj in targetContentType.FieldLinks)
						{
							SPFieldLink spfieldLink = (SPFieldLink)obj;
							SPFieldLink spfieldLink2 = null;
							if (!spfieldLinkCollection.Exists(spfieldLink.Id, out spfieldLink2))
							{
								list.Add(spfieldLink.Id);
							}
							else if (!string.Equals(spfieldLink.SchemaXml, spfieldLink2.SchemaXml, StringComparison.Ordinal))
							{
								list.Add(spfieldLink.Id);
							}
						}
						foreach (Guid guid in list)
						{
							targetContentType.FieldLinks.Delete(guid);
							flag = true;
						}
						int num = 0;
						string[] array = new string[spfieldLinkCollection.Count];
						bool flag2 = false;
						foreach (object obj2 in spfieldLinkCollection)
						{
							SPFieldLink spfieldLink3 = (SPFieldLink)obj2;
							array[num++] = spfieldLink3.Name;
							SPFieldLink spfieldLink4 = null;
							if (!targetContentType.FieldLinks.Exists(spfieldLink3.Id, out spfieldLink4))
							{
								targetContentType.FieldLinks.Add(spfieldLink3);
								flag = true;
								flag2 = true;
							}
						}
						ULS.SendTraceTag(7612116U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "reOrderFieldLinks value is '{0}' after checking for new fields.", new object[] { flag2 }));
						for (int i = 0; i < array.Length; i++)
						{
							if (!string.Equals(array[i], targetContentType.FieldLinks[i].Name, StringComparison.OrdinalIgnoreCase))
							{
								flag2 = true;
								break;
							}
						}
						ULS.SendTraceTag(7612117U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "reOrderFieldLinks value is '{0}' after checking fields order.", new object[] { flag2 }));
						if (flag2)
						{
							ULS.SendTraceTag(7612118U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Reordering fields of target content type.");
							targetContentType.FieldLinks.Reorder(array);
						}
					}
				}
			}
			finally
			{
				if (xmlTextReader != null)
				{
					xmlTextReader.Close();
				}
			}
			try
			{
				xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml));
				xmlTextReader.MoveToContent();
				xmlTextReader.ReadToDescendant("Fields");
				if (xmlTextReader.Name == "Fields")
				{
					xmlTextReader.Skip();
				}
				else
				{
					xmlTextReader.Close();
					xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml));
					xmlTextReader.MoveToContent();
					xmlTextReader.ReadToDescendant("FieldRefs");
				}
				if (xmlTextReader.Name == "FieldRefs")
				{
					SPFieldLinkCollection spfieldLinkCollection2 = new SPFieldLinkCollection();
					spfieldLinkCollection2.Parent = targetContentType;
					spfieldLinkCollection2.Load(xmlTextReader);
					XmlDocument xmlDocument = new XmlDocument();
					XmlDocument xmlDocument2 = new XmlDocument();
					foreach (object obj3 in spfieldLinkCollection2)
					{
						SPFieldLink spfieldLink5 = (SPFieldLink)obj3;
						SPFieldLink spfieldLink6 = null;
						if (!targetContentType.FieldLinks.Exists(spfieldLink5.Id, out spfieldLink6))
						{
							flag = true;
							break;
						}
						using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(spfieldLink5.SchemaXml)))
						{
							xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader2);
						}
						using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(spfieldLink6.SchemaXml)))
						{
							xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument2.Load(xmlTextReader3);
						}
						if (!XmlComparer.CompareElements(xmlDocument.DocumentElement, xmlDocument2.DocumentElement))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						foreach (object obj4 in targetContentType.FieldLinks)
						{
							SPFieldLink spfieldLink7 = (SPFieldLink)obj4;
							SPFieldLink spfieldLink8 = null;
							if (!spfieldLinkCollection2.Exists(spfieldLink7.Id, out spfieldLink8))
							{
								flag = true;
								break;
							}
							using (XmlTextReader xmlTextReader4 = new XmlTextReader(new StringReader(spfieldLink7.SchemaXml)))
							{
								xmlTextReader4.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader4);
							}
							using (XmlTextReader xmlTextReader5 = new XmlTextReader(new StringReader(spfieldLink8.SchemaXml)))
							{
								xmlTextReader5.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument2.Load(xmlTextReader5);
							}
							if (!XmlComparer.CompareElements(xmlDocument.DocumentElement, xmlDocument2.DocumentElement))
							{
								flag = true;
								break;
							}
						}
					}
				}
			}
			finally
			{
				if (xmlTextReader != null)
				{
					xmlTextReader.Close();
				}
			}
			return flag;
		}

		// Token: 0x0600F842 RID: 63554 RVA: 0x006102C8 File Offset: 0x0060E4C8
		private static bool UpdateContentTypeFields(SPContentType sourceContentType, SPContentType targetContentType, string contentTypeXml, ImportObjectManager importObjectManager)
		{
			bool flag = false;
			string text = null;
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				xmlTextReader.ReadToDescendant("Fields");
				if (xmlTextReader.Name != "Fields")
				{
					return flag;
				}
				text = xmlTextReader.ReadOuterXml();
			}
			SPFieldCollection spfieldCollection = null;
			SPFieldCollection fields = targetContentType.Fields;
			List<Guid> list = new List<Guid>();
			foreach (object obj in fields)
			{
				SPField spfield = (SPField)obj;
				string text2 = spfield.GetCustomProperty("TextField") as string;
				Guid guid;
				if (!string.IsNullOrEmpty(text2) && SPUtility.TryParseGuid(text2, out guid))
				{
					list.Add(guid);
				}
			}
			bool flag2 = false;
			if (sourceContentType.List != null)
			{
				spfieldCollection = sourceContentType.List.Fields;
			}
			else
			{
				spfieldCollection = sourceContentType.Web.Fields;
				flag2 = true;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader2);
			}
			foreach (object obj2 in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				XmlNodeList xmlNodeList = xmlNode.SelectNodes(string.Format(CultureInfo.InvariantCulture, "//{0}[. = '{1}']/parent::node()/{2}", new object[] { "Name", "TextField", "Value" }));
				Guid guid2;
				if (xmlNodeList.Count > 0 && SPUtility.TryParseGuid(xmlNodeList[0].InnerText, out guid2) && !list.Contains(guid2))
				{
					list.Add(guid2);
				}
			}
			foreach (object obj3 in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj3;
				XmlAttribute xmlAttribute = xmlNode2.Attributes["Version"];
				if (xmlAttribute != null)
				{
					xmlNode2.Attributes.Remove(xmlAttribute);
				}
				if (ContentTypeSerializer.FixLookupFieldSchema(xmlNode2, targetContentType, importObjectManager))
				{
					Guid guid3 = new Guid(SPGlobal.GetNamedStringItem(xmlNode2, "ID"));
					SPField spfield2;
					if (!flag2)
					{
						spfield2 = spfieldCollection.GetFieldById(guid3, false);
					}
					else
					{
						spfield2 = FieldTemplateSerializer.GetField(guid3, sourceContentType.Web);
					}
					SPField fieldById = fields.GetFieldById(guid3, false);
					if (spfield2 == null)
					{
						SPAddFieldOptions spaddFieldOptions = SPAddFieldOptions.AddFieldInternalNameHint;
						if (targetContentType.FieldLinks[guid3] != null)
						{
							spaddFieldOptions |= SPAddFieldOptions.AddToNoContentType;
						}
						if (sourceContentType.List == null)
						{
							targetContentType.Web.Fields.AddFieldAsXmlInternal(xmlNode2.OuterXml, false, spaddFieldOptions, true, true);
							continue;
						}
						try
						{
							targetContentType.List.Fields.AddFieldAsXml(xmlNode2.OuterXml, false, spaddFieldOptions);
							flag = true;
							continue;
						}
						catch (SPException ex)
						{
							if (ex.ErrorCode == -2130575273 || ex.ErrorCode == -2130575270 || ex.ErrorCode == -2130575295)
							{
								importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Formula may contain an invalid column. Please check formula in list {0} is correct.", new object[] { targetContentType.Web.RootFolder.ServerRelativeUrl }));
								targetContentType.Web.Request.SetVar(targetContentType.Web.Url, "IgnoreInvalidFormula", "TRUE");
								targetContentType.List.Fields.AddFieldAsXml(xmlNode2.OuterXml, false, spaddFieldOptions);
								targetContentType.Web.Request.SetVar(targetContentType.Web.Url, "IgnoreInvalidFormula", null);
								continue;
							}
							throw;
						}
					}
					SPField spfield3 = spfield2;
					if (fieldById != null)
					{
						spfield2 = fieldById;
					}
					if (SPBuiltInFieldId.Contains(spfield2.Id))
					{
						if (XmlComparer.CompareElements(xmlNode2, spfield2.Node))
						{
							continue;
						}
						if (spfield2.Id == SPBuiltInFieldId.ContentType)
						{
							XmlNode xmlNode3 = xmlNode2.Attributes["Type"];
							if (xmlNode3 == null || spfield2.TypeAsString != xmlNode3.Value)
							{
								continue;
							}
						}
					}
					xmlAttribute = xmlNode2.Attributes["Hidden"];
					if (xmlAttribute != null)
					{
						bool flag3 = xmlNode2.Attributes["Hidden"].Value == "TRUE";
						if (flag3 && !list.Contains(spfield2.Id))
						{
							xmlNode2.Attributes.Remove(xmlAttribute);
						}
					}
					flag = importObjectManager.UpdateFieldSchema(xmlNode2, spfield3) || flag;
				}
			}
			return flag;
		}

		// Token: 0x0600F843 RID: 63555 RVA: 0x00610830 File Offset: 0x0060EA30
		internal static bool IsPossibleListGuidLookup(string value)
		{
			if (string.IsNullOrEmpty(value) || string.Compare(value, "Docs", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "Self", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "UserInfo", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(value, "Solutions", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return false;
			}
			try
			{
				new Guid(value);
			}
			catch (FormatException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600F844 RID: 63556 RVA: 0x006108A0 File Offset: 0x0060EAA0
		private static bool FixLookupFieldSchema(XmlNode fieldNode, SPContentType contentType, ImportObjectManager importObjectManager)
		{
			bool flag = false;
			if (fieldNode.Name == "FieldRef")
			{
				return !flag;
			}
			if (ImportObjectManager.IsLookupField(fieldNode))
			{
				string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "List");
				if (!ContentTypeSerializer.IsPossibleListGuidLookup(namedStringItem))
				{
					return true;
				}
				Guid guid = new Guid(namedStringItem);
				Guid lookupWebId = ContentTypeSerializer.GetLookupWebId(fieldNode, contentType);
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				if (importObjectManager.CheckLookupListExists(guid, lookupWebId, ref empty, ref empty2))
				{
					if (!importObjectManager.ImportSettings.RetainObjectIdentity || importObjectManager.IsSystemObject(guid, SPObjectType.List) || importObjectManager.IsSystemObject(lookupWebId, SPObjectType.Web))
					{
						ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, namedStringItem, empty, empty2);
					}
				}
				else
				{
					string namedStringItem2 = SPGlobal.GetNamedStringItem(fieldNode, "Name");
					Guid guid2 = ((contentType.Web != null) ? contentType.Web.ID : contentType.List.ParentWeb.ID);
					Guid guid3 = ((contentType.List != null) ? contentType.List.ID : Guid.Empty);
					ContentTypeLookupField contentTypeLookupField = new ContentTypeLookupField(guid2, guid3, contentType.Id, guid, namedStringItem2, fieldNode);
					importObjectManager.AddBrokenLookup(contentType.Id, namedStringItem2, contentTypeLookupField);
					flag = true;
				}
			}
			return !flag;
		}

		// Token: 0x0600F845 RID: 63557 RVA: 0x006109C4 File Offset: 0x0060EBC4
		private static Guid GetLookupWebId(XmlNode fieldNode, SPContentType contentType)
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(fieldNode, "WebId");
			Guid guid = Guid.Empty;
			if (!string.IsNullOrEmpty(namedStringItem))
			{
				guid = new Guid(namedStringItem);
			}
			if (guid == Guid.Empty)
			{
				if (contentType.Web != null)
				{
					guid = contentType.Web.ID;
				}
				else
				{
					guid = contentType.List.ParentWeb.ID;
				}
			}
			return guid;
		}

		// Token: 0x0600F846 RID: 63558 RVA: 0x00610A28 File Offset: 0x0060EC28
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			SPWeb parentWeb = this.GetParentWeb(deployObject.ParentWebId, deployObject.ParentWebUrl, deployObject.Url);
			SPContentType spcontentType = parentWeb.ContentTypes[deployObject.ContentTypeId];
			if (spcontentType != null)
			{
				try
				{
					parentWeb.ContentTypes.Delete(deployObject.ContentTypeId);
					return;
				}
				catch (Exception ex)
				{
					base.ImportObjectManager.AddToBeDeleted(new ContentTypeLookupField(parentWeb.ID, Guid.Empty, deployObject.ContentTypeId));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, ex.Message);
					return;
				}
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
			{
				SPResource.GetString("ContentTypeObject", new object[0]),
				deployObject.ContentTypeId.ToString()
			}));
		}

		// Token: 0x0600F847 RID: 63559 RVA: 0x00610B20 File Offset: 0x0060ED20
		private void UpdateEventReceivers(SPContentType contentType, string contentTypeXml, StreamingContext context, ISurrogateSelector selector, bool needPushdown)
		{
			string text = null;
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				xmlTextReader.ReadToDescendant("EventReceivers");
				if (xmlTextReader.Name != "EventReceivers")
				{
					return;
				}
				text = xmlTextReader.ReadOuterXml();
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader2);
			}
			EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
			ContentTypeSerializer.RemoveAllEventReceiverDefinitions(contentType);
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
				serializationInfo.AddValue("EventReceiver", xmlElement);
				eventReceiverSerializer.SetObjectData(contentType, serializationInfo, context, selector);
			}
			if (contentType.List == null && needPushdown)
			{
				contentType.UpdateOnWeb(needPushdown, true, true);
			}
		}

		// Token: 0x0600F848 RID: 63560 RVA: 0x00610C74 File Offset: 0x0060EE74
		private static void RemoveAllEventReceiverDefinitions(SPContentType contentType)
		{
			List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
			foreach (object obj in contentType.EventReceivers)
			{
				SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
				list.Add(speventReceiverDefinition);
			}
			foreach (SPEventReceiverDefinition speventReceiverDefinition2 in list)
			{
				speventReceiverDefinition2.Delete();
			}
		}
	}
}
