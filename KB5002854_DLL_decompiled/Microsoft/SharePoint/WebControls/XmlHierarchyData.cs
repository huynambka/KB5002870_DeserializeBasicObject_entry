using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal sealed class XmlHierarchyData : IHierarchyData, ICustomTypeDescriptor
{
	private class XmlHierarchyDataPropertyDescriptor : PropertyDescriptor
	{
		private string _name;

		public override Type ComponentType => typeof(XmlHierarchyData);

		public override bool IsReadOnly => true;

		public override Type PropertyType => typeof(string);

		public XmlHierarchyDataPropertyDescriptor(string name)
			: base(name, null)
		{
			_name = name;
		}

		public override bool CanResetValue(object o)
		{
			return false;
		}

		public override object GetValue(object o)
		{
			if (o is XmlHierarchyData xmlHierarchyData)
			{
				switch (_name)
				{
				case "#Name":
					return xmlHierarchyData._item.Name;
				case "#Value":
					return xmlHierarchyData._item.Value;
				case "#InnerText":
					return xmlHierarchyData._item.InnerText;
				case "#Text":
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (XmlNode childNode in xmlHierarchyData._item.ChildNodes)
					{
						if (childNode.NodeType == XmlNodeType.Text)
						{
							stringBuilder.Append(childNode.InnerText);
						}
					}
					return stringBuilder.ToString();
				}
				}
				XmlAttributeCollection xmlAttributeCollection = xmlHierarchyData._item.Attributes;
				if (xmlAttributeCollection != null)
				{
					XmlAttribute xmlAttribute = xmlAttributeCollection[_name];
					if (xmlAttribute != null)
					{
						return xmlAttribute.Value;
					}
				}
			}
			return string.Empty;
		}

		public override void ResetValue(object o)
		{
		}

		public override void SetValue(object o, object value)
		{
		}

		public override bool ShouldSerializeValue(object o)
		{
			return true;
		}
	}

	private XmlNode _item;

	private XmlHierarchicalEnumerable _parent;

	private string _path;

	bool IHierarchyData.HasChildren => _item.HasChildNodes;

	object IHierarchyData.Item => _item;

	string IHierarchyData.Path
	{
		get
		{
			if (_path == null)
			{
				if (_parent != null)
				{
					if (_parent.Path == null)
					{
						_parent.Path = CreateRecursivePath(_item.ParentNode);
					}
					_path = _parent.Path + FindNodePosition(_item);
				}
				else
				{
					_path = CreateRecursivePath(_item);
				}
			}
			return _path;
		}
	}

	string IHierarchyData.Type => _item.Name;

	internal XmlHierarchyData(XmlHierarchicalEnumerable parent, XmlNode item)
	{
		_parent = parent;
		_item = item;
	}

	private string CreateRecursivePath(XmlNode node)
	{
		if (node.ParentNode == null)
		{
			return string.Empty;
		}
		return CreateRecursivePath(node.ParentNode) + FindNodePosition(node);
	}

	private string FindNodePosition(XmlNode node)
	{
		XmlNodeList childNodes = node.ParentNode.ChildNodes;
		int num = 0;
		for (int i = 0; i < childNodes.Count; i++)
		{
			if (childNodes[i].NodeType == XmlNodeType.Element)
			{
				num++;
			}
			if (childNodes[i] == node)
			{
				return "/*[position()=" + Convert.ToString(num, CultureInfo.InvariantCulture) + "]";
			}
		}
		throw new ArgumentException("SR.GetString(SR.XmlHierarchyData_CouldNotFindNode)");
	}

	public override string ToString()
	{
		return _item.Name;
	}

	IHierarchicalEnumerable IHierarchyData.GetChildren()
	{
		return new XmlHierarchicalEnumerable(_item.ChildNodes);
	}

	IHierarchyData IHierarchyData.GetParent()
	{
		XmlNode parentNode = _item.ParentNode;
		if (parentNode == null)
		{
			return null;
		}
		return new XmlHierarchyData(null, parentNode);
	}

	System.ComponentModel.AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return System.ComponentModel.AttributeCollection.Empty;
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return GetType().Name;
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return null;
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return null;
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return null;
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return new XmlHierarchyDataPropertyDescriptor("#Name");
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return null;
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return null;
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attrs)
	{
		return null;
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return ((ICustomTypeDescriptor)this).GetProperties((Attribute[])null);
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attrFilter)
	{
		List<PropertyDescriptor> list = new List<PropertyDescriptor>();
		list.Add(new XmlHierarchyDataPropertyDescriptor("#Name"));
		list.Add(new XmlHierarchyDataPropertyDescriptor("#Value"));
		list.Add(new XmlHierarchyDataPropertyDescriptor("#InnerText"));
		list.Add(new XmlHierarchyDataPropertyDescriptor("#Text"));
		XmlAttributeCollection attributes = _item.Attributes;
		if (attributes != null)
		{
			for (int i = 0; i < attributes.Count; i++)
			{
				list.Add(new XmlHierarchyDataPropertyDescriptor(attributes[i].Name));
			}
		}
		return new PropertyDescriptorCollection(list.ToArray());
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		if (pd is XmlHierarchyDataPropertyDescriptor)
		{
			return this;
		}
		return null;
	}
}
