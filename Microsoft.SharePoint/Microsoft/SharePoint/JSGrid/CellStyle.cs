using System;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C38 RID: 7224
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class CellStyle : IJsonSerializable
	{
		// Token: 0x1700574B RID: 22347
		// (get) Token: 0x06011E40 RID: 73280 RVA: 0x006E5C63 File Offset: 0x006E3E63
		// (set) Token: 0x06011E41 RID: 73281 RVA: 0x006E5C6B File Offset: 0x006E3E6B
		public string Font { get; set; }

		// Token: 0x1700574C RID: 22348
		// (get) Token: 0x06011E42 RID: 73282 RVA: 0x006E5C74 File Offset: 0x006E3E74
		// (set) Token: 0x06011E43 RID: 73283 RVA: 0x006E5C7C File Offset: 0x006E3E7C
		public string FontSize { get; set; }

		// Token: 0x1700574D RID: 22349
		// (get) Token: 0x06011E44 RID: 73284 RVA: 0x006E5C85 File Offset: 0x006E3E85
		// (set) Token: 0x06011E45 RID: 73285 RVA: 0x006E5C8D File Offset: 0x006E3E8D
		public string FontWeight { get; set; }

		// Token: 0x1700574E RID: 22350
		// (get) Token: 0x06011E46 RID: 73286 RVA: 0x006E5C96 File Offset: 0x006E3E96
		// (set) Token: 0x06011E47 RID: 73287 RVA: 0x006E5C9E File Offset: 0x006E3E9E
		public string FontStyle { get; set; }

		// Token: 0x1700574F RID: 22351
		// (get) Token: 0x06011E48 RID: 73288 RVA: 0x006E5CA7 File Offset: 0x006E3EA7
		// (set) Token: 0x06011E49 RID: 73289 RVA: 0x006E5CAF File Offset: 0x006E3EAF
		public string TextColor { get; set; }

		// Token: 0x17005750 RID: 22352
		// (get) Token: 0x06011E4A RID: 73290 RVA: 0x006E5CB8 File Offset: 0x006E3EB8
		// (set) Token: 0x06011E4B RID: 73291 RVA: 0x006E5CC0 File Offset: 0x006E3EC0
		public string BackgroundColor { get; set; }

		// Token: 0x17005751 RID: 22353
		// (get) Token: 0x06011E4C RID: 73292 RVA: 0x006E5CC9 File Offset: 0x006E3EC9
		// (set) Token: 0x06011E4D RID: 73293 RVA: 0x006E5CD1 File Offset: 0x006E3ED1
		public string TextAlign { get; set; }

		// Token: 0x06011E4E RID: 73294 RVA: 0x006E5CDA File Offset: 0x006E3EDA
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}
	}
}
