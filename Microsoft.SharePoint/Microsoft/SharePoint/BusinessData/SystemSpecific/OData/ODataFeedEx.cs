using System;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003791 RID: 14225
	internal sealed class ODataFeedEx : ODataItemEx
	{
		// Token: 0x06020F64 RID: 135012 RVA: 0x00B6A650 File Offset: 0x00B68850
		public ODataFeedEx(ODataFeed feed)
			: base(feed)
		{
		}

		// Token: 0x1700A791 RID: 42897
		// (get) Token: 0x06020F65 RID: 135013 RVA: 0x00B6A659 File Offset: 0x00B68859
		// (set) Token: 0x06020F66 RID: 135014 RVA: 0x00B6A666 File Offset: 0x00B68866
		public ODataFeed Feed
		{
			get
			{
				return (ODataFeed)base.ThisItem;
			}
			set
			{
				base.ThisItem = value;
			}
		}

		// Token: 0x1700A792 RID: 42898
		// (get) Token: 0x06020F67 RID: 135015 RVA: 0x00B6A66F File Offset: 0x00B6886F
		internal override PayloadKind Kind
		{
			get
			{
				return PayloadKind.Feed;
			}
		}
	}
}
