using System.Data;

namespace Microsoft.Office.Access.Services.Expressions.Tree;

internal abstract class Identifier : TreeNode
{
	public string Name { get; protected set; }

	public SqlDbType SqlType { get; private set; }

	public string WidthString { get; set; }

	public Identifier(SqlDbType sqlType)
	{
		SqlType = sqlType;
	}

	public Identifier(string name, SqlDbType sqlType)
		: this(sqlType)
	{
		Name = name;
	}

	public override bool TryPreEvaluateLiteral(out object value)
	{
		value = null;
		return false;
	}
}
