using System;

namespace Microsoft.Office.Server.Search.Utilities;

[Serializable]
public class RealmLookupException : Exception
{
	public RealmLookupException()
	{
	}

	public RealmLookupException(string message)
		: base(message)
	{
	}

	public RealmLookupException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
