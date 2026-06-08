using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200092D RID: 2349
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPListItemLastModifiedDateCollection : SPBaseCollection
	{
		// Token: 0x060061A7 RID: 24999 RVA: 0x002E19E6 File Offset: 0x002DFBE6
		internal SPListItemLastModifiedDateCollection(SPWebApplication wa, SPListItemLastModifiedDateQuery lmq)
		{
			this.m_wa = wa;
			this.m_subscriptionId = lmq.SubscriptionId;
			this.m_rglm = lmq.LastModifiedArray;
		}

		// Token: 0x17001B88 RID: 7048
		// (get) Token: 0x060061A8 RID: 25000 RVA: 0x002E1A14 File Offset: 0x002DFC14
		internal override bool IsDirty
		{
			get
			{
				return this.m_fIsDirty;
			}
		}

		// Token: 0x17001B89 RID: 7049
		// (get) Token: 0x060061A9 RID: 25001 RVA: 0x002E1A1C File Offset: 0x002DFC1C
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.InitModifiedDateCollection();
				return this.m_rglm.Count;
			}
		}

		// Token: 0x060061AA RID: 25002 RVA: 0x002E1A30 File Offset: 0x002DFC30
		internal void InitModifiedDateCollection()
		{
			if (!this.m_fIsDirty)
			{
				return;
			}
			using (new SPMonitoredScope("InitModifiedDateCollection", (uint)(50 * this.m_rglm.Count * 2), new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(this.m_rglm.Count * 2)
			}))
			{
				this.QuerySiteCacheForDatabaseIds();
				this.m_rglm.Sort(new SPListItemLastModifiedDateCollection.Comparer());
				this.QueryContentDatabaseForModifiedDates();
				this.m_fIsDirty = false;
			}
		}

		// Token: 0x060061AB RID: 25003 RVA: 0x002E1AC0 File Offset: 0x002DFCC0
		private void QuerySiteCacheForDatabaseIds()
		{
			ULS.SendTraceTag(1442325U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "QuerySiteCacheForDatabaseIds() - processing {0} entries.", new object[] { this.m_rglm.Count });
			foreach (object obj in this.m_rglm)
			{
				SPListItemLastModifiedDate splistItemLastModifiedDate = (SPListItemLastModifiedDate)obj;
				Uri listRootFolderUrl = splistItemLastModifiedDate.ListRootFolderUrl;
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				Guid empty3 = Guid.Empty;
				Guid empty4 = Guid.Empty;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				splistItemLastModifiedDate.ClearResults();
				try
				{
					SPUrlZone spurlZone;
					string text5;
					Uri uri;
					SPSite.LookupSiteInfo(this.m_wa.Farm, false, false, ref listRootFolderUrl, out flag, out empty, out empty2, out empty3, out empty4, out spurlZone, out text5, out flag2, out flag4, out text, out text2, out text3, out text4, out uri);
					flag3 = true;
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(1442326U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LookupSiteInfo failed for {0}", new object[] { listRootFolderUrl });
				}
				if (this.m_subscriptionId != Guid.Empty && this.m_subscriptionId != empty4)
				{
					flag3 = false;
				}
				if (flag3)
				{
					splistItemLastModifiedDate.DatabaseId = empty2;
					splistItemLastModifiedDate.SiteId = empty3;
					splistItemLastModifiedDate.SubscriptionId = empty4;
				}
			}
		}

		// Token: 0x060061AC RID: 25004 RVA: 0x002E1C3C File Offset: 0x002DFE3C
		private void QueryContentDatabaseForModifiedDates()
		{
			if (this.m_rglm.Count <= 0)
			{
				return;
			}
			int i = 0;
			Guid guid = ((SPListItemLastModifiedDate)this.m_rglm[0]).DatabaseId;
			while (i < this.m_rglm.Count)
			{
				SPContentDatabase spcontentDatabase = this.m_wa.ContentDatabases[guid];
				bool flag = SPGlobal.Allow400CharacterFileNames && spcontentDatabase.Supports400CharFileNames;
				if (flag)
				{
					SPStoredProceduresContent.tvpLastItemModified400 tvpLastItemModified;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetLastItemModifiedDates400(out tvpLastItemModified))
					{
						while (i < this.m_rglm.Count)
						{
							SPListItemLastModifiedDate splistItemLastModifiedDate = (SPListItemLastModifiedDate)this.m_rglm[i];
							if (guid != splistItemLastModifiedDate.DatabaseId)
							{
								guid = splistItemLastModifiedDate.DatabaseId;
								break;
							}
							if (spcontentDatabase != null)
							{
								string text = SPEncode.UrlDecodeAsUrl(splistItemLastModifiedDate.ListRootFolderUrl.AbsolutePath);
								string text2;
								string text3;
								SPUtility.ServerUrlToStoreUrlComponents(text, out text2, out text3);
								if (text2.Length <= 400 && text3.Length <= 400)
								{
									tvpLastItemModified.Add(i, splistItemLastModifiedDate.SiteId, text2, text3);
								}
							}
							else if (guid != Guid.Empty)
							{
								ULS.SendTraceTag(20575311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Database {0} not found for {1}", new object[] { guid, splistItemLastModifiedDate.ListRootFolderUrl });
							}
							i++;
						}
						if (spcontentDatabase == null)
						{
							continue;
						}
						using (SqlDataReader sqlDataReader = spcontentDatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							for (;;)
							{
								if (!sqlDataReader.Read())
								{
									if (!sqlDataReader.NextResult())
									{
										break;
									}
								}
								else if (!sqlDataReader.IsDBNull(3))
								{
									int @int = sqlDataReader.GetInt32(0);
									((SPListItemLastModifiedDate)this.m_rglm[@int]).WebId = sqlDataReader.GetGuid(1);
									((SPListItemLastModifiedDate)this.m_rglm[@int]).ListId = sqlDataReader.GetGuid(2);
									((SPListItemLastModifiedDate)this.m_rglm[@int]).LastItemModifiedDate = new DateTime?(sqlDataReader.GetDateTime(3));
									((SPListItemLastModifiedDate)this.m_rglm[@int]).LastItemDeletedDate = new DateTime?(sqlDataReader.GetDateTime(4));
								}
							}
						}
						continue;
					}
				}
				SPStoredProceduresContent.tvpLastItemModified256Leaf tvpLastItemModified256Leaf;
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_GetLastItemModifiedDates256Leaf(out tvpLastItemModified256Leaf))
				{
					while (i < this.m_rglm.Count)
					{
						SPListItemLastModifiedDate splistItemLastModifiedDate2 = (SPListItemLastModifiedDate)this.m_rglm[i];
						if (guid != splistItemLastModifiedDate2.DatabaseId)
						{
							guid = splistItemLastModifiedDate2.DatabaseId;
							break;
						}
						if (spcontentDatabase != null)
						{
							string text4 = SPEncode.UrlDecodeAsUrl(splistItemLastModifiedDate2.ListRootFolderUrl.AbsolutePath);
							string text2;
							string text3;
							SPUtility.ServerUrlToStoreUrlComponents(text4, out text2, out text3);
							if (text2.Length <= 256 && text3.Length <= 260)
							{
								tvpLastItemModified256Leaf.Add(i, splistItemLastModifiedDate2.SiteId, text2, text3);
							}
						}
						else if (guid != Guid.Empty)
						{
							ULS.SendTraceTag(6104775U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Database {0} not found for {1}", new object[] { guid, splistItemLastModifiedDate2.ListRootFolderUrl });
						}
						i++;
					}
					if (!(spcontentDatabase == null))
					{
						using (SqlDataReader sqlDataReader2 = spcontentDatabase.SqlSession.ExecuteReader(spsqlCommand2))
						{
							for (;;)
							{
								if (!sqlDataReader2.Read())
								{
									if (!sqlDataReader2.NextResult())
									{
										break;
									}
								}
								else if (!sqlDataReader2.IsDBNull(3))
								{
									int int2 = sqlDataReader2.GetInt32(0);
									((SPListItemLastModifiedDate)this.m_rglm[int2]).WebId = sqlDataReader2.GetGuid(1);
									((SPListItemLastModifiedDate)this.m_rglm[int2]).ListId = sqlDataReader2.GetGuid(2);
									((SPListItemLastModifiedDate)this.m_rglm[int2]).LastItemModifiedDate = new DateTime?(sqlDataReader2.GetDateTime(3));
									((SPListItemLastModifiedDate)this.m_rglm[int2]).LastItemDeletedDate = new DateTime?(sqlDataReader2.GetDateTime(4));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060061AD RID: 25005 RVA: 0x002E20DC File Offset: 0x002E02DC
		internal override object ItemAtIndex(int rowIndex)
		{
			return this[rowIndex];
		}

		// Token: 0x17001B8A RID: 7050
		public SPListItemLastModifiedDate this[int iIndex]
		{
			get
			{
				this.InitModifiedDateCollection();
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException("iIndex");
				}
				return (SPListItemLastModifiedDate)this.m_rglm[iIndex];
			}
		}

		// Token: 0x060061AF RID: 25007 RVA: 0x002E2116 File Offset: 0x002E0316
		internal override void Undirty()
		{
			this.InitModifiedDateCollection();
		}

		// Token: 0x04003A50 RID: 14928
		private SPWebApplication m_wa;

		// Token: 0x04003A51 RID: 14929
		private Guid m_subscriptionId;

		// Token: 0x04003A52 RID: 14930
		private ArrayList m_rglm;

		// Token: 0x04003A53 RID: 14931
		private bool m_fIsDirty = true;

		// Token: 0x0200092E RID: 2350
		private enum RowSetColumns
		{
			// Token: 0x04003A55 RID: 14933
			Min,
			// Token: 0x04003A56 RID: 14934
			ArrayIndex = 0,
			// Token: 0x04003A57 RID: 14935
			WebId,
			// Token: 0x04003A58 RID: 14936
			ListId,
			// Token: 0x04003A59 RID: 14937
			Modified,
			// Token: 0x04003A5A RID: 14938
			LastDeleted,
			// Token: 0x04003A5B RID: 14939
			Max
		}

		// Token: 0x0200092F RID: 2351
		private class Comparer : Comparer<SPListItemLastModifiedDate>
		{
			// Token: 0x060061B0 RID: 25008 RVA: 0x002E211E File Offset: 0x002E031E
			internal Comparer()
			{
			}

			// Token: 0x060061B1 RID: 25009 RVA: 0x002E2128 File Offset: 0x002E0328
			public override int Compare(SPListItemLastModifiedDate lm1, SPListItemLastModifiedDate lm2)
			{
				return string.Compare(lm1.DatabaseId.ToString() + lm1.SiteId.ToString() + lm1.ListRootFolderUrl.OriginalString, lm2.DatabaseId.ToString() + lm2.SiteId.ToString() + lm2.ListRootFolderUrl.OriginalString, StringComparison.Ordinal);
			}
		}
	}
}
