using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AddItemControl : UserControl, INamingContainer
{
	private ListBox itemListBox;

	public ListItemCollection Items => itemListBox.Items;

	public Unit ListWidth
	{
		get
		{
			return itemListBox.Width;
		}
		set
		{
			itemListBox.Width = value;
		}
	}

	public Unit ListHeight
	{
		get
		{
			return itemListBox.Height;
		}
		set
		{
			itemListBox.Height = value;
		}
	}

	public string SelectedValue
	{
		get
		{
			if (itemListBox != null)
			{
				return itemListBox.SelectedValue;
			}
			return string.Empty;
		}
		set
		{
			if (itemListBox != null)
			{
				itemListBox.SelectedIndex = itemListBox.Items.IndexOf(itemListBox.Items.FindByValue(value));
			}
		}
	}

	public event EventHandler ItemSelected;

	public event EventHandler DefaultItemAdded;

	protected void OnItemSelected(EventArgs e)
	{
		if (this.ItemSelected != null)
		{
			this.ItemSelected(this, e);
		}
		itemListBox.SelectedIndex = -1;
	}

	protected void OnDefaultItemAdded(EventArgs e)
	{
		if (this.DefaultItemAdded != null)
		{
			this.DefaultItemAdded(this, e);
		}
	}

	protected void Page_Init(object sender, EventArgs e)
	{
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (!Page.ClientScript.IsClientScriptIncludeRegistered("JS_AddItemControl"))
		{
			Page.ClientScript.RegisterClientScriptInclude("JS_AddItemControl", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/AddItemControl.js");
		}
		ImageButton imageButton = new ImageButton();
		imageButton.ImageUrl = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlButton_Normal.gif";
		imageButton.AlternateText = "Add";
		imageButton.Click += addButton_Click;
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(imageButton);
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlDropDownButton_Normal.gif";
		htmlImage.Alt = "*";
		htmlGenericControl.Controls.Add(htmlImage);
		itemListBox = new ListBox();
		itemListBox.EnableViewState = true;
		itemListBox.SelectionMode = ListSelectionMode.Single;
		itemListBox.AutoPostBack = true;
		itemListBox.SelectedIndexChanged += itemListBox_SelectedIndexChanged;
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		htmlGenericControl2.Style[HtmlTextWriterStyle.Display] = "none";
		htmlGenericControl2.Style[HtmlTextWriterStyle.Position] = "absolute";
		htmlGenericControl2.Controls.Add(itemListBox);
		Controls.Add(htmlGenericControl);
		Controls.Add(htmlGenericControl2);
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl();
		htmlGenericControl3.TagName = "script";
		htmlGenericControl3.InnerHtml = string.Format(CultureInfo.InvariantCulture, "var {0} = new JAddItemControl('{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}');", ClientID, htmlGenericControl2.ClientID, imageButton.ClientID, htmlImage.ClientID, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlButton_Normal.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlButton_Highlighted.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlButton_Pressed.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlDropDownButton_Normal.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlDropDownButton_Highlighted.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/Buttons/AddItemControlDropDownButton_Pressed.gif");
		htmlGenericControl3.Attributes["type"] = "text/javascript";
		Controls.Add(htmlGenericControl3);
		htmlImage.Attributes["onclick"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onButtonClicked", 0);
		imageButton.Attributes["onmouseover"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onButtonMouseEnter", 0);
		imageButton.Attributes["onmouseout"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onButtonMouseLeave", 0);
		imageButton.Attributes["onmousedown"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onButtonMouseDown", 0);
		imageButton.Attributes["onmouseup"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onButtonMouseEnter", 0);
		htmlImage.Attributes["onmouseover"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onDropDownButtonMouseEnter", 0);
		htmlImage.Attributes["onmouseout"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onDropDownButtonMouseLeave", 0);
		htmlImage.Attributes["onmousedown"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onDropDownButtonMouseDown", 0);
		htmlImage.Attributes["onmouseup"] = JavaScriptUtil.GetJScriptFunctionCallFormatString(ClientID + ".onDropDownButtonMouseEnter", 0);
	}

	private void addButton_Click(object sender, ImageClickEventArgs e)
	{
		OnDefaultItemAdded(new EventArgs());
	}

	private void itemListBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		OnItemSelected(new EventArgs());
	}
}
