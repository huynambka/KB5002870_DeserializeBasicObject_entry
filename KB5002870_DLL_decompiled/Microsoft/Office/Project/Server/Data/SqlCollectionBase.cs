using System;
using System.Collections;
using System.Data.SqlClient;

namespace Microsoft.Office.Project.Server.Data;

internal abstract class SqlCollectionBase : IEnumerable
{
	internal sealed class SqlEnumerator : IEnumerator, IDisposable
	{
		private SqlCollectionBase m_SqlCollection;

		private SqlDataReader m_dr;

		private bool m_IsDisposed;

		public object Current
		{
			get
			{
				if (m_IsDisposed)
				{
					throw new ObjectDisposedException(null);
				}
				return m_SqlCollection.CreateSqlCollectionItem(m_dr);
			}
		}

		internal SqlEnumerator(SqlCollectionBase sqlCollection)
		{
			m_SqlCollection = sqlCollection;
			try
			{
				m_dr = sqlCollection.InitializeSqlCollection();
			}
			catch (Exception)
			{
				GC.SuppressFinalize(this);
				throw;
			}
		}

		~SqlEnumerator()
		{
			Dispose();
		}

		public void Dispose()
		{
			if (!m_IsDisposed)
			{
				m_IsDisposed = true;
				if (m_dr != null)
				{
					m_dr.Close();
				}
				GC.SuppressFinalize(this);
			}
		}

		public bool MoveNext()
		{
			if (m_IsDisposed)
			{
				throw new ObjectDisposedException(null);
			}
			if (m_dr.Read())
			{
				return true;
			}
			m_dr.Close();
			return false;
		}

		public void Reset()
		{
			if (m_IsDisposed)
			{
				throw new ObjectDisposedException(null);
			}
			m_dr.Close();
			m_dr = m_SqlCollection.InitializeSqlCollection();
		}
	}

	public virtual bool IsEmpty
	{
		get
		{
			bool flag = false;
			using SqlEnumerator sqlEnumerator = new SqlEnumerator(this);
			return !sqlEnumerator.MoveNext();
		}
	}

	protected abstract SqlDataReader InitializeSqlCollection();

	protected abstract object CreateSqlCollectionItem(object obj);

	public virtual IEnumerator GetEnumerator()
	{
		return new SqlEnumerator(this);
	}
}
