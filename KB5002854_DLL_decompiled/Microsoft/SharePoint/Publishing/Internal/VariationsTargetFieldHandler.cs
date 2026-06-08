using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class VariationsTargetFieldHandler
{
	private static Guid[] fieldsToKeep = new Guid[7]
	{
		FieldId.RatingsCount,
		FieldId.RatedBy,
		FieldId.AverageRatings,
		FieldId.Ratings,
		FieldId.LikesCount,
		FieldId.LikedBy,
		FieldId.DocumentId
	};

	private object[] fieldValues;

	private bool hasValues;

	public void KeepFromItem(SPListItem itemToPersistRatingsFrom)
	{
		fieldValues = new object[fieldsToKeep.Length];
		for (int i = 0; i < fieldsToKeep.Length; i = checked(i + 1))
		{
			if (((SPItem)itemToPersistRatingsFrom).Fields.Contains(fieldsToKeep[i]))
			{
				fieldValues[i] = itemToPersistRatingsFrom[fieldsToKeep[i]];
				hasValues = true;
			}
		}
	}

	public void ApplyToItem(SPListItem itemToApplyValuesTo)
	{
		if (itemToApplyValuesTo == null || !hasValues)
		{
			return;
		}
		for (int i = 0; i < fieldsToKeep.Length; i = checked(i + 1))
		{
			if (fieldValues[i] != null && ((SPItem)itemToApplyValuesTo).Fields.Contains(fieldsToKeep[i]))
			{
				itemToApplyValuesTo[fieldsToKeep[i]] = fieldValues[i];
			}
		}
	}
}
