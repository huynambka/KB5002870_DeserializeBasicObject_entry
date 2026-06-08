using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014FA RID: 5370
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPModerationInformation
	{
		// Token: 0x0600DA3D RID: 55869 RVA: 0x0055A9D5 File Offset: 0x00558BD5
		internal SPModerationInformation(SPListItem item)
		{
			this.m_Item = item;
		}

		// Token: 0x17004329 RID: 17193
		// (get) Token: 0x0600DA3E RID: 55870 RVA: 0x0055A9E4 File Offset: 0x00558BE4
		// (set) Token: 0x0600DA3F RID: 55871 RVA: 0x0055A9FB File Offset: 0x00558BFB
		public SPModerationStatusType Status
		{
			get
			{
				return (SPModerationStatusType)Convert.ToInt32(this.m_Item["_ModerationStatus"]);
			}
			set
			{
				this.m_Item["_ModerationStatus"] = (int)value;
			}
		}

		// Token: 0x1700432A RID: 17194
		// (get) Token: 0x0600DA40 RID: 55872 RVA: 0x0055AA13 File Offset: 0x00558C13
		// (set) Token: 0x0600DA41 RID: 55873 RVA: 0x0055AA2A File Offset: 0x00558C2A
		public string Comment
		{
			get
			{
				return (string)this.m_Item["_ModerationComments"];
			}
			set
			{
				this.m_Item["_ModerationComments"] = value;
			}
		}

		// Token: 0x04008A28 RID: 35368
		internal const string strModerationStatus = "_ModerationStatus";

		// Token: 0x04008A29 RID: 35369
		internal const string strModerationComments = "_ModerationComments";

		// Token: 0x04008A2A RID: 35370
		private SPListItem m_Item;
	}
}
