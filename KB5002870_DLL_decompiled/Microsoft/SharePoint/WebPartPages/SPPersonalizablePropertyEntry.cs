using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class SPPersonalizablePropertyEntry
{
	internal abstract string Name { get; }

	internal abstract bool IsSensitive { get; }

	internal abstract PersonalizationScope Scope { get; }

	internal abstract bool IsWebPartBaseProperty { get; }

	internal abstract object GetValue(object control);

	internal abstract void SetValue(object control, object value);

	internal abstract object GetPropertyExportValue(object control);

	internal abstract void SetPropertyImportValue(object control, object value);

	internal abstract Type GetTypeForExport(object control);

	internal abstract ManagedLinkAttribute GetManagedLinkAttribute();

	internal abstract MultilingualAttribute GetMultilingualAttribute();

	internal abstract RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute();
}
