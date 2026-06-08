using System;

namespace Microsoft.Office.Server.Data.Sql;

internal class ValidationErrorEventArgs : EventArgs
{
	public ValidationError Error { get; private set; }

	public bool Ignore { get; set; }

	public ValidationErrorEventArgs(ValidationError error)
	{
		Error = error;
	}
}
