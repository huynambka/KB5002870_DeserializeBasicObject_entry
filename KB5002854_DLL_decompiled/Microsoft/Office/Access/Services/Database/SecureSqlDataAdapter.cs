using System;
using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Access.Services.Database;

internal class SecureSqlDataAdapter : IDisposable
{
	internal delegate SqlCommand GetDelegate();

	private class SqlDataAdapterSqlCommand : SecureSqlCommand.ISqlCommandGet, SecureSqlCommand.ISqlCommandSet
	{
		private GetDelegate m_getDelegate;

		private Action<SqlCommand> m_setDelegate;

		internal SqlDataAdapterSqlCommand(GetDelegate getDelegate, Action<SqlCommand> setDelegate)
		{
			m_getDelegate = getDelegate;
			m_setDelegate = setDelegate;
		}

		SqlCommand SecureSqlCommand.ISqlCommandGet.GetSqlCommand()
		{
			return m_getDelegate();
		}

		void SecureSqlCommand.ISqlCommandSet.SetSqlCommand(SqlCommand command)
		{
			m_setDelegate(command);
		}
	}

	private SqlDataAdapter m_dataAdapter;

	private SqlDataAdapterSqlCommand m_dataAdapterSelect;

	private SqlDataAdapterSqlCommand m_dataAdapterUpdate;

	internal SecureSqlCommand SelectCommand
	{
		get
		{
			return new SecureSqlCommand(m_dataAdapterSelect);
		}
		set
		{
			value.SetInternalCommand(m_dataAdapterSelect);
		}
	}

	internal SecureSqlCommand UpdateCommand
	{
		get
		{
			return new SecureSqlCommand(m_dataAdapterUpdate);
		}
		set
		{
			value.SetInternalCommand(m_dataAdapterUpdate);
		}
	}

	internal SecureSqlDataAdapter()
		: this(null)
	{
	}

	internal SecureSqlDataAdapter(SecureSqlCommand selectCommand)
	{
		m_dataAdapter = new SqlDataAdapter();
		GetDelegate getDelegate = () => m_dataAdapter.SelectCommand;
		m_dataAdapterSelect = new SqlDataAdapterSqlCommand(getDelegate, delegate(SqlCommand sqlCommand)
		{
			m_dataAdapter.SelectCommand = sqlCommand;
		});
		m_dataAdapterUpdate = new SqlDataAdapterSqlCommand(() => m_dataAdapter.UpdateCommand, delegate(SqlCommand sqlCommand)
		{
			m_dataAdapter.UpdateCommand = sqlCommand;
		});
		if (selectCommand != null)
		{
			SelectCommand = selectCommand;
		}
	}

	public void Dispose()
	{
		m_dataAdapter.Dispose();
	}

	internal int Fill(DataSet dataset)
	{
		return m_dataAdapter.Fill(dataset);
	}

	internal int Update(DataTable datatable)
	{
		return m_dataAdapter.Update(datatable);
	}
}
