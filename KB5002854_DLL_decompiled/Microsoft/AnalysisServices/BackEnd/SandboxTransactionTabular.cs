using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class SandboxTransactionTabular : SandboxTransaction
{
	private DeferredUpdateSink deferredUpdates;

	private bool unknownImpact;

	private bool raisedCalculatedData;

	private SandboxTransactionImpact _sandboxTransactionImpact;

	private List<string> impactedTablesForExcel;

	internal DataModelingSandboxTabular SandboxImpl => (DataModelingSandboxTabular)base.Sandbox.Impl;

	internal override DeferredUpdateSink DeferredUpdates => deferredUpdates;

	protected override SandboxTransactionImpact TransactionImpact => _sandboxTransactionImpact;

	public event EventHandler ConnectionDropped;

	internal SandboxTransactionTabular(DataModelingSandboxTabular inputSandbox, SandboxTransactionProperties properties)
		: base(inputSandbox.Sandbox, properties)
	{
		_sandboxTransactionImpact = new SandboxTransactionImpact(properties.ExternalImpact);
		deferredUpdates = new DeferredUpdateSink(null);
	}

	protected override void BeginTransaction()
	{
		try
		{
			if (!((Server)SandboxImpl.Server).Connected)
			{
				((Server)SandboxImpl.Server).Reconnect();
			}
			try
			{
				SandboxImpl.Server.BeginTransaction();
			}
			catch (ConnectionException)
			{
				((Server)SandboxImpl.Server).Reconnect();
				SandboxImpl.Server.BeginTransaction();
			}
		}
		catch (ConnectionException)
		{
			if (this.ConnectionDropped != null)
			{
				this.ConnectionDropped(this, EventArgs.Empty);
			}
			throw;
		}
	}

	protected override void BeginTransactionAfterSave()
	{
		BeginTransaction();
	}

	protected override void CancelCommand()
	{
		((Server)base.Sandbox.AMOServer).CancelCommand();
	}

	internal override void AddImpact(ObjectPathImpactItem additionalImpact, bool isExtra)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (isExtra)
		{
			_sandboxTransactionImpact.Add(additionalImpact);
		}
		else if ((int)additionalImpact.Type == 3 && additionalImpact.Path != (ObjectPath)null && additionalImpact.Path.Length > 0 && additionalImpact.PreviousPath.ObjectPathArray.Contains("CalculatedData"))
		{
			raisedCalculatedData = true;
		}
	}

	internal override void AddImpactUnknown()
	{
		unknownImpact = true;
	}

	internal override void RequireMetadataDirtyOnTypeChange(DataModelingColumn columnToMonitorForTypeChange)
	{
	}

	public override void CommitUpdates()
	{
		SandboxImpl.UpdateDatabase();
	}

	protected override void RollbackTransaction()
	{
		if (SandboxImpl.Server.IsInTransaction)
		{
			SandboxImpl.Server.RollbackTransaction();
		}
	}

	protected override void Recalc()
	{
		base.Sandbox.HandleProcessRecalc(skipImpactToTablesAnalyser: true);
	}

	protected override void CommitTransaction()
	{
		ModelOperationResult val = default(ModelOperationResult);
		SandboxImpl.Server.CommitTransaction(ref val);
		ObjectImpact impact = val.Impact;
		CollectTransactionImpact(impact);
	}

	protected override IEnumerable<string> FinishTransactionImpactOnCommit()
	{
		Util.DebugVerify(impactedTablesForExcel != null);
		return impactedTablesForExcel;
	}

	protected override void FinishTransactionImpactOnRollback()
	{
	}

	private void CreateUnknownImpact()
	{
		_sandboxTransactionImpact = new SandboxTransactionImpact();
		_sandboxTransactionImpact.AddUnknown();
		impactedTablesForExcel = new List<string>(base.Sandbox.Tables.Select((DataModelingTable tbl) => tbl.Name));
	}

	private void CollectTransactionImpact(ObjectImpact tomImpact)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		try
		{
			if (unknownImpact)
			{
				CreateUnknownImpact();
				return;
			}
			impactedTablesForExcel = new List<string>();
			if (!tomImpact.IsEmpty)
			{
				IEnumerable<ObjectPathImpactItem> transactionImpact = TabularImpactTranslator.GetTransactionImpact(tomImpact);
				_sandboxTransactionImpact.AddRange(transactionImpact);
				impactedTablesForExcel.AddRange(TabularImpactTranslator.GetProcessedTables(tomImpact));
			}
			if (raisedCalculatedData)
			{
				_sandboxTransactionImpact.Add(ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[1] { "CalculatedData" })));
			}
		}
		catch (Exception)
		{
			CreateUnknownImpact();
		}
	}
}
