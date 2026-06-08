using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class StaticListFilterValuesPickerUI : ListFilterValuesPickerUIBase<StaticListFilterValuesPickerContext>
{
	protected override void PopulateListItems()
	{
		base.SortItems = false;
		foreach (FilterValuePair userDefinedValue in base.Configuration.UserDefinedValues)
		{
			AddListItem(userDefinedValue.Value, userDefinedValue.Description);
		}
	}
}
