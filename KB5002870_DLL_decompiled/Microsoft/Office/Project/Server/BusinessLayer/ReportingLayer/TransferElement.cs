using System.Data.SqlClient;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class TransferElement
{
	private SqlCommandDescription m_commandDescription;

	private object[] m_FieldArray;

	internal SqlCommand Command => m_commandDescription.GetSqlCommand();

	internal int FieldsCount => m_FieldArray.Length;

	internal object this[int nIndex]
	{
		get
		{
			return m_FieldArray[nIndex];
		}
		set
		{
			m_FieldArray[nIndex] = value;
		}
	}

	internal TransferElement(SqlCommandDescription commandDescription)
	{
		m_commandDescription = commandDescription;
		m_FieldArray = new object[commandDescription.Parameters.Length];
	}
}
