using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{86531f9b-b741-453d-96fc-5f05f038000a}", CollectionIndexerMethodClientName = "GetById", Name = "AlertCollection", CollectionChildItemType = typeof(SPAlert))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPAlertCollection : SPBaseCollection
{
	internal enum AlertsFields
	{
		Min = 0,
		Id = 0,
		ListId = 1,
		ItemId = 2,
		EventType = 3,
		AlertFrequency = 4,
		AlertTime = 5,
		Status = 6,
		UserId = 7,
		ListUrl = 8,
		ListTitle = 9,
		ItemName = 10,
		AlertTitle = 11,
		AlertType = 12,
		AlertTemplateName = 13,
		Filter = 14,
		BinaryFilter = 15,
		Properties = 16,
		DeliveryChannels = 17,
		Max = 18
	}

	private SPSite m_site;

	private SPWeb m_web;

	private SPUser m_user;

	private int m_dwCount;

	private object[,] m_arrAlertsData;

	private bool m_bAlertsDataInited;

	private Guid m_requestAlertId;

	internal override bool IsDirty => !m_bAlertsDataInited;

	public SPSite Site => m_site;

	public SPWeb Web => m_web;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureAlertsData();
			return m_dwCount;
		}
	}

	[ClientCallable]
	public SPAlert this[int index]
	{
		get
		{
			EnsureAlertsData();
			if (index < 0 || index >= m_dwCount)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPAlert(this, m_arrAlertsData, index);
		}
	}

	[ClientCallable]
	public SPAlert this[Guid idAlert]
	{
		[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, OperationType = OperationType.Read)]
		get
		{
			EnsureAlertsData();
			for (uint num = 0u; num < m_dwCount; num++)
			{
				Guid guid = new Guid((byte[])m_arrAlertsData[0u, num]);
				if (guid == idAlert)
				{
					return new SPAlert(this, m_arrAlertsData, (int)num);
				}
			}
			throw new SPException(SPResource.GetString("AlertsAlertNotFound"));
		}
	}

	internal SPAlertCollection(SPSite site, SPWeb web, SPUser user)
	{
		m_site = site;
		m_web = web;
		m_user = user;
	}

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
		m_requestAlertId = alertId;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		EnsureAlertsData();
	}

	[ClientCallableMethod]
	public bool Contains(Guid idAlert)
	{
		EnsureAlertsData();
		for (uint num = 0u; num < m_dwCount; num++)
		{
			Guid guid = new Guid((byte[])m_arrAlertsData[0u, num]);
			if (guid == idAlert)
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureAlertsData()
	{
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		if (!m_bAlertsDataInited)
		{
			GetUser(out var bSiteAdmin, out var lUserId);
			m_web.Request.GetSubscriptions(m_web.Url, bSiteAdmin, m_user == null, lUserId, m_requestAlertId, out pdwColCount, out pdwRowCount, out pvarDataSet);
			m_dwCount = (int)pdwRowCount;
			m_arrAlertsData = (object[,])pvarDataSet;
			m_bAlertsDataInited = true;
		}
	}

	internal void SetAlertsDirty()
	{
		m_bAlertsDataInited = false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPAlert Add()
	{
		SPAlert sPAlert = new SPAlert(this, m_arrAlertsData, -1);
		sPAlert.AlertTemplateName = string.Empty;
		sPAlert.User = m_user;
		sPAlert.EventType = SPEventType.All;
		sPAlert.AlertFrequency = SPAlertFrequency.Immediate;
		sPAlert.DeliveryChannels = SPAlertDeliveryChannels.Email;
		sPAlert.Filter = null;
		return sPAlert;
	}

	[ClientCallableMethod]
	internal Guid Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPAlertCreationInformation alertCreationInformation)
	{
		EnsureAlertsData();
		SPAlert.SanityCheck(alertCreationInformation, Web);
		ULS.SendTraceTag(20834195u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Set list and item properties for the new alert.");
		Guid guidKey;
		uint uintKey;
		switch (alertCreationInformation.AlertType)
		{
		case SPAlertType.List:
			guidKey = new Guid(alertCreationInformation.List.InternalName);
			uintKey = 0u;
			break;
		case SPAlertType.Item:
			guidKey = new Guid(alertCreationInformation.Item.ParentList.InternalName);
			uintKey = Convert.ToUInt32(alertCreationInformation.Item.ID, CultureInfo.InvariantCulture);
			break;
		default:
			guidKey = Guid.Empty;
			uintKey = 0u;
			break;
		}
		return Add(alertCreationInformation.Title, guidKey, uintKey, (int)alertCreationInformation.EventType, alertCreationInformation.AlertFrequency, alertCreationInformation.AlertTime, alertCreationInformation.Status, alertCreationInformation.User, null, (int)alertCreationInformation.AlertType, alertCreationInformation.AlertTemplateName ?? "", alertCreationInformation.Filter, SPAlert.ToMiscXml(alertCreationInformation.Properties), bSendMail: true, alertCreationInformation.DeliveryChannels, Guid.Empty);
	}

	internal Guid Add(string alertTitle, Guid guidKey, uint uintKey, int eventType, SPAlertFrequency alertFrequency, DateTime alertTime, SPAlertStatus status, SPUser recipient, string bstrItemDocUrl, int AlertTypeAndScopeBits, string strAlertTemplateName, string filter, string bstrProperties, bool bSendMail, SPAlertDeliveryChannels deliveryChannels, Guid AlertId)
	{
		string text = ((AlertId == Guid.Empty) ? null : AlertId.ToString());
		SPAlert.SanityCheck(alertFrequency, deliveryChannels);
		GetUser(recipient, out var bSiteAdmin, out var _);
		int piFilterEncodeResult = 1;
		try
		{
			text = m_web.Request.AddSubscription(m_web.Url, guidKey.ToString(), guidKey.ToString(), (AlertTypeAndScopeBits & 1) != 0, uintKey, bstrItemDocUrl, eventType, (int)alertFrequency, alertTime, (int)status, bSiteAdmin, alertTitle, AlertTypeAndScopeBits, strAlertTemplateName, filter, bstrProperties, bSendMail, recipient?.ID ?? 0, (int)deliveryChannels, text, out piFilterEncodeResult);
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode != -2130575217)
			{
				throw;
			}
			SPAlertFilterEncodeResult encRes = (SPAlertFilterEncodeResult)piFilterEncodeResult;
			SPAlert.HandleFilterEncodingrror(encRes, filter, throwException: true);
		}
		SetAlertsDirty();
		return new Guid(text);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid Add(SPList list, SPEventType eventType, SPAlertFrequency alertFrequency, SPAlertDeliveryChannels deliveryChannels)
	{
		if (list == null)
		{
			throw new ArgumentException(SPResource.GetString("AlertsListCannotBeNull"));
		}
		SPAlert.SanityCheck(alertFrequency, deliveryChannels);
		return Add(null, new Guid(list.InternalName), 0u, (int)eventType, alertFrequency, DateTime.Now, SPAlertStatus.On, m_web.CurrentUser, null, 0, (list.AlertTemplate != null) ? list.AlertTemplate.Name : "", null, null, bSendMail: true, deliveryChannels, Guid.Empty);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid Add(SPList list, SPEventType eventType, SPAlertFrequency alertFrequency)
	{
		return Add(list, eventType, alertFrequency, SPAlertDeliveryChannels.Email);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid Add(SPListItem item, SPEventType eventType, SPAlertFrequency alertFrequency, SPAlertDeliveryChannels deliveryChannels)
	{
		if (item == null || item.ParentList == null)
		{
			throw new ArgumentException(SPResource.GetString("AlertsItemAndParentListCannotBeNull"));
		}
		SPAlert.SanityCheck(alertFrequency, deliveryChannels);
		string bstrItemDocUrl = null;
		object obj = item["FileRef"];
		if (item.ParentList.BaseType == SPBaseType.DocumentLibrary && obj != null)
		{
			bstrItemDocUrl = Web.GetServerRelativeUrlFromUrl(obj.ToString());
		}
		return Add(null, item.ParentList.ID, Convert.ToUInt32(item.ID, CultureInfo.InvariantCulture), (int)eventType, alertFrequency, DateTime.Now, SPAlertStatus.On, m_web.CurrentUser, bstrItemDocUrl, 1, (item.ParentList.AlertTemplate != null) ? item.ParentList.AlertTemplate.Name : "", null, null, bSendMail: true, deliveryChannels, Guid.Empty);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public Guid Add(SPListItem item, SPEventType eventType, SPAlertFrequency alertFrequency)
	{
		return Add(item, eventType, alertFrequency, SPAlertDeliveryChannels.Email);
	}

	[ClientCallableMethod(Name = "DeleteAlertAtIndex")]
	public void Delete(int index)
	{
		EnsureAlertsData();
		if (index < 0 || index >= m_dwCount)
		{
			throw new ArgumentOutOfRangeException();
		}
		Guid idAlert = new Guid((byte[])m_arrAlertsData[0, (int)checked((nint)index)]);
		Delete(idAlert);
	}

	[ClientCallableMethod(Name = "DeleteAlert")]
	public void Delete(Guid idAlert)
	{
		try
		{
			string bstrListName = null;
			SPAlert sPAlert = this[idAlert];
			SPAlertType alertType = this[idAlert].AlertType;
			int ulItemId = ((alertType == SPAlertType.Item) ? this[idAlert].ItemID : 0);
			if (alertType != SPAlertType.Custom)
			{
				bstrListName = this[idAlert].List.InternalName;
			}
			GetUser(out var bSiteAdmin, out var lUserId);
			if (bSiteAdmin)
			{
				lUserId = this[idAlert].User?.ID ?? 0;
			}
			IAlertDeleteHandler alertDeleteHandler = GetAlertDeleteHandler(sPAlert);
			if (alertDeleteHandler != null && !alertDeleteHandler.PreDelete(sPAlert, m_web))
			{
				ULS.SendTraceTag(832977u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Alert Deletion was blocked by deleteHandler");
			}
			m_web.Request.DeleteSubscription(m_web.Url, bstrListName, idAlert.ToString("D", CultureInfo.InvariantCulture), alertType == SPAlertType.Item, (uint)ulItemId, bSiteAdmin, lUserId);
			SetAlertsDirty();
		}
		catch (ArgumentException)
		{
			throw new SPException(SPResource.GetString("AlertsAlertNotFound"));
		}
	}

	internal void GetUser(out bool bSiteAdmin, out int lUserId)
	{
		GetUser(m_user, out bSiteAdmin, out lUserId);
	}

	internal void GetUser(SPUser user, out bool bSiteAdmin, out int lUserId)
	{
		int iD = m_web.CurrentUser.ID;
		if (user != null)
		{
			lUserId = user.ID;
			bSiteAdmin = lUserId != iD;
		}
		else
		{
			lUserId = iD;
			bSiteAdmin = true;
		}
	}

	internal void GetUniqueUsers(out string[] arrstrUsers, out string[] arrstrUsersTitle)
	{
		if (m_user != null)
		{
			arrstrUsersTitle = new string[1];
			arrstrUsersTitle[0] = m_user.Name;
			arrstrUsers = new string[1];
			arrstrUsers[0] = m_user.LoginName;
			return;
		}
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		object[,] array = null;
		m_web.Request.GetWebSubscriptionsUniqueUsers(m_web.Url, out pdwColCount, out pdwRowCount, out pvarDataSet);
		if (pdwRowCount == 0)
		{
			arrstrUsers = null;
			arrstrUsersTitle = null;
			return;
		}
		array = (object[,])pvarDataSet;
		arrstrUsersTitle = new string[pdwRowCount];
		arrstrUsers = new string[pdwRowCount];
		for (int i = 0; i < pdwRowCount; i++)
		{
			arrstrUsers[i] = (string)array[0, i];
			arrstrUsersTitle[i] = (string)array[1, i];
		}
	}

	public string[] GetUniqueUsers()
	{
		GetUniqueUsers(out var arrstrUsers, out var _);
		return arrstrUsers;
	}

	private IAlertDeleteHandler GetAlertDeleteHandler(SPAlert a)
	{
		IAlertDeleteHandler result = null;
		if (a.AlertType == SPAlertType.List && a.List != null && a.List.HasExternalDataSource)
		{
			result = new SPExternalListAlertUpdateHandler();
		}
		return result;
	}
}
