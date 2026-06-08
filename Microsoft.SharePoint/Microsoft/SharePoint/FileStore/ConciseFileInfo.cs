using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore
{
	// Token: 0x020010C4 RID: 4292
	internal abstract class ConciseFileInfo
	{
		// Token: 0x0600ACC3 RID: 44227 RVA: 0x00458521 File Offset: 0x00456721
		public static ConciseFileInfo Get(SPFile spFile)
		{
			return new ConciseFileInfoFromSPFile(spFile);
		}

		// Token: 0x0600ACC4 RID: 44228 RVA: 0x00458529 File Offset: 0x00456729
		public static ConciseFileInfo Get(SqlSession sqlSession, ref SPFileInfo spFileInfo)
		{
			return new ConciseFileInfoFromSPFileInfo(sqlSession, ref spFileInfo);
		}

		// Token: 0x0600ACC5 RID: 44229 RVA: 0x00458532 File Offset: 0x00456732
		protected ConciseFileInfo(SqlSession sqlSession, Guid contentDatabaseId, Guid siteId, Guid docId, bool siteHasSiteKeyEnabled)
		{
			this.SqlSession = sqlSession;
			this.ContentDatabaseId = contentDatabaseId;
			this.SiteId = siteId;
			this.DocId = docId;
			this.SiteHasSiteKeyEnabled = siteHasSiteKeyEnabled;
		}

		// Token: 0x17003432 RID: 13362
		// (get) Token: 0x0600ACC6 RID: 44230 RVA: 0x0045855F File Offset: 0x0045675F
		// (set) Token: 0x0600ACC7 RID: 44231 RVA: 0x00458567 File Offset: 0x00456767
		public SqlSession SqlSession { get; private set; }

		// Token: 0x17003433 RID: 13363
		// (get) Token: 0x0600ACC8 RID: 44232 RVA: 0x00458570 File Offset: 0x00456770
		// (set) Token: 0x0600ACC9 RID: 44233 RVA: 0x00458578 File Offset: 0x00456778
		public Guid ContentDatabaseId { get; private set; }

		// Token: 0x17003434 RID: 13364
		// (get) Token: 0x0600ACCA RID: 44234 RVA: 0x00458581 File Offset: 0x00456781
		// (set) Token: 0x0600ACCB RID: 44235 RVA: 0x00458589 File Offset: 0x00456789
		public Guid SiteId { get; private set; }

		// Token: 0x17003435 RID: 13365
		// (get) Token: 0x0600ACCC RID: 44236 RVA: 0x00458592 File Offset: 0x00456792
		// (set) Token: 0x0600ACCD RID: 44237 RVA: 0x0045859A File Offset: 0x0045679A
		public Guid DocId { get; private set; }

		// Token: 0x17003436 RID: 13366
		// (get) Token: 0x0600ACCE RID: 44238 RVA: 0x004585A3 File Offset: 0x004567A3
		internal SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return SPRbsCollectionId.Invalid;
			}
		}

		// Token: 0x17003437 RID: 13367
		// (get) Token: 0x0600ACCF RID: 44239 RVA: 0x004585AA File Offset: 0x004567AA
		// (set) Token: 0x0600ACD0 RID: 44240 RVA: 0x004585B2 File Offset: 0x004567B2
		public bool SiteHasSiteKeyEnabled { get; private set; }

		// Token: 0x0600ACD1 RID: 44241
		public abstract ConciseFileStateInfo GetConciseFileStateInfo(PartitionDefinition partition);
	}
}
