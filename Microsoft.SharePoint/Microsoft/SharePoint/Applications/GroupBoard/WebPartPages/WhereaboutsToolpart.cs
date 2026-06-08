using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x0200359D RID: 13725
	internal sealed class WhereaboutsToolpart : FrameworkClassesToolPart
	{
		// Token: 0x0601FEA2 RID: 130722 RVA: 0x00B0ED59 File Offset: 0x00B0CF59
		public WhereaboutsToolpart()
		{
			this.Title = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACaption", new object[0]));
		}

		// Token: 0x0601FEA3 RID: 130723 RVA: 0x00B0ED7C File Offset: 0x00B0CF7C
		protected override void CreateChildControls()
		{
			this.m_whereaboutWebPart = (WhereaboutsWebPart)base.ParentToolPane.SelectedAspWebPart;
			this.m_callTrackingLists = new DropDownList();
			this.m_callTrackingLists.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANone", new object[0])), Guid.Empty.ToString()));
			foreach (object obj in base.Web.Lists)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == SPListTemplateType.CallTrack)
				{
					this.m_callTrackingLists.Items.Add(new ListItem(splist.Title, splist.ID.ToString()));
				}
			}
			try
			{
				this.m_callTrackingLists.SelectedValue = this.m_whereaboutWebPart.CallTrackingListId.ToString();
			}
			catch (ArgumentOutOfRangeException)
			{
				this.m_callTrackingLists.SelectedIndex = 0;
			}
			this.m_callTrackingLists.CssClass = "UserSelect";
			this.m_callTrackingLists.Style["width"] = "180px";
			this.m_callTrackingLists.Attributes["title"] = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACallTrackingListTitle", new object[0]));
			this.Controls.Add(this.m_callTrackingLists);
			this.m_groupScheduleLists = new DropDownList();
			this.m_groupScheduleLists.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANone", new object[0])), Guid.Empty.ToString()));
			foreach (object obj2 in base.Web.Lists)
			{
				SPList splist2 = (SPList)obj2;
				if (splist2.BaseTemplate == SPListTemplateType.Events && splist2.EnablePeopleSelector)
				{
					this.m_groupScheduleLists.Items.Add(new ListItem(splist2.Title, splist2.ID.ToString()));
				}
			}
			try
			{
				this.m_groupScheduleLists.SelectedValue = this.m_whereaboutWebPart.EventListId.ToString();
			}
			catch (ArgumentOutOfRangeException)
			{
				this.m_groupScheduleLists.SelectedIndex = 0;
			}
			this.m_groupScheduleLists.CssClass = "UserSelect";
			this.m_groupScheduleLists.Style["width"] = "180px";
			this.m_groupScheduleLists.Attributes["title"] = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWAEventListTitle", new object[0]));
			this.Controls.Add(this.m_groupScheduleLists);
			string text = Convert.ToString(5, CultureInfo.InvariantCulture);
			string text2 = Convert.ToString(10, CultureInfo.InvariantCulture);
			string text3 = Convert.ToString(15, CultureInfo.InvariantCulture);
			string text4 = Convert.ToString(20, CultureInfo.InvariantCulture);
			string text5 = Convert.ToString(25, CultureInfo.InvariantCulture);
			this.m_rowLimit = new DropDownList();
			this.m_rowLimit.Items.Add(new ListItem(text, text));
			this.m_rowLimit.Items.Add(new ListItem(text2, text2));
			this.m_rowLimit.Items.Add(new ListItem(text3, text3));
			this.m_rowLimit.Items.Add(new ListItem(text4, text4));
			this.m_rowLimit.Items.Add(new ListItem(text5, text5));
			string text6 = Convert.ToString(this.m_whereaboutWebPart.RowLimit, CultureInfo.InvariantCulture);
			this.m_rowLimit.SelectedValue = (string.IsNullOrEmpty(text6) ? text2 : text6);
			this.m_rowLimit.CssClass = "UserSelect";
			this.m_rowLimit.Style["width"] = "180px";
			this.m_rowLimit.Attributes["title"] = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANumberOfUsersTitle", new object[0]));
			this.Controls.Add(this.m_rowLimit);
			base.CreateChildControls();
		}

		// Token: 0x0601FEA4 RID: 130724 RVA: 0x00B0F200 File Offset: 0x00B0D400
		public override void ApplyChanges()
		{
			this.EnsureChildControls();
			this.m_whereaboutWebPart.CallTrackingListId = new Guid(this.m_callTrackingLists.SelectedValue);
			this.m_whereaboutWebPart.EventListId = new Guid(this.m_groupScheduleLists.SelectedValue);
			this.m_whereaboutWebPart.RowLimit = Convert.ToInt32(this.m_rowLimit.SelectedValue, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601FEA5 RID: 130725 RVA: 0x00B0F26C File Offset: 0x00B0D46C
		protected override void RenderToolPart(HtmlTextWriter output)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACallTrackingListDescription", new object[0])), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACallTrackingListTitle", new object[0]) + ":"));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_callTrackingLists.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWAEventListDescription", new object[0])), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWAEventListTitle", new object[0]) + ":"));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_groupScheduleLists.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANumberOfUsersDescription", new object[0])), false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.WriteLine(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANumberOfUsersTitle", new object[0]) + ":"));
			output.RenderEndTag();
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			this.m_rowLimit.RenderControl(output);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}

		// Token: 0x0401A00F RID: 106511
		private const int PRESET_ROWLIMIT_5 = 5;

		// Token: 0x0401A010 RID: 106512
		private const int PRESET_ROWLIMIT_10 = 10;

		// Token: 0x0401A011 RID: 106513
		private const int PRESET_ROWLIMIT_15 = 15;

		// Token: 0x0401A012 RID: 106514
		private const int PRESET_ROWLIMIT_20 = 20;

		// Token: 0x0401A013 RID: 106515
		private const int PRESET_ROWLIMIT_25 = 25;

		// Token: 0x0401A014 RID: 106516
		private DropDownList m_callTrackingLists;

		// Token: 0x0401A015 RID: 106517
		private DropDownList m_groupScheduleLists;

		// Token: 0x0401A016 RID: 106518
		private DropDownList m_rowLimit;

		// Token: 0x0401A017 RID: 106519
		private WhereaboutsWebPart m_whereaboutWebPart;
	}
}
