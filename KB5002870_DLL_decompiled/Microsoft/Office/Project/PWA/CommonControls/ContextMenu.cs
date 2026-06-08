using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true, "Menus")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContextMenu : Control, ISerializable, IPostBackEventHandler, IPWAPartChild
{
	internal const string CONTEXT_MENU_CHECKED_GIF = "CM_Checked.gif";

	internal const string CONTEXT_MENU_UNCHECKED_GIF = "CM_UnChecked.gif";

	internal const string MENU_SEPARATOR = "-";

	private static readonly object _ServerClick = new object();

	private string _clientClick;

	private List<ContextMenuItem> _topMenus;

	private bool _persistedReadOnlyFlag;

	public List<ContextMenuItem> Menus => _topMenus;

	public string ClientClick
	{
		get
		{
			return _clientClick;
		}
		set
		{
			_clientClick = value;
		}
	}

	public PJContext PjContext { get; set; }

	public bool IsProjectServerInReadOnlyMode
	{
		get
		{
			if (PjContext == null)
			{
				return _persistedReadOnlyFlag;
			}
			return PjContext.IsReadOnly;
		}
	}

	public PWAPart PwaPart
	{
		set
		{
			SetPwaPartRecurse(_topMenus, value);
		}
	}

	public event CommandEventHandler ServerClick
	{
		add
		{
			base.Events.AddHandler(_ServerClick, value);
		}
		remove
		{
			base.Events.RemoveHandler(_ServerClick, value);
		}
	}

	public ContextMenu(string id = null, PJContext context = null)
	{
		ID = id;
		_clientClick = string.Empty;
		_topMenus = new List<ContextMenuItem>();
		PjContext = context;
	}

	protected ContextMenu(SerializationInfo info, StreamingContext context)
	{
		ID = info.GetString("ID");
		_clientClick = info.GetString("ClientClick");
		_persistedReadOnlyFlag = info.GetBoolean("PersistedReadOnlyFlag");
		_topMenus = (List<ContextMenuItem>)info.GetValue("Menus", typeof(List<ContextMenuItem>));
	}

	public ContextMenuItem AddItem(ContextMenuItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		item.ParentMenu = this;
		if (item.Enabled && item.ParentMenu.IsProjectServerInReadOnlyMode && !item.IsReadOnlySafe)
		{
			item.Enabled = false;
		}
		_topMenus.Add(item);
		return item;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		Page.ClientScript.RegisterStartupScript(Page.GetType(), "SET_CONTEXT_MENU_ITEM_ENABLED_STATE", "function SetContextMenuItemEnabledState(sElementID, bEnabled)\r\n                {\r\n                    var ctxtMnuItem = $get(sElementID);\r\n                    ULS.AssertJS(ULSCat.msoulscat_PS_ProjectWebAccess, ctxtMnuItem != null, \"Could not find the menu item\");\r\n\r\n                    //getAttribute returns a string, so we need to compare with \"true\" (\"false\" is not null, so it will evaluate as true):\r\n                    if (bEnabled && ctxtMnuItem.parentNode.getAttribute(\"IsProjectServerInReadOnlyMode\")==\"true\")\r\n                    {\r\n                        if (ctxtMnuItem.getAttribute(\"roSafeAction\") == \"false\")\r\n                        {\r\n                            bEnabled = false;\r\n                        }\r\n                    }\r\n\r\n                    ctxtMnuItem.disabled = !bEnabled;\r\n                }", addScriptTags: true);
		if (_topMenus == null || _topMenus.Count <= 0)
		{
			return;
		}
		writer.WriteLine(PJUtility.FormatString("<menu id=\"{0}\" style=\"display:none;\" IsProjectServerInReadOnlyMode=\"{1}\">", ID, IsProjectServerInReadOnlyMode ? "true" : "false"));
		foreach (ContextMenuItem topMenu in _topMenus)
		{
			topMenu.Render(this, writer);
		}
		writer.WriteLine("</menu>");
	}

	protected void OnClick(CommandEventArgs e)
	{
		((CommandEventHandler)base.Events[_ServerClick])?.Invoke(this, e);
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		OnClick(new CommandEventArgs(ID, eventArgument));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentException();
		}
		info.AddValue("ID", ID);
		info.AddValue("ClientClick", _clientClick);
		info.AddValue("Menus", _topMenus);
		info.AddValue("PersistedReadOnlyFlag", IsProjectServerInReadOnlyMode);
	}

	private void SetPwaPartRecurse(IEnumerable<ContextMenuItem> items, PWAPart pwaPart)
	{
		if (items == null)
		{
			return;
		}
		foreach (ContextMenuItem item in items)
		{
			item.PwaPart = pwaPart;
			SetPwaPartRecurse(item.Menus, pwaPart);
		}
	}
}
