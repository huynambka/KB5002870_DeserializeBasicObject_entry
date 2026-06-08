using System.Collections.Generic;
using System.Net.Http.Headers;

namespace System.Web.OData.Formatter;

public interface IETagHandler
{
	EntityTagHeaderValue CreateETag(IDictionary<string, object> properties);

	IDictionary<string, object> ParseETag(EntityTagHeaderValue etagHeaderValue);
}
