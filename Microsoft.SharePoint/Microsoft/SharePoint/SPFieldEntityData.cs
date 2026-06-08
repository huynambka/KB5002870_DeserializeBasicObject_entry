using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001412 RID: 5138
	[ClientCallableType(Name = "FieldEntityData", ServerTypeId = "{1e760655-b990-4f6f-8319-add93e96a28b}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
	internal class SPFieldEntityData
	{
		// Token: 0x17003E73 RID: 15987
		// (get) Token: 0x0600CE0E RID: 52750 RVA: 0x00523ED6 File Offset: 0x005220D6
		// (set) Token: 0x0600CE0F RID: 52751 RVA: 0x00523EDE File Offset: 0x005220DE
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17003E74 RID: 15988
		// (get) Token: 0x0600CE10 RID: 52752 RVA: 0x00523EE7 File Offset: 0x005220E7
		// (set) Token: 0x0600CE11 RID: 52753 RVA: 0x00523EEF File Offset: 0x005220EF
		[ClientCallable(Name = "FieldTypeKind")]
		public SPFieldType Type { get; set; }

		// Token: 0x17003E75 RID: 15989
		// (get) Token: 0x0600CE12 RID: 52754 RVA: 0x00523EF8 File Offset: 0x005220F8
		// (set) Token: 0x0600CE13 RID: 52755 RVA: 0x00523F00 File Offset: 0x00522100
		[ClientCallable]
		public bool Required { get; set; }
	}
}
