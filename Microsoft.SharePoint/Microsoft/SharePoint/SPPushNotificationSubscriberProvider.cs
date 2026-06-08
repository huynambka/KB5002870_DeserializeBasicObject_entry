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

namespace Microsoft.SharePoint
{
	// Token: 0x02001DC6 RID: 7622
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPPushNotificationSubscriberProvider
	{
		// Token: 0x06012D3B RID: 77115 RVA: 0x0073889C File Offset: 0x00736A9C
		internal SPPushNotificationSubscriberProvider(SPWeb web)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(98759U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
			}
			if (web.CurrentUser == null)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			ULS.SendTraceTag(98761U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating a SPPushNotificationSubscriberProvider for the web {0}", new object[] { web.Url });
			if (web.Features[FeatureIds.PhonePNSubscriber] == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(98762U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberFeatureNotActivatedError", new object[] { web.Url });
			}
			this.m_web = web;
		}

		// Token: 0x06012D3C RID: 77116 RVA: 0x007389A0 File Offset: 0x00736BA0
		internal void CreateSubscriber(Guid deviceAppInstanceId, string serviceToken, SPUser user)
		{
			ULS.SendTraceTag(98768U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating a SPPushNotificationSubscriber for the web {0}, device app instance id {1}...", new object[]
			{
				this.m_web.Url,
				deviceAppInstanceId
			});
			SPSecurity.RunWithElevatedSiteAndWeb(this.m_web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPListItem splistItem = SPPushNotificationSubscriberProvider.GetSubscribersStoreList(elevatedWeb).AddItem();
				this.WriteToListItem(splistItem, string.Empty, deviceAppInstanceId.ToString(), serviceToken, user, string.Empty, true);
			});
			ULS.SendTraceTag(804755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Created a SPPushNotificationSubscriber for the web {0}, device app instance id {1}.", new object[]
			{
				this.m_web.Url,
				deviceAppInstanceId
			});
		}

		// Token: 0x06012D3D RID: 77117 RVA: 0x00738A5A File Offset: 0x00736C5A
		internal SPPushNotificationSubscriber ReadSubscriber(Guid deviceAppInstanceId, SPUser user)
		{
			return this.ReadSubscriber(deviceAppInstanceId, user, true);
		}

		// Token: 0x06012D3E RID: 77118 RVA: 0x00738A68 File Offset: 0x00736C68
		internal SPPushNotificationSubscriber ReadSubscriber(Guid deviceAppInstanceId, SPUser user, bool throwIfNotExists)
		{
			ULS.SendTraceTag(98773U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Reading a SPPushNotificationSubscriber for the web {0}, device app instance id {1}...", new object[]
			{
				this.m_web.Url,
				deviceAppInstanceId
			});
			SPListItem splistItem;
			if (!this.TryGetSubscriberListItem(user, deviceAppInstanceId, out splistItem))
			{
				ULS.SendTraceTag(98774U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found no existing SPPushNotificationSubscriber for the web {0}, device app instance id {1}.", new object[]
				{
					this.m_web.Url,
					deviceAppInstanceId
				});
				if (!throwIfNotExists)
				{
					return null;
				}
				SPUtility.ThrowSPExceptionWithTraceTag(804758U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberNotFound", new object[]
				{
					this.m_web.Url,
					deviceAppInstanceId
				});
			}
			SPPushNotificationSubscriber sppushNotificationSubscriber = this.ConvertListItemToSubscriber(splistItem);
			ULS.SendTraceTag(98775U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found an existing SPPushNotificationSubscriber for the web {0}, device app instance id {1}.", new object[]
			{
				this.m_web.Url,
				deviceAppInstanceId
			});
			return sppushNotificationSubscriber;
		}

		// Token: 0x06012D3F RID: 77119 RVA: 0x00738B6C File Offset: 0x00736D6C
		internal SPPushNotificationSubscriber ReadSubscriber(int storeItemId)
		{
			ULS.SendTraceTag(839940U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Reading a SPPushNotificationSubscriber for the web {0}, store item id {1}...", new object[]
			{
				this.m_web.Url,
				storeItemId
			});
			SPListItem splistItem = null;
			try
			{
				splistItem = this.StoreList.GetItemById(storeItemId);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1868322U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found no existing SPPushNotificationSubscriber for the web {0}, store item id {1}.", new object[]
				{
					this.m_web.Url,
					storeItemId
				});
				SPUtility.ThrowSPExceptionWithTraceTag(1345303U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberNotFoundForStoreId", new object[] { this.m_web.Url });
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
				ULS.SendTraceTag(804760U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found no existing SPPushNotificationSubscriber for the web {0}, store item id {1}. Exception details: {2}", new object[]
				{
					this.m_web.Url,
					storeItemId,
					ex.ToString()
				});
				throw;
			}
			SPPushNotificationSubscriber sppushNotificationSubscriber = this.ConvertListItemToSubscriber(splistItem);
			ULS.SendTraceTag(839941U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Found an existing SPPushNotificationSubscriber for the web {0}, store item id {1}.", new object[]
			{
				this.m_web.Url,
				storeItemId
			});
			return sppushNotificationSubscriber;
		}

		// Token: 0x06012D40 RID: 77120 RVA: 0x00738CDC File Offset: 0x00736EDC
		internal SPPushNotificationSubscriberCollection QuerySubscribers(string userName = null, bool skipCustomArgsFilter = true, string customArgs = null)
		{
			ULS.SendTraceTag(1345305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Querying existing SPPushNotificationSubscriberCollection for the web {0}, userName '{1}', skipCustomArgsFilter '{2}', customArgs '{3}'.", new object[]
			{
				this.m_web.Url,
				userName,
				skipCustomArgsFilter,
				customArgs
			});
			SPQuery spquery = new SPQuery();
			spquery.RowLimit = 2000U;
			SPUser spuser = (string.IsNullOrEmpty(userName) ? null : this.m_web.AllUsers[userName]);
			if (spuser != null)
			{
				spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' LookupId='TRUE' />\r\n                                    <Value Type='Integer'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>", new object[]
				{
					"Author",
					spuser.ID.ToString(CultureInfo.InvariantCulture)
				});
			}
			else if (!skipCustomArgsFilter)
			{
				if (string.IsNullOrEmpty(customArgs))
				{
					spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                <IsNull>\r\n                                    <FieldRef Name='{0}' />\r\n                                </IsNull>\r\n                            </Where>", new object[] { "CustomArgs" });
				}
				else
				{
					spquery.Query = string.Format(CultureInfo.InvariantCulture, "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' />\r\n                                    <Value Type='Text'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>", new object[]
					{
						"CustomArgs",
						XmlConvert.EncodeLocalName(customArgs)
					});
				}
			}
			SPListItemCollection items = this.StoreList.GetItems(spquery);
			List<SPPushNotificationSubscriber> list = new List<SPPushNotificationSubscriber>();
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				try
				{
					list.Add(this.ConvertListItemToSubscriber(splistItem));
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(1069984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception in creating a valid subscriber item from the list entry - web {0}, device app instance id '{1}', store item id {2}. Exception details: {3}", new object[]
					{
						this.m_web.Url,
						splistItem["DeviceAppInstanceId"],
						splistItem.ID,
						ex.ToString()
					});
				}
			}
			SPPushNotificationSubscriberCollection sppushNotificationSubscriberCollection = new SPPushNotificationSubscriberCollection(this.m_web, list);
			ULS.SendTraceTag(98777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Queried for existing SPPushNotificationSubscriberCollection for the web {0}, custom args '{1}'. Found {2} subscribers.", new object[]
			{
				this.m_web.Url,
				customArgs,
				sppushNotificationSubscriberCollection.Count
			});
			return sppushNotificationSubscriberCollection;
		}

		// Token: 0x06012D41 RID: 77121 RVA: 0x00738FD0 File Offset: 0x007371D0
		internal void UpdateSubscriber(SPPushNotificationSubscriber subscriber)
		{
			ULS.SendTraceTag(98779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updating existing SPPushNotificationSubscriberCollection for subscriber {0}.", new object[] { subscriber.ToString() });
			SPSecurity.CodeToRunWithElevatedSite codeToRunWithElevatedSite = delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPListItem splistItem;
				if (!this.TryGetSubscriberListItem(elevatedWeb, subscriber.User, subscriber.DeviceAppInstanceId, out splistItem))
				{
					SPUtility.ThrowSPExceptionWithTraceTag(98781U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberNotFound", new object[]
					{
						this.m_web.Url,
						subscriber.DeviceAppInstanceId
					});
				}
				this.WriteToListItem(splistItem, subscriber);
			};
			if (PhoneNotificationStoreEventReceiver.IsSiteAdminOrElevatedUserContext(this.m_web.CurrentUser))
			{
				codeToRunWithElevatedSite(this.m_web.Site, this.m_web);
			}
			else
			{
				if (this.m_web.CurrentUser == null || subscriber.User.ID != this.m_web.CurrentUser.ID)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(839942U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberUpdateUnauthorized", new object[]
					{
						this.m_web.Url,
						subscriber.DeviceAppInstanceId
					});
				}
				SPSecurity.RunWithElevatedSiteAndWeb(this.m_web, codeToRunWithElevatedSite);
			}
			ULS.SendTraceTag(98782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated the SPPushNotificationSubscriberCollection for subscriber {0}.", new object[] { subscriber.ToString() });
		}

		// Token: 0x06012D42 RID: 77122 RVA: 0x007390FC File Offset: 0x007372FC
		internal void DeleteSubscriber(SPPushNotificationSubscriber subscriber)
		{
			this.DeleteSubscriber(subscriber.DeviceAppInstanceId, this.m_web.CurrentUser);
		}

		// Token: 0x06012D43 RID: 77123 RVA: 0x00739150 File Offset: 0x00737350
		internal void DeleteSubscriber(Guid deviceAppInstanceId, SPUser user)
		{
			ULS.SendTraceTag(98786U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Deleting the existing subscriber over the web {0} with device app instance id {1}.", new object[]
			{
				this.m_web.Url,
				deviceAppInstanceId
			});
			SPSecurity.CodeToRunWithElevatedSite codeToRunWithElevatedSite = delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				SPListItem splistItem;
				if (this.TryGetSubscriberListItem(elevatedWeb, user, deviceAppInstanceId, out splistItem))
				{
					splistItem.Delete();
				}
			};
			if (PhoneNotificationStoreEventReceiver.IsSiteAdminOrElevatedUserContext(this.m_web.CurrentUser))
			{
				codeToRunWithElevatedSite(this.m_web.Site, this.m_web);
			}
			else
			{
				if (this.m_web.CurrentUser == null || user.ID != this.m_web.CurrentUser.ID)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(98816U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberUpdateUnauthorized", new object[]
					{
						this.m_web.Url,
						deviceAppInstanceId
					});
				}
				SPSecurity.RunWithElevatedSiteAndWeb(this.m_web, codeToRunWithElevatedSite);
			}
			ULS.SendTraceTag(98817U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Deleted the existing subscriber over the web {0} with device app instance id {1}.", new object[]
			{
				this.m_web.Url,
				deviceAppInstanceId
			});
		}

		// Token: 0x17005AF5 RID: 23285
		// (get) Token: 0x06012D44 RID: 77124 RVA: 0x00739296 File Offset: 0x00737496
		private SPField UserField
		{
			get
			{
				if (this.m_userField == null)
				{
					this.m_userField = this.StoreList.Fields.GetField("Author");
				}
				return this.m_userField;
			}
		}

		// Token: 0x17005AF6 RID: 23286
		// (get) Token: 0x06012D45 RID: 77125 RVA: 0x007392C1 File Offset: 0x007374C1
		private SPList StoreList
		{
			get
			{
				if (this.m_storeList == null)
				{
					this.m_storeList = SPPushNotificationSubscriberProvider.GetSubscribersStoreList(this.m_web);
				}
				return this.m_storeList;
			}
		}

		// Token: 0x06012D46 RID: 77126 RVA: 0x007392E4 File Offset: 0x007374E4
		private bool TryGetSubscriberListItem(SPList storeList, SPUser user, Guid deviceAppInstanceId, out SPListItem subscriberItem)
		{
			subscriberItem = null;
			SPListItemCollection items = storeList.GetItems(new SPQuery
			{
				Query = string.Format(CultureInfo.InvariantCulture, SPPhoneNotificationConstants.SubscriberReadFilter, new object[] { user.ID, deviceAppInstanceId }),
				RowLimit = 1U
			});
			if (items.Count == 0)
			{
				return false;
			}
			subscriberItem = items[0];
			return true;
		}

		// Token: 0x06012D47 RID: 77127 RVA: 0x00739353 File Offset: 0x00737553
		private bool TryGetSubscriberListItem(SPUser user, Guid deviceAppInstanceId, out SPListItem subscriberItem)
		{
			return this.TryGetSubscriberListItem(this.StoreList, user, deviceAppInstanceId, out subscriberItem);
		}

		// Token: 0x06012D48 RID: 77128 RVA: 0x00739364 File Offset: 0x00737564
		private bool TryGetSubscriberListItem(SPWeb web, SPUser user, Guid deviceAppInstanceId, out SPListItem subscriberItem)
		{
			return this.TryGetSubscriberListItem(SPPushNotificationSubscriberProvider.GetSubscribersStoreList(web), user, deviceAppInstanceId, out subscriberItem);
		}

		// Token: 0x06012D49 RID: 77129 RVA: 0x00739378 File Offset: 0x00737578
		private SPPushNotificationSubscriber ConvertListItemToSubscriber(SPListItem subscriberItem)
		{
			return new SPPushNotificationSubscriber(this.m_web, (string)subscriberItem["SubscriberType"], new Guid((string)subscriberItem["DeviceAppInstanceId"]), (string)subscriberItem["ServiceToken"], this.GetUserFromSubscriberListItem(subscriberItem), XmlConvert.DecodeName((string)subscriberItem["CustomArgs"]), subscriberItem.ID, (DateTime)subscriberItem["Created"], (DateTime)subscriberItem["Modified"]);
		}

		// Token: 0x06012D4A RID: 77130 RVA: 0x0073940C File Offset: 0x0073760C
		private void WriteToListItem(SPListItem item, SPPushNotificationSubscriber subscriber)
		{
			this.WriteToListItem(item, subscriber.SubscriberType, subscriber.DeviceAppInstanceId.ToString(), subscriber.ServiceToken, subscriber.User, subscriber.CustomArgs, false);
		}

		// Token: 0x06012D4B RID: 77131 RVA: 0x00739450 File Offset: 0x00737650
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

		// Token: 0x06012D4C RID: 77132 RVA: 0x007394AC File Offset: 0x007376AC
		private static SPList GetSubscribersStoreList(SPWeb web)
		{
			try
			{
				return web.GetList(SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_private/PhonePNSubscriptions"));
			}
			catch (FileNotFoundException)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(98818U, ULSCat.msoulscat_WSS_General, "PhoneNotificationSubscriberListNotFound", new object[] { web.Url });
			}
			return null;
		}

		// Token: 0x06012D4D RID: 77133 RVA: 0x00739510 File Offset: 0x00737710
		private SPUser GetUserFromSubscriberListItem(SPListItem item)
		{
			SPFieldUserValue spfieldUserValue = this.UserField.GetFieldValue((string)item[this.UserField.Title]) as SPFieldUserValue;
			return spfieldUserValue.User;
		}

		// Token: 0x17005AF7 RID: 23287
		// (get) Token: 0x06012D4E RID: 77134 RVA: 0x0073954A File Offset: 0x0073774A
		// (set) Token: 0x06012D4F RID: 77135 RVA: 0x00739551 File Offset: 0x00737751
		internal static int? UserQuotaOverride { get; set; }

		// Token: 0x06012D50 RID: 77136 RVA: 0x0073955C File Offset: 0x0073775C
		internal void EnsureUserQuotaNotExceeded(SPUser user)
		{
			SPPushNotificationSubscriberCollection sppushNotificationSubscriberCollection = this.QuerySubscribers(user.LoginName, true, null);
			int num = ((SPPushNotificationSubscriberProvider.UserQuotaOverride != null) ? SPPushNotificationSubscriberProvider.UserQuotaOverride.Value : 10);
			if (sppushNotificationSubscriberCollection.Count >= num)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(839944U, ULSCat.msoulscat_WSS_General, "PhoneNotificationUserSubscriptionQuotaExceeded", new object[] { num.ToString(CultureInfo.InvariantCulture) });
			}
		}

		// Token: 0x06012D51 RID: 77137 RVA: 0x007395D0 File Offset: 0x007377D0
		internal void EnsureStoreQuotaNotExceeded()
		{
			if (this.StoreList.ItemCount >= 2000)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1345306U, ULSCat.msoulscat_WSS_General, "PhoneNotificationStoreQuotaExceeded", new object[] { 2000.ToString(CultureInfo.InvariantCulture) });
			}
		}

		// Token: 0x0400C5B6 RID: 50614
		private SPWeb m_web;

		// Token: 0x0400C5B7 RID: 50615
		private SPList m_storeList;

		// Token: 0x0400C5B8 RID: 50616
		private SPField m_userField;
	}
}
