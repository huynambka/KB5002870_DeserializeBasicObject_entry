using System;
using System.Collections;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class SqlCollectionBase : IEnumerable
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class SqlEnumerator : IEnumerator, IDisposable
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
			m_dr = sqlCollection.InitializeSqlCollection();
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
			using SqlEnumerator sqlEnumerator = new SqlEnumerator(this);
			return !sqlEnumerator.MoveNext();
		}
	}

	protected abstract SqlDataReader InitializeSqlCollection();

	protected abstract object CreateSqlCollectionItem(SqlDataReader dr);

	public virtual IEnumerator GetEnumerator()
	{
		return new SqlEnumerator(this);
	}
}
