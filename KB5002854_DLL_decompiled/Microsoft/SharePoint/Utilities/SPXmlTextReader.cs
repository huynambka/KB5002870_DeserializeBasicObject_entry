using System.Xml;

namespace Microsoft.SharePoint.Utilities;

internal class SPXmlTextReader : XmlTextReader
{
	private SPTextReader m_tr;

	private bool m_createdReader;

	private bool m_disposed;

	public SPXmlTextReader(SPTextReader tr)
		: base(tr)
	{
		base.DtdProcessing = DtdProcessing.Prohibit;
		m_tr = tr;
	}

	public SPXmlTextReader(SPChunkedStringBuffer buf)
		: this(new SPTextReader(buf))
	{
		base.DtdProcessing = DtdProcessing.Prohibit;
		m_createdReader = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (m_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (m_tr != null && m_createdReader)
			{
				m_tr.Dispose();
			}
			m_tr = null;
			m_disposed = true;
		}
		base.Dispose(disposing);
	}
}
