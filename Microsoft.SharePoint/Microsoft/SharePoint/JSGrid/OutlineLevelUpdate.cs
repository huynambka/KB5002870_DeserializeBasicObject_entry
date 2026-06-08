using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C21 RID: 7201
	[DebuggerDisplay("RecordKey = {RecordKey}, Delta = {LevelDelta}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class OutlineLevelUpdate : Update
	{
		// Token: 0x17005705 RID: 22277
		// (get) Token: 0x06011D8A RID: 73098 RVA: 0x006E4F58 File Offset: 0x006E3158
		public override Update.UpdateType Type
		{
			get
			{
				return Update.UpdateType.Level;
			}
		}

		// Token: 0x17005706 RID: 22278
		// (get) Token: 0x06011D8B RID: 73099 RVA: 0x006E4F5B File Offset: 0x006E315B
		// (set) Token: 0x06011D8C RID: 73100 RVA: 0x006E4F63 File Offset: 0x006E3163
		public int LevelDelta { get; set; }

		// Token: 0x06011D8D RID: 73101 RVA: 0x006E4F6C File Offset: 0x006E316C
		public OutlineLevelUpdate(object recordKey, int levelDelta)
			: base(recordKey)
		{
			this.LevelDelta = levelDelta;
		}
	}
}
