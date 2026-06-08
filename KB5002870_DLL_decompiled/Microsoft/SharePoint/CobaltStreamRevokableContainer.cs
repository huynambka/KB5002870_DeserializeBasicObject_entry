using System;

namespace Microsoft.SharePoint;

internal class CobaltStreamRevokableContainer : IDisposable
{
	private bool m_disposed;

	public bool OwnsCobaltStream { get; private set; }

	public CobaltStream CobaltStream { get; private set; }

	public CobaltStreamRevokableContainer(CobaltStream cobaltStream)
	{
		CobaltStream = cobaltStream;
		OwnsCobaltStream = true;
	}

	public void RevokeOwnership()
	{
		OwnsCobaltStream = false;
	}

	public void Dispose()
	{
		if (!m_disposed && OwnsCobaltStream)
		{
			CobaltStream.Dispose();
		}
		m_disposed = true;
	}
}
