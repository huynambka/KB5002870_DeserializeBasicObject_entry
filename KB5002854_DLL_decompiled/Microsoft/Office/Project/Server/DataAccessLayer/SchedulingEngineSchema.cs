using System;
using System.Collections;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SchedulingEngineSchema
{
	private struct TableNameIdMapping
	{
		public string TableNameIdentifier;

		public SchedulingDataTypes TableType;

		public TableNameIdMapping(string TableNameIdentifier, SchedulingDataTypes TableType)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			this.TableNameIdentifier = TableNameIdentifier;
			this.TableType = TableType;
		}
	}

	private static TableNameIdMapping[] _TableNameIdMapping = new TableNameIdMapping[9]
	{
		new TableNameIdMapping("ProjectUID", (SchedulingDataTypes)1),
		new TableNameIdMapping("TaskUID", (SchedulingDataTypes)2),
		new TableNameIdMapping("ResourceUID", (SchedulingDataTypes)4),
		new TableNameIdMapping("AssignmentUID", (SchedulingDataTypes)8),
		new TableNameIdMapping("CalendarUID", (SchedulingDataTypes)16),
		new TableNameIdMapping("DependencyUID", (SchedulingDataTypes)32),
		new TableNameIdMapping("RateTableUID", (SchedulingDataTypes)64),
		new TableNameIdMapping("ResourcePoolUID", (SchedulingDataTypes)128),
		new TableNameIdMapping("SkillUID", (SchedulingDataTypes)256)
	};

	private Hashtable _TableMapping;

	private Hashtable _ProjectMapping;

	internal SchedulingEngineSchema()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		_TableMapping = new Hashtable();
		for (int i = 0; i < _TableNameIdMapping.Length; i++)
		{
			_TableMapping[_TableNameIdMapping[i].TableNameIdentifier] = _TableNameIdMapping[i].TableType;
		}
		string[] names = Enum.GetNames(typeof(ProjectProperties));
		_ProjectMapping = new Hashtable();
		for (int j = 0; j < names.Length; j++)
		{
			_ProjectMapping[names[j]] = 0;
		}
	}
}
