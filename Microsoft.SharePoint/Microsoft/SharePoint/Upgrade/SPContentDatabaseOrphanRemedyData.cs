using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200306D RID: 12397
	internal sealed class SPContentDatabaseOrphanRemedyData
	{
		// Token: 0x17009A53 RID: 39507
		// (get) Token: 0x0601DFB3 RID: 122803 RVA: 0x00A598FA File Offset: 0x00A57AFA
		// (set) Token: 0x0601DFB4 RID: 122804 RVA: 0x00A59902 File Offset: 0x00A57B02
		internal SPContentDatabaseTestResultRemedy RemedyAction
		{
			get
			{
				return this.m_remedyAction;
			}
			set
			{
				this.m_remedyAction = value;
			}
		}

		// Token: 0x17009A54 RID: 39508
		// (get) Token: 0x0601DFB5 RID: 122805 RVA: 0x00A5990B File Offset: 0x00A57B0B
		// (set) Token: 0x0601DFB6 RID: 122806 RVA: 0x00A59913 File Offset: 0x00A57B13
		internal Guid DatabaseId { get; set; }

		// Token: 0x17009A55 RID: 39509
		// (get) Token: 0x0601DFB7 RID: 122807 RVA: 0x00A5991C File Offset: 0x00A57B1C
		// (set) Token: 0x0601DFB8 RID: 122808 RVA: 0x00A59924 File Offset: 0x00A57B24
		internal Guid SiteId { get; set; }

		// Token: 0x17009A56 RID: 39510
		// (get) Token: 0x0601DFB9 RID: 122809 RVA: 0x00A5992D File Offset: 0x00A57B2D
		// (set) Token: 0x0601DFBA RID: 122810 RVA: 0x00A59935 File Offset: 0x00A57B35
		internal Guid SiteIdOther { get; set; }

		// Token: 0x17009A57 RID: 39511
		// (get) Token: 0x0601DFBB RID: 122811 RVA: 0x00A5993E File Offset: 0x00A57B3E
		// (set) Token: 0x0601DFBC RID: 122812 RVA: 0x00A59946 File Offset: 0x00A57B46
		internal string Path { get; set; }

		// Token: 0x17009A58 RID: 39512
		// (get) Token: 0x0601DFBD RID: 122813 RVA: 0x00A5994F File Offset: 0x00A57B4F
		// (set) Token: 0x0601DFBE RID: 122814 RVA: 0x00A59957 File Offset: 0x00A57B57
		internal int HoursSinceRowAdded { get; set; }

		// Token: 0x17009A59 RID: 39513
		// (get) Token: 0x0601DFBF RID: 122815 RVA: 0x00A59960 File Offset: 0x00A57B60
		internal bool OkToRemedy
		{
			get
			{
				return this.HoursSinceRowAdded > 24;
			}
		}

		// Token: 0x0601DFC0 RID: 122816 RVA: 0x00A5996C File Offset: 0x00A57B6C
		private bool EnableImprovedExistenceCheck()
		{
			return !SPKillSwitch.IsActivated(SPContentDatabaseOrphanRemedyData.s_ksImprovedExistenceCheck, "03/14/2017", "SNAP_ImprovedOrphanDetection");
		}

		// Token: 0x0601DFC1 RID: 122817 RVA: 0x00A59988 File Offset: 0x00A57B88
		internal bool ConfirmOrphanDeleteStatus(Guid dbIdCurrent, SPLog log)
		{
			if (this.SiteIdOther == Guid.Empty)
			{
				return false;
			}
			if (this.EnableImprovedExistenceCheck() && this.CheckSiteExists(dbIdCurrent, log))
			{
				return false;
			}
			bool flag = false;
			try
			{
				using (SPSite spsite = new SPSite(this.SiteIdOther, SPUserToken.SystemAccount))
				{
					SPSite.InvalidateCacheEntry(new Uri(spsite.Url), spsite.ID);
				}
				using (SPSite spsite2 = new SPSite(this.SiteIdOther, SPUserToken.SystemAccount))
				{
					SPSite.BitField flags = spsite2.Flags;
					if (this.SiteIdOther != this.SiteId)
					{
						flag = true;
					}
					else if (spsite2.ContentDatabase.Id != dbIdCurrent)
					{
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				if (log != null)
				{
					log.ErrorTag(6066386U, string.Format(CultureInfo.InvariantCulture, "Exception while verifying other site existence. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[]
					{
						this.SiteIdOther.ToString(),
						this.Path,
						ex.ToString()
					}));
				}
			}
			return flag;
		}

		// Token: 0x0601DFC2 RID: 122818 RVA: 0x00A59AC8 File Offset: 0x00A57CC8
		internal bool CheckSiteExists(Guid dbIdCurrent, SPLog log)
		{
			bool flag = false;
			try
			{
				using (SPSite spsite = new SPSite(this.SiteId, SPUserToken.SystemAccount))
				{
					SPSite.InvalidateCacheEntry(new Uri(spsite.Url), spsite.ID);
				}
				using (SPSite spsite2 = new SPSite(this.SiteId, SPUserToken.SystemAccount))
				{
					SPSite.BitField flags = spsite2.Flags;
					if (flags != (SPSite.BitField)4294967295U && spsite2.ContentDatabaseId == dbIdCurrent)
					{
						flag = true;
					}
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (DirectoryNotFoundException)
			{
			}
			catch (Exception ex)
			{
				flag = true;
				if (log != null)
				{
					log.ErrorTag(24991520U, string.Format(CultureInfo.InvariantCulture, "Unexpected exception while verifying orphan site existence. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[]
					{
						this.SiteIdOther.ToString(),
						this.Path,
						ex.ToString()
					}));
				}
			}
			if (log != null)
			{
				log.DebugTag(24991521U, string.Format(CultureInfo.InvariantCulture, "Site was flagged as an orphan. Verifying Site: (Id = [{0}], Url = [{1}]) Exists: {2}", new object[]
				{
					this.SiteId.ToString(),
					this.Path,
					flag.ToString()
				}));
			}
			return flag;
		}

		// Token: 0x04019145 RID: 102725
		private SPContentDatabaseTestResultRemedy m_remedyAction;

		// Token: 0x04019146 RID: 102726
		private static Guid s_ksImprovedExistenceCheck = new Guid("5F532F44-B40B-42B7-9994-0858BB76A52F");
	}
}
