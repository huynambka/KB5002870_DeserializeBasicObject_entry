using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003432 RID: 13362
	internal class ChunkedQueryOptions
	{
		// Token: 0x1700A09F RID: 41119
		// (get) Token: 0x0601F2BF RID: 127679 RVA: 0x00AB8816 File Offset: 0x00AB6A16
		// (set) Token: 0x0601F2C0 RID: 127680 RVA: 0x00AB881E File Offset: 0x00AB6A1E
		public bool RecursiveAll
		{
			get
			{
				return this.m_bRecursiveAll;
			}
			set
			{
				this.m_bRecursiveAll = value;
			}
		}

		// Token: 0x1700A0A0 RID: 41120
		// (get) Token: 0x0601F2C1 RID: 127681 RVA: 0x00AB8827 File Offset: 0x00AB6A27
		// (set) Token: 0x0601F2C2 RID: 127682 RVA: 0x00AB882F File Offset: 0x00AB6A2F
		public bool ParsableFilesOnly { get; set; }

		// Token: 0x0601F2C3 RID: 127683 RVA: 0x00AB8838 File Offset: 0x00AB6A38
		public ChunkedQueryOptions(ISyncView view)
			: this(view, null)
		{
		}

		// Token: 0x0601F2C4 RID: 127684 RVA: 0x00AB8842 File Offset: 0x00AB6A42
		public ChunkedQueryOptions(ISyncView view, IPagingKnowledge pageKnowledge)
		{
			this.m_syncView = view;
			this.m_pageKnowledge = pageKnowledge;
		}

		// Token: 0x1700A0A1 RID: 41121
		// (get) Token: 0x0601F2C5 RID: 127685 RVA: 0x00AB885F File Offset: 0x00AB6A5F
		public bool CanUseInternalPaging
		{
			get
			{
				return this.m_pageKnowledge == null;
			}
		}

		// Token: 0x0601F2C6 RID: 127686 RVA: 0x00AB886C File Offset: 0x00AB6A6C
		public SPQuery GetSPQuery(string camlQuery, SPQuery.SPQueryOpt queryOpt, SPFolder folder)
		{
			SPQuery spquery = new SPQuery();
			if (this.m_bRecursiveAll)
			{
				spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			}
			spquery.ViewFields = this.m_syncView.ViewFieldsXml;
			spquery.ViewFieldsOnly = SyncUtils.EnableViewFieldsOnly;
			spquery.Query = camlQuery;
			spquery.QueryOpt = queryOpt;
			spquery.QueryThrottleMode = SPQueryThrottleOption.Strict;
			spquery.Folder = folder;
			if (this.ParsableFilesOnly)
			{
				spquery.AllowIncrementalResults = true;
			}
			if (this.m_pageKnowledge != null)
			{
				this.m_pageKnowledge.AddPageKnowledgeToQuery(spquery);
			}
			return spquery;
		}

		// Token: 0x0601F2C7 RID: 127687 RVA: 0x00AB88EE File Offset: 0x00AB6AEE
		internal void OnAfterQueryExecuted(SPListItemCollection itemCollection)
		{
			if (this.m_pageKnowledge != null)
			{
				this.m_pageKnowledge.ExtractPageKnowledgeFromResults(itemCollection);
			}
		}

		// Token: 0x04019A77 RID: 105079
		private bool m_bRecursiveAll = true;

		// Token: 0x04019A78 RID: 105080
		private ISyncView m_syncView;

		// Token: 0x04019A79 RID: 105081
		private IPagingKnowledge m_pageKnowledge;
	}
}
