using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003475 RID: 13429
	internal abstract class PagingKnowledgeBase : IPagingKnowledge
	{
		// Token: 0x1700A1A3 RID: 41379
		// (get) Token: 0x0601F569 RID: 128361 RVA: 0x00AC3D3B File Offset: 0x00AC1F3B
		// (set) Token: 0x0601F56A RID: 128362 RVA: 0x00AC3D43 File Offset: 0x00AC1F43
		public SPChangeToken ChangeToken { get; set; }

		// Token: 0x1700A1A4 RID: 41380
		// (get) Token: 0x0601F56B RID: 128363 RVA: 0x00AC3D4C File Offset: 0x00AC1F4C
		// (set) Token: 0x0601F56C RID: 128364 RVA: 0x00AC3D54 File Offset: 0x00AC1F54
		public bool IsFirstPage
		{
			get
			{
				return this.m_bIsFirstPage;
			}
			protected set
			{
				this.m_bIsFirstPage = value;
			}
		}

		// Token: 0x1700A1A5 RID: 41381
		// (get) Token: 0x0601F56D RID: 128365 RVA: 0x00AC3D5D File Offset: 0x00AC1F5D
		// (set) Token: 0x0601F56E RID: 128366 RVA: 0x00AC3D6C File Offset: 0x00AC1F6C
		public int MaxItemCount
		{
			get
			{
				return this.ClampMaxItemCount(this.m_maxItemCount);
			}
			set
			{
				if (value <= 0)
				{
					ULS.SendTraceTag(4485342U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "PagingKnowledgeBase.MaxItemCount: Invalid MaxItemCount QueryString Parameter: [MaxItemCount:{0}]", new object[] { value });
					throw new SyncBadRequestException("Invalid MaxItemCount QueryString Parameter");
				}
				this.m_maxItemCount = value;
			}
		}

		// Token: 0x0601F56F RID: 128367 RVA: 0x00AC3DB6 File Offset: 0x00AC1FB6
		protected int ClampMaxItemCount(int value, int minValue, int maxValue, int defaultValue)
		{
			if (value == 0)
			{
				value = defaultValue;
			}
			value = Math.Min(maxValue, Math.Max(minValue, value));
			return value;
		}

		// Token: 0x0601F570 RID: 128368 RVA: 0x00AC3DCF File Offset: 0x00AC1FCF
		protected virtual int ClampMaxItemCount(int value)
		{
			return this.ClampMaxItemCount(value, 0, 1000, 200);
		}

		// Token: 0x1700A1A6 RID: 41382
		// (get) Token: 0x0601F571 RID: 128369
		public abstract PagingKnowledgeType PageKnowledgeType { get; }

		// Token: 0x1700A1A7 RID: 41383
		// (get) Token: 0x0601F572 RID: 128370 RVA: 0x00AC3DE3 File Offset: 0x00AC1FE3
		// (set) Token: 0x0601F573 RID: 128371 RVA: 0x00AC3DEB File Offset: 0x00AC1FEB
		public string PageKnowledge { get; protected set; }

		// Token: 0x1700A1A8 RID: 41384
		// (get) Token: 0x0601F574 RID: 128372 RVA: 0x00AC3DF4 File Offset: 0x00AC1FF4
		// (set) Token: 0x0601F575 RID: 128373 RVA: 0x00AC3DFC File Offset: 0x00AC1FFC
		public int NumItemsReturned { get; protected set; }

		// Token: 0x1700A1A9 RID: 41385
		// (get) Token: 0x0601F576 RID: 128374 RVA: 0x00AC3E05 File Offset: 0x00AC2005
		public virtual bool HasMoreData
		{
			get
			{
				return !string.IsNullOrEmpty(this.PageKnowledge);
			}
		}

		// Token: 0x0601F577 RID: 128375 RVA: 0x00AC3E15 File Offset: 0x00AC2015
		public virtual void InitializePageKnowledge(SPList list)
		{
		}

		// Token: 0x0601F578 RID: 128376 RVA: 0x00AC3E17 File Offset: 0x00AC2017
		public virtual void AddPageKnowledgeToQuery(SPQuery query)
		{
			throw new NotSupportedException("Invalid PageKnowledge Operation");
		}

		// Token: 0x0601F579 RID: 128377 RVA: 0x00AC3E23 File Offset: 0x00AC2023
		public virtual void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection)
		{
			throw new NotSupportedException("Invalid PageKnowledge Operation");
		}

		// Token: 0x0601F57A RID: 128378 RVA: 0x00AC3E2F File Offset: 0x00AC202F
		public virtual void AddPageKnowledgeToQuery(SPChangeQuery query)
		{
			throw new NotSupportedException("Invalid PageKnowledge Operation");
		}

		// Token: 0x0601F57B RID: 128379 RVA: 0x00AC3E3B File Offset: 0x00AC203B
		public virtual void ExtractPageKnowledgeFromResults(SPChangeToken lastChangeToken, int nItemsReturned, SPChangeToken actualChangeTokenFromQuery)
		{
			throw new NotSupportedException("Invalid PageKnowledge Operation");
		}

		// Token: 0x04019C1E RID: 105502
		private bool m_bIsFirstPage;

		// Token: 0x04019C1F RID: 105503
		protected int m_maxItemCount;
	}
}
