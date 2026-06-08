namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrSqlInstanceToNodeMapEntryDeleted : SqlDenaliExtendedEvent
{
	public string AvailabilityGroupId { get; set; }

	public string SqlInstanceName { get; set; }

	public override string EventName => "sqlserver.hadr_sql_instance_to_node_map_entry_deleted";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AvailabilityGroupId = value;
			break;
		case 1:
			SqlInstanceName = value;
			break;
		}
	}
}
