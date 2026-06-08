using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPPushNotificationSubscriberProvider
{
	private SPWeb m_web;

	private SPList m_storeList;

	private SPField m_userField;

	private SPField UserField
	{
		get
		{
			if (m_userField == null)
			{
				m_userField = StoreList.Fields.GetField("Author");
			}
			return m_userField;
		}
	}

	private SPList StoreList
	{
		get
		{
			if (m_storeList == null)
			{
				m_storeList = GetSubscribersStoreList(m_web);
			}
			return m_storeList;
		}
	}

	internal static int? UserQuotaOverride { get; set; }

	internal SPPushNotificationSubscriberProvider(SPWeb web)
	{
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(98759u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
		}
		if (web.CurrentUser == null)
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		ULS.SendTraceTag(98761u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating a SPPushNotificationSubscriberProvider for the web {0}", web.Url);
		if (web.Features[FeatureIds.PhonePNSubscriber] == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(98762u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberFeatureNotActivatedError", web.Url);
		}
		m_web = web;
	}

	internal void CreateSubscriber(Guid deviceAppInstanceId, string serviceToken, SPUser user)
	{
		ULS.SendTraceTag(98768u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating a SPPushNotificationSubscriber for the web {0}, device app instance id {1}...", m_web.Url, deviceAppInstanceId);
		SPSecurity.RunWithElevatedSiteAndWeb(m_web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			SPListItem item = GetSubscribersStoreList(elevatedWeb).AddItem();
			WriteToListItem(item, string.Empty, deviceAppInstanceId.ToString(), serviceToken, user, string.Empty, updateUserField: true);
		});
		ULS.SendTraceTag(804755u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Created a SPPushNotificationSubscriber for the web {0}, device app instance id {1}.", m_web.Url, deviceAppInstanceId);
	}

	internal SPPushNotificationSubscriber ReadSubscriber(Guid deviceAppInstanceId, SPUser user)
	{
		return ReadSubscriber(deviceAppInstanceId, user, throwIfNotExists: true);
	}

	internal SPPushNotificationSubscriber ReadSubscriber(Guid deviceAppInstanceId, SPUser user, bool throwIfNotExists)
	{
		ULS.SendTraceTag(98773u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Reading a SPPushNotificationSubscriber for the web {0}, device app instance id {1}...", m_web.Url, deviceAppInstanceId);
		if (!TryGetSubscriberListItem(user, deviceAppInstanceId, out var subscriberItem))
		{
			ULS.SendTraceTag(98774u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found no existing SPPushNotificationSubscriber for the web {0}, device app instance id {1}.", m_web.Url, deviceAppInstanceId);
			if (!throwIfNotExists)
			{
				return null;
			}
			SPUtility.ThrowSPExceptionWithTraceTag(804758u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberNotFound", m_web.Url, deviceAppInstanceId);
		}
		SPPushNotificationSubscriber result = ConvertListItemToSubscriber(subscriberItem);
		ULS.SendTraceTag(98775u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found an existing SPPushNotificationSubscriber for the web {0}, device app instance id {1}.", m_web.Url, deviceAppInstanceId);
		return result;
	}

	internal SPPushNotificationSubscriber ReadSubscriber(int storeItemId)
	{
		ULS.SendTraceTag(839940u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Reading a SPPushNotificationSubscriber for the web {0}, store item id {1}...", m_web.Url, storeItemId);
		SPListItem subscriberItem = null;
		try
		{
			subscriberItem = StoreList.GetItemById(storeItemId);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1868322u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found no existing SPPushNotificationSubscriber for the web {0}, store item id {1}.", m_web.Url, storeItemId);
			SPUtility.ThrowSPExceptionWithTraceTag(1345303u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberNotFoundForStoreId", m_web.Url);
		}
		catch (Exception ex2)
		{
			if (SPUtility.FIsFatalException(ex2))
			{
				throw;
			}
			ULS.SendTraceTag(804760u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found no existing SPPushNotificationSubscriber for the web {0}, store item id {1}. Exception details: {2}", m_web.Url, storeItemId, ex2.ToString());
			throw;
		}
		SPPushNotificationSubscriber result = ConvertListItemToSubscriber(subscriberItem);
		ULS.SendTraceTag(839941u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found an existing SPPushNotificationSubscriber for the web {0}, store item id {1}.", m_web.Url, storeItemId);
		return result;
	}

	internal SPPushNotificationSubscriberCollection QuerySubscribers(string userName = null, bool skipCustomArgsFilter = true, string customArgs = null)
	{
		ULS.SendTraceTag(1345305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Querying existing SPPushNotificationSubscriberCollection for the web {0}, userName '{1}', skipCustomArgsFilter '{2}', customArgs '{3}'.", m_web.Url, userName, skipCustomArgsFilter, customArgs);
		SPQuery sPQuery = new SPQuery();
		sPQuery.RowLimit = 2000u;
		SPUser sPUser = (string.IsNullOrEmpty(userName) ? null : m_web.AllUsers[userName]);
		if (sPUser != null)
		{
			sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' LookupId='TRUE' />\r\n                                    <Value Type='Integer'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>", new object[2]
			{
				"Author",
				sPUser.ID.ToString(CultureInfo.InvariantCulture)
			});
		}
		else if (!skipCustomArgsFilter)
		{
			if (string.IsNullOrEmpty(customArgs))
			{
				sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                <IsNull>\r\n                                    <FieldRef Name='{0}' />\r\n                                </IsNull>\r\n                            </Where>", new object[1] { "CustomArgs" });
			}
			else
			{
				sPQuery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' />\r\n                                    <Value Type='Text'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>", new object[2]
				{
					"CustomArgs",
					XmlConvert.EncodeLocalName(customArgs)
				});
			}
		}
		SPListItemCollection items = StoreList.GetItems(sPQuery);
		List<SPPushNotificationSubscriber> list = new List<SPPushNotificationSubscriber>();
		foreach (SPListItem item in items)
		{
			try
			{
				list.Add(ConvertListItemToSubscriber(item));
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(1069984u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception in creating a valid subscriber item from the list entry - web {0}, device app instance id '{1}', store item id {2}. Exception details: {3}", m_web.Url, item["DeviceAppInstanceId"], item.ID, ex.ToString());
			}
		}
		SPPushNotificationSubscriberCollection sPPushNotificationSubscriberCollection = new SPPushNotificationSubscriberCollection(m_web, list);
		ULS.SendTraceTag(98777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Queried for existing SPPushNotificationSubscriberCollection for the web {0}, custom args '{1}'. Found {2} subscribers.", m_web.Url, customArgs, sPPushNotificationSubscriberCollection.Count);
		return sPPushNotificationSubscriberCollection;
	}

	internal void UpdateSubscriber(SPPushNotificationSubscriber subscriber)
	{
		ULS.SendTraceTag(98779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updating existing SPPushNotificationSubscriberCollection for subscriber {0}.", subscriber.ToString());
		SPSecurity.CodeToRunWithElevatedSite codeToRunWithElevatedSite = delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			if (!TryGetSubscriberListItem(elevatedWeb, subscriber.User, subscriber.DeviceAppInstanceId, out var subscriberItem))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(98781u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberNotFound", m_web.Url, subscriber.DeviceAppInstanceId);
			}
			WriteToListItem(subscriberItem, subscriber);
		};
		if (PhoneNotificationStoreEventReceiver.IsSiteAdminOrElevatedUserContext(m_web.CurrentUser))
		{
			codeToRunWithElevatedSite(m_web.Site, m_web);
		}
		else
		{
			if (m_web.CurrentUser == null || subscriber.User.ID != m_web.CurrentUser.ID)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(839942u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberUpdateUnauthorized", m_web.Url, subscriber.DeviceAppInstanceId);
			}
			SPSecurity.RunWithElevatedSiteAndWeb(m_web, codeToRunWithElevatedSite);
		}
		ULS.SendTraceTag(98782u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated the SPPushNotificationSubscriberCollection for subscriber {0}.", subscriber.ToString());
	}

	internal void DeleteSubscriber(SPPushNotificationSubscriber subscriber)
	{
		DeleteSubscriber(subscriber.DeviceAppInstanceId, m_web.CurrentUser);
	}

	internal void DeleteSubscriber(Guid deviceAppInstanceId, SPUser user)
	{
		ULS.SendTraceTag(98786u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Deleting the existing subscriber over the web {0} with device app instance id {1}.", m_web.Url, deviceAppInstanceId);
		SPSecurity.CodeToRunWithElevatedSite codeToRunWithElevatedSite = delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			if (TryGetSubscriberListItem(elevatedWeb, user, deviceAppInstanceId, out var subscriberItem))
			{
				subscriberItem.Delete();
			}
		};
		if (PhoneNotificationStoreEventReceiver.IsSiteAdminOrElevatedUserContext(m_web.CurrentUser))
		{
			codeToRunWithElevatedSite(m_web.Site, m_web);
		}
		else
		{
			if (m_web.CurrentUser == null || user.ID != m_web.CurrentUser.ID)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(98816u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberUpdateUnauthorized", m_web.Url, deviceAppInstanceId);
			}
			SPSecurity.RunWithElevatedSiteAndWeb(m_web, codeToRunWithElevatedSite);
		}
		ULS.SendTraceTag(98817u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Deleted the existing subscriber over the web {0} with device app instance id {1}.", m_web.Url, deviceAppInstanceId);
	}

	private bool TryGetSubscriberListItem(SPList storeList, SPUser user, Guid deviceAppInstanceId, out SPListItem subscriberItem)
	{
		subscriberItem = null;
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, SPPhoneNotificationConstants.SubscriberReadFilter, new object[2] { user.ID, deviceAppInstanceId });
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = storeList.GetItems(sPQuery);
		if (items.Count == 0)
		{
			return false;
		}
		subscriberItem = items[0];
		return true;
	}

	private bool TryGetSubscriberListItem(SPUser user, Guid deviceAppInstanceId, out SPListItem subscriberItem)
	{
		return TryGetSubscriberListItem(StoreList, user, deviceAppInstanceId, out subscriberItem);
	}

	private bool TryGetSubscriberListItem(SPWeb web, SPUser user, Guid deviceAppInstanceId, out SPListItem subscriberItem)
	{
		return TryGetSubscriberListItem(GetSubscribersStoreList(web), user, deviceAppInstanceId, out subscriberItem);
	}

	private SPPushNotificationSubscriber ConvertListItemToSubscriber(SPListItem subscriberItem)
	{
		return new SPPushNotificationSubscriber(m_web, (string)subscriberItem["SubscriberType"], new Guid((string)subscriberItem["DeviceAppInstanceId"]), (string)subscriberItem["ServiceToken"], GetUserFromSubscriberListItem(subscriberItem), XmlConvert.DecodeName((string)subscriberItem["CustomArgs"]), subscriberItem.ID, (DateTime)subscriberItem["Created"], (DateTime)subscriberItem["Modified"]);
	}

	private void WriteToListItem(SPListItem item, SPPushNotificationSubscriber subscriber)
	{
		WriteToListItem(item, subscriber.SubscriberType, subscriber.DeviceAppInstanceId.ToString(), subscriber.ServiceToken, subscriber.User, subscriber.CustomArgs, updateUserField: false);
	}

	private void WriteToListItem(SPListItem item, string subscriberType, string deviceAppInstanceId, string serviceToken, SPUser user, string customArgs, bool updateUserField)
	{
		item["SubscriberType"] = subscriberType;
		item["DeviceAppInstanceId"] = deviceAppInstanceId;
		item["ServiceToken"] = serviceToken;
		item["CustomArgs"] = XmlConvert.EncodeLocalName(customArgs);
		if (updateUserField)
		{
			item["Author"] = user;
		}
		item.Update();
	}

	private static SPList GetSubscribersStoreList(SPWeb web)
	{
		try
		{
			return web.GetList(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_private/PhonePNSubscriptions"));
		}
		catch (FileNotFoundException)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(98818u, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberListNotFound", web.Url);
		}
		return null;
	}

	private SPUser GetUserFromSubscriberListItem(SPListItem item)
	{
		SPFieldUserValue sPFieldUserValue = UserField.GetFieldValue((string)item[UserField.Title]) as SPFieldUserValue;
		return sPFieldUserValue.User;
	}

	internal void EnsureUserQuotaNotExceeded(SPUser user)
	{
		SPPushNotificationSubscriberCollection sPPushNotificationSubscriberCollection = QuerySubscribers(user.LoginName);
		int num = (UserQuotaOverride.HasValue ? UserQuotaOverride.Value : 10);
		if (sPPushNotificationSubscriberCollection.Count >= num)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(839944u, ULSCat.msoulscat_WSS_General, "PhoneNotificationUserSubscriptionQuotaExceeded", num.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal void EnsureStoreQuotaNotExceeded()
	{
		if (StoreList.ItemCount >= 2000)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1345306u, ULSCat.msoulscat_WSS_General, "PhoneNotificationStoreQuotaExceeded", 2000.ToString(CultureInfo.InvariantCulture));
		}
	}
}
