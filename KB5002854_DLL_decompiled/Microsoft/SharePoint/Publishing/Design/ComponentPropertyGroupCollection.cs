using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.Linq;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ComponentPropertyGroupCollection : IEnumerable<ComponentProperty>, IEnumerable, IListSource
{
	private Control control;

	private Component component;

	private string name;

	private IEnumerator<ComponentProperty> enumerator;

	private IDictionary<string, string> customAttributes;

	private IDictionary<string, string> overrideAttributes;

	internal Component Component => component;

	internal Control Control => control;

	internal string Name => name;

	bool IListSource.ContainsListCollection
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	internal ComponentPropertyGroupCollection(Component component, Control control, IEnumerable<XAttribute> customAttributes, IDictionary<KeyValuePair<string, string>, string> overrideValues)
	{
		this.control = control;
		name = control.ID;
		this.component = component;
		InitializeCustomAttributes(customAttributes, overrideValues);
	}

	private void InitializeCustomAttributes(IEnumerable<XAttribute> customXAttributes, IDictionary<KeyValuePair<string, string>, string> overrideValues)
	{
		customAttributes = new Dictionary<string, string>();
		foreach (XAttribute customXAttribute in customXAttributes)
		{
			customAttributes.Add(customXAttribute.Name.LocalName, customXAttribute.Value);
		}
		overrideAttributes = new Dictionary<string, string>();
		if (overrideValues == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> key2 in overrideValues.Keys)
		{
			string key = key2.Key;
			string value = key2.Value;
			if (key.Equals(control.GetType().ToString(), StringComparison.Ordinal))
			{
				overrideAttributes.Add(value, overrideValues[key2]);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IList IListSource.GetList()
	{
		return new List<ComponentProperty>(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<ComponentProperty> GetEnumerator()
	{
		if (this.enumerator == null)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(control);
			IDictionary<string, List<ComponentProperty>> dictionary = new Dictionary<string, List<ComponentProperty>>();
			foreach (PropertyDescriptor item in properties)
			{
				if (item.IsBrowsable)
				{
					if (!dictionary.ContainsKey(item.Category))
					{
						dictionary.Add(item.Category, new List<ComponentProperty>());
					}
					ComponentProperty componentProperty = new ComponentProperty(control, item);
					if (customAttributes.ContainsKey(item.Name))
					{
						componentProperty.IsCustomValue = true;
					}
					if (overrideAttributes.ContainsKey(item.Name))
					{
						componentProperty.IsCustomValue = true;
						componentProperty.Value = overrideAttributes[item.Name];
					}
					dictionary[item.Category].Add(componentProperty);
				}
			}
			List<ComponentPropertyGroup> list = new List<ComponentPropertyGroup>();
			foreach (string key in dictionary.Keys)
			{
				list.Add(new ComponentPropertyGroup(key, dictionary[key]));
			}
			list.Sort(delegate(ComponentPropertyGroup g1, ComponentPropertyGroup g2)
			{
				if (string.Compare(g2.Name, ComponentPropertyGroup.DesignerImportantPropertiesCategory, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return 1;
				}
				return (string.Compare(g1.Name, ComponentPropertyGroup.DesignerImportantPropertiesCategory, StringComparison.OrdinalIgnoreCase) == 0) ? (-1) : string.Compare(g1.Name, g2.Name, StringComparison.OrdinalIgnoreCase);
			});
			List<ComponentProperty> list2 = new List<ComponentProperty>();
			foreach (ComponentPropertyGroup item2 in list)
			{
				list2.Add(new ComponentProperty(item2.Name));
				foreach (ComponentProperty item3 in item2)
				{
					list2.Add(item3);
				}
			}
			this.enumerator = list2.GetEnumerator();
			return this.enumerator;
		}
		this.enumerator.Reset();
		return this.enumerator;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
