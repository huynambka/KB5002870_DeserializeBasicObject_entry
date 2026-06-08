using System;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class CalculatedTableUtilTabular : CalculatedTableUtil
{
	private DataModelingSandboxTabular SandboxImpl => (DataModelingSandboxTabular)base.Sandbox.Impl;

	internal CalculatedTableUtilTabular(DataModelingSandboxTabular sandbox)
		: base(sandbox.Sandbox)
	{
	}

	protected override string CreateTableInternal(string desiredTableName, string description, string query)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		string newName = base.Sandbox.Tables.GetNewName(desiredTableName);
		Table val = new Table();
		((NamedMetadataObject)val).Name = newName;
		val.Description = description;
		Table val2 = val;
		PartitionCollection partitions = val2.Partitions;
		Partition val3 = new Partition();
		((NamedMetadataObject)val3).Name = newName;
		CalculatedPartitionSource val4 = new CalculatedPartitionSource();
		val4.Expression = query;
		val3.Source = (PartitionSource)(object)val4;
		((MetadataObjectCollection<Partition, Table>)(object)partitions).Add(val3);
		((MetadataObjectCollection<Table, Model>)(object)SandboxImpl.Model.Tables).Add(val2);
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			base.Sandbox.UpdateDatabase();
		});
		return newName;
	}

	public override void UpdateCalcTableQuery(string tableName, string query)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		DataModelingTableTabular dataModelingTableTabular = (DataModelingTableTabular)base.Sandbox.Tables[tableName];
		CalculatedPartitionSource val;
		if ((int)((MetadataObjectCollection<Partition, Table>)(object)dataModelingTableTabular.Table.Partitions)[0].SourceType != 2 || (val = (CalculatedPartitionSource)/*isinst with value type is only supported in some contexts*/) == null)
		{
			throw new InvalidOperationException("Unable to set the expression on a table with a source of type other than CalculatedPartitionSource");
		}
		val.Expression = query;
		base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.OnlyBefore, delegate
		{
			base.Sandbox.UpdateDatabase();
		});
	}
}
