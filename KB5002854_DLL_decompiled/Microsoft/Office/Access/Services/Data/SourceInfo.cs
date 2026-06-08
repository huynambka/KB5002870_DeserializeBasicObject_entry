using System;

namespace Microsoft.Office.Access.Services.Data;

internal sealed class SourceInfo
{
	private string m_sourceName;

	private bool m_evaluateDefaultValues = true;

	internal string SourceName
	{
		get
		{
			return m_sourceName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException("SourceName can not be null");
			}
			m_sourceName = value;
		}
	}

	internal bool EvaluateDefaultValues
	{
		get
		{
			return m_evaluateDefaultValues;
		}
		set
		{
			m_evaluateDefaultValues = value;
		}
	}
}
