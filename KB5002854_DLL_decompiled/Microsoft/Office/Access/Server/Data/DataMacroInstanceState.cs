using System;

namespace Microsoft.Office.Access.Server.Data;

[Serializable]
public class DataMacroInstanceState
{
	private DataMacroState m_state;

	private int m_errorNumber;

	private string m_errorDescription;

	public DataMacroState State
	{
		get
		{
			return m_state;
		}
		set
		{
			m_state = value;
		}
	}

	public int ErrorNumber
	{
		get
		{
			return m_errorNumber;
		}
		set
		{
			m_errorNumber = value;
		}
	}

	public string ErrorDescription
	{
		get
		{
			return m_errorDescription;
		}
		set
		{
			m_errorDescription = value;
		}
	}

	public KeyValuePair[] ReturnVars { get; set; }

	public DataMacroInstanceState()
	{
		m_state = DataMacroState.Running;
	}
}
