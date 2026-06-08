using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ProfilePropertyEditor : FilterPropertyEditorControl<UserContextFilterWebPart>
{
	private RadioButton usernameRadioButton;

	private RadioButton profileValueRadioButton;

	private DropDownList profilePropertiesDropDown;

	private CustomValidator propValidator;

	public ProfilePropertyEditor()
		: base(LocStringId.UserContextFilterWebPart_SelectValueToProvide)
	{
		base.DisableWhenConnected = true;
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		RadioButtonGroup radioButtonGroup = new RadioButtonGroup("UserInputFilterValueName");
		RadioButton radioButton = radioButtonGroup.CreateButtonWithId("UserName");
		Label label = RadioButtonGroup.CreateLabel(radioButton, false, LocStringId.UserContextFilterWebPart_CurrentUserLabelHtmlFormat, ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName.ToLower(CultureInfo.CurrentUICulture));
		label.ID = "UserLabel";
		RadioButton radioButton2 = radioButtonGroup.CreateButtonWithId("Profile");
		Label label2 = RadioButtonGroup.CreateLabel(radioButton2, LocStringId.UserContextFilterWebPart_UserProfileLabel);
		DropDownList dropDownList = new DropDownList();
		dropDownList.ID = "ProfileProperties";
		dropDownList.Width = Unit.Pixel(176);
		TableBuilder tableBuilder = new TableBuilder();
		tableBuilder.Table.Style.Add(HtmlTextWriterStyle.Padding, Unit.Pixel(0).ToString());
		tableBuilder.AddRow(radioButton, label).Cells[0].VerticalAlign = VerticalAlign.Top;
		tableBuilder.AddRow(radioButton2, label2).Cells[0].VerticalAlign = VerticalAlign.Top;
		tableBuilder.AddRow("&nbsp", new Control[2]
		{
			dropDownList,
			CustomPropertyEditorControlBase.CreateRequiredValueMarkerLabel()
		});
		Controls.Add(tableBuilder.Table);
		propValidator = CustomPropertyEditorControlBase.CreateCustomValidator();
		propValidator.ErrorMessage = WCUtil.Text(LocStringId.UserContextFilterWebPart_UserProfileMustBeSpecified);
		propValidator.ServerValidate += profilePropertiesDropDown_ServerValidate;
		Controls.Add(propValidator);
		usernameRadioButton = radioButton;
		profileValueRadioButton = radioButton2;
		profilePropertiesDropDown = dropDownList;
		usernameRadioButton = radioButton;
		profileValueRadioButton = radioButton2;
		profilePropertiesDropDown = dropDownList;
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		string text = ClientID + "_EnableDropDown";
		string text2 = text + "();";
		string text3 = "function " + text + "() \r\n{\r\n    var userSelected = document.getElementById('" + usernameRadioButton.ClientID + "').checked;\r\n    document.getElementById('" + profilePropertiesDropDown.ClientID + "').disabled = userSelected;\r\n}";
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "EnableDropDown", text3);
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "Startup", text2);
		usernameRadioButton.Attributes.Add("onclick", text2);
		profileValueRadioButton.Attributes.Add("onclick", text2);
		EnsureProfilePropertiesPopulated();
	}

	public override void ApplyChanges()
	{
		base.ApplyChanges();
		EnsureChildControls();
		if (usernameRadioButton.Checked)
		{
			base.AssociatedWebPart.ValueKind = UserContextFilterValueKind.UserName;
			return;
		}
		base.AssociatedWebPart.ValueKind = UserContextFilterValueKind.ProfileValue;
		base.AssociatedWebPart.ProfilePropertyName = profilePropertiesDropDown.SelectedValue;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		bool flag = base.AssociatedWebPart.ValueKind == UserContextFilterValueKind.UserName;
		usernameRadioButton.Checked = flag;
		profileValueRadioButton.Checked = !flag;
		profilePropertiesDropDown.Enabled = !flag;
		EnsureProfilePropertiesPopulated();
		string profilePropertyName = base.AssociatedWebPart.ProfilePropertyName;
		if (profilePropertiesDropDown.Items.FindByValue(profilePropertyName) != null)
		{
			profilePropertiesDropDown.SelectedValue = profilePropertyName;
		}
	}

	private void EnsureProfilePropertiesPopulated()
	{
		DropDownList dropDownList = profilePropertiesDropDown;
		if (dropDownList.Items.Count != 0)
		{
			return;
		}
		try
		{
			ProfileSubtypePropertyManager defaultProfileSubtypeProperties = ProfileLoader.GetProfileLoader().GetUserProfileManager().DefaultProfileSubtypeProperties;
			List<ListItem> list = new List<ListItem>();
			dropDownList.Items.Add(string.Empty);
			foreach (ProfileSubtypeProperty item in defaultProfileSubtypeProperties)
			{
				if (item.CoreProperty.Type != "binary" && item.DefaultPrivacy == Privacy.Public)
				{
					string displayName = item.DisplayName;
					list.Add(new ListItem(displayName, item.Name));
				}
			}
			list.Sort((ListItem l1, ListItem l2) => StringComparer.CurrentCulture.Compare(l1.Text, l2.Text));
			foreach (ListItem item2 in list)
			{
				dropDownList.Items.Add(item2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(962753144u, ULSCat.msoulscat_usercontextfiltertoolpart_cs, ex);
		}
	}

	private void profilePropertiesDropDown_ServerValidate(object source, ServerValidateEventArgs e)
	{
		e.IsValid = !profileValueRadioButton.Checked || !string.IsNullOrEmpty(profilePropertiesDropDown.SelectedValue);
	}
}
