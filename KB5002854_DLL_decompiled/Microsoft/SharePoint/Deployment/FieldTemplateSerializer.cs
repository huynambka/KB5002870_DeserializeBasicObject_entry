using System;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal class FieldTemplateSerializer : DeploymentSerializationSurrogate
{
	private const string xmlnsAttr = " xmlns=\"";

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		SerializationInfoHelper infoHelper = new SerializationInfoHelper(info);
		Guid parentWebId = new Guid(info.GetString("ParentWebId"));
		string parentWebUrl = info.GetString("Scope");
		Guid fieldId = new Guid(info.GetString("Id"));
		string fieldName = info.GetString("Name");
		SPWeb parentWeb = GetParentWeb(parentWebId, parentWebUrl, fieldName);
		SPField sPField = GetField(fieldId, parentWeb);
		if (sPField == null && !base.ImportSettings.RetainObjectIdentity)
		{
			sPField = GetField(fieldName, parentWeb);
		}
		try
		{
			if (sPField == null)
			{
				sPField = CreateField(parentWeb, infoHelper);
			}
			else
			{
				bool flag = false;
				if (base.InfoHelper.Contains("PushChangesToList"))
				{
					flag = info.GetBoolean("PushChangesToList");
					sPField.PushChangesToLists = flag;
				}
				UpdateField(parentWeb, sPField, infoHelper);
			}
		}
		catch (Exception exception)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
		}
		return sPField;
	}

	protected override void GetDataFromObjectModel(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = (ExportObject)obj;
		InitializeExport(info, context.Context as ExportStreamingContext);
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		if (web == null)
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		Guid fieldId = new Guid(exportObject.ContentTypeId.ToByteArray());
		base.LoggerObject = new SPLoggerObject("Field", string.Empty);
		SPField sPField = null;
		try
		{
			sPField = web.Fields.GetFieldById(fieldId, bThrowException: false);
		}
		catch (Exception exception)
		{
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
		}
		if (sPField == null)
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		base.LoggerObject.Name = sPField.InternalName;
		base.ExportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, SPResource.GetString("Exporting"));
		info.AddValue("Id", fieldId.ToString());
		info.AddValue("ParentWebId", exportObject.ParentWebId.ToString());
		info.AddValue("Scope", web.ServerRelativeUrl);
		info.AddValue("Name", sPField.InternalName);
		info.AddValue("Group", sPField.Group);
		info.AddValue("Description", sPField.Description);
		string fieldsXml = sPField.SchemaXmlWithResourceTokens;
		int num = fieldsXml.IndexOf(" xmlns=\"");
		if (num > 0)
		{
			int num2 = fieldsXml.IndexOf('"', num + " xmlns=\"".Length + 1);
			fieldsXml = fieldsXml.Remove(num, num2 - num + 1);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(fieldsXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		if (documentElement.HasAttribute("ID"))
		{
			string attribute = documentElement.GetAttribute("ID");
			fieldsXml = fieldsXml.Replace(attribute, attribute.ToLowerInvariant());
		}
		ImportObjectManager.RemoveLookupDefaultValue(ref fieldsXml);
		info.AddValue("Field", new XmlString(fieldsXml, XmlStringType.Element), typeof(XmlString));
		ParseLookups(sPField, base.ExportObjectManager);
	}

	private static void ParseLookups(SPField fieldTemplate, ExportObjectManager objectManager)
	{
		if (!ImportObjectManager.IsLookupField(fieldTemplate))
		{
			return;
		}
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

	private SPWeb GetParentWeb(Guid parentWebId, string parentWebUrl, string fieldName)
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
			string text2 = SPResource.GetString("FieldTemplateObject");
			if (text == null)
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
			}
			SPImportObject sPImportObject = new SPImportObject();
			sPImportObject.SourceUrl = fieldName;
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text2, fieldName, text));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, sPImportObject, ex, throwNewException: false);
			throw ex;
		}
		return sPWeb;
	}

	internal static SPField GetField(Guid fieldId, SPWeb web)
	{
		SPField sPField = null;
		sPField = web.Fields.GetFieldById(fieldId, bThrowException: false);
		if (sPField == null)
		{
			sPField = web.AvailableFields.GetFieldById(fieldId, bThrowException: false);
		}
		return sPField;
	}

	internal static SPField GetField(string fieldName, SPWeb web)
	{
		SPField sPField = null;
		try
		{
			sPField = web.Fields.TryGetFieldByStaticName(fieldName);
		}
		catch
		{
		}
		if (sPField == null)
		{
			try
			{
				sPField = web.AvailableFields.TryGetFieldByStaticName(fieldName);
			}
			catch
			{
			}
		}
		return sPField;
	}

	private SPField CreateField(SPWeb web, SerializationInfoHelper infoHelper)
	{
		SPField result = null;
		SerializationInfo info = infoHelper.Info;
		Guid fieldId = new Guid(info.GetString("Id"));
		string s = info.GetString("Field");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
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
		if (FixLookupFieldSchema(documentElement, web.ID, fieldId))
		{
			web.Fields.AddFieldAsXmlInternal(documentElement.OuterXml, addToDefaultView: false, SPAddFieldOptions.Default, isMigration: true, fResetCTCol: true);
		}
		return result;
	}

	private void UpdateField(SPWeb web, SPField field, SerializationInfoHelper infoHelper)
	{
		string s = infoHelper.Info.GetString("Field");
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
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
		if (!FixLookupFieldSchema(documentElement, web.ID, field.Id) || (SPBuiltInFieldId.Contains(field.Id) && documentElement.OuterXml == field.Node.OuterXml))
		{
			return;
		}
		if (string.Compare(field.Scope, web.ServerRelativeUrl, StringComparison.InvariantCultureIgnoreCase) == 0)
		{
			base.ImportObjectManager.UpdateFieldSchema(documentElement, field);
			return;
		}
		using SPWeb sPWeb = web.Site.OpenWeb(field.Scope);
		SPField sPField = sPWeb.Fields[field.Id];
		sPField.SetSchemaXmlForMigration(documentElement.OuterXml);
	}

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
			Guid empty = Guid.Empty;
			empty = (string.IsNullOrEmpty(namedStringItem2) ? parentWebId : new Guid(namedStringItem2));
			Guid targetListId = Guid.Empty;
			Guid targetWebId = Guid.Empty;
			if (base.ImportObjectManager.CheckLookupListExists(guid, empty, ref targetListId, ref targetWebId))
			{
				if (!base.ImportObjectManager.ImportSettings.RetainObjectIdentity || base.ImportObjectManager.IsSystemObject(guid, SPObjectType.List) || base.ImportObjectManager.IsSystemObject(empty, SPObjectType.Web))
				{
					ImportObjectManager.ReplaceListIdAndWebIdInFieldDefinition(fieldNode, namedStringItem, targetListId, targetWebId);
				}
			}
			else
			{
				string namedStringItem3 = SPGlobal.GetNamedStringItem(fieldNode, "Name");
				FieldTemplateLookup lookupInfo = new FieldTemplateLookup(parentWebId, fieldId, guid, namedStringItem3, fieldNode);
				base.ImportObjectManager.AddBrokenLookup(fieldId, namedStringItem3, lookupInfo);
				flag = true;
			}
		}
		return !flag;
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPField sPField = null;
		SPWeb parentWeb = GetParentWeb(deployObject.ParentWebId, deployObject.ParentWebUrl, deployObject.Url);
		sPField = GetField(deployObject.Id, parentWeb);
		if (sPField != null)
		{
			try
			{
				sPField.AllowDeletion = true;
				sPField.Fields.Delete(sPField.InternalName);
				return;
			}
			catch (Exception exception)
			{
				base.ImportObjectManager.AddToBeDeleted(new FieldTemplateLookup(parentWeb.ID, deployObject.Id, Guid.Empty, sPField.InternalName, null));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, exception, throwNewException: false);
				return;
			}
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("FieldTemplateObject"), deployObject.Id.ToString()));
	}
}
