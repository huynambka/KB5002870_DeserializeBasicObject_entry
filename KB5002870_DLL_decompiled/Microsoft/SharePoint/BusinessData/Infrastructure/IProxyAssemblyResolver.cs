namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal interface IProxyAssemblyResolver
{
	string GetAssemblyBytesByName(string name);
}
