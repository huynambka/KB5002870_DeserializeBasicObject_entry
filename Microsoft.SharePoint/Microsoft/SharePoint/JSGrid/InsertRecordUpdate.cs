using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C22 RID: 7202
	[DebuggerDisplay("RecordKey = {RecordKey}, AfterRecordKey = {AfterRecordKey}, Outline = {NewOutlineLevel}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class InsertRecordUpdate : Update
	{
		// Token: 0x17005707 RID: 22279
		// (get) Token: 0x06011D8E RID: 73102 RVA: 0x006E4F7C File Offset: 0x006E317C
		public override Update.UpdateType Type
		{
			get
			{
				return Update.UpdateType.Insert;
			}
		}

		// Token: 0x17005708 RID: 22280
		// (get) Token: 0x06011D8F RID: 73103 RVA: 0x006E4F7F File Offset: 0x006E317F
		// (set) Token: 0x06011D90 RID: 73104 RVA: 0x006E4F87 File Offset: 0x006E3187
		public int NewOutlineLevel { get; set; }

		// Token: 0x17005709 RID: 22281
		// (get) Token: 0x06011D91 RID: 73105 RVA: 0x006E4F90 File Offset: 0x006E3190
		// (set) Token: 0x06011D92 RID: 73106 RVA: 0x006E4F98 File Offset: 0x006E3198
		public object AfterRecordKey { get; set; }

		// Token: 0x1700570A RID: 22282
		// (get) Token: 0x06011D93 RID: 73107 RVA: 0x006E4FA1 File Offset: 0x006E31A1
		// (set) Token: 0x06011D94 RID: 73108 RVA: 0x006E4FA9 File Offset: 0x006E31A9
		public IDictionary<string, object> DefaultValues { get; set; }

		// Token: 0x06011D95 RID: 73109 RVA: 0x006E4FB2 File Offset: 0x006E31B2
		public InsertRecordUpdate(object recordKey, object afterRecordKey, int newOutlineLevel)
			: base(recordKey)
		{
			this.AfterRecordKey = afterRecordKey;
			this.NewOutlineLevel = newOutlineLevel;
		}
	}
}
