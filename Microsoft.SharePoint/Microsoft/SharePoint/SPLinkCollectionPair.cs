using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020014CE RID: 5326
	internal class SPLinkCollectionPair
	{
		// Token: 0x0600D80A RID: 55306 RVA: 0x00551D1F File Offset: 0x0054FF1F
		internal SPLinkCollectionPair(SPWeb web, string url)
		{
			this.m_web = web;
			this.m_url = url;
			this.m_lcForward = new SPLinkCollection(this);
			this.m_lcBackward = new SPLinkCollection(this);
		}

		// Token: 0x17004231 RID: 16945
		// (get) Token: 0x0600D80B RID: 55307 RVA: 0x00551D4D File Offset: 0x0054FF4D
		internal SPLinkCollection ForwardLinks
		{
			get
			{
				return this.m_lcForward;
			}
		}

		// Token: 0x17004232 RID: 16946
		// (get) Token: 0x0600D80C RID: 55308 RVA: 0x00551D55 File Offset: 0x0054FF55
		internal SPLinkCollection BackwardLinks
		{
			get
			{
				return this.m_lcBackward;
			}
		}

		// Token: 0x0600D80D RID: 55309 RVA: 0x00551D60 File Offset: 0x0054FF60
		internal void EnsureLinkInfo()
		{
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			SP2DSafeArrayWriter sp2DSafeArrayWriter2 = new SP2DSafeArrayWriter();
			if (!string.IsNullOrEmpty(this.m_url))
			{
				this.m_web.Request.GetLinkInfo(this.m_web.Url, this.m_url, sp2DSafeArrayWriter, sp2DSafeArrayWriter2);
			}
			this.m_lcForward.SetLinkInfo(this.m_web, sp2DSafeArrayWriter.DataArray, sp2DSafeArrayWriter.RowCount);
			this.m_lcBackward.SetLinkInfo(this.m_web, sp2DSafeArrayWriter2.DataArray, sp2DSafeArrayWriter2.RowCount);
		}

		// Token: 0x0600D80E RID: 55310 RVA: 0x00551DE3 File Offset: 0x0054FFE3
		internal void Dirty()
		{
			this.m_lcForward.Dirty();
			this.m_lcBackward.Dirty();
		}

		// Token: 0x04008836 RID: 34870
		private SPWeb m_web;

		// Token: 0x04008837 RID: 34871
		private string m_url;

		// Token: 0x04008838 RID: 34872
		private SPLinkCollection m_lcForward;

		// Token: 0x04008839 RID: 34873
		private SPLinkCollection m_lcBackward;
	}
}
