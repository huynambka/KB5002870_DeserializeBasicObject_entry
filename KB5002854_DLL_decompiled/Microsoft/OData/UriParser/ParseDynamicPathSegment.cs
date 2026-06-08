using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

public delegate ICollection<ODataPathSegment> ParseDynamicPathSegment(ODataPathSegment previous, string identifier, string parenthesisExpression);
