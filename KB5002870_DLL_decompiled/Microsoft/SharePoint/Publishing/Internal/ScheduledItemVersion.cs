using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class ScheduledItemVersion
{
	private SPListItemVersion listItemVersion;

	private ScheduledItem scheduledItem;

	private SPWeb parentWeb;

	internal DateTime EndDate
	{
		get
		{
			if (scheduledItem != null)
			{
				return scheduledItem.EndDate;
			}
			return GetDateFieldUtcValue(FieldId.ExpiryDate, ScheduledItem.NeverEndDate);
		}
	}

	internal DateTime StartDate
	{
		get
		{
			if (scheduledItem != null)
			{
				return scheduledItem.StartDate;
			}
			return GetDateFieldUtcValue(FieldId.StartDate, ScheduledItem.ImmediateDate);
		}
	}

	internal ScheduledItemVersion(ScheduledItem scheduledItem)
	{
		if (scheduledItem != null)
		{
			this.scheduledItem = scheduledItem;
			return;
		}
		throw new ArgumentNullException("scheduledItem");
	}

	internal ScheduledItemVersion(SPListItemVersion listItemVersion, SPWeb parentWeb)
	{
		if (listItemVersion != null)
		{
			this.listItemVersion = listItemVersion;
			if (parentWeb != null)
			{
				this.parentWeb = parentWeb;
				return;
			}
			throw new ArgumentNullException("parentWeb");
		}
		throw new ArgumentNullException("listItemVersion");
	}

	private DateTime GetDateFieldUtcValue(Guid fieldId, DateTime defaultValue)
	{
		DateTime result = defaultValue;
		object obj = listItemVersion[listItemVersion.Fields[fieldId].InternalName];
		if (obj != null)
		{
			result = ScheduledItem.ConvertDateToUtc((DateTime)obj, parentWeb, isUtcListItem: false);
		}
		return result;
	}
}
