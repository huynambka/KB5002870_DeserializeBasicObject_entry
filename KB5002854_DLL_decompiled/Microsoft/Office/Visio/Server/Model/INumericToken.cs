using System;

namespace Microsoft.Office.Visio.Server.Model;

internal interface INumericToken : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	double NumericValue { get; }
}
