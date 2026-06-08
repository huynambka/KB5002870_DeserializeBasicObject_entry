using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F22 RID: 12066
	internal class SPSupersetWebPart
	{
		// Token: 0x0601D2CB RID: 119499 RVA: 0x009FACBD File Offset: 0x009F8EBD
		internal SPSupersetWebPart(WebPart webPart, string zoneID, int zoneIndex)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			this.m_webPart = webPart;
			this.m_zoneID = zoneID;
			this.m_zoneIndex = zoneIndex;
		}

		// Token: 0x0601D2CC RID: 119500 RVA: 0x009FACE8 File Offset: 0x009F8EE8
		internal SPSupersetWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			this.m_webPart = webPart;
			WebPart webPart2 = webPart as WebPart;
			if (webPart2 != null)
			{
				this.m_zoneID = webPart2.ZoneID_NoValidation;
				this.m_zoneIndex = webPart2.PartOrder_NoValidation;
			}
		}

		// Token: 0x170096BF RID: 38591
		// (get) Token: 0x0601D2CD RID: 119501 RVA: 0x009FAD32 File Offset: 0x009F8F32
		internal WebPart WebPart
		{
			get
			{
				return this.m_webPart;
			}
		}

		// Token: 0x170096C0 RID: 38592
		// (get) Token: 0x0601D2CE RID: 119502 RVA: 0x009FAD3A File Offset: 0x009F8F3A
		internal string ZoneID
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_zoneID))
				{
					return this.m_zoneID;
				}
				return null;
			}
		}

		// Token: 0x170096C1 RID: 38593
		// (get) Token: 0x0601D2CF RID: 119503 RVA: 0x009FAD51 File Offset: 0x009F8F51
		internal int ZoneIndex
		{
			get
			{
				return this.m_zoneIndex;
			}
		}

		// Token: 0x040187E6 RID: 100326
		private WebPart m_webPart;

		// Token: 0x040187E7 RID: 100327
		private string m_zoneID;

		// Token: 0x040187E8 RID: 100328
		private int m_zoneIndex;
	}
}
