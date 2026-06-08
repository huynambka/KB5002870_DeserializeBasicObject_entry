using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class DocumentSessionServiceAccessDeniedWhenStoringTheTruthException : IStorageException
{
	public DocumentSessionServiceAccessDeniedWhenStoringTheTruthException(string s)
		: base(s)
	{
	}

	public DocumentSessionServiceAccessDeniedWhenStoringTheTruthException(string s, Exception inner)
		: base(s, inner)
	{
	}
}
