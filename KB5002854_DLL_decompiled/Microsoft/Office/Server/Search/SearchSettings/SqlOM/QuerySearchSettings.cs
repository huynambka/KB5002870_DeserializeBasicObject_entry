using System;
using System.Globalization;
using Microsoft.Office.Server.Search.SearchSettings.DatabaseSession;

namespace Microsoft.Office.Server.Search.SearchSettings.SqlOM;

internal class QuerySearchSettings : ISearchSettingsConfiguration, IDisposable
{
	private string logContext = "QuerySearchSettings";

	private IDbSession _dbSession;

	public IDbSession DbSession
	{
		get
		{
			if (_dbSession == null)
			{
				throw new ArgumentNullException("dbSession. Possibly uninitialized QuerySearchSettings");
			}
			return _dbSession;
		}
		set
		{
			_dbSession = value;
		}
	}

	public virtual void Initialize(IDbSession dbSession)
	{
		Initialize(dbSession, logContext);
	}

	public virtual void Initialize(IDbSession dbSession, string logContext)
	{
		_dbSession = dbSession;
		if (!string.IsNullOrWhiteSpace(logContext))
		{
			this.logContext = logContext + " :";
		}
	}

	internal string LogFormat(string message, params object[] args)
	{
		if (args.Length == 0)
		{
			return message;
		}
		return string.Format(CultureInfo.InvariantCulture, message, args);
	}

	public virtual void Dispose()
	{
	}
}
