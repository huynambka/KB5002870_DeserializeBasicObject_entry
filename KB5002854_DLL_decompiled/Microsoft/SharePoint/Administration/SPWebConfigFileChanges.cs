using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("9B0E7DE4-847D-42cf-A84F-99CD76D4F1E6")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWebConfigFileChanges : SPPersistedObject
{
	[Persisted]
	private SortedList WebConfigChildNodes;

	[Persisted]
	private SortedList WebConfigAttrChanges;

	[Persisted]
	private SortedList WebConfigSections;

	private static string s_BaseName = "WebConfigChanges - ";

	internal static string GenerateName(Guid serverId)
	{
		return s_BaseName + serverId.ToString();
	}

	public SPWebConfigFileChanges()
	{
	}

	public SPWebConfigFileChanges(Guid serverId, SPWebApplication web)
		: base(GenerateName(serverId), web)
	{
		WebConfigChildNodes = new SortedList();
		WebConfigAttrChanges = new SortedList();
		WebConfigSections = new SortedList();
	}

	public bool Equals(SPWebConfigFileChanges webcfg)
	{
		if (webcfg == null)
		{
			return false;
		}
		if (!SortedListCompare(WebConfigSections, webcfg.WebConfigSections))
		{
			return false;
		}
		if (!SortedListCompare(WebConfigChildNodes, webcfg.WebConfigChildNodes))
		{
			return false;
		}
		if (!SortedListCompare(WebConfigAttrChanges, webcfg.WebConfigAttrChanges))
		{
			return false;
		}
		return true;
	}

	public void RemoveModificationsWebConfigXmlDocument(XmlDocument xdWebConfig)
	{
		if (WebConfigChildNodes != null)
		{
			IList valueList = WebConfigChildNodes.GetValueList();
			int count = WebConfigChildNodes.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				SPWebConfigModification sPWebConfigModification = (SPWebConfigModification)valueList[num];
				XmlNode xmlNode = xdWebConfig.SelectSingleNode(sPWebConfigModification.Path);
				if (xmlNode != null)
				{
					XmlNode xmlNode2 = xmlNode.SelectSingleNode(sPWebConfigModification.Name);
					if (xmlNode2 != null)
					{
						ULS.SendTraceTag(943208290u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing web config node - Path {0} Node name {1} ", sPWebConfigModification.Path, sPWebConfigModification.Name);
						xmlNode.RemoveChild(xmlNode2);
					}
				}
			}
		}
		if (WebConfigAttrChanges == null)
		{
			return;
		}
		foreach (SPWebConfigModification value in WebConfigAttrChanges.Values)
		{
			XmlNode xmlNode3 = xdWebConfig.SelectSingleNode(value.Path);
			if (xmlNode3 is XmlElement xmlElement)
			{
				if (value.PreviousAttrValue.Length != 0)
				{
					ULS.SendTraceTag(943208291u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Changing web config attribute - Path {0} Attr name {1} Attr value {2}", value.Path, value.Name, value.PreviousAttrValue);
					xmlElement.SetAttribute(value.Name, value.PreviousAttrValue);
				}
				else
				{
					ULS.SendTraceTag(943208292u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing web config attribute - Path {0} Attribute name {1} ", value.Path, value.Name);
					xmlElement.RemoveAttribute(value.Name);
				}
			}
		}
	}

	public void RebuildListModifications(Collection<SPWebConfigModification> changes)
	{
		WebConfigChildNodes.Clear();
		WebConfigAttrChanges.Clear();
		AddListModifications(changes);
	}

	public void AddListModifications(Collection<SPWebConfigModification> changes)
	{
		foreach (SPWebConfigModification change in changes)
		{
			string key = change.Path + "/" + change.Name;
			SPWebConfigModification sPWebConfigModification = null;
			switch (change.Type)
			{
			case SPWebConfigModification.SPWebConfigModificationType.EnsureChildNode:
				if ((sPWebConfigModification = (SPWebConfigModification)WebConfigChildNodes[key]) != null)
				{
					if (change.Sequence >= sPWebConfigModification.Sequence)
					{
						WebConfigChildNodes[key] = change;
					}
				}
				else
				{
					WebConfigChildNodes.Add(key, change);
				}
				break;
			case SPWebConfigModification.SPWebConfigModificationType.EnsureSection:
				if ((sPWebConfigModification = (SPWebConfigModification)WebConfigSections[key]) == null)
				{
					WebConfigSections.Add(key, change);
				}
				break;
			case SPWebConfigModification.SPWebConfigModificationType.EnsureAttribute:
				if ((sPWebConfigModification = (SPWebConfigModification)WebConfigAttrChanges[key]) != null)
				{
					if (change.Sequence >= sPWebConfigModification.Sequence)
					{
						WebConfigAttrChanges[key] = change;
					}
				}
				else
				{
					WebConfigAttrChanges.Add(key, change);
				}
				break;
			}
		}
	}

	public void ApplyModificationsWebConfigXmlDocument(XmlDocument xdWebConfig, string filepath)
	{
		SPAspConfigurationFile.EnsureSystemWebServerSection(xdWebConfig);
		foreach (SPWebConfigModification value in WebConfigSections.Values)
		{
			XmlNode xmlNode = xdWebConfig.SelectSingleNode(value.Path);
			if (xmlNode == null)
			{
				ULS.SendTraceTag(1714842467u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Error when adding web config Section - Path {0} Node name {1}. Path NOT FOUND in web.config file {2}.", value.Path, value.Name, filepath);
				throw new SPException(SPResource.GetString("WebConfigModNodeNotFound", filepath, value.Path));
			}
			if (xmlNode != null && xmlNode.SelectSingleNode(value.Name) == null)
			{
				ULS.SendTraceTag(943208302u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Adding web config Section - Path {0} Node name {1} in web.config file {2}", value.Path, value.Name, filepath);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<");
				stringBuilder.Append(value.Name);
				stringBuilder.Append("></");
				stringBuilder.Append(value.Name);
				stringBuilder.Append(">");
				xmlNode.InnerXml += stringBuilder.ToString();
			}
		}
		foreach (SPWebConfigModification value2 in WebConfigChildNodes.Values)
		{
			XmlNode xmlNode2 = xdWebConfig.SelectSingleNode(value2.Path);
			if (xmlNode2 == null)
			{
				ULS.SendTraceTag(1714842468u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Error setting web.config node value Path - {0} Node name - {1} Node value - {2}. Path NOT FOUND in web.config file {3}", value2.Path, value2.Name, value2.Value, filepath);
				throw new SPException(SPResource.GetString("WebConfigModNodeNotFound", filepath, value2.Path));
			}
			if (xmlNode2.SelectSingleNode(value2.Name) == null)
			{
				if (value2.Value.Length == 0)
				{
					ULS.SendTraceTag(1714842469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WebConfigModification: Empty node value in WebConfigModification for update node. Path - {0} Name - {1}", value2.Path, value2.Name);
					throw new SPException(SPResource.GetString("WebConfigEmptyChildNodeValue", value2.Name));
				}
				ULS.SendTraceTag(946303032u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Adding web config node - Path - {0} Node name - {1} Node value - {2} in web.config file {3}", value2.Path, value2.Name, value2.Value, filepath);
				xmlNode2.InnerXml += value2.Value;
			}
			else
			{
				ULS.SendTraceTag(946303033u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WebConfigModification: Node already exists in web.config file {0} Path - {1} Node name - {2}", filepath, value2.Path, value2.Name);
			}
		}
		foreach (SPWebConfigModification value3 in WebConfigAttrChanges.Values)
		{
			XmlNode xmlNode3 = xdWebConfig.SelectSingleNode(value3.Path);
			if (!(xmlNode3 is XmlElement xmlElement))
			{
				ULS.SendTraceTag(1714842470u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "WebConfigModification: Error setting web.config attribute value. Path - {0} Attribute name - {1} Attribute value - {2}. Path NOT FOUND in web.config file {3}", value3.Path, value3.Name, value3.Value, filepath);
				throw new SPException(SPResource.GetString("WebConfigModNodeNotFound", filepath, value3.Path));
			}
			if (xmlElement != null)
			{
				value3.PreviousAttrValue = xmlElement.GetAttribute(value3.Name);
				ULS.SendTraceTag(943208304u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "WebConfigModification: Setting web config Attribute - Path - {0} Attribute name - {1} Attribute value - {2} in web.config file {3}", value3.Path, value3.Name, value3.Value, filepath);
				xmlElement.SetAttribute(value3.Name, value3.Value);
			}
		}
	}

	private bool SortedListCompare(SortedList lst1, SortedList lst2)
	{
		if (lst1.Count != lst2.Count)
		{
			return false;
		}
		IList valueList = lst1.GetValueList();
		IList valueList2 = lst2.GetValueList();
		for (int i = 0; i < lst1.Count; i++)
		{
			SPWebConfigModification sPWebConfigModification = (SPWebConfigModification)valueList[i];
			SPWebConfigModification obj = (SPWebConfigModification)valueList2[i];
			if (!sPWebConfigModification.Equals(obj))
			{
				return false;
			}
		}
		return true;
	}
}
