using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchTopologySettings
{
	internal XmlDocument TopologyXmlDocument { get; private set; }

	internal string SearchServiceApplicationName { get; private set; }

	internal Guid SearchServiceApplicationObjectId { get; private set; }

	internal List<string> SearchComponentsServerList { get; private set; }

	internal bool QueryGraph { get; private set; }

	public SearchTopologySettings(XmlReader topologyXmlReader)
	{
		SearchComponentsServerList = new List<string>();
		ReadSettingsFromTopologyXml(topologyXmlReader);
	}

	private void ReadSettingsFromTopologyXml(XmlReader topologyXmlReader)
	{
		TopologyXmlDocument = SearchTopologyXmlTransformer.LoadXmlDocument(topologyXmlReader);
		XmlNode xmlNode = TopologyXmlDocument["Topology"];
		if (xmlNode == null)
		{
			throw TopologySettingsFormatException.MissingTag("Topology", TopologyXmlDocument);
		}
		LoadSettingsFromTopologyXmlNode(xmlNode);
	}

	private void LoadSettingsFromTopologyXmlNode(XmlNode topologyNode)
	{
		XmlNode xmlNode = topologyNode["QueryGraph"];
		if (xmlNode != null)
		{
			QueryGraph = bool.Parse(xmlNode.InnerText);
		}
		XmlNode xmlNode2 = topologyNode["SearchServiceApplicationId"];
		if (xmlNode2 != null)
		{
			SearchServiceApplicationName = xmlNode2.InnerText;
		}
		XmlNode xmlNode3 = topologyNode["SearchServiceApplicationObjectId"];
		if (xmlNode3 != null)
		{
			SearchServiceApplicationObjectId = new Guid(xmlNode3.InnerText);
		}
		XmlNode xmlNode4 = topologyNode["Components"];
		if (xmlNode4 == null)
		{
			throw TopologySettingsFormatException.MissingTag("Components", topologyNode);
		}
		foreach (XmlNode childNode in xmlNode4.ChildNodes)
		{
			try
			{
				string innerText = childNode["Server"].InnerText;
				if (!string.IsNullOrEmpty(innerText) && !SearchComponentsServerList.Contains(innerText))
				{
					SearchComponentsServerList.Add(innerText);
				}
			}
			catch (NullReferenceException ex)
			{
				ULS.SendTraceTag(1357070u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search component doesn't contain a server name property: {0}.", ex.GetType());
				throw TopologySettingsFormatException.MissingTag("Server", childNode);
			}
		}
	}
}
