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

namespace Microsoft.SharePoint.Deployment;

internal class ContentTypeSerializer : DeploymentSerializationSurrogate
{
	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		SPContentType sPContentType = null;
		string text = info.GetString("ContentType");
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			Guid parentWebId = new Guid(xmlTextReader.GetAttribute("ParentWebId"));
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
			bool isParentSystemObject = false;
			if (attribute2 != null)
			{
				Guid guid = new Guid(attribute2);
				SPList targetList = GetTargetList(guid, parentWebId, attribute, attribute3);
				isParentSystemObject = base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List);
				if (!SecurityCheck.OnContentTypeImport(base.ImportContext, targetList))
				{
					return null;
				}
				if (targetList == null)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Cannot find list with ID {0}.", new object[1] { guid }));
					return null;
				}
				sPContentType = new SPContentType();
				sPContentType.List = targetList;
				sPContentType.Web = targetList.ParentWeb;
				sPContentType.Load(xmlTextReader);
			}
			else
			{
				SPWeb parentWeb = GetParentWeb(parentWebId, attribute, attribute3);
				if (!SecurityCheck.OnContentTypeImport(base.ImportContext, parentWeb))
				{
					return null;
				}
				sPContentType = new SPContentType();
				sPContentType.Web = parentWeb;
				sPContentType.Load(xmlTextReader);
			}
			if (b > sPContentType.NextChildByte || b == 0)
			{
				sPContentType.NextChildByte = b;
			}
			try
			{
				bool needPushdown;
				SPContentType contentType = ProcessContentType(sPContentType, text, base.ImportObjectManager, isParentSystemObject, out needPushdown);
				UpdateEventReceivers(contentType, text, context, selector, needPushdown);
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

	internal static SPContentType ProcessContentType(SPContentType sourceContentType, string contentTypeXml, ImportObjectManager importObjectManager, bool IsParentSystemObject)
	{
		bool needPushdown;
		return ProcessContentType(sourceContentType, contentTypeXml, importObjectManager, IsParentSystemObject, out needPushdown);
	}

	private static SPContentType ProcessContentType(SPContentType sourceContentType, string contentTypeXml, ImportObjectManager importObjectManager, bool IsParentSystemObject, out bool needPushdown)
	{
		SPContentType sPContentType = null;
		sPContentType = GetContentType(sourceContentType, importObjectManager, IsParentSystemObject);
		if (sPContentType == null)
		{
			sPContentType = CreateContentType(sourceContentType);
			UpdateContentTypeFields(sourceContentType, sPContentType, contentTypeXml, importObjectManager);
			needPushdown = false;
		}
		else
		{
			UpdateContentType(sourceContentType, sPContentType, contentTypeXml, importObjectManager, out needPushdown);
		}
		return sPContentType;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		SPExportSettings settings = ((ExportStreamingContext)context.Context).Settings;
		ExportObjectManager objectManager = ((ExportStreamingContext)context.Context).ObjectManager;
		_ = ((ExportStreamingContext)context.Context).Site;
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
		SPContentTypeId id = new SPContentTypeId(dataRow.ItemArray[3] as byte[]);
		SPContentType sPContentType = null;
		if (guid == Guid.Empty)
		{
			sPContentType = web.ContentTypes[id];
			if (sPContentType != null)
			{
				sPContentType = sPContentType.NotLocalizedContentType;
			}
		}
		else
		{
			sPContentType = web.Lists[guid].ContentTypes[id];
		}
		if (sPContentType == null)
		{
			settings.Logger.Log(DeploymentLogSeverity.Warning, id.ToString() + " - " + SPResource.GetString("ItemGone"));
			exportObject.IgnoreForExport = true;
			return;
		}
		info.AddValue("ID", sPContentType.Id.ToString());
		info.AddValue("ParentWebId", web.ID.ToString());
		if (guid != Guid.Empty)
		{
			info.AddValue("ListId", guid.ToString());
		}
		if (CultureInfo.CurrentUICulture == web.UICulture)
		{
			info.AddValue("Name", sPContentType.Name);
			info.AddValue("Group", sPContentType.Group);
			info.AddValue("Description", sPContentType.Description);
		}
		else
		{
			using (new ThreadCultureScope(web))
			{
				info.AddValue("Name", sPContentType.Name);
				info.AddValue("Group", sPContentType.Group);
				info.AddValue("Description", sPContentType.Description);
			}
		}
		if (sPContentType.Hidden)
		{
			info.AddValue("Hidden", "TRUE");
		}
		info.AddValue("NewDocumentControl", sPContentType.NewDocumentControl);
		info.AddValue("RequireClientRenderingOnNew", sPContentType.RequireClientRenderingOnNew ? "TRUE" : "FALSE");
		info.AddValue("Scope", sPContentType.Scope);
		if (sPContentType.Sealed)
		{
			info.AddValue("Sealed", "TRUE");
		}
		if (sPContentType.ReadOnly)
		{
			info.AddValue("ReadOnly", "TRUE");
		}
		if (sPContentType.HasLocs)
		{
			info.AddValue("Locs", "1");
		}
		if (sPContentType.FeatureId != Guid.Empty)
		{
			info.AddValue("FeatureId", sPContentType.FeatureId.ToString("B"));
		}
		info.AddValue("Version", sPContentType.Version.ToString(SPCodeReader.FormatProvider));
		info.AddValue("NextChildByte", sPContentType.NextChildByte);
		if (sPContentType.FolderPath.DecodedUrl.Length > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
			{
				xmlTextWriter.WriteStartElement("Folder");
				xmlTextWriter.WriteAttributeString("TargetName", sPContentType.FolderPath.DecodedUrl);
				xmlTextWriter.WriteEndElement();
			}
			info.AddValue("Folder", new XmlString(stringBuilder.ToString(), XmlStringType.Element), typeof(XmlString));
		}
		if (sPContentType.TemplatePath.Length > 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			using (XmlTextWriter xmlTextWriter2 = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.InvariantCulture)))
			{
				xmlTextWriter2.WriteStartElement("DocumentTemplate");
				xmlTextWriter2.WriteAttributeString("TargetName", sPContentType.TemplatePath);
				xmlTextWriter2.WriteEndElement();
			}
			info.AddValue("Template", new XmlString(stringBuilder2.ToString(), XmlStringType.Element), typeof(XmlString));
		}
		if (guid != Guid.Empty)
		{
			info.AddValue("Fields", new XmlString(sPContentType.Fields.SchemaXmlWithResourceTokens, XmlStringType.Element), typeof(XmlString));
			ParseLookups(sPContentType, objectManager);
		}
		StringBuilder stringBuilder3 = new StringBuilder();
		using (XmlTextWriter xwtr = new XmlTextWriter(new StringWriter(stringBuilder3, CultureInfo.InvariantCulture)))
		{
			sPContentType.FieldLinks.Save(xwtr);
			if (sPContentType.XmlDocuments.Count > 0)
			{
				sPContentType.XmlDocuments.Save(xwtr);
			}
		}
		info.AddValue("XmlDocuments", new XmlString(stringBuilder3.ToString(), XmlStringType.Element), typeof(XmlString));
		if (guid == Guid.Empty)
		{
			info.AddValue("EventReceivers", sPContentType.EventReceivers, typeof(SPEventReceiverDefinitionCollection));
		}
	}

	private static void ParseLookups(SPContentType contentType, ExportObjectManager objectManager)
	{
		foreach (SPField field in contentType.Fields)
		{
			if (!ImportObjectManager.IsLookupField(field))
			{
				continue;
			}
			string lookupList = ((SPFieldLookup)field).LookupList;
			if (string.IsNullOrEmpty(lookupList) || !IsPossibleListGuidLookup(lookupList))
			{
				continue;
			}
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

	private SPList GetTargetList(Guid listId, Guid parentWebId, string scope, string contentTypeName)
	{
		SPList result = null;
		if (base.ImportSettings.RetainObjectIdentity)
		{
			if (base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web))
			{
				scope = base.ImportObjectManager.SystemObjectMap[parentWebId].Url;
			}
			SPWeb parentWeb = GetParentWeb(parentWebId, scope, contentTypeName);
			if (base.ImportObjectManager.IsSystemObject(listId, SPObjectType.List))
			{
				string url = base.ImportObjectManager.SystemObjectMap[listId].Url;
				result = GetListByUrl(url);
			}
			else
			{
				result = base.ImportObjectManager.GetList(parentWeb, listId);
			}
		}
		else
		{
			bool flag = false;
			foreach (KeyValuePair<Guid, SPImportObject> item in base.ImportObjectManager.RootObjectMap)
			{
				SPImportObject value = item.Value;
				if (value.Type == SPDeploymentObjectType.ListItem && value.ParentId == listId)
				{
					result = GetListByUrl(value.TargetParentUrl);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				result = GetListByUrl(base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(scope));
			}
		}
		return result;
	}

	private SPList GetListByUrl(string parentUrl)
	{
		SPWeb sPWeb = null;
		SPList result = null;
		sPWeb = base.ImportObjectManager.GetParentWeb(parentUrl, typeof(SPFolder));
		if (sPWeb == null)
		{
			sPWeb = base.ImportObjectManager.CurrentWeb;
			if (!parentUrl.StartsWith(sPWeb.ServerRelativeUrl))
			{
				parentUrl = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentUrl);
			}
			else if (sPWeb.IsRootWeb)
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
		SPFolder folder = sPWeb.GetFolder(parentUrl);
		Guid parentListId = folder.ParentListId;
		if (parentListId != Guid.Empty)
		{
			result = base.ImportObjectManager.GetList(sPWeb, parentListId);
		}
		return result;
	}

	private SPWeb GetParentWeb(Guid parentWebId, string parentWebUrl, string contentTypeName)
	{
		SPWeb sPWeb = null;
		string text = null;
		if (!base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
		}
		else
		{
			sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
			if (sPWeb == null)
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
				sPWeb = base.ImportObjectManager.GetWeb(text);
			}
		}
		if (sPWeb == null)
		{
			string text2 = SPResource.GetString("ContentTypeObject");
			if (text == null)
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
			}
			SPImportObject sPImportObject = new SPImportObject();
			sPImportObject.SourceUrl = contentTypeName;
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text2, contentTypeName, text));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject, ex, throwNewException: false);
			throw ex;
		}
		return sPWeb;
	}

	private static SPContentType GetContentType(SPContentType sourceContentType, ImportObjectManager importObjectManager, bool isParentSystemObject)
	{
		SPContentTypeCollection sPContentTypeCollection = null;
		SPContentType sPContentType = null;
		sPContentTypeCollection = ((sourceContentType.List != null) ? sourceContentType.List.ContentTypes : sourceContentType.Web.AvailableContentTypes);
		sPContentType = sPContentTypeCollection[sourceContentType.Id];
		if (sPContentType == null && (!importObjectManager.ImportSettings.RetainObjectIdentity || isParentSystemObject))
		{
			sPContentType = sPContentTypeCollection[sourceContentType.Name];
			if (sPContentType == null && sourceContentType.List != null)
			{
				SPContentTypeId id = sPContentTypeCollection.BestMatch(sourceContentType.Id);
				sPContentType = ((!(id.Parent == sourceContentType.Id.Parent)) ? null : sPContentTypeCollection[id]);
			}
		}
		return sPContentType;
	}

	private static SPContentType CreateContentType(SPContentType sourceContentType)
	{
		if (sourceContentType.List != null)
		{
			sourceContentType.List.ContentTypes.AddContentType(sourceContentType, updateResourceFileProperty: false, checkName: false, setNextChildByte: true);
		}
		else
		{
			sourceContentType.Web.ContentTypes.AddContentType(sourceContentType, updateResourceFileProperty: false, checkName: false, setNextChildByte: true);
		}
		return sourceContentType;
	}

	private static void UpdateContentType(SPContentType sourceContentType, SPContentType targetContentType, string contentTypeXml, ImportObjectManager importObjectManager, out bool pushDownChanges)
	{
		pushDownChanges = false;
		if (sourceContentType.List == null)
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			string attribute = xmlTextReader.GetAttribute("PushDownChanges");
			if (attribute != null)
			{
				pushDownChanges = bool.Parse(attribute);
			}
		}
		bool flag = false;
		flag = UpdateContentTypeMetaData(sourceContentType, targetContentType, contentTypeXml, pushDownChanges, importObjectManager) || flag;
		flag = UpdateContentTypeFieldLinks(sourceContentType, targetContentType, contentTypeXml, pushDownChanges) || flag;
		if (sourceContentType.List != null)
		{
			flag = UpdateContentTypeFields(sourceContentType, targetContentType, contentTypeXml, importObjectManager) || flag;
		}
		if (sourceContentType.List != null && flag)
		{
			targetContentType.List.ContentTypes.RefreshListVersion();
			targetContentType.List.ContentTypes.UpdateContentType(targetContentType, force: true);
		}
		else
		{
			targetContentType.SchemaXmlWithResourceTokens = string.Empty;
			targetContentType.UpdateOnWeb(pushDownChanges, ignoreSealedOrReadOnly: true, bThrowOnSealedOrReadOnly: true, sourceContentType.NextChildByte == 0);
		}
	}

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
		SPResourcePath sPResourcePath = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.ReadToDescendant("Folder");
			if (xmlTextReader.Name == "Folder" && xmlTextReader.MoveToAttribute("TargetName"))
			{
				sPResourcePath = SPResourcePath.FromDecodedUrl(xmlTextReader.Value);
			}
		}
		if (!SPResourcePath.IsNullOrEmpty(sPResourcePath) && targetContentType.FolderPath != sPResourcePath)
		{
			targetContentType.SetResourceFolder(sPResourcePath);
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
					SPXmlDocumentCollection sPXmlDocumentCollection = new SPXmlDocumentCollection();
					sPXmlDocumentCollection.Parent = targetContentType;
					sPXmlDocumentCollection.Load(xmlTextReader2);
					List<string> list = new List<string>();
					XmlDocument xmlDocument = null;
					foreach (string xmlDocument3 in targetContentType.XmlDocuments)
					{
						xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(xmlDocument3)))
						{
							xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader3);
						}
						string namespaceURI = xmlDocument.DocumentElement.NamespaceURI;
						if (!namespaceURI.Equals(SPEventReceiverDefinitionCollection.NameSpace, StringComparison.OrdinalIgnoreCase))
						{
							if (!sPXmlDocumentCollection.Contains(namespaceURI))
							{
								list.Add(namespaceURI);
							}
							else if (!string.Equals(sPXmlDocumentCollection[namespaceURI], targetContentType.XmlDocuments[namespaceURI], StringComparison.Ordinal))
							{
								list.Add(namespaceURI);
							}
						}
					}
					foreach (string item in list)
					{
						targetContentType.XmlDocuments.Delete(item);
						flag = true;
					}
					foreach (string item2 in sPXmlDocumentCollection)
					{
						xmlDocument = new XmlDocument();
						using (XmlTextReader xmlTextReader4 = new XmlTextReader(new StringReader(item2)))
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
				SPXmlDocumentCollection sPXmlDocumentCollection2 = new SPXmlDocumentCollection();
				sPXmlDocumentCollection2.Parent = targetContentType;
				sPXmlDocumentCollection2.Load(xmlTextReader5);
				XmlDocument xmlDocument2 = null;
				foreach (string item3 in sPXmlDocumentCollection2)
				{
					xmlDocument2 = new XmlDocument();
					using (XmlTextReader xmlTextReader6 = new XmlTextReader(new StringReader(item3)))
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
					foreach (string xmlDocument4 in targetContentType.XmlDocuments)
					{
						xmlDocument2 = new XmlDocument();
						using (XmlTextReader xmlTextReader7 = new XmlTextReader(new StringReader(xmlDocument4)))
						{
							xmlTextReader7.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument2.Load(xmlTextReader7);
						}
						string namespaceURI2 = xmlDocument2.DocumentElement.NamespaceURI;
						if (!sPXmlDocumentCollection2.Contains(namespaceURI2))
						{
							flag = true;
							break;
						}
						if (!string.Equals(sPXmlDocumentCollection2[namespaceURI2], targetContentType.XmlDocuments[namespaceURI2], StringComparison.Ordinal))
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
					SPFieldLinkCollection sPFieldLinkCollection = new SPFieldLinkCollection();
					sPFieldLinkCollection.Parent = targetContentType;
					sPFieldLinkCollection.Load(xmlTextReader);
					List<Guid> list = new List<Guid>();
					foreach (SPFieldLink fieldLink in targetContentType.FieldLinks)
					{
						SPFieldLink fldFound = null;
						if (!sPFieldLinkCollection.Exists(fieldLink.Id, out fldFound))
						{
							list.Add(fieldLink.Id);
						}
						else if (!string.Equals(fieldLink.SchemaXml, fldFound.SchemaXml, StringComparison.Ordinal))
						{
							list.Add(fieldLink.Id);
						}
					}
					foreach (Guid item in list)
					{
						targetContentType.FieldLinks.Delete(item);
						flag = true;
					}
					int num = 0;
					string[] array = new string[sPFieldLinkCollection.Count];
					bool flag2 = false;
					foreach (SPFieldLink item2 in sPFieldLinkCollection)
					{
						array[num++] = item2.Name;
						SPFieldLink fldFound2 = null;
						if (!targetContentType.FieldLinks.Exists(item2.Id, out fldFound2))
						{
							targetContentType.FieldLinks.Add(item2);
							flag = true;
							flag2 = true;
						}
					}
					ULS.SendTraceTag(7612116u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "reOrderFieldLinks value is '{0}' after checking for new fields.", new object[1] { flag2 }));
					for (int i = 0; i < array.Length; i++)
					{
						if (!string.Equals(array[i], targetContentType.FieldLinks[i].Name, StringComparison.OrdinalIgnoreCase))
						{
							flag2 = true;
							break;
						}
					}
					ULS.SendTraceTag(7612117u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "reOrderFieldLinks value is '{0}' after checking fields order.", new object[1] { flag2 }));
					if (flag2)
					{
						ULS.SendTraceTag(7612118u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Reordering fields of target content type.");
						targetContentType.FieldLinks.Reorder(array);
					}
				}
			}
		}
		finally
		{
			xmlTextReader?.Close();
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
				SPFieldLinkCollection sPFieldLinkCollection2 = new SPFieldLinkCollection();
				sPFieldLinkCollection2.Parent = targetContentType;
				sPFieldLinkCollection2.Load(xmlTextReader);
				XmlDocument xmlDocument = new XmlDocument();
				XmlDocument xmlDocument2 = new XmlDocument();
				foreach (SPFieldLink item3 in sPFieldLinkCollection2)
				{
					SPFieldLink fldFound3 = null;
					if (!targetContentType.FieldLinks.Exists(item3.Id, out fldFound3))
					{
						flag = true;
						break;
					}
					using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(item3.SchemaXml)))
					{
						xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader2);
					}
					using (XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(fldFound3.SchemaXml)))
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
					foreach (SPFieldLink fieldLink2 in targetContentType.FieldLinks)
					{
						SPFieldLink fldFound4 = null;
						if (!sPFieldLinkCollection2.Exists(fieldLink2.Id, out fldFound4))
						{
							flag = true;
							break;
						}
						using (XmlTextReader xmlTextReader4 = new XmlTextReader(new StringReader(fieldLink2.SchemaXml)))
						{
							xmlTextReader4.DtdProcessing = DtdProcessing.Prohibit;
							xmlDocument.Load(xmlTextReader4);
						}
						using (XmlTextReader xmlTextReader5 = new XmlTextReader(new StringReader(fldFound4.SchemaXml)))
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
			xmlTextReader?.Close();
		}
		return flag;
	}

	private static bool UpdateContentTypeFields(SPContentType sourceContentType, SPContentType targetContentType, string contentTypeXml, ImportObjectManager importObjectManager)
	{
		bool flag = false;
		string s = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			xmlTextReader.ReadToDescendant("Fields");
			if (xmlTextReader.Name != "Fields")
			{
				return flag;
			}
			s = xmlTextReader.ReadOuterXml();
		}
		SPFieldCollection sPFieldCollection = null;
		SPFieldCollection fields = targetContentType.Fields;
		List<Guid> list = new List<Guid>();
		foreach (SPField item in fields)
		{
			string text = item.GetCustomProperty("TextField") as string;
			if (!string.IsNullOrEmpty(text) && SPUtility.TryParseGuid(text, out var guid))
			{
				list.Add(guid);
			}
		}
		bool flag2 = false;
		if (sourceContentType.List != null)
		{
			sPFieldCollection = sourceContentType.List.Fields;
		}
		else
		{
			sPFieldCollection = sourceContentType.Web.Fields;
			flag2 = true;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader2);
		}
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlNodeList xmlNodeList = childNode.SelectNodes(string.Format(CultureInfo.InvariantCulture, "//{0}[. = '{1}']/parent::node()/{2}", new object[3] { "Name", "TextField", "Value" }));
			if (xmlNodeList.Count > 0 && SPUtility.TryParseGuid(xmlNodeList[0].InnerText, out var guid2) && !list.Contains(guid2))
			{
				list.Add(guid2);
			}
		}
		foreach (XmlNode childNode2 in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlAttribute xmlAttribute = childNode2.Attributes["Version"];
			if (xmlAttribute != null)
			{
				childNode2.Attributes.Remove(xmlAttribute);
			}
			if (!FixLookupFieldSchema(childNode2, targetContentType, importObjectManager))
			{
				continue;
			}
			Guid guid3 = new Guid(SPGlobal.GetNamedStringItem(childNode2, "ID"));
			SPField sPField2 = null;
			SPField sPField3 = null;
			sPField2 = (flag2 ? FieldTemplateSerializer.GetField(guid3, sourceContentType.Web) : sPFieldCollection.GetFieldById(guid3, bThrowException: false));
			sPField3 = fields.GetFieldById(guid3, bThrowException: false);
			if (sPField2 == null)
			{
				SPAddFieldOptions sPAddFieldOptions = SPAddFieldOptions.AddFieldInternalNameHint;
				if (targetContentType.FieldLinks[guid3] != null)
				{
					sPAddFieldOptions |= SPAddFieldOptions.AddToNoContentType;
				}
				if (sourceContentType.List == null)
				{
					targetContentType.Web.Fields.AddFieldAsXmlInternal(childNode2.OuterXml, addToDefaultView: false, sPAddFieldOptions, isMigration: true, fResetCTCol: true);
					continue;
				}
				try
				{
					targetContentType.List.Fields.AddFieldAsXml(childNode2.OuterXml, addToDefaultView: false, sPAddFieldOptions);
					flag = true;
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2130575273 || ex.ErrorCode == -2130575270 || ex.ErrorCode == -2130575295)
					{
						importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, string.Format(CultureInfo.InvariantCulture, "Formula may contain an invalid column. Please check formula in list {0} is correct.", new object[1] { targetContentType.Web.RootFolder.ServerRelativeUrl }));
						targetContentType.Web.Request.SetVar(targetContentType.Web.Url, "IgnoreInvalidFormula", "TRUE");
						targetContentType.List.Fields.AddFieldAsXml(childNode2.OuterXml, addToDefaultView: false, sPAddFieldOptions);
						targetContentType.Web.Request.SetVar(targetContentType.Web.Url, "IgnoreInvalidFormula", null);
						continue;
					}
					throw;
				}
				continue;
			}
			SPField existingField = sPField2;
			if (sPField3 != null)
			{
				sPField2 = sPField3;
			}
			if (SPBuiltInFieldId.Contains(sPField2.Id))
			{
				if (XmlComparer.CompareElements(childNode2, sPField2.Node))
				{
					continue;
				}
				if (sPField2.Id == SPBuiltInFieldId.ContentType)
				{
					XmlNode xmlNode3 = childNode2.Attributes["Type"];
					if (xmlNode3 == null || sPField2.TypeAsString != xmlNode3.Value)
					{
						continue;
					}
				}
			}
			xmlAttribute = childNode2.Attributes["Hidden"];
			if (xmlAttribute != null && childNode2.Attributes["Hidden"].Value == "TRUE" && !list.Contains(sPField2.Id))
			{
				childNode2.Attributes.Remove(xmlAttribute);
			}
			flag = importObjectManager.UpdateFieldSchema(childNode2, existingField) || flag;
		}
		return flag;
	}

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
			if (!IsPossibleListGuidLookup(namedStringItem))
			{
				return true;
			}
			Guid guid = new Guid(namedStringItem);
			Guid lookupWebId = GetLookupWebId(fieldNode, contentType);
			Guid targetListId = Guid.Empty;
			Guid targetWebId = Guid.Empty;
			if (importObjectManager.CheckLookupListExists(guid, lookupWebId, ref targetListId, ref targetWebId))
			{
				if (!importObjectManager.ImportSettings.RetainObjectIdentity || importObjectManager.IsSystemObject(guid, SPObjectType.List) || importObjectManager.IsSystemObject(lookupWebId, SPObjectType.Web))
				{
					ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, namedStringItem, targetListId, targetWebId);
				}
			}
			else
			{
				string namedStringItem2 = SPGlobal.GetNamedStringItem(fieldNode, "Name");
				Guid webId = ((contentType.Web != null) ? contentType.Web.ID : contentType.List.ParentWeb.ID);
				Guid listId = ((contentType.List != null) ? contentType.List.ID : Guid.Empty);
				ContentTypeLookupField lookupInfo = new ContentTypeLookupField(webId, listId, contentType.Id, guid, namedStringItem2, fieldNode);
				importObjectManager.AddBrokenLookup(contentType.Id, namedStringItem2, lookupInfo);
				flag = true;
			}
		}
		return !flag;
	}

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
			guid = ((contentType.Web == null) ? contentType.List.ParentWeb.ID : contentType.Web.ID);
		}
		return guid;
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPContentType sPContentType = null;
		SPWeb parentWeb = GetParentWeb(deployObject.ParentWebId, deployObject.ParentWebUrl, deployObject.Url);
		sPContentType = parentWeb.ContentTypes[deployObject.ContentTypeId];
		if (sPContentType != null)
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
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("ContentTypeObject"), deployObject.ContentTypeId.ToString()));
	}

	private void UpdateEventReceivers(SPContentType contentType, string contentTypeXml, StreamingContext context, ISurrogateSelector selector, bool needPushdown)
	{
		string s = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(contentTypeXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			xmlTextReader.ReadToDescendant("EventReceivers");
			if (xmlTextReader.Name != "EventReceivers")
			{
				return;
			}
			s = xmlTextReader.ReadOuterXml();
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader2);
		}
		EventReceiverSerializer eventReceiverSerializer = new EventReceiverSerializer();
		RemoveAllEventReceiverDefinitions(contentType);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("EventReceiver", value);
			eventReceiverSerializer.SetObjectData(contentType, serializationInfo, context, selector);
		}
		if (contentType.List == null && needPushdown)
		{
			contentType.UpdateOnWeb(needPushdown, ignoreSealedOrReadOnly: true, bThrowOnSealedOrReadOnly: true);
		}
	}

	private static void RemoveAllEventReceiverDefinitions(SPContentType contentType)
	{
		List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
		foreach (SPEventReceiverDefinition eventReceiver in contentType.EventReceivers)
		{
			list.Add(eventReceiver);
		}
		foreach (SPEventReceiverDefinition item in list)
		{
			item.Delete();
		}
	}
}
