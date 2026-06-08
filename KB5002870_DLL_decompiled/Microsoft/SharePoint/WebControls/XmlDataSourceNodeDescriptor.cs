using System;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls;

internal sealed class XmlDataSourceNodeDescriptor : ICustomTypeDescriptor, IXPathNavigable
{
	private XmlNode _node;

	private PropertyDescriptorCollection _propDescs;

	public XmlNode Node => _node;

	public XmlDataSourceNodeDescriptor(XmlNode node, PropertyDescriptorCollection propDescs)
	{
		_node = node;
		_propDescs = propDescs;
	}

	AttributeCollection ICustomTypeDescriptor.GetAttributes()
	{
		return AttributeCollection.Empty;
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
		return null;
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
		return _propDescs;
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		if (pd is XmlDataSourcePropertyDescriptor)
		{
			return this;
		}
		return null;
	}

	XPathNavigator IXPathNavigable.CreateNavigator()
	{
		return _node.CreateNavigator();
	}
}
