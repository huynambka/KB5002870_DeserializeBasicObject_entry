using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014FB RID: 5371
	[ClientCallableType(Name = "ListItemFormUpdateValue", ServerTypeId = "{03745A5A-2400-440e-92D6-DAD4AFEE30A6}", ValueObject = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPListItemFormUpdateValue : ICloneable
	{
		// Token: 0x0600DA42 RID: 55874 RVA: 0x0055AA3D File Offset: 0x00558C3D
		[ClientCallable]
		public SPListItemFormUpdateValue()
		{
		}

		// Token: 0x1700432B RID: 17195
		// (get) Token: 0x0600DA43 RID: 55875 RVA: 0x0055AA45 File Offset: 0x00558C45
		// (set) Token: 0x0600DA44 RID: 55876 RVA: 0x0055AA4D File Offset: 0x00558C4D
		[ClientCallable]
		public string FieldName { get; set; }

		// Token: 0x1700432C RID: 17196
		// (get) Token: 0x0600DA45 RID: 55877 RVA: 0x0055AA56 File Offset: 0x00558C56
		// (set) Token: 0x0600DA46 RID: 55878 RVA: 0x0055AA5E File Offset: 0x00558C5E
		[ClientCallable]
		public string FieldValue { get; set; }

		// Token: 0x1700432D RID: 17197
		// (get) Token: 0x0600DA47 RID: 55879 RVA: 0x0055AA67 File Offset: 0x00558C67
		// (set) Token: 0x0600DA48 RID: 55880 RVA: 0x0055AA6F File Offset: 0x00558C6F
		[ClientCallable]
		public bool HasException { get; set; }

		// Token: 0x1700432E RID: 17198
		// (get) Token: 0x0600DA49 RID: 55881 RVA: 0x0055AA78 File Offset: 0x00558C78
		// (set) Token: 0x0600DA4A RID: 55882 RVA: 0x0055AA80 File Offset: 0x00558C80
		[ClientCallable]
		public string ErrorMessage { get; set; }

		// Token: 0x1700432F RID: 17199
		// (get) Token: 0x0600DA4B RID: 55883 RVA: 0x0055AA89 File Offset: 0x00558C89
		// (set) Token: 0x0600DA4C RID: 55884 RVA: 0x0055AA91 File Offset: 0x00558C91
		[ClientCallable]
		public int ItemId { get; set; }

		// Token: 0x0600DA4D RID: 55885 RVA: 0x0055AA9A File Offset: 0x00558C9A
		public object Clone()
		{
			return base.MemberwiseClone();
		}
	}
}
