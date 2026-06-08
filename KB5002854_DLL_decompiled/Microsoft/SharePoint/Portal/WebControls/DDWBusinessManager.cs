using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DDWBusinessManager : DDWManager
{
	public DDWBusinessManager(XmlDocument xmlDom, View oldView, IView bdcView)
		: base(xmlDom, oldView, bdcView)
	{
	}

	public override bool CheckFormFields()
	{
		return true;
	}

	public override bool IsViewMatchXsl()
	{
		if (!base.IsViewMatchXsl())
		{
			return false;
		}
		string[] array = new string[3] { "dvt.headerfield", "dvt_1.navigation", "dvt_1.commandheader" };
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (GetTemplateNode(array[i]) == null)
				{
					return false;
				}
			}
			XmlNodeList nodesInsideTemplate = GetNodesInsideTemplate("dvt_1.rowview", "./tr/td");
			IList<string> allDisplayableFields = GetAllDisplayableFields();
			if (nodesInsideTemplate == null || nodesInsideTemplate.Count != allDisplayableFields.Count)
			{
				return false;
			}
			RowEntity[] array2 = new RowEntity[allDisplayableFields.Count];
			for (int j = 0; j < nodesInsideTemplate.Count; j++)
			{
				XmlNode xmlNode = nodesInsideTemplate[j];
				string text = "@" + XmlConvert.EncodeLocalName(allDisplayableFields[j]);
				string xpath = "//*[@*[contains(., '" + text + "')]]";
				if (xmlNode.SelectSingleNode(xpath) == null)
				{
					return false;
				}
				array2[j] = new RowEntity();
				array2[j].tdNode = xmlNode;
			}
			XmlNodeList nodesInsideTemplate2 = GetNodesInsideTemplate("dvt_1", "//table/tr/th");
			if (nodesInsideTemplate2 == null || nodesInsideTemplate2.Count != allDisplayableFields.Count)
			{
				return false;
			}
			for (int k = 0; k < nodesInsideTemplate2.Count; k++)
			{
				XmlNode xmlNode2 = nodesInsideTemplate2[k];
				string text2 = "@" + XmlConvert.EncodeLocalName(allDisplayableFields[k]);
				string xpath2 = "//*[contains(., '" + text2 + "')]";
				if (xmlNode2.SelectSingleNode(xpath2) == null)
				{
					return false;
				}
				array2[k].thNode = xmlNode2;
				hashTable[text2] = array2[k];
			}
			string[] array3 = new string[6] { "dvt_StyleName", "Rows", "dvt_RowCount", "RowLimit", "FirstRow", "LastRow" };
			for (int l = 0; l < array3.Length; l++)
			{
				XmlNode variableNodeInTemplate;
				if ((variableNodeInTemplate = GetVariableNodeInTemplate("dvt_1", array3[l])) == null)
				{
					return false;
				}
				if (l == 0)
				{
					string text3 = variableNodeInTemplate.InnerText.Trim();
					if (!text3.Equals("table", StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	public override bool MergeXsl(XmlDocument newXslDom, View newView)
	{
		viewXslDom = newXslDom;
		IList<string> allDisplayableFields = GetAllDisplayableFields();
		for (int i = 0; i < allDisplayableFields.Count; i = checked(i + 1))
		{
			string text = "@" + XmlConvert.EncodeLocalName(allDisplayableFields[i]);
			if (!(hashTable[text] is RowEntity rowEntity))
			{
				continue;
			}
			XmlNodeList nodesInsideTemplate = GetNodesInsideTemplate("dvt_1.rowview", "./tr/td");
			XmlNode xmlNode = nodesInsideTemplate[i];
			XmlNode xmlNode2 = newXslDom.ImportNode(rowEntity.tdNode, deep: true);
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode(".//SharePoint:Menu", base.NamespaceManager);
			if (xmlNode3 != null)
			{
				string text2 = base.NamespaceManager.LookupNamespace("xsl");
				if (text2 != null)
				{
					XmlElement xmlElement = xmlNode2.OwnerDocument.CreateElement("xsl", "value-of", text2);
					if (xmlElement != null)
					{
						xmlElement.SetAttribute("select", text);
						XmlNode xmlNode4 = xmlNode3.SelectSingleNode("ancestor::xsl:choose", base.NamespaceManager);
						xmlNode4?.ParentNode.ReplaceChild(xmlElement, xmlNode4);
					}
				}
			}
			XmlNode xmlNode5 = null;
			if (text == "@" + XmlConvert.EncodeLocalName(newView.TitleField))
			{
				XmlNode xmlNode6 = xmlNode.SelectSingleNode(".//SharePoint:Menu", base.NamespaceManager);
				if (xmlNode6 != null)
				{
					xmlNode5 = xmlNode6.SelectSingleNode("ancestor::xsl:choose", base.NamespaceManager);
					if (xmlNode5 != null)
					{
						xmlNode5 = xmlNode5.ParentNode.RemoveChild(xmlNode5);
					}
				}
			}
			xmlNode.ParentNode.ReplaceChild(xmlNode2, xmlNode);
			if (xmlNode5 != null)
			{
				XmlNode xmlNode7 = xmlNode2.SelectSingleNode(".//xsl:value-of[@select='" + text + "']", base.NamespaceManager);
				xmlNode7?.ParentNode.ReplaceChild(xmlNode5, xmlNode7);
			}
			XmlNodeList nodesInsideTemplate2 = GetNodesInsideTemplate("dvt_1", "//table/tr/th");
			XmlNode xmlNode8 = nodesInsideTemplate2[i];
			xmlNode2 = newXslDom.ImportNode(rowEntity.thNode, deep: true);
			xmlNode8.ParentNode.ReplaceChild(xmlNode2, xmlNode8);
		}
		return true;
	}
}
