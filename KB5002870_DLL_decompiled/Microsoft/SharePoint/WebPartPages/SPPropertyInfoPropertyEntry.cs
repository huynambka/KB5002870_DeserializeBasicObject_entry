using System;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPPropertyInfoPropertyEntry : SPPersonalizablePropertyEntry
{
	private PropertyInfo m_propertyInfo;

	private PersonalizableAttribute m_personalizableAttribute;

	private bool m_isWebPartBaseProperty;

	private bool m_isVersion1Property;

	private ManagedLinkAttribute m_managedLinkAttribute;

	private bool m_initializedManagedLinkAttribute;

	private MultilingualAttribute m_multilingualAttribute;

	private bool m_initializedMultilingualAttribute;

	private RequiresDesignerPermissionAttribute m_requiresDesignerPermissionAttribute;

	private bool m_initializedRequiresDesignerPermissionAttribute;

	internal PropertyInfo PropertyInfo => m_propertyInfo;

	internal Type PropertyType => m_propertyInfo.PropertyType;

	internal bool IsVersion1Property => m_isVersion1Property;

	internal override bool IsWebPartBaseProperty => m_isWebPartBaseProperty;

	internal override string Name => m_propertyInfo.Name;

	internal override bool IsSensitive => m_personalizableAttribute.IsSensitive;

	internal override PersonalizationScope Scope => m_personalizableAttribute.Scope;

	internal SPPropertyInfoPropertyEntry(PropertyInfo pi, PersonalizableAttribute pa, bool isWebPartBaseProperty, bool isVersion1Property)
	{
		m_propertyInfo = pi;
		m_personalizableAttribute = pa;
		m_isWebPartBaseProperty = isWebPartBaseProperty;
		m_isVersion1Property = isVersion1Property;
		m_initializedManagedLinkAttribute = false;
		m_initializedMultilingualAttribute = false;
		m_initializedRequiresDesignerPermissionAttribute = false;
	}

	internal override object GetValue(object control)
	{
		return m_propertyInfo.GetValue(control, null);
	}

	internal override void SetValue(object control, object value)
	{
		m_propertyInfo.SetValue(control, value, null);
	}

	internal override object GetPropertyExportValue(object control)
	{
		return GetValue(control);
	}

	internal override void SetPropertyImportValue(object control, object value)
	{
		SetValue(control, value);
	}

	internal override Type GetTypeForExport(object control)
	{
		return m_propertyInfo.PropertyType;
	}

	internal override ManagedLinkAttribute GetManagedLinkAttribute()
	{
		if (!m_initializedManagedLinkAttribute)
		{
			m_initializedManagedLinkAttribute = true;
			if (m_isVersion1Property)
			{
				m_managedLinkAttribute = null;
			}
			else
			{
				m_managedLinkAttribute = SPWebPartReflectionHelper.GetManagedLinkAttribute(m_propertyInfo);
			}
		}
		return m_managedLinkAttribute;
	}

	internal override MultilingualAttribute GetMultilingualAttribute()
	{
		if (!m_initializedMultilingualAttribute)
		{
			m_initializedMultilingualAttribute = true;
			m_multilingualAttribute = SPWebPartReflectionHelper.GetMultilingualAttribute(m_propertyInfo);
		}
		return m_multilingualAttribute;
	}

	internal override RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute()
	{
		if (!m_initializedRequiresDesignerPermissionAttribute)
		{
			m_initializedRequiresDesignerPermissionAttribute = true;
			m_requiresDesignerPermissionAttribute = SPWebPartReflectionHelper.GetRequiresDesignerPermissionAttribute(m_propertyInfo);
		}
		return m_requiresDesignerPermissionAttribute;
	}
}
