using System;

namespace Microsoft.Office.Visio.Server.Model;

internal interface ILValueToken : ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	FormulaToken CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options = ConvertOptions.EvaluateFormula);
}
