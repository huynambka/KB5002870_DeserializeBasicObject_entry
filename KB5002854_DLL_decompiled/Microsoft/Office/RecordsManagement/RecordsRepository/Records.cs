using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[ClientCallableType(ServerTypeId = "EA8E1356-5910-4E69-BC05-D0C30ED657FC", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public static class Records
{
	private class DisabledEventsScope : SPEventReceiverBase, IDisposable
	{
		public DisabledEventsScope()
		{
			((SPEventReceiverBase)this).EventFiringEnabled = false;
		}

		public void Dispose()
		{
			((SPEventReceiverBase)this).EventFiringEnabled = true;
		}
	}

	internal const string LockHoldersProperty = "ecm_ItemLockHolders";

	internal const string DeleteBlockHoldersProperty = "ecm_ItemDeleteBlockHolders";

	internal const string RecordDeclarationLockName = "ecm_InPlaceRecordLock";

	internal const string RestrictionsProperty = "ecm_RecordRestrictions";

	internal const string SiteRestrictionsProperty = "ecm_SiteRecordRestrictions";

	internal const string SiteManualDeclarationDefaultProperty = "ecm_SiteRecordDeclarationDefault";

	internal const string SiteDeclarationByProperty = "ecm_SiteRecordDeclarationBy";

	internal const string SiteUndeclarationByProperty = "ecm_SiteRecordUndeclarationBy";

	internal const string SiteCustomRecordsClassProperty = "ecm_SiteCustomRecordsClass";

	internal const string WebHasIPREnabled = "ecm_WebHasIPREnabled";

	internal const string ListHasLockingFieldsAndReceiversProperty = "ecm_ListReadyForLocking";

	internal const string ListHasIPRBlockDeleteProperty = "ecm_ListReadyForIPR";

	internal const string ListUseListSpecificProperty = "ecm_IPRListUseListSpecific";

	internal const string ListAllowManualDeclarationProperty = "ecm_AllowManualDeclaration";

	internal const string ListAutoDeclareRecordsProperty = "ecm_AutoDeclareRecords";

	internal const string ListHasAutoDeclareReceiversProperty = "ecm_ListAutoDeclareReceiversReadyForIPR";

	internal const string LockOverlayFilename = "lockoverlay.png";

	internal const string OfficialFileLinkOverlay = "linkoverlay.gif";

	internal const string RecordAuditEventDataTemplate = "<data><User>{0}</User></data>";

	internal const string ItemRecordDeclaredateField = "_vti_ItemDeclaredRecord";

	internal const char CustomDeclarationClassDelimiter = '|';

	internal const string RecordCenterWebTemplateName = "OFFILE";

	public static void RegisterCustomCodeForRecordDeclaration(SPSite site, string assemblyName, string className)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		((StringDictionary)(object)site.RootWeb.Properties)["ecm_SiteCustomRecordsClass"] = assemblyName + '|' + className;
		site.RootWeb.Properties.Update();
	}

	internal static RecordOperationResult ExecuteCustomCodeForDeclaration(SPSite site, SPListItem item)
	{
		RecordOperationResult result = RecordOperationResult.CustomHandlerNotRun;
		object classForCustomRecordsCode = GetClassForCustomRecordsCode(site);
		if (classForCustomRecordsCode is IRecordDeclarationHandler recordDeclarationHandler)
		{
			result = recordDeclarationHandler.OnDeclare(item);
		}
		return result;
	}

	internal static RecordOperationResult ExecuteCustomCodeForUndeclaration(SPSite site, SPListItem item)
	{
		RecordOperationResult result = RecordOperationResult.CustomHandlerNotRun;
		object classForCustomRecordsCode = GetClassForCustomRecordsCode(site);
		if (classForCustomRecordsCode is IRecordUndeclarationHandler recordUndeclarationHandler)
		{
			result = recordUndeclarationHandler.OnUndeclare(item);
		}
		return result;
	}

	internal static object GetClassForCustomRecordsCode(SPSite site)
	{
		object result = null;
		string text = ((StringDictionary)(object)site.RootWeb.Properties)["ecm_SiteCustomRecordsClass"];
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('|');
			string assemblyString = array[0];
			string name = array[1];
			Assembly assembly = Assembly.Load(assemblyString);
			Type type = assembly.GetType(name, throwOnError: true, ignoreCase: false);
			result = Activator.CreateInstance(type);
		}
		return result;
	}

	internal static bool IsRecordsDeclarationCustomized(SPSite site)
	{
		bool result = false;
		string value = ((StringDictionary)(object)site.RootWeb.Properties)["ecm_SiteCustomRecordsClass"];
		if (!string.IsNullOrEmpty(value))
		{
			result = true;
		}
		return result;
	}

	public static void LockItem(SPListItem itemToLock, string lockName)
	{
		CommonUtilities.ConfirmNotNull((object)itemToLock, "itemToLock");
		SPWeb web = itemToLock.Web;
		SPList parentList = itemToLock.ParentList;
		SPSite site = web.Site;
		LockItem(itemToLock, lockName, parentList, web, site);
	}

	public static void LockItem(SPListItem itemToLock, string lockName, SPList parentList, SPWeb parentWeb, SPSite parentSite)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		CommonUtilities.ConfirmNotNull((object)itemToLock, "itemToLock");
		CommonUtilities.ConfirmNotNull((object)parentList, "parentList");
		CommonUtilities.ConfirmNotNull((object)parentWeb, "parentWeb");
		CommonUtilities.ConfirmNotNull((object)parentSite, "parentSite");
		if (DoesUserHavePermissionsToLock(parentList))
		{
			SPSite site = itemToLock.Web.Site;
			SPWeb web = itemToLock.Web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					SPListItem val2 = itemToLock;
					if (isNewUserToken)
					{
						val2 = CommonUtilities.GetListItemFromWeb(webElev, val2.Url);
					}
					LockItemAsSystem(val2, webElev, lockName);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, val);
			return;
		}
		throw new UnauthorizedAccessException();
	}

	internal static void LockItemAsSystem(SPListItem itemToLock, SPWeb web, string lockName)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		if (ItemLockParser.HasLock(itemToLock, lockName, "ecm_ItemLockHolders"))
		{
			return;
		}
		SPFile fileToLock = itemToLock.File;
		string itemUrl = itemToLock.Url;
		bool itemHasExistentFile = fileToLock != null && fileToLock.Exists;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Invalid comparison between Unknown and I4
			SPList parentList = itemToLock.ParentList;
			if (!GetBoolIprProperty(parentList, "ecm_ListReadyForLocking"))
			{
				ConfigureListForLockingAsSystem(parentList);
				itemToLock = CommonUtilities.GetListItemFromWeb(web, itemUrl);
			}
			if (IsLocked(itemToLock) && itemHasExistentFile && (int)fileToLock.CheckOutType != 2)
			{
				using (EventReceiverUtility.GetDisabledEventFiringScope())
				{
					fileToLock.UndoCheckOut();
				}
			}
			SetLockBitOnItem(itemToLock, lockName, addLock: true);
			ULS.SendTraceTag(926036577u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "LockItem: Updating lock bit on item {0}", itemUrl);
			try
			{
				itemToLock.IconOverlay = "lockoverlay.png";
			}
			catch (NotSupportedException)
			{
			}
			using (EventReceiverUtility.GetDisabledEventFiringScope())
			{
				itemToLock.SystemUpdate();
			}
			ULS.SendTraceTag(926036578u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "LockItem: Updated lock bit on item {0}", itemUrl);
			if (itemHasExistentFile)
			{
				SetCheckoutToSystemAccountIfApplicable(itemToLock, doCheckout: true);
			}
		});
		ULS.SendTraceTag(926036579u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "LockItem: Successfully locked item {0}", itemUrl);
	}

	internal static void ConfigureListForLockingAsSystem(SPList list)
	{
		if (!GetBoolIprProperty(list, "ecm_ListReadyForLocking"))
		{
			ULS.SendTraceTag(926036580u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "LockItem: Adding Event Handlers");
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)2, 1001);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)6, 1002);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)4, 1003);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)3, 1004);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)9, 1005);
			ULS.SendTraceTag(926036581u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "LockItem: Event Handlers Added");
			SetBoolIprProperty(list, "ecm_ListReadyForLocking", value: true, updateNow: true);
		}
	}

	internal static void ConfigureListForBlockingDeletion(SPList list)
	{
		if (!GetBoolIprProperty(list, "ecm_ListReadyForIPR"))
		{
			ULS.SendTraceTag(926036588u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "DeclareItem: Adding Event Handler");
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)3, 1000);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)9, 1000);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(list, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)2, 1000);
			ULS.SendTraceTag(926036589u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "DeclareItem: Event Handler Added");
			SetBoolIprProperty(list, "ecm_ListReadyForIPR", value: true, updateNow: true);
		}
	}

	private static bool ConfigureListFieldsForIPR(SPList list)
	{
		return ConfigureListFieldsForIPRAndOverlay(list, provisionRecordsFields: true);
	}

	internal static bool ConfigureListFieldsForIPRAndOverlay(SPList list, bool provisionRecordsFields)
	{
		bool flag = false;
		if (!GetBoolIprProperty(list, "ecm_ListFieldsReadyForIPR"))
		{
			SPWeb parentWeb = list.ParentWeb;
			SPFieldCollection fields = list.Fields;
			SPFieldCollection availableFields = parentWeb.AvailableFields;
			SPField fieldToEnsure = availableFields[FieldId.IconOverlay];
			flag = EnsureListField(fields, fieldToEnsure);
			if (provisionRecordsFields)
			{
				SPField fieldToEnsure2 = availableFields[FieldId.DeclaredRecord];
				SPField fieldToEnsure3 = availableFields[FieldId.HoldRecordStatus];
				flag |= EnsureListField(fields, fieldToEnsure2);
				flag |= EnsureListField(fields, fieldToEnsure3);
				SetBoolIprProperty(list, "ecm_ListFieldsReadyForIPR", value: true, updateNow: true);
				SetWebIPREnabled(parentWeb);
			}
		}
		return flag;
	}

	internal static bool ConfigureListForIPR(SPList list)
	{
		return ConfigureListForIPR(list, updateList: true);
	}

	internal static bool ConfigureListForIPR(SPList list, bool updateList)
	{
		bool result = false;
		RecordRestrictions recordDefinitionForSite = GetRecordDefinitionForSite(list.ParentWeb.Site);
		if (isActiveRestriction(recordDefinitionForSite, RecordRestrictions.BlockDelete))
		{
			ConfigureListForBlockingDeletion(list);
		}
		if (isActiveRestriction(recordDefinitionForSite, RecordRestrictions.BlockEdit))
		{
			ConfigureListForLockingAsSystem(list);
		}
		if (updateList)
		{
			result = ConfigureListFieldsForIPR(list);
		}
		return result;
	}

	internal static void CleanUpListEventReceivers(SPList list)
	{
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)2);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)6);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)4);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)3);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)9);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)10001);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)10004);
		Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(list, "ECM_RecordEventReceiver", (SPEventReceiverType)10002);
		SetBoolIprProperty(list, "ecm_ListReadyForLocking", value: false, updateNow: false);
		SetBoolIprProperty(list, "ecm_ListAutoDeclareReceiversReadyForIPR", value: false, updateNow: false);
		SetBoolIprProperty(list, "ecm_ListReadyForIPR", value: false, updateNow: true);
	}

	public static void ConfigureListForAutoDeclaration(SPList list, bool autoDeclare)
	{
		bool needUpdate = false;
		ConfigureListForAutoDeclarationCore(list, autoDeclare, updateNow: true, ref needUpdate);
	}

	internal static void ConfigureListForAutoDeclarationCore(SPList list, bool autoDeclare, bool updateNow, ref bool needUpdate)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		bool flag = false;
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (autoDeclare != ListUsesAutoDeclaration(list))
		{
			if (autoDeclare)
			{
				SPWeb parentWeb = list.ParentWeb;
				AddAutoDeclareEventHandlers(list);
				if (ConfigureListForIPR(list))
				{
					list = Utility.GetListFromWeb(parentWeb, list.RootFolder.Path);
				}
				if ((int)list.BaseType == 1 && !list.ForceCheckout)
				{
					list.ForceCheckout = true;
					flag = true;
				}
			}
			SetBoolIprPropertyCore(list, "ecm_AutoDeclareRecords", autoDeclare, updateNow: false, ref needUpdate);
		}
		if (updateNow && needUpdate)
		{
			list.RootFolder.Update();
			needUpdate = false;
		}
		if (flag)
		{
			list.Update();
		}
	}

	internal static void ConfigureListForAutoDeclarationCoreNoUpdate(SPList list)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		bool needUpdate = false;
		if (!ListUsesAutoDeclaration(list))
		{
			AddAutoDeclareEventHandlers(list);
			ConfigureListForIPR(list, updateList: false);
			SetBoolIprPropertyCore(list, "ecm_AutoDeclareRecords", true, updateNow: true, ref needUpdate);
		}
	}

	internal static void AddAutoDeclareEventHandlers(SPList list)
	{
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)10001, 1005, (SPEventReceiverSynchronization)1);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)10004, 1006, (SPEventReceiverSynchronization)1);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(eventReceivers, "ECM_RecordEventReceiver", typeof(HoldEventReceiver), (SPEventReceiverType)10002, 1007, (SPEventReceiverSynchronization)1);
	}

	internal static bool ListUsesAutoDeclaration(SPList list)
	{
		return GetBoolIprProperty(list, "ecm_AutoDeclareRecords");
	}

	public static void UnlockItem(SPListItem itemToUnlock, string lockName)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		CommonUtilities.ConfirmNotNull((object)itemToUnlock, "itemToUnlockNonElevated");
		SPList parentList = itemToUnlock.ParentList;
		if (DoesUserHavePermissionsToUnlock(parentList))
		{
			SPSite site = itemToUnlock.Web.Site;
			SPWeb web = itemToUnlock.Web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					SPListItem itemToUnlock2 = itemToUnlock;
					if (isNewUserToken)
					{
						itemToUnlock2 = CommonUtilities.GetListItemFromWeb(webElev, itemToUnlock.Url);
					}
					UnlockItemAsSystem(itemToUnlock2, webElev, lockName, isCheckedOutToSystem: true);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, val);
			return;
		}
		throw new UnauthorizedAccessException();
	}

	internal static bool UnlockItemAsSystem(SPListItem itemToUnlock, SPWeb web, string lockName, bool isCheckedOutToSystem)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		CodeToRun val = null;
		bool stillLocked = false;
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			ULS.SendTraceTag(946549367u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "UnlockItem: Disabled event firing");
			SPWeb obj = web;
			if (val == null)
			{
				val = (CodeToRun)delegate
				{
					//IL_0042: Unknown result type (might be due to invalid IL or missing references)
					//IL_0048: Invalid comparison between Unknown and I4
					if (IsLocked(itemToUnlock))
					{
						if (isCheckedOutToSystem && itemToUnlock.File != null && itemToUnlock.File.Exists && (int)itemToUnlock.File.CheckOutType == 2)
						{
							itemToUnlock.File.UndoCheckOut();
							itemToUnlock = CommonUtilities.GetListItemFromWeb(web, itemToUnlock.Url);
						}
						stillLocked = SetLockBitOnItem(itemToUnlock, lockName, addLock: false);
						ULS.SendTraceTag(926036583u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "UnlockItem: Updating lock bit on item {0}", itemToUnlock.Url);
						if (!stillLocked)
						{
							try
							{
								if (itemToUnlock.Properties.ContainsKey(Microsoft.Office.DocumentManagement.CommonUtility.StubPropertyKey))
								{
									itemToUnlock.IconOverlay = "linkoverlay.gif";
								}
								else
								{
									itemToUnlock.IconOverlay = null;
								}
							}
							catch (NotSupportedException)
							{
							}
						}
						itemToUnlock.SystemUpdate();
						ULS.SendTraceTag(926036584u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "UnlockItem: Updated lock bit on item {0}", itemToUnlock.Url);
						if (stillLocked && isCheckedOutToSystem)
						{
							itemToUnlock.File.CheckOut();
						}
					}
				};
			}
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(obj, val);
		}
		ULS.SendTraceTag(926036585u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0}", "UnlockItem: Reenabled event firing");
		ULS.SendTraceTag(926036587u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnlockItem: Successfully unlocked item {0}", itemToUnlock.Url);
		return stillLocked;
	}

	private static bool SetDeleteBlockBitOnItem(SPListItem item, string lockName, bool addLock)
	{
		bool flag = SetRestrictionBitOnItem(item, lockName, addLock, "ecm_ItemDeleteBlockHolders");
		SetDeleteBlockedStatus(item, flag);
		return flag;
	}

	private static bool SetLockBitOnItem(SPListItem item, string lockName, bool addLock)
	{
		bool flag = SetRestrictionBitOnItem(item, lockName, addLock, "ecm_ItemLockHolders");
		SetEditBlockedStatus(item, flag);
		return flag;
	}

	private static bool SetRestrictionBitOnItem(SPListItem item, string lockName, bool addLock, string propName)
	{
		object obj = item.Properties[propName];
		string text = SetRestrictionBitInObject(obj, lockName, addLock);
		item.Properties[propName] = text;
		return ItemLockParser.LockCount(text) > 0;
	}

	internal static string SetRestrictionBitInObject(object obj, string lockName, bool addLock)
	{
		string existingLocks = ((obj != null) ? obj.ToString() : string.Empty);
		if (addLock)
		{
			return ItemLockParser.AddLock(lockName, existingLocks);
		}
		return ItemLockParser.RemoveLock(lockName, existingLocks);
	}

	private static void SetCheckoutToSystemAccountIfApplicable(SPListItem item, bool doCheckout)
	{
		//IL_00ce: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		SPFile file = item.File;
		if (file == null)
		{
			return;
		}
		if (doCheckout)
		{
			if ((int)file.CheckOutType == 2)
			{
				SPResourcePath path = item.Path;
				int iD = ((SPMember)item.ParentList.ParentWeb.CurrentUser).ID;
				file.CheckOut();
				ULS.SendTraceTag(875854181u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SetCheckoutToSystemAccountIfApplicable: Checked file out to system: {0}.  Checked out to user ID: {1}, ", path, iD);
			}
			else if (!Utility.IsFileCheckedOutByUser(file, 1073741823))
			{
				throw new SPException();
			}
		}
		else
		{
			if ((int)file.CheckOutType == 2)
			{
				return;
			}
			try
			{
				if (Utility.IsFileCheckedOutByUser(file, 1073741823))
				{
					file.UndoCheckOut();
					ULS.SendTraceTag(875854182u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "SetCheckoutToSystemAccountIfApplicable: Discarded checkout to system: {0}. ", file.Path);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(875854185u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "An exception was thrown while attempting to undo a checkout of file {0}. Message = {1}, Stack = {2}", file.Path, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
			}
		}
	}

	internal static void SetHoldStatus(SPListItem item, bool value)
	{
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		if (value)
		{
			item[FieldId.HoldRecordStatus] = SetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)4096);
		}
		else
		{
			item[FieldId.HoldRecordStatus] = ResetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)4096);
		}
	}

	internal static void SetRecordStatus(SPListItem item, bool value)
	{
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		if (value)
		{
			item[FieldId.HoldRecordStatus] = SetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)16);
		}
		else
		{
			item[FieldId.HoldRecordStatus] = ResetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)16);
		}
	}

	internal static void SetDeleteBlockedStatus(SPListItem item, bool value)
	{
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		if (value)
		{
			item[FieldId.HoldRecordStatus] = SetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)256);
		}
		else
		{
			item[FieldId.HoldRecordStatus] = ResetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)256);
		}
	}

	internal static void SetEditBlockedStatus(SPListItem item, bool value)
	{
		int holdAndRecordStatus = getHoldAndRecordStatus(item);
		if (value)
		{
			item[FieldId.HoldRecordStatus] = SetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)1);
		}
		else
		{
			item[FieldId.HoldRecordStatus] = ResetBit(holdAndRecordStatus, (HoldAndRecordStatusMask)1);
		}
	}

	internal static int SetBit(int currentStatus, HoldAndRecordStatusMask mask)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		return currentStatus | mask;
	}

	private static int ResetBit(int currentStatus, HoldAndRecordStatusMask mask)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Expected I4, but got Unknown
		return currentStatus & ~mask;
	}

	public static void DeclareItemAsRecordWithDeclarationDate(SPListItem itemToDeclare, DateTime declarationDate)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigrationRecordDeclaration))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.InPlaceRecords_ErrorMessage_MethodNotEnabled));
		}
		CommonUtilities.ConfirmNotNull((object)itemToDeclare, "itemToDeclare");
		string url = itemToDeclare.Url;
		string url2 = itemToDeclare.Web.Site.Url;
		string serverRelativeUrl = itemToDeclare.Web.ServerRelativeUrl;
		DeclareItemAsRecord(itemToDeclare, isAutoDeclare: false);
		SPSite val = new SPSite(url2);
		try
		{
			SPWeb val2 = val.OpenWeb(serverRelativeUrl);
			itemToDeclare = val2.GetListItem(val2.Url + "/" + url);
			SetRecordDeclarationDate(itemToDeclare, declarationDate);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SetRecordDeclarationDate(SPListItem item, DateTime declareDate)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MigrationRecordDeclaration))
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.InPlaceRecords_ErrorMessage_MethodNotEnabled));
		}
		CommonUtilities.ConfirmNotNull((object)item, "itemToDeclare");
		if (!IsRecord(item))
		{
			throw new InvalidOperationException(Utility.GetResourceString(PolicyResourceManager.Ids.InPlaceRecords_ErrorMessage_ItemNotRecord, item.Url));
		}
		using (new DisabledEventsScope())
		{
			SPRegionalSettings val = item.Web.CurrentUser.RegionalSettings ?? item.Web.RegionalSettings;
			if (declareDate.Kind == DateTimeKind.Utc)
			{
				declareDate = val.TimeZone.UTCToLocalTime(declareDate);
			}
			((SPItem)item)["_vti_ItemDeclaredRecord"] = declareDate;
			item.SystemUpdate(false);
		}
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void DeclareItemAsRecord(SPListItem itemToDeclare)
	{
		CommonUtilities.ConfirmNotNull((object)itemToDeclare, "itemToDeclare");
		DeclareItemAsRecord(itemToDeclare, isAutoDeclare: false);
	}

	internal static void DeclareItemAsRecord(SPListItem itemToDeclare, bool isAutoDeclare)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		SPList parentList = itemToDeclare.ParentList;
		if (parentList != null && parentList.ParentWeb != null && parentList.ParentWeb.Site != null)
		{
			DeclareItemAsRecord(itemToDeclare, parentList.ParentWeb.CurrentUser, parentList, parentList.ParentWeb.Site.RootWeb, isAutoDeclare);
			return;
		}
		throw new SPException();
	}

	internal static void DeclareItemAsRecord(SPListItem itemToDeclareNonElevated, SPUser currentUser, SPList itemParentList, SPWeb rootWeb, bool isAutoDeclare)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		RecordRestrictions restrictions = RecordRestrictions.BlockDelete | RecordRestrictions.BlockEdit;
		if (SPUtility.ValidateFormDigest() && (isAutoDeclare || DoesUserHavePermissionsAndRestrictionsToDeclare(itemParentList, rootWeb, out restrictions)))
		{
			if (IsRecord(itemToDeclareNonElevated))
			{
				throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.InPlaceRecords_ErrorMessage_CantDeclareDeclaredFile));
			}
			SPSite site = itemToDeclareNonElevated.Web.Site;
			SPWeb web = itemToDeclareNonElevated.Web;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					SPListItem itemToDeclare = itemToDeclareNonElevated;
					if (isAutoDeclare)
					{
						restrictions = GetRecordDefinitionForSiteOnPropertyBag(siteElev.RootWeb.Properties);
					}
					if (isNewUserToken)
					{
						itemToDeclare = CommonUtilities.GetListItemFromWeb(webElev, itemToDeclareNonElevated.Path);
					}
					DeclareItemAsRecordAsSystem(itemToDeclare, webElev, restrictions, currentUser);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, val);
			return;
		}
		throw new UnauthorizedAccessException();
	}

	internal static bool DeclareItemAsRecordAsSystem(SPListItem itemToDeclare, SPWeb web, RecordRestrictions restrictions, SPUser user)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		web.AllowUnsafeUpdates = true;
		bool itemAlreadyLocked = false;
		bool listUpdated = false;
		CheckIfItemCanBeDeclaredRecord(itemToDeclare);
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			if (itemToDeclare.File != null && ((int)itemToDeclare.File.CheckOutType != 2 || (int)itemToDeclare.File.LockType != 2))
			{
				if ((int)itemToDeclare.File.LockType != 2)
				{
					throw new ItemCannotBeDeclaredUndeclaredRecordException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemCannotBeDeclaredARecord));
				}
				if (!Utility.IsFileCheckedOutByUser(itemToDeclare.File, 1073741823))
				{
					SPUser fileCheckedOutByUser = Utility.GetFileCheckedOutByUser(itemToDeclare.File);
					ULS.SendTraceTag(1681405807u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "DeclareItem Error: Item cannot be declared since it is checked out to {0}", (fileCheckedOutByUser != null) ? ((SPPrincipal)fileCheckedOutByUser).LoginName : "Unknown user");
					throw new ItemCannotBeDeclaredUndeclaredRecordException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemCannotBeDeclaredARecord));
				}
				if (!Utility.HasCheckedInVersion(itemToDeclare.File))
				{
					ULS.SendTraceTag(2373850u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "DeclareItem Error: Item cannot be declared since it doesn't have a checked in version");
					throw new ItemCannotBeDeclaredUndeclaredRecordException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemCannotBeDeclaredARecord));
				}
				itemToDeclare.File.UndoCheckOut();
				itemAlreadyLocked = true;
				itemToDeclare = CommonUtilities.GetListItemFromWeb(web, itemToDeclare.Path);
			}
		}
		ULS.SendTraceTag(4208098u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Declaring item {0} as a record.", itemToDeclare.Url);
		RecordOperationResult recordOperationResult = ExecuteCustomCodeForDeclaration(web.Site, itemToDeclare);
		if (recordOperationResult == RecordOperationResult.CancelRecordProcessing)
		{
			return false;
		}
		SPList parentList = itemToDeclare.ParentList;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, (CodeToRun)delegate
		{
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Invalid comparison between Unknown and I4
			if (isActiveRestriction(restrictions, RecordRestrictions.BlockDelete))
			{
				ConfigureListForBlockingDeletion(parentList);
			}
			bool flag = isActiveRestriction(restrictions, RecordRestrictions.BlockEdit);
			if (flag)
			{
				ConfigureListForLockingAsSystem(itemToDeclare.ParentList);
			}
			listUpdated = ConfigureListFieldsForIPR(parentList);
			if (listUpdated)
			{
				itemToDeclare = CommonUtilities.GetListItemFromWeb(web, itemToDeclare.Path);
			}
			SetRecordStatus(itemToDeclare, value: true);
			if (isActiveRestriction(restrictions, RecordRestrictions.BlockDelete))
			{
				BlockItemForDeletionAsSystem(itemToDeclare, "ecm_InPlaceRecordLock", blockItem: true, updateNow: false);
			}
			using (EventReceiverUtility.GetDisabledEventFiringScope())
			{
				itemToDeclare[FieldId.DeclaredRecord] = DateTime.Now;
				itemToDeclare.Properties["ecm_RecordRestrictions"] = restrictions.ToString();
				Expiration.OnScheduleChange(itemToDeclare, bUpdateItem: false);
				if (!flag)
				{
					ULS.SendTraceTag(926036590u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "DeclareItem: Updating Declare bit on item {0}", itemToDeclare.Url);
					itemToDeclare.SystemUpdate();
					ULS.SendTraceTag(926036591u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "DeclareItem: Updated Declare bit on item {0}, {1}", itemToDeclare.Url, itemToDeclare.Properties["ecm_RecordRestrictions"].ToString());
				}
				else
				{
					ULS.SendTraceTag(963851825u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "DeclareItem: Not updating declare bit on item yet because it will be locked.  Item: {0}", itemToDeclare.Url);
					LockItemAsSystem(itemToDeclare, web, "ecm_InPlaceRecordLock");
					ULS.SendTraceTag(963851826u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "DeclareItem: Item locked. Item: {0}", itemToDeclare.Url);
				}
				if (!flag && itemAlreadyLocked && itemToDeclare.File != null && (int)itemToDeclare.File.CheckOutType == 2)
				{
					itemToDeclare.File.CheckOut();
					ULS.SendTraceTag(963851827u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "DeclareItem: Item checked out because it was CheckedOut before DeclareItem was called. Item: {0}", itemToDeclare.Url);
				}
			}
			if (parentList.AllowDeletion)
			{
				SPList list = web.GetList(parentList.RootFolder.ServerRelativePath);
				list.AllowDeletion = false;
				list.Update();
			}
			Utility.WriteAuditEvent(itemToDeclare.Audit, PolicyResourceManager.Ids.AuditEvent_RecordDeclared, PolicyResourceManager.Ids.AuditSource_Records, ((SPMember)user).ID, string.Empty);
		});
		ULS.SendTraceTag(4035489u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully declared item {0} as a record.", itemToDeclare.Url);
		return listUpdated;
	}

	internal static void CheckIfItemCanBeDeclaredRecord(SPListItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder))
		{
			throw new ItemCannotBeDeclaredUndeclaredRecordException(Utility.GetResourceString(PolicyResourceManager.Ids.InPlaceRecords_ErrorMessage_CantDeclareFolder));
		}
	}

	internal static void BlockItemForDeletionAsSystem(SPListItem item, string lockName, bool blockItem, bool updateNow)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		bool flag = false;
		if (updateNow && IsLocked(item) && item.File != null && (int)item.File.CheckOutType != 2)
		{
			using (EventReceiverUtility.GetDisabledEventFiringScope())
			{
				item.File.UndoCheckOut();
			}
			flag = true;
		}
		SetDeleteBlockBitOnItem(item, lockName, blockItem);
		if (!updateNow)
		{
			return;
		}
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			((SPItem)item).Update();
			if (flag)
			{
				item.File.CheckOut();
			}
		}
	}

	public static void DeleteAllPreviousVersionsOfListItem(SPListItem item, bool deleteMajorVersions)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		HoldSettings holdSettings = new HoldSettings(item.Web.Site);
		DateTime createdDate = PreservationUtility.GetCreatedDate(item);
		DateTime modifiedDate = PreservationUtility.GetModifiedDate(item);
		if (holdSettings.IsOnHold(item.Web.ServerRelativeUrl, createdDate, modifiedDate))
		{
			ULS.SendTraceTag(1966743u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Item {0} is in a site that is preserved and cannot have any versions expired.", item.Url);
			return;
		}
		SPListItemVersionCollection versions = item.Versions;
		int count = ((SPBaseCollection)versions).Count;
		for (int num = count - 1; num >= 0; num--)
		{
			SPListItemVersion val = versions[num];
			if (!val.IsCurrentVersion && (deleteMajorVersions || (int)val.Level != 1))
			{
				val.Delete();
			}
		}
		if (item.File == null || !item.File.Exists)
		{
			return;
		}
		SPFileVersionCollection versions2 = item.File.Versions;
		int count2 = ((SPBaseCollection)versions2).Count;
		for (int num2 = count2 - 1; num2 >= 0; num2--)
		{
			SPFileVersion val2 = versions2[num2];
			if (!val2.IsCurrentVersion && (deleteMajorVersions || (int)val2.Level != 1))
			{
				val2.Delete();
			}
		}
	}

	public static void BulkDeclareItemsAsRecords(string itemStr, SPList parentList)
	{
		if (string.IsNullOrEmpty(itemStr))
		{
			throw new ArgumentNullException("itemStr");
		}
		if (parentList == null)
		{
			throw new ArgumentNullException("parentList");
		}
		SPWeb parentWeb = parentList.ParentWeb;
		SPUser currentUser = parentWeb.CurrentUser;
		SPWeb rootWeb = parentWeb.Site.RootWeb;
		BulkDeclareItemsAsRecords(itemStr, parentList, currentUser, rootWeb);
	}

	internal static void BulkDeclareItemsAsRecords(string itemStr, SPList parentList, SPUser currentUser, SPWeb rootWeb)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		if (DoesUserHavePermissionsAndRestrictionsToDeclare(parentList, rootWeb, out var restrictions))
		{
			SPResourcePath parentListUrl = parentList.RootFolder.Path;
			SPWeb parentWeb = parentList.ParentWeb;
			SPSite site = parentWeb.Site;
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, parentWeb, false, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
			{
				SPList parentList2 = parentList;
				if (isNewUserToken)
				{
					parentList2 = Utility.GetListFromWeb(webElev, parentListUrl);
				}
				BulkDeclareItemsAsRecordsAsSystem(itemStr, parentList2, webElev, restrictions, currentUser);
			});
			return;
		}
		throw new UnauthorizedAccessException();
	}

	internal static void BulkDeclareItemsAsRecordsAsSystem(string itemStr, SPList parentList, SPWeb elevatedWeb, RecordRestrictions restrictions, SPUser user)
	{
		string[] array = itemStr.Split('|');
		bool flag = false;
		string message = null;
		string[] array2 = array;
		foreach (string s in array2)
		{
			int num = int.Parse(s, CultureInfo.InvariantCulture);
			if (num == 0)
			{
				continue;
			}
			SPListItem val = null;
			try
			{
				val = parentList.GetItemById(num);
				if (!IsRecord(val))
				{
					DeclareItemAsRecordAsSystem(val, elevatedWeb, restrictions, user);
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(1700881460u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "BulkDeclareItemsAsRecordsAsSystem: Failed to get an item.  ItemId: {0}, Exception message: {1}", num, ex.Message);
				flag = true;
				message = Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemCannotBeDeclaredARecord);
			}
			catch (ItemCannotBeDeclaredUndeclaredRecordException ex2)
			{
				ULS.SendTraceTag(1651716197u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "BulkDeclareItemsAsRecordsAsSystem: Failed in declaring an item.  Item: {0}, Exception message: {1}", (val != null) ? val.Url : "<null>", ex2.Message);
				flag = true;
				message = ex2.Message;
			}
		}
		if (flag)
		{
			throw new ItemCannotBeDeclaredUndeclaredRecordException(message);
		}
	}

	internal static void BulkUndeclareAllItemsInList(SPList parentList)
	{
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(parentList, delegate(SPListItem item)
		{
			if (IsRecord(item))
			{
				UndeclareItemAsRecord(item);
			}
		}, delegate(SPListItem item, Exception e)
		{
			ULS.SendTraceTag(963210605u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "BulkUndeclareAllItemsInList: Failed in undeclaring an item.  Item: {0}, Exception message: {1}", (item != null) ? item.Url : "<null>", e.Message);
			return false;
		});
	}

	public static void BulkUndeclareItemsAsRecords(string itemStr, SPList parentList)
	{
		if (string.IsNullOrEmpty(itemStr))
		{
			throw new ArgumentNullException("itemStr");
		}
		if (parentList == null)
		{
			throw new ArgumentNullException("parentList");
		}
		bool flag = false;
		string message = null;
		string[] array = itemStr.Split('|');
		string[] array2 = array;
		foreach (string s in array2)
		{
			int num = int.Parse(s, CultureInfo.InvariantCulture);
			if (num == 0)
			{
				continue;
			}
			SPListItem val = null;
			try
			{
				val = parentList.GetItemById(num);
				if (IsRecord(val))
				{
					UndeclareItemAsRecord(val);
				}
			}
			catch (ItemCannotBeDeclaredUndeclaredRecordException ex)
			{
				ULS.SendTraceTag(1701917539u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "BulkUndeclareItemsAsRecordsAsSystem: Failed in undeclaring an item.  Item: {0}, Exception message: {1}", (val != null) ? val.Url : "<null>", ex.Message);
				flag = true;
				message = ex.Message;
			}
		}
		if (flag)
		{
			throw new ItemCannotBeDeclaredUndeclaredRecordException(message);
		}
	}

	internal static bool GetBoolIprProperty(SPList list, string propName)
	{
		return CommonUtilities.GetBoolIprProperty(list, propName);
	}

	public static bool IsInPlaceRecordsEnabled(SPList list)
	{
		CommonUtilities.ConfirmNotNull((object)list, "list");
		return GetBoolIprProperty(list, "ecm_ListFieldsReadyForIPR");
	}

	internal static bool GetListAllowsManualRecordDeclaration(SPList list, SPPropertyBag siteProperties)
	{
		if (GetBoolIprProperty(list, "ecm_IPRListUseListSpecific"))
		{
			return GetBoolIprProperty(list, "ecm_AllowManualDeclaration");
		}
		return GetAllowManualDeclarationForSiteOnPropertyBag(siteProperties);
	}

	internal static bool GetListSupportsDeleteBlocking(SPList list)
	{
		return GetBoolIprProperty(list, "ecm_ListReadyForIPR");
	}

	internal static void SetBoolIprProperty(SPList list, string propName, bool value, bool updateNow)
	{
		bool needUpdate = false;
		SetBoolIprPropertyCore(list, propName, value, updateNow, ref needUpdate);
	}

	internal static void SetBoolIprPropertyCore(SPList list, string propName, bool? value, bool updateNow, ref bool needUpdate)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (value != CommonUtilities.GetBoolIprPropertyCore(list, propName))
		{
			if (value.HasValue)
			{
				list.RootFolder.Properties[propName] = ((value == true) ? bool.TrueString : bool.FalseString);
			}
			else
			{
				list.RootFolder.Properties.Remove(propName);
			}
			needUpdate = true;
		}
		if (updateNow && needUpdate)
		{
			list.RootFolder.Update();
			needUpdate = false;
		}
	}

	private static void SetWebIPREnabled(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!((StringDictionary)(object)web.Properties).ContainsKey("ecm_WebHasIPREnabled"))
		{
			ULS.SendTraceTag(1651716198u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0} was not set on web ({1}), setting it to true", "ecm_WebHasIPREnabled", web.ServerRelativeUrl);
			((StringDictionary)(object)web.Properties).Add("ecm_WebHasIPREnabled", "true");
			web.Properties.Update();
		}
	}

	internal static bool IsInPlaceRecordsEnabled(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return ((StringDictionary)(object)web.Properties).ContainsKey("ecm_WebHasIPREnabled");
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void UndeclareItemAsRecord(SPListItem item)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)item, "item");
		SPListItem itemToUndeclareNonElevated = item;
		SPList parentList = itemToUndeclareNonElevated.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		SPWeb rootWeb = parentWeb.Site.RootWeb;
		SPUser user = parentWeb.CurrentUser;
		if (SPUtility.ValidateFormDigest() && DoesUserHavePermissionsToUndeclare(parentList, rootWeb))
		{
			string restrictions = itemToUndeclareNonElevated.Properties["ecm_RecordRestrictions"]?.ToString();
			int holdAndRecordStatus = getHoldAndRecordStatus(item);
			if (!string.IsNullOrEmpty(restrictions) || holdAndRecordStatus != 0)
			{
				if (string.IsNullOrEmpty(restrictions))
				{
					ULS.SendTraceTag(21628806u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UndeclareItem: Item does not have RestrictionsProperty: {0}", item.Url);
				}
				SPListItem itemToUndeclare = null;
				SPWeb web = itemToUndeclareNonElevated.Web;
				SPSite site = web.Site;
				bool bIsCheckoutUndone = false;
				CommonUtilities.RunWithElevatedSiteAndWebEx(site, web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite site2, SPWeb val, bool isNewUserToken)
				{
					//IL_0051: Unknown result type (might be due to invalid IL or missing references)
					//IL_0057: Invalid comparison between Unknown and I4
					//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
					//IL_03ca: Invalid comparison between Unknown and I4
					if (Utility.HasCheckedInVersion(itemToUndeclareNonElevated.File))
					{
						itemToUndeclare = CommonUtilities.GetListItemFromWeb(val, itemToUndeclareNonElevated.Path);
						if (itemToUndeclare.File != null && (int)itemToUndeclare.File.CheckOutType != 2)
						{
							if (Utility.IsFileCheckedOutByUser(itemToUndeclare.File, 1073741823))
							{
								using (EventReceiverUtility.GetDisabledEventFiringScope())
								{
									itemToUndeclare.File.UndoCheckOut();
									bIsCheckoutUndone = true;
									itemToUndeclare = CommonUtilities.GetListItemFromWeb(val, itemToUndeclareNonElevated.Path);
								}
							}
							else
							{
								SPUser fileCheckedOutByUser = Utility.GetFileCheckedOutByUser(itemToUndeclare.File);
								if (string.Equals(((SPPrincipal)fileCheckedOutByUser).LoginName, ((SPPrincipal)user).LoginName, StringComparison.Ordinal))
								{
									ULS.SendTraceTag(3446943u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UneclareItem: Item is checked out to the current user.  Undeclare to process with non-elevated item.");
									itemToUndeclare = itemToUndeclareNonElevated;
								}
								else
								{
									if (!user.IsSiteAdmin || string.IsNullOrEmpty(restrictions) || !restrictions.Contains(RecordRestrictions.BlockEdit.ToString()))
									{
										ULS.SendTraceTag(1681405808u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UneclareItem Error: Item cannot be undeclared since it is checked out to {0}", (fileCheckedOutByUser != null) ? ((SPPrincipal)fileCheckedOutByUser).LoginName : "Unknown user");
										throw new ItemCannotBeDeclaredUndeclaredRecordException(Utility.GetResourceString(PolicyResourceManager.Ids.ExceptionItemCannotBeUndeclaredARecord));
									}
									ULS.SendTraceTag(5007239u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UneclareItem: Item is checked out to another user, and a site administrator wishes to undeclare.  Discarding check-out so the process can continue.");
									using (EventReceiverUtility.GetDisabledEventFiringScope())
									{
										itemToUndeclare.File.UndoCheckOut();
										bIsCheckoutUndone = true;
										itemToUndeclare = CommonUtilities.GetListItemFromWeb(val, itemToUndeclareNonElevated.Path);
									}
								}
							}
						}
					}
					else
					{
						ULS.SendTraceTag(1966744u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "UneclareItem: Item does not have a checked-in version.  Proceding with non-elevated instance.");
						itemToUndeclare = itemToUndeclareNonElevated;
					}
					bool flag = IsLocked(itemToUndeclareNonElevated);
					bool flag2 = false;
					ULS.SendTraceTag(4208099u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Undeclaring item: {0}", itemToUndeclare.Url);
					if (GetClassForCustomRecordsCode(site2) is IRecordUndeclarationHandler)
					{
						RecordOperationResult recordOperationResult = ExecuteCustomCodeForUndeclaration(site2, itemToUndeclare);
						if (recordOperationResult == RecordOperationResult.CancelRecordProcessing)
						{
							return;
						}
					}
					SetRecordStatus(itemToUndeclare, value: false);
					BlockItemForDeletionAsSystem(itemToUndeclare, "ecm_InPlaceRecordLock", blockItem: false, updateNow: false);
					if (!string.IsNullOrEmpty(restrictions))
					{
						itemToUndeclare.Properties["ecm_RecordRestrictions"] = string.Empty;
					}
					itemToUndeclare[FieldId.DeclaredRecord] = null;
					Expiration.OnScheduleChange(itemToUndeclare, bUpdateItem: false);
					using (EventReceiverUtility.GetDisabledEventFiringScope())
					{
						itemToUndeclare[FieldId.DeclaredRecord] = null;
						ULS.SendTraceTag(875854386u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "UndeclareItem: Updating Declare bit on item {0}", itemToUndeclare.Url);
						itemToUndeclare.SystemUpdate();
						ULS.SendTraceTag(875854387u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "UndeclareItem: Updated Declare bit on item {0}, {1}", itemToUndeclare.Url, itemToUndeclare.Properties["ecm_RecordRestrictions"].ToString());
						if (flag)
						{
							flag2 = UnlockItemAsSystem(itemToUndeclare, val, "ecm_InPlaceRecordLock", isCheckedOutToSystem: false);
						}
						if (bIsCheckoutUndone && flag2 && itemToUndeclare.File != null && (int)itemToUndeclare.File.CheckOutType == 2)
						{
							itemToUndeclare.File.CheckOut();
						}
					}
					Utility.WriteAuditEvent(itemToUndeclare.Audit, PolicyResourceManager.Ids.AuditEvent_RecordUndeclared, PolicyResourceManager.Ids.AuditSource_Records, ((SPMember)user).ID, string.Empty);
				});
				ULS.SendTraceTag(875854388u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UndeclareItem: Item successfully undeclared as a record: {0}", itemToUndeclare.Url);
			}
			else
			{
				ULS.SendTraceTag(21628807u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UndeclareItem: Item does not need to  undeclared as a record: {0}", item.Url);
			}
			return;
		}
		throw new UnauthorizedAccessException();
	}

	[Obsolete("TODO(SCrock): Remove this overload.")]
	public static RecordRestrictions GetRecordDefinitionForSite(Guid siteId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(siteId);
		try
		{
			return GetRecordDefinitionForSite(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static RecordRestrictions GetRecordDefinitionForSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return GetRecordDefinitionForSiteOnPropertyBag(site.RootWeb.Properties);
	}

	internal static RecordRestrictions GetRecordDefinitionForSiteOnPropertyBag(SPPropertyBag bag)
	{
		RecordRestrictions result = RecordRestrictions.None;
		if (!string.IsNullOrEmpty(((StringDictionary)(object)bag)["ecm_SiteRecordRestrictions"]))
		{
			result = (RecordRestrictions)Enum.Parse(typeof(RecordRestrictions), ((StringDictionary)(object)bag)["ecm_SiteRecordRestrictions"]);
		}
		return result;
	}

	public static RecordDeclarationPermissions GetDeclareByPermissionsForSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return GetDeclareByPermissionsForSiteOnPropertyBag(site.RootWeb.Properties);
	}

	internal static RecordDeclarationPermissions GetDeclareByPermissionsForSiteOnPropertyBag(SPPropertyBag bag)
	{
		string value = ((StringDictionary)(object)bag)["ecm_SiteRecordDeclarationBy"];
		if (string.IsNullOrEmpty(value))
		{
			return RecordDeclarationPermissions.AllListContributors;
		}
		return (RecordDeclarationPermissions)Enum.Parse(typeof(RecordDeclarationPermissions), value);
	}

	public static RecordDeclarationPermissions GetUndeclareByPermissionsForSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return GetUndeclareByPermissionsForSiteOnPropertyBag(site.RootWeb.Properties);
	}

	internal static bool IsRecordsCenter(SPWeb web)
	{
		return string.CompareOrdinal(web.WebTemplate, "OFFILE") == 0;
	}

	internal static RecordDeclarationPermissions GetUndeclareByPermissionsForSiteOnPropertyBag(SPPropertyBag bag)
	{
		string value = ((StringDictionary)(object)bag)["ecm_SiteRecordUndeclarationBy"];
		if (string.IsNullOrEmpty(value))
		{
			return RecordDeclarationPermissions.OnlyAdmins;
		}
		return (RecordDeclarationPermissions)Enum.Parse(typeof(RecordDeclarationPermissions), value);
	}

	internal static bool GetAllowManualDeclarationForSiteOnPropertyBag(SPPropertyBag bag)
	{
		string value = ((StringDictionary)(object)bag)["ecm_SiteRecordDeclarationDefault"];
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		return bool.Parse(value);
	}

	internal static bool GetBoolValueFromHashtable(Hashtable table, string key)
	{
		bool result = false;
		object obj = table[key];
		string value = string.Empty;
		if (obj != null)
		{
			value = obj.ToString();
		}
		if (!string.IsNullOrEmpty(value) && !bool.TryParse(value, out result))
		{
			return false;
		}
		return result;
	}

	[Obsolete("TODO(SCrock): Remove this overload.")]
	public static void SetRecordDefinitionForSite(Guid siteId, RecordRestrictions restrictions)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(siteId);
		try
		{
			SetRecordDefinitionForSite(val, restrictions);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void SetRecordDefinitionForSite(SPSite site, RecordRestrictions restrictions)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (isActiveRestriction(restrictions, RecordRestrictions.BlockEdit) && !isActiveRestriction(restrictions, RecordRestrictions.BlockDelete))
		{
			throw new ArgumentException(Utility.GetResourceString(PolicyResourceManager.Ids.RecordSettings_Definition_NoBlockEditWithoutDelete));
		}
		((StringDictionary)(object)site.RootWeb.Properties)["ecm_SiteRecordRestrictions"] = restrictions.ToString();
		site.RootWeb.Properties.Update();
	}

	internal static bool GetCachedAllowManualRecordDeclarationSetting(ICachedList list, Hashtable siteProperties)
	{
		if (list.RecordsUseListSetting)
		{
			return list.RecordsAllowManualDeclareSetting;
		}
		return GetCachedAllowManualDeclarationSiteSetting(siteProperties);
	}

	private static bool GetCachedAllowManualDeclarationSiteSetting(Hashtable siteProperties)
	{
		string text = string.Empty;
		string text2 = "ecm_SiteRecordDeclarationDefault";
		bool flag = false;
		try
		{
			text = siteProperties[text2.ToLower(CultureInfo.InvariantCulture)] as string;
		}
		catch (KeyNotFoundException)
		{
		}
		return !string.IsNullOrEmpty(text) && text.ToString().Equals(bool.TrueString, StringComparison.OrdinalIgnoreCase);
	}

	internal static RecordDeclarationPermissions GetCachedDeclarePermissions(Hashtable siteProperties)
	{
		return GetCachedPermissions(siteProperties, "ecm_SiteRecordDeclarationBy");
	}

	internal static RecordDeclarationPermissions GetCachedUndeclarePermissions(Hashtable siteProperties)
	{
		return GetCachedPermissions(siteProperties, "ecm_SiteRecordUndeclarationBy");
	}

	private static RecordDeclarationPermissions GetCachedPermissions(Hashtable properties, string permissionKey)
	{
		string value = string.Empty;
		try
		{
			value = properties[permissionKey.ToLower(CultureInfo.InvariantCulture)] as string;
		}
		catch (KeyNotFoundException)
		{
		}
		if (string.IsNullOrEmpty(value))
		{
			return RecordDeclarationPermissions.AllListContributors;
		}
		return (RecordDeclarationPermissions)Enum.Parse(typeof(RecordDeclarationPermissions), value);
	}

	public static bool IsOnHold(SPListItem item)
	{
		return CommonUtilities.IsOnHold(item);
	}

	public static bool IsDeleteBlocked(SPListItem item)
	{
		return CommonUtilities.IsDeleteBlocked(item);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static bool IsRecord(SPListItem item)
	{
		return CommonUtilities.IsRecord(item);
	}

	public static DateTime? RecordDeclarationDate(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		if (!IsRecord(item))
		{
			return null;
		}
		return (DateTime?)item[FieldId.DeclaredRecord];
	}

	public static bool IsInPlaceRecordsEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPFeature val = null;
		try
		{
			val = site.Features[DlcFeatureIds.InPlaceRecords];
		}
		catch (ArgumentException)
		{
		}
		return val != null;
	}

	public static bool IsLocked(SPListItem item)
	{
		return IsLocked(item, checkParentList: true);
	}

	internal static bool IsLocked(SPListItem item, bool checkParentList)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		int holdAndRecordStatus = CommonUtilities.GetHoldAndRecordStatus(item, checkParentList);
		return ((ulong)holdAndRecordStatus & 1uL) != 0;
	}

	internal static bool HasRecords(SPList list)
	{
		if (GetBoolIprProperty(list, "ecm_ListFieldsReadyForIPR"))
		{
			SPField val = CommonUtilities.TryGetField(list.Fields, FieldId.HoldRecordStatus);
			if (val != null)
			{
				return Microsoft.Office.DocumentManagement.CommonUtility.CheckIfListContainsEx(val.Indexed ? Hold.HasRecordsQueryIndexedForList : Hold.HasRecordsQuery, list, null, fRecursive: true, fDefaultOnThrottle: true);
			}
		}
		return false;
	}

	private static int getHoldAndRecordStatus(SPListItem item)
	{
		return CommonUtilities.getHoldAndRecordStatus(item);
	}

	internal static bool DoesUserHavePermissionsToLock(SPList list)
	{
		return ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048);
	}

	internal static bool DoesUserHavePermissionsToUnlock(SPList list)
	{
		return DoesUserHavePermissionsToLock(list);
	}

	internal static bool DoesUserHavePermissionsAndRestrictionsToDeclare(SPList list, SPWeb rootWeb, out RecordRestrictions restrictions)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		RecordDeclarationPermissions perms = RecordDeclarationPermissions.Invalid;
		RecordRestrictions tempRestrictions = RecordRestrictions.BlockDelete | RecordRestrictions.BlockEdit;
		if (SecurityUtilities.DoesUserHaveAccessToRootwebProperties(list.ParentWeb.Site))
		{
			perms = GetDeclareByPermissionsForSiteOnPropertyBag(rootWeb.Properties);
			restrictions = GetRecordDefinitionForSiteOnPropertyBag(rootWeb.Properties);
		}
		else
		{
			SPSite site = list.ParentWeb.Site;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					perms = GetDeclareByPermissionsForSiteOnPropertyBag(webElev.Properties);
					tempRestrictions = GetRecordDefinitionForSiteOnPropertyBag(webElev.Properties);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, rootWeb, true, false, val);
			restrictions = tempRestrictions;
		}
		return DoesUserHavePermissionsBasedOnListProperty(list, perms);
	}

	internal static bool CachedDoesUserHavePermissionsToDeclare(SPList list, Hashtable rootWebProperties)
	{
		RecordDeclarationPermissions cachedDeclarePermissions = GetCachedDeclarePermissions(rootWebProperties);
		return DoesUserHavePermissionsBasedOnListProperty(list, cachedDeclarePermissions);
	}

	internal static bool DoesUserHavePermissionsToUndeclare(SPList list, SPWeb rootWeb)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		RecordDeclarationPermissions perms = RecordDeclarationPermissions.Invalid;
		if (SecurityUtilities.DoesUserHaveAccessToRootwebProperties(list.ParentWeb.Site))
		{
			perms = GetUndeclareByPermissionsForSiteOnPropertyBag(rootWeb.Properties);
		}
		else
		{
			SPSite site = list.ParentWeb.Site;
			if (val == null)
			{
				val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
				{
					perms = GetUndeclareByPermissionsForSiteOnPropertyBag(webElev.Properties);
				};
			}
			CommonUtilities.RunWithElevatedSiteAndWebEx(site, rootWeb, true, false, val);
		}
		return DoesUserHavePermissionsBasedOnListProperty(list, perms);
	}

	internal static bool CachedDoesUserHavePermissionsToUndeclare(SPList list, Hashtable rootWebProperties)
	{
		RecordDeclarationPermissions cachedUndeclarePermissions = GetCachedUndeclarePermissions(rootWebProperties);
		return DoesUserHavePermissionsBasedOnListProperty(list, cachedUndeclarePermissions);
	}

	private static bool DoesUserHavePermissionsBasedOnListProperty(SPList list, RecordDeclarationPermissions perms)
	{
		if (list == null)
		{
			return false;
		}
		return perms switch
		{
			RecordDeclarationPermissions.AllListContributors => ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)4), 
			RecordDeclarationPermissions.OnlyAdmins => ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048), 
			_ => false, 
		};
	}

	internal static bool EnsureListField(SPFieldCollection listFields, SPField fieldToEnsure)
	{
		bool flag = false;
		flag = !listFields.ContainsField(fieldToEnsure.InternalName);
		if (flag)
		{
			listFields.Add(fieldToEnsure);
		}
		return flag;
	}

	internal static bool isActiveRestriction(RecordRestrictions currentRestrictions, RecordRestrictions checkForThisRestriction)
	{
		return (currentRestrictions & checkForThisRestriction) == checkForThisRestriction;
	}

	public static void BypassLocks(SPListItem item, BypassLockedItemDelegateMethod callWithLockingBypassed)
	{
		CommonUtilities.BypassLocks(item, callWithLockingBypassed);
	}
}
