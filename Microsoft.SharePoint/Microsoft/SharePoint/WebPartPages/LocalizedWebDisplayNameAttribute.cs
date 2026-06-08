using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E75 RID: 11893
	internal sealed class LocalizedWebDisplayNameAttribute : WebDisplayNameAttribute
	{
		// Token: 0x0601CC94 RID: 117908 RVA: 0x009D3CC1 File Offset: 0x009D1EC1
		internal LocalizedWebDisplayNameAttribute()
		{
		}

		// Token: 0x0601CC95 RID: 117909 RVA: 0x009D3CC9 File Offset: 0x009D1EC9
		internal LocalizedWebDisplayNameAttribute(string resKey)
			: base(resKey)
		{
		}

		// Token: 0x1700955C RID: 38236
		// (get) Token: 0x0601CC96 RID: 117910 RVA: 0x009D3CD2 File Offset: 0x009D1ED2
		public override string DisplayName
		{
			get
			{
				return WebPartPageResource.GetString(base.DisplayNameValue);
			}
		}
	}
}
