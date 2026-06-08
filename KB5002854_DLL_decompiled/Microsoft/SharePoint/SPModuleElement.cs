using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPModuleElement : SPElementDefinition
{
	private List<string> m_ModuleFilesList;

	public static string RootTag => "Module";

	public string Name => GetRootAttrVal("Name");

	public string Url => GetRootAttrVal("Url");

	public string Path => GetRootAttrVal("Path");

	internal List<string> ModuleFiles
	{
		get
		{
			if (m_ModuleFilesList == null)
			{
				m_ModuleFilesList = new List<string>();
				XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes(SPElementDefinition.WssPrefix + "File", base.NamespaceManager);
				foreach (XmlNode item in xmlNodeList)
				{
					XmlAttribute xmlAttribute = item.Attributes["Url"];
					if (xmlAttribute == null)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(3768898u, ULSCat.msoulscat_WSS_General, "InvalidXMLInModuleElement");
					}
					else
					{
						m_ModuleFilesList.Add(item.Attributes["Url"].Value);
					}
				}
			}
			return m_ModuleFilesList;
		}
	}

	internal override bool SupportsAppLogicUpgrade(SPWeb web)
	{
		XmlAttribute xmlAttribute = base.XmlDefinition.Attributes["IncludeFolders"];
		if (xmlAttribute == null)
		{
			return true;
		}
		return false;
	}

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		SPModule.ActivateFromFeature(web: (web == null) ? site.RootWeb : web, featdef: base.FeatureDefinition, xnModule: (base.XmlDefinitionWithListIds != null) ? base.XmlDefinitionWithListIds : base.XmlDefinitionWithResourceTokens);
	}
}
