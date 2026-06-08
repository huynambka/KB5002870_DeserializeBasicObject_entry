using System;

namespace Microsoft.Office.Visio.Server.Model;

internal interface FormulaToken : IEquatable<FormulaToken>
{
	TokenType TokenType { get; }

	Unit Unit { get; }

	string ToString(EntryContext context);
}
