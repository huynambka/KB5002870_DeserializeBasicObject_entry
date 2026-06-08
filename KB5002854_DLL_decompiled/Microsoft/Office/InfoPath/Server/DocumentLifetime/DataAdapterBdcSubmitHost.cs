using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterBdcSubmitHost : BdcSubmitConnection
{
	private DataAdapterBdcSubmit _dataAdapter;

	public override string Name => _dataAdapter.Name;

	public override string LobSystemInstance
	{
		get
		{
			string LobSystemInstance = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				LobSystemInstance = _dataAdapter.LobSystemInstance;
			});
			if (LobSystemInstance == null)
			{
				return string.Empty;
			}
			return LobSystemInstance;
		}
	}

	public override string SpecificFinder
	{
		get
		{
			string SpecificFinder = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				SpecificFinder = _dataAdapter.SpecificFinder;
			});
			if (SpecificFinder == null)
			{
				return string.Empty;
			}
			return SpecificFinder;
		}
	}

	public override string EntityNamespace
	{
		get
		{
			string EntityNamespace = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				EntityNamespace = _dataAdapter.EntityNamespace;
			});
			if (EntityNamespace == null)
			{
				return string.Empty;
			}
			return EntityNamespace;
		}
	}

	public override string EntityName
	{
		get
		{
			string EntityName = null;
			OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, delegate
			{
				EntityName = _dataAdapter.EntityName;
			});
			if (EntityName == null)
			{
				return string.Empty;
			}
			return EntityName;
		}
	}

	internal DataAdapterBdcSubmitHost(DataAdapter dataAdapter)
	{
		_dataAdapter = (DataAdapterBdcSubmit)dataAdapter;
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_dataAdapter.Document.Solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}
}
