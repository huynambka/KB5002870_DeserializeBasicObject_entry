using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CrankLiteExptParams
{
	protected List<RunParameters> mRunParams;

	internal List<RunParameters> RunParams => mRunParams;

	internal CrankLiteExptParams()
	{
		mRunParams = new List<RunParameters>();
	}

	internal void CheckRankerXmlSyntax()
	{
		throw new NotImplementedException();
	}
}
