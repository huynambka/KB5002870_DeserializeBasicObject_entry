using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class ExtendedPropertyInfo
{
	private Type _ownerType;

	private PropertyInfo propInfo;

	private string categoryName;

	private string description;

	private ResourcesAttribute locInfo;

	private string friendlyName;

	private HtmlDesignerAttribute builderAttribute;

	private bool canBrowse;

	private bool haveSetCanBrowse;

	private bool canWrite;

	private bool haveSetCanWrite;

	private PersonalizableAttribute m_personalizableAttribute;

	private bool m_haveSetPersonalizableAttribute;

	private bool m_requiresDesignerPermission;

	private bool m_setRequiresDesignerPermission;

	private TypeConverter m_converter;

	private bool m_converterSet;

	internal static Type s_WebDisplayNameAttributeType = typeof(WebDisplayNameAttribute);

	internal static Type s_WebDescriptionAttributeType = typeof(WebDescriptionAttribute);

	internal static Type s_SPWebCategoryNameAttributeType = typeof(SPWebCategoryNameAttribute);

	internal static Type s_TypeConverterAttribute = typeof(TypeConverterAttribute);

	private WebDisplayNameAttribute webDisplayNameAttribute;

	private WebDescriptionAttribute webDescriptionAttribute;

	private SPWebCategoryNameAttribute spWebCategoryNameAttribute;

	private TypeConverterAttribute typeConverterAttribute;

	private bool isWebDisplayNameAttributeSet;

	private bool isWebDescriptionAttributeSet;

	private bool isSPWebCategoryNameAttributeSet;

	private bool isTypeConverterAtributeSet;

	public bool HasIndexParameters => GetHasIndexParameters(propInfo);

	public string Category
	{
		get
		{
			if (categoryName == null)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(CategoryAttribute), inherit: true);
				if (customAttributes.Length > 0)
				{
					CategoryAttribute categoryAttribute = (CategoryAttribute)customAttributes[0];
					categoryName = categoryAttribute.Category;
				}
				else
				{
					categoryName = "";
				}
			}
			return categoryName;
		}
	}

	public bool IsAdvanced => GetIsAdvanced(propInfo, _ownerType);

	public bool IsCustom => GetIsCustom(propInfo, _ownerType);

	public string Description
	{
		get
		{
			if (description == null)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(DescriptionAttribute), inherit: true);
				if (customAttributes.Length > 0)
				{
					DescriptionAttribute descriptionAttribute = (DescriptionAttribute)customAttributes[0];
					description = descriptionAttribute.Description;
				}
				else
				{
					description = "";
				}
			}
			return description;
		}
	}

	public WebDisplayNameAttribute WebDisplayNameAttribute
	{
		get
		{
			if (!isWebDisplayNameAttributeSet)
			{
				isWebDisplayNameAttributeSet = true;
				webDisplayNameAttribute = (WebDisplayNameAttribute)GetCustomAttributeHelper(propInfo, s_WebDisplayNameAttributeType);
			}
			return webDisplayNameAttribute;
		}
	}

	public WebDescriptionAttribute WebDescriptionAttribute
	{
		get
		{
			if (!isWebDescriptionAttributeSet)
			{
				isWebDescriptionAttributeSet = true;
				webDescriptionAttribute = (WebDescriptionAttribute)GetCustomAttributeHelper(propInfo, s_WebDescriptionAttributeType);
			}
			return webDescriptionAttribute;
		}
	}

	public SPWebCategoryNameAttribute SPWebCategoryNameAttribute
	{
		get
		{
			if (!isSPWebCategoryNameAttributeSet)
			{
				isSPWebCategoryNameAttributeSet = true;
				spWebCategoryNameAttribute = (SPWebCategoryNameAttribute)GetCustomAttributeHelper(propInfo, s_SPWebCategoryNameAttributeType);
			}
			return spWebCategoryNameAttribute;
		}
	}

	public TypeConverterAttribute TypeConverterAttribute
	{
		get
		{
			if (!isTypeConverterAtributeSet)
			{
				isTypeConverterAtributeSet = true;
				typeConverterAttribute = (TypeConverterAttribute)GetCustomAttributeHelper(propInfo, s_TypeConverterAttribute);
			}
			return typeConverterAttribute;
		}
	}

	public ResourcesAttribute LocInfo
	{
		get
		{
			if (locInfo == null)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(ResourcesAttribute), inherit: true);
				if (customAttributes.Length > 0)
				{
					locInfo = (ResourcesAttribute)customAttributes[0];
				}
				else
				{
					locInfo = new ResourcesAttribute();
				}
			}
			return locInfo;
		}
	}

	public string FriendlyName
	{
		get
		{
			if (friendlyName == null)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(FriendlyNameAttribute), inherit: true);
				if (customAttributes.Length > 0)
				{
					FriendlyNameAttribute friendlyNameAttribute = (FriendlyNameAttribute)customAttributes[0];
					friendlyName = friendlyNameAttribute.FriendlyName;
				}
				else
				{
					friendlyName = Name;
				}
			}
			return friendlyName;
		}
	}

	public Type PropertyType => propInfo.PropertyType;

	public string Name => propInfo.Name;

	public bool CanBrowse
	{
		get
		{
			if (!haveSetCanBrowse)
			{
				canBrowse = GetIsBrowsable(_ownerType, propInfo);
				haveSetCanBrowse = true;
			}
			return canBrowse;
		}
	}

	public bool CanWrite
	{
		get
		{
			if (!haveSetCanWrite)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(ReadOnlyAttribute), inherit: true);
				object[] array = customAttributes;
				for (int i = 0; i < array.Length; i++)
				{
					ReadOnlyAttribute readOnlyAttribute = (ReadOnlyAttribute)array[i];
					if (readOnlyAttribute.IsReadOnly)
					{
						haveSetCanWrite = true;
						canWrite = false;
						break;
					}
				}
				if (!haveSetCanWrite)
				{
					canWrite = propInfo.CanWrite;
					haveSetCanWrite = true;
				}
			}
			return canWrite;
		}
	}

	public HtmlDesignerAttribute HtmlDesignerAttribute
	{
		get
		{
			if (builderAttribute == null)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(HtmlDesignerAttribute), inherit: true);
				if (customAttributes.Length > 0)
				{
					HtmlDesignerAttribute htmlDesignerAttribute = (HtmlDesignerAttribute)customAttributes[0];
					builderAttribute = htmlDesignerAttribute;
				}
				else
				{
					builderAttribute = new HtmlDesignerAttribute("");
				}
			}
			return builderAttribute;
		}
	}

	internal PersonalizableAttribute PersonalizableAttribute
	{
		get
		{
			if (!m_haveSetPersonalizableAttribute)
			{
				if (_ownerType.IsSubclassOf(typeof(WebPart)) && SPWebPartManager.GetEffectiveWebPartType(_ownerType, SerializationTarget.Export) == EffectiveWebPartType.SharePoint)
				{
					WebPartStorageAttribute webPartStorageAttributeForXmlDeserialization = WebPartStorageAttribute.GetWebPartStorageAttributeForXmlDeserialization(_ownerType, propInfo);
					if (webPartStorageAttributeForXmlDeserialization != null && webPartStorageAttributeForXmlDeserialization.Storage != Storage.None)
					{
						m_personalizableAttribute = new PersonalizableAttribute((webPartStorageAttributeForXmlDeserialization.Storage != Storage.Personal) ? PersonalizationScope.Shared : PersonalizationScope.User, webPartStorageAttributeForXmlDeserialization.ControlledExport);
					}
				}
				else
				{
					object[] customAttributes = propInfo.GetCustomAttributes(typeof(PersonalizableAttribute), inherit: true);
					if (customAttributes.Length != 0)
					{
						m_personalizableAttribute = (PersonalizableAttribute)customAttributes[0];
					}
				}
				m_haveSetPersonalizableAttribute = true;
			}
			return m_personalizableAttribute;
		}
	}

	internal bool RequiresDesignerPermission
	{
		get
		{
			if (!m_setRequiresDesignerPermission)
			{
				object[] customAttributes = propInfo.GetCustomAttributes(typeof(RequiresDesignerPermissionAttribute), inherit: true);
				bool value;
				if (customAttributes.Length != 0)
				{
					m_requiresDesignerPermission = (customAttributes[0] as RequiresDesignerPermissionAttribute).RequiresDesignerPermission;
				}
				else if (SafeForScriptingManager.WebPartsPropertiesLookUp.TryGetValue(propInfo.Name, out value) && !value)
				{
					value = true;
				}
				else
				{
					m_setRequiresDesignerPermission = false;
				}
			}
			return m_requiresDesignerPermission;
		}
	}

	internal TypeConverter TypeConverterForStringValues
	{
		get
		{
			if (!m_converterSet)
			{
				TypeConverter typeConverter = null;
				if (TypeConverterAttribute != null && !string.IsNullOrEmpty(TypeConverterAttribute.ConverterTypeName))
				{
					Type type = Type.GetType(TypeConverterAttribute.ConverterTypeName);
					if (type != null && typeof(TypeConverter).IsAssignableFrom(type))
					{
						typeConverter = (TypeConverter)CreateInstance(type);
						if (typeConverter != null && !CanConvertToFrom(typeConverter, typeof(string)))
						{
							typeConverter = null;
						}
					}
				}
				if (typeConverter == null)
				{
					typeConverter = TypeDescriptor.GetConverter(PropertyType);
					if (!CanConvertToFrom(typeConverter, typeof(string)))
					{
						typeConverter = null;
					}
				}
				m_converter = typeConverter;
				m_converterSet = true;
			}
			return m_converter;
		}
	}

	internal string BuilderType
	{
		get
		{
			if (string.IsNullOrEmpty(HtmlDesignerAttribute.HtmlEditorBuilderType))
			{
				return "string";
			}
			return HtmlDesignerAttribute.HtmlEditorBuilderType;
		}
	}

	internal string BuilderArguments
	{
		get
		{
			if (string.IsNullOrEmpty(HtmlDesignerAttribute.BuilderUrl))
			{
				return string.Empty;
			}
			if (string.IsNullOrEmpty(HtmlDesignerAttribute.BuilderArguments))
			{
				return string.Empty;
			}
			return HtmlDesignerAttribute.BuilderArguments;
		}
	}

	internal string DialogFeatures => HtmlDesignerAttribute.DialogFeatures;

	private static bool IsABaseProperty(PropertyInfo pi, Type baseTypeToCheckAgainst)
	{
		Type declaringType = pi.DeclaringType;
		while (true)
		{
			if (baseTypeToCheckAgainst.Equals(declaringType) || baseTypeToCheckAgainst.IsSubclassOf(declaringType))
			{
				return true;
			}
			PropertyInfo property = declaringType.BaseType.GetProperty(pi.Name);
			if (property == null)
			{
				break;
			}
			declaringType = property.DeclaringType;
		}
		return false;
	}

	public static bool GetIsAdvanced(PropertyInfo pi, Type ownerType)
	{
		Type baseTypeToCheckAgainst = (ownerType.IsSubclassOf(typeof(WebPart)) ? typeof(WebPart) : typeof(System.Web.UI.WebControls.WebParts.WebPart));
		return IsABaseProperty(pi, baseTypeToCheckAgainst);
	}

	public static bool GetIsCustom(PropertyInfo pi, Type ownerType)
	{
		return !GetIsAdvanced(pi, ownerType);
	}

	public static bool GetHasIndexParameters(PropertyInfo pi)
	{
		return pi.GetIndexParameters().GetLength(0) > 0;
	}

	public static implicit operator PropertyInfo(ExtendedPropertyInfo epi)
	{
		return epi.propInfo;
	}

	public ExtendedPropertyInfo(Type ownerType, PropertyInfo pi)
	{
		_ownerType = ownerType;
		propInfo = pi;
	}

	public void SetValue(object target, object value, object[] indexValues)
	{
		propInfo.SetValue(target, value, BindingFlags.Default, null, indexValues, CultureInfo.CurrentCulture);
	}

	public object GetValue(object target, object[] indexValues)
	{
		return propInfo.GetValue(target, BindingFlags.Default, null, indexValues, CultureInfo.CurrentCulture);
	}

	private Attribute GetCustomAttributeHelper(PropertyInfo propInfo, Type type)
	{
		object[] customAttributes = propInfo.GetCustomAttributes(type, inherit: true);
		if (customAttributes.Length > 0)
		{
			return (Attribute)customAttributes[0];
		}
		return null;
	}

	internal static bool IsNumericType(Type propertyType)
	{
		if (!(propertyType == typeof(int)) && !(propertyType == typeof(byte)) && !(propertyType == typeof(sbyte)) && !(propertyType == typeof(short)) && !(propertyType == typeof(ushort)) && !(propertyType == typeof(uint)) && !(propertyType == typeof(long)) && !(propertyType == typeof(ulong)) && !(propertyType == typeof(double)) && !(propertyType == typeof(float)))
		{
			return propertyType == typeof(decimal);
		}
		return true;
	}

	private static bool GetIsBrowsable(Type ownerType, PropertyInfo pi)
	{
		bool result;
		if (ownerType.IsSubclassOf(typeof(System.Web.UI.WebControls.WebParts.WebPart)) && SPWebPartManager.GetEffectiveWebPartType(ownerType, SerializationTarget.Export) == EffectiveWebPartType.SharePoint)
		{
			result = true;
			object[] customAttributes = pi.GetCustomAttributes(typeof(BrowsableAttribute), inherit: true);
			object[] array = customAttributes;
			for (int i = 0; i < array.Length; i++)
			{
				BrowsableAttribute browsableAttribute = (BrowsableAttribute)array[i];
				if (!browsableAttribute.Browsable)
				{
					result = false;
					break;
				}
			}
		}
		else
		{
			result = false;
			object[] customAttributes2 = pi.GetCustomAttributes(typeof(WebBrowsableAttribute), inherit: true);
			object[] array2 = customAttributes2;
			for (int j = 0; j < array2.Length; j++)
			{
				WebBrowsableAttribute webBrowsableAttribute = (WebBrowsableAttribute)array2[j];
				if (webBrowsableAttribute.Browsable)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private object CreateInstance(Type type)
	{
		Type[] array = new Type[1] { typeof(Type) };
		ConstructorInfo constructor = type.GetConstructor(array);
		if (constructor != null)
		{
			return TypeDescriptor.CreateInstance(null, type, array, new object[1] { PropertyType });
		}
		return TypeDescriptor.CreateInstance(null, type, null, null);
	}

	internal static bool CanConvertToFrom(TypeConverter converter, Type type)
	{
		if (converter != null && converter.CanConvertTo(type) && converter.CanConvertFrom(type))
		{
			return !(converter is ReferenceConverter);
		}
		return false;
	}

	internal static bool IsRequiresDesignerPermissions(PropertyInfo pi)
	{
		object[] customAttributes = pi.GetCustomAttributes(typeof(RequiresDesignerPermissionAttribute), inherit: true);
		if (customAttributes != null && customAttributes.Length > 0)
		{
			return (customAttributes[0] as RequiresDesignerPermissionAttribute).RequiresDesignerPermission;
		}
		return false;
	}
}
