using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
internal sealed class RedirectException : ClientServiceException
{
	private string m_url;

	public string RedirectUrl => m_url;

	public override string Message => Resources.GetString("ClientRequestRedirect", RedirectUrl);

	public RedirectException(string url)
	{
		m_url = url;
		base.HResult = -2130575152;
	}

	private RedirectException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
