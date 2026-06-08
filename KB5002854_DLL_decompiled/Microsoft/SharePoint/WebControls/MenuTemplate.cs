using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MenuTemplate : Control, IPreRenderOverride
{
	private bool largeiconmode;

	private bool m_hideIcons;

	private bool compactMode;

	[Category("Appearance")]
	private bool m_enableSorting = true;

	private string m_idPrefix;

	private bool m_useShortId;

	private bool m_renderChildrenOnly;

	private bool m_needSort;

	[Category("Appearance")]
	[DefaultValue("")]
	public bool LargeIconMode
	{
		get
		{
			return largeiconmode;
		}
		set
		{
			largeiconmode = value;
		}
	}

	public bool HideIcons
	{
		get
		{
			return m_hideIcons;
		}
		set
		{
			m_hideIcons = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("")]
	public bool CompactMode
	{
		get
		{
			return compactMode;
		}
		set
		{
			compactMode = value;
		}
	}

	public bool EnableSorting
	{
		get
		{
			return m_enableSorting;
		}
		set
		{
			m_enableSorting = value;
		}
	}

	public bool UseShortId
	{
		get
		{
			return m_useShortId;
		}
		set
		{
			m_useShortId = value;
		}
	}

	public override string ClientID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (UseShortId)
			{
				if (m_idPrefix == null)
				{
					m_idPrefix = SPUtility.GetNewIdPrefix(Context);
				}
				return SPUtility.GetShortId(m_idPrefix, this);
			}
			return base.ClientID;
		}
	}

	[Category("Appearance")]
	public bool RenderChildrenOnly
	{
		get
		{
			return m_renderChildrenOnly;
		}
		set
		{
			m_renderChildrenOnly = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (!RenderChildrenOnly)
		{
			output.Write("<span style=\"display:none\"><menu type='ServerMenu' id=\"");
			output.Write(HttpUtility.HtmlEncode(ClientID));
			output.Write("\"");
			if (LargeIconMode)
			{
				output.Write(" largeiconmode=\"true\"");
			}
			if (HideIcons)
			{
				output.Write(" hideicons=\"true\"");
			}
			if (CompactMode)
			{
				output.Write(" compactmode=\"true\"");
			}
			output.Write(">");
		}
		if (EnableSorting)
		{
			List<long> list = new List<long>();
			List<Control> list2 = new List<Control>();
			AddMenuItemsToList(Controls, list, list2);
			if (m_needSort)
			{
				long[] keys = list.ToArray();
				Control[] array = list2.ToArray();
				SPUtility.StableSort(keys, array, Comparer<long>.Default);
				Control[] array2 = array;
				foreach (Control control in array2)
				{
					if (control.Visible)
					{
						control.RenderControl(output);
					}
				}
			}
			else
			{
				RenderChildren(output);
			}
		}
		else
		{
			RenderChildren(output);
		}
		if (!RenderChildrenOnly)
		{
			output.Write("</menu></span>");
		}
	}

	private void AddMenuItemsToList(ControlCollection controls, List<long> menuItemSeqs, List<Control> menuItems)
	{
		foreach (Control control in controls)
		{
			if (!control.Visible)
			{
				continue;
			}
			if (control is MenuItemTemplate || control is MenuSeparatorTemplate || control is SubMenuTemplate)
			{
				int menuGroupId;
				int sequence;
				if (control is MenuItemTemplate)
				{
					menuGroupId = ((MenuItemTemplate)control).MenuGroupId;
					sequence = ((MenuItemTemplate)control).Sequence;
				}
				else if (control is MenuSeparatorTemplate)
				{
					menuGroupId = ((MenuSeparatorTemplate)control).MenuGroupId;
					sequence = ((MenuSeparatorTemplate)control).Sequence;
				}
				else
				{
					menuGroupId = ((SubMenuTemplate)control).MenuGroupId;
					sequence = ((SubMenuTemplate)control).Sequence;
				}
				if (menuGroupId != int.MaxValue || sequence != int.MaxValue)
				{
					m_needSort = true;
				}
				menuItemSeqs.Add((long)menuGroupId * 2147483647L + sequence);
				menuItems.Add(control);
			}
			else
			{
				AddMenuItemsToList(control.Controls, menuItemSeqs, menuItems);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void OnPreRenderOverride(EventArgs arguments)
	{
		OnPreRender(arguments);
	}
}
