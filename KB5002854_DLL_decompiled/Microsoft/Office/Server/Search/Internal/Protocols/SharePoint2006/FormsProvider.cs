namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class FormsProvider
{
	private string host;

	private string provider;

	public FormsProvider(string strHost, string strProvider)
	{
		host = strHost;
		provider = strProvider;
	}

	public override int GetHashCode()
	{
		long num = host.GetHashCode() + provider.GetHashCode();
		return (int)num / 2;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FormsProvider formsProvider))
		{
			return false;
		}
		if (host == formsProvider.host)
		{
			return provider == formsProvider.provider;
		}
		return false;
	}
}
