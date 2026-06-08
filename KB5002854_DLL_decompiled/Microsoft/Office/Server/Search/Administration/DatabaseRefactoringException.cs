using System;

namespace Microsoft.Office.Server.Search.Administration;

public class DatabaseRefactoringException : Exception
{
	public DatabaseRefactoringException(string message)
		: base(message)
	{
	}
}
