using System;
using System.ComponentModel;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingPartitionAmo : DataModelingPartition
{
	private string partitionId;

	private Partition newPartition;

	public override string ID => ((NamedComponent)AMOPartition).ID;

	public override string Description
	{
		get
		{
			return ((NamedComponent)AMOPartition).Description;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public override long EstimatedRows => AMOPartition.EstimatedRows;

	public override long EstimatedSize => AMOPartition.EstimatedSize;

	public override DateTime LastProcessed => ((ProcessableMajorObject)AMOPartition).LastProcessed;

	public override AnalysisState State => ((ProcessableMajorObject)AMOPartition).State;

	public new DataModelingTableAmo Table => (DataModelingTableAmo)base.Table;

	public Partition AMOPartition
	{
		get
		{
			if (string.IsNullOrEmpty(partitionId))
			{
				return newPartition;
			}
			return GetAmoPartition(Table, partitionId);
		}
	}

	protected override string GetName()
	{
		return ((NamedComponent)AMOPartition).Name;
	}

	protected override void SetNameInMetadata(string value)
	{
		((NamedComponent)AMOPartition).Name = value;
	}

	protected override string GetQuery()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (AMOPartition.Source == null)
		{
			return string.Empty;
		}
		return ((QueryBinding)AMOPartition.Source).QueryDefinition;
	}

	protected override void SetQueryInMetadata(string value)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		if (AMOPartition.Source == null)
		{
			AMOPartition.Source = (TabularBinding)new QueryBinding(((NamedComponent)AMOPartition.DataSource).ID, value);
		}
		else
		{
			((QueryBinding)AMOPartition.Source).QueryDefinition = value;
		}
	}

	protected override string GetDataSourceID()
	{
		return ((NamedComponent)AMOPartition.DataSource).ID;
	}

	protected override void SetDataSourceIDInMetadata(string value)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		Table.SandboxImpl.Database.DataSources.Find(value);
		AMOPartition.Source = (TabularBinding)new QueryBinding(value, base.Query);
	}

	private static Partition GetAmoPartition(DataModelingTableAmo table, string partitionId)
	{
		Util.DebugVerify(table.MeasureGroup.Partitions.Contains(partitionId), "Partition not found in measure group");
		return table.MeasureGroup.Partitions[partitionId];
	}

	protected override DirectQueryUsage GetQueryUsage()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return AMOPartition.DirectQueryUsage;
	}

	protected override void SetQueryUsageInMetadata(DirectQueryUsage value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		AMOPartition.DirectQueryUsage = value;
	}

	internal DataModelingPartitionAmo(DataModelingTable table, string id, string name, string queryString)
		: base(table, null)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		partitionId = string.Empty;
		newPartition = new Partition();
		((NamedComponent)newPartition).ID = id;
		((NamedComponent)newPartition).Name = name;
		newPartition.Source = (TabularBinding)new QueryBinding(table.Sandbox.GetDataSourceID(Table), queryString);
		newPartition.StorageMode = (StorageMode)3;
		newPartition.DirectQueryUsage = (DirectQueryUsage)1;
	}

	private static DataModelingQueryPropertiesAnnotation GetPartitionProp(DataModelingTableAmo table, string partitionId)
	{
		Partition amoPartition = GetAmoPartition(table, partitionId);
		return DataModelingQueryPropertiesAnnotation.LoadFromAnnotations(((ModelComponent)amoPartition).Annotations);
	}

	internal DataModelingPartitionAmo(DataModelingTableAmo table, string partitionId)
		: base(table, GetPartitionProp(table, partitionId))
	{
		newPartition = null;
		this.partitionId = partitionId;
	}

	protected override void WriteToAnnotation(DataModelingQueryPropertiesAnnotation obj)
	{
		DataModelingQueryPropertiesAnnotation.WriteToAnnotation(((ModelComponent)AMOPartition).Annotations, obj);
	}

	public override void AddToParent()
	{
		Table.MeasureGroup.Partitions.Add(AMOPartition);
	}

	public override void Drop()
	{
		if (Table.MeasureGroup.Partitions.Contains(ID))
		{
			Table.SandboxImpl.DeleteServerObject((MajorObject)(object)AMOPartition);
		}
	}

	public override void ScheduleUpdate()
	{
		Table.SandboxImpl.UpdateServerObject((MajorObject)(object)AMOPartition, (UpdateOptions)1);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && newPartition != null)
		{
			((Component)(object)newPartition).Dispose();
			newPartition = null;
		}
		base.Dispose(disposing);
	}
}
