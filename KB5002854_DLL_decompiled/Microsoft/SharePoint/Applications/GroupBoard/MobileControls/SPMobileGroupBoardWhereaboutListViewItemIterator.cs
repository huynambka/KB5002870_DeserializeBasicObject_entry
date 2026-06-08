using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardWhereaboutListViewItemIterator : SPMobileListItemIterator
{
	private int m_TargetGroupId = -1;

	private ArrayList m_SelectedMemberIds;

	private SPMobileWhereaboutSharedComponent m_sharedWhereaboutComponent;

	public override string DefaultTemplateName => "GroupBoardMobileWhereaboutDailyViewItemIterator";

	internal override SPQuery ListItemQuery
	{
		get
		{
			string text = "Whereabout";
			SPQuery listItemQuery = base.ListItemQuery;
			listItemQuery.ViewFields = listItemQuery.ViewFields + "<FieldRef Name=\"" + text + "\"/>";
			return listItemQuery;
		}
	}

	internal int TargetGroupId
	{
		get
		{
			if (m_TargetGroupId == -1)
			{
				m_TargetGroupId = GroupBoardMobileUtility.GetCurrentGroupId(SharedWhereaboutsWebPart);
			}
			return m_TargetGroupId;
		}
	}

	internal ArrayList SelectedMemberIds
	{
		get
		{
			if (m_SelectedMemberIds == null)
			{
				m_SelectedMemberIds = new ArrayList();
				GbwPickerEntity gbwPickerEntity = new GbwPickerEntity(Web, TargetGroupId);
				if (gbwPickerEntity.Type == GbwPickerEntityTypes.Organization)
				{
					throw new SPException("This method should not be called during migration phase.");
				}
				if (gbwPickerEntity.Type == GbwPickerEntityTypes.SPUser)
				{
					m_SelectedMemberIds.Add(gbwPickerEntity.Id);
				}
			}
			return m_SelectedMemberIds;
		}
	}

	private SPMobileWhereaboutSharedComponent SharedWhereaboutComponent
	{
		get
		{
			if (m_sharedWhereaboutComponent == null)
			{
				Control control = SPMobileUtility.FindControl("__Whereabout_SharedComponent", base.Form);
				m_sharedWhereaboutComponent = control as SPMobileWhereaboutSharedComponent;
			}
			return m_sharedWhereaboutComponent;
		}
	}

	private SPListItem LoginUserItem => SharedWhereaboutComponent.LoginUserItem;

	private WhereaboutsWebPart SharedWhereaboutsWebPart => SharedWhereaboutComponent.TopPageWhereaboutsWebPart;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (TargetGroupId == -2)
		{
			CreateAllUserItems();
		}
		else
		{
			CreateSelectedGroupItems();
		}
	}

	private void CreateAllUserItems()
	{
		Controls.Clear();
		bool flag = false;
		foreach (SPListItem item in QueryListItems())
		{
			if (AllowView(item) && !GroupBoardMobileUtility.IsCurrentUserItem(item))
			{
				if (flag)
				{
					InsertSeparatorControl(Controls.Count);
				}
				else
				{
					flag = true;
				}
				InsertListItemControl(Controls.Count, item);
			}
		}
		if (LoginUserItem != null)
		{
			if (Controls.Count > 0)
			{
				InsertSeparatorControl(0);
			}
			InsertListItemControl(0, LoginUserItem);
		}
	}

	private void CreateSelectedGroupItems()
	{
		if (SelectedMemberIds == null || SelectedMemberIds.Count == 0)
		{
			return;
		}
		Controls.Clear();
		bool flag = false;
		foreach (int selectedMemberId in SelectedMemberIds)
		{
			foreach (SPListItem item in QueryListItems())
			{
				if (item == null)
				{
					continue;
				}
				object obj = item["Name"];
				if (obj == null)
				{
					continue;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string source = Convert.ToString(obj, invariantCulture);
				if (selectedMemberId == GroupBoardMobileUtility.ExtractUserIdAsInt(source) && AllowView(item) && !GroupBoardMobileUtility.IsCurrentUserItem(item))
				{
					if (flag)
					{
						InsertSeparatorControl(Controls.Count);
					}
					else
					{
						flag = true;
					}
					InsertListItemControl(Controls.Count, item);
				}
			}
		}
		if (LoginUserItem != null)
		{
			if (Controls.Count > 0)
			{
				InsertSeparatorControl(0);
			}
			InsertListItemControl(0, LoginUserItem);
		}
	}

	private void InsertListItemControl(int index, SPListItem item)
	{
		TemplateName = DefaultTemplateName;
		SPMobileComponent sPMobileComponent = new SPMobileComponent();
		sPMobileComponent.Item = item;
		Template.InstantiateIn(sPMobileComponent);
		Controls.AddAt(index, sPMobileComponent);
	}

	private void InsertSeparatorControl(int index)
	{
		if (!string.IsNullOrEmpty(ListItemSeparatorTemplateName))
		{
			TemplateName = ListItemSeparatorTemplateName;
			if (Template != null)
			{
				SPMobileControlContainer sPMobileControlContainer = new SPMobileControlContainer();
				Template.InstantiateIn(sPMobileControlContainer);
				Controls.AddAt(index, sPMobileControlContainer);
			}
		}
	}

	protected override bool AllowView(SPListItem item)
	{
		if (base.AllowView(item))
		{
			string fieldName = "Name";
			if (SPMobileUtility.IsValidField(item, fieldName))
			{
				if (TargetGroupId == -2)
				{
					return true;
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string source = Convert.ToString(item[fieldName], invariantCulture);
				int num = GroupBoardMobileUtility.ExtractUserIdAsInt(source);
				return SelectedMemberIds.Contains(num);
			}
		}
		return false;
	}
}
