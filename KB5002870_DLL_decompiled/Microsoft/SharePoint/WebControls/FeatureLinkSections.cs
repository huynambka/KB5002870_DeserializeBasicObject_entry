using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FeatureLinkSections : Table
{
	public int Columns
	{
		get
		{
			if (ViewState["Columns"] == null)
			{
				return 2;
			}
			return (int)ViewState["Columns"];
		}
		set
		{
			if (value > 0)
			{
				ViewState["Columns"] = value;
			}
		}
	}

	public int ColumnSpacing
	{
		get
		{
			if (ViewState["ColumnSpacing"] == null)
			{
				return 16;
			}
			return (int)ViewState["ColumnSpacing"];
		}
		set
		{
			if (value > 0)
			{
				ViewState["ColumnSpacing"] = value;
			}
		}
	}

	public string Location
	{
		get
		{
			if (ViewState["Location"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Location"] = value;
		}
	}

	public string GroupId
	{
		get
		{
			if (ViewState["GroupId"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["GroupId"] = value;
		}
	}

	public string FeatureScope
	{
		get
		{
			return ViewState["FeatureScope"] as string;
		}
		set
		{
			ViewState["FeatureScope"] = value;
		}
	}

	public string LinkSectionPath
	{
		get
		{
			if (ViewState["LinkSectionPath"] is string result)
			{
				return result;
			}
			return "~/" + SPUtility.ContextControlTemplatesFolder + "/";
		}
		set
		{
			ViewState["LinkSectionPath"] = value;
		}
	}

	public bool VerticallyAlignSections
	{
		get
		{
			if (ViewState["VerticallyAlignSections"] == null)
			{
				return false;
			}
			return (bool)ViewState["VerticallyAlignSections"];
		}
		set
		{
			ViewState["VerticallyAlignSections"] = value;
		}
	}

	public string LinkSectionControl
	{
		get
		{
			if (ViewState["LinkSectionControl"] is string result)
			{
				return result;
			}
			return "LinkSection.ascx";
		}
		set
		{
			ViewState["LinkSectionControl"] = value;
		}
	}

	public event EventHandler<AddLinkEventArgs> AddLink;

	public event EventHandler<AddGroupEventArgs> AddGroup;

	protected virtual void OnAddLink(AddLinkEventArgs e)
	{
		if (this.AddLink != null)
		{
			this.AddLink(this, e);
		}
	}

	protected virtual void OnAddGroup(AddGroupEventArgs e)
	{
		if (this.AddGroup != null)
		{
			this.AddGroup(this, e);
		}
	}

	private Control AddColumnCell(TableRow row, int columnIndex)
	{
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-linksection-columnBox";
		row.Cells.Add(tableCell);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("table");
		tableCell.Controls.Add(htmlGenericControl);
		htmlGenericControl.Attributes["class"] = "ms-linksection-column";
		if (columnIndex != Columns - 1)
		{
			row.Cells.Add(new TableCell());
		}
		return htmlGenericControl;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		IList<LinkSection> list = ReadLinkSections();
		TableRow tableRow = null;
		Columns = Math.Min(Columns, list.Count);
		if (!VerticallyAlignSections)
		{
			tableRow = new TableRow();
			Rows.Add(tableRow);
			for (int i = 0; i < Columns; i++)
			{
				AddColumnCell(tableRow, i);
			}
		}
		int num = 0;
		foreach (LinkSection item in list)
		{
			if (!item.Visible)
			{
				continue;
			}
			int num2 = num % Columns;
			Control control;
			if (!VerticallyAlignSections)
			{
				int index = num2 * 2;
				control = tableRow.Cells[index].Controls[0];
			}
			else
			{
				if (num2 == 0)
				{
					tableRow = new TableRow();
					Rows.Add(tableRow);
				}
				control = AddColumnCell(tableRow, num2);
			}
			control.Controls.Add(item);
			num++;
		}
		int columns = Math.Min(Columns, num);
		Columns = columns;
	}

	protected virtual IList<LinkSection> ReadLinkSections()
	{
		return GetAllGroups();
	}

	private IList<LinkSection> GetAllGroups()
	{
		List<LinkSection> list = new List<LinkSection>();
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPCustomActionGroupElement> list2 = availableProvider.QueryForCustomActionGroups(contextWeb, FeatureScope, Location);
		foreach (SPCustomActionGroupElement item in list2)
		{
			List<SPCustomActionElement> list3 = availableProvider.QueryForCustomActions(contextWeb, null, FeatureScope, Location, item.Id);
			LinkSection linkSection = (LinkSection)Page.LoadControl(LinkSectionPath + LinkSectionControl);
			bool flag = false;
			if (!string.IsNullOrEmpty(item.UrlAction))
			{
				flag = true;
				HyperLink hyperLink = ActionGroupToHyperlink(item);
				hyperLink.ToolTip = SPHttpUtility.NoEncode(item.Description);
				linkSection.Template_Title = new LinkSectionGenericTemplate(hyperLink);
				LinkSectionHyperlinkedImageTemplate linkSectionHyperlinkedImageTemplate = new LinkSectionHyperlinkedImageTemplate();
				linkSectionHyperlinkedImageTemplate.Image.ImageUrl = SPHttpUtility.UrlPathEncode(item.ImageUrl, allowHashParameter: false);
				string text = SPHttpUtility.NoEncode(item.Description);
				if (text == null)
				{
					text = string.Empty;
				}
				linkSectionHyperlinkedImageTemplate.Image.Attributes.Add("alt", text);
				linkSectionHyperlinkedImageTemplate.Link.NavigateUrl = SPHttpUtility.UrlPathEncode(item.UrlAction, allowHashParameter: false);
				linkSection.Template_Image = linkSectionHyperlinkedImageTemplate;
			}
			else
			{
				LinkSectionImageTemplate linkSectionImageTemplate = new LinkSectionImageTemplate();
				linkSectionImageTemplate.Image.ImageUrl = SPHttpUtility.UrlPathEncode(item.ImageUrl, allowHashParameter: false);
				linkSectionImageTemplate.Image.Attributes.Add("alt", string.Empty);
				linkSection.Template_Image = linkSectionImageTemplate;
			}
			linkSection.Title = SPHttpUtility.NoEncode(item.Title);
			linkSection.Description = SPHttpUtility.NoEncode(item.Description);
			linkSection.ID = SPHttpUtility.HtmlEncode(item.Id);
			foreach (SPCustomActionElement item2 in list3)
			{
				HyperLink hyperLink2 = FeatureLinkHelper.ActionToHyperLink(item2);
				if (DeltaPage.IsRenderingDelta(Page))
				{
					hyperLink2.Attributes["onclick"] = "return STSNavigate(this.href);";
				}
				OnAddLink(new AddLinkEventArgs(hyperLink2, item2));
				if (hyperLink2.Visible)
				{
					hyperLink2.TabIndex = TabIndex;
					linkSection.Links.Controls.Add(hyperLink2);
				}
			}
			linkSection.Visible = linkSection.Visible || linkSection.Links.Controls.Count > 0 || flag;
			OnAddGroup(new AddGroupEventArgs(linkSection, item));
			list.Add(linkSection);
		}
		return list;
	}

	internal static HyperLink ActionGroupToHyperlink(SPCustomActionGroupElement group)
	{
		HyperLink hyperLink = new HyperLink();
		string serverRelativeUrlAction = group.ServerRelativeUrlAction;
		hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(serverRelativeUrlAction, allowHashParameter: false);
		hyperLink.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(group.Title);
		hyperLink.ID = SPHttpUtility.HtmlEncode(group.Id);
		return hyperLink;
	}
}
