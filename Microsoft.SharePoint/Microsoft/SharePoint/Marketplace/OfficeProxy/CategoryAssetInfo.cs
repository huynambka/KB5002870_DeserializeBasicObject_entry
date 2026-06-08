using System;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CC4 RID: 7364
	internal class CategoryAssetInfo : AssetInfo
	{
		// Token: 0x060123B6 RID: 74678 RVA: 0x00701D00 File Offset: 0x006FFF00
		public CategoryAssetInfo()
		{
		}

		// Token: 0x060123B7 RID: 74679 RVA: 0x00701D08 File Offset: 0x006FFF08
		public CategoryAssetInfo(XElement element)
			: base(element)
		{
			base.Id = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
			base.Title = (string)element.Attribute(OfficeProxy.OfficeNamespace + "name");
		}
	}
}
