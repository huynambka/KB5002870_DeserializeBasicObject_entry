using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPUpgradeLogFile : SPUpgradeLogFileBase
{
	private FileInfo m_fileInfo;

	private FileInfo Info
	{
		get
		{
			if (m_fileInfo == null)
			{
				SecurityContext.RunAsProcess(delegate
				{
					m_fileInfo = new FileInfo(base.Name);
					base.HadData = base.HadData || (m_fileInfo.Exists && m_fileInfo.Length > 0);
				});
			}
			return m_fileInfo;
		}
	}

	protected override Stream LogStream
	{
		get
		{
			if (m_LogStream == null)
			{
				SecurityContext.RunAsProcess(delegate
				{
					m_LogStream = Info.Open(FileMode.Append, FileAccess.Write, FileShare.Read);
				});
			}
			return m_LogStream;
		}
	}

	public SPUpgradeLogFile(Guid sessionId, string fileName)
		: base(sessionId, fileName)
	{
		m_fileInfo = null;
	}
}
