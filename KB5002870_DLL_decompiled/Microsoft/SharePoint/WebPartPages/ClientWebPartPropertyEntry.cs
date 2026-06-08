using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class ClientWebPartPropertyEntry : SPPersonalizablePropertyEntry
{
	private ClientWebPartProperty m_clientWebPartProperty;

	internal override bool IsWebPartBaseProperty => false;

	internal override string Name => m_clientWebPartProperty.Name;

	internal override bool IsSensitive => m_clientWebPartProperty.IsSensitive;

	internal override PersonalizationScope Scope => m_clientWebPartProperty.Scope;

	internal bool DoesPropertValueMatchDefaultValue
	{
		get
		{
			if (string.Compare(m_clientWebPartProperty.Value, m_clientWebPartProperty.DefaultValue, StringComparison.Ordinal) == 0)
			{
				return true;
			}
			return false;
		}
	}

	public ClientWebPartPropertyEntry(ClientWebPartProperty clientWebPartProperty)
	{
		m_clientWebPartProperty = clientWebPartProperty;
	}

	internal override object GetValue(object control)
	{
		return m_clientWebPartProperty.Value;
	}

	internal override void SetValue(object control, object value)
	{
		m_clientWebPartProperty.Value = value as string;
	}

	internal override object GetPropertyExportValue(object control)
	{
		return m_clientWebPartProperty.Value;
	}

	internal override void SetPropertyImportValue(object control, object value)
	{
		SetValue(control, value);
	}

	internal override Type GetTypeForExport(object control)
	{
		return typeof(string);
	}

	internal static void SetValue(ClientWebPart control, string name, object value)
	{
		string value2 = value as string;
		control.SetPropertyFromDeserialize(name, value2);
	}

	internal override ManagedLinkAttribute GetManagedLinkAttribute()
	{
		ManagedLinkAttribute managedLinkAttribute = null;
		if (m_clientWebPartProperty.ManagedLinkFixup)
		{
			managedLinkAttribute = new ManagedLinkAttribute();
			managedLinkAttribute.Fixup = m_clientWebPartProperty.ManagedLinkFixup;
			managedLinkAttribute.ConvertServerLinksToRelative = m_clientWebPartProperty.ManagedLinkConvertServerLinksToRelative;
		}
		return managedLinkAttribute;
	}

	internal override MultilingualAttribute GetMultilingualAttribute()
	{
		MultilingualAttribute multilingualAttribute = null;
		if (m_clientWebPartProperty.Multilingual)
		{
			multilingualAttribute = new MultilingualAttribute();
			multilingualAttribute.Multilingual = m_clientWebPartProperty.Multilingual;
		}
		return multilingualAttribute;
	}

	internal override RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute()
	{
		RequiresDesignerPermissionAttribute result = null;
		if (m_clientWebPartProperty.RequiresDesignerPermission)
		{
			result = new RequiresDesignerPermissionAttribute(m_clientWebPartProperty.RequiresDesignerPermission);
		}
		return result;
	}
}
