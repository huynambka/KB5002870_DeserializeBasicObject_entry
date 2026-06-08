using System;

namespace Microsoft.Office.Visio.Server.Model;

internal interface ISerializableToken : FormulaToken, IEquatable<FormulaToken>
{
	int GetByteCount();

	int GetRefCount();

	void ToBuffer(BasicBuffer buffer, BufferPosition position);
}
