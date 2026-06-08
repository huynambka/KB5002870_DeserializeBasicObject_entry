using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Discovery;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Preservation;

internal class PreservationUtility
{
	private enum ContentTypeHandler
	{
		Blog,
		Wiki,
		Page,
		Document,
		Folder,
		Other
	}

	private const string CreatedDateFieldId = "Created_x0020_Date";

	private const string ModifiedDateFieldId = "Last_x0020_Modified";

	private const int ListTemplateType = 1310;

	private const string MKEY_DocStoreVersion = "vti_docstoreversion";

	private const string AuthHeaderKey = "WWW-Authenticate";

	private const char AuthHeaderSplitChar = ',';

	private const string BasicAuthKey = "BASIC";

	private const int RetentionDays = 30;

	private static bool isSpoMarker;

	private static Guid SetPreservationDatePreserved = new Guid("1B2ED333-4342-44CE-B4B9-F547B36C9DF9");

	private static Guid HandlePreservationException = new Guid("687D7329-763F-41E3-9CBC-96B70BC9B52C");

	private static Guid UseVersionIDForPreservation = new Guid("7FC451FC-ABED-4AE9-A8C4-5530A776698B");

	private static Guid UseTrimUrlSuffixKillSwitch = new Guid("FCE0CBE3-3611-4E37-A3F0-009CAEC16EC5");

	private static Guid UseActivateRecordResourcesKillSwitch = new Guid("9544AAA4-E904-4B50-AC5C-957F37B2C39E");

	private static Guid HandleUserNotFoundKillSwitch = new Guid("E246E36D-1D27-48B5-81ED-8F69411B826A");

	private static Guid UpdateItemDirectlyKillSwitch = new Guid("280E0762-A270-4727-9B14-E739BC61AB61");

	private static readonly string RetentionSchedule = string.Format(CultureInfo.InvariantCulture, "<data>\r\n    <formula id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn\">\r\n        <number>{0}</number>\r\n        <property>{1}</property>\r\n        <period>days</period>\r\n    </formula>\r\n    <action type=\"action\" id=\"Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete\" />\r\n</data>", new object[2]
	{
		30,
		DlcFieldInternalNames.PreservationDatePreserved
	});

	private static DateTime GetDateField(SPListItem item, string fieldInternalName)
	{
		DateTime result = DateTime.MaxValue;
		if (item != null && !DateTime.TryParse((string)((SPItem)item)[fieldInternalName], out result))
		{
			result = DateTime.MaxValue;
		}
		return result;
	}

	internal static DateTime GetCreatedDate(SPListItem item)
	{
		return GetDateField(item, "Created_x0020_Date");
	}

	internal static DateTime GetModifiedDate(SPListItem item)
	{
		return GetDateField(item, "Last_x0020_Modified");
	}

	public static bool ShouldSetPreservationDatePreserved()
	{
		return !SPKillSwitch.IsActivated(SetPreservationDatePreserved, "11/15/2017", "SetPreservationDatePreserved");
	}

	private static bool ShouldHandlePreservationException()
	{
		return !SPKillSwitch.IsActivated(HandlePreservationException, "04/20/2017", "HandlePreservationException");
	}

	private static bool ShouldUseVersionIDForPreservation()
	{
		return !SPKillSwitch.IsActivated(UseVersionIDForPreservation, "04/20/2017", "UseVersionIDForPreservation");
	}

	private static bool UseTrimUrlSuffix()
	{
		return !SPKillSwitch.IsActivated(UseTrimUrlSuffixKillSwitch, "3/2/2017", "UseTrimUrlSuffix");
	}

	private static bool UseActivateRecordResources()
	{
		return !SPKillSwitch.IsActivated(UseActivateRecordResourcesKillSwitch, "3/17/2017", "UseActivateRecordResources");
	}

	private static bool ShouldHandleUserNotFound()
	{
		return !SPKillSwitch.IsActivated(HandleUserNotFoundKillSwitch, "09/12/2017", "HandleUserNotFoundKillSwitch");
	}

	private static bool ShouldUpdateItemDirectly()
	{
		return !SPKillSwitch.IsActivated(UpdateItemDirectlyKillSwitch, "11/10/2017", "UpdateItemDirectlyKillSwitch");
	}

	private static DateTime GetItemDateTimeProperty(SPListItem item, Guid fieldId)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (!((SPItem)item).Fields.Contains(fieldId))
		{
			return DateTime.MinValue;
		}
		return (DateTime)item[fieldId];
	}

	private static DateTime GetItemModified(SPListItem item)
	{
		return GetItemDateTimeProperty(item, SPBuiltInFieldId.Modified);
	}

	private static DateTime GetItemModifiedInUTC(SPListItem item)
	{
		DateTime dateTime = GetItemDateTimeProperty(item, SPBuiltInFieldId.Modified);
		if (!DateTime.Equals(dateTime, DateTime.MinValue))
		{
			dateTime = item.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
		}
		return dateTime;
	}

	internal static bool IsPreservationList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPResourcePath serverRelativePath = EcmCommonUrls.GetServerRelativePath(list.ParentWeb, EcmCommonUrls.Id.PreservationList);
		return StringComparer.OrdinalIgnoreCase.Compare(SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath)) == 0;
	}

	private static void RegisterRetentionForList(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (!IsPreservationList(list))
		{
			throw new ArgumentException("list");
		}
		ListPolicySettings listPolicySettings = new ListPolicySettings(list);
		listPolicySettings.UseListPolicy = true;
		listPolicySettings.SetRetentionSchedule(list.RootFolder.ServerRelativePath, RetentionSchedule, string.Empty);
		listPolicySettings.Update();
	}

	internal static SPList EnsurePreservationList(SPWeb elevatedWeb)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Ensuring preservation list for: " + elevatedWeb.Url);
		try
		{
			return EnsurePreservationListCore(elevatedWeb);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static SPList EnsurePreservationListCore(SPWeb elevatedWeb)
	{
		//IL_00d8: Expected O, but got Unknown
		string serverRelativeUrl = elevatedWeb.ServerRelativeUrl;
		if (!EcmCommonUrls.TryGetList(elevatedWeb, EcmCommonUrls.Id.PreservationList, out var list))
		{
			if (UseActivateRecordResources())
			{
				try
				{
					HoldSettings.EnsureFeatureActivated(elevatedWeb.Site.Features, DlcFeatureIds.RecordResources);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22110673u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Fail to activate RecordResources feature on site: {0}. Exception: {1}", elevatedWeb.Site.Url, ex.ToString());
				}
			}
			try
			{
				Guid guid = elevatedWeb.Lists.Add(Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationListName), Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationListDesc), EcmCommonUrls.GetUrl(elevatedWeb, EcmCommonUrls.Id.PreservationList), DlcFeatureIds.Preservation.ToString(), 1310, "100");
				list = elevatedWeb.Lists[guid];
				((SPSecurableObject)list).BreakRoleInheritance(false, true);
				RegisterRetentionForList(list);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				if (!ShouldHandlePreservationException() || ex3.ErrorCode != -2130575342)
				{
					ULS.SendTraceTag(22630550u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation List creation failed in web: {0}. Exception: {1}", serverRelativeUrl, ((object)ex3).ToString());
					throw;
				}
				ULS.SendTraceTag(22630548u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Preservation List creation failed in web: {0} because the list already exists.", serverRelativeUrl);
				SPWeb val = elevatedWeb.Site.OpenWeb(elevatedWeb.ID);
				try
				{
					if (!EcmCommonUrls.TryGetList(val, EcmCommonUrls.Id.PreservationList, out list))
					{
						ULS.SendTraceTag(22630549u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Fail to get preservation list in web: {0}", serverRelativeUrl);
						throw;
					}
					((SPSecurableObject)list).BreakRoleInheritance(false, true);
					RegisterRetentionForList(list);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(18494292u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Preservation List creation failed in web: {0}. Exception: {1} ", serverRelativeUrl, ex4.ToString());
				throw;
			}
		}
		return list;
	}

	internal static void HandleCopyOnWrite(SPItemEventProperties properties, bool deleteItemEvent, bool deleteAttachmentEvent, bool isTenantHold = false)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		ULS.SendTraceTag(18494293u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Entered HandleCopyOnWrite for event {0}", ((SPEventPropertiesBase)properties).EventType);
		SPMaxSPRequestResourcesScope val = new SPMaxSPRequestResourcesScope(50);
		try
		{
			int activeSPRequestsInThread = SPRequestManager.ActiveSPRequestsInThread;
			ULS.SendTraceTag(24405214u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Starting a HandleCopyOnWriteCore with {0} active SPRequest objects", activeSPRequestsInThread);
			SPMonitoredScope val2 = new SPMonitoredScope("PreservationUtility.HandleCopyOnWrite");
			try
			{
				HandleCopyOnWriteCore(properties, deleteItemEvent, deleteAttachmentEvent, isTenantHold);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			ULS.SendTraceTag(24405215u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "The navigation HandleCopyOnWriteCore {0} active SPRequest objects; difference is {1}", SPRequestManager.ActiveSPRequestsInThread, SPRequestManager.ActiveSPRequestsInThread - activeSPRequestsInThread);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void HandleCopyOnWriteCore(SPItemEventProperties properties, bool deleteItemEvent, bool deleteAttachmentEvent, bool isTenantHoldEventReceiver)
	{
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Invalid comparison between Unknown and I4
		//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a13: Expected O, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Invalid comparison between Unknown and I4
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Invalid comparison between Unknown and I4
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Invalid comparison between Unknown and I4
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Invalid comparison between Unknown and I4
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Invalid comparison between Unknown and I4
		bool flag = false;
		if (Utility.IsInContentDeploymentContext() || CheckSiteIsProvisionedKillSwitch.IsInWebProvisioning(properties.Web))
		{
			ULS.SendTraceTag(18494294u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Event is in a Content Deployment context or web provisioning");
			return;
		}
		if (properties.ListId == Guid.Empty)
		{
			ULS.SendTraceTag(18494295u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Skipping preservation processing...only items in lists can be preserved");
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PreservationEventReceiver", TaggingUtilities.ReserveTag(21553502u), TaggingUtilities.ReserveTag(21553503u), TaggingUtilities.ReserveTag(21553504u), (SPLogType)1);
		string text = string.Empty;
		try
		{
			CodeToRunElevated val = null;
			CodeToRunElevated val2 = null;
			bool flag2 = false;
			bool isOnSiteHold = false;
			bool flag3 = false;
			DateTime dateTime = DateTime.MinValue;
			DateTime lastSiteHoldAddedDate = DateTime.MinValue;
			DateTime lastTenantHoldAddedDate = DateTime.MinValue;
			DateTime createdDate = GetCreatedDate(properties.ListItem);
			DateTime modifiedDate = GetModifiedDate(properties.ListItem);
			HoldSettings settings = null;
			if (!isTenantHoldEventReceiver)
			{
				try
				{
					settings = new HoldSettings(properties.Site);
					isOnSiteHold = settings.IsOnHold(properties.RelativeWebPath, createdDate, modifiedDate, out lastSiteHoldAddedDate);
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(18494296u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "UnauthorizedAccessException: Unable to load HoldSettings in current security context. Trying again elevated");
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							//IL_0016: Expected O, but got Unknown
							SPSite val6 = new SPSite(((SPEventPropertiesBase)properties).SiteId);
							try
							{
								settings = new HoldSettings(val6);
								isOnSiteHold = settings.IsOnHold(properties.RelativeWebPath, createdDate, modifiedDate, out lastSiteHoldAddedDate);
							}
							finally
							{
								((IDisposable)val6)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				flag2 = isOnSiteHold;
				dateTime = lastSiteHoldAddedDate;
			}
			else if (properties.Web.TenantHoldEnabled)
			{
				try
				{
					settings = new HoldSettings(properties.Site);
					isOnSiteHold = settings.IsOnHold(properties.RelativeWebPath, createdDate, modifiedDate, out lastSiteHoldAddedDate);
				}
				catch (UnauthorizedAccessException)
				{
					ULS.SendTraceTag(18681951u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "UnauthorizedAccessException: Unable to load HoldSettings in current security context. Trying again elevated");
					if (val2 == null)
					{
						val2 = (CodeToRunElevated)delegate
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							//IL_0016: Expected O, but got Unknown
							SPSite val6 = new SPSite(((SPEventPropertiesBase)properties).SiteId);
							try
							{
								settings = new HoldSettings(val6);
								isOnSiteHold = settings.IsOnHold(properties.RelativeWebPath, createdDate, modifiedDate, out lastSiteHoldAddedDate);
							}
							finally
							{
								((IDisposable)val6)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val2);
				}
				flag3 = IsOnTenantHold(properties, createdDate, modifiedDate, settings, out lastTenantHoldAddedDate);
				if (isOnSiteHold && (lastSiteHoldAddedDate > lastTenantHoldAddedDate || dateTime > modifiedDate || deleteItemEvent || deleteAttachmentEvent))
				{
					ULS.SendTraceTag(18681952u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "There is a site hold handling preservation already. Skip and let that site hold receivers to handle this.");
					sPReliabilityMonitor.Success();
					return;
				}
				flag2 = flag3;
				dateTime = lastTenantHoldAddedDate;
			}
			if (!flag2 && (int)((SPEventPropertiesBase)properties).EventType == 3 && properties.Web.TenantTagPolicyEnabled)
			{
				SPListItem listItem = properties.ListItem;
				if (listItem != null && listItem.ComplianceInfo != null && listItem.ComplianceInfo.TagPolicyHold && properties.Web.WebTemplateId == 21)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				SPListItem val3 = properties.ListItem;
				SPFile val4 = null;
				if (val3 == null)
				{
					val3 = ResolveAttachmentParentListItem(properties);
					if (val3 != null)
					{
						if ((int)((SPEventPropertiesBase)properties).EventType != 1)
						{
							val4 = CommonUtilities.GetFileFromUrl(SPUrlUtility.CombineUrl(properties.RelativeWebPath, properties.BeforePath), properties.Web);
							if ((int)((SPEventPropertiesBase)properties).EventType == 3)
							{
								deleteItemEvent = false;
								deleteAttachmentEvent = true;
							}
						}
					}
					else if (properties.List != null && (int)((SPEventPropertiesBase)properties).EventType == 3)
					{
						SPResourcePath val5 = SPUrlUtility.CombineUrl(properties.RelativeWebPath, properties.BeforePath);
						SPFolder folder = properties.Web.GetFolder(val5);
						if (folder.Exists && ((SPBaseCollection)folder.Files).Count + ((SPBaseCollection)folder.SubFolders).Count > 0)
						{
							ULS.SendTraceTag(18494297u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Move or deletion attempt was prevented because the site is under eDiscovery hold and the object looks like a nonempty folder.  Object URL: {0}", val5);
							((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
							((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.DeleteFolderOnPreservationError);
							sPReliabilityMonitor.Success();
							return;
						}
					}
				}
				if ((int)((SPEventPropertiesBase)properties).EventType == 8)
				{
					string text2 = SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath);
					if (!text2.StartsWith("/", StringComparison.Ordinal))
					{
						text2 = "/" + SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath);
					}
					val4 = CommonUtilities.GetFileFromUrl(SPResourcePath.FromDecodedUrl(text2), properties.Web);
				}
				if (val3 == null)
				{
					ULS.SendTraceTag(18494298u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Item is in a site on hold; however, skipping preservation processing because only items in lists can be preserved");
					sPReliabilityMonitor.Success();
					return;
				}
				ULS.SendTraceTag(18494299u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Site is on hold, so we'll do some work");
				string text3;
				if (val4 != null)
				{
					text3 = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(properties.RelativeWebPath), SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath));
					ULS.SendTraceTag(18494300u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Processing Attachment {0}", text3);
				}
				else
				{
					SPContentTypeId document = SPBuiltInContentTypeId.Document;
					if (((SPContentTypeId)(ref document)).IsParentOf(val3.ContentTypeId))
					{
						text3 = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(properties.RelativeWebPath), (properties.AfterPath == (SPResourcePath)null) ? SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath) : SPResourcePath.GetDecodedUrlOrDefault(properties.AfterPath));
						ULS.SendTraceTag(18494301u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Processing Document ListItem {0}", text3);
					}
					else
					{
						text3 = GetItemUrl(val3, shouldThrowException: false);
						ULS.SendTraceTag(18494302u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Processing ListItem {0}", text3);
					}
				}
				if (deleteItemEvent && !IsOneNoteItem(val3))
				{
					SPContentTypeId contentTypeId = val3.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder) && (val3.Folder == null || val3.Folder.ItemCount > 0))
					{
						if (val3.Folder == null)
						{
							ULS.SendTraceTag(20198345u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Item is a folder content type, but cannot get its folder {0}", text3);
						}
						ULS.SendTraceTag(18494303u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Folder deletion was prevented for folder {0}", text3);
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
						((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.DeleteFolderOnPreservationError);
						sPReliabilityMonitor.Success();
						return;
					}
				}
				if (IsPreservationList(val3.ParentList))
				{
					ULS.SendTraceTag(18494304u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "{0} is in the preservation list", text3);
					bool flag4 = deleteItemEvent;
					if (!flag4)
					{
						object obj = val3[SPBuiltInFieldId.owshiddenversion];
						if (obj != null && obj is int num)
						{
							flag4 = num > 1;
						}
					}
					if (flag4)
					{
						ULS.SendTraceTag(18494305u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.VerboseEx, "Cancelling event for item {0} because it is in the preservation library and the current web is on hold.", text3);
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
						((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationListDesc);
						sPReliabilityMonitor.Success();
						return;
					}
				}
				if (IsItemEligibleForPreservation(val3))
				{
					ULS.SendTraceTag(18494306u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "{0} is eligible for preservation", text3);
					if ((int)((SPEventPropertiesBase)properties).EventType == 2)
					{
						properties.SetDoNotTrimVersions();
					}
					if (!ShouldExportToPreservation(val3, val4, deleteItemEvent, deleteAttachmentEvent, dateTime, out var exportItem, out var exportAttachment))
					{
						ULS.SendTraceTag(18494307u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.VerboseEx, "No need to export item {0}", text3);
						sPReliabilityMonitor.Success();
						return;
					}
					if (properties.Site.IsOverQuota)
					{
						ULS.SendTraceTag(22648475u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Cannot export item {0} because site is overquota", text3);
						((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
						((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.SiteOutOfQuota);
						sPReliabilityMonitor.Success();
						return;
					}
					ExportFile(properties, val3, val4, exportItem, exportAttachment, deleteItemEvent);
				}
				else
				{
					ULS.SendTraceTag(18494336u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Could not export item {0} because it is not eligible for expiration", text3);
				}
			}
			else
			{
				ULS.SendTraceTag(18494337u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "No need to export item because the web [{0}] is not on hold.", properties.RelativeWebPath);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(18494338u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Exception thrown when checking whether to export item {0}. Exception message:\"{1}\". StackTrace: {2}", properties.BeforePath, ex3.Message, ex3.StackTrace);
			flag = true;
			text = ex3.Message;
		}
		if (flag)
		{
			ULS.SendTraceTag(18494339u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Event [{0}] processing was prevented for item {1}", ((SPEventPropertiesBase)properties).EventType, properties.BeforePath);
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = Utility.GetResourceString(deleteItemEvent ? PolicyResourceManager.Ids.DeleteItemOnHoldError : PolicyResourceManager.Ids.UpdateItemOnHoldError);
			sPReliabilityMonitor.UnexpectedFailure((Exception)new SPException(text));
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
	}

	private static string GetItemUrl(SPListItem item, bool shouldThrowException)
	{
		string result = string.Empty;
		try
		{
			result = SPResourcePath.GetDecodedUrlOrDefault(item.Path);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(19198306u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Exception thrown when getting Url for item {0}. Exception message:\"{1}\". StackTrace: {2}", item.UniqueId, ex.Message, ex.StackTrace);
			if (shouldThrowException)
			{
				throw ex;
			}
		}
		return result;
	}

	private static bool IsOnTenantHold(SPItemEventProperties properties, DateTime createdDate, DateTime modifiedDate, HoldSettings settings, out DateTime lastTenantHoldAddedDate)
	{
		bool result = false;
		lastTenantHoldAddedDate = DateTime.MinValue;
		if (SPComplianceUtility.IsGlobalHoldFlightEnabled(properties.Site))
		{
			SPSiteSubscription siteSubscription = properties.Site.SiteSubscription;
			if (siteSubscription != null)
			{
				TenantHoldSettings tenantHoldSettings = new TenantHoldSettings(siteSubscription);
				List<HoldInfo> excludedHolds = settings.GetExcludedHolds();
				if (!IsExcluded(properties.Web, tenantHoldSettings, excludedHolds))
				{
					result = tenantHoldSettings.IsOnHold(properties.ListItem, createdDate, modifiedDate, out lastTenantHoldAddedDate);
				}
			}
		}
		return result;
	}

	internal static bool IsExcluded(SPWeb web, TenantHoldSettings settings, List<HoldInfo> siteExcludedHolds)
	{
		if (settings == null || siteExcludedHolds == null || siteExcludedHolds.Count == 0)
		{
			return false;
		}
		IList<HoldInfo> holds = new List<HoldInfo>();
		settings.HasHold(web.Site, out holds);
		string webRelativeUrl = web.ServerRelativeUrl;
		if (!webRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			webRelativeUrl += '/';
		}
		List<HoldInfo> list = new List<HoldInfo>();
		foreach (HoldInfo applicableHold in holds)
		{
			Func<HoldInfo, bool> predicate = (HoldInfo h) => h.HoldId == applicableHold.HoldId && webRelativeUrl.StartsWith(h.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase);
			if (siteExcludedHolds.Any(predicate))
			{
				list.Add(applicableHold);
			}
		}
		return holds.Count <= list.Count;
	}

	internal static HoldSettings GetHoldSettingsWithElevated(SPSite site)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		HoldSettings settings = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID);
			try
			{
				settings = new HoldSettings(val);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return settings;
	}

	private static SPListItem ResolveAttachmentParentListItem(SPItemEventProperties properties)
	{
		if (SPResourcePath.IsNullOrEmpty(properties.BeforePath))
		{
			return null;
		}
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(properties.BeforePath);
		int num = decodedUrlOrDefault.LastIndexOf('/');
		if (num <= 0)
		{
			return null;
		}
		int num2 = decodedUrlOrDefault.LastIndexOf('/', num - 1) + 1;
		if (num2 <= 0)
		{
			return null;
		}
		string s = decodedUrlOrDefault.Substring(num2, num - num2);
		if (!int.TryParse(s, out var result))
		{
			return null;
		}
		if (properties.List == null)
		{
			return null;
		}
		if (!properties.List.HasExternalDataSource && result <= 0)
		{
			ULS.SendTraceTag(22418627u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Invalid  item [{0]] from Url  [{1}].", result, decodedUrlOrDefault);
			return null;
		}
		try
		{
			return properties.List.GetItemById(result);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(18494340u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Unable to retrieve item [{0]] from List [{1}].  {2}", result, properties.ListId, ex);
		}
		catch (COMException ex2)
		{
			ULS.SendTraceTag(22418628u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Unable to retrieve item [{0]] from List [{1}].  {2}", result, properties.ListId, ex2);
			if (result > 0)
			{
				throw;
			}
		}
		return null;
	}

	private static void ExportFile(SPItemEventProperties properties, SPListItem item, SPFile attachment, bool exportItem, bool exportAttachment, bool deleteEvent)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		ULS.SendTraceTag(18494341u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Processing export to preservation list. exportItem: {0}; exportAttachment: {1}; deleteEvent: {2}", exportItem, exportAttachment, deleteEvent);
		CommonUtilities.RunWithElevatedSiteAndWebEx(properties.Site, properties.Web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Invalid comparison between Unknown and I4
			SPList preservationList = EnsurePreservationList(webElev);
			if (item != null)
			{
				SPResourcePath val = SPUrlUtility.CombineUrl(webElev.ServerRelativePath, item.Path);
				if (item.File == null || (int)item.File.CheckOutType == 2 || Utility.HasCheckedInVersion(item.File))
				{
					SPListItem listItem = webElev.GetListItem(val);
					item = listItem;
				}
			}
			if (exportAttachment)
			{
				if (attachment != null)
				{
					SPFile file = webElev.GetFile(attachment.Path);
					attachment = file;
				}
				PreserveAttachment(item, attachment, preservationList);
			}
			if (exportItem)
			{
				ULS.SendTraceTag(18494342u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Trying to export file to preservation list. Item url: {0}.", item.Path);
				CopyToPreservationListCore(item, preservationList, deleteEvent);
			}
		});
	}

	private static bool ShouldExportToPreservation(SPListItem item, SPFile attachment, bool deleteItemEvent, bool deleteAttachmentEvent, DateTime lastHoldAddedDate, out bool exportItem, out bool exportAttachment)
	{
		exportItem = false;
		exportAttachment = false;
		if (item != null)
		{
			if (deleteItemEvent)
			{
				exportItem = true;
			}
			else
			{
				ULS.SendTraceTag(18494343u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "ShouldExportToPreservation: lastHoldAddedDate: {0}", lastHoldAddedDate.ToString());
				DateTime itemModifiedInUTC = GetItemModifiedInUTC(item);
				ULS.SendTraceTag(18494344u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Item [{0}]: modifiedDate: {1}", item.Url, itemModifiedInUTC.ToString());
				exportItem = itemModifiedInUTC <= lastHoldAddedDate;
			}
		}
		if (attachment != null)
		{
			if (deleteAttachmentEvent)
			{
				exportAttachment = true;
			}
			else
			{
				DateTime timeLastModified = attachment.TimeLastModified;
				ULS.SendTraceTag(18494345u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Attachment [{0}]: modifiedDate: {1}", attachment.ServerRelativePath, timeLastModified.ToString());
				exportAttachment = timeLastModified <= lastHoldAddedDate;
			}
		}
		bool result = exportItem | exportAttachment;
		ULS.SendTraceTag(18494346u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "shouldExport: {0}; exportItem: {1}; exportAttachment: {2}", result.ToString(), exportItem.ToString(), exportAttachment.ToString());
		return result;
	}

	internal static bool IsOneNoteItem(SPListItem item)
	{
		bool result = false;
		if (item != null && string.Compare(item.ProgId, "Onenote.Notebook", StringComparison.OrdinalIgnoreCase) == 0)
		{
			result = true;
		}
		return result;
	}

	internal static bool IsItemEligibleForPreservation(SPListItem item)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (item == null)
		{
			ULS.SendTraceTag(22639842u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Item is null");
			return result;
		}
		string itemUrl = GetItemUrl(item, shouldThrowException: false);
		ULS.SendTraceTag(18494347u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0} ContentTypeId: {1}", itemUrl, ((object)item.ContentTypeId/*cast due to .constrained prefix*/).ToString());
		if ((int)item.FileSystemObjectType == 1 && !IsOneNoteItem(item))
		{
			SPContentTypeId contentTypeId = item.ContentTypeId;
			if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Discussion))
			{
				goto IL_00f2;
			}
		}
		SPList parentList = item.ParentList;
		ULS.SendTraceTag(18494348u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0} parentList.Hidden: {1}   parentList.NoCrawl: {2}", itemUrl, parentList.Hidden.ToString(), parentList.NoCrawl.ToString());
		if (!parentList.Hidden && !parentList.NoCrawl && !IsPreservationList(parentList))
		{
			result = true;
		}
		goto IL_00f2;
		IL_00f2:
		return result;
	}

	internal static void CopyToPreservationList(string itemUrl, SPListItem item, SPList preservationList)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Copying item to preservation list: " + itemUrl);
		try
		{
			CopyToPreservationListCore(item, preservationList, deleteEvent: true);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void CopyToPreservationListCore(SPListItem item, SPList preservationList, bool deleteEvent)
	{
		//IL_05fd: Expected O, but got Unknown
		//IL_07f7: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (preservationList == null)
		{
			throw new ArgumentNullException("preservationList");
		}
		string empty = string.Empty;
		string text = string.Empty;
		string text2 = string.Empty;
		SPFile val = null;
		SPListItem val2 = null;
		SPFolder val3 = null;
		ContentTypeHandler contentTypeHandler = ContentTypeHandler.Other;
		bool mhtGenerated = false;
		bool flag = false;
		SPContentTypeId contentTypeId = item.ContentTypeId;
		if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.BasicPage))
		{
			SPContentTypeId contentTypeId2 = item.ContentTypeId;
			if (!((SPContentTypeId)(ref contentTypeId2)).IsChildOf(SPBuiltInContentTypeId.WebPartPage))
			{
				SPContentTypeId contentTypeId3 = item.ContentTypeId;
				if (!((SPContentTypeId)(ref contentTypeId3)).IsChildOf(ContentTypeId.Page))
				{
					SPContentTypeId contentTypeId4 = item.ContentTypeId;
					if (((SPContentTypeId)(ref contentTypeId4)).IsChildOf(SPBuiltInContentTypeId.BlogPost))
					{
						contentTypeHandler = ContentTypeHandler.Blog;
					}
					else
					{
						SPContentTypeId contentTypeId5 = item.ContentTypeId;
						if (((SPContentTypeId)(ref contentTypeId5)).IsChildOf(SPBuiltInContentTypeId.WikiDocument))
						{
							contentTypeHandler = ContentTypeHandler.Wiki;
						}
						else
						{
							SPContentTypeId contentTypeId6 = item.ContentTypeId;
							if (((SPContentTypeId)(ref contentTypeId6)).IsChildOf(SPBuiltInContentTypeId.Document))
							{
								contentTypeHandler = ContentTypeHandler.Document;
							}
							else
							{
								SPContentTypeId contentTypeId7 = item.ContentTypeId;
								if (((SPContentTypeId)(ref contentTypeId7)).IsChildOf(SPBuiltInContentTypeId.Folder) && IsOneNoteItem(item))
								{
									contentTypeHandler = ContentTypeHandler.Folder;
								}
							}
						}
					}
					goto IL_00f9;
				}
			}
		}
		contentTypeHandler = ContentTypeHandler.Page;
		goto IL_00f9;
		IL_00f9:
		DateTime itemModified = GetItemModified(item);
		string text5;
		switch (contentTypeHandler)
		{
		case ContentTypeHandler.Blog:
		case ContentTypeHandler.Wiki:
		case ContentTypeHandler.Page:
		{
			text5 = item.Url;
			if (contentTypeHandler == ContentTypeHandler.Page && !item.HasPublishedVersion)
			{
				break;
			}
			ULS.SendTraceTag(18494349u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "{0} : Generating .mht", item.Url);
			string text6 = "_" + item.UniqueId.ToString("N") + itemModified.ToString("s", CultureInfo.InvariantCulture).Replace(":", "-") + ".mht";
			int num2 = 128 - text6.Length;
			string validUrlName = Utility.GetValidUrlName(item.Title);
			text = ((validUrlName.Length > num2) ? validUrlName.Substring(0, 128 - text6.Length) : validUrlName) + text6;
			MhtExport val4 = new MhtExport();
			isSpoMarker = (SPPersistedObject)(object)((SPPersistedObject)item.Web.Site.WebApplication).Farm.FeatureDefinitions[DlcFeatureIds.SPOMarker] != (SPPersistedObject)null;
			val4.WebRequestInitiating += exporter_WebRequestInitiating;
			val4.MhtLog += exporter_MhtLog;
			using (MemoryStream memoryStream2 = new MemoryStream())
			{
				string text7 = ((contentTypeHandler != ContentTypeHandler.Blog) ? SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(item.Web.Path), SPResourcePath.GetDecodedUrlOrDefault(item.Path)) : SPUrlUtility.CombineUrl(item.Web.Url, item.ParentList.Forms[(PAGETYPE)4].Url + "?ClientRender=FALSE&id=" + ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture)));
				byte[] array2 = null;
				try
				{
					array2 = val4.BuildMhtmlFile(text7, false, new Uri(UrlUtility.EnsureTrailingSlash(item.Web.Site.Url)));
				}
				catch (WebException ex)
				{
					if (ex.Response is HttpWebResponse { StatusCode: HttpStatusCode.Unauthorized } httpWebResponse)
					{
						string text8 = httpWebResponse.Headers["WWW-Authenticate"];
						if (!string.IsNullOrEmpty(text8))
						{
							string[] array3 = text8.Split(',');
							string[] array4 = array3;
							foreach (string text9 in array4)
							{
								if (text9.StartsWith("BASIC", StringComparison.OrdinalIgnoreCase))
								{
									ULS.SendTraceTag(18494350u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Page not preserved because web application uses basic authentication");
									return;
								}
							}
						}
					}
					ULS.SendTraceTag(18494351u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "Fail to preserve page. Exception: {0}", ex.ToString());
					throw;
				}
				memoryStream2.Write(array2, 0, array2.Length);
				val = SetPropertiesAndTryAddFile(SPResourcePath.FromDecodedUrl(text), preservationList, memoryStream2, item, empty, mhtGenerated, rethrowExceptions: false);
			}
			mhtGenerated = true;
			break;
		}
		case ContentTypeHandler.Document:
		{
			ULS.SendTraceTag(18494352u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "{0} : Processing as document", item.Url);
			SPFile file = item.File;
			if (file == null)
			{
				return;
			}
			text5 = file.ServerRelativeUrl;
			string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(file.Url);
			string extension = Path.GetExtension(file.Url);
			if (deleteEvent)
			{
				if (((SPBaseCollection)file.Versions).Count > 0)
				{
					ULS.SendTraceTag(18494353u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Preserving versions of [{0}].", text5);
					CopyVersionsToPreservationList(file.Versions, preservationList, fileNameWithoutExtension2, extension, item.UniqueId);
				}
				else
				{
					ULS.SendTraceTag(18494354u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "No versions of [{0}] to preserve.", text5);
				}
			}
			string text12 = '_' + item.UniqueId.ToString().ToUpperInvariant() + itemModified.ToString("s", CultureInfo.InvariantCulture).Replace(":", "-");
			string text13 = text12 + extension;
			int num4 = text13.Length + fileNameWithoutExtension2.Length - 128;
			if (UseTrimUrlSuffix())
			{
				if (num4 <= 0)
				{
					text = fileNameWithoutExtension2 + text13;
				}
				else
				{
					string text14 = fileNameWithoutExtension2 + text13;
					text = ((extension.Length >= 128) ? text14.Substring(0, 128) : text14.Substring(num4, 128));
				}
			}
			else
			{
				text = ((num4 < 0) ? fileNameWithoutExtension2 : fileNameWithoutExtension2.Substring(0, fileNameWithoutExtension2.Length - num4)) + text13;
			}
			string text15 = preservationList.RootFolderUrl + '/' + text;
			SPResourcePath val6 = SPResourcePath.FromDecodedUrl(text15);
			try
			{
				using (EventReceiverUtility.GetDisabledEventFiringScope())
				{
					file.CopyTo(val6, false);
				}
				val = item.Web.GetFile(val6);
				val2 = val.Item;
				flag = true;
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				if (ex5.ErrorCode == -2130575257)
				{
					ULS.SendTraceTag(19679170u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying file  \"{0}\" to preservation list because the file already exists.  Exception: {1}", text5, ((object)ex5).ToString());
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(19679171u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Error copying file \"{0}\" to preservation list.  Exception: {1}", text5, ((object)ex5).ToString());
					flag = false;
				}
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(20046415u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Error copying file \"{0}\" to preservation list.  Exception: {1}", text5, ex6.ToString());
				flag = false;
			}
			if (!flag)
			{
				using Stream fileStream = file.OpenBinaryStream((SPOpenBinaryOptions)4);
				val = SetPropertiesAndTryAddFile(SPResourcePath.FromDecodedUrl(text), preservationList, fileStream, item, empty, mhtGenerated, rethrowExceptions: false);
			}
			break;
		}
		case ContentTypeHandler.Folder:
		{
			ULS.SendTraceTag(19146955u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "{0} : Processing as folder", item.Url);
			SPFolder folder = item.Folder;
			if (folder == null)
			{
				return;
			}
			text5 = folder.ServerRelativeUrl;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(folder.Url);
			string text10 = '_' + item.UniqueId.ToString().ToUpperInvariant() + itemModified.ToString("s", CultureInfo.InvariantCulture).Replace(":", "-");
			int num3 = text10.Length + fileNameWithoutExtension.Length - 128;
			text2 = ((num3 < 0) ? fileNameWithoutExtension : fileNameWithoutExtension.Substring(0, fileNameWithoutExtension.Length - num3)) + text10;
			string text11 = preservationList.RootFolderUrl + '/' + text2;
			SPResourcePath val5 = SPResourcePath.FromDecodedUrl(text11);
			try
			{
				folder.CopyTo(val5);
				val3 = item.Web.GetFolder(val5);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				if (ex3.ErrorCode == -2130575257)
				{
					ULS.SendTraceTag(19146956u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying folder  \"{0}\" to preservation list because the file already exists.  Exception: {1}", text5, ((object)ex3).ToString());
					break;
				}
				ULS.SendTraceTag(19146957u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying folder \"{0}\" to preservation list.  Exception: {1}", text5, ((object)ex3).ToString());
				throw;
			}
			break;
		}
		default:
		{
			ULS.SendTraceTag(18494355u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "{0} : Processing as list item", item.Path);
			string text3 = "_" + item.UniqueId.ToString("N") + itemModified.ToString("s", CultureInfo.InvariantCulture).Replace(":", "-") + ".csv";
			int num = 128 - text3.Length;
			contentTypeId = item.ContentTypeId;
			string text4;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Message))
			{
				text4 = SPResourcePath.GetDecodedUrlOrDefault(SPUtility.GetDirectory(item.Path));
				if (!string.IsNullOrEmpty(text4))
				{
					string[] array = text4.Split('/');
					if (array.Length > 0)
					{
						text4 = array[array.Length - 1];
					}
				}
			}
			else
			{
				text4 = Utility.GetValidUrlName(item.Title);
			}
			text4 = ((text4.Length > num) ? text4.Substring(0, 128 - text3.Length) : text4);
			text = text4 + text3;
			text5 = item.Url;
			if (deleteEvent)
			{
				PreserveAttachments(item, preservationList);
			}
			empty = GetSerializedMetadata(item);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				streamWriter.Write(empty);
				streamWriter.Flush();
				val = SetPropertiesAndTryAddFile(SPResourcePath.FromDecodedUrl(text), preservationList, memoryStream, item, empty, mhtGenerated, rethrowExceptions: false);
			}
			break;
		}
		}
		if (val != null)
		{
			if (flag && val2 != null)
			{
				SetItemProperties(item, val2);
			}
			else
			{
				SetCreatedAndModifiedMetadata(item, val);
			}
			ULS.SendTraceTag(18494356u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Copied item to preservation list. Original url: {0}, new file name: {1}.", text5, text);
		}
		else if (val3 != null)
		{
			SetItemProperties(item, val3.Item);
			ULS.SendTraceTag(19146958u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Copied item to preservation list. Original url: {0}, new folder name: {1}.", text5, text2);
		}
		else
		{
			ULS.SendTraceTag(18494357u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Item was not copied to preservation list, as this version is already preserved. Original url: {0}, new file name: {1}.", text5, text);
		}
	}

	private static void PreserveAttachments(SPListItem item, SPList preservationList)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		SPList parentList = item.ParentList;
		if ((int)parentList.BaseType == 1 || (int)parentList.BaseType == 4 || (int)parentList.BaseTemplate == 302 || (int)parentList.BaseTemplate == 303 || parentList.HasExternalDataSource)
		{
			return;
		}
		foreach (string attachment in item.Attachments)
		{
			SPFile file = item.Web.GetFile(SPResourcePath.FromDecodedUrl(Path.Combine(item.Attachments.UrlPrefix, attachment)));
			if (file.Exists)
			{
				PreserveAttachment(item, file, preservationList);
			}
		}
	}

	private static void PreserveAttachment(SPListItem item, SPFile file, SPList preservationList)
	{
		//IL_0136: Expected O, but got Unknown
		//IL_021b: Expected O, but got Unknown
		ULS.SendTraceTag(18494358u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Copying attachment to preservation list. attachmentURL: {0}", file.ServerRelativeUrl);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.Url);
		string extension = Path.GetExtension(file.Url);
		DateTime timeLastModified = file.TimeLastModified;
		string text = '_' + item.UniqueId.ToString().ToUpperInvariant() + timeLastModified.ToString("s", CultureInfo.InvariantCulture).Replace(":", "-") + extension;
		int num = text.Length + fileNameWithoutExtension.Length - 128;
		string text2 = ((num < 0) ? fileNameWithoutExtension : fileNameWithoutExtension.Substring(0, fileNameWithoutExtension.Length - num)) + text;
		SPFile val = null;
		string text3 = preservationList.RootFolderUrl + '/' + text2;
		SPResourcePath val2 = SPResourcePath.FromDecodedUrl(text3);
		try
		{
			using (EventReceiverUtility.GetDisabledEventFiringScope())
			{
				file.CopyTo(val2, false);
			}
			val = item.Web.GetFile(val2);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (ex2.ErrorCode != -2130575257)
			{
				ULS.SendTraceTag(19679173u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying folder \"{0}\" to preservation list.  Exception: {1}", file.ServerRelativeUrl, ((object)ex2).ToString());
				throw;
			}
			ULS.SendTraceTag(19679172u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying file  \"{0}\" to preservation list because the file already exists.  Exception: {1}", file.ServerRelativeUrl, ((object)ex2).ToString());
		}
		if (val != null)
		{
			SPListItem item2 = val.Item;
			item2[SPBuiltInFieldId.Created] = item2.Web.RegionalSettings.TimeZone.UTCToLocalTime(file.TimeCreated);
			if (!ShouldHandleUserNotFound())
			{
				item2[SPBuiltInFieldId.Author] = file.Author;
			}
			else
			{
				SPUser val3 = null;
				try
				{
					val3 = file.Author;
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(24749281u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Fail to get author for file {0}.  Exception: {1}", file.Url, ((object)ex4).ToString());
					val3 = item2.Web.CurrentUser;
				}
				item2[SPBuiltInFieldId.Author] = val3;
			}
			item2[SPBuiltInFieldId.Modified] = item2.Web.RegionalSettings.TimeZone.UTCToLocalTime(file.TimeLastModified);
			item2[SPBuiltInFieldId.Editor] = file.ModifiedBy;
			if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationOriginalListId))
			{
				item2[DlcFieldIds.PreservationOriginalListId] = item.ParentList.ID.ToString();
			}
			if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationVersion))
			{
				item2[DlcFieldIds.PreservationVersion] = file.UIVersionLabel;
			}
			if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationOriginalUrl))
			{
				item2[DlcFieldIds.PreservationOriginalUrl] = SPResourcePath.GetDecodedUrlOrDefault(file.ServerRelativePath);
			}
			if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationDatePreserved))
			{
				item2[DlcFieldIds.PreservationDatePreserved] = DateTime.UtcNow;
			}
			using (EventReceiverUtility.GetDisabledEventFiringScope())
			{
				item2.UpdateOverwriteVersion();
			}
			ULS.SendTraceTag(18494359u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Copied file to preservation list. Original url: {0}, new file name: {1}.", file.ServerRelativeUrl, text2);
		}
		else
		{
			ULS.SendTraceTag(18494360u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Item has already been preserved. Original url: {0}, new file name: {1}.", file.ServerRelativeUrl, text2);
		}
	}

	private static void exporter_WebRequestInitiating(object sender, WebRequestEventArgs e)
	{
		e.WebRequest.UserAgent = e.WebRequest.UserAgent + " MS Search Robot";
		if (!isSpoMarker && !e.WebRequest.RequestUri.AbsolutePath.EndsWith("ScriptResource.axd", StringComparison.OrdinalIgnoreCase) && !e.WebRequest.RequestUri.AbsolutePath.EndsWith("WebResource.axd", StringComparison.OrdinalIgnoreCase))
		{
			e.WebRequest.Headers.Remove("X-FORMS_BASED_AUTH_ACCEPTED");
			e.WebRequest.Headers.Add("X-FORMS_BASED_AUTH_ACCEPTED", "f");
		}
	}

	private static void exporter_MhtLog(object sender, MhtLoggingEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		LoggingLevel logLevel = e.LogLevel;
		ULS.SendTraceTag(18494361u, ULSCat.msoulscat_DLC_Discovery, (int)logLevel switch
		{
			2 => ULSTraceLevel.High, 
			3 => ULSTraceLevel.Medium, 
			1 => ULSTraceLevel.Monitorable, 
			0 => ULSTraceLevel.Unexpected, 
			4 => ULSTraceLevel.Verbose, 
			_ => ULSTraceLevel.Verbose, 
		}, e.LogMessage);
	}

	private static void CopyVersionsToPreservationList(SPFileVersionCollection versions, SPList preservationList, string fileBaseName, string fileExt, Guid uniqueId)
	{
		//IL_0288: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPFileVersion item2 in (SPBaseCollection)versions)
		{
			SPFileVersion val = item2;
			string text = null;
			SPFile val2 = null;
			using Stream fileStream = val.OpenBinaryStream();
			text = val.Url;
			DateTime dateTime = preservationList.ParentWeb.RegionalSettings.TimeZone.UTCToLocalTime(val.Created);
			string text2 = '_' + uniqueId.ToString().ToUpperInvariant() + (ShouldUseVersionIDForPreservation() ? val.ID.ToString(CultureInfo.InvariantCulture) : dateTime.ToString("s", CultureInfo.InvariantCulture).Replace(":", "-")) + fileExt;
			int num = text2.Length + fileBaseName.Length - 128;
			string empty = string.Empty;
			if (UseTrimUrlSuffix())
			{
				if (num <= 0)
				{
					empty = fileBaseName + text2;
				}
				else
				{
					string text3 = fileBaseName + text2;
					empty = ((fileExt.Length >= 128) ? text3.Substring(0, 128) : text3.Substring(num, 128));
				}
			}
			else
			{
				empty = ((num < 0) ? fileBaseName : fileBaseName.Substring(0, fileBaseName.Length - num)) + text2;
			}
			Hashtable hashtable = new Hashtable();
			hashtable[DlcFieldInternalNames.PreservationOriginalUrl] = SPResourcePath.GetDecodedUrlOrDefault(val.File.ServerRelativePath);
			hashtable[DlcFieldInternalNames.PreservationVersion] = val.VersionLabel;
			if (preservationList.Fields.Contains(DlcFieldIds.PreservationOriginalListId))
			{
				hashtable[DlcFieldInternalNames.PreservationOriginalListId] = val.File.Item.ParentList.ID.ToString();
			}
			hashtable[DlcFieldInternalNames.PreservationDatePreserved] = DateTime.UtcNow;
			val2 = TryAddFile(SPResourcePath.FromDecodedUrl(empty), preservationList.RootFolder.Files, fileStream, hashtable, rethrowExceptions: false);
			if (val2 != null)
			{
				SPListItem item = val2.Item;
				DateTime dateTime2 = item.Web.RegionalSettings.TimeZone.UTCToLocalTime(val.Created);
				item[SPBuiltInFieldId.Created] = dateTime2;
				item[SPBuiltInFieldId.Modified] = dateTime2;
				if (!ShouldHandleUserNotFound())
				{
					item[SPBuiltInFieldId.Author] = val.CreatedBy;
					item[SPBuiltInFieldId.Editor] = val.CreatedBy;
				}
				else
				{
					SPUser val3 = null;
					try
					{
						val3 = val.CreatedBy;
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(24749282u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to get version created by user. Url: {0}, Exception {1}.", val.Url, ((object)ex2).ToString());
						val3 = val.File.Author;
					}
					item[SPBuiltInFieldId.Author] = val3;
					item[SPBuiltInFieldId.Editor] = val3;
				}
				if (ShouldUpdateItemDirectly())
				{
					if (((SPItem)item).Fields.Contains(DlcFieldIds.PreservationOriginalListId))
					{
						item[DlcFieldIds.PreservationOriginalListId] = val.File.Item.ParentList.ID.ToString();
					}
					if (((SPItem)item).Fields.Contains(DlcFieldIds.PreservationVersion))
					{
						item[DlcFieldIds.PreservationVersion] = val.VersionLabel;
					}
					if (((SPItem)item).Fields.Contains(DlcFieldIds.PreservationOriginalUrl))
					{
						string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(val.File.ServerRelativePath);
						if (decodedUrlOrDefault.Length > 255)
						{
							ULS.SendTraceTag(25446610u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Orignal item Url is longer than 255 char : {decodedUrlOrDefault}.");
						}
						else
						{
							item[DlcFieldIds.PreservationOriginalUrl] = decodedUrlOrDefault;
						}
					}
					if (((SPItem)item).Fields.Contains(DlcFieldIds.PreservationDatePreserved))
					{
						item[DlcFieldIds.PreservationDatePreserved] = DateTime.UtcNow;
					}
				}
				using (EventReceiverUtility.GetDisabledEventFiringScope())
				{
					item.UpdateOverwriteVersion();
				}
				ULS.SendTraceTag(18494362u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Copied version to preservation list. Original url: {0}, new file name: {1}.", text, empty);
			}
			else
			{
				ULS.SendTraceTag(18494363u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Version was not copied to preservation list, as this version is already preserved. Original url: {0}, new file name: {1}.", text, empty);
			}
		}
	}

	private static SPFile SetPropertiesAndTryAddFile(SPResourcePath fileName, SPList preservationList, Stream fileStream, SPListItem item, string serializedMetadata, bool mhtGenerated, bool rethrowExceptions)
	{
		Hashtable hashtable = new Hashtable();
		if (!string.IsNullOrEmpty(serializedMetadata) && preservationList.Fields.Contains(DlcFieldIds.PreservationOriginalMetadata))
		{
			hashtable[DlcFieldInternalNames.PreservationOriginalMetadata] = serializedMetadata;
		}
		if (preservationList.Fields.Contains(DlcFieldIds.PreservationOriginalListId))
		{
			hashtable[DlcFieldInternalNames.PreservationOriginalListId] = item.ParentList.ID.ToString();
		}
		if (!mhtGenerated && preservationList.Fields.Contains(SPBuiltInFieldId._UIVersionString))
		{
			hashtable[DlcFieldInternalNames.PreservationVersion] = item[SPBuiltInFieldId._UIVersionString];
		}
		hashtable[DlcFieldInternalNames.PreservationOriginalUrl] = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(item.Web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(item.Path));
		hashtable[DlcFieldInternalNames.PreservationDatePreserved] = DateTime.UtcNow;
		return TryAddFile(fileName, preservationList.RootFolder.Files, fileStream, hashtable, rethrowExceptions);
	}

	private static SPFile TryAddFile(SPResourcePath fileName, SPFileCollection files, Stream fileStream, Hashtable properties, bool rethrowExceptions)
	{
		//IL_0030: Expected O, but got Unknown
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPFile val = null;
		try
		{
			SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
			val2.Overwrite = false;
			object propertiesArray = null;
			SPUtility.UpdateArrayFromHashtable(ref propertiesArray, properties);
			val2.PropertiesArray = propertiesArray;
			val = files.Add(fileName, fileStream, val2);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			val = null;
			if (ex2.ErrorCode == -2130575257)
			{
				ULS.SendTraceTag(18494364u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying file \"{0}\" to preservation list because the file already exists.  Exception: {1}", fileName, ((object)ex2).ToString());
				if (rethrowExceptions)
				{
					throw;
				}
			}
			else
			{
				if (!ShouldHandlePreservationException() || ex2.ErrorCode != -2147024816)
				{
					ULS.SendTraceTag(18494365u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying file \"{0}\" to preservation list.  Exception: {1}", fileName, ((object)ex2).ToString());
					throw;
				}
				ULS.SendTraceTag(22630551u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying file \"{0}\" to preservation list because the file already exists.  Exception: {1}", fileName, ((object)ex2).ToString());
				if (rethrowExceptions)
				{
					throw;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(22630552u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying file \"{0}\" to preservation list.  Exception: {1}", fileName, ex3.ToString());
			throw;
		}
		return val;
	}

	private static void SetCreatedAndModifiedMetadata(SPListItem item, SPFile newFile)
	{
		//IL_030e: Expected O, but got Unknown
		if (newFile.Item != null)
		{
			SPListItem item2 = newFile.Item;
			item2[SPBuiltInFieldId.Created] = (((SPItem)item).Fields.Contains(SPBuiltInFieldId.Created) ? item[SPBuiltInFieldId.Created] : ((object)DateTime.MinValue));
			item2[SPBuiltInFieldId.Author] = ((((SPItem)item).Fields.Contains(SPBuiltInFieldId.Author) && item.ParentList.ShowUser) ? item[SPBuiltInFieldId.Author] : item.Web.CurrentUser);
			item2[SPBuiltInFieldId.Modified] = (((SPItem)item).Fields.Contains(SPBuiltInFieldId.Modified) ? item[SPBuiltInFieldId.Modified] : ((object)DateTime.MinValue));
			item2[SPBuiltInFieldId.Editor] = ((((SPItem)item).Fields.Contains(SPBuiltInFieldId.Editor) && item.ParentList.ShowUser) ? item[SPBuiltInFieldId.Editor] : item.Web.CurrentUser);
			if (ShouldUpdateItemDirectly())
			{
				if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationOriginalListId))
				{
					item2[DlcFieldIds.PreservationOriginalListId] = item.ParentList.ID.ToString();
				}
				if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationOriginalMetadata))
				{
					item2[DlcFieldIds.PreservationOriginalMetadata] = GetSerializedMetadata(item);
				}
				if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationVersion) && ((SPItem)item).Fields.Contains(SPBuiltInFieldId._UIVersionString))
				{
					item2[DlcFieldIds.PreservationVersion] = item[SPBuiltInFieldId._UIVersionString];
				}
				if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationOriginalUrl))
				{
					string text = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(item.Web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(item.Path));
					if (text.Length > 255)
					{
						ULS.SendTraceTag(25446611u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Orignal item Url is longer than 255 char : {text}.");
					}
					else
					{
						item2[DlcFieldIds.PreservationOriginalUrl] = text;
					}
				}
				if (((SPItem)item2).Fields.Contains(DlcFieldIds.PreservationDatePreserved))
				{
					item2[DlcFieldIds.PreservationDatePreserved] = DateTime.UtcNow;
				}
			}
			using (EventReceiverUtility.GetDisabledEventFiringScope())
			{
				newFile.Item.UpdateOverwriteVersion();
			}
			if (!item.Web.TenantTagPolicyEnabled)
			{
				return;
			}
			try
			{
				string complianceTag = item.ComplianceInfo.ComplianceTag;
				if (!string.IsNullOrEmpty(complianceTag))
				{
					newFile.Item.ComplianceInfo.ComplianceTag = item.ComplianceInfo.ComplianceTag;
					newFile.Item.ComplianceInfo.TagPolicyHold = item.ComplianceInfo.TagPolicyHold;
					newFile.Item.ComplianceInfo.TagPolicyRecord = item.ComplianceInfo.TagPolicyRecord;
					newFile.Item.ComplianceInfo.ComplianceTagUserId = item.ComplianceInfo.ComplianceTagUserId;
					newFile.Item.ComplianceInfo.ComplianceTagWrittenTime = item.ComplianceInfo.ComplianceTagWrittenTime;
					newFile.Item.ComplianceInfo.Update();
				}
				return;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(20530065u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error set compliance tag property to item {0}.  Exception: {1}", newFile.Path, ((object)ex2).ToString());
				return;
			}
		}
		throw new ArgumentNullException("newItem");
	}

	private static void SetItemProperties(SPListItem item, SPListItem newItem)
	{
		//IL_00a6: Expected O, but got Unknown
		//IL_035c: Expected O, but got Unknown
		if (newItem != null)
		{
			try
			{
				if (item.Web.TenantTagPolicyEnabled)
				{
					try
					{
						string complianceTag = item.ComplianceInfo.ComplianceTag;
						if (!string.IsNullOrEmpty(complianceTag))
						{
							newItem.ComplianceInfo.ComplianceTag = item.ComplianceInfo.ComplianceTag;
							newItem.ComplianceInfo.TagPolicyHold = item.ComplianceInfo.TagPolicyHold;
							newItem.ComplianceInfo.TagPolicyRecord = item.ComplianceInfo.TagPolicyRecord;
							newItem.ComplianceInfo.ComplianceTagUserId = item.ComplianceInfo.ComplianceTagUserId;
							newItem.ComplianceInfo.ComplianceTagWrittenTime = item.ComplianceInfo.ComplianceTagWrittenTime;
							newItem.ComplianceInfo.Update();
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(24126597u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error set compliance tag property to item {0}.  Exception: {1}", newItem.Path, ((object)ex2).ToString());
					}
				}
				newItem[SPBuiltInFieldId.Created] = (((SPItem)item).Fields.Contains(SPBuiltInFieldId.Created) ? item[SPBuiltInFieldId.Created] : ((object)DateTime.MinValue));
				newItem[SPBuiltInFieldId.Author] = ((((SPItem)item).Fields.Contains(SPBuiltInFieldId.Author) && item.ParentList.ShowUser) ? item[SPBuiltInFieldId.Author] : item.Web.CurrentUser);
				newItem[SPBuiltInFieldId.Modified] = (((SPItem)item).Fields.Contains(SPBuiltInFieldId.Modified) ? item[SPBuiltInFieldId.Modified] : ((object)DateTime.MinValue));
				newItem[SPBuiltInFieldId.Editor] = ((((SPItem)item).Fields.Contains(SPBuiltInFieldId.Editor) && item.ParentList.ShowUser) ? item[SPBuiltInFieldId.Editor] : item.Web.CurrentUser);
				if (((SPItem)newItem).Fields.Contains(DlcFieldIds.PreservationOriginalListId))
				{
					newItem[DlcFieldIds.PreservationOriginalListId] = item.ParentList.ID.ToString();
				}
				if (((SPItem)newItem).Fields.Contains(DlcFieldIds.PreservationOriginalMetadata))
				{
					newItem[DlcFieldIds.PreservationOriginalMetadata] = GetSerializedMetadata(item);
				}
				if (((SPItem)newItem).Fields.Contains(DlcFieldIds.PreservationVersion) && ((SPItem)item).Fields.Contains(SPBuiltInFieldId._UIVersionString))
				{
					newItem[DlcFieldIds.PreservationVersion] = item[SPBuiltInFieldId._UIVersionString];
				}
				if (((SPItem)newItem).Fields.Contains(DlcFieldIds.PreservationOriginalUrl))
				{
					string text = SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(item.Web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(item.Path));
					if (text.Length > 255)
					{
						ULS.SendTraceTag(23392654u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, $"Orignal item Url is longer than 255 char : {text}.");
					}
					else
					{
						newItem[DlcFieldIds.PreservationOriginalUrl] = text;
					}
				}
				if (((SPItem)newItem).Fields.Contains(DlcFieldIds.PreservationDatePreserved))
				{
					newItem[DlcFieldIds.PreservationDatePreserved] = DateTime.UtcNow;
				}
				try
				{
					bool bCurrentStageRecurs;
					DateTime? expirationDateForItem = Expiration.GetExpirationDateForItem(newItem, out bCurrentStageRecurs);
					Expiration.SetExpirationDateForItem(newItem, expirationDateForItem, bUpdate: false, bUpdateCanFail: true);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(23627546u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error get the expiration date  property to item {0}.  Exception: {1}", newItem.Path, ex3.ToString());
				}
				using (EventReceiverUtility.GetDisabledEventFiringScope())
				{
					newItem.UpdateOverwriteVersion();
					return;
				}
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				ULS.SendTraceTag(19679174u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Error copying property to item {0}.  Exception: {1}", newItem.Path, ((object)ex5).ToString());
				return;
			}
		}
		throw new ArgumentNullException("newItem");
	}

	private static string GetSerializedMetadata(SPListItem item)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = true;
		foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
		{
			SPField val = item2;
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(',');
				stringBuilder2.Append(',');
			}
			stringBuilder.Append('"');
			stringBuilder.Append(val.InternalName.Replace("\"", "\"\""));
			stringBuilder.Append('"');
			stringBuilder2.Append('"');
			SPFieldType type = val.Type;
			if ((int)type == 7 || (int)type == 20)
			{
				try
				{
					if (item[val.Id] != null)
					{
						bool flag2 = false;
						if (item[val.Id] is string)
						{
							SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
							if (!val2.AllowMultipleValues)
							{
								try
								{
									SPFieldLookupValue val3 = new SPFieldLookupValue((string)item[val.Id]);
									if (val3.LookupValue != null)
									{
										stringBuilder2.Append(val3.LookupValue.Replace("\"", "\"\""));
									}
									flag2 = true;
								}
								catch (ArgumentException)
								{
								}
							}
						}
						if (!flag2)
						{
							stringBuilder2.Append(item[val.Id].ToString().Replace("\"", "\"\""));
						}
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(20558109u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Could not get metadata value for field ID {0}", val.Id);
				}
			}
			else
			{
				try
				{
					stringBuilder2.Append((item[val.Id] == null) ? string.Empty : item[val.Id].ToString().Replace("\"", "\"\""));
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(18494366u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Could not get metadata value for field ID {0}", val.Id);
				}
			}
			stringBuilder2.Append('"');
		}
		stringBuilder.Append("\r\n");
		stringBuilder.Append(stringBuilder2.ToString());
		return stringBuilder.ToString();
	}
}
