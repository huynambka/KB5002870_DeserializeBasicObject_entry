using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C2C RID: 7212
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class BaseGridColumn : IJsonSerializable
	{
		// Token: 0x17005726 RID: 22310
		// (get) Token: 0x06011DDB RID: 73179 RVA: 0x006E56AE File Offset: 0x006E38AE
		// (set) Token: 0x06011DDC RID: 73180 RVA: 0x006E56B6 File Offset: 0x006E38B6
		public string ColumnKey { get; set; }

		// Token: 0x17005727 RID: 22311
		// (get) Token: 0x06011DDD RID: 73181
		// (set) Token: 0x06011DDE RID: 73182
		public abstract IEnumerable<string> FieldKeys { get; set; }

		// Token: 0x17005728 RID: 22312
		// (get) Token: 0x06011DDF RID: 73183 RVA: 0x006E56BF File Offset: 0x006E38BF
		// (set) Token: 0x06011DE0 RID: 73184 RVA: 0x006E56C7 File Offset: 0x006E38C7
		public string Name { get; set; }

		// Token: 0x17005729 RID: 22313
		// (get) Token: 0x06011DE1 RID: 73185 RVA: 0x006E56D0 File Offset: 0x006E38D0
		// (set) Token: 0x06011DE2 RID: 73186 RVA: 0x006E56D8 File Offset: 0x006E38D8
		public string ImgSrc { get; set; }

		// Token: 0x1700572A RID: 22314
		// (get) Token: 0x06011DE3 RID: 73187 RVA: 0x006E56E1 File Offset: 0x006E38E1
		// (set) Token: 0x06011DE4 RID: 73188 RVA: 0x006E56E9 File Offset: 0x006E38E9
		public string ImgRawSrc { get; set; }

		// Token: 0x1700572B RID: 22315
		// (get) Token: 0x06011DE5 RID: 73189 RVA: 0x006E56F2 File Offset: 0x006E38F2
		// (set) Token: 0x06011DE6 RID: 73190 RVA: 0x006E56FA File Offset: 0x006E38FA
		public int Width { get; set; }

		// Token: 0x06011DE7 RID: 73191 RVA: 0x006E5703 File Offset: 0x006E3903
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}
}
