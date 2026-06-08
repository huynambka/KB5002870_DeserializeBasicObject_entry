using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

[DebuggerDisplay("LightTransaction:{_name}, rollbackCount= {listOfRollbackOperations.Count}")]
internal class LightTransaction : IDisposable
{
	internal delegate void Action();

	internal delegate void Rollback();

	private List<Rollback> _listOfRollbackOperations = new List<Rollback>();

	private string _name;

	internal LightTransaction(string name)
	{
		_name = ((name == null) ? "unnamed" : name);
	}

	void IDisposable.Dispose()
	{
		if (_listOfRollbackOperations != null)
		{
			RollbackAll();
		}
	}

	private void RollbackAll()
	{
		if (_listOfRollbackOperations.Count > 0)
		{
			ULS.SendTraceTag(1831957859u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "LightTransaction {0} - Rolling back {1} operations", _name, _listOfRollbackOperations.Count);
		}
		for (int num = _listOfRollbackOperations.Count - 1; num >= 0; num--)
		{
			try
			{
				_listOfRollbackOperations[num]();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1831957860u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "LightTransaction {0}- canceling rollback: exception during rollback of operation {1}: {2}", _name, num, ex.Message);
				throw;
			}
		}
	}

	internal void RunOperation(string operationName, Action action, Rollback rollback)
	{
		_listOfRollbackOperations.Add(rollback);
		try
		{
			ULS.SendTraceTag(1831957861u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "LightTransaction {0} - starting operation {1}", _name, operationName);
			action();
			ULS.SendTraceTag(1831957862u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "LightTransaction {0} - finishing operation {1}", _name, operationName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1831957863u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "LightTransaction {0} - exception during operation {1}: {2}", _name, operationName, ex.Message);
			throw;
		}
	}

	internal void Done()
	{
		_listOfRollbackOperations.Clear();
	}
}
