using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.Data;

[Serializable]
public class DataMacroInstanceToken
{
	private string m_sessionId;

	private string m_macroInstanceId;

	[DataMember(EmitDefaultValue = false)]
	public string SessionId
	{
		get
		{
			return m_sessionId;
		}
		set
		{
			m_sessionId = value;
		}
	}

	[DataMember(EmitDefaultValue = true)]
	public string MacroInstanceId
	{
		get
		{
			return m_macroInstanceId;
		}
		set
		{
			m_macroInstanceId = value;
		}
	}

	internal DataMacroInstanceToken()
	{
	}

	internal DataMacroInstanceToken(string sessionId, string macroInstanceId)
	{
		m_macroInstanceId = macroInstanceId;
		m_sessionId = sessionId;
	}
}
