using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class AdoQueryConnectionHost : AdoQueryConnection
{
	private DataAdapterDatabaseQuery _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override string Connection
	{
		get
		{
			string connection = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				connection = _dataAdapter.ConnectionString;
			});
			if (connection == null)
			{
				return string.Empty;
			}
			return connection;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				_dataAdapter.ConnectionString = value;
			});
		}
	}

	public override string Command
	{
		get
		{
			string command = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				command = _dataAdapter.CommandText;
			});
			if (command == null)
			{
				return string.Empty;
			}
			return command;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				_dataAdapter.CommandText = value;
			});
		}
	}

	public override int Timeout
	{
		get
		{
			int timeout = 0;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				timeout = _dataAdapter.Timeout;
			});
			return timeout;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				_dataAdapter.Timeout = value;
			});
		}
	}

	internal AdoQueryConnectionHost(DataAdapter dataAdapter)
	{
		_dataAdapter = (DataAdapterDatabaseQuery)dataAdapter;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}

	public override string BuildSqlFromXmlNodes(XPathNavigator input)
	{
		string sqlFromXml = null;
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
		{
			sqlFromXml = _dataAdapter.BuildSqlFromXmlNodes(XPathNavigatorHost.UnWrap(input));
		});
		if (sqlFromXml == null)
		{
			return string.Empty;
		}
		return sqlFromXml;
	}
}
