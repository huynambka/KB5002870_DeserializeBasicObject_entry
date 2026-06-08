using System.Reflection;

namespace Microsoft.SharePoint.WebPartPages;

internal interface IPropertySheetPropertiesFilter
{
	bool ShouldAddProperty(PropertyInfo pi);

	bool ShouldMakeExtraChecks();
}
