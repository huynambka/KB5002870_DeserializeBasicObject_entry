using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class SandboxTransactionAmo : SandboxTransaction
{
	private MajorObjectUpdateOptimizer updateOptimizer;

	private DeferredUpdateSink deferredUpdates;

	private Dictionary<DataModelingColumnAmo, OleDbType> monitoredColumns;

	private SandboxTransactionImpact impact;

	private static string[][] pathPatternsNotAffectingTableData = new string[8][]
	{
		new string[5] { "Tables", null, "Columns", null, "Description" },
		new string[5] { "Tables", null, "Columns", null, "Category" },
		new string[5] { "Tables", null, "Columns", null, "DefaultAggregation" },
		new string[5] { "Tables", null, "Columns", null, "DisplayKey" },
		new string[5] { "Tables", null, "Columns", null, "ImageUrl" },
		new string[5] { "Tables", null, "Columns", null, "TableDetails" },
		new string[5] { "Tables", null, "Columns", null, "DefaultImage" },
		new string[5] { "Tables", null, "Columns", null, "Format" }
	};

	internal DataModelingSandboxAmo SandboxImpl => (DataModelingSandboxAmo)base.Sandbox.Impl;

	internal override DeferredUpdateSink DeferredUpdates => deferredUpdates;

	protected override SandboxTransactionImpact TransactionImpact => impact;

	internal SandboxTransactionAmo(DataModelingSandboxAmo inputSandbox, SandboxTransactionProperties properties)
		: base(inputSandbox.Sandbox, properties)
	{
		updateOptimizer = new MajorObjectUpdateOptimizer();
		deferredUpdates = new DeferredUpdateSink(inputSandbox);
		monitoredColumns = new Dictionary<DataModelingColumnAmo, OleDbType>();
		impact = new SandboxTransactionImpact(properties.ExternalImpact);
	}

	protected override void BeginTransaction()
	{
		base.Sandbox.AMOServer.BeginTransaction();
		SandboxImpl.BeginImpactToTablesAnalyser();
	}

	protected override void BeginTransactionAfterSave()
	{
		base.Sandbox.AMOServer.BeginTransaction();
	}

	protected override void CancelCommand()
	{
		((Server)base.Sandbox.AMOServer).CancelCommand();
	}

	internal override void AddImpact(ObjectPathImpactItem additionalImpact, bool isExtra)
	{
		impact.Add(additionalImpact);
	}

	internal override void AddImpactUnknown()
	{
		impact.AddUnknown();
	}

	internal override void RequireMetadataDirtyOnTypeChange(DataModelingColumn columnToMonitorForTypeChange)
	{
		monitoredColumns.Add((DataModelingColumnAmo)columnToMonitorForTypeChange, columnToMonitorForTypeChange.DataType);
	}

	internal void AddUpdateEntry(MajorObject majorObject, UpdateOptions updateOptions)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		updateOptimizer.AddUpdateEntry(majorObject, updateOptions);
	}

	internal void AddDropEntry(MajorObject majorObject)
	{
		updateOptimizer.AddDeleteEntry(majorObject);
	}

	internal void AddTableRenameEntry(Dimension dimension, string newName, FixUpExpressions fixupExpressions)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		updateOptimizer.AddTableRenameEntry(dimension, newName, fixupExpressions);
	}

	internal void AddTableScriptMeasureRenameEntry(Dimension dimension, string scriptMeasureName, string newScriptMeasureName, FixUpExpressions fixupExpressions)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		updateOptimizer.AddTableScriptMeasureRenameEntry(dimension, scriptMeasureName, newScriptMeasureName, fixupExpressions);
	}

	internal void AddColumnRenameEntry(DimensionAttribute dimensionAttribute, string newName, FixUpExpressions fixupExpressions)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		updateOptimizer.AddColumnRenameEntry(dimensionAttribute, newName, fixupExpressions);
	}

	public override void CommitUpdates()
	{
		deferredUpdates.DoUpdates();
		updateOptimizer.CommitUpdates();
	}

	protected override void RollbackTransaction()
	{
		updateOptimizer.ClearUpdateEntries();
		base.Sandbox.AMOServer.RollbackTransaction();
	}

	protected override void Recalc()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ErrorConfiguration val = new ErrorConfiguration();
		val.KeyNotFound = (ErrorOption)0;
		Database database = SandboxImpl.Database;
		((ProcessableMajorObject)database).Process((ProcessType)10, val);
	}

	protected override void ClearUpdateEntries()
	{
		updateOptimizer.ClearUpdateEntries();
	}

	protected override void CommitTransaction()
	{
		base.Sandbox.AMOServer.CommitTransaction();
	}

	private static bool CanImpactAffectTableData(SandboxTransactionImpact impact)
	{
		foreach (ObjectPathImpactItem item in impact)
		{
			if (!DoesImpactItemMatchNonTableDataAffectingPattern(item))
			{
				return true;
			}
		}
		return false;
	}

	private static bool DoesImpactItemMatchNonTableDataAffectingPattern(ObjectPathImpactItem item)
	{
		string[] unused = default(string[]);
		if (item.Path != (ObjectPath)null)
		{
			if (!pathPatternsNotAffectingTableData.Any((string[] i) => item.Path.MatchStart(i, ref unused)))
			{
				return pathPatternsNotAffectingTableData.Any((string[] i) => item.Path.Match(i));
			}
			return true;
		}
		if (item.PreviousPath != (ObjectPath)null)
		{
			if (!pathPatternsNotAffectingTableData.Any((string[] i) => item.PreviousPath.MatchStart(i, ref unused)))
			{
				return pathPatternsNotAffectingTableData.Any((string[] i) => item.PreviousPath.Match(i));
			}
			return true;
		}
		return false;
	}

	protected override IEnumerable<string> FinishTransactionImpactOnCommit()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		IEnumerable<string> enumerable = SandboxImpl.EndImpactToTablesAnalyser(refreshAffectedDimensions: true);
		if (CanImpactAffectTableData(impact))
		{
			foreach (string item in enumerable)
			{
				base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[3] { "Tables", item, "Obsolete_DimensionUpdateTimeChanged" }));
			}
		}
		CheckMonitoredColumns();
		return enumerable;
	}

	protected override void FinishTransactionImpactOnRollback()
	{
		SandboxImpl.EndImpactToTablesAnalyser(refreshAffectedDimensions: true);
	}

	private void CheckMonitoredColumns()
	{
		foreach (KeyValuePair<DataModelingColumnAmo, OleDbType> monitoredColumn in monitoredColumns)
		{
			DataModelingColumnAmo key = monitoredColumn.Key;
			OleDbType value = monitoredColumn.Value;
			key.RefreshCalculatedColumnDataType();
			OleDbType dataType = key.DataType;
			if (StorageUtility.TypeChangeIsMetadataChange(value, dataType))
			{
				RequireMetadataDirty();
				break;
			}
		}
	}
}
