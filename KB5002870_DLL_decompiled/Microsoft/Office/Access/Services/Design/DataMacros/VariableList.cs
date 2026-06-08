using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Access.Services.Design.DataMacros;

internal class VariableList
{
	private Dictionary<string, TypeInformation> m_localVars;

	private Dictionary<string, TypeInformation> m_returnVars;

	private Dictionary<string, TypeInformation> m_inputParameters;

	private Dictionary<string, string> m_localVarsSource;

	public Dictionary<string, TypeInformation> LocalVars => m_localVars;

	public Dictionary<string, string> LocalVarsSourceInfo => m_localVarsSource;

	public Dictionary<string, TypeInformation> ReturnVars => m_returnVars;

	public Dictionary<string, TypeInformation> InputParameters => m_inputParameters;

	public VariableList()
	{
		m_localVars = new Dictionary<string, TypeInformation>(SqlIdentifierComparer.Comparer);
		m_returnVars = new Dictionary<string, TypeInformation>(SqlIdentifierComparer.Comparer);
		m_inputParameters = new Dictionary<string, TypeInformation>(SqlIdentifierComparer.Comparer);
		m_localVarsSource = new Dictionary<string, string>(SqlIdentifierComparer.Comparer);
	}

	public void Clear()
	{
		m_localVars.Clear();
		m_returnVars.Clear();
		m_inputParameters.Clear();
		m_localVarsSource.Clear();
	}

	public void AddLocalVar(string varName, TypeInformation typeInfo)
	{
		m_localVars.Add(varName, typeInfo);
	}

	public void AddLocalVar(string varName, TypeInformation typeInfo, string sourceTableInfo)
	{
		m_localVarsSource.Add(varName, sourceTableInfo);
		m_localVars.Add(varName, typeInfo);
	}

	public void AddReturnVar(string varName, TypeInformation typeInfo)
	{
		m_returnVars.Add(varName, typeInfo);
	}

	public void AddInputParameter(string varName, TypeInformation typeInfo)
	{
		m_inputParameters.Add(varName, typeInfo);
	}

	public bool IsDeclaredLocalVar(string varName)
	{
		return m_localVars.ContainsKey(varName);
	}

	public bool IsDeclaredReturnVar(string varName)
	{
		return m_returnVars.ContainsKey(varName);
	}

	public bool IsDeclaredInputParameter(string varName)
	{
		return m_inputParameters.ContainsKey(varName);
	}

	public SqlDbType GetLocalVarType(string varName)
	{
		return m_localVars[varName].Type;
	}

	public SqlDbType GetReturnVarType(string varName)
	{
		return m_returnVars[varName].Type;
	}

	public SqlDbType GetInputParameterType(string varName)
	{
		return m_inputParameters[varName].Type;
	}
}
