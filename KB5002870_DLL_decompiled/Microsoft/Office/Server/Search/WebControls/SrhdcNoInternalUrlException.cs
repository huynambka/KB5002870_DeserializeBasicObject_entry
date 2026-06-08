using System;

namespace Microsoft.Office.Server.Search.WebControls;

internal class SrhdcNoInternalUrlException : SrhdcException
{
	public SrhdcNoInternalUrlException(Exception innerException)
		: base(innerException.Message, innerException, 0)
	{
	}
}
