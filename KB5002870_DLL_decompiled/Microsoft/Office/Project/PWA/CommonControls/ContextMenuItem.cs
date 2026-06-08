using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true, "Menus")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContextMenuItem : ISerializable, ICommandObject, IPWAPartChild
{
	private string _id;

	private string _text;

	private string _iconsrc;

	private string _commandId;

	private string _clientclickfunction;

	private bool _disabled;

	private bool _newwindow;

	private List<ContextMenuItem> _subMenus;

	private PWAPart _pwaPart;

	public string ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
		}
	}

	public string IconSrc
	{
		get
		{
			return _iconsrc;
		}
		set
		{
			_iconsrc = value;
		}
	}

	public string ClientClickFunction
	{
		get
		{
			return _clientclickfunction;
		}
		set
		{
			_clientclickfunction = value;
		}
	}

	public bool Disabled
	{
		get
		{
			return _disabled;
		}
		set
		{
			_disabled = value;
		}
	}

	public bool NewWindow
	{
		get
		{
			return _newwindow;
		}
		set
		{
			_newwindow = value;
		}
	}

	public List<ContextMenuItem> Menus => _subMenus;

	public bool IsReadOnlySafe { get; private set; }

	public ContextMenu ParentMenu { get; set; }

	public PWAPart PwaPart
	{
		get
		{
			return _pwaPart;
		}
		set
		{
			_pwaPart = value;
			if (_commandId != null)
			{
				_pwaPart.CommandHandlers[_commandId].AppendItem(this);
			}
		}
	}

	public string ClientWrapperClass => "PJ.Utility.ContextMenuItemCommandInterface";

	public string CommandId
	{
		get
		{
			return _commandId;
		}
		set
		{
			if (PwaPart != null)
			{
				if (_commandId != null)
				{
					PwaPart.CommandHandlers[_commandId].RemoveItem(this);
				}
				PwaPart.CommandHandlers[value].AppendItem(this);
			}
			_commandId = value;
		}
	}

	public string ClientId => _id;

	public string ExecuteCommand
	{
		get
		{
			return _clientclickfunction;
		}
		set
		{
			_clientclickfunction = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return !_disabled;
		}
		set
		{
			_disabled = !value;
		}
	}

	public ContextMenuItem(string id = null, string text = "", string iconsrc = null, string clientClickFunction = null, bool disabled = false, bool isReadOnlySafe = false)
	{
		_id = id;
		_text = text;
		_iconsrc = iconsrc;
		_clientclickfunction = clientClickFunction;
		_disabled = disabled;
		_subMenus = new List<ContextMenuItem>();
		IsReadOnlySafe = isReadOnlySafe;
	}

	protected ContextMenuItem(SerializationInfo info, StreamingContext context)
	{
		_id = info.GetString("ID");
		_text = info.GetString("Text");
		_iconsrc = info.GetString("IconSrc");
		_clientclickfunction = info.GetString("ClientClickFunction");
		_disabled = info.GetBoolean("Disabled");
		_newwindow = info.GetBoolean("NewWindow");
		IsReadOnlySafe = info.GetBoolean("IsReadOnlySafe");
		_subMenus = (List<ContextMenuItem>)info.GetValue("Menus", typeof(List<ContextMenuItem>));
	}

	public ContextMenuItem AddItem(ContextMenuItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		item.ParentMenu = ParentMenu;
		if (item.Enabled && item.ParentMenu.IsProjectServerInReadOnlyMode && !item.IsReadOnlySafe)
		{
			item.Enabled = false;
		}
		_subMenus.Add(item);
		return item;
	}

	public void Render(ContextMenu menu, HtmlTextWriter writer)
	{
		if (writer == null || menu == null || menu.Page == null || menu.Page.ClientScript == null)
		{
			throw new ArgumentNullException();
		}
		if (_text == "-")
		{
			writer.WriteLine("<ie:menuitem type=\"separator\"></ie:menuitem>");
			return;
		}
		string text = ((_newwindow && menu != null && menu.NamingContainer != null) ? PJUtility.FormatString("PJ_PostbackInNewWindow('{0}', '{1}');", menu.NamingContainer.UniqueID + '$' + menu.ID, _id) : ((_clientclickfunction == null) ? menu.Page.ClientScript.GetPostBackEventReference(menu, _id) : _clientclickfunction));
		bool flag = ParentMenu != null && ParentMenu.IsProjectServerInReadOnlyMode && !IsReadOnlySafe;
		if (_subMenus == null || _subMenus.Count == 0)
		{
			writer.Write(PJUtility.FormatString("<ie:menuitem id=\"{0}\" {1} onMenuClick=\"{2}\" type=\"option\" roSafeAction=\"{5}\" {4}>{3}</ie:menuitem>", _id, (_iconsrc != null) ? PJUtility.FormatString("iconSrc={0}", PJUtility.Quoted(IconSrc)) : string.Empty, text, _text, (_disabled || flag) ? "disabled=\"true\"" : "", IsReadOnlySafe ? "true" : "false"));
			return;
		}
		writer.WriteLine(PJUtility.FormatString("<ie:menuitem id=\"{0}\" type=\"submenu\" roSafeAction=\"{1}\">", _id, IsReadOnlySafe ? "true" : "false"));
		writer.WriteLine(PJUtility.FormatString("<ie:menuitem {0} type=\"label\">{1}</ie:menuitem>", (_iconsrc != null) ? PJUtility.FormatString("iconSrc={0}", PJUtility.Quoted(_iconsrc)) : string.Empty, _text));
		foreach (ContextMenuItem subMenu in _subMenus)
		{
			subMenu.Render(menu, writer);
		}
		writer.WriteLine("</ie:menuitem>");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentException();
		}
		info.AddValue("ID", _id);
		info.AddValue("Text", _text);
		info.AddValue("IconSrc", _iconsrc);
		info.AddValue("ClientClickFunction", _clientclickfunction);
		info.AddValue("Disabled", _disabled);
		info.AddValue("NewWindow", _newwindow);
		info.AddValue("Menus", _subMenus);
		info.AddValue("IsReadOnlySafe", IsReadOnlySafe);
	}
}
