using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A8 RID: 5800
	[SubsetCallableType]
	[ClientCallableType(ServerTypeId = "{86531f9b-b741-453d-96fc-5f05f038000a}", CollectionIndexerMethodClientName = "GetById", Name = "AlertCollection", CollectionChildItemType = typeof(SPAlert))]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPAlertCollection : SPBaseCollection
	{
		// Token: 0x0600EBF6 RID: 60406 RVA: 0x005C5B65 File Offset: 0x005C3D65
		internal SPAlertCollection(SPSite site, SPWeb web, SPUser user)
		{
			this.m_site = site;
			this.m_web = web;
			this.m_user = user;
		}

		// Token: 0x0600EBF7 RID: 60407 RVA: 0x005C5B82 File Offset: 0x005C3D82
		internal SPAlertCollection(SPSite site, SPWeb web, Guid alertId)
			: this(site, web, null)
		{
			if (alertId == Guid.Empty)
			{
				throw new ArgumentNullException("alertId");
			}
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_requestAlertId = alertId;
		}

		// Token: 0x17004823 RID: 18467
		// (get) Token: 0x0600EBF8 RID: 60408 RVA: 0x005C5BBA File Offset: 0x005C3DBA
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bAlertsDataInited;
			}
		}

		// Token: 0x17004824 RID: 18468
		// (get) Token: 0x0600EBF9 RID: 60409 RVA: 0x005C5BC5 File Offset: 0x005C3DC5
		public SPSite Site
		{
			get
			{
				return this.m_site;
			}
		}

		// Token: 0x17004825 RID: 18469
		// (get) Token: 0x0600EBFA RID: 60410 RVA: 0x005C5BCD File Offset: 0x005C3DCD
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17004826 RID: 18470
		// (get) Token: 0x0600EBFB RID: 60411 RVA: 0x005C5BD5 File Offset: 0x005C3DD5
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureAlertsData();
				return this.m_dwCount;
			}
		}

		// Token: 0x0600EBFC RID: 60412 RVA: 0x005C5BE3 File Offset: 0x005C3DE3
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600EBFD RID: 60413 RVA: 0x005C5BEC File Offset: 0x005C3DEC
		internal override void Undirty()
		{
			this.EnsureAlertsData();
		}

		// Token: 0x17004827 RID: 18471
		[ClientCallable]
		public SPAlert this[int index]
		{
			get
			{
				this.EnsureAlertsData();
				if (index < 0 || index >= this.m_dwCount)
				{
					throw new ArgumentOutOfRangeException();
				}
				return new SPAlert(this, this.m_arrAlertsData, index);
			}
		}

		// Token: 0x17004828 RID: 18472
		[ClientCallable]
		public SPAlert this[Guid idAlert]
		{
			[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
			get
			{
				this.EnsureAlertsData();
				uint num = 0U;
				while ((ulong)num < (ulong)((long)this.m_dwCount))
				{
					Guid guid = new Guid((byte[])this.m_arrAlertsData[(int)((UIntPtr)0), (int)((UIntPtr)num)]);
					if (guid == idAlert)
					{
						return new SPAlert(this, this.m_arrAlertsData, (int)num);
					}
					num += 1U;
				}
				throw new SPException(SPResource.GetString("AlertsAlertNotFound", new object[0]));
			}
		}

		// Token: 0x0600EC00 RID: 60416 RVA: 0x005C5C8C File Offset: 0x005C3E8C
		[ClientCallableMethod]
		public bool Contains(Guid idAlert)
		{
			this.EnsureAlertsData();
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.m_dwCount))
			{
				Guid guid = new Guid((byte[])this.m_arrAlertsData[(int)((UIntPtr)0), (int)((UIntPtr)num)]);
				if (guid == idAlert)
				{
					return true;
				}
				num += 1U;
			}
			return false;
		}

		// Token: 0x0600EC01 RID: 60417 RVA: 0x005C5CDC File Offset: 0x005C3EDC
		private void EnsureAlertsData()
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			if (this.m_bAlertsDataInited)
			{
				return;
			}
			bool flag;
			int num3;
			this.GetUser(out flag, out num3);
			this.m_web.Request.GetSubscriptions(this.m_web.Url, flag, this.m_user == null, num3, this.m_requestAlertId, out num, out num2, out obj);
			this.m_dwCount = (int)num2;
			this.m_arrAlertsData = (object[,])obj;
			this.m_bAlertsDataInited = true;
		}

		// Token: 0x0600EC02 RID: 60418 RVA: 0x005C5D4F File Offset: 0x005C3F4F
		internal void SetAlertsDirty()
		{
			this.m_bAlertsDataInited = false;
		}

		// Token: 0x0600EC03 RID: 60419 RVA: 0x005C5D58 File Offset: 0x005C3F58
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAlert Add()
		{
			return new SPAlert(this, this.m_arrAlertsData, -1)
			{
				AlertTemplateName = string.Empty,
				User = this.m_user,
				EventType = SPEventType.All,
				AlertFrequency = SPAlertFrequency.Immediate,
				DeliveryChannels = SPAlertDeliveryChannels.Email,
				Filter = null
			};
		}

		// Token: 0x0600EC04 RID: 60420 RVA: 0x005C5DA8 File Offset: 0x005C3FA8
		[ClientCallableMethod]
		internal Guid Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPAlertCreationInformation alertCreationInformation)
		{
			this.EnsureAlertsData();
			SPAlert.SanityCheck(alertCreationInformation, this.Web);
			ULS.SendTraceTag(20834195U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Set list and item properties for the new alert.");
			Guid empty;
			uint num;
			switch (alertCreationInformation.AlertType)
			{
			case SPAlertType.List:
				empty = new Guid(alertCreationInformation.List.InternalName);
				num = 0U;
				break;
			case SPAlertType.Item:
				empty = new Guid(alertCreationInformation.Item.ParentList.InternalName);
				num = Convert.ToUInt32(alertCreationInformation.Item.ID, CultureInfo.InvariantCulture);
				break;
			default:
				empty = Guid.Empty;
				num = 0U;
				break;
			}
			return this.Add(alertCreationInformation.Title, empty, num, (int)alertCreationInformation.EventType, alertCreationInformation.AlertFrequency, alertCreationInformation.AlertTime, alertCreationInformation.Status, alertCreationInformation.User, null, (int)alertCreationInformation.AlertType, alertCreationInformation.AlertTemplateName ?? "", alertCreationInformation.Filter, SPAlert.ToMiscXml(alertCreationInformation.Properties), true, alertCreationInformation.DeliveryChannels, Guid.Empty);
		}

		// Token: 0x0600EC05 RID: 60421 RVA: 0x005C5EA8 File Offset: 0x005C40A8
		internal Guid Add(string alertTitle, Guid guidKey, uint uintKey, int eventType, SPAlertFrequency alertFrequency, DateTime alertTime, SPAlertStatus status, SPUser recipient, string bstrItemDocUrl, int AlertTypeAndScopeBits, string strAlertTemplateName, string filter, string bstrProperties, bool bSendMail, SPAlertDeliveryChannels deliveryChannels, Guid AlertId)
		{
			string text = ((AlertId == Guid.Empty) ? null : AlertId.ToString());
			SPAlert.SanityCheck(alertFrequency, deliveryChannels);
			bool flag;
			int num;
			this.GetUser(recipient, out flag, out num);
			int num2 = 1;
			try
			{
				text = this.m_web.Request.AddSubscription(this.m_web.Url, guidKey.ToString(), guidKey.ToString(), (AlertTypeAndScopeBits & 1) != 0, uintKey, bstrItemDocUrl, eventType, (int)alertFrequency, alertTime, (int)status, flag, alertTitle, AlertTypeAndScopeBits, strAlertTemplateName, filter, bstrProperties, bSendMail, (recipient == null) ? 0 : recipient.ID, (int)deliveryChannels, text, out num2);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2130575217)
				{
					throw;
				}
				SPAlertFilterEncodeResult spalertFilterEncodeResult = (SPAlertFilterEncodeResult)num2;
				SPAlert.HandleFilterEncodingrror(spalertFilterEncodeResult, filter, true);
			}
			this.SetAlertsDirty();
			return new Guid(text);
		}

		// Token: 0x0600EC06 RID: 60422 RVA: 0x005C5F98 File Offset: 0x005C4198
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid Add(SPList list, SPEventType eventType, SPAlertFrequency alertFrequency, SPAlertDeliveryChannels deliveryChannels)
		{
			if (list == null)
			{
				throw new ArgumentException(SPResource.GetString("AlertsListCannotBeNull", new object[0]));
			}
			SPAlert.SanityCheck(alertFrequency, deliveryChannels);
			return this.Add(null, new Guid(list.InternalName), 0U, (int)eventType, alertFrequency, DateTime.Now, SPAlertStatus.On, this.m_web.CurrentUser, null, 0, (list.AlertTemplate != null) ? list.AlertTemplate.Name : "", null, null, true, deliveryChannels, Guid.Empty);
		}

		// Token: 0x0600EC07 RID: 60423 RVA: 0x005C6018 File Offset: 0x005C4218
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid Add(SPList list, SPEventType eventType, SPAlertFrequency alertFrequency)
		{
			return this.Add(list, eventType, alertFrequency, SPAlertDeliveryChannels.Email);
		}

		// Token: 0x0600EC08 RID: 60424 RVA: 0x005C6024 File Offset: 0x005C4224
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid Add(SPListItem item, SPEventType eventType, SPAlertFrequency alertFrequency, SPAlertDeliveryChannels deliveryChannels)
		{
			if (item == null || item.ParentList == null)
			{
				throw new ArgumentException(SPResource.GetString("AlertsItemAndParentListCannotBeNull", new object[0]));
			}
			SPAlert.SanityCheck(alertFrequency, deliveryChannels);
			string text = null;
			object obj = item["FileRef"];
			if (item.ParentList.BaseType == SPBaseType.DocumentLibrary && obj != null)
			{
				text = this.Web.GetServerRelativeUrlFromUrl(obj.ToString());
			}
			return this.Add(null, item.ParentList.ID, Convert.ToUInt32(item.ID, CultureInfo.InvariantCulture), (int)eventType, alertFrequency, DateTime.Now, SPAlertStatus.On, this.m_web.CurrentUser, text, 1, (item.ParentList.AlertTemplate != null) ? item.ParentList.AlertTemplate.Name : "", null, null, true, deliveryChannels, Guid.Empty);
		}

		// Token: 0x0600EC09 RID: 60425 RVA: 0x005C60FB File Offset: 0x005C42FB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid Add(SPListItem item, SPEventType eventType, SPAlertFrequency alertFrequency)
		{
			return this.Add(item, eventType, alertFrequency, SPAlertDeliveryChannels.Email);
		}

		// Token: 0x0600EC0A RID: 60426 RVA: 0x005C6108 File Offset: 0x005C4308
		[ClientCallableMethod(Name = "DeleteAlertAtIndex")]
		public void Delete(int index)
		{
			this.EnsureAlertsData();
			if (index < 0 || index >= this.m_dwCount)
			{
				throw new ArgumentOutOfRangeException();
			}
			checked
			{
				Guid guid = new Guid((byte[])this.m_arrAlertsData[(int)((IntPtr)0L), (int)((IntPtr)(unchecked((long)index)))]);
				this.Delete(guid);
			}
		}

		// Token: 0x0600EC0B RID: 60427 RVA: 0x005C6154 File Offset: 0x005C4354
		[ClientCallableMethod(Name = "DeleteAlert")]
		public void Delete(Guid idAlert)
		{
			try
			{
				string text = null;
				SPAlert spalert = this[idAlert];
				SPAlertType alertType = this[idAlert].AlertType;
				int num = ((alertType == SPAlertType.Item) ? this[idAlert].ItemID : 0);
				if (alertType != SPAlertType.Custom)
				{
					text = this[idAlert].List.InternalName;
				}
				bool flag;
				int num2;
				this.GetUser(out flag, out num2);
				if (flag)
				{
					SPUser user = this[idAlert].User;
					if (user != null)
					{
						num2 = user.ID;
					}
					else
					{
						num2 = 0;
					}
				}
				IAlertDeleteHandler alertDeleteHandler = this.GetAlertDeleteHandler(spalert);
				if (alertDeleteHandler != null && !alertDeleteHandler.PreDelete(spalert, this.m_web))
				{
					ULS.SendTraceTag(832977U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Alert Deletion was blocked by deleteHandler");
				}
				this.m_web.Request.DeleteSubscription(this.m_web.Url, text, idAlert.ToString("D", CultureInfo.InvariantCulture), alertType == SPAlertType.Item, (uint)num, flag, num2);
				this.SetAlertsDirty();
			}
			catch (ArgumentException)
			{
				throw new SPException(SPResource.GetString("AlertsAlertNotFound", new object[0]));
			}
		}

		// Token: 0x0600EC0C RID: 60428 RVA: 0x005C626C File Offset: 0x005C446C
		internal void GetUser(out bool bSiteAdmin, out int lUserId)
		{
			this.GetUser(this.m_user, out bSiteAdmin, out lUserId);
		}

		// Token: 0x0600EC0D RID: 60429 RVA: 0x005C627C File Offset: 0x005C447C
		internal void GetUser(SPUser user, out bool bSiteAdmin, out int lUserId)
		{
			int id = this.m_web.CurrentUser.ID;
			if (user != null)
			{
				lUserId = user.ID;
				bSiteAdmin = lUserId != id;
				return;
			}
			lUserId = id;
			bSiteAdmin = true;
		}

		// Token: 0x0600EC0E RID: 60430 RVA: 0x005C62B8 File Offset: 0x005C44B8
		internal void GetUniqueUsers(out string[] arrstrUsers, out string[] arrstrUsersTitle)
		{
			if (this.m_user != null)
			{
				arrstrUsersTitle = new string[1];
				arrstrUsersTitle[0] = this.m_user.Name;
				arrstrUsers = new string[1];
				arrstrUsers[0] = this.m_user.LoginName;
				return;
			}
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			this.m_web.Request.GetWebSubscriptionsUniqueUsers(this.m_web.Url, out num, out num2, out obj);
			if (num2 == 0U)
			{
				arrstrUsers = null;
				arrstrUsersTitle = null;
				return;
			}
			object[,] array = (object[,])obj;
			arrstrUsersTitle = new string[num2];
			arrstrUsers = new string[num2];
			int num3 = 0;
			while ((long)num3 < (long)((ulong)num2))
			{
				arrstrUsers[num3] = (string)array[0, num3];
				arrstrUsersTitle[num3] = (string)array[1, num3];
				num3++;
			}
		}

		// Token: 0x0600EC0F RID: 60431 RVA: 0x005C6380 File Offset: 0x005C4580
		public string[] GetUniqueUsers()
		{
			string[] array;
			string[] array2;
			this.GetUniqueUsers(out array, out array2);
			return array;
		}

		// Token: 0x0600EC10 RID: 60432 RVA: 0x005C6398 File Offset: 0x005C4598
		private IAlertDeleteHandler GetAlertDeleteHandler(SPAlert a)
		{
			IAlertDeleteHandler alertDeleteHandler = null;
			if (a.AlertType == SPAlertType.List && a.List != null && a.List.HasExternalDataSource)
			{
				alertDeleteHandler = new SPExternalListAlertUpdateHandler();
			}
			return alertDeleteHandler;
		}

		// Token: 0x04009432 RID: 37938
		private SPSite m_site;

		// Token: 0x04009433 RID: 37939
		private SPWeb m_web;

		// Token: 0x04009434 RID: 37940
		private SPUser m_user;

		// Token: 0x04009435 RID: 37941
		private int m_dwCount;

		// Token: 0x04009436 RID: 37942
		private object[,] m_arrAlertsData;

		// Token: 0x04009437 RID: 37943
		private bool m_bAlertsDataInited;

		// Token: 0x04009438 RID: 37944
		private Guid m_requestAlertId;

		// Token: 0x020016A9 RID: 5801
		internal enum AlertsFields
		{
			// Token: 0x0400943A RID: 37946
			Min,
			// Token: 0x0400943B RID: 37947
			Id = 0,
			// Token: 0x0400943C RID: 37948
			ListId,
			// Token: 0x0400943D RID: 37949
			ItemId,
			// Token: 0x0400943E RID: 37950
			EventType,
			// Token: 0x0400943F RID: 37951
			AlertFrequency,
			// Token: 0x04009440 RID: 37952
			AlertTime,
			// Token: 0x04009441 RID: 37953
			Status,
			// Token: 0x04009442 RID: 37954
			UserId,
			// Token: 0x04009443 RID: 37955
			ListUrl,
			// Token: 0x04009444 RID: 37956
			ListTitle,
			// Token: 0x04009445 RID: 37957
			ItemName,
			// Token: 0x04009446 RID: 37958
			AlertTitle,
			// Token: 0x04009447 RID: 37959
			AlertType,
			// Token: 0x04009448 RID: 37960
			AlertTemplateName,
			// Token: 0x04009449 RID: 37961
			Filter,
			// Token: 0x0400944A RID: 37962
			BinaryFilter,
			// Token: 0x0400944B RID: 37963
			Properties,
			// Token: 0x0400944C RID: 37964
			DeliveryChannels,
			// Token: 0x0400944D RID: 37965
			Max
		}
	}
}
