using System;
using System.IO;

namespace Microsoft.SharePoint.Client;

public sealed class OpenBinarySucceededEventArgs : EventArgs
{
	private Stream m_stream;

	public Stream Stream => m_stream;

	internal OpenBinarySucceededEventArgs(Stream stream)
	{
		m_stream = stream;
	}
}
