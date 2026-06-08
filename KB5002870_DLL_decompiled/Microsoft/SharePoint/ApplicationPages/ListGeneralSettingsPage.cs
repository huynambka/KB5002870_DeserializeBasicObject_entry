using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListGeneralSettingsPage : ListPageBase
{
	protected TextBox TxtListTitle;

	protected TextBox TxtListDescription;

	protected InputFormSection NavigationSection;

	protected RadioButton RadDisplayOnLeftYes;

	protected RadioButton RadDisplayOnLeftNo;

	protected InputFormSection DirectionSection;

	protected DropDownList DdlDirection;

	protected InputFormSection SurveySection;

	protected RadioButton RadShowUserYes;

	protected RadioButton RadShowUserNo;

	protected RadioButton RadAllowMultiResponseYes;

	protected RadioButton RadAllowMultiResponseNo;

	protected InputFormSection EventSection;

	protected RadioButton RadEnablePeopleSelectorYes;

	protected RadioButton RadEnablePeopleSelectorNo;

	protected RadioButton RadEnableResourceSelectorYes;

	protected RadioButton RadEnableResourceSelectorNo;

	protected PlaceHolder ResourcePlaceHolder;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	private SPList ResourceList
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			return (from SPList list in (IEnumerable)contextWeb.Lists
				where (int)list.BaseTemplate == 402
				select list).FirstOrDefault();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Invalid comparison between Unknown and I4
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Invalid comparison between Unknown and I4
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		bool flag = string.Compare(((UnsecuredLayoutsPageBase)this).Web.WebTemplate, "MPS", ignoreCase: true) == 0;
		TxtListTitle.Text = base.List.Title;
		TxtListDescription.Text = base.List.Description;
		((Control)(object)NavigationSection).Visible = !flag && (int)base.List.BaseTemplate != 112;
		if (((Control)(object)NavigationSection).Visible)
		{
			RadDisplayOnLeftYes.Checked = base.List.OnQuickLaunch;
			RadDisplayOnLeftNo.Checked = !base.List.OnQuickLaunch;
		}
		((Control)(object)DirectionSection).Visible = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft;
		if (((Control)(object)DirectionSection).Visible)
		{
			for (int i = 0; i < DdlDirection.Items.Count; i++)
			{
				if (DdlDirection.Items[i].Value == base.List.Direction)
				{
					DdlDirection.SelectedIndex = i;
					break;
				}
			}
		}
		SPBaseType baseType = base.List.BaseType;
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "NewPageFilename");
		bool flag2 = value != null && value != "";
		((Control)(object)SurveySection).Visible = (int)baseType == 4 && !flag2;
		if (((Control)(object)SurveySection).Visible)
		{
			RadShowUserYes.Checked = base.List.ShowUser;
			RadShowUserNo.Checked = !base.List.ShowUser;
			RadAllowMultiResponseYes.Checked = base.List.AllowMultiResponses;
			RadAllowMultiResponseNo.Checked = !base.List.AllowMultiResponses;
		}
		((Control)(object)EventSection).Visible = (int)base.List.BaseTemplate == 106;
		if (((Control)(object)EventSection).Visible)
		{
			RadEnablePeopleSelectorYes.Checked = base.List.EnablePeopleSelector;
			RadEnablePeopleSelectorNo.Checked = !base.List.EnablePeopleSelector;
			RadEnableResourceSelectorYes.Checked = base.List.EnableResourceSelector;
			RadEnableResourceSelectorNo.Checked = !base.List.EnableResourceSelector;
			Guid guid = new Guid(GbwListFeatures.LookupId((SPListTemplateType)402));
			if (((UnsecuredLayoutsPageBase)this).Web.Features[guid] == null)
			{
				ResourcePlaceHolder.Visible = false;
			}
			if (ResourceList == null)
			{
				RadEnableResourceSelectorYes.Enabled = false;
				RadEnableResourceSelectorNo.Enabled = false;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!((Page)(object)this).IsPostBack)
		{
			TxtListTitle.Focus();
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		base.List.Title = TxtListTitle.Text;
		base.List.Description = TxtListDescription.Text;
		if (((Control)(object)NavigationSection).Visible)
		{
			base.List.OnQuickLaunch = RadDisplayOnLeftYes.Checked;
		}
		if (((Control)(object)DirectionSection).Visible)
		{
			base.List.Direction = DdlDirection.SelectedValue;
		}
		if (((Control)(object)SurveySection).Visible)
		{
			base.List.ShowUser = RadShowUserYes.Checked;
			base.List.AllowMultiResponses = RadAllowMultiResponseYes.Checked;
		}
		if (((Control)(object)EventSection).Visible)
		{
			base.List.EnablePeopleSelector = RadEnablePeopleSelectorYes.Checked;
			base.List.EnableResourceSelector = RadEnableResourceSelectorYes.Checked;
			if (base.List.EnableResourceSelector)
			{
				SPList resourceList = ResourceList;
				if (resourceList == null)
				{
					base.List.EnableResourceSelector = false;
				}
				else
				{
					base.List.ResourceListId = resourceList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
			}
		}
		base.List.Update();
		SPUtility.Redirect(base.ListEditPageLayoutsRelativeUrl, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
