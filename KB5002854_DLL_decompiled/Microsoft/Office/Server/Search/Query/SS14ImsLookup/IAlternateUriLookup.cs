using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

public interface IAlternateUriLookup
{
	string LookupAlternateUri(string uriPath, SPUrlZone zone);
}
