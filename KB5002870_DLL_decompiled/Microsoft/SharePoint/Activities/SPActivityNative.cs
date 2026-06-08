using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities;

internal class SPActivityNative : ISPActivity
{
	private class SPActvityNativeUser : ISPActivityUser
	{
		public string Email => null;

		public string Title => null;

		public string LoginName { get; set; }

		public bool IsActive => true;

		public bool IsShareByLinkGuestUser => false;

		public bool IsShareByEmailGuestUser => false;

		public string UserKey { get; set; }

		public void SetIdentity(ActivityIdentity identity)
		{
			identity.Name = Title;
			identity.Email = Email;
			identity.UserPrincipalName = ActivityUtils.UpnFromLoginName(LoginName);
			identity.UserKey = UserKey;
		}
	}

	private SPActvityNativeUser actor = new SPActvityNativeUser();

	private List<SPActivityType> activityTypes;

	public DateTime? CoalescedTime { get; set; }

	public bool IsEditActivityCoalesced { get; set; }

	public ActivityCreationAttributes ActivityCreationAttributes { get; set; }

	public string ActorLoginName
	{
		get
		{
			return actor.LoginName;
		}
		set
		{
			actor.LoginName = value;
		}
	}

	public string ActorUserKey
	{
		get
		{
			return actor.UserKey;
		}
		set
		{
			actor.UserKey = value;
		}
	}

	public bool HaveRecordableActivity
	{
		get
		{
			if (ActivityTypes != null)
			{
				return ActivityCreationAttributes != null;
			}
			return false;
		}
	}

	public int? UIVersion => null;

	public bool IsEditActivityOfMultiAuth { get; set; }

	string ISPActivity.ActivityId => ActivityCreationAttributes.ActivityId;

	public IEnumerable<SPActivityType> ActivityTypes => activityTypes;

	DateTime ISPActivity.RecordedTime => ActivityCreationAttributes.ActivityTime;

	DateTime? ISPActivity.ObservedTime => null;

	bool ISPActivity.IsCoalesced => IsEditActivityCoalesced;

	DateTime? ISPActivity.LastRecordedTime => CoalescedTime;

	string ISPActivity.UIVersionLabel
	{
		get
		{
			if (!UIVersion.HasValue)
			{
				return null;
			}
			return SPListItemVersion.VersionLabelFromId(UIVersion.Value);
		}
	}

	ISPActivityUser ISPActivity.ActorUser => actor;

	bool ISPActivity.IsInDoc => false;

	string ISPActivity.InDocContentId => null;

	string ISPActivity.InDocNavigationId => null;

	public void SetSqlActivityType(long type)
	{
		if (type < 0)
		{
			SPActivityAccessor.SPActivityTypeSQLExternal extActivityTypeSQL = (SPActivityAccessor.SPActivityTypeSQLExternal)(type & -1);
			activityTypes = SPActivityAccessor.GetActivityTypes(extActivityTypeSQL);
		}
		else if (type > 0)
		{
			SPActivityAccessor.SPActivityTypeSQLInternal intActivityTypeSQL = (SPActivityAccessor.SPActivityTypeSQLInternal)(type & 0x7FFFFFFFFFFFFFFFL);
			activityTypes = SPActivityAccessor.GetActivityTypes(intActivityTypeSQL);
		}
	}

	OutputProperties ISPActivity.GetOutputProperties(SPActivityType type)
	{
		string text;
		if (type == SPActivityType.Rename)
		{
			return (string key) => ((text = key) != null && text == "RenameOldName") ? "oldname.txt" : null;
		}
		return null;
	}
}
