using System;
using System.ComponentModel;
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
	// Token: 0x02003502 RID: 13570
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListCurrentGroupLabel : SPMobileComponent
	{
		// Token: 0x0601F9DB RID: 129499 RVA: 0x00AF8394 File Offset: 0x00AF6594
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			int currentGroupId = GroupBoardMobileUtility.GetCurrentGroupId(this.SharedWhereaboutsWebPart);
			if (currentGroupId != -1)
			{
				this.Controls.Clear();
				if (currentGroupId == -2)
				{
					this.LabelControl.Text = SPResource.GetString("AllUsers", new object[0]);
				}
				else
				{
					GbwPickerEntity gbwPickerEntity = new GbwPickerEntity(this.Web, currentGroupId);
					if (gbwPickerEntity != null)
					{
						if (gbwPickerEntity.Type == GbwPickerEntityTypes.SPUser)
						{
							this.LabelControl.Text = this.GetUser(this.Web, gbwPickerEntity.Id).Name;
						}
						else if (gbwPickerEntity.Type == GbwPickerEntityTypes.Organization)
						{
							this.LabelControl.Text = gbwPickerEntity.DisplayText;
						}
					}
				}
				this.Controls.Add(this.LabelControl);
			}
		}

		// Token: 0x1700A2BE RID: 41662
		// (get) Token: 0x0601F9DC RID: 129500 RVA: 0x00AF8448 File Offset: 0x00AF6648
		private SPMobileLabel LabelControl
		{
			get
			{
				if (this.m_label == null)
				{
					this.m_label = new SPMobileLabel
					{
						BreakAfter = this.BreakAfter
					};
				}
				return this.m_label;
			}
		}

		// Token: 0x0601F9DD RID: 129501 RVA: 0x00AF847C File Offset: 0x00AF667C
		private SPUserCollection GetSiteUsers(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			return web.SiteUsers;
		}

		// Token: 0x0601F9DE RID: 129502 RVA: 0x00AF8490 File Offset: 0x00AF6690
		private SPUser GetUser(SPWeb web, int ID)
		{
			SPUser spuser = null;
			try
			{
				SPUserCollection siteUsers = this.GetSiteUsers(web);
				spuser = siteUsers.GetByID(ID);
			}
			catch (SPException)
			{
			}
			return spuser;
		}

		// Token: 0x1700A2BF RID: 41663
		// (get) Token: 0x0601F9DF RID: 129503 RVA: 0x00AF84C8 File Offset: 0x00AF66C8
		private WhereaboutsWebPart SharedWhereaboutsWebPart
		{
			get
			{
				if (this.m_sharedWhereaboutsWebPart == null)
				{
					Control control = SPMobileUtility.FindControl("__Whereabout_SharedComponent", base.Form);
					SPMobileWhereaboutSharedComponent spmobileWhereaboutSharedComponent = control as SPMobileWhereaboutSharedComponent;
					if (spmobileWhereaboutSharedComponent != null)
					{
						this.m_sharedWhereaboutsWebPart = spmobileWhereaboutSharedComponent.TopPageWhereaboutsWebPart;
					}
				}
				return this.m_sharedWhereaboutsWebPart;
			}
		}

		// Token: 0x04019E21 RID: 106017
		private SPMobileLabel m_label;

		// Token: 0x04019E22 RID: 106018
		private WhereaboutsWebPart m_sharedWhereaboutsWebPart;
	}
}
