using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003478 RID: 13432
	internal sealed class ChangeLogPageKnowledge : PagingKnowledgeBase
	{
		// Token: 0x1700A1AF RID: 41391
		// (get) Token: 0x0601F591 RID: 128401 RVA: 0x00AC4148 File Offset: 0x00AC2348
		// (set) Token: 0x0601F592 RID: 128402 RVA: 0x00AC4150 File Offset: 0x00AC2350
		private SPChangeToken ChangeTokenBeforeRead { get; set; }

		// Token: 0x1700A1B0 RID: 41392
		// (get) Token: 0x0601F593 RID: 128403 RVA: 0x00AC4159 File Offset: 0x00AC2359
		// (set) Token: 0x0601F594 RID: 128404 RVA: 0x00AC4161 File Offset: 0x00AC2361
		public SPChangeToken ChangeTokenStart { get; private set; }

		// Token: 0x1700A1B1 RID: 41393
		// (get) Token: 0x0601F595 RID: 128405 RVA: 0x00AC416A File Offset: 0x00AC236A
		// (set) Token: 0x0601F596 RID: 128406 RVA: 0x00AC4172 File Offset: 0x00AC2372
		public SPChangeToken ChangeTokenEnd { get; private set; }

		// Token: 0x0601F597 RID: 128407 RVA: 0x00AC417B File Offset: 0x00AC237B
		public ChangeLogPageKnowledge()
			: this(null, null, 200)
		{
			base.IsFirstPage = true;
		}

		// Token: 0x0601F598 RID: 128408 RVA: 0x00AC4191 File Offset: 0x00AC2391
		public ChangeLogPageKnowledge(int maxItemCount)
			: this(null, null, maxItemCount)
		{
		}

		// Token: 0x0601F599 RID: 128409 RVA: 0x00AC419C File Offset: 0x00AC239C
		public ChangeLogPageKnowledge(SPChangeToken changeToken)
			: this(changeToken, null, 200)
		{
		}

		// Token: 0x0601F59A RID: 128410 RVA: 0x00AC41AB File Offset: 0x00AC23AB
		public ChangeLogPageKnowledge(SPChangeToken changeToken, int maxItemCount)
			: this(changeToken, null, maxItemCount)
		{
		}

		// Token: 0x0601F59B RID: 128411 RVA: 0x00AC41B8 File Offset: 0x00AC23B8
		public ChangeLogPageKnowledge(SPChangeToken changeToken, string pageToken, int maxItemCount)
		{
			base.IsFirstPage = true;
			SPChangeToken spchangeToken = changeToken;
			if (!string.IsNullOrEmpty(pageToken))
			{
				try
				{
					string[] array = new string[] { "Paged_CT=" };
					string[] array2 = pageToken.Split(array, StringSplitOptions.None);
					if (array2.Length != 2)
					{
						ULS.SendTraceTag(4485376U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge: Invalid PageToken");
						throw new SyncBadRequestException("Invalid PageToken");
					}
					base.IsFirstPage = false;
					this.ChangeTokenEnd = changeToken;
					spchangeToken = new SPChangeToken(array2[1]);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4485377U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge: Invalid PageToken: [{0}]", new object[] { pageToken });
					throw new SyncBadRequestException("Invalid PageToken", ex);
				}
			}
			this.ChangeTokenStart = spchangeToken;
			base.ChangeToken = changeToken;
			base.PageKnowledge = pageToken;
			base.MaxItemCount = maxItemCount;
			ULS.SendTraceTag(4215873U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ChangeLogPageKnowledge Input: PageToken - PageKnowledgeType:[{0}] ChangeTokenStart:[{1}] ChangeTokenEnd:[{2}] PageKnowledge:[{3}] MaxItemCount:[{4}]", new object[] { this.PageKnowledgeType, this.ChangeTokenStart, this.ChangeTokenEnd, base.PageKnowledge, base.MaxItemCount });
		}

		// Token: 0x1700A1B2 RID: 41394
		// (get) Token: 0x0601F59C RID: 128412 RVA: 0x00AC42F8 File Offset: 0x00AC24F8
		public override PagingKnowledgeType PageKnowledgeType
		{
			get
			{
				return PagingKnowledgeType.ChangeLogPaging;
			}
		}

		// Token: 0x0601F59D RID: 128413 RVA: 0x00AC42FB File Offset: 0x00AC24FB
		public override void InitializePageKnowledge(SPList list)
		{
			base.InitializePageKnowledge(list);
			if (this.ChangeTokenEnd == null && !list.ParentWeb.Site.ContentDatabase.SupportsReturnActualChangeTokenForChanges)
			{
				this.ChangeTokenBeforeRead = list.CurrentChangeToken;
			}
		}

		// Token: 0x0601F59E RID: 128414 RVA: 0x00AC4335 File Offset: 0x00AC2535
		public override void AddPageKnowledgeToQuery(SPChangeQuery query)
		{
			query.ChangeTokenStart = this.ChangeTokenStart;
			query.ChangeTokenEnd = this.ChangeTokenEnd;
			query.FetchLimit = (long)base.MaxItemCount;
		}

		// Token: 0x0601F59F RID: 128415 RVA: 0x00AC435C File Offset: 0x00AC255C
		public override void ExtractPageKnowledgeFromResults(SPChangeToken lastChangeToken, int nItemsReturned, SPChangeToken actualChangeTokenFromQuery)
		{
			bool flag = false;
			if (base.ChangeToken == null)
			{
				ULS.SendTraceTag(4485380U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge.ExtractPageKnowledgeFromResults: ChangeToken is null.");
				throw new NotSupportedException("Invalid ChangeLogPaging Operation");
			}
			if (this.ChangeTokenEnd == null)
			{
				base.ChangeToken = actualChangeTokenFromQuery ?? this.ChangeTokenBeforeRead;
			}
			if (lastChangeToken != null && lastChangeToken != base.ChangeToken)
			{
				this.ChangeTokenStart = lastChangeToken;
			}
			else
			{
				this.ChangeTokenStart = null;
				this.ChangeTokenEnd = null;
				flag = true;
			}
			if (this.ChangeTokenStart != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Paged_CT={0}", new object[] { this.ChangeTokenStart });
				base.PageKnowledge = text;
			}
			else
			{
				if (!flag)
				{
					ULS.SendTraceTag(4485381U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge.ExtractPageKnowledgeFromResults: Still Paging: Encountered Partial ChangeToken Info");
					throw new InvalidOperationException("LastPage Expected but not found");
				}
				base.PageKnowledge = null;
			}
			base.NumItemsReturned = nItemsReturned;
		}
	}
}
