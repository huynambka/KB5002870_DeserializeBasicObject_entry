using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002420 RID: 9248
	internal class CombinedBasePermissions
	{
		// Token: 0x06016B88 RID: 93064 RVA: 0x008AD3F8 File Offset: 0x008AB5F8
		internal CombinedBasePermissions()
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext.Web != null)
			{
				this.currentSitePermissions = spcontext.Web.EffectiveBasePermissions;
			}
			else
			{
				this.currentSitePermissions = SPBasePermissions.EmptyMask;
			}
			if (spcontext.List != null)
			{
				if (!spcontext.List.HasUniqueRoleAssignments)
				{
					this.currentListPermissions = this.currentSitePermissions;
				}
				else
				{
					this.currentListPermissions = spcontext.List.EffectiveBasePermissionsForUI;
				}
			}
			else
			{
				this.currentListPermissions = SPBasePermissions.EmptyMask;
			}
			if (spcontext.ListItem != null)
			{
				try
				{
					if (spcontext.ListItem.ID > 0)
					{
						this.currentListItemPermissions = spcontext.ListItem.EffectiveBasePermissionsForUI;
					}
					else if (spcontext.ListItem.File != null)
					{
						this.currentListItemPermissions = spcontext.ListItem.File.ParentFolder.Item.EffectiveBasePermissionsForUI;
					}
					else
					{
						this.currentListItemPermissions = this.currentListPermissions;
					}
					return;
				}
				catch (NullReferenceException)
				{
					this.currentListItemPermissions = this.currentListPermissions;
					return;
				}
			}
			this.currentListItemPermissions = SPBasePermissions.EmptyMask;
		}

		// Token: 0x17006CFD RID: 27901
		// (get) Token: 0x06016B89 RID: 93065 RVA: 0x008AD500 File Offset: 0x008AB700
		internal SPBasePermissions ListItemPermissions
		{
			get
			{
				return this.currentListItemPermissions;
			}
		}

		// Token: 0x17006CFE RID: 27902
		// (get) Token: 0x06016B8A RID: 93066 RVA: 0x008AD508 File Offset: 0x008AB708
		internal SPBasePermissions ListPermissions
		{
			get
			{
				return this.currentListPermissions;
			}
		}

		// Token: 0x17006CFF RID: 27903
		// (get) Token: 0x06016B8B RID: 93067 RVA: 0x008AD510 File Offset: 0x008AB710
		internal SPBasePermissions SitePermissions
		{
			get
			{
				return this.currentSitePermissions;
			}
		}

		// Token: 0x0400E869 RID: 59497
		private SPBasePermissions currentSitePermissions;

		// Token: 0x0400E86A RID: 59498
		private SPBasePermissions currentListPermissions;

		// Token: 0x0400E86B RID: 59499
		private SPBasePermissions currentListItemPermissions;
	}
}
