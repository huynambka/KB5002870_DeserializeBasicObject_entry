using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "1F849FB0-4FCB-4a54-9B01-9152B9E482D3", Name = "ChangeInformation", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
internal class ChangeInformationCsom
{
	private DateTime? startTime;

	private ChangedItemType? itemType;

	private ChangedOperationType? operationType;

	private TimeSpan? withinTimeSpan;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public DateTime StartTime
	{
		get
		{
			if (startTime.HasValue)
			{
				return startTime.Value;
			}
			return DateTime.MaxValue;
		}
		set
		{
			startTime = value;
		}
	}

	internal DateTime? StartTimeInternal => startTime;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ChangedItemType ItemType
	{
		get
		{
			if (itemType.HasValue)
			{
				return itemType.Value;
			}
			return ChangedItemType.Unknown;
		}
		set
		{
			itemType = value;
		}
	}

	internal ChangedItemType? ItemTypeInternal => itemType;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ChangedOperationType OperationType
	{
		get
		{
			if (operationType.HasValue)
			{
				return operationType.Value;
			}
			return ChangedOperationType.Unknown;
		}
		set
		{
			operationType = value;
		}
	}

	internal ChangedOperationType? OperationTypeInternal => operationType;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TimeSpan WithinTimeSpan
	{
		get
		{
			if (withinTimeSpan.HasValue)
			{
				return withinTimeSpan.Value;
			}
			return TimeSpan.MinValue;
		}
		set
		{
			withinTimeSpan = value;
		}
	}

	internal TimeSpan? WithinTimeSpanInternal => withinTimeSpan;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ChangeInformationCsom()
	{
	}
}
