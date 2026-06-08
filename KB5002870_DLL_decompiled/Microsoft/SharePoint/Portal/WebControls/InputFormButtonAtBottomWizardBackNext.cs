using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormButtonAtBottomWizardBackNext : InputFormButtonAtBottom
{
	public string GroupSwitcher = string.Empty;

	public GroupSwitcherNavigationDirection Direction;

	public string FirstGroupText
	{
		get
		{
			object obj = ViewState["FirstGroupText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["FirstGroupText"] = value;
		}
	}

	public LocStringId FirstGroupTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["FirstGroupTextLocId"];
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
			ViewState["FirstGroupTextLocId"] = value;
			FirstGroupText = StringResourceManager.GetString(value);
		}
	}

	public int FirstGroupTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)FirstGroupTextLocId;
		}
		set
		{
			FirstGroupTextLocId = (LocStringId)value;
		}
	}

	public string MiddleGroupText
	{
		get
		{
			object obj = ViewState["MiddleGroupText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["MiddleGroupText"] = value;
		}
	}

	public LocStringId MiddleGroupTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["MiddleGroupTextLocId"];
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
			ViewState["MiddleGroupTextLocId"] = value;
			MiddleGroupText = StringResourceManager.GetString(value);
		}
	}

	public int MiddleGroupTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)MiddleGroupTextLocId;
		}
		set
		{
			MiddleGroupTextLocId = (LocStringId)value;
		}
	}

	public string LastGroupText
	{
		get
		{
			object obj = ViewState["LastGroupText"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["LastGroupText"] = value;
		}
	}

	public LocStringId LastGroupTextLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["LastGroupTextLocId"];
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
			ViewState["LastGroupTextLocId"] = value;
			LastGroupText = StringResourceManager.GetString(value);
		}
	}

	public int LastGroupTextLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)LastGroupTextLocId;
		}
		set
		{
			LastGroupTextLocId = (LocStringId)value;
		}
	}

	public event EventHandler Finish;

	protected virtual void OnFinish(EventArgs ea)
	{
		if (this.Finish != null)
		{
			this.Finish(this, ea);
		}
	}

	protected override void OnClick(EventArgs ea)
	{
		if (Page.IsValid || GroupSwitcherNavigationDirection.Next != Direction)
		{
			bool flag = false;
			if (GroupSwitcher != null && GroupSwitcher.Length > 0 && FindControl(GroupSwitcher) is InputFormSectionGroupSwitcher inputFormSectionGroupSwitcher)
			{
				flag = inputFormSectionGroupSwitcher.MoveSelection(Direction);
			}
			if (flag && Direction == GroupSwitcherNavigationDirection.Next)
			{
				OnFinish(EventArgs.Empty);
			}
		}
		base.OnClick(ea);
	}
}
