using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Util;

public interface IPiiSearcher
{
	List<GenericPiiMatch> GetMatches(string input);
}
