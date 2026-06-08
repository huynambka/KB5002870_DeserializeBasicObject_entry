using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
public class ValueData
{
	private object m_objValue;

	public object Value
	{
		get
		{
			return m_objValue;
		}
		set
		{
			m_objValue = value;
		}
	}
}
