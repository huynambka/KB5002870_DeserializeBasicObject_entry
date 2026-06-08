using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[DefaultProperty("ItemCollection")]
[ParseChildren(true, "ItemCollection")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SmtDropDownList : WebControl, IPostBackEventHandler
{
	public delegate void SelectedIndexChangedEventHandler(object sender, EventArgs e);

	private const string SmtDropDownListTemplateId = "SmtDropDownListTemplate";

	private const string TextKey = "SmtDropDownListText";

	private const string SelectedValueKey = "SmtDropDownListSelectedValue";

	private MenuFormat menuFormat = (MenuFormat)2;

	private ListItemCollection listitems;

	private Menu ecbmenu;

	private MenuTemplate ecbmenutemplate;

	private string hovercellactive;

	private string hovercellinactive;

	public static readonly object EventSelectedIndexChanged = new object();

	public string Text
	{
		get
		{
			if (ViewState["SmtDropDownListText"] == null)
			{
				return Resources.GetString("SmtPagerTitle");
			}
			return ViewState["SmtDropDownListText"] as string;
		}
		set
		{
			ViewState["SmtDropDownListText"] = value;
		}
	}

	public string SelectedValue
	{
		get
		{
			if (ViewState["SmtDropDownListSelectedValue"] == null)
			{
				return string.Empty;
			}
			return ViewState["SmtDropDownListSelectedValue"] as string;
		}
		set
		{
			ViewState["SmtDropDownListSelectedValue"] = value;
		}
	}

	public string HoverCellActiveCssClass
	{
		get
		{
			if (!string.IsNullOrEmpty(hovercellactive))
			{
				return hovercellactive;
			}
			return "ms-menubuttonactivehover";
		}
		set
		{
			hovercellactive = value;
		}
	}

	public string HoverCellInActiveCssClass
	{
		get
		{
			if (!string.IsNullOrEmpty(hovercellinactive))
			{
				return hovercellinactive;
			}
			return "ms-menubuttoninactivehover";
		}
		set
		{
			hovercellinactive = value;
		}
	}

	public MenuFormat MenuFormat
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return menuFormat;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			menuFormat = value;
		}
	}

	public virtual ListItemCollection ItemCollection
	{
		get
		{
			if (listitems == null)
			{
				listitems = new ListItemCollection();
			}
			return listitems;
		}
	}

	public event SelectedIndexChangedEventHandler SelectedIndexChanged
	{
		add
		{
			base.Events.AddHandler(EventSelectedIndexChanged, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventSelectedIndexChanged, value);
		}
	}

	public SmtDropDownList()
		: base(HtmlTextWriterTag.Span)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		base.Attributes.Add("ControlType", GetType().Name);
		base.Attributes.Add("title", Resources.GetString("SmtPagerTitle"));
	}

	protected virtual void OnSelectionChanged(EventArgs e)
	{
		((SelectedIndexChangedEventHandler)base.Events[EventSelectedIndexChanged])?.Invoke(this, e);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		SelectedValue = eventArgument;
		OnSelectionChanged(new EventArgs());
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		base.OnPreRender(e);
		int num = 0;
		bool flag = false;
		checked
		{
			if (!flag)
			{
				num = 0;
				foreach (ListItem item in ItemCollection)
				{
					if (item.Value.Equals(SelectedValue))
					{
						flag = true;
						item.Selected = true;
						Text = item.Text;
						MenuItemTemplate val = (MenuItemTemplate)((Control)(object)ecbmenutemplate).Controls[num];
						ecbmenu.CheckedMenuItemIds = ((Control)(object)val).ID;
						break;
					}
					num++;
				}
			}
			if (!flag)
			{
				num = 0;
				foreach (ListItem item2 in ItemCollection)
				{
					if (item2.Selected)
					{
						flag = true;
						ItemCollection[num].Selected = true;
						Text = ItemCollection[num].Text;
						SelectedValue = ItemCollection[num].Value;
						MenuItemTemplate val2 = (MenuItemTemplate)((Control)(object)ecbmenutemplate).Controls[num];
						ecbmenu.CheckedMenuItemIds = ((Control)(object)val2).ID;
						break;
					}
					num++;
				}
			}
			if (!flag)
			{
				ItemCollection[0].Selected = true;
				Text = ItemCollection[0].Text;
				SelectedValue = ItemCollection[0].Value;
				MenuItemTemplate val3 = (MenuItemTemplate)((Control)(object)ecbmenutemplate).Controls[0];
				ecbmenu.CheckedMenuItemIds = ((Control)(object)val3).ID;
			}
			ecbmenu.Text = Text;
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		base.CreateChildControls();
		ecbmenutemplate = new MenuTemplate();
		((Control)(object)ecbmenutemplate).ID = "SmtDropDownListTemplate";
		Controls.Add((Control)(object)ecbmenutemplate);
		ecbmenu = new Menu();
		ecbmenu.ClientIdOverride = ID;
		ecbmenu.Template = ecbmenutemplate;
		Controls.Add((Control)(object)ecbmenu);
		ecbmenu.HoverCellActiveCssClass = HoverCellActiveCssClass;
		ecbmenu.HoverCellInActiveCssClass = HoverCellInActiveCssClass;
		ecbmenu.MenuFormat = MenuFormat;
		((WebControl)(object)ecbmenu).ToolTip = Resources.GetString("SmtPagerTitle");
		((WebControl)(object)ecbmenu).AccessKey = Resources.GetString("SmtShowAccessKey");
		foreach (ListItem item in ItemCollection)
		{
			MenuItemTemplate val = new MenuItemTemplate(item.Text);
			((Control)(object)val).ID = "SmtDropDownListTemplate" + item.Text;
			val.ClientOnClickUsingPostBackEventFromControl((Control)this, item.Value);
			((Control)(object)ecbmenu.Template).Controls.Add((Control)(object)val);
			if (item.Selected && !Page.IsPostBack)
			{
				SelectedValue = item.Value;
			}
		}
		if (string.IsNullOrEmpty(SelectedValue))
		{
			SelectedValue = ItemCollection[0].Value;
		}
		ecbmenu.InitializeControlIds(Page.NamingContainer);
		base.ChildControlsCreated = true;
	}
}
