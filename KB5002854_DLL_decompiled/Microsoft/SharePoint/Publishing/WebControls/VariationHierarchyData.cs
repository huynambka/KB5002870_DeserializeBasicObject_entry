using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal sealed class VariationHierarchyData : IHierarchyData, ICustomTypeDescriptor
{
	private sealed class VariationHierarchyDataPropertyDescriptor : PropertyDescriptor
	{
		private string myName;

		public override Type ComponentType => typeof(VariationHierarchyData);

		public override bool IsReadOnly => true;

		public override Type PropertyType => typeof(string);

		public VariationHierarchyDataPropertyDescriptor(string name)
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
			if (o is VariationHierarchyData variationHierarchyData)
			{
				switch (myName)
				{
				case "Text":
				case "DisplayText":
					return variationHierarchyData.variationLinkNode.DisplayText;
				case "NavigateUrl":
				{
					string navigateUrl = variationHierarchyData.variationLinkNode.NavigateUrl;
					if (navigateUrl != null)
					{
						return navigateUrl;
					}
					return string.Empty;
				}
				case "ToolTip":
					return variationHierarchyData.variationLinkNode.ToolTip;
				default:
					return string.Empty;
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

	private const string TextLiteral = "Text";

	private const string DisplayTextLiteral = "DisplayText";

	private const string ImageUrlLiteral = "ImageUrl";

	private const string NavigateUrlLiteral = "NavigateUrl";

	private const string ToolTipLiteral = "ToolTip";

	private VariationLinkNode variationLinkNode;

	bool IHierarchyData.HasChildren => false;

	object IHierarchyData.Item => variationLinkNode;

	string IHierarchyData.Type => VariationLinkNode.Type;

	string IHierarchyData.Path => string.Empty;

	internal VariationHierarchyData(VariationLinkNode variationLinkNode)
	{
		this.variationLinkNode = variationLinkNode;
	}

	IHierarchicalEnumerable IHierarchyData.GetChildren()
	{
		return null;
	}

	IHierarchyData IHierarchyData.GetParent()
	{
		return null;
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
		return new VariationHierarchyDataPropertyDescriptor("DisplayText");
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
		list.Add(new VariationHierarchyDataPropertyDescriptor("DisplayText"));
		list.Add(new VariationHierarchyDataPropertyDescriptor("Text"));
		list.Add(new VariationHierarchyDataPropertyDescriptor("NavigateUrl"));
		list.Add(new VariationHierarchyDataPropertyDescriptor("ToolTip"));
		return new PropertyDescriptorCollection(list.ToArray());
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		if (pd is VariationHierarchyDataPropertyDescriptor)
		{
			return this;
		}
		return null;
	}
}
