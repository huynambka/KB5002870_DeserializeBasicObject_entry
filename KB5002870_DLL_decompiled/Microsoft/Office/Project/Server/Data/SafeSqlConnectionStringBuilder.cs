using System;
using System.Data.SqlClient;
using System.Threading;

namespace Microsoft.Office.Project.Server.Data;

internal class SafeSqlConnectionStringBuilder
{
	private const int LOCK_TIMEOUT = 1000;

	private object m_lock = new object();

	private SqlConnectionStringBuilder m_builder;

	private string m_tostring;

	public string InitialCatalog
	{
		get
		{
			return locked_read(() => m_builder.InitialCatalog);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.InitialCatalog = value;
			});
		}
	}

	public string DataSource
	{
		get
		{
			return locked_read(() => m_builder.DataSource);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.DataSource = value;
			});
		}
	}

	public string UserID
	{
		get
		{
			return locked_read(() => m_builder.UserID);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.UserID = value;
			});
		}
	}

	public string Password
	{
		get
		{
			return locked_read(() => m_builder.Password);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.Password = value;
			});
		}
	}

	public string ApplicationName
	{
		get
		{
			return locked_read(() => m_builder.ApplicationName);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.ApplicationName = value;
			});
		}
	}

	public string FailoverPartner
	{
		get
		{
			return locked_read(() => m_builder.FailoverPartner);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.FailoverPartner = value;
			});
		}
	}

	public string NetworkLibrary
	{
		get
		{
			return locked_read(() => m_builder.NetworkLibrary);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.NetworkLibrary = value;
			});
		}
	}

	public bool Pooling
	{
		get
		{
			return locked_read(() => m_builder.Pooling);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.Pooling = value;
			});
		}
	}

	public bool Enlist
	{
		get
		{
			return locked_read(() => m_builder.Enlist);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.Enlist = value;
			});
		}
	}

	public bool IntegratedSecurity
	{
		get
		{
			return locked_read(() => m_builder.IntegratedSecurity);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.IntegratedSecurity = value;
			});
		}
	}

	public bool AsynchronousProcessing
	{
		get
		{
			return locked_read(() => m_builder.AsynchronousProcessing);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.AsynchronousProcessing = value;
			});
		}
	}

	public bool MultiSubnetFailover
	{
		get
		{
			return locked_read(() => m_builder.MultiSubnetFailover);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.MultiSubnetFailover = value;
			});
		}
	}

	public bool Replication
	{
		get
		{
			return locked_read(() => m_builder.Replication);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.Replication = value;
			});
		}
	}

	public int ConnectTimeout
	{
		get
		{
			return locked_read(() => m_builder.ConnectTimeout);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.ConnectTimeout = value;
			});
		}
	}

	public int MinPoolSize
	{
		get
		{
			return locked_read(() => m_builder.MinPoolSize);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.MinPoolSize = value;
			});
		}
	}

	public int MaxPoolSize
	{
		get
		{
			return locked_read(() => m_builder.MaxPoolSize);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.MaxPoolSize = value;
			});
		}
	}

	public bool ReadOnlyIntent
	{
		get
		{
			return locked_read(() => m_builder.ApplicationIntent == ApplicationIntent.ReadOnly);
		}
		set
		{
			locked_write(delegate
			{
				m_builder.ApplicationIntent = (value ? ApplicationIntent.ReadOnly : ApplicationIntent.ReadWrite);
			});
		}
	}

	public SafeSqlConnectionStringBuilder()
	{
		m_builder = new SqlConnectionStringBuilder();
	}

	public SafeSqlConnectionStringBuilder(string connectionString)
	{
		m_builder = new SqlConnectionStringBuilder(connectionString);
	}

	public SafeSqlConnectionStringBuilder(SqlConnectionStringBuilder builder, bool copy = true)
	{
		if (copy)
		{
			m_builder = new SqlConnectionStringBuilder();
			{
				foreach (string key in builder.Keys)
				{
					object obj = builder[key];
					if (obj != null && (!(obj is string) || !string.IsNullOrEmpty(obj.ToString())))
					{
						m_builder[key] = obj;
					}
				}
				return;
			}
		}
		m_builder = builder;
	}

	private T locked_read<T>(Func<T> f)
	{
		if (Monitor.TryEnter(m_lock, 1000))
		{
			try
			{
				return f();
			}
			finally
			{
				Monitor.Exit(m_lock);
			}
		}
		throw new TimeoutException();
	}

	private void locked_write(Action f)
	{
		if (Monitor.TryEnter(m_lock, 1000))
		{
			try
			{
				m_tostring = null;
				f();
				return;
			}
			finally
			{
				Monitor.Exit(m_lock);
			}
		}
		throw new TimeoutException();
	}

	private string GetOrCreateCachedString()
	{
		if (m_tostring == null)
		{
			m_tostring = m_builder.ToString();
		}
		return m_tostring;
	}

	public override string ToString()
	{
		return locked_read(GetOrCreateCachedString);
	}
}
