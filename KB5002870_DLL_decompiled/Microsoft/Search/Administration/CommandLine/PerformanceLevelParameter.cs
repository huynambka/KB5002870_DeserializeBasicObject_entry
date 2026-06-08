using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class PerformanceLevelParameter : Parameter
{
	internal SearchPerformanceLevel PerformanceLevel => (SearchPerformanceLevel)Enum.Parse(typeof(SearchPerformanceLevel), GetValue(), ignoreCase: true);

	internal PerformanceLevelParameter()
		: base("farmperformancelevel", new Field(null, required: false), new RegexValidator("^reduced$|^partlyreduced$|^maximum$"))
	{
	}
}
