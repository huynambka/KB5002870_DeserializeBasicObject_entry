using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal abstract class MetadataItemOdcBase : MetadataItemBase
{
	protected const string EOL = "\r\n";

	protected Encoding _currentEncoding = Encoding.UTF8;

	protected Dictionary<CultureInfo, string> _itemUrls;

	public MetadataItemOdcBase(IHelpersFactory helpersFactory, XmlNode metadataXmlNodeRef)
		: base(helpersFactory, metadataXmlNodeRef)
	{
		_targetDocLib = ProjectServerReportCenter.DocLibrary.DataConnections;
	}

	protected abstract StringBuilder GenerateOdcFileContents(DeployDataSourceInfo dbInfo, CultureInfo ci);

	public override Stream GetItemContentForCulture(string rootMetadataPath, DeployDataSourceInfo dbInfo, CultureInfo ci)
	{
		StringBuilder stringBuilder = GenerateOdcFileContents(dbInfo, ci);
		byte[] bytes = _currentEncoding.GetBytes(stringBuilder.ToString());
		byte[] preamble = _currentEncoding.GetPreamble();
		MemoryStream memoryStream = new MemoryStream(preamble.Length + bytes.Length);
		memoryStream.Write(preamble, 0, preamble.Length);
		memoryStream.Write(bytes, 0, bytes.Length);
		memoryStream.Flush();
		return memoryStream;
	}

	public override string GetSharePointFileNameForCulture(CultureInfo ci)
	{
		string sharePointFileNameForCulture = base.GetSharePointFileNameForCulture(ci);
		return string.Format(ci, "{0}.odc", new object[1] { Path.GetFileNameWithoutExtension(sharePointFileNameForCulture) });
	}

	public override void RememberItemUrlForCulture(string fullUrl, CultureInfo culture)
	{
		if (_itemUrls == null)
		{
			_itemUrls = new Dictionary<CultureInfo, string>();
		}
		if (_itemUrls.ContainsKey(culture))
		{
			_itemUrls[culture] = fullUrl;
		}
		else
		{
			_itemUrls.Add(culture, fullUrl);
		}
	}

	public override Dictionary<string, string> GetAttributesToExportToDependents(CultureInfo ci)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!_itemUrls.ContainsKey(ci) || string.IsNullOrEmpty(_itemUrls[ci]))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.FailedToFixupExcelFile, string.Format(CultureInfo.InvariantCulture, "Element '{0}' doesn't have it's URL for culture {1}", new object[2] { Id, ci.Name }));
		}
		dictionary.Add("odcFile", _itemUrls[ci]);
		dictionary.Add("<Command>", GetCommandText(ci, xmlEncodedString: false));
		dictionary.Add("sourceFile", GetSourceFile(ci));
		dictionary.Add("<ConnectionString>", GetConnectionStringTemplateForCulture(ci));
		GetAuthentication(out var auth, out var ssoId);
		switch (auth)
		{
		case MetadataXmlHelper.AuthenticationType.None:
			dictionary.Add("<AuthenticationNone>", null);
			break;
		case MetadataXmlHelper.AuthenticationType.SingleSignOn:
			dictionary.Add("<AuthenticationSSO>", ssoId);
			break;
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no code to handle authentication type = {0}", new object[1] { auth }));
		case MetadataXmlHelper.AuthenticationType.Windows:
			break;
		}
		string flagAttributeValue = GetFlagAttributeValue(_xmlNode.Attributes["refreshOnLoad"], "1");
		dictionary.Add("refreshOnLoad", flagAttributeValue);
		flagAttributeValue = GetFlagAttributeValue(_xmlNode.Attributes["onlyUseConnectionFile"], "1");
		dictionary.Add("onlyUseConnectionFile", flagAttributeValue);
		flagAttributeValue = GetFlagAttributeValue(_xmlNode.Attributes["saveData"], "0");
		dictionary.Add("saveData", flagAttributeValue);
		flagAttributeValue = GetFlagAttributeValue(_xmlNode.Attributes["background"], "0");
		dictionary.Add("background", flagAttributeValue);
		dictionary.Add("name", GetTitle(ci));
		string propertyValueForCulture = GetPropertyValueForCulture("Comments", ci);
		if (!string.IsNullOrEmpty(propertyValueForCulture))
		{
			dictionary.Add("description", propertyValueForCulture);
		}
		return dictionary;
	}

	public override void ImportAttributesAsDependent(string itemId, Dictionary<string, string> attributesAndValues, CultureInfo ci)
	{
		if (attributesAndValues != null)
		{
			throw new NotImplementedException("There is no code for processing attributes, because the ODC MetadataItems don't depend on any other type of items");
		}
	}

	protected virtual string GetTitle(CultureInfo ci)
	{
		string text = GetPropertyValueForCulture("Title", ci);
		if (string.IsNullOrEmpty(text))
		{
			text = GetSharePointFileNameForCulture(ci);
		}
		return text;
	}

	protected virtual void AppendDescriptionNode(ref StringBuilder result, CultureInfo ci)
	{
		string propertyValueForCulture = GetPropertyValueForCulture("Comments", ci);
		if (!string.IsNullOrEmpty(propertyValueForCulture))
		{
			result.AppendFormat("  <o:Description>{0}</o:Description>{1}", propertyValueForCulture, "\r\n");
		}
	}

	protected virtual void AppendKeywordsNode(ref StringBuilder result, CultureInfo ci)
	{
		string propertyValueForCulture = GetPropertyValueForCulture("Keywords", ci);
		if (!string.IsNullOrEmpty(propertyValueForCulture))
		{
			result.AppendFormat("  <o:Keywords>{0}</o:Keywords>{1}", propertyValueForCulture, "\r\n");
		}
	}

	protected virtual void AppendAuthenticationNode(ref StringBuilder result, MetadataXmlHelper.AuthenticationType authType, string ssoId)
	{
		switch (authType)
		{
		case MetadataXmlHelper.AuthenticationType.None:
			result.AppendFormat("   <odc:CredentialsMethod>None</odc:CredentialsMethod>{0}", "\r\n");
			break;
		case MetadataXmlHelper.AuthenticationType.SingleSignOn:
			result.AppendFormat("   <odc:SSOApplicationID>{0}</odc:SSOApplicationID>{1}", ssoId, "\r\n");
			result.AppendFormat("   <odc:CredentialsMethod>Stored</odc:CredentialsMethod>{0}", "\r\n");
			break;
		default:
			throw new NotImplementedException(string.Format(CultureInfo.InvariantCulture, "There is no code to handle authentication type: {0}", new object[1] { authType }));
		case MetadataXmlHelper.AuthenticationType.Windows:
			break;
		}
	}

	protected virtual void GetAuthentication(out MetadataXmlHelper.AuthenticationType auth, out string ssoId)
	{
		ssoId = null;
		XmlAttribute xmlAttribute = _xmlNode.Attributes["authentication"];
		if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.InnerText))
		{
			auth = MetadataXmlHelper.AuthenticationType.Windows;
			return;
		}
		if (xmlAttribute.InnerText.Equals("windows", StringComparison.OrdinalIgnoreCase) || xmlAttribute.InnerText.Equals("windows authentication", StringComparison.OrdinalIgnoreCase) || xmlAttribute.InnerText.Equals("win", StringComparison.OrdinalIgnoreCase) || xmlAttribute.InnerText.Equals("winauth", StringComparison.OrdinalIgnoreCase) || xmlAttribute.InnerText.Equals("win auth", StringComparison.OrdinalIgnoreCase))
		{
			auth = MetadataXmlHelper.AuthenticationType.Windows;
			return;
		}
		if (xmlAttribute.InnerText.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			auth = MetadataXmlHelper.AuthenticationType.None;
			return;
		}
		if (xmlAttribute.InnerText.StartsWith("sso", StringComparison.OrdinalIgnoreCase))
		{
			string[] array = xmlAttribute.InnerText.Split('=');
			if (array.Length != 2)
			{
				throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "The '{0}' data connection has an invalid value for attribute '{1}': {2}", new object[3] { Id, "authentication", xmlAttribute.InnerText }));
			}
			ssoId = array[1].Trim();
			auth = MetadataXmlHelper.AuthenticationType.SingleSignOn;
			return;
		}
		throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "The '{0}' data connection has an invalid value for attribute '{1}': {2}", new object[3] { Id, "authentication", xmlAttribute.InnerText }));
	}

	protected virtual string GetCommandText(CultureInfo ci, bool xmlEncodedString)
	{
		XmlNode xmlNode = _xmlNode.SelectSingleNode("command");
		if (xmlNode == null || string.IsNullOrEmpty(xmlNode.InnerText))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "The '{0}' data connection does not have the <{1}> node defined correctly. This node has the command that needs to be executed to obtain the data.", new object[2] { Id, "command" }));
		}
		if (!xmlEncodedString)
		{
			return xmlNode.InnerText;
		}
		return xmlNode.InnerXml;
	}

	protected virtual string GetSourceFile(CultureInfo ci)
	{
		return "";
	}

	protected virtual string GetConnectionStringTemplateForCulture(CultureInfo ci)
	{
		return "";
	}

	protected static string GetCustomFieldStringFromMarker(string marker, Dictionary<Guid, string[]> customFieldColumnNames)
	{
		Guid cfUid;
		try
		{
			cfUid = new Guid(marker);
		}
		catch (Exception inner)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.LocalizationFailed, string.Format(CultureInfo.InvariantCulture, "Invalid custom field UID encountered: {0}", new object[1] { marker }), inner);
		}
		return GetCustomFieldStringFromMarker(cfUid, defaultLanguage: true, customFieldColumnNames);
	}

	protected static string GetCustomFieldStringFromMarker(Guid cfUid, bool defaultLanguage, Dictionary<Guid, string[]> customFieldColumnNames)
	{
		if (customFieldColumnNames.ContainsKey(cfUid))
		{
			return customFieldColumnNames[cfUid][(!defaultLanguage) ? 1u : 0u];
		}
		throw new PsReportCenterException(PsReportCenterException.ErrorCodes.LocalizationFailed, string.Format(CultureInfo.InvariantCulture, "Failed to get the custom field name for '{0}'", new object[1] { cfUid }));
	}

	private string GetFlagAttributeValue(XmlAttribute attribute, string defaultValue)
	{
		if (attribute == null || string.IsNullOrEmpty(attribute.InnerText))
		{
			return defaultValue;
		}
		if (attribute.InnerText.Equals("1", StringComparison.Ordinal) || attribute.InnerText.Equals("y", StringComparison.OrdinalIgnoreCase) || attribute.InnerText.Equals("yes", StringComparison.OrdinalIgnoreCase) || attribute.InnerText.Equals("on", StringComparison.OrdinalIgnoreCase))
		{
			return "1";
		}
		if (attribute.InnerText.Equals("0", StringComparison.Ordinal) || attribute.InnerText.Equals("n", StringComparison.OrdinalIgnoreCase) || attribute.InnerText.Equals("no", StringComparison.OrdinalIgnoreCase) || attribute.InnerText.Equals("off", StringComparison.OrdinalIgnoreCase))
		{
			return "0";
		}
		return defaultValue;
	}
}
