using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CrankException : Exception
{
	internal CrankException(string msg)
		: base(msg)
	{
	}
}
