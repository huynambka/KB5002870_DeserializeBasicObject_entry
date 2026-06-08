using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C1E RID: 7198
	[DebuggerDisplay("Type = {Type}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class Update : IJsonSerializable
	{
		// Token: 0x17005700 RID: 22272
		// (get) Token: 0x06011D7F RID: 73087
		public abstract Update.UpdateType Type { get; }

		// Token: 0x17005701 RID: 22273
		// (get) Token: 0x06011D80 RID: 73088 RVA: 0x006E4EF3 File Offset: 0x006E30F3
		// (set) Token: 0x06011D81 RID: 73089 RVA: 0x006E4EFB File Offset: 0x006E30FB
		public object RecordKey { get; set; }

		// Token: 0x06011D82 RID: 73090 RVA: 0x006E4F04 File Offset: 0x006E3104
		protected Update(object recordKey)
		{
			this.RecordKey = recordKey;
		}

		// Token: 0x06011D83 RID: 73091 RVA: 0x006E4F13 File Offset: 0x006E3113
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}

		// Token: 0x02001C1F RID: 7199
		public enum UpdateType
		{
			// Token: 0x0400BADF RID: 47839
			Insert,
			// Token: 0x0400BAE0 RID: 47840
			Level,
			// Token: 0x0400BAE1 RID: 47841
			Prop,
			// Token: 0x0400BAE2 RID: 47842
			Delete
		}
	}
}
