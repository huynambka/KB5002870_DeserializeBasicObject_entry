using System.Data;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal class Parameter : Identifier
{
	public Parameter(string name, SqlDbType sqlType)
		: base(name, sqlType)
	{
	}
}
