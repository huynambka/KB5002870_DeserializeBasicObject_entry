using System;

namespace Microsoft.SharePoint;

internal class SPAttachment
{
	internal const string ATTACHMENTS_FOLDERNAME = "Attachments";

	private Guid m_guidROWID;

	private SPResourcePath m_strFileName;

	private byte[] m_data;

	internal SPResourcePath FileName => m_strFileName;

	internal Guid ROWID => m_guidROWID;

	internal byte[] Data => m_data;

	internal SPAttachment(byte[] byteROWID, SPResourcePath FileName, byte[] data)
	{
		if (byteROWID == null)
		{
			m_guidROWID = Guid.Empty;
		}
		else
		{
			m_guidROWID = new Guid(byteROWID);
		}
		m_strFileName = FileName;
		m_data = data;
	}
}
