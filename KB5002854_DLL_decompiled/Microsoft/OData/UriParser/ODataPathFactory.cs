using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal static class ODataPathFactory
{
	internal static ODataPath BindPath(ICollection<string> segments, ODataUriParserConfiguration configuration)
	{
		ODataPathParser oDataPathParser = new ODataPathParser(configuration);
		IList<ODataPathSegment> segments2 = oDataPathParser.ParsePath(segments);
		return new ODataPath(segments2);
	}
}
