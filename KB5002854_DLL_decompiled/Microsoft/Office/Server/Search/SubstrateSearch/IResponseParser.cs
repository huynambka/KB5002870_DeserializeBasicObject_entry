using Microsoft.Office.Server.Search.Query;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public interface IResponseParser
{
	ResultTableCollection MapResponse(JToken responseToken);
}
