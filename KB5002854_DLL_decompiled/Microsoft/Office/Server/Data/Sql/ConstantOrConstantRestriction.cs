using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Server.Data.Sql;

[Serializable]
internal class ConstantOrConstantRestriction : Restriction
{
	[NonSerialized]
	private bool m_shouldUseInIndexSeek;

	private string[] m_constants;

	public bool ShouldUseInIndexSeek
	{
		get
		{
			return m_shouldUseInIndexSeek;
		}
		set
		{
			m_shouldUseInIndexSeek = value;
		}
	}

	public ConstantOrConstantRestriction(string column, string constant1, params string[] constant2)
		: base(column)
	{
		SetConstants(constant1, constant2);
	}

	public void SetConstants(string constant1, params string[] constant2)
	{
		checked
		{
			m_constants = new string[constant2.Length + 1];
			m_constants[0] = constant1;
			for (int i = 0; i < constant2.Length; i++)
			{
				m_constants[i + 1] = constant2[i];
			}
		}
	}

	public override string GetParameter(Table table)
	{
		return null;
	}

	public override string GetWhere(Table table)
	{
		Column column = table.LookupLogicalColumns(base.ParamName);
		if (column == null || column.Nullable)
		{
			throw new InvalidOperationException(GetType().Name + " " + table.Name + base.ParamName);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		for (int i = 0; i < m_constants.Length; i = checked(i + 1))
		{
			if (i != 0)
			{
				stringBuilder.Append(" OR ");
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} = {1}", new object[2]
			{
				column.Name,
				m_constants[i]
			});
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
