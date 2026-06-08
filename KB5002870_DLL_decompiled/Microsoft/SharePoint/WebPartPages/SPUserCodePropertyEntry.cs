using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUserCodePropertyEntry : SPPersonalizablePropertyEntry
{
	private SPUserCodeProperty _spUserCodeProperty;

	private PersonalizationScope _scope;

	internal override bool IsWebPartBaseProperty => false;

	internal override string Name => _spUserCodeProperty.Name;

	internal override bool IsSensitive => _spUserCodeProperty.IsSensitive;

	internal override PersonalizationScope Scope => _scope;

	public SPUserCodePropertyEntry(SPUserCodeProperty spUserCodeProperty, PersonalizationScope scope)
	{
		_spUserCodeProperty = spUserCodeProperty;
		_scope = scope;
	}

	internal override object GetPropertyExportValue(object control)
	{
		return GetValue(control, convertToPersisted: false);
	}

	internal override object GetValue(object control)
	{
		return GetValue(control, convertToPersisted: true);
	}

	private object GetValue(object control, bool convertToPersisted)
	{
		SPUserCodeWebPart sPUserCodeWebPart = control as SPUserCodeWebPart;
		SPUserCodeProperty sPUserCodeProperty = null;
		if (sPUserCodeWebPart != null)
		{
			sPUserCodeProperty = sPUserCodeWebPart.Properties[Name];
		}
		string text = null;
		if (sPUserCodeProperty != null)
		{
			text = sPUserCodeProperty.Value;
		}
		if (convertToPersisted)
		{
			return ConvertToPersisted(text);
		}
		return text;
	}

	internal Pair ConvertToPersisted(object value)
	{
		return SPUserCodePropertyPersistence.ConvertToPersisted(value as string, _spUserCodeProperty.Validated, _spUserCodeProperty.IsSensitive, _spUserCodeProperty.ManagedLinkFixup, _spUserCodeProperty.ManagedLinkConvertServerLinksToRelative, _spUserCodeProperty.RequiresDesignerPermissionAttribute);
	}

	internal override void SetValue(object control, object value)
	{
		if (control is SPUserCodeWebPart control2)
		{
			SetValue(control2, Scope, Name, value);
		}
	}

	internal static void SetValue(SPUserCodeWebPart control, PersonalizationScope scope, string name, object value)
	{
		if (value is Pair)
		{
			Pair peristedData = value as Pair;
			SPUserCodePropertyPersistence.ConvertFromPersisted(peristedData, out var propValue, out var validated, out var isSensitive, out var managdLinkFixup, out var managedLinkConvertServerLinksToRelative, out var requiresDeisngerPermission);
			PersonalizableAttribute personalizableAttribute = new PersonalizableAttribute(scope, isSensitive);
			SPUserCodeProperty userCodeProperty = new SPUserCodeProperty(name, propValue, validated, personalizableAttribute, managdLinkFixup, managedLinkConvertServerLinksToRelative, requiresDeisngerPermission);
			control.Properties.AddOrUpdateInternal(userCodeProperty);
		}
	}

	internal override void SetPropertyImportValue(object control, object value)
	{
		if (control is SPUserCodeWebPart sPUserCodeWebPart)
		{
			SPUserCodeProperty sPUserCodeProperty = sPUserCodeWebPart.Properties[Name];
			if (sPUserCodeProperty == null)
			{
				sPUserCodeProperty = new SPUserCodeProperty();
				sPUserCodeProperty.Name = Name;
				sPUserCodeWebPart.Properties.Add(sPUserCodeProperty);
			}
			sPUserCodeProperty.Value = value as string;
		}
	}

	internal override Type GetTypeForExport(object control)
	{
		return typeof(string);
	}

	internal override ManagedLinkAttribute GetManagedLinkAttribute()
	{
		ManagedLinkAttribute managedLinkAttribute = null;
		if (_spUserCodeProperty.ManagedLinkFixup)
		{
			managedLinkAttribute = new ManagedLinkAttribute();
			managedLinkAttribute.Fixup = _spUserCodeProperty.ManagedLinkFixup;
			managedLinkAttribute.ConvertServerLinksToRelative = _spUserCodeProperty.ManagedLinkConvertServerLinksToRelative;
		}
		return managedLinkAttribute;
	}

	internal override MultilingualAttribute GetMultilingualAttribute()
	{
		return null;
	}

	internal override RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute()
	{
		RequiresDesignerPermissionAttribute result = null;
		if (_spUserCodeProperty.RequiresDesignerPermissionAttribute.HasValue)
		{
			result = new RequiresDesignerPermissionAttribute(_spUserCodeProperty.RequiresDesignerPermissionAttribute.Value);
		}
		return result;
	}
}
