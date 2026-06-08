using System;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class MsodsTenantIdGetterException : Exception
{
	public MsodsTenantIdGetterException()
	{
	}

	public MsodsTenantIdGetterException(string message)
		: base(message)
	{
	}

	public MsodsTenantIdGetterException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
