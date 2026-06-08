using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal sealed class SPCachedItemEventProperties
{
	private SPUser requestedBy;

	private SPUser requestedFor;

	private CachedSenderInformation cachedSenderInfo;

	private SPSite site;

	private SPWeb web;

	private SPList list;

	private SPListItem listItem;

	private SPCachedItemProperties afterProperties;

	private bool sendInvitationEmail;

	private Dictionary<Guid, object> afterPropertyFieldValues;

	private Dictionary<Guid, object> AfterPropertyFieldValues
	{
		get
		{
			if (afterPropertyFieldValues == null)
			{
				afterPropertyFieldValues = new Dictionary<Guid, object>();
			}
			return afterPropertyFieldValues;
		}
	}

	internal SPUser RequestedFor
	{
		get
		{
			return requestedFor;
		}
		set
		{
			requestedFor = value;
		}
	}

	internal SPUser RequestedBy
	{
		get
		{
			return requestedBy;
		}
		set
		{
			requestedBy = value;
		}
	}

	internal SPWeb Web
	{
		get
		{
			return web;
		}
		set
		{
			web = value;
		}
	}

	internal SPSite Site
	{
		get
		{
			return site;
		}
		set
		{
			site = value;
		}
	}

	internal SPList List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	internal bool SendInvitationEmail
	{
		get
		{
			return sendInvitationEmail;
		}
		set
		{
			sendInvitationEmail = value;
		}
	}

	internal SPListItem ListItem => listItem;

	internal SPCachedItemProperties AfterProperties
	{
		get
		{
			if (afterProperties == null)
			{
				afterProperties = new SPCachedItemProperties(GetAfterFieldValue, SetAfterFieldValue);
			}
			return afterProperties;
		}
	}

	internal CachedSenderInformation SenderInfo
	{
		get
		{
			if (cachedSenderInfo == null)
			{
				cachedSenderInfo = new CachedSenderInformation();
			}
			return cachedSenderInfo;
		}
	}

	internal bool SenderInfoCached => SenderInfo.SenderInfoCached;

	internal string SenderFullName => SenderInfo.SenderFullName;

	internal string SenderPictureUrl => SenderInfo.SenderPictureUrl;

	internal bool PropagateAcl { get; set; }

	internal string AnonymousLink { get; set; }

	internal string RequestedForEmail { get; set; }

	internal SharingLinkInfo SharingLinkInfo { get; set; }

	internal bool CanSendReminderIfEnabled { get; set; }

	internal SPCachedItemEventProperties()
		: this(null)
	{
	}

	internal SPCachedItemEventProperties(SPListItem actualItem)
	{
		listItem = actualItem;
		sendInvitationEmail = true;
	}

	private object GetAfterFieldValue(Guid fieldId)
	{
		return AfterPropertyFieldValues[fieldId];
	}

	private void SetAfterFieldValue(Guid fieldId, object value)
	{
		AfterPropertyFieldValues[fieldId] = value;
	}

	internal void CacheSenderInfo(string fullName, string pictureUrl)
	{
		SenderInfo.CacheSenderInfo(fullName, pictureUrl);
	}
}
