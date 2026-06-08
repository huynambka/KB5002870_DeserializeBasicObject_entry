using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C23 RID: 7203
	[DebuggerDisplay("RecordKey = {RecordKey}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class RemoveRecordUpdate : Update
	{
		// Token: 0x1700570B RID: 22283
		// (get) Token: 0x06011D96 RID: 73110 RVA: 0x006E4FC9 File Offset: 0x006E31C9
		public override Update.UpdateType Type
		{
			get
			{
				return Update.UpdateType.Delete;
			}
		}

		// Token: 0x06011D97 RID: 73111 RVA: 0x006E4FCC File Offset: 0x006E31CC
		public RemoveRecordUpdate(object recordKey)
			: base(recordKey)
		{
		}
	}
}
