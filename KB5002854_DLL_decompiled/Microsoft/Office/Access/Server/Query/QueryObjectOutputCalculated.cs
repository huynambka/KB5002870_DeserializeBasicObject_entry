using System;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectOutputCalculated : QueryObjectOutputBase
{
	private QueryObjectCalculation m_calculation;

	internal QueryObjectCalculation CalculatedField => m_calculation;

	protected override string UnaliasedDisplayName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected override string UnaliasedQualifiedName
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal QueryObjectOutputCalculated(QueryObjectCalculation calculation)
		: base(calculation.QualifiedName, hidden: false)
	{
		if (calculation == null)
		{
			throw new ArgumentNullException("calculation");
		}
		m_calculation = calculation;
	}
}
