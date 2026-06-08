using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class MembersToolPart : FrameworkClassesToolPart
{
	private TextBox numberLimitTextBox;

	private DropDownList toolbarChooser;

	private RadioButton radDisplayWebUsersGroups;

	private RadioButton radDisplayMemberGroupMembership;

	private RadioButton radDisplayGroupMembership;

	private PeopleEditor peopleEditorGroup;

	protected override void CreateChildControls()
	{
		Title = WebPartPageResource.GetString("MembersToolPartTitle");
		ChromeType = PartChromeType.TitleAndBorder;
		MembersWebPart membersWebPart = (MembersWebPart)base.ParentToolPane.SelectedAspWebPart;
		radDisplayWebUsersGroups = new RadioButton();
		radDisplayWebUsersGroups.GroupName = "MemberWebPart_DisplayType";
		radDisplayWebUsersGroups.Text = WebPartPageResource.GetString("DisplayCurrentWebUsersGroups");
		radDisplayWebUsersGroups.ToolTip = WebPartPageResource.GetString("DisplayCurrentWebUsersGroups");
		radDisplayWebUsersGroups.Checked = membersWebPart.DisplayType == MembersWebPartDisplayType.WebUserGroups;
		Controls.Add(radDisplayWebUsersGroups);
		radDisplayMemberGroupMembership = new RadioButton();
		radDisplayMemberGroupMembership.GroupName = "MemberWebPart_DisplayType";
		radDisplayMemberGroupMembership.Text = WebPartPageResource.GetString("DisplayMemberGroupMembership");
		radDisplayMemberGroupMembership.ToolTip = WebPartPageResource.GetString("DisplayMemberGroupMembership");
		radDisplayMemberGroupMembership.Checked = membersWebPart.DisplayType == MembersWebPartDisplayType.WebMemberGroup;
		Controls.Add(radDisplayMemberGroupMembership);
		radDisplayGroupMembership = new RadioButton();
		radDisplayGroupMembership.GroupName = "MemberWebPart_DisplayType";
		radDisplayGroupMembership.Text = WebPartPageResource.GetString("DisplayGroupMembership");
		radDisplayGroupMembership.ToolTip = WebPartPageResource.GetString("DisplayGroupMembership");
		radDisplayGroupMembership.Checked = membersWebPart.DisplayType == MembersWebPartDisplayType.GroupMembership;
		Controls.Add(radDisplayGroupMembership);
		peopleEditorGroup = new PeopleEditor();
		peopleEditorGroup.SelectionSet = "SPGroup";
		peopleEditorGroup.PlaceButtonsUnderEntityEditor = true;
		peopleEditorGroup.MultiSelect = false;
		peopleEditorGroup.Width = Unit.Pixel(200);
		if (membersWebPart.MembershipGroupId > 0)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			try
			{
				SPGroup byIDNoThrow = contextWeb.SiteGroups.GetByIDNoThrow(membersWebPart.MembershipGroupId);
				if (byIDNoThrow != null)
				{
					peopleEditorGroup.SetPrincipalAsResolveEntity(byIDNoThrow);
				}
			}
			catch (Exception)
			{
			}
		}
		Controls.Add(peopleEditorGroup);
		numberLimitTextBox = new TextBox();
		numberLimitTextBox.Text = membersWebPart.NumberLimit.ToString();
		numberLimitTextBox.CssClass = "UserSelect";
		numberLimitTextBox.Attributes["title"] = WebPartPageResource.GetString("NumberLimit");
		Controls.Add(numberLimitTextBox);
		toolbarChooser = new DropDownList();
		toolbarChooser.CssClass = "UserSelect";
		toolbarChooser.Attributes["title"] = WebPartPageResource.GetString("ToolbarSelectorLabel");
		ListItem listItem = null;
		listItem = new ListItem();
		listItem.Value = "0";
		if (membersWebPart.Toolbar)
		{
			listItem.Selected = true;
		}
		listItem.Text = WebPartPageResource.GetString("SummaryToolbar");
		toolbarChooser.Items.Add(listItem);
		listItem = new ListItem();
		listItem.Value = "1";
		if (!membersWebPart.Toolbar)
		{
			listItem.Selected = true;
		}
		listItem.Text = WebPartPageResource.GetString("NoToolbar");
		toolbarChooser.Items.Add(listItem);
		Controls.Add(toolbarChooser);
		Controls.Add(new LiteralControl("</div>"));
		base.ChildControlsCreated = true;
	}

	public override void ApplyChanges()
	{
		if (numberLimitTextBox == null || toolbarChooser == null || radDisplayWebUsersGroups == null || radDisplayMemberGroupMembership == null || radDisplayGroupMembership == null || peopleEditorGroup == null)
		{
			return;
		}
		MembersWebPart membersWebPart = (MembersWebPart)base.ParentToolPane.SelectedAspWebPart;
		bool toolbar = toolbarChooser.SelectedItem.Value == string.Empty || Convert.ToInt32(toolbarChooser.SelectedItem.Value) == 0;
		int numberLimit = 0;
		try
		{
			numberLimit = ((!(numberLimitTextBox.Text == string.Empty)) ? Convert.ToInt32(numberLimitTextBox.Text) : 0);
		}
		catch
		{
		}
		MembersWebPartDisplayType displayType = (radDisplayGroupMembership.Checked ? MembersWebPartDisplayType.GroupMembership : (radDisplayMemberGroupMembership.Checked ? MembersWebPartDisplayType.WebMemberGroup : MembersWebPartDisplayType.WebUserGroups));
		int membershipGroupId = 0;
		ArrayList resolvedEntities = peopleEditorGroup.ResolvedEntities;
		if (resolvedEntities != null && resolvedEntities.Count > 0)
		{
			PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
			string s = pickerEntity.EntityData[PeopleEditorEntityDataKeys.SharePointGroupId] as string;
			membershipGroupId = int.Parse(s, CultureInfo.InvariantCulture);
		}
		try
		{
			membersWebPart.Toolbar = toolbar;
			membersWebPart.NumberLimit = numberLimit;
			membersWebPart.DisplayType = displayType;
			membersWebPart.MembershipGroupId = membershipGroupId;
		}
		catch (Exception ex)
		{
			if (ex is WebPartPageUserException)
			{
				base.ParentToolPane.ErrorText = ex.Message;
			}
		}
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NumberLimit")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		numberLimitTextBox.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DisplayType")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		radDisplayWebUsersGroups.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		radDisplayMemberGroupMembership.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		radDisplayGroupMembership.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute(HtmlTextWriterAttribute.Width, "15px", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.Write("&nbsp;");
		output.RenderEndTag();
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		peopleEditorGroup.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ToolbarSelectorLabel")));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		toolbarChooser.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
