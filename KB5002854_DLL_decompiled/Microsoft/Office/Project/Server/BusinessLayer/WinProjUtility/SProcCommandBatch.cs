using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class SProcCommandBatch
{
	private List<SqlCommand> _batchCommands;

	private bool _isTransactional;

	private IPlatformContext _context;

	private WinProjDal _winProjDal;

	internal bool IsTransactional
	{
		get
		{
			return _isTransactional;
		}
		set
		{
			_isTransactional = value;
		}
	}

	internal SProcCommandBatch(IPlatformContext context, WinProjDal winProjDal)
	{
		_context = context;
		_winProjDal = winProjDal;
		_batchCommands = new List<SqlCommand>();
	}

	internal void AddItem(SProcCommand item, bool isTransactional)
	{
		_isTransactional = _isTransactional || isTransactional;
		string sPName = item.SPName;
		List<SProcCommand.Parameter> parameters = item.Parameters;
		SqlCommand cmd = new SqlCommand();
		if (string.Compare("sp_executesql", sPName, StringComparison.OrdinalIgnoreCase) == 0)
		{
			cmd.CommandText = parameters[0].Value.ToString();
			cmd.CommandType = CommandType.Text;
			parameters.Remove(parameters[0]);
		}
		else
		{
			cmd.CommandText = SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(_winProjDal.Store.GetSchemaName(_winProjDal.Dal), sPName);
			cmd.CommandType = CommandType.StoredProcedure;
		}
		parameters.Apply(delegate(SProcCommand.Parameter p)
		{
			cmd.Parameters.Add(p.SqlParameter);
		});
		_batchCommands.Add(cmd);
	}

	internal void ProcessRequest()
	{
		if (_batchCommands.Count == 0)
		{
			return;
		}
		try
		{
			ISqlBatchRequest batch = _context.Dal.GetSqlBatchRequest("SProcCommandBatch - WinProj Save");
			_batchCommands.Apply(delegate(SqlCommand cmd)
			{
				batch.RequestExecuteNonQuery(cmd);
			});
			Action action = delegate
			{
				batch.ProcessRequests();
			};
			if (_isTransactional)
			{
				_context.Dal.Transact(action);
			}
			else
			{
				action();
			}
		}
		finally
		{
			_batchCommands.Apply(delegate(SqlCommand cmd)
			{
				cmd.Dispose();
			});
			_batchCommands.Clear();
		}
	}
}
