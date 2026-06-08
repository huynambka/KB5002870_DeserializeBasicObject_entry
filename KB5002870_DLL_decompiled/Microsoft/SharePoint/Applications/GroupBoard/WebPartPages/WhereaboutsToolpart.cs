using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

internal sealed class WhereaboutsToolpart : FrameworkClassesToolPart
{
	private const int PRESET_ROWLIMIT_5 = 5;

	private const int PRESET_ROWLIMIT_10 = 10;

	private const int PRESET_ROWLIMIT_15 = 15;

	private const int PRESET_ROWLIMIT_20 = 20;

	private const int PRESET_ROWLIMIT_25 = 25;

	private DropDownList m_callTrackingLists;

	private DropDownList m_groupScheduleLists;

	private DropDownList m_rowLimit;

	private WhereaboutsWebPart m_whereaboutWebPart;

	public WhereaboutsToolpart()
	{
		Title = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACaption"));
	}

	protected override void CreateChildControls()
	{
		m_whereaboutWebPart = (WhereaboutsWebPart)base.ParentToolPane.SelectedAspWebPart;
		m_callTrackingLists = new DropDownList();
		m_callTrackingLists.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANone")), Guid.Empty.ToString()));
		foreach (SPList list in base.Web.Lists)
		{
			if (list.BaseTemplate == SPListTemplateType.CallTrack)
			{
				m_callTrackingLists.Items.Add(new ListItem(list.Title, list.ID.ToString()));
			}
		}
		try
		{
			m_callTrackingLists.SelectedValue = m_whereaboutWebPart.CallTrackingListId.ToString();
		}
		catch (ArgumentOutOfRangeException)
		{
			m_callTrackingLists.SelectedIndex = 0;
		}
		m_callTrackingLists.CssClass = "UserSelect";
		m_callTrackingLists.Style["width"] = "180px";
		m_callTrackingLists.Attributes["title"] = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACallTrackingListTitle"));
		Controls.Add(m_callTrackingLists);
		m_groupScheduleLists = new DropDownList();
		m_groupScheduleLists.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANone")), Guid.Empty.ToString()));
		foreach (SPList list2 in base.Web.Lists)
		{
			if (list2.BaseTemplate == SPListTemplateType.Events && list2.EnablePeopleSelector)
			{
				m_groupScheduleLists.Items.Add(new ListItem(list2.Title, list2.ID.ToString()));
			}
		}
		try
		{
			m_groupScheduleLists.SelectedValue = m_whereaboutWebPart.EventListId.ToString();
		}
		catch (ArgumentOutOfRangeException)
		{
			m_groupScheduleLists.SelectedIndex = 0;
		}
		m_groupScheduleLists.CssClass = "UserSelect";
		m_groupScheduleLists.Style["width"] = "180px";
		m_groupScheduleLists.Attributes["title"] = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWAEventListTitle"));
		Controls.Add(m_groupScheduleLists);
		string text = Convert.ToString(5, CultureInfo.InvariantCulture);
		string text2 = Convert.ToString(10, CultureInfo.InvariantCulture);
		string text3 = Convert.ToString(15, CultureInfo.InvariantCulture);
		string text4 = Convert.ToString(20, CultureInfo.InvariantCulture);
		string text5 = Convert.ToString(25, CultureInfo.InvariantCulture);
		m_rowLimit = new DropDownList();
		m_rowLimit.Items.Add(new ListItem(text, text));
		m_rowLimit.Items.Add(new ListItem(text2, text2));
		m_rowLimit.Items.Add(new ListItem(text3, text3));
		m_rowLimit.Items.Add(new ListItem(text4, text4));
		m_rowLimit.Items.Add(new ListItem(text5, text5));
		string text6 = Convert.ToString(m_whereaboutWebPart.RowLimit, CultureInfo.InvariantCulture);
		m_rowLimit.SelectedValue = (string.IsNullOrEmpty(text6) ? text2 : text6);
		m_rowLimit.CssClass = "UserSelect";
		m_rowLimit.Style["width"] = "180px";
		m_rowLimit.Attributes["title"] = SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANumberOfUsersTitle"));
		Controls.Add(m_rowLimit);
		base.CreateChildControls();
	}

	public override void ApplyChanges()
	{
		EnsureChildControls();
		m_whereaboutWebPart.CallTrackingListId = new Guid(m_callTrackingLists.SelectedValue);
		m_whereaboutWebPart.EventListId = new Guid(m_groupScheduleLists.SelectedValue);
		m_whereaboutWebPart.RowLimit = Convert.ToInt32(m_rowLimit.SelectedValue, CultureInfo.InvariantCulture);
	}

	protected override void RenderToolPart(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACallTrackingListDescription")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWACallTrackingListTitle") + ":"));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		m_callTrackingLists.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWAEventListDescription")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWAEventListTitle") + ":"));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		m_groupScheduleLists.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionHead ms-bold", fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANumberOfUsersDescription")), fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.WriteLine(SPHttpUtility.NoEncode(SPResource.GetString("ToolpartWANumberOfUsersTitle") + ":"));
		output.RenderEndTag();
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserSectionBody", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		m_rowLimit.RenderControl(output);
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
