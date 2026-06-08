using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class PublishingPageVersion : ScheduledItemVersion
{
	private SPListItemVersion listItemVersion;

	private SPFileVersion fileVersion;

	private SPWeb parentWeb;

	private PublishingPage page;

	internal bool ReviewRequestsEnabled
	{
		get
		{
			if (page != null)
			{
				return page.ReviewRequestsEnabled;
			}
			return PublishingPage.GetReviewRequestsEnabled(fileVersion.Properties, base.EndDate);
		}
	}

	internal bool ScheduleEndNotificationsEnabled
	{
		get
		{
			if (page != null)
			{
				return page.ScheduleEndNotificationsEnabled;
			}
			return PublishingPage.GetScheduleEndNotificationsEnabled(fileVersion.Properties, base.EndDate);
		}
	}

	internal SPUser Contact
	{
		get
		{
			if (page != null)
			{
				return page.Contact;
			}
			return GetUserFieldValue(FieldId.Contact);
		}
	}

	internal SPUser LastModifiedBy
	{
		get
		{
			if (page != null)
			{
				return page.LastModifiedBy;
			}
			return GetUserFieldValue(FieldId.LastModifiedBy);
		}
	}

	internal SPListItem ListItem
	{
		get
		{
			if (page != null)
			{
				return page.ListItem;
			}
			return listItemVersion.ListItem;
		}
	}

	internal string LocalContactEmail
	{
		get
		{
			if (page != null)
			{
				return page.LocalContactEmail;
			}
			return GetTextFieldValue(FieldId.LocalContactEmail);
		}
	}

	internal string Name
	{
		get
		{
			if (page != null)
			{
				return page.Name;
			}
			return listItemVersion.ListItem.Name;
		}
	}

	internal int ReviewRequestInterval
	{
		get
		{
			if (page != null)
			{
				return page.ReviewRequestInterval;
			}
			return PublishingPage.GetReviewRequestInterval(fileVersion.Properties);
		}
	}

	internal IntervalUnit ReviewRequestIntervalUnit
	{
		get
		{
			if (page != null)
			{
				return page.ReviewRequestIntervalUnit;
			}
			return PublishingPage.GetReviewRequestIntervalUnit(fileVersion.Properties);
		}
	}

	internal TimeSpan ReviewRequestTimeSpan
	{
		get
		{
			if (page != null)
			{
				return page.ReviewRequestTimeSpan;
			}
			return PublishingPage.GetReviewRequestTimeSpan(fileVersion.Properties);
		}
	}

	internal int ScheduleEndNotificationInterval
	{
		get
		{
			if (page != null)
			{
				return page.ScheduleEndNotificationInterval;
			}
			return PublishingPage.GetScheduleEndNotificationInterval(fileVersion.Properties);
		}
	}

	internal IntervalUnit ScheduleEndNotificationIntervalUnit
	{
		get
		{
			if (page != null)
			{
				return page.ScheduleEndNotificationIntervalUnit;
			}
			return PublishingPage.GetScheduleEndNotificationIntervalUnit(fileVersion.Properties);
		}
	}

	internal Uri Uri
	{
		get
		{
			if (page != null)
			{
				return page.Uri;
			}
			return new Uri(CommonUtilities.ConvertToAbsoluteUrl(fileVersion.Url, parentWeb.Site));
		}
	}

	internal PublishingPageVersion(PublishingPage page)
		: base(page)
	{
		if (page != null)
		{
			this.page = page;
			return;
		}
		throw new ArgumentNullException("page");
	}

	internal PublishingPageVersion(SPListItemVersion listItemVersion, SPFileVersion fileVersion, SPWeb parentWeb)
		: base(listItemVersion, parentWeb)
	{
		if (listItemVersion != null)
		{
			this.listItemVersion = listItemVersion;
			if (fileVersion != null)
			{
				this.fileVersion = fileVersion;
				if (parentWeb != null)
				{
					this.parentWeb = parentWeb;
					return;
				}
				throw new ArgumentNullException("parentWeb");
			}
			throw new ArgumentNullException("fileVersion");
		}
		throw new ArgumentNullException("listItemVersion");
	}

	private string GetTextFieldValue(Guid fieldId)
	{
		string text = listItemVersion[listItemVersion.Fields[fieldId].InternalName] as string;
		if (text == null)
		{
			text = "";
		}
		return text;
	}

	private SPUser GetUserFieldValue(Guid fieldId)
	{
		string textFieldValue = GetTextFieldValue(fieldId);
		return CommonUtilities.LookUpUser(parentWeb, textFieldValue);
	}

	internal string GetContactEmail()
	{
		if (page != null)
		{
			return page.GetContactEmail();
		}
		if (Contact != null && !string.IsNullOrEmpty(Contact.Email))
		{
			return Contact.Email;
		}
		if (!string.IsNullOrEmpty(LocalContactEmail))
		{
			return LocalContactEmail;
		}
		if (LastModifiedBy != null && !string.IsNullOrEmpty(LastModifiedBy.Email))
		{
			return LastModifiedBy.Email;
		}
		return null;
	}
}
