using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E76 RID: 11894
	internal sealed class LocalizedWebDescriptionAttribute : WebDescriptionAttribute
	{
		// Token: 0x0601CC97 RID: 117911 RVA: 0x009D3CDF File Offset: 0x009D1EDF
		internal LocalizedWebDescriptionAttribute()
		{
		}

		// Token: 0x0601CC98 RID: 117912 RVA: 0x009D3CE7 File Offset: 0x009D1EE7
		internal LocalizedWebDescriptionAttribute(string resKey)
			: base(resKey)
		{
		}

		// Token: 0x1700955D RID: 38237
		// (get) Token: 0x0601CC99 RID: 117913 RVA: 0x009D3CF0 File Offset: 0x009D1EF0
		public override string Description
		{
			get
			{
				return WebPartPageResource.GetString(base.DescriptionValue);
			}
		}
	}
}
