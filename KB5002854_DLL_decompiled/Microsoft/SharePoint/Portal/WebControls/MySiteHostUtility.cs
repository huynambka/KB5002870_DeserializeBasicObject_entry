using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class MySiteHostUtility
{
	internal static void PreventWebPartMenuDeletion(Menu menu)
	{
		if (menu != null)
		{
			MenuItem val = menu.MenuItems.ItemFromID("MSOMenu_Delete");
			MenuItem val2 = menu.MenuItems.ItemFromID("MSOMenu_Export");
			if (val != null)
			{
				val.Enabled = false;
			}
			if (val2 != null)
			{
				menu.MenuItems.Remove(val2);
			}
		}
	}
}
