using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class StatusingSchemaInfo : ISchedulingDataTypeInfo
{
	public Type ObjectType(SchedulingDataTypes type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I8
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I8
		if ((long)type != 2)
		{
			if ((long)type == 32)
			{
				return typeof(LinkRow);
			}
			return null;
		}
		return typeof(TaskRow);
	}

	public int OrdinalCount(SchedulingDataTypes type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I8
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I8
		if ((long)type != 2)
		{
			if ((long)type == 32)
			{
				return 8;
			}
			return 0;
		}
		return 212;
	}
}
