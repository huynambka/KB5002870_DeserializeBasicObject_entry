using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CBC RID: 7356
	internal class SPWebApiPermissionRequest
	{
		// Token: 0x06012391 RID: 74641 RVA: 0x0070131B File Offset: 0x006FF51B
		private SPWebApiPermissionRequest(string resourceId, string scope)
		{
			this.ResourceId = resourceId;
			this.Scope = scope;
		}

		// Token: 0x1700588F RID: 22671
		// (get) Token: 0x06012392 RID: 74642 RVA: 0x00701331 File Offset: 0x006FF531
		// (set) Token: 0x06012393 RID: 74643 RVA: 0x00701339 File Offset: 0x006FF539
		public string ResourceId { get; set; }

		// Token: 0x17005890 RID: 22672
		// (get) Token: 0x06012394 RID: 74644 RVA: 0x00701342 File Offset: 0x006FF542
		// (set) Token: 0x06012395 RID: 74645 RVA: 0x0070134A File Offset: 0x006FF54A
		public string Scope { get; set; }

		// Token: 0x06012396 RID: 74646 RVA: 0x00701354 File Offset: 0x006FF554
		internal static List<SPWebApiPermissionRequest> CreateFromXml(XElement webApiPermissionRequestsXml)
		{
			List<SPWebApiPermissionRequest> list = new List<SPWebApiPermissionRequest>();
			foreach (XElement xelement in webApiPermissionRequestsXml.Elements())
			{
				list.Add(new SPWebApiPermissionRequest(xelement.Attribute("ResourceId").Value, xelement.Attribute("Scope").Value));
			}
			return list;
		}
	}
}
