using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

public static class ScriptObjectBuilder
{
	private static Type _clientPropertyNameAttributeType = typeof(ClientPropertyNameAttribute);

	private static Type _defaultValueAttributeType = typeof(DefaultValueAttribute);

	private static Type _scriptWebPartType = typeof(ScriptWebPart);

	private static Dictionary<Type, Converter<object, string>> _customConverters = new Dictionary<Type, Converter<object, string>>();

	public static IDictionary<Type, Converter<object, string>> CustomConverters => _customConverters;

	internal static void DescribeSimpleComponent(object instance, ScriptComponentDescriptor descriptor)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		if (descriptor == null)
		{
			throw new ArgumentNullException("descriptor");
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(instance);
		if (properties == null)
		{
			return;
		}
		foreach (PropertyDescriptor item in properties)
		{
			if (item == null)
			{
				continue;
			}
			Type componentType = item.ComponentType;
			if (!(componentType != null) || (!(componentType == _scriptWebPartType) && !componentType.IsSubclassOf(_scriptWebPartType)))
			{
				continue;
			}
			string text = null;
			if (item.Attributes[_clientPropertyNameAttributeType] is ClientPropertyNameAttribute clientPropertyNameAttribute)
			{
				text = clientPropertyNameAttribute.PropertyName;
			}
			if (!string.IsNullOrEmpty(text))
			{
				object value = item.GetValue(instance);
				if (value != null && (!(item.Attributes[_defaultValueAttributeType] is DefaultValueAttribute defaultValueAttribute) || !value.Equals(defaultValueAttribute.Value)))
				{
					descriptor.AddProperty(text, value);
				}
			}
		}
	}

	public static void DescribeComponent(object instance, ScriptComponentDescriptor descriptor, IUrlResolutionService urlResolver, IControlResolver controlResolver)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		if (descriptor == null)
		{
			throw new ArgumentNullException("descriptor");
		}
		if (urlResolver == null)
		{
			urlResolver = instance as IUrlResolutionService;
		}
		if (controlResolver == null)
		{
			controlResolver = instance as IControlResolver;
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(instance);
		foreach (PropertyDescriptor item in properties)
		{
			ExtenderControlPropertyAttribute extenderControlPropertyAttribute = null;
			ExtenderControlEventAttribute extenderControlEventAttribute = null;
			string name = item.Name;
			extenderControlPropertyAttribute = (ExtenderControlPropertyAttribute)item.Attributes[typeof(ExtenderControlPropertyAttribute)];
			if (extenderControlPropertyAttribute == null || !extenderControlPropertyAttribute.IsScriptProperty)
			{
				extenderControlEventAttribute = (ExtenderControlEventAttribute)item.Attributes[typeof(ExtenderControlEventAttribute)];
				if (extenderControlEventAttribute == null || !extenderControlEventAttribute.IsScriptEvent)
				{
					continue;
				}
			}
			ClientPropertyNameAttribute clientPropertyNameAttribute = (ClientPropertyNameAttribute)item.Attributes[typeof(ClientPropertyNameAttribute)];
			if (!string.IsNullOrEmpty(clientPropertyNameAttribute.PropertyName))
			{
				name = clientPropertyNameAttribute.PropertyName;
			}
			CompatibilityLevelAttribute compatibilityLevelAttribute = (CompatibilityLevelAttribute)item.Attributes[typeof(CompatibilityLevelAttribute)];
			if ((compatibilityLevelAttribute != null && !compatibilityLevelAttribute.IsDefaultAttribute() && SPUtility.ContextCompatibilityLevel != compatibilityLevelAttribute.CompatibilityLevel) || (!item.ShouldSerializeValue(instance) && !item.IsReadOnly))
			{
				continue;
			}
			Control control = null;
			object obj = item.GetValue(instance);
			if (obj == null)
			{
				continue;
			}
			if (extenderControlEventAttribute != null && item.PropertyType != typeof(string))
			{
				throw new InvalidOperationException("ExtenderControlEventAttribute can only be applied to a property with a PropertyType of System.String.");
			}
			if (item.Attributes[typeof(IDReferencePropertyAttribute)] != null && controlResolver != null)
			{
				control = controlResolver.ResolveControl((string)obj);
			}
			if (item.Attributes[typeof(UrlPropertyAttribute)] != null && urlResolver != null)
			{
				obj = urlResolver.ResolveClientUrl((string)obj);
			}
			if (extenderControlEventAttribute != null)
			{
				descriptor.AddEvent(name, (string)obj);
				continue;
			}
			if (control != null)
			{
				obj = control.ClientID;
			}
			descriptor.AddProperty(name, obj);
		}
	}
}
