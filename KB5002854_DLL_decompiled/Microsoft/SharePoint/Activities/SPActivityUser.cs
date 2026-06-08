using System;

namespace Microsoft.SharePoint.Activities;

internal class SPActivityUser : ISPActivityUser
{
	internal Guid SiteId { get; set; }

	internal long ActivityId { get; set; }

	internal DateTime ActivityTime { get; set; }

	internal int UserId { get; set; }

	internal string EmailInternal { get; set; }

	internal string TitleInternal { get; set; }

	internal string LoginNameInternal { get; set; }

	internal bool IsActiveInternal { get; set; }

	internal bool IsDeleted { get; set; }

	internal SPActivityAccessor.SPActivityPeopleTypeSQL PeopleType { get; set; }

	internal string IdText { get; set; }

	internal SPActivityAccessor.SPActivityPeopleIdTypeSQL IdType { get; set; }

	public string Email
	{
		get
		{
			switch (IdType)
			{
			case SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email:
				return IdText;
			case SPActivityAccessor.SPActivityPeopleIdTypeSQL.ActivityClientIdentity_Name:
				return null;
			default:
				if (!IsDeleted)
				{
					return EmailInternal;
				}
				return null;
			}
		}
	}

	public string Title
	{
		get
		{
			switch (IdType)
			{
			case SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email:
				return null;
			case SPActivityAccessor.SPActivityPeopleIdTypeSQL.ActivityClientIdentity_Name:
				return IdText;
			default:
				if (!IsDeleted)
				{
					return TitleInternal;
				}
				return null;
			}
		}
	}

	public string LoginName
	{
		get
		{
			if (IdType != SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable || IsDeleted)
			{
				return null;
			}
			return LoginNameInternal;
		}
	}

	public bool IsActive
	{
		get
		{
			if (IdType == SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable && !IsDeleted)
			{
				return IsActiveInternal;
			}
			return false;
		}
	}

	public bool IsShareByLinkGuestUser => false;

	public bool IsShareByEmailGuestUser => false;

	internal SPActivityUser()
	{
	}

	internal SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL peopleType, int userId)
	{
		PeopleType = peopleType;
		UserId = userId;
		IdType = SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable;
	}

	internal SPActivityUser(SPActivityAccessor.SPActivityPeopleTypeSQL peopleType, SPActivityAccessor.SPActivityPeopleIdTypeSQL idType, string idText)
	{
		PeopleType = peopleType;
		UserId = SPActivityAccessor.DefaultUserId;
		IdType = idType;
		IdText = idText;
	}

	public void SetIdentity(ActivityIdentity identity)
	{
		identity.Name = Title;
		identity.Email = Email;
		identity.UserPrincipalName = ActivityUtils.UpnFromLoginName(LoginName);
	}
}
