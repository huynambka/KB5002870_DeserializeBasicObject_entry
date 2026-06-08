using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPUpgradeLogSiteFile : SPUpgradeLogFileBase
{
	private SPUpgradeSiteSession m_SiteSession;

	private SPFile m_File;

	private SPUpgradeSiteSession SiteSession => m_SiteSession;

	private SPSite Site => SiteSession.Site;

	private SPFile File
	{
		get
		{
			if (m_File == null)
			{
				SPWeb rootWeb = Site.RootWeb;
				rootWeb.AllowUnsafeUpdates = true;
				m_File = rootWeb.GetFile(base.Name);
			}
			return m_File;
		}
	}

	protected override bool TimeToFlush
	{
		get
		{
			if (SiteSession.MaintenanceLogsEnsured)
			{
				return base.TimeToFlush;
			}
			return false;
		}
	}

	protected override Stream LogStream
	{
		get
		{
			if (m_LogStream == null)
			{
				if (File.CheckExists())
				{
					SPOpenBinaryOptions openOptions = SPOpenBinaryOptions.SkipVirusScan;
					m_LogStream = File.OpenBinaryStream(openOptions);
					m_LogStream.Seek(0L, SeekOrigin.End);
				}
				else
				{
					m_LogStream = new SPChunkedStream();
				}
			}
			return m_LogStream;
		}
	}

	public SPUpgradeLogSiteFile(Guid sessionId, string fileName, SPUpgradeSiteSession siteSession)
		: base(sessionId, fileName)
	{
		m_SiteSession = siteSession;
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	protected override void FlushInternal()
	{
		if (SiteSession.MaintenanceLogsEnsured)
		{
			base.FlushInternal();
			SPFileSaveBinaryParameters sPFileSaveBinaryParameters = new SPFileSaveBinaryParameters();
			sPFileSaveBinaryParameters.FileSizeToSave = -1L;
			try
			{
				File.SaveBinary(LogStream, sPFileSaveBinaryParameters);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2142739u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in flushing site upgrade log {0}: {1}", base.Name, ex.ToString());
				throw;
			}
		}
		ULS.SendTraceTag(2142740u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Attempted to flush site upgrade log {0} for site {1} without successfully provisioning maintenance log library -- skipping flush.", base.Name, SiteSession.Site.ToString());
	}
}
