using System;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectParameter
{
	private string m_name;

	private TypeInformation m_type;

	internal string Name => m_name;

	internal TypeInformation TypeInfo => m_type;

	internal QueryObjectParameter(string name, TypeInformation type)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		m_name = name;
		m_type = type;
	}
}
