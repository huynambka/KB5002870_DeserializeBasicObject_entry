using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001FA RID: 506
	internal class SPFileNoticationFilter : INotificationFilter
	{
		// Token: 0x06001C1D RID: 7197 RVA: 0x001C490E File Offset: 0x001C2B0E
		internal SPFileNoticationFilter()
		{
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x001C4918 File Offset: 0x001C2B18
		public virtual bool FilterOutNotification(SPListItem spListItem)
		{
			if (spListItem == null)
			{
				throw new ArgumentNullException("spListItem");
			}
			bool flag = false;
			string text = "";
			SPFileLevel level = spListItem.Level;
			if (level == SPFileLevel.Checkout)
			{
				flag = true;
				text = "item is checked out";
			}
			else if (level == SPFileLevel.Draft && spListItem.ParentList.DraftVersionVisibility != DraftVisibilityType.Reader)
			{
				flag = true;
				text = "list draft item settings";
			}
			if (flag)
			{
				ULS.SendTraceTag(20067092U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Omitting notification due to {0}", new object[] { text });
			}
			return flag;
		}
	}
}
