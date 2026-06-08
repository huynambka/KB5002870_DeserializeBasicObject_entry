using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class NeedSsoCredentialsException : Exception
{
	private string _url;

	public string GetCredsUrl => _url;

	public NeedSsoCredentialsException(string url)
		: base(url)
	{
		_url = url;
	}

	protected NeedSsoCredentialsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
