using System.ComponentModel;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class LocalizedCategoryAttribute : CategoryAttribute
{
	public LocalizedCategoryAttribute(string category)
		: base(category)
	{
	}

	protected override string GetLocalizedString(string resourceName)
	{
		return Resources.GetString(resourceName);
	}
}
