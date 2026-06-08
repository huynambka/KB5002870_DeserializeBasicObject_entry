using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CDB RID: 7387
	internal class OfficeCategory : SPStorefrontData
	{
		// Token: 0x170058EB RID: 22763
		// (get) Token: 0x060124AE RID: 74926 RVA: 0x00706A17 File Offset: 0x00704C17
		// (set) Token: 0x060124AF RID: 74927 RVA: 0x00706A29 File Offset: 0x00704C29
		public string ID
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("ID"));
			}
			set
			{
				base.SetPropertyValue("ID", value);
			}
		}

		// Token: 0x170058EC RID: 22764
		// (get) Token: 0x060124B0 RID: 74928 RVA: 0x00706A37 File Offset: 0x00704C37
		// (set) Token: 0x060124B1 RID: 74929 RVA: 0x00706A49 File Offset: 0x00704C49
		public string Title
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("Title"));
			}
			set
			{
				base.SetPropertyValue("Title", value);
			}
		}

		// Token: 0x060124B2 RID: 74930 RVA: 0x00706A57 File Offset: 0x00704C57
		public OfficeCategory(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
		}

		// Token: 0x060124B3 RID: 74931 RVA: 0x00706A60 File Offset: 0x00704C60
		public OfficeCategory()
		{
		}

		// Token: 0x060124B4 RID: 74932 RVA: 0x00706A68 File Offset: 0x00704C68
		public static OfficeCategory Create(CategoryAssetInfo asset)
		{
			return new OfficeCategory(new Dictionary<string, object>())
			{
				Title = asset.Title,
				ID = asset.Id
			};
		}
	}
}
