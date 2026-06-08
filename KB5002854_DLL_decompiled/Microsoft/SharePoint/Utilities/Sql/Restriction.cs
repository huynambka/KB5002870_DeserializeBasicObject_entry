using System;

namespace Microsoft.SharePoint.Utilities.Sql;

[Serializable]
internal abstract class Restriction
{
	protected string m_paramName;

	public string ParamName => m_paramName;

	public Restriction(string paramName)
	{
		m_paramName = paramName;
	}

	public abstract string GetParameter(Table table);

	public abstract string GetWhere(Table table);
}
