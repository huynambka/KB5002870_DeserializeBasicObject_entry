using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ToolBar : Control, IDesignTimeHtmlProvider
{
	public ToolBarOrientation Orientation
	{
		get
		{
			object obj = ViewState["Orientation"];
			if (obj == null)
			{
				return ToolBarOrientation.Horizontal;
			}
			return (ToolBarOrientation)obj;
		}
		set
		{
			ViewState["Orientation"] = value;
		}
	}

	public bool RenderIfEmpty
	{
		get
		{
			object obj = ViewState["RenderIfEmpty"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["RenderIfEmpty"] = value;
		}
	}

	public bool RenderMarginSpacing
	{
		get
		{
			object obj = ViewState["RenderMarginSpacing"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["RenderMarginSpacing"] = value;
		}
	}

	public string Title
	{
		get
		{
			object obj = ViewState["Title"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Title"] = value;
		}
	}

	public LocStringId TitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TitleLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TitleLocId"] = value;
			Title = StringResourceManager.GetString(value);
		}
	}

	public int TitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TitleLocId;
		}
		set
		{
			TitleLocId = (LocStringId)value;
		}
	}

	public string DetailLink
	{
		get
		{
			object obj = ViewState["DetailLink"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["DetailLink"] = value;
		}
	}

	public string Width
	{
		get
		{
			object obj = ViewState["Width"];
			if (obj == null)
			{
				return "100%";
			}
			return (string)obj;
		}
		set
		{
			ViewState["Width"] = value;
		}
	}

	public string CssClass { get; set; }

	public event ToolBarButtonClickEventHandler ToolBarButtonClick;

	protected virtual void OnToolBarButtonClick(ToolBarButtonClickEventArgs bcea)
	{
		if (this.ToolBarButtonClick != null)
		{
			this.ToolBarButtonClick(this, bcea);
		}
	}

	protected override bool OnBubbleEvent(object objSource, EventArgs ea)
	{
		bool result = false;
		if (ea is ToolBarButtonClickEventArgs bcea)
		{
			OnToolBarButtonClick(bcea);
			result = true;
		}
		return result;
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	protected override void Render(HtmlTextWriter output)
	{
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected O, but got Unknown
		if (!RenderIfEmpty && !DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			bool flag = false;
			ToolBarSeparator toolBarSeparator = null;
			ToolBarSeparator toolBarSeparator2 = null;
			ToolBarButton toolBarButton = null;
			foreach (Control control3 in Controls)
			{
				if (!control3.Visible)
				{
					continue;
				}
				if (control3 is ToolBarButton)
				{
					flag = true;
					toolBarSeparator = null;
				}
				else if (control3 is ToolBarSeparator toolBarSeparator3)
				{
					if (!flag)
					{
						toolBarSeparator3.Visible = false;
					}
					else if (toolBarSeparator != null)
					{
						toolBarSeparator3.Visible = false;
					}
					else
					{
						toolBarSeparator = toolBarSeparator3;
					}
				}
			}
			if (toolBarSeparator != null)
			{
				toolBarSeparator.Visible = false;
			}
			if (!flag)
			{
				Visible = false;
				return;
			}
		}
		if (Orientation == ToolBarOrientation.Horizontal)
		{
			output.Write("<table ");
			HttpEncodingUtility.HtmlAttributeEncode("id", ClientID, output);
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetTableClassName(Orientation), output);
			if (Width != null && Width.Length > 0 && string.IsNullOrEmpty(CssClass))
			{
				HttpEncodingUtility.HtmlAttributeEncode("width", Width, output);
			}
			if (RenderMarginSpacing)
			{
				output.Write(" style=\"padding-left: 3px; padding-right: 5px;\"");
			}
			if (!string.IsNullOrEmpty(CssClass))
			{
				output.Write(" align=\"right\"");
			}
			output.Write(" cellspacing=0 cellpadding=2><tr>");
		}
		else
		{
			output.Write("<table ");
			HttpEncodingUtility.HtmlAttributeEncode("id", ClientID, output);
			HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetTableClassName(Orientation), output);
			if (Width != null && Width.Length > 0)
			{
				HttpEncodingUtility.HtmlAttributeEncode("width", Width, output);
			}
			output.Write(" cellspacing=0 cellpadding=0>");
			if (Title != null && Title.Length > 0)
			{
				ToolBarHelper.RenderHorizontalLineControl(output, Title, DetailLink, ToolBarHelper.GetTitleCellClassName(Orientation), ClientID + "t");
			}
		}
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			if (Controls != null && Controls.Count > 0)
			{
				int num = 0;
				foreach (Control control4 in Controls)
				{
					num = checked(num + 1);
					ToolBarButton toolBarButton3 = (ToolBarButton)control4;
					if (toolBarButton3 != null && (toolBarButton3.Text == null || toolBarButton3.Text.Length <= 0) && (toolBarButton3.Html == null || toolBarButton3.Html.Length <= 0))
					{
						if (Orientation == ToolBarOrientation.Horizontal)
						{
							toolBarButton3.Text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5793), new object[1] { num.ToString(CultureInfo.CurrentCulture) });
						}
						else
						{
							toolBarButton3.Text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)5794), new object[1] { num.ToString(CultureInfo.CurrentCulture) });
						}
					}
					IDesignTimeHtmlProvider val = (IDesignTimeHtmlProvider)control4;
					if (val != null)
					{
						output.Write(val.GetDesignTimeHtml());
					}
					else if (Orientation == ToolBarOrientation.Horizontal)
					{
						string format = StringResourceManager.GetString((LocStringId)5793);
						RenderDesignTimeToolBarButton(output, string.Format(CultureInfo.CurrentCulture, format, new object[1] { num }), "upload.gif", ResourceFileContext.SharedImage);
					}
					else
					{
						string format2 = StringResourceManager.GetString((LocStringId)5794);
						RenderDesignTimeToolBarButton(output, string.Format(CultureInfo.CurrentCulture, format2, new object[1] { num }), "rtbullet.gif", ResourceFileContext.SharedImage);
					}
				}
			}
			else if (Orientation == ToolBarOrientation.Horizontal)
			{
				string format3 = StringResourceManager.GetString((LocStringId)5793);
				RenderDesignTimeToolBarButton(output, string.Format(CultureInfo.CurrentCulture, format3, new object[1] { 1 }), "upload.gif", ResourceFileContext.SharedImage);
				RenderDesignTimeToolBarButton(output, string.Format(CultureInfo.CurrentCulture, format3, new object[1] { 2 }), "edititem.gif", ResourceFileContext.SharedImage);
			}
			else
			{
				string format4 = StringResourceManager.GetString((LocStringId)5794);
				RenderDesignTimeToolBarButton(output, string.Format(CultureInfo.CurrentCulture, format4, new object[1] { 1 }), "rtbullet.gif", ResourceFileContext.SharedImage);
				RenderDesignTimeToolBarButton(output, string.Format(CultureInfo.CurrentCulture, format4, new object[1] { 2 }), "rtbullet.gif", ResourceFileContext.SharedImage);
			}
		}
		else
		{
			base.Render(output);
		}
		if (Orientation == ToolBarOrientation.Horizontal)
		{
			if (!string.IsNullOrEmpty(CssClass))
			{
				output.Write("</tr>");
			}
			else
			{
				output.Write("<td width=\"100%\"></td></tr>");
			}
		}
		output.Write("</table>");
	}

	private void RenderDesignTimeToolBarButton(HtmlTextWriter output, string strLabel, string strImageFileName, ResourceFileContext rfcImage)
	{
		ToolBarButton toolBarButton = new ToolBarButton();
		toolBarButton.Text = strLabel;
		try
		{
			toolBarButton.ImageUrlFileName = strImageFileName;
			toolBarButton.ImageUrlFileContext = rfcImage;
		}
		catch
		{
			if (rfcImage == ResourceFileContext.SharedImage)
			{
				toolBarButton.ImageUrl = "/_layouts/images/" + strImageFileName;
			}
			else
			{
				toolBarButton.ImageUrl = null;
			}
		}
		IDesignTimeHtmlProvider val = (IDesignTimeHtmlProvider)(object)toolBarButton;
		Controls.Add(toolBarButton);
		output.Write(val.GetDesignTimeHtml());
		Controls.Remove(toolBarButton);
	}

	public bool IsItemVisibleInCurrentEditMode(ToolBarItemEditModeVisibility emvItem)
	{
		PageInfo pageInfo = PageInfo.GetPageInfo();
		if (emvItem != ToolBarItemEditModeVisibility.Both && ((pageInfo.IsInEditMode && emvItem == ToolBarItemEditModeVisibility.NormalOnly) || (!pageInfo.IsInEditMode && emvItem == ToolBarItemEditModeVisibility.EditOnly)))
		{
			return false;
		}
		return true;
	}
}
