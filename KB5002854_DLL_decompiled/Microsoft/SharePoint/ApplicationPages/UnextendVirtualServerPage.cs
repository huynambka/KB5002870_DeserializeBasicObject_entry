using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UnextendVirtualServerPage : DialogAdminPageBase
{
	protected InputFormRadioButton RadNotDeleteIisWebSites;

	protected InputFormRadioButton RadDeleteIisWebSites;

	protected WebApplicationSelector WebApplicationSelector;

	protected Button BtnDeleteApp;

	protected DropDownList DdlIisSettings;

	protected void OnContextChange(object sender, EventArgs e)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected I4, but got Unknown
		DdlIisSettings.Items.Clear();
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem;
		foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
		{
			if (currentItem.IisSettings.ContainsKey(value))
			{
				DdlIisSettings.Items.Add(new ListItem(SPHttpUtility.NoEncode(string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[2]
				{
					currentItem.IisSettings[value].ServerComment,
					SPAlternateUrl.GetZoneName(value)
				})), SPHttpUtility.NoEncode(((int)value).ToString(NumberFormatInfo.InvariantInfo))));
			}
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		if (DdlIisSettings.SelectedIndex >= 0 && !string.IsNullOrEmpty(DdlIisSettings.SelectedValue))
		{
			SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem;
			SPUrlZone val = (SPUrlZone)int.Parse(DdlIisSettings.SelectedValue, NumberFormatInfo.InvariantInfo);
			SPIisSettings val2 = currentItem.IisSettings[val];
			string[] array = new string[1] { val2.ServerComment };
			string[] array2 = new string[1] { val2.Path.ToString() };
			SPWebApplication.UnprovisionIisWebSites(((CheckBox)(object)RadDeleteIisWebSites).Checked, array, ((SPPersistedObject)currentItem.ApplicationPool).Name);
			bool flag = currentItem.IisSettings.Count == 1;
			SPSolution.RetractSolutions(((SPPersistedObject)currentItem).Farm, ((SPPersistedObject)currentItem).Id, array2, array, flag);
			if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SPFarm.Local.TimerService).Instances).Count > 1)
			{
				SPIisWebsiteUnprovisioningJobDefinition val3 = new SPIisWebsiteUnprovisioningJobDefinition(((CheckBox)(object)RadDeleteIisWebSites).Checked, array, ((SPPersistedObject)currentItem.ApplicationPool).Name, array2, ((SPPersistedObject)currentItem).Id, flag);
				((SPJobDefinition)val3).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
				((SPPersistedObject)val3).Update();
			}
			currentItem.IisSettings.Remove(val);
			if ((int)val != 0)
			{
				currentItem.AlternateUrls.UnsetResponseUrl(val);
				((SPPersistedObject)currentItem.AlternateUrls).Update();
			}
			((SPPersistedObject)currentItem).Update();
			EndOperation();
		}
	}
}
