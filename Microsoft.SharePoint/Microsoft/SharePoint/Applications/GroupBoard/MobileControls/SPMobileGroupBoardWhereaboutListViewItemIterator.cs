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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003509 RID: 13577
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListViewItemIterator : SPMobileListItemIterator
	{
		// Token: 0x1700A2CF RID: 41679
		// (get) Token: 0x0601F9FC RID: 129532 RVA: 0x00AF89F3 File Offset: 0x00AF6BF3
		public override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardMobileWhereaboutDailyViewItemIterator";
			}
		}

		// Token: 0x0601F9FD RID: 129533 RVA: 0x00AF89FA File Offset: 0x00AF6BFA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.TargetGroupId == -2)
			{
				this.CreateAllUserItems();
				return;
			}
			this.CreateSelectedGroupItems();
		}

		// Token: 0x0601F9FE RID: 129534 RVA: 0x00AF8A14 File Offset: 0x00AF6C14
		private void CreateAllUserItems()
		{
			this.Controls.Clear();
			bool flag = false;
			foreach (object obj in this.QueryListItems())
			{
				SPListItem splistItem = (SPListItem)obj;
				if (this.AllowView(splistItem) && !GroupBoardMobileUtility.IsCurrentUserItem(splistItem))
				{
					if (flag)
					{
						this.InsertSeparatorControl(this.Controls.Count);
					}
					else
					{
						flag = true;
					}
					this.InsertListItemControl(this.Controls.Count, splistItem);
				}
			}
			if (this.LoginUserItem != null)
			{
				if (this.Controls.Count > 0)
				{
					this.InsertSeparatorControl(0);
				}
				this.InsertListItemControl(0, this.LoginUserItem);
			}
		}

		// Token: 0x0601F9FF RID: 129535 RVA: 0x00AF8AD8 File Offset: 0x00AF6CD8
		private void CreateSelectedGroupItems()
		{
			if (this.SelectedMemberIds == null || this.SelectedMemberIds.Count == 0)
			{
				return;
			}
			this.Controls.Clear();
			bool flag = false;
			foreach (object obj in this.SelectedMemberIds)
			{
				int num = (int)obj;
				foreach (object obj2 in this.QueryListItems())
				{
					SPListItem splistItem = (SPListItem)obj2;
					if (splistItem != null)
					{
						object obj3 = splistItem["Name"];
						if (obj3 != null)
						{
							CultureInfo invariantCulture = CultureInfo.InvariantCulture;
							string text = Convert.ToString(obj3, invariantCulture);
							if (num == GroupBoardMobileUtility.ExtractUserIdAsInt(text) && this.AllowView(splistItem) && !GroupBoardMobileUtility.IsCurrentUserItem(splistItem))
							{
								if (flag)
								{
									this.InsertSeparatorControl(this.Controls.Count);
								}
								else
								{
									flag = true;
								}
								this.InsertListItemControl(this.Controls.Count, splistItem);
							}
						}
					}
				}
			}
			if (this.LoginUserItem != null)
			{
				if (this.Controls.Count > 0)
				{
					this.InsertSeparatorControl(0);
				}
				this.InsertListItemControl(0, this.LoginUserItem);
			}
		}

		// Token: 0x0601FA00 RID: 129536 RVA: 0x00AF8C34 File Offset: 0x00AF6E34
		private void InsertListItemControl(int index, SPListItem item)
		{
			this.TemplateName = this.DefaultTemplateName;
			SPMobileComponent spmobileComponent = new SPMobileComponent();
			spmobileComponent.Item = item;
			this.Template.InstantiateIn(spmobileComponent);
			this.Controls.AddAt(index, spmobileComponent);
		}

		// Token: 0x0601FA01 RID: 129537 RVA: 0x00AF8C74 File Offset: 0x00AF6E74
		private void InsertSeparatorControl(int index)
		{
			bool flag = !string.IsNullOrEmpty(this.ListItemSeparatorTemplateName);
			if (flag)
			{
				this.TemplateName = this.ListItemSeparatorTemplateName;
				if (this.Template != null)
				{
					SPMobileControlContainer spmobileControlContainer = new SPMobileControlContainer();
					this.Template.InstantiateIn(spmobileControlContainer);
					this.Controls.AddAt(index, spmobileControlContainer);
				}
			}
		}

		// Token: 0x1700A2D0 RID: 41680
		// (get) Token: 0x0601FA02 RID: 129538 RVA: 0x00AF8CC8 File Offset: 0x00AF6EC8
		internal override SPQuery ListItemQuery
		{
			get
			{
				string text = "Whereabout";
				SPQuery listItemQuery = base.ListItemQuery;
				SPQuery spquery = listItemQuery;
				spquery.ViewFields = spquery.ViewFields + "<FieldRef Name=\"" + text + "\"/>";
				return listItemQuery;
			}
		}

		// Token: 0x1700A2D1 RID: 41681
		// (get) Token: 0x0601FA03 RID: 129539 RVA: 0x00AF8CFF File Offset: 0x00AF6EFF
		internal int TargetGroupId
		{
			get
			{
				if (this.m_TargetGroupId == -1)
				{
					this.m_TargetGroupId = GroupBoardMobileUtility.GetCurrentGroupId(this.SharedWhereaboutsWebPart);
				}
				return this.m_TargetGroupId;
			}
		}

		// Token: 0x1700A2D2 RID: 41682
		// (get) Token: 0x0601FA04 RID: 129540 RVA: 0x00AF8D24 File Offset: 0x00AF6F24
		internal ArrayList SelectedMemberIds
		{
			get
			{
				if (this.m_SelectedMemberIds == null)
				{
					this.m_SelectedMemberIds = new ArrayList();
					GbwPickerEntity gbwPickerEntity = new GbwPickerEntity(this.Web, this.TargetGroupId);
					if (gbwPickerEntity.Type == GbwPickerEntityTypes.Organization)
					{
						throw new SPException("This method should not be called during migration phase.");
					}
					if (gbwPickerEntity.Type == GbwPickerEntityTypes.SPUser)
					{
						this.m_SelectedMemberIds.Add(gbwPickerEntity.Id);
					}
				}
				return this.m_SelectedMemberIds;
			}
		}

		// Token: 0x0601FA05 RID: 129541 RVA: 0x00AF8D90 File Offset: 0x00AF6F90
		protected override bool AllowView(SPListItem item)
		{
			if (base.AllowView(item))
			{
				string text = "Name";
				if (SPMobileUtility.IsValidField(item, text))
				{
					if (this.TargetGroupId == -2)
					{
						return true;
					}
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string text2 = Convert.ToString(item[text], invariantCulture);
					int num = GroupBoardMobileUtility.ExtractUserIdAsInt(text2);
					return this.SelectedMemberIds.Contains(num);
				}
			}
			return false;
		}

		// Token: 0x1700A2D3 RID: 41683
		// (get) Token: 0x0601FA06 RID: 129542 RVA: 0x00AF8DF0 File Offset: 0x00AF6FF0
		private SPMobileWhereaboutSharedComponent SharedWhereaboutComponent
		{
			get
			{
				if (this.m_sharedWhereaboutComponent == null)
				{
					Control control = SPMobileUtility.FindControl("__Whereabout_SharedComponent", base.Form);
					this.m_sharedWhereaboutComponent = control as SPMobileWhereaboutSharedComponent;
				}
				return this.m_sharedWhereaboutComponent;
			}
		}

		// Token: 0x1700A2D4 RID: 41684
		// (get) Token: 0x0601FA07 RID: 129543 RVA: 0x00AF8E28 File Offset: 0x00AF7028
		private SPListItem LoginUserItem
		{
			get
			{
				return this.SharedWhereaboutComponent.LoginUserItem;
			}
		}

		// Token: 0x1700A2D5 RID: 41685
		// (get) Token: 0x0601FA08 RID: 129544 RVA: 0x00AF8E35 File Offset: 0x00AF7035
		private WhereaboutsWebPart SharedWhereaboutsWebPart
		{
			get
			{
				return this.SharedWhereaboutComponent.TopPageWhereaboutsWebPart;
			}
		}

		// Token: 0x04019E28 RID: 106024
		private int m_TargetGroupId = -1;

		// Token: 0x04019E29 RID: 106025
		private ArrayList m_SelectedMemberIds;

		// Token: 0x04019E2A RID: 106026
		private SPMobileWhereaboutSharedComponent m_sharedWhereaboutComponent;
	}
}
