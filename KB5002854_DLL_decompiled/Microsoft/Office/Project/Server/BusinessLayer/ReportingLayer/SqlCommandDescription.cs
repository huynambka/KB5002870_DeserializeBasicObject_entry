using System.Collections;
using System.Data.SqlClient;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class SqlCommandDescription
{
	private string m_strCommandString;

	private SqlCommand m_sqlCommand;

	private SqlParameter[] m_parameters;

	internal string CommandString => m_strCommandString;

	internal SqlParameter[] Parameters => m_parameters;

	internal SqlCommandDescription(string strCommandDescription, string strCommandString, ArrayList sqlParametersArray)
	{
		m_strCommandString = strCommandString;
		m_parameters = new SqlParameter[sqlParametersArray.Count];
		for (int i = 0; i < sqlParametersArray.Count; i++)
		{
			m_parameters[i] = (SqlParameter)sqlParametersArray[i];
		}
	}

	internal SqlCommand GetSqlCommand()
	{
		return m_sqlCommand;
	}

	internal void SetSqlCommand(SqlCommand sqlCommand)
	{
		m_sqlCommand = sqlCommand;
	}
}
