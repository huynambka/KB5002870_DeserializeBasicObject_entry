using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class WSSTransferMetadata
{
	private ArrayList m_wssList;

	internal ArrayList WSSLists => m_wssList;

	internal WSSTransferMetadata()
	{
		m_wssList = new ArrayList();
	}

	internal void AddWssList(WSSListMetadata wssListMetadata)
	{
		m_wssList.Add(wssListMetadata);
	}
}
