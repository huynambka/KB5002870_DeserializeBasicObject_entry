namespace Microsoft.SharePoint.WebControls;

internal interface ISSOProcessorProvider
{
	bool ProcessSSO(ref string domainName, ref string userName, ref string password);
}
