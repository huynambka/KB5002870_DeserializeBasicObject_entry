using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true, "Items")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Toolbar : Table, IPWAPartChild
{
	protected TableRow row;

	protected List<ToolbarObject> _items;

	private PJContext _pjContext;

	public List<ToolbarObject> Items => _items;

	public virtual PJContext PjContext
	{
		get
		{
			bool found = false;
			if (_pjContext == null || _pjContext.IsDisposed)
			{
				PJContext pJContextForWebControl = WebControlPJContextHelper.GetPJContextForWebControl(this, out found);
				if (!found)
				{
					return pJContextForWebControl;
				}
				_pjContext = pJContextForWebControl;
			}
			return _pjContext;
		}
		set
		{
			_pjContext = value;
		}
	}

	public bool IsServerInstanceReadOnly
	{
		get
		{
			if (PjContext != null)
			{
				return PjContext.IsReadOnly;
			}
			return false;
		}
	}

	public PWAPart PwaPart
	{
		set
		{
			foreach (ToolbarObject item in _items)
			{
				if (item is IPWAPartChild)
				{
					((IPWAPartChild)item).PwaPart = value;
				}
			}
		}
	}

	public Toolbar(string sID = null)
	{
		ID = sID;
		_items = new List<ToolbarObject>();
	}

	protected override void OnInit(EventArgs e)
	{
		base.Attributes.Add("JSControllerClassName", ID);
		CssClass = "pwa-toolbar";
		CellSpacing = 0;
		CellPadding = 0;
		base.Style.Add("border-collapse", "collapse");
		row = new TableRow();
		Rows.Add(row);
	}

	public void Add(ToolbarObject objItem)
	{
		if (objItem.Toolbar != null && objItem.Toolbar != this)
		{
			throw new InvalidOperationException("The specified control was already added to a different toolbar");
		}
		objItem.Toolbar = this;
		if (objItem.Enabled && objItem.Toolbar.IsServerInstanceReadOnly && !objItem.IsReadOnlySafe)
		{
			objItem.Enabled = false;
		}
		_items.Add(objItem);
	}

	public string GetButtonID(int index)
	{
		if (row.Cells.Count > index * 2)
		{
			return ((ToolbarObject)row.Cells[index * 2]).ControlID;
		}
		return null;
	}

	public string GetButtonID(string id)
	{
		foreach (TableCell cell in row.Cells)
		{
			if (cell.ID == id && cell is ToolbarObject)
			{
				return ((ToolbarObject)cell).ControlID;
			}
		}
		return null;
	}

	public ToolbarObject FindButton(string id)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			if (_items[i].ID == id)
			{
				return _items[i];
			}
		}
		return null;
	}

	protected virtual TableCell CreateEmptyCell()
	{
		TableCell tableCell = new TableCell();
		tableCell.Text = "";
		tableCell.CssClass = "";
		tableCell.Style.Add("padding-" + PjContext.LanguageDirection.left, "2px");
		tableCell.Style.Add("padding-" + PjContext.LanguageDirection.right, "2px");
		return tableCell;
	}

	protected virtual TableCell CreatePaddingCell()
	{
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "pwa-toolbar";
		tableCell.Attributes.Add("nowrap", "true");
		tableCell.Width = new Unit("100%", CultureInfo.InvariantCulture);
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Height = 1;
		htmlImage.Width = 1;
		htmlImage.Src = PJUtility.WSSImagePath("blank.gif");
		htmlImage.Attributes.Add("alt", string.Empty);
		tableCell.Controls.Add(htmlImage);
		return tableCell;
	}

	protected override void OnLoad(EventArgs e)
	{
		List<int> list = new List<int>();
		if (_items.Count > 0)
		{
			for (int i = 0; i < _items.Count; i++)
			{
				row.Cells.Add(_items[i]);
				if (Page is IPJWebPage)
				{
					((IPJWebPage)Page).AddClientIDReference(_items[i].UIControl);
				}
			}
		}
		row.Cells.Add(CreatePaddingCell());
		foreach (int item in list)
		{
			row.Cells.Add(_items[item]);
			row.Cells.Add(CreateEmptyCell());
			if (Page is IPJWebPage)
			{
				((IPJWebPage)Page).AddClientIDReference(_items[item].UIControl);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("shell.js"), false);
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("Toolbar.js"), false);
		if (_items.Count == 0)
		{
			base.Style.Add("display", "none");
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID, PJUtility.FormatString("var {0} = new Toolbar('{1}', {2});", ID, ClientID, IsServerInstanceReadOnly ? "true" : "false"), addScriptTags: true);
		base.Render(writer);
	}
}
