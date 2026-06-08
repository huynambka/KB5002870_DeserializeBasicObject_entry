using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal sealed class XmlDataSourceView : DataSourceView
{
	private BaseXmlDataSource _owner;

	public XmlDataSourceView(BaseXmlDataSource owner, string name)
		: base(owner, name)
	{
		_owner = owner;
	}

	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
	{
		arguments.RaiseUnsupportedCapabilitiesError(this);
		XmlNodeList xmlNodeList = HierarchicalViewHelper.SelectNodesOnDocument(_owner.GetXmlDocument(), null, _owner.XPath);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (XmlNode item in xmlNodeList)
		{
			if (item.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			XmlAttributeCollection attributes = item.Attributes;
			if (attributes != null)
			{
				foreach (XmlAttribute item2 in attributes)
				{
					if (!(item2.Prefix == "xmlns"))
					{
						dictionary["@" + item2.Name] = null;
					}
				}
			}
			foreach (XmlNode childNode in item.ChildNodes)
			{
				string key = childNode.Name;
				if (childNode.NodeType == XmlNodeType.Text && !string.IsNullOrEmpty(childNode.InnerText))
				{
					key = "text()";
				}
				dictionary[key] = null;
			}
		}
		string[] array = new string[dictionary.Count];
		dictionary.Keys.CopyTo(array, 0);
		XmlDataSourcePropertyDescriptor[] array2 = new XmlDataSourcePropertyDescriptor[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = new XmlDataSourcePropertyDescriptor(array[i]);
		}
		PropertyDescriptorCollection propDescs = new PropertyDescriptorCollection(array2);
		ArrayList arrayList = new ArrayList(xmlNodeList.Count);
		foreach (XmlNode item3 in xmlNodeList)
		{
			if (item3.NodeType == XmlNodeType.Element)
			{
				arrayList.Add(new XmlDataSourceNodeDescriptor(item3, propDescs));
			}
		}
		return arrayList;
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}
}
