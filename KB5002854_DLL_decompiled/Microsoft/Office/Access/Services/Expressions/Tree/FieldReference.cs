using System.Data;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class FieldReference : Identifier
{
	public FieldReference(string name, SqlDbType sqlType)
		: base(name, sqlType)
	{
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = null;
		return false;
	}
}
