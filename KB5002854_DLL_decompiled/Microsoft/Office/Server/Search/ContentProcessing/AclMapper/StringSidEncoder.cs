namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class StringSidEncoder : ISidEncoder
{
	public string EncodeSid(string sid)
	{
		return sid;
	}
}
