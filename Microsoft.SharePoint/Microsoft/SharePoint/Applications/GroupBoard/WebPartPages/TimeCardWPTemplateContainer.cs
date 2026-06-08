using System;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x02003599 RID: 13721
	internal class TimeCardWPTemplateContainer : RenderingTemplateContainer
	{
		// Token: 0x1700A3D2 RID: 41938
		// (get) Token: 0x0601FE66 RID: 130662 RVA: 0x00B0E3FB File Offset: 0x00B0C5FB
		// (set) Token: 0x0601FE67 RID: 130663 RVA: 0x00B0E403 File Offset: 0x00B0C603
		public string DefaultViewUrl
		{
			get
			{
				return this.m_defaultViewUrl;
			}
			set
			{
				this.m_defaultViewUrl = value;
			}
		}

		// Token: 0x0601FE68 RID: 130664 RVA: 0x00B0E40C File Offset: 0x00B0C60C
		public TimeCardWPTemplateContainer(string defaultViewUrl)
		{
			this.DefaultViewUrl = SPEncode.UrlEncodeAsUrl(defaultViewUrl);
		}

		// Token: 0x04019FFC RID: 106492
		private string m_defaultViewUrl;
	}
}
