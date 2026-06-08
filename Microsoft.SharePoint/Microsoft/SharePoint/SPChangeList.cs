using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012CF RID: 4815
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeList", ServerTypeId = "{d3ef3368-ff71-4de1-867c-19693c781587}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeList : SPChange
	{
		// Token: 0x0600BE49 RID: 48713 RVA: 0x004D0C17 File Offset: 0x004CEE17
		internal SPChangeList(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x170038FA RID: 14586
		// (get) Token: 0x0600BE4A RID: 48714 RVA: 0x004D0C22 File Offset: 0x004CEE22
		internal Guid RootFolderId
		{
			get
			{
				return base.InternalUniqueId;
			}
		}

		// Token: 0x170038FB RID: 14587
		// (get) Token: 0x0600BE4B RID: 48715 RVA: 0x004D0C2A File Offset: 0x004CEE2A
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x170038FC RID: 14588
		// (get) Token: 0x0600BE4C RID: 48716 RVA: 0x004D0C32 File Offset: 0x004CEE32
		[ClientCallable(Name = "ListId")]
		public Guid Id
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ListId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalListId;
			}
		}

		// Token: 0x170038FD RID: 14589
		// (get) Token: 0x0600BE4D RID: 48717 RVA: 0x004D0C3A File Offset: 0x004CEE3A
		[ClientCallable]
		public string Title
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return string.Empty;
				}
				if (base.List != null)
				{
					return base.List.Title;
				}
				return string.Empty;
			}
		}

		// Token: 0x170038FE RID: 14590
		// (get) Token: 0x0600BE4E RID: 48718 RVA: 0x004D0C75 File Offset: 0x004CEE75
		[ClientCallable(IsBeta = true)]
		public string Editor
		{
			get
			{
				if (base.Changes.RequireSecurityTrim)
				{
					return base.ModifiedBy;
				}
				return string.Empty;
			}
		}

		// Token: 0x170038FF RID: 14591
		// (get) Token: 0x0600BE4F RID: 48719 RVA: 0x004D0C90 File Offset: 0x004CEE90
		[ClientCallable(IsBeta = true)]
		internal SPListTemplateType BaseTemplate
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return SPListTemplateType.NoListTemplate;
				}
				if (base.List != null)
				{
					return base.List.BaseTemplate;
				}
				return SPListTemplateType.NoListTemplate;
			}
		}

		// Token: 0x17003900 RID: 14592
		// (get) Token: 0x0600BE50 RID: 48720 RVA: 0x004D0CC3 File Offset: 0x004CEEC3
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		[PoundPercentUnsafe(ID = "61e8f771-f174-4c54-8e6d-01a8f007c269", AlternateNotImplemented = true)]
		internal string RootFolderUrl
		{
			get
			{
				if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
				{
					return string.Empty;
				}
				if (base.List != null)
				{
					return base.List.RootFolderUrl;
				}
				return string.Empty;
			}
		}

		// Token: 0x17003901 RID: 14593
		// (get) Token: 0x0600BE51 RID: 48721 RVA: 0x004D0CFE File Offset: 0x004CEEFE
		[ClientCallable(IsBeta = true)]
		internal bool Hidden
		{
			get
			{
				return base.Changes.RequireSecurityTrim && base.Changes.Web != null && base.List != null && base.List.Hidden;
			}
		}

		// Token: 0x17003902 RID: 14594
		// (get) Token: 0x0600BE52 RID: 48722 RVA: 0x004D0D34 File Offset: 0x004CEF34
		[ClientCallable]
		public SPUser Creator
		{
			get
			{
				if (base.Changes.RequireSecurityTrim && base.Changes.Web != null && base.ChangeType == SPChangeType.Add)
				{
					if (base.Changes.Web.SiteUserInfoList.ItemCount > SPWeb.UserInfoListLargeLimit)
					{
						ULS.SendTraceTag(18638931U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserInfo list is too large to fetch shared with user info at Web {0}, site {1}", new object[]
						{
							base.Changes.Web.ID,
							base.Changes.Web.Site.ID
						});
						return null;
					}
					if (base.List != null)
					{
						return base.List.Creator;
					}
				}
				return null;
			}
		}

		// Token: 0x17003903 RID: 14595
		// (get) Token: 0x0600BE53 RID: 48723 RVA: 0x004D0DF3 File Offset: 0x004CEFF3
		public SPContentTypeId ContentTypeId
		{
			get
			{
				return new SPContentTypeId((byte[])this.m_row[(int)((UIntPtr)9)]);
			}
		}

		// Token: 0x17003904 RID: 14596
		// (get) Token: 0x0600BE54 RID: 48724 RVA: 0x004D0E0C File Offset: 0x004CF00C
		internal bool SiteRestore
		{
			get
			{
				if (base.ChangeType != SPChangeType.Restore)
				{
					return false;
				}
				object obj = this.m_row[(int)((UIntPtr)8)];
				if (obj is DBNull)
				{
					object obj2 = this.m_row[(int)((UIntPtr)6)];
					return obj2 is DBNull;
				}
				return ((int)obj & 1) != 0;
			}
		}

		// Token: 0x17003905 RID: 14597
		// (get) Token: 0x0600BE55 RID: 48725 RVA: 0x004D0E5C File Offset: 0x004CF05C
		internal bool IsSchemaUpdate
		{
			get
			{
				return base.ChangeType == SPChangeType.Update && base.InternalInt1 != null && (base.InternalInt1.Value & 1) != 0;
			}
		}

		// Token: 0x17003906 RID: 14598
		// (get) Token: 0x0600BE56 RID: 48726 RVA: 0x004D0E9C File Offset: 0x004CF09C
		internal bool IsIndexUpdateOrNoChange
		{
			get
			{
				return base.ChangeType == SPChangeType.Update && base.InternalInt1 != null && (base.InternalInt1.Value & 2) != 0;
			}
		}

		// Token: 0x020012D0 RID: 4816
		[Flags]
		private enum SPChangeListFlags
		{
			// Token: 0x0400700E RID: 28686
			None = 0,
			// Token: 0x0400700F RID: 28687
			SchemaUpdate = 1,
			// Token: 0x04007010 RID: 28688
			IndexUpdateOrNoChange = 2
		}
	}
}
