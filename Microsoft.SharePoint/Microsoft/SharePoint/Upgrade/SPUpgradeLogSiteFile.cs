using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003081 RID: 12417
	internal class SPUpgradeLogSiteFile : SPUpgradeLogFileBase
	{
		// Token: 0x0601E058 RID: 122968 RVA: 0x00A60103 File Offset: 0x00A5E303
		public SPUpgradeLogSiteFile(Guid sessionId, string fileName, SPUpgradeSiteSession siteSession)
			: base(sessionId, fileName)
		{
			this.m_SiteSession = siteSession;
		}

		// Token: 0x17009A79 RID: 39545
		// (get) Token: 0x0601E059 RID: 122969 RVA: 0x00A60114 File Offset: 0x00A5E314
		private SPUpgradeSiteSession SiteSession
		{
			get
			{
				return this.m_SiteSession;
			}
		}

		// Token: 0x17009A7A RID: 39546
		// (get) Token: 0x0601E05A RID: 122970 RVA: 0x00A6011C File Offset: 0x00A5E31C
		private SPSite Site
		{
			get
			{
				return this.SiteSession.Site;
			}
		}

		// Token: 0x17009A7B RID: 39547
		// (get) Token: 0x0601E05B RID: 122971 RVA: 0x00A6012C File Offset: 0x00A5E32C
		private SPFile File
		{
			get
			{
				if (this.m_File == null)
				{
					SPWeb rootWeb = this.Site.RootWeb;
					rootWeb.AllowUnsafeUpdates = true;
					this.m_File = rootWeb.GetFile(base.Name);
				}
				return this.m_File;
			}
		}

		// Token: 0x0601E05C RID: 122972 RVA: 0x00A6016C File Offset: 0x00A5E36C
		public override void Dispose()
		{
			base.Dispose();
		}

		// Token: 0x17009A7C RID: 39548
		// (get) Token: 0x0601E05D RID: 122973 RVA: 0x00A60174 File Offset: 0x00A5E374
		protected override bool TimeToFlush
		{
			get
			{
				return this.SiteSession.MaintenanceLogsEnsured && base.TimeToFlush;
			}
		}

		// Token: 0x0601E05E RID: 122974 RVA: 0x00A6018C File Offset: 0x00A5E38C
		protected override void FlushInternal()
		{
			if (this.SiteSession.MaintenanceLogsEnsured)
			{
				base.FlushInternal();
				SPFileSaveBinaryParameters spfileSaveBinaryParameters = new SPFileSaveBinaryParameters();
				spfileSaveBinaryParameters.FileSizeToSave = -1L;
				try
				{
					this.File.SaveBinary(this.LogStream, spfileSaveBinaryParameters);
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2142739U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in flushing site upgrade log {0}: {1}", new object[]
					{
						base.Name,
						ex.ToString()
					});
					throw;
				}
			}
			ULS.SendTraceTag(2142740U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Attempted to flush site upgrade log {0} for site {1} without successfully provisioning maintenance log library -- skipping flush.", new object[]
			{
				base.Name,
				this.SiteSession.Site.ToString()
			});
		}

		// Token: 0x17009A7D RID: 39549
		// (get) Token: 0x0601E05F RID: 122975 RVA: 0x00A6024C File Offset: 0x00A5E44C
		protected override Stream LogStream
		{
			get
			{
				if (this.m_LogStream == null)
				{
					if (this.File.CheckExists())
					{
						SPOpenBinaryOptions spopenBinaryOptions = SPOpenBinaryOptions.SkipVirusScan;
						this.m_LogStream = this.File.OpenBinaryStream(spopenBinaryOptions);
						this.m_LogStream.Seek(0L, SeekOrigin.End);
					}
					else
					{
						this.m_LogStream = new SPChunkedStream();
					}
				}
				return this.m_LogStream;
			}
		}

		// Token: 0x04019189 RID: 102793
		private SPUpgradeSiteSession m_SiteSession;

		// Token: 0x0401918A RID: 102794
		private SPFile m_File;
	}
}
