using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class CoffinException : Exception
{
	internal CoffinException(string msg)
		: base(msg)
	{
	}
}
