using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class ConsoleHierarchyData : IHierarchyData, ICustomTypeDescriptor
{
	private class ConsoleHierarchyDataPropertyDescriptor : PropertyDescriptor
	{
		private string myName;

		public override Type ComponentType => typeof(ConsoleHierarchyData);

		public override bool IsReadOnly => true;

		public override Type PropertyType => typeof(string);

		public ConsoleHierarchyDataPropertyDescriptor(string name)
			: base(name, null)
		{
			myName = name;
		}

		public override bool CanResetValue(object o)
		{
			return false;
		}

		public override object GetValue(object o)
		{
			if (o is ConsoleHierarchyData consoleHierarchyData)
			{
				return consoleHierarchyData.GetValue(myName);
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

	private const string DisplayTextLiteral = "DisplayText";

	private const string DescriptionLiteral = "Description";

	private const string ConfigMenuLiteral = "ConfigMenu";

	private const string TitleLiteral = "Title";

	private const string ImageUrlLiteral = "ImageUrl";

	private const string NavigateUrlLiteral = "NavigateUrl";

	private const string EnabledLiteral = "Enabled";

	private const string ToolTipLiteral = "ToolTip";

	private const string ValueLiteral = "Value";

	private ConsoleNode myNode;

	bool IHierarchyData.HasChildren => myNode.HasChildNodes;

	object IHierarchyData.Item => myNode;

	string IHierarchyData.Type => ConsoleNode.Type;

	string IHierarchyData.Path => string.Empty;

	internal ConsoleHierarchyData(ConsoleNode node)
	{
		myNode = node;
	}

	IHierarchicalEnumerable IHierarchyData.GetChildren()
	{
		return new ConsoleHierarchicalEnumerable(myNode.ChildConsoleNodes);
	}

	IHierarchyData IHierarchyData.GetParent()
	{
		ConsoleNode parentNode = myNode.ParentNode;
		if (parentNode == null)
		{
			return null;
		}
		return new ConsoleHierarchyData(parentNode);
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
		return new ConsoleHierarchyDataPropertyDescriptor("Text");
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
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("DisplayText"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("Description"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("ConfigMenu"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("Title"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("Enabled"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("ImageUrl"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("NavigateUrl"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("ToolTip"));
		list.Add(new ConsoleHierarchyDataPropertyDescriptor("Value"));
		NameValueCollection attributes = myNode.Attributes;
		if (attributes != null)
		{
			for (int i = 0; i < attributes.Count; i = checked(i + 1))
			{
				list.Add(new ConsoleHierarchyDataPropertyDescriptor(attributes.GetKey(i)));
			}
		}
		return new PropertyDescriptorCollection(list.ToArray());
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		if (pd is ConsoleHierarchyDataPropertyDescriptor)
		{
			return this;
		}
		return null;
	}

	internal object GetValue(string propName)
	{
		switch (propName)
		{
		case "DisplayText":
			return myNode.Text;
		case "Description":
			return myNode.Description;
		case "ConfigMenu":
			return myNode.ConfigMenu;
		case "Title":
			return myNode.Title;
		case "NavigateUrl":
		{
			string navigateUrl = myNode.NavigateUrl;
			if (navigateUrl != null)
			{
				return navigateUrl;
			}
			return string.Empty;
		}
		case "Enabled":
			return myNode.Enabled;
		case "ImageUrl":
		{
			string imageUrl = myNode.ImageUrl;
			if (imageUrl != null)
			{
				return imageUrl;
			}
			return string.Empty;
		}
		default:
		{
			NameValueCollection attributes = myNode.Attributes;
			if (attributes != null)
			{
				string text = attributes[propName];
				if (text != null && text.Length != 0)
				{
					return text;
				}
			}
			return null;
		}
		}
	}
}
