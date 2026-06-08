using System;
using System.ComponentModel;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

internal sealed class XmlDataSourcePropertyDescriptor : PropertyDescriptor
{
	private string _name;

	public override Type ComponentType => typeof(XmlDataSourceNodeDescriptor);

	public override bool IsReadOnly => true;

	public override Type PropertyType => typeof(string);

	public XmlDataSourcePropertyDescriptor(string name)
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
		string empty = string.Empty;
		if (o is XmlDataSourceNodeDescriptor xmlDataSourceNodeDescriptor)
		{
			if (_name.StartsWith("@"))
			{
				XmlAttributeCollection xmlAttributeCollection = xmlDataSourceNodeDescriptor.Node.Attributes;
				if (xmlAttributeCollection != null)
				{
					XmlAttribute xmlAttribute = xmlAttributeCollection[_name.Substring(1)];
					if (xmlAttribute != null)
					{
						return xmlAttribute.Value;
					}
				}
			}
			else
			{
				if (_name == "text()")
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (XmlNode childNode in xmlDataSourceNodeDescriptor.Node.ChildNodes)
					{
						if (childNode.NodeType == XmlNodeType.Text)
						{
							stringBuilder.Append(childNode.InnerText);
						}
					}
					return stringBuilder.ToString();
				}
				foreach (XmlNode childNode2 in xmlDataSourceNodeDescriptor.Node.ChildNodes)
				{
					if (childNode2.Name == _name)
					{
						return childNode2.InnerText;
					}
				}
			}
		}
		return empty;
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
