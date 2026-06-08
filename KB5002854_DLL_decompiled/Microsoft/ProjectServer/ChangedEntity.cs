using System;
using System.Linq;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.ProjectServer;

public abstract class ChangedEntity : PJClientCallable, IChangedEntity
{
	private IChange change;

	public abstract Guid Id { get; }

	internal abstract Uri UrlPath { get; }

	internal Guid ProjectId { get; set; }

	public virtual string[] ChangedProperties
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			if (change == null)
			{
				return new string[0];
			}
			if ((int)change.ChangeType == 2)
			{
				return new string[1] { "Removed" };
			}
			return change.IntrinsicFieldChanges.Select((IIntrinsicFieldChange f) => f.Field.Name).Union(change.CustomFieldChanges.Select((ICustomFieldChange cf) => GetPublicCustomFieldName(cf))).ToArray();
		}
	}

	internal IChange Change
	{
		get
		{
			return change;
		}
		set
		{
			change = value;
		}
	}

	public object GetExpandoFieldValues(string fieldName)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if ((int)change.ChangeType == 2 && fieldName == "Removed")
		{
			return true;
		}
		IIntrinsicFieldChange val = change.IntrinsicFieldChanges.Where((IIntrinsicFieldChange f) => f.Field.Name == fieldName).FirstOrDefault();
		if (val != null)
		{
			return val.Value;
		}
		object result = null;
		if (CustomField.TryParseName(fieldName, out var customFieldId) || LocalCustomField.TryParseName(fieldName, out customFieldId))
		{
			ICustomFieldChange val2 = change.CustomFieldChanges.Where((ICustomFieldChange f) => f.CustomFieldUid == customFieldId).FirstOrDefault();
			result = ((val2 != null) ? val2.Value : null);
		}
		return result;
	}

	private string GetPublicCustomFieldName(ICustomFieldChange fieldChange)
	{
		if (fieldChange == null)
		{
			throw new ArgumentNullException("fieldChange");
		}
		if (fieldChange.IsLocalCustomField)
		{
			return LocalCustomField.FormatId(isDraft: true, ((IChangeBase)fieldChange).ProjectId, fieldChange.CustomFieldUid);
		}
		return CustomField.FormatId(fieldChange.CustomFieldUid);
	}
}
