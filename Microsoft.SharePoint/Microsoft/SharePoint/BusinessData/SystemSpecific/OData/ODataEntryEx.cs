using System;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003790 RID: 14224
	internal sealed class ODataEntryEx : ODataItemEx
	{
		// Token: 0x06020F5F RID: 135007 RVA: 0x00B6A5C9 File Offset: 0x00B687C9
		public ODataEntryEx(ODataEntry entry)
			: base(entry)
		{
		}

		// Token: 0x1700A78F RID: 42895
		// (get) Token: 0x06020F60 RID: 135008 RVA: 0x00B6A5D2 File Offset: 0x00B687D2
		// (set) Token: 0x06020F61 RID: 135009 RVA: 0x00B6A5DF File Offset: 0x00B687DF
		public ODataEntry Entry
		{
			get
			{
				return (ODataEntry)base.ThisItem;
			}
			set
			{
				base.ThisItem = value;
			}
		}

		// Token: 0x1700A790 RID: 42896
		// (get) Token: 0x06020F62 RID: 135010 RVA: 0x00B6A5E8 File Offset: 0x00B687E8
		internal override PayloadKind Kind
		{
			get
			{
				return PayloadKind.Entry;
			}
		}

		// Token: 0x06020F63 RID: 135011 RVA: 0x00B6A5EC File Offset: 0x00B687EC
		internal ODataItemEx GetChildItem(string navigationLinkTitle)
		{
			foreach (ODataItemEx odataItemEx in base.ChildItems)
			{
				if (string.Compare(navigationLinkTitle, odataItemEx.NavigationLink.Name, StringComparison.Ordinal) == 0)
				{
					return odataItemEx;
				}
			}
			return null;
		}
	}
}
