using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class SurgicalUrlPiiTag : PiiTag
{
	public List<string> QueryParamsToScrub { get; private set; }

	public SurgicalUrlPiiTag(string data, List<string> queryParamsToScrub)
		: base(PiiType.SurgicalUrl, data)
	{
		QueryParamsToScrub = queryParamsToScrub;
	}
}
