using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal abstract class MetadataItemBase
{
	protected string _id;

	protected ProjectServerReportCenter.DocLibrary _targetDocLib;

	protected XmlNode _xmlNode;

	protected IHelpersFactory _helpersFactory;

	private string[] _cachedPropertyNames;

	public virtual string Id => _id;

	public virtual ProjectServerReportCenter.DocLibrary TargetDocLib => _targetDocLib;

	public MetadataItemBase(IHelpersFactory helpersFactory, XmlNode metadataXmlNodeRef)
	{
		_helpersFactory = helpersFactory;
		_xmlNode = metadataXmlNodeRef;
		_id = GetItemId();
	}

	public virtual DeployDataSourceInfo FindTargetDBInfo(Dictionary<ProjectServerReportCenter.ContentTarget, DeployDataSourceInfo> dbsInfo)
	{
		ProjectServerReportCenter.ContentTarget targetAttributeValue = MetadataXmlHelper.GetTargetAttributeValue(_xmlNode);
		if (dbsInfo.ContainsKey(targetAttributeValue))
		{
			return dbsInfo[targetAttributeValue];
		}
		return null;
	}

	public abstract string GetSubfolderNameForCulture(DeployDataSourceInfo dbInfo, CultureInfo ci);

	public virtual string GetSharePointFileNameForCulture(CultureInfo ci)
	{
		XmlAttribute sharePointNameAttribute = GetSharePointNameAttribute();
		if (sharePointNameAttribute == null || string.IsNullOrEmpty(sharePointNameAttribute.InnerText))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "The '{0}' item doesn't have the SharePoint file name defined (node <{1}>, attribute '{2}')", new object[3] { Id, "SharePoint", "name" }));
		}
		return _helpersFactory.GetUniqueLocalizationProvider().GetLocalizedFileName(sharePointNameAttribute.InnerText, ci);
	}

	public virtual string[] GetExistingPropertiesNames()
	{
		if (_cachedPropertyNames == null)
		{
			XmlNodeList sharePointPropertiesNodes = GetSharePointPropertiesNodes();
			if (sharePointPropertiesNodes == null || sharePointPropertiesNodes.Count == 0)
			{
				ULS.SendTraceTag(1702066737u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "There seem to be no SharepointProperties defined for '{0}'", new object[1] { Id }));
				return new string[0];
			}
			List<string> list = new List<string>();
			foreach (XmlNode item in sharePointPropertiesNodes)
			{
				XmlAttribute xmlAttribute = item.Attributes["name"];
				if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.InnerText))
				{
					ULS.SendTraceTag(1702066738u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "There is at least one SharepointProperties of '{0}' that is not correctly defined: It is missing its '{1}' attribute. All such properties will be ignored!", new object[2] { Id, "name" }));
				}
				else
				{
					list.Add(xmlAttribute.InnerText);
				}
			}
			_cachedPropertyNames = list.ToArray();
		}
		return _cachedPropertyNames;
	}

	public virtual string GetPropertyValueForCulture(string propertyName, CultureInfo ci)
	{
		XmlNode sharePointPropertyByName = GetSharePointPropertyByName(propertyName);
		if (sharePointPropertyByName == null)
		{
			ULS.SendTraceTag(1702066739u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not find the property '{0}' of the metadata item '{1}'", new object[2] { propertyName, Id }));
			return null;
		}
		if (string.IsNullOrEmpty(sharePointPropertyByName.InnerText))
		{
			return string.Empty;
		}
		return _helpersFactory.GetUniqueLocalizationProvider().GetStringValue(sharePointPropertyByName.InnerText, ci);
	}

	public abstract Stream GetItemContentForCulture(string rootMetadataPath, DeployDataSourceInfo dbInfo, CultureInfo ci);

	public abstract Dictionary<string, string> GetAttributesToExportToDependents(CultureInfo ci);

	public abstract void ImportAttributesAsDependent(string itemId, Dictionary<string, string> attributesAndValues, CultureInfo ci);

	public abstract void RememberItemUrlForCulture(string fullUrl, CultureInfo culture);

	private string GetItemId()
	{
		XmlAttribute xmlAttribute = _xmlNode.Attributes["id"];
		if (xmlAttribute == null)
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "There is at least one <{0}> node that's missing '{1}' attribute", new object[2] { _xmlNode.Name, "id" }));
		}
		if (string.IsNullOrEmpty(xmlAttribute.InnerText))
		{
			throw new PsReportCenterException(PsReportCenterException.ErrorCodes.InvalidMetadata, string.Format(CultureInfo.InvariantCulture, "There is at least one <{0}> node whose '{1}' attribute has no value defined", new object[2] { _xmlNode.Name, "id" }));
		}
		return xmlAttribute.InnerText;
	}

	private XmlNodeList GetSharePointPropertiesNodes()
	{
		return _xmlNode.SelectNodes(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { "SharePoint", "property" }));
	}

	private XmlNode GetSharePointPropertyByName(string propertyName)
	{
		return _xmlNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "{0}/{1}[@{2}='{3}']", "SharePoint", "property", "name", propertyName));
	}

	private XmlAttribute GetSharePointNameAttribute()
	{
		XmlNode xmlNode = _xmlNode.SelectSingleNode("SharePoint");
		return xmlNode.Attributes["fileName"];
	}
}
