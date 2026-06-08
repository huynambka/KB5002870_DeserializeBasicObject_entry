using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001784 RID: 6020
	internal class FieldTemplateSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F99C RID: 63900 RVA: 0x00619D44 File Offset: 0x00617F44
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
			{
				return null;
			}
			SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(info);
			Guid guid = new Guid(info.GetString("ParentWebId"));
			string @string = info.GetString("Scope");
			Guid guid2 = new Guid(info.GetString("Id"));
			string string2 = info.GetString("Name");
			SPWeb parentWeb = this.GetParentWeb(guid, @string, string2);
			SPField spfield = FieldTemplateSerializer.GetField(guid2, parentWeb);
			if (spfield == null && !base.ImportSettings.RetainObjectIdentity)
			{
				spfield = FieldTemplateSerializer.GetField(string2, parentWeb);
			}
			try
			{
				if (spfield == null)
				{
					spfield = this.CreateField(parentWeb, serializationInfoHelper);
				}
				else
				{
					if (base.InfoHelper.Contains("PushChangesToList"))
					{
						bool boolean = info.GetBoolean("PushChangesToList");
						spfield.PushChangesToLists = boolean;
					}
					this.UpdateField(parentWeb, spfield, serializationInfoHelper);
				}
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
			}
			return spfield;
		}

		// Token: 0x0600F99D RID: 63901 RVA: 0x00619E64 File Offset: 0x00618064
		protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = (ExportObject)obj;
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			if (web == null)
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			Guid guid = new Guid(exportObject.ContentTypeId.ToByteArray());
			base.LoggerObject = new SPLoggerObject("Field", string.Empty);
			SPField spfield = null;
			try
			{
				spfield = web.Fields.GetFieldById(guid, false);
			}
			catch (Exception ex)
			{
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, false);
			}
			if (spfield == null)
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			base.LoggerObject.Name = spfield.InternalName;
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, SPResource.GetString("Exporting", new object[0]));
			info.AddValue("Id", guid.ToString());
			info.AddValue("ParentWebId", exportObject.ParentWebId.ToString());
			info.AddValue("Scope", web.ServerRelativeUrl);
			info.AddValue("Name", spfield.InternalName);
			info.AddValue("Group", spfield.Group);
			info.AddValue("Description", spfield.Description);
			string text = spfield.SchemaXmlWithResourceTokens;
			int num = text.IndexOf(" xmlns=\"");
			if (num > 0)
			{
				int num2 = text.IndexOf('"', num + " xmlns=\"".Length + 1);
				text = text.Remove(num, num2 - num + 1);
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			if (documentElement.HasAttribute("ID"))
			{
				string attribute = documentElement.GetAttribute("ID");
				text = text.Replace(attribute, attribute.ToLowerInvariant());
			}
			ImportObjectManager.RemoveLookupDefaultValue(ref text);
			info.AddValue("Field", new XmlString(text, XmlStringType.Element), typeof(XmlString));
			FieldTemplateSerializer.ParseLookups(spfield, base.ExportObjectManager);
		}

		// Token: 0x0600F99E RID: 63902 RVA: 0x0061A0C4 File Offset: 0x006182C4
		private static void ParseLookups(SPField fieldTemplate, ExportObjectManager objectManager)
		{
			if (ImportObjectManager.IsLookupField(fieldTemplate))
			{
				string lookupList = ((SPFieldLookup)fieldTemplate).LookupList;
				if (!ContentTypeSerializer.IsPossibleListGuidLookup(lookupList))
				{
					return;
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

		// Token: 0x0600F99F RID: 63903 RVA: 0x0061A13C File Offset: 0x0061833C
		private SPWeb GetParentWeb(Guid parentWebId, string parentWebUrl, string fieldName)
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
				string @string = SPResource.GetString("FieldTemplateObject", new object[0]);
				if (text == null)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
				}
				SPImportObject spimportObject = new SPImportObject();
				spimportObject.SourceUrl = fieldName;
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[] { @string, fieldName, text }));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, spimportObject, ex, false);
				throw ex;
			}
			return spweb;
		}

		// Token: 0x0600F9A0 RID: 63904 RVA: 0x0061A22C File Offset: 0x0061842C
		internal static SPField GetField(Guid fieldId, SPWeb web)
		{
			SPField spfield = web.Fields.GetFieldById(fieldId, false);
			if (spfield == null)
			{
				spfield = web.AvailableFields.GetFieldById(fieldId, false);
			}
			return spfield;
		}

		// Token: 0x0600F9A1 RID: 63905 RVA: 0x0061A25C File Offset: 0x0061845C
		internal static SPField GetField(string fieldName, SPWeb web)
		{
			SPField spfield = null;
			try
			{
				spfield = web.Fields.TryGetFieldByStaticName(fieldName);
			}
			catch
			{
			}
			if (spfield == null)
			{
				try
				{
					spfield = web.AvailableFields.TryGetFieldByStaticName(fieldName);
				}
				catch
				{
				}
			}
			return spfield;
		}

		// Token: 0x0600F9A2 RID: 63906 RVA: 0x0061A2B0 File Offset: 0x006184B0
		private SPField CreateField(SPWeb web, SerializationInfoHelper infoHelper)
		{
			SPField spfield = null;
			SerializationInfo info = infoHelper.Info;
			Guid guid = new Guid(info.GetString("Id"));
			string @string = info.GetString("Field");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlAttribute xmlAttribute = documentElement.Attributes["Version"];
			if (xmlAttribute != null)
			{
				documentElement.Attributes.Remove(xmlAttribute);
			}
			if (this.FixLookupFieldSchema(documentElement, web.ID, guid))
			{
				web.Fields.AddFieldAsXmlInternal(documentElement.OuterXml, false, SPAddFieldOptions.Default, true, true);
			}
			return spfield;
		}

		// Token: 0x0600F9A3 RID: 63907 RVA: 0x0061A380 File Offset: 0x00618580
		private void UpdateField(SPWeb web, SPField field, SerializationInfoHelper infoHelper)
		{
			string @string = infoHelper.Info.GetString("Field");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			XmlAttribute xmlAttribute = documentElement.Attributes["Version"];
			if (xmlAttribute != null)
			{
				documentElement.Attributes.Remove(xmlAttribute);
			}
			if (this.FixLookupFieldSchema(documentElement, web.ID, field.Id))
			{
				if (SPBuiltInFieldId.Contains(field.Id) && documentElement.OuterXml == field.Node.OuterXml)
				{
					return;
				}
				if (string.Compare(field.Scope, web.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					base.ImportObjectManager.UpdateFieldSchema(documentElement, field);
					return;
				}
				using (SPWeb spweb = web.Site.OpenWeb(field.Scope))
				{
					SPField spfield = spweb.Fields[field.Id];
					spfield.SetSchemaXmlForMigration(documentElement.OuterXml);
				}
			}
		}

		// Token: 0x0600F9A4 RID: 63908 RVA: 0x0061A4B4 File Offset: 0x006186B4
		private bool FixLookupFieldSchema(XmlNode fieldNode, Guid parentWebId, Guid fieldId)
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
				string namedStringItem2 = SPGlobal.GetNamedStringItem(fieldNode, "WebId");
				Guid guid2 = Guid.Empty;
				if (!string.IsNullOrEmpty(namedStringItem2))
				{
					guid2 = new Guid(namedStringItem2);
				}
				else
				{
					guid2 = parentWebId;
				}
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				if (base.ImportObjectManager.CheckLookupListExists(guid, guid2, ref empty, ref empty2))
				{
					if (!base.ImportObjectManager.ImportSettings.RetainObjectIdentity || base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List) || base.ImportObjectManager.IsSystemObject(guid2, SPObjectType.Web))
					{
						ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, namedStringItem, empty, empty2);
					}
				}
				else
				{
					string namedStringItem3 = SPGlobal.GetNamedStringItem(fieldNode, "Name");
					FieldTemplateLookup fieldTemplateLookup = new FieldTemplateLookup(parentWebId, fieldId, guid, namedStringItem3, fieldNode);
					base.ImportObjectManager.AddBrokenLookup(fieldId, namedStringItem3, fieldTemplateLookup);
					flag = true;
				}
			}
			return !flag;
		}

		// Token: 0x0600F9A5 RID: 63909 RVA: 0x0061A5C0 File Offset: 0x006187C0
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			SPField spfield = null;
			SPWeb parentWeb = this.GetParentWeb(deployObject.ParentWebId, deployObject.ParentWebUrl, deployObject.Url);
			spfield = FieldTemplateSerializer.GetField(deployObject.Id, parentWeb);
			if (spfield != null)
			{
				try
				{
					spfield.AllowDeletion = new bool?(true);
					spfield.Fields.Delete(spfield.InternalName);
					return;
				}
				catch (Exception ex)
				{
					base.ImportObjectManager.AddToBeDeleted(new FieldTemplateLookup(parentWeb.ID, deployObject.Id, Guid.Empty, spfield.InternalName, null));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, ex, false);
					return;
				}
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
			{
				SPResource.GetString("FieldTemplateObject", new object[0]),
				deployObject.Id.ToString()
			}));
		}

		// Token: 0x04009AA1 RID: 39585
		private const string xmlnsAttr = " xmlns=\"";
	}
}
