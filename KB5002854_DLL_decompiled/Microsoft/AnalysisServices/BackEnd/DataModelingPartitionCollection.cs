using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class DataModelingPartitionCollection : DataModelingObjectCollection<DataModelingPartition>
{
	private DataModelingTable table;

	public DataModelingPartitionCollection(DataModelingTable table)
		: base(table.Sandbox)
	{
		this.table = table;
		Load();
	}

	public DataModelingPartition GetPartitionByID(string id)
	{
		try
		{
			return this.FirstOrDefault((DataModelingPartition item) => string.CompareOrdinal(item.ID, id) == 0);
		}
		catch (InvalidOperationException)
		{
			throw new ArgumentOutOfRangeException("id");
		}
	}

	protected override void OnItemAdded(DataModelingPartition newItem)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		base.Sandbox.RegisterImpactCreate(new ObjectPath(new string[4] { "Tables", table.Name, "Partitions", newItem.Name }));
		newItem.AddToParent();
		newItem.ScheduleUpdate();
		base.OnItemAdded(newItem);
	}

	protected override void OnItemRemoved(DataModelingPartition item)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		base.Sandbox.RegisterImpactDelete(new ObjectPath(new string[4] { "Tables", table.Name, "Partitions", item.Name }));
		item.Drop();
		table.Sandbox.RequireProcessRecalc();
		base.OnItemRemoved(item);
	}

	protected override void OnItemPropertyChanged(DataModelingPartition item, PropertyValueChangedEventArgs e)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00df: Expected O, but got Unknown
		item.ScheduleUpdate();
		if (string.CompareOrdinal(((PropertyChangedEventArgs)(object)e).PropertyName, NotifyHelper.Name<string>((Expression<Func<string>>)(() => item.Name))) == 0)
		{
			base.Sandbox.RegisterImpactMove(new ObjectPath(new string[4]
			{
				"Tables",
				table.Name,
				"Partitions",
				(string)e.OldValue
			}), new ObjectPath(new string[4] { "Tables", table.Name, "Partitions", item.Name }));
			base.OnItemPropertyChanged(item, e);
		}
		else
		{
			base.Sandbox.RegisterImpactUpdate(new ObjectPath(new string[4] { "Tables", table.Name, "Partitions", item.Name }));
			base.OnItemPropertyChanged(item, e);
		}
	}

	protected override void WriteToServer(bool updateAmo)
	{
	}

	protected override IEnumerable<DataModelingPartition> ReadFromServer()
	{
		IDataModelingPartitionReader dataModelingPartitionReader = ((!table.Sandbox.IsTabularMetadata) ? ((IDataModelingPartitionReader)new DataModelingPartitionReaderAmo()) : ((IDataModelingPartitionReader)new DataModelingPartitionReaderTabular()));
		return dataModelingPartitionReader.Read(table);
	}

	public override void SuspendUpdate()
	{
		throw new NotSupportedException();
	}

	public override void ResumeUpdate()
	{
		throw new NotSupportedException();
	}
}
