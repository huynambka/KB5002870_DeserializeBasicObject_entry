using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class NeedHybridSsoCredentialsException : Exception
{
	private string _url;

	public string GetCredsUrl => _url;

	public NeedHybridSsoCredentialsException(string url)
		: base(url)
	{
		_url = url;
	}

	protected NeedHybridSsoCredentialsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
