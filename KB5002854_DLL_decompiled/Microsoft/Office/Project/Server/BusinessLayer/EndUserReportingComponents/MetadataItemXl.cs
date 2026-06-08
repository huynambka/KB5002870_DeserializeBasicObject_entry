using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal class MetadataItemXl : MetadataItemBase
{
	private class ImportedAttributesKey : IEquatable<ImportedAttributesKey>
	{
		public CultureInfo CultureOfAttributeValues;

		public string SourceItemId;

		public ImportedAttributesKey(CultureInfo cultureofAttributeValues, string sourceItemId)
		{
			CultureOfAttributeValues = cultureofAttributeValues;
			SourceItemId = sourceItemId;
		}

		public bool Equals(ImportedAttributesKey other)
		{
			if (SourceItemId.Equals(other.SourceItemId, StringComparison.Ordinal))
			{
				return CultureOfAttributeValues.Equals(other.CultureOfAttributeValues);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return CultureOfAttributeValues.GetHashCode() ^ SourceItemId.GetHashCode();
		}
	}

	private readonly string _targetExtension;

	private Dictionary<ImportedAttributesKey, Dictionary<string, string>> _importedAttributes;

	private readonly string _prototypesFolderTemplate;

	public MetadataItemXl(IHelpersFactory helpersFactory, XmlNode metadataXmlNodeRef)
		: base(helpersFactory, metadataXmlNodeRef)
	{
		switch (_xmlNode.ParentNode.Name)
		{
		case "Templates":
			_targetDocLib = ProjectServerReportCenter.DocLibrary.Templates;
			_targetExtension = ".xltx";
			_prototypesFolderTemplate = "{0}\\{2}";
			break;
		case "Reports":
			_targetDocLib = ProjectServerReportCenter.DocLibrary.Reports;
			_targetExtension = ".xlsx";
			_prototypesFolderTemplate = "{0}\\ExcelContent\\{1}\\{2}";
			break;
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "Unexpected parent encountered {0}. There is no code to handle this scenario", new object[1] { _xmlNode.ParentNode.Name }));
		}
	}

	public override string GetSubfolderNameForCulture(DeployDataSourceInfo dbInfo, CultureInfo ci)
	{
		ProjectServerReportCenter.ContentTarget targetAttributeValue = MetadataXmlHelper.GetTargetAttributeValue(_xmlNode);
		switch (targetAttributeValue)
		{
		case ProjectServerReportCenter.ContentTarget.ForOlapDb:
		{
			IRCResourceManager uniqueLocalizationProvider = _helpersFactory.GetUniqueLocalizationProvider();
			string text = string.Format(ci, uniqueLocalizationProvider.GetStringValue("OLAP_XL_FOLDER_NAME_TEMPLATE", ci), new object[2]
			{
				uniqueLocalizationProvider.StripInvalidCharacters(dbInfo.ServerName),
				uniqueLocalizationProvider.StripInvalidCharacters(dbInfo.DatabaseName)
			});
			ULS.SendTraceTag(2433173u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "Folder Name for SubCulture " + text);
			text = uniqueLocalizationProvider.StripInvalidCharacters(text);
			ULS.SendTraceTag(2433174u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.VerboseEx, "Folder Name for SubCulture After CleanUp " + text);
			return text;
		}
		case ProjectServerReportCenter.ContentTarget.ForOData:
			return null;
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no code that handles the target '{0}'", new object[1] { targetAttributeValue }));
		}
	}

	public override DeployDataSourceInfo FindTargetDBInfo(Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dbsInfo)
	{
		ProjectServerReportCenter.ContentTarget targetAttributeValue = MetadataXmlHelper.GetTargetAttributeValue(_xmlNode);
		if (dbsInfo.ContainsKey(targetAttributeValue))
		{
			return dbsInfo[targetAttributeValue];
		}
		return null;
	}

	public override string GetSharePointFileNameForCulture(CultureInfo ci)
	{
		string sharePointFileNameForCulture = base.GetSharePointFileNameForCulture(ci);
		return string.Format(ci, "{0}{1}", new object[2]
		{
			Path.GetFileNameWithoutExtension(sharePointFileNameForCulture),
			_targetExtension
		});
	}

	public override Stream GetItemContentForCulture(string rootMetadataPath, DeployDataSourceInfo dsInfo, CultureInfo ci)
	{
		string text = string.Format(CultureInfo.InvariantCulture, _prototypesFolderTemplate, new object[3]
		{
			rootMetadataPath,
			ci.LCID,
			GetPrototypeFileName()
		});
		if (!File.Exists(text))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.PrototypeNotFound, string.Format(CultureInfo.InvariantCulture, "Could not find the prototype for item '{0}'. File name = {1}", new object[2] { Id, text }));
		}
		Dictionary<string, string> connectionsMap = GetConnectionsMap();
		Stream fileBytes;
		using IXLPackage iXLPackage = _helpersFactory.GetXLPackageManager(text, out fileBytes);
		foreach (KeyValuePair<string, string> item in connectionsMap)
		{
			GetAttributeValuesForConnection(item.Value, ci, out var commandText, out var connectionString, out var sourceFile, out var auth, out var ssoId, out var additionalAttributes);
			sourceFile = dsInfo.GetSourceFile(ci, sourceFile);
			connectionString = dsInfo.GetConnectionString(ci, connectionString);
			iXLPackage.SetDataConnectionProperties(item.Key, connectionString, commandText, sourceFile, auth, ssoId, additionalAttributes, dsInfo.Target == ProjectServerReportCenter.ContentTarget.ForOData);
		}
		iXLPackage.Update();
		return fileBytes;
	}

	public string[] GetAllReferencedDataConnectionIds()
	{
		XmlNodeList connectionReferenceNodes = GetConnectionReferenceNodes();
		List<string> list = new List<string>();
		if (connectionReferenceNodes != null && connectionReferenceNodes.Count > 0)
		{
			foreach (XmlNode item in connectionReferenceNodes)
			{
				XmlAttribute xmlAttribute = item.Attributes["connectionId"];
				if (xmlAttribute == null)
				{
					throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Item '{0}' has at least one <{1}> without the '{2}' attribute set", new object[3] { Id, item.Name, "connectionId" }));
				}
				if (string.IsNullOrEmpty(xmlAttribute.InnerText))
				{
					throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Item '{0}' has at least one <{1}> having the '{2}' attribute with no value set", new object[3] { Id, item.Name, "connectionId" }));
				}
				list.Add(xmlAttribute.InnerText);
			}
		}
		return list.ToArray();
	}

	public override void RememberItemUrlForCulture(string fullUrl, CultureInfo culture)
	{
	}

	public override Dictionary<string, string> GetAttributesToExportToDependents(CultureInfo ci)
	{
		throw new NotImplementedException("There is no code for returning attributes, because the XL MetadataItems don't have any other type of items depending on them");
	}

	public override void ImportAttributesAsDependent(string itemId, Dictionary<string, string> attributesAndValues, CultureInfo ci)
	{
		if (_importedAttributes == null)
		{
			_importedAttributes = new Dictionary<ImportedAttributesKey, Dictionary<string, string>>();
		}
		ImportedAttributesKey key = new ImportedAttributesKey(ci, itemId);
		if (_importedAttributes.ContainsKey(key))
		{
			_importedAttributes[key] = new Dictionary<string, string>(attributesAndValues);
		}
		else
		{
			_importedAttributes.Add(key, new Dictionary<string, string>(attributesAndValues));
		}
	}

	protected XmlNodeList GetConnectionReferenceNodes()
	{
		return _xmlNode.SelectNodes("odc");
	}

	protected string GetPrototypeFileName()
	{
		XmlAttribute xmlAttribute = _xmlNode.Attributes["source"];
		if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.InnerText))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "The '{0}' item doesn't have the '{1}' attribute defined properly", new object[2] { Id, "source" }));
		}
		return xmlAttribute.InnerText;
	}

	protected Dictionary<string, string> GetConnectionsMap()
	{
		XmlNodeList connectionReferenceNodes = GetConnectionReferenceNodes();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (connectionReferenceNodes != null && connectionReferenceNodes.Count > 0)
		{
			foreach (XmlNode item in connectionReferenceNodes)
			{
				XmlAttribute xmlAttribute = item.Attributes["xlId"];
				if (xmlAttribute == null)
				{
					throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Item '{0}' has at least one <{1}> without the '{2}' attribute set", new object[3] { Id, item.Name, "xlId" }));
				}
				if (string.IsNullOrEmpty(xmlAttribute.InnerText))
				{
					throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Item '{0}' has at least one <{1}> having the '{2}' attribute with no value set", new object[3] { Id, item.Name, "xlId" }));
				}
				XmlAttribute xmlAttribute2 = item.Attributes["connectionId"];
				if (xmlAttribute2 == null)
				{
					throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Item '{0}' has at least one <{1}> without the '{2}' attribute set", new object[3] { Id, item.Name, "connectionId" }));
				}
				if (string.IsNullOrEmpty(xmlAttribute2.InnerText))
				{
					throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "Item '{0}' has at least one <{1}> having the '{2}' attribute with no value set", new object[3] { Id, item.Name, "connectionId" }));
				}
				dictionary.Add(xmlAttribute.InnerText, xmlAttribute2.InnerText);
			}
		}
		return dictionary;
	}

	protected void GetAttributeValuesForConnection(string odcId, CultureInfo ci, out string commandText, out string connectionString, out string sourceFile, out MetadataXmlHelper.AuthenticationType auth, out string ssoId, out Dictionary<string, string> additionalAttributes)
	{
		if (_importedAttributes == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToFixupExcelFile, string.Format(CultureInfo.InvariantCulture, "Failed to fixup '{0}': Imported attributes is null for '{1}' and language '{2}'", new object[3] { Id, odcId, ci.Name }));
		}
		commandText = null;
		connectionString = null;
		sourceFile = null;
		auth = MetadataXmlHelper.AuthenticationType.Windows;
		ssoId = null;
		additionalAttributes = null;
		ImportedAttributesKey key = new ImportedAttributesKey(ci, odcId);
		if (!_importedAttributes.ContainsKey(key))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToFixupExcelFile, string.Format(CultureInfo.InvariantCulture, "Failed to fixup '{0}': There are no imported attributes for '{1}' and language '{2}'", new object[3] { Id, odcId, ci.Name }));
		}
		Dictionary<string, string> dictionary = _importedAttributes[key];
		if (dictionary == null || dictionary.Count == 0)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToFixupExcelFile, string.Format(CultureInfo.InvariantCulture, "Failed to fixup '{0}': The imported attributes list for '{1}' and language '{2}' is empty", new object[3] { Id, odcId, ci.Name }));
		}
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			switch (item.Key)
			{
			case "<Command>":
				commandText = item.Value;
				continue;
			case "<AuthenticationSSO>":
				auth = MetadataXmlHelper.AuthenticationType.SingleSignOn;
				ssoId = item.Value;
				continue;
			case "<AuthenticationNone>":
				auth = MetadataXmlHelper.AuthenticationType.None;
				continue;
			case "sourceFile":
				sourceFile = item.Value;
				continue;
			case "<ConnectionString>":
				connectionString = item.Value;
				continue;
			}
			if (additionalAttributes == null)
			{
				additionalAttributes = new Dictionary<string, string>();
			}
			additionalAttributes.Add(item.Key, item.Value);
		}
		if (commandText == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToFixupExcelFile, string.Format(CultureInfo.InvariantCulture, "Failed to fixup '{0}': The imported attributes list for '{1}' and language '{2}' does not contain the command text", new object[3] { Id, odcId, ci.Name }));
		}
	}
}
