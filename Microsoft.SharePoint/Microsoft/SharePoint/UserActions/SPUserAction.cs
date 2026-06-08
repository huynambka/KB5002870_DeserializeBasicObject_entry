using System;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F22 RID: 7970
	internal class SPUserAction
	{
		// Token: 0x06013C15 RID: 80917 RVA: 0x007AA1C2 File Offset: 0x007A83C2
		internal SPUserAction(SPListItem listItem, SPUserActionType type, DateTime time, SPPrincipalInfo principal)
			: this(type, time, principal)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			this.EntityType = SPUserActionEntityType.ListItem;
		}

		// Token: 0x06013C16 RID: 80918 RVA: 0x007AA1E3 File Offset: 0x007A83E3
		internal SPUserAction(SPComment comment, SPUserActionType type, DateTime time, SPPrincipalInfo principal)
			: this(type, time, principal)
		{
			if (comment == null)
			{
				throw new ArgumentNullException("comment");
			}
			this.EntityType = SPUserActionEntityType.Comment;
		}

		// Token: 0x06013C17 RID: 80919 RVA: 0x007AA204 File Offset: 0x007A8404
		private SPUserAction(SPUserActionType type, DateTime time, SPPrincipalInfo principal)
		{
			this.Type = type;
			this.Time = time;
			this.Principal = principal;
		}

		// Token: 0x17005F5B RID: 24411
		// (get) Token: 0x06013C18 RID: 80920 RVA: 0x007AA221 File Offset: 0x007A8421
		// (set) Token: 0x06013C19 RID: 80921 RVA: 0x007AA229 File Offset: 0x007A8429
		internal SPUserActionEntityType EntityType { get; private set; }

		// Token: 0x17005F5C RID: 24412
		// (get) Token: 0x06013C1A RID: 80922 RVA: 0x007AA232 File Offset: 0x007A8432
		// (set) Token: 0x06013C1B RID: 80923 RVA: 0x007AA23A File Offset: 0x007A843A
		internal SPUserActionType Type { get; private set; }

		// Token: 0x17005F5D RID: 24413
		// (get) Token: 0x06013C1C RID: 80924 RVA: 0x007AA243 File Offset: 0x007A8443
		// (set) Token: 0x06013C1D RID: 80925 RVA: 0x007AA24B File Offset: 0x007A844B
		internal SPListItem ListItem { get; private set; }

		// Token: 0x17005F5E RID: 24414
		// (get) Token: 0x06013C1E RID: 80926 RVA: 0x007AA254 File Offset: 0x007A8454
		// (set) Token: 0x06013C1F RID: 80927 RVA: 0x007AA25C File Offset: 0x007A845C
		internal SPComment Comment { get; private set; }

		// Token: 0x17005F5F RID: 24415
		// (get) Token: 0x06013C20 RID: 80928 RVA: 0x007AA265 File Offset: 0x007A8465
		// (set) Token: 0x06013C21 RID: 80929 RVA: 0x007AA26D File Offset: 0x007A846D
		internal DateTime Time { get; private set; }

		// Token: 0x17005F60 RID: 24416
		// (get) Token: 0x06013C22 RID: 80930 RVA: 0x007AA276 File Offset: 0x007A8476
		// (set) Token: 0x06013C23 RID: 80931 RVA: 0x007AA27E File Offset: 0x007A847E
		internal SPPrincipalInfo Principal { get; private set; }
	}
}
