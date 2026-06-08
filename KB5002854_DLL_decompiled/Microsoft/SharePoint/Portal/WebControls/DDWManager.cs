using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DDWManager : XslCore
{
	protected Hashtable hashTable = new Hashtable();

	protected IView bdcView;

	public DDWManager(XmlDocument xmlDom, View oldView, IView bdcView)
		: base(xmlDom, oldView)
	{
		this.bdcView = bdcView;
	}

	public virtual bool CheckFormFields()
	{
		XmlNodeList nodesInsideTemplate = GetNodesInsideTemplate("dvt_1.rowview", "./tr/td/table/tr");
		IList<string> allDisplayableFields = GetAllDisplayableFields();
		if (nodesInsideTemplate.Count != allDisplayableFields.Count)
		{
			return false;
		}
		RowEntity[] array = new RowEntity[allDisplayableFields.Count];
		for (int i = 0; i < allDisplayableFields.Count; i = checked(i + 1))
		{
			XmlNode xmlNode = nodesInsideTemplate[i];
			string text = "@" + XmlConvert.EncodeLocalName(allDisplayableFields[i]);
			string xpath = "//*[@*[contains(., '" + text + "')]]";
			if (xmlNode.SelectSingleNode(xpath) == null)
			{
				return false;
			}
			array[i] = new RowEntity();
			array[i].tdNode = xmlNode;
			array[i].thNode = null;
			hashTable[text] = array[i];
		}
		return true;
	}

	public IList<string> GetAllDisplayableFields()
	{
		return GetAllDisplayableFieldsFromView(view, bdcView.Entity);
	}

	public static IList<string> GetAllDisplayableFieldsFromView(View viewToProcess, IEntity entity)
	{
		IList<string> list = null;
		if (viewToProcess != null)
		{
			list = new List<string>(viewToProcess.Fields);
			if (viewToProcess.DisplayStreamableFields)
			{
				foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)entity).GetMethodInstances((MethodInstanceType)16)).Values)
				{
					list.Add(((IMetadataStruct)value).Name);
				}
			}
		}
		return list;
	}

	public virtual bool IsViewMatchXsl()
	{
		if (viewXslDom == null || view == null || bdcView == null)
		{
			return false;
		}
		IList<string> allDisplayableFields = GetAllDisplayableFields();
		checked
		{
			for (int i = 0; i < allDisplayableFields.Count; i++)
			{
				if (GetParamNode("ColName_" + i.ToString(CultureInfo.InvariantCulture)) == null)
				{
					return false;
				}
			}
			string[] array = new string[3] { "dvt_1", "dvt_1.body", "dvt_1.rowview" };
			for (int j = 0; j < array.Length; j++)
			{
				if (GetTemplateNode(array[j]) == null)
				{
					return false;
				}
			}
			if (!CheckFormFields())
			{
				return false;
			}
			return true;
		}
	}

	public virtual bool MergeXsl(XmlDocument newXslDom, View newView)
	{
		viewXslDom = newXslDom;
		IList<string> allDisplayableFieldsFromView = GetAllDisplayableFieldsFromView(newView, bdcView.Entity);
		for (int i = 0; i < allDisplayableFieldsFromView.Count; i = checked(i + 1))
		{
			string key = "@" + XmlConvert.EncodeLocalName(allDisplayableFieldsFromView[i]);
			if (hashTable[key] is RowEntity rowEntity)
			{
				XmlNodeList nodesInsideTemplate = GetNodesInsideTemplate("dvt_1.rowview", "./tr/td/table/tr");
				XmlNode xmlNode = nodesInsideTemplate[i];
				XmlNode xmlNode2 = newXslDom.ImportNode(rowEntity.tdNode, deep: true);
				((XmlElement)xmlNode2.SelectSingleNode(".//xsl:value-of[starts-with(@select, '$ColName_')]", base.NamespaceManager))?.SetAttribute("select", "$ColName_" + i.ToString(CultureInfo.InvariantCulture));
				xmlNode.ParentNode.ReplaceChild(xmlNode2, xmlNode);
			}
		}
		return true;
	}
}
