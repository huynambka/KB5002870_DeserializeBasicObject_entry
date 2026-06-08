using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C30 RID: 7216
	[DebuggerDisplay("ColumnName = {ColumnName}, IsDescending = {IsDescending}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class FieldOrder : IJsonSerializable
	{
		// Token: 0x17005734 RID: 22324
		// (get) Token: 0x06011E01 RID: 73217 RVA: 0x006E5904 File Offset: 0x006E3B04
		// (set) Token: 0x06011E02 RID: 73218 RVA: 0x006E590C File Offset: 0x006E3B0C
		public string FieldKey { get; private set; }

		// Token: 0x17005735 RID: 22325
		// (get) Token: 0x06011E03 RID: 73219 RVA: 0x006E5915 File Offset: 0x006E3B15
		// (set) Token: 0x06011E04 RID: 73220 RVA: 0x006E591D File Offset: 0x006E3B1D
		public bool IsDescending { get; private set; }

		// Token: 0x06011E05 RID: 73221 RVA: 0x006E5926 File Offset: 0x006E3B26
		public FieldOrder(string fieldKey, bool isDescending)
		{
			this.FieldKey = fieldKey;
			this.IsDescending = isDescending;
		}

		// Token: 0x06011E06 RID: 73222 RVA: 0x006E593C File Offset: 0x006E3B3C
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}
}
