using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DataStorage
{
	private Hashtable m_htRowSchema;

	private int m_iColumnCount;

	private object[] m_rgDataRows;

	private object[] m_CurrentRow;

	private int m_iTotalRowNumber;

	internal DataStorage(int iMaxRows)
	{
		m_iTotalRowNumber = 0;
		m_rgDataRows = new object[iMaxRows];
	}

	internal void SetSchema(object[] rgNames)
	{
		m_htRowSchema = new Hashtable();
		for (int i = 0; i < rgNames.Length; i++)
		{
			m_htRowSchema.Add(rgNames[i].ToString(), i);
		}
		m_iColumnCount = rgNames.Length;
	}

	internal int GetColumnID(object objColumnURI)
	{
		return (int)m_htRowSchema[objColumnURI];
	}

	internal bool ContainsColumn(object objColumnURI)
	{
		return m_htRowSchema.Contains(objColumnURI);
	}

	internal void AddRow(object[] dataRow)
	{
		if (dataRow.Length == m_iColumnCount && m_rgDataRows.Length > m_iTotalRowNumber)
		{
			m_rgDataRows[m_iTotalRowNumber++] = dataRow;
		}
	}

	internal void AddAndSortRow(object[] dataRow, int iSortKeyColumn, CultureInfo ci)
	{
		if (dataRow.Length != m_iColumnCount || m_rgDataRows.Length <= m_iTotalRowNumber)
		{
			return;
		}
		object obj = dataRow[iSortKeyColumn];
		Type type = obj.GetType();
		if (type != "StringType".GetType())
		{
			AddRow(dataRow);
			return;
		}
		string strB = obj as string;
		for (int i = 0; i < GetTotalRowNumber(); i++)
		{
			object rowColumnValue = GetRowColumnValue(i, iSortKeyColumn);
			string strA = rowColumnValue as string;
			if (string.Compare(strA, strB, ignoreCase: true, ci) > 0)
			{
				InsertAt(i, dataRow);
				return;
			}
		}
		AddRow(dataRow);
	}

	internal void InsertAt(int iPostion, object[] dataRow)
	{
		for (int num = m_iTotalRowNumber; num > iPostion; num--)
		{
			m_rgDataRows[num] = m_rgDataRows[num - 1];
		}
		m_rgDataRows[iPostion] = dataRow;
		m_iTotalRowNumber++;
	}

	internal int GetTotalRowNumber()
	{
		return m_iTotalRowNumber;
	}

	internal object GetRow(int idRow)
	{
		m_CurrentRow = (object[])m_rgDataRows[idRow];
		return m_CurrentRow;
	}

	internal object GetCurrentRow()
	{
		return m_CurrentRow;
	}

	internal object SetCurrentRow(int idRow)
	{
		m_CurrentRow = (object[])m_rgDataRows[idRow];
		return m_CurrentRow;
	}

	internal object GetRowColumnValue(int idRow, string strColumnName)
	{
		object[] array = (object[])m_rgDataRows[idRow];
		return array[(int)m_htRowSchema[strColumnName]];
	}

	internal object GetRowColumnValue(int idRow, int idColumn)
	{
		object[] array = (object[])m_rgDataRows[idRow];
		return array[idColumn];
	}

	internal object GetCurrentRowColumnValue(int idColumn)
	{
		return m_CurrentRow[idColumn];
	}

	internal object GetCurrentRowColumnValue(string strColumnName)
	{
		return m_CurrentRow[(int)m_htRowSchema[strColumnName]];
	}
}
