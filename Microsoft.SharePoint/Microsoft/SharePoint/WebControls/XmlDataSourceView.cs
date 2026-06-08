using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003031 RID: 12337
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class XmlDataSourceView : DataSourceView
	{
		// Token: 0x0601DE0B RID: 122379 RVA: 0x00A50F74 File Offset: 0x00A4F174
		public XmlDataSourceView(BaseXmlDataSource owner, string name)
			: base(owner, name)
		{
			this._owner = owner;
		}

		// Token: 0x0601DE0C RID: 122380 RVA: 0x00A50F88 File Offset: 0x00A4F188
		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			arguments.RaiseUnsupportedCapabilitiesError(this);
			XmlNodeList xmlNodeList = HierarchicalViewHelper.SelectNodesOnDocument(this._owner.GetXmlDocument(), null, this._owner.XPath);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlAttributeCollection attributes = xmlNode.Attributes;
					if (attributes != null)
					{
						foreach (object obj2 in attributes)
						{
							XmlAttribute xmlAttribute = (XmlAttribute)obj2;
							if (!(xmlAttribute.Prefix == "xmlns"))
							{
								dictionary["@" + xmlAttribute.Name] = null;
							}
						}
					}
					foreach (object obj3 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj3;
						string text = xmlNode2.Name;
						if (xmlNode2.NodeType == XmlNodeType.Text && !string.IsNullOrEmpty(xmlNode2.InnerText))
						{
							text = "text()";
						}
						dictionary[text] = null;
					}
				}
			}
			string[] array = new string[dictionary.Count];
			dictionary.Keys.CopyTo(array, 0);
			XmlDataSourcePropertyDescriptor[] array2 = new XmlDataSourcePropertyDescriptor[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = new XmlDataSourcePropertyDescriptor(array[i]);
			}
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(array2);
			ArrayList arrayList = new ArrayList(xmlNodeList.Count);
			foreach (object obj4 in xmlNodeList)
			{
				XmlNode xmlNode3 = (XmlNode)obj4;
				if (xmlNode3.NodeType == XmlNodeType.Element)
				{
					arrayList.Add(new XmlDataSourceNodeDescriptor(xmlNode3, propertyDescriptorCollection));
				}
			}
			return arrayList;
		}

		// Token: 0x0601DE0D RID: 122381 RVA: 0x00A511FC File Offset: 0x00A4F3FC
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x04019017 RID: 102423
		private BaseXmlDataSource _owner;
	}
}
