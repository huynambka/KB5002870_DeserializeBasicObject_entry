using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E93 RID: 11923
	internal class MembersToolPart : FrameworkClassesToolPart
	{
		// Token: 0x0601CD67 RID: 118119 RVA: 0x009D7D94 File Offset: 0x009D5F94
		protected override void CreateChildControls()
		{
			this.Title = WebPartPageResource.GetString("MembersToolPartTitle");
			this.ChromeType = PartChromeType.TitleAndBorder;
			MembersWebPart membersWebPart = (MembersWebPart)base.ParentToolPane.SelectedAspWebPart;
			this.radDisplayWebUsersGroups = new RadioButton();
			this.radDisplayWebUsersGroups.GroupName = "MemberWebPart_DisplayType";
			this.radDisplayWebUsersGroups.Text = WebPartPageResource.GetString("DisplayCurrentWebUsersGroups");
			this.radDisplayWebUsersGroups.ToolTip = WebPartPageResource.GetString("DisplayCurrentWebUsersGroups");
			this.radDisplayWebUsersGroups.Checked = membersWebPart.DisplayType == MembersWebPartDisplayType.WebUserGroups;
			this.Controls.Add(this.radDisplayWebUsersGroups);
			this.radDisplayMemberGroupMembership = new RadioButton();
			this.radDisplayMemberGroupMembership.GroupName = "MemberWebPart_DisplayType";
			this.radDisplayMemberGroupMembership.Text = WebPartPageResource.GetString("DisplayMemberGroupMembership");
			this.radDisplayMemberGroupMembership.ToolTip = WebPartPageResource.GetString("DisplayMemberGroupMembership");
			this.radDisplayMemberGroupMembership.Checked = membersWebPart.DisplayType == MembersWebPartDisplayType.WebMemberGroup;
			this.Controls.Add(this.radDisplayMemberGroupMembership);
			this.radDisplayGroupMembership = new RadioButton();
			this.radDisplayGroupMembership.GroupName = "MemberWebPart_DisplayType";
			this.radDisplayGroupMembership.Text = WebPartPageResource.GetString("DisplayGroupMembership");
			this.radDisplayGroupMembership.ToolTip = WebPartPageResource.GetString("DisplayGroupMembership");
			this.radDisplayGroupMembership.Checked = membersWebPart.DisplayType == MembersWebPartDisplayType.GroupMembership;
			this.Controls.Add(this.radDisplayGroupMembership);
			this.peopleEditorGroup = new PeopleEditor();
			this.peopleEditorGroup.SelectionSet = "SPGroup";
			this.peopleEditorGroup.PlaceButtonsUnderEntityEditor = true;
			this.peopleEditorGroup.MultiSelect = false;
			this.peopleEditorGroup.Width = Unit.Pixel(200);
			if (membersWebPart.MembershipGroupId > 0)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				try
				{
					SPGroup byIDNoThrow = contextWeb.SiteGroups.GetByIDNoThrow(membersWebPart.MembershipGroupId);
					if (byIDNoThrow != null)
					{
						this.peopleEditorGroup.SetPrincipalAsResolveEntity(byIDNoThrow);
					}
				}
				catch (Exception)
				{
				}
			}
			this.Controls.Add(this.peopleEditorGroup);
			this.numberLimitTextBox = new TextBox();
			this.numberLimitTextBox.Text = membersWebPart.NumberLimit.ToString();
			this.numberLimitTextBox.CssClass = "UserSelect";
			this.numberLimitTextBox.Attributes["title"] = WebPartPageResource.GetString("NumberLimit");
			this.Controls.Add(this.numberLimitTextBox);
			this.toolbarChooser = new DropDownList();
			this.toolbarChooser.CssClass = "UserSelect";
			this.toolbarChooser.Attributes["title"] = WebPartPageResource.GetString("ToolbarSelectorLabel");
			ListItem listItem = new ListItem();
			listItem.Value = "0";
			if (membersWebPart.Toolbar)
			{
				listItem.Selected = true;
			}
			listItem.Text = WebPartPageResource.GetString("SummaryToolbar");
			this.toolbarChooser.Items.Add(listItem);
			listItem = new ListItem();
			listItem.Value = "1";
			if (!membersWebPart.Toolbar)
			{
				listItem.Selected = true;
			}
			listItem.Text = WebPartPageResource.GetString("NoToolbar");
			this.toolbarChooser.Items.Add(listItem);
			this.Controls.Add(this.toolbarChooser);
			this.Controls.Add(new LiteralControl("</div>"));
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601CD68 RID: 118120 RVA: 0x009D80FC File Offset: 0x009D62FC
		public override void ApplyChanges()
		{
			if (this.numberLimitTextBox == null || this.toolbarChooser == null || this.radDisplayWebUsersGroups == null || this.radDisplayMemberGroupMembership == null || this.radDisplayGroupMembership == null || this.peopleEditorGroup == null)
			{
				return;
			}
			MembersWebPart membersWebPart = (MembersWebPart)base.ParentToolPane.SelectedAspWebPart;
			bool flag = this.toolbarChooser.SelectedItem.Value == string.Empty || Convert.ToInt32(this.toolbarChooser.SelectedItem.Value) == 0;
			int num = 0;
			try
			{
				num = ((this.numberLimitTextBox.Text == string.Empty) ? 0 : Convert.ToInt32(this.numberLimitTextBox.Text));
			}
			catch
			{
			}
			MembersWebPartDisplayType membersWebPartDisplayType;
			if (this.radDisplayGroupMembership.Checked)
			{
				membersWebPartDisplayType = MembersWebPartDisplayType.GroupMembership;
			}
			else if (this.radDisplayMemberGroupMembership.Checked)
			{
				membersWebPartDisplayType = MembersWebPartDisplayType.WebMemberGroup;
			}
			else
			{
				membersWebPartDisplayType = MembersWebPartDisplayType.WebUserGroups;
			}
			int num2 = 0;
			ArrayList resolvedEntities = this.peopleEditorGroup.ResolvedEntities;
			if (resolvedEntities != null && resolvedEntities.Count > 0)
			{
				PickerEntity pickerEntity = (PickerEntity)resolvedEntities[0];
				string text = pickerEntity.EntityData[PeopleEditorEntityDataKeys.SharePointGroupId] as string;
				num2 = int.Parse(text, CultureInfo.InvariantCulture);
			}
			try
			{
				membersWebPart.Toolbar = flag;
				membersWebPart.NumberLimit = num;
				membersWebPart.DisplayType = membersWebPartDisplayType;
				membersWebPart.MembershipGroupId = num2;
			}
			catch (Exception ex)
			{
				if (ex is WebPartPageUserException)
				{
					base.ParentToolPane.ErrorText = ex.Message;
				}
			}
		}

		// Token: 0x0601CD69 RID: 118121 RVA: 0x009D8288 File Offset: 0x009D6488
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NumberLimit")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.numberLimitTextBox.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("DisplayType")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.radDisplayWebUsersGroups.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.radDisplayMemberGroupMembership.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.radDisplayGroupMembership.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Width, "15px", false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("&nbsp;");
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			this.peopleEditorGroup.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ToolbarSelectorLabel")));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.toolbarChooser.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0401803E RID: 98366
		private TextBox numberLimitTextBox;

		// Token: 0x0401803F RID: 98367
		private DropDownList toolbarChooser;

		// Token: 0x04018040 RID: 98368
		private RadioButton radDisplayWebUsersGroups;

		// Token: 0x04018041 RID: 98369
		private RadioButton radDisplayMemberGroupMembership;

		// Token: 0x04018042 RID: 98370
		private RadioButton radDisplayGroupMembership;

		// Token: 0x04018043 RID: 98371
		private PeopleEditor peopleEditorGroup;
	}
}
