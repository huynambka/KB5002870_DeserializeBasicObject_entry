using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class Util
{
	public static IList<string> Split(char delimiter, string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)9008), "str");
		}
		IList<string> list = new List<string>(5);
		int num = 0;
		int length = str.Length;
		checked
		{
			for (int i = 0; i < length; i++)
			{
				if (str[i] == delimiter && i < length - 1 && str[i + 1] == delimiter)
				{
					i++;
				}
				else if (str[i] == delimiter)
				{
					if (i - num > 0)
					{
						list.Add(str.Substring(num, i - num));
					}
					i++;
					num = i;
				}
			}
			if (num < length)
			{
				list.Add(str.Substring(num));
			}
			return list;
		}
	}

	public static MemberInfo ProbeType(Type type, string fieldOrPropertyName, BindingFlags bindingFlags)
	{
		MemberInfo memberInfo = null;
		memberInfo = type.GetField(fieldOrPropertyName, bindingFlags);
		if (memberInfo == null)
		{
			memberInfo = type.GetProperty(fieldOrPropertyName, bindingFlags);
		}
		return memberInfo;
	}

	public static object GetReflectedValue(MemberInfo fieldOrProperty, object instance, TypeDescriptor parentTypeForFieldOrProperty)
	{
		FieldInfo fieldInfo = fieldOrProperty as FieldInfo;
		if (fieldInfo != null)
		{
			return fieldInfo.GetValue(instance);
		}
		PropertyInfo propertyInfo = fieldOrProperty as PropertyInfo;
		if (propertyInfo != null)
		{
			try
			{
				return propertyInfo.GetValue(instance, null);
			}
			catch (TargetParameterCountException inner)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8812), new object[2] { fieldOrProperty.Name, parentTypeForFieldOrProperty }), inner, parentTypeForFieldOrProperty, "TypeName");
			}
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8643), new object[3] { parentTypeForFieldOrProperty.Name, parentTypeForFieldOrProperty.Name, parentTypeForFieldOrProperty.Id }), parentTypeForFieldOrProperty, "Name");
	}

	public static void SetReflectedValue(MemberInfo fieldOrProperty, object instance, TypeDescriptor parentTypeForFieldOrProperty, object value)
	{
		FieldInfo fieldInfo = fieldOrProperty as FieldInfo;
		if (fieldInfo != null)
		{
			fieldInfo.SetValue(instance, value);
			return;
		}
		PropertyInfo propertyInfo = fieldOrProperty as PropertyInfo;
		if (propertyInfo != null)
		{
			propertyInfo.SetValue(instance, value, null);
			return;
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8643), new object[3] { parentTypeForFieldOrProperty.Name, parentTypeForFieldOrProperty.Name, parentTypeForFieldOrProperty.Id }), parentTypeForFieldOrProperty, "Name");
	}
}
