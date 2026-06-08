using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPLinkCollectionPair
{
	private SPWeb m_web;

	private string m_url;

	private SPLinkCollection m_lcForward;

	private SPLinkCollection m_lcBackward;

	internal SPLinkCollection ForwardLinks => m_lcForward;

	internal SPLinkCollection BackwardLinks => m_lcBackward;

	internal SPLinkCollectionPair(SPWeb web, string url)
	{
		m_web = web;
		m_url = url;
		m_lcForward = new SPLinkCollection(this);
		m_lcBackward = new SPLinkCollection(this);
	}

	internal void EnsureLinkInfo()
	{
		SP2DSafeArrayWriter sP2DSafeArrayWriter = new SP2DSafeArrayWriter();
		SP2DSafeArrayWriter sP2DSafeArrayWriter2 = new SP2DSafeArrayWriter();
		if (!string.IsNullOrEmpty(m_url))
		{
			m_web.Request.GetLinkInfo(m_web.Url, m_url, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter, (ISP2DSafeArrayWriter)(object)sP2DSafeArrayWriter2);
		}
		m_lcForward.SetLinkInfo(m_web, sP2DSafeArrayWriter.DataArray, sP2DSafeArrayWriter.RowCount);
		m_lcBackward.SetLinkInfo(m_web, sP2DSafeArrayWriter2.DataArray, sP2DSafeArrayWriter2.RowCount);
	}

	internal void Dirty()
	{
		m_lcForward.Dirty();
		m_lcBackward.Dirty();
	}
}
