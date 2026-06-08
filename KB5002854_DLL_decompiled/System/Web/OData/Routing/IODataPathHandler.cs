using Microsoft.OData;

namespace System.Web.OData.Routing;

public interface IODataPathHandler
{
	ODataUrlKeyDelimiter UrlKeyDelimiter { get; set; }

	ODataPath Parse(string serviceRoot, string odataPath, IServiceProvider requestContainer);

	string Link(ODataPath path);
}
