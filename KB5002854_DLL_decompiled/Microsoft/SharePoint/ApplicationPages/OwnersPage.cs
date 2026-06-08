using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class OwnersPage : ApplicationsManagementPage
{
	protected PeopleEditor PickerOwner;

	protected PeopleEditor PickerOwner2;

	protected Button BtnOK;

	protected SiteAdministrationSelector Selector;

	protected void BtnConfirm_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (base.IsValid && ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem != null)
		{
			((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.OwnerLoginName = ((PickerEntity)((EntityEditor)PickerOwner).ResolvedEntities[0]).Key;
			if (((EntityEditor)PickerOwner2).ResolvedEntities.Count != 0)
			{
				((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.SecondaryContactLoginName = ((PickerEntity)((EntityEditor)PickerOwner2).ResolvedEntities[0]).Key;
			}
			else
			{
				((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.SecondaryContactLoginName = string.Empty;
			}
			RedirectToApplicationManagementPage();
		}
	}

	protected void OnContextChange(object sender, EventArgs e)
	{
		if (((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem != null)
		{
			PickerOwner.WebApplicationId = ((SPPersistedObject)((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.WebApplication).Id;
			PickerOwner.CommaSeparatedAccounts = ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.OwnerLoginName;
			((WebControl)(object)PickerOwner).Enabled = true;
			PickerOwner2.WebApplicationId = ((SPPersistedObject)((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.WebApplication).Id;
			PickerOwner2.CommaSeparatedAccounts = ((ContextSelector<SPSiteAdministration>)(object)Selector).CurrentItem.SecondaryContactLoginName;
			((WebControl)(object)PickerOwner2).Enabled = true;
			BtnOK.Enabled = true;
		}
		else
		{
			BtnOK.Enabled = false;
		}
	}
}
