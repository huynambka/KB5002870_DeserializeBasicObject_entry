using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Utilities;

internal class SPXmlTextWriter : XmlTextWriter
{
	private SPTextWriter m_tw;

	private bool m_createdWriter;

	private bool m_disposed;

	internal SPChunkedStringBuffer Buffer => m_tw.Buffer;

	public SPXmlTextWriter(SPTextWriter tw)
		: base(tw)
	{
		m_tw = tw;
	}

	public SPXmlTextWriter(SPChunkedStringBuffer buf)
		: this(new SPTextWriter(buf, CultureInfo.InvariantCulture))
	{
		m_createdWriter = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (m_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (m_tw != null && m_createdWriter)
			{
				m_tw.Dispose();
			}
			m_tw = null;
			m_disposed = true;
		}
		base.Dispose(disposing);
	}

	public void WriteRawUtf16String(IntPtr pData, int nLength)
	{
		m_tw.WriteUtf16String(pData, nLength);
	}
}
