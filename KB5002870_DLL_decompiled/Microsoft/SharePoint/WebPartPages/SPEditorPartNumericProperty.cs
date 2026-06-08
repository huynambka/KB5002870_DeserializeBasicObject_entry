using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPEditorPartNumericProperty : SPEditorPartProperty
{
	private Type m_propertyType;

	public Type PropertyType => m_propertyType;

	public SPEditorPartNumericProperty(string name, string displayName, bool requiresDesignerPermission, Type propertyType)
		: base(name, displayName, requiresDesignerPermission)
	{
		if (!ExtendedPropertyInfo.IsNumericType(propertyType))
		{
			string message = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("InvalidArgumentText"), new object[1] { "propertyType" });
			throw new ArgumentException(message, "propertyType");
		}
		m_propertyType = propertyType;
	}

	internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
	{
		return new SPEditorPartNumericPropertySyncChangesEventArgs();
	}
}
