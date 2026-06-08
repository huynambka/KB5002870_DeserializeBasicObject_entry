using System;
using System.IO;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPFileSlim
{
	private Guid m_siteId;

	private Guid m_docId;

	private string m_fileUrl;

	private SPFileLevel m_level;

	private int m_histVer;

	private string m_databaseName;

	internal string DatabaseName => m_databaseName;

	internal Guid SiteId => m_siteId;

	internal Guid DocId => m_docId;

	internal SPFileLevel Level => m_level;

	internal int HistVersion => m_histVer;

	[PoundPercentUnsafe(ID = "777b5f11-a87f-4d10-b575-ac01ded2de6e", AlternateNotImplemented = true)]
	internal string ServerRelativeUrl => m_fileUrl;

	internal SPFileSlim(string databaseName, Guid siteId, Guid docId, string fileUrl, SPFileLevel level, int histVersion)
	{
		m_databaseName = databaseName;
		m_siteId = siteId;
		m_docId = docId;
		m_fileUrl = fileUrl;
		m_level = level;
		m_histVer = histVersion;
	}

	public Stream OpenBinaryStream(OpenBinaryFlags options)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPVirusCheckStatus virusStatus;
		string virusMessage;
		return SPFile.GetAnyFileStream(m_siteId, m_fileUrl, m_docId, (byte)m_level, m_histVer, options, throwOnVirusFound: false, out virusStatus, out virusMessage);
	}
}
