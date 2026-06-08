using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DVDropDownList : DropDownList, IDesignerEventAccessor
{
	private string _selectedValue;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	public override string SelectedValue
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (_selectedValue != null && SelectedIndex == -1)
			{
				return _selectedValue;
			}
			return base.SelectedValue;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			if (value == null)
			{
				ClearSelection();
				_selectedValue = null;
				return;
			}
			if (Items.Count == 0 || Items.FindByValue(value) != null)
			{
				base.SelectedValue = value;
			}
			_selectedValue = value;
		}
	}

	public override int SelectedIndex
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			for (int i = 0; i < Items.Count; i++)
			{
				if (Items[i].Selected)
				{
					return i;
				}
			}
			return -1;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.SelectedIndex = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void PerformDataBinding(IEnumerable dataSource)
	{
		try
		{
			base.PerformDataBinding(dataSource);
		}
		catch (ArgumentOutOfRangeException)
		{
			if (_selectedValue != null)
			{
				Items.Insert(0, new ListItem(_selectedValue));
				SelectedIndex = 0;
				_selectedValue = null;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (_selectedValue != null)
		{
			if (Items.FindByValue(_selectedValue) == null)
			{
				Items.Insert(0, new ListItem(_selectedValue));
				SelectedIndex++;
			}
			else if (SelectedIndex == -1)
			{
				base.SelectedValue = _selectedValue;
			}
		}
		else if (SelectedIndex == -1)
		{
			SelectedIndex = 0;
		}
	}

	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		OnLoad(e);
	}

	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		OnPreRender(e);
	}
}
