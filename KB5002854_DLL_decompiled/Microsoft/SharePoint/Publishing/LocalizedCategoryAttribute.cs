using System.ComponentModel;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal sealed class LocalizedCategoryAttribute : CategoryAttribute
{
	public LocalizedCategoryAttribute(string category)
		: base(category)
	{
	}

	protected override string GetLocalizedString(string value)
	{
		return Resources.GetString(ResourceFileType.Satellite, value, useUICulture: true);
	}
}
