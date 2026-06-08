using System;

namespace Microsoft.Office.Visio.Server.Model;

internal interface ValueToken : FormulaToken, IEquatable<FormulaToken>
{
	object GetTokenValue(EntryContext context);
}
