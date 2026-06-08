using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class TranslationExportTimerJobDefinition : TranslationTimerJobDefinition
{
	public override string DisplayName => TranslationResources.GetString("TranslationExportJobTitle");

	public override string Description => TranslationResources.GetString("TranslationExportJobDescription");

	internal static string TimerJobName => "TranslationExport";

	internal static Guid WorkItemGuid => new Guid("3BD221E7-F0FF-4893-A8DB-F1A43D519C50");

	internal override string JobName => TimerJobName;

	public TranslationExportTimerJobDefinition()
	{
	}

	public TranslationExportTimerJobDefinition(SPWebApplication webApp)
		: base(TimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return WorkItemGuid;
	}

	internal static void EnqueueInferWorkItem(List<string> emailContacts, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo translationLanguage, SPList list)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(sourceLanguage.Name, "sourceLanguage.Name");
		CommonUtilities.ConfirmNotNull((object)translationLanguage, "translationLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(translationLanguage.Name, "translationLanguage.Name");
		CommonUtilities.ConfirmNotNull((object)list, "list");
		ULS.SendTraceTag(1639313u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationExportTimerJob.EnqueueInferWorkItem: Creating infer work item for list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
		int userId = ((SPMember)list.ParentWeb.CurrentUser).ID;
		SPUser user = list.ParentWeb.CurrentUser;
		Guid batchId = Guid.NewGuid();
		byte[] userCredentials = GetUserCredentials(list, translatorType);
		CommonUtilities.RunWithElevatedSiteAndWebEx(list.ParentWeb.Site, list.ParentWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			SPList list2 = webElev.Lists[list.ID];
			TranslatableList translatableList = TranslatableList.GetTranslatableList(list2);
			translatableList.TranslatableSite.EnsureTranslationPackagesLibraryAccessible();
			translatableList.TranslatableWeb.EnsureTranslationListFieldsAvailable();
			if (translatorType == TranslationType.Machine && !translatableList.MachineTranslationEnabled)
			{
				ULS.SendTraceTag(1639314u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.EnqueueInferWorkItem: Machine translation is disabled on list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
			}
			if (translatorType == TranslationType.Vendor && !translatableList.VendorTranslationEnabled)
			{
				ULS.SendTraceTag(1639315u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.EnqueueInferWorkItem: Vendor translation is disabled on list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
			}
			translatableList.EnsureUserMayExportMultipleItems(user);
			if (translatorType == TranslationType.Machine && !translatableList.TranslatableSite.TranslationServiceAvailable)
			{
				ULS.SendTraceTag(1639317u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.EnqueueInferWorkItem: Translation service application needed to translate list is not currently available.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceUnavailable"));
			}
			Guid tenantId = Guid.Empty;
			if (siteElev.SiteSubscription != null && siteElev.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
			{
				tenantId = siteElev.SiteSubscription.Id.Id;
			}
			ExportInferPayload exportInferPayload = new ExportInferPayload(emailContacts, tenantId, userCredentials, translatorType, sourceLanguage, translationLanguage);
			string text = exportInferPayload.Serialize();
			siteElev.AddWorkItem(Guid.Empty, DateTime.UtcNow, WorkItemGuid, webElev.ID, list.ID, -1, false, Guid.Empty, batchId, userId, (byte[])null, text, Guid.Empty);
		});
		RecordStateItem(batchId, list, translatorType, user);
	}

	internal static void EnqueueExplicitWorkItem(List<string> emailContacts, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo translationLanguage, SPList list, List<int> itemIds)
	{
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(sourceLanguage.Name, "sourceLanguage.Name");
		CommonUtilities.ConfirmNotNull((object)translationLanguage, "translationLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(translationLanguage.Name, "translationLanguage.Name");
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)itemIds, "itemIds");
		if (itemIds.Count == 0)
		{
			throw new ArgumentOutOfRangeException("itemIds");
		}
		ULS.SendTraceTag(1639318u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationExportTimerJob.EnqueueExplicitWorkItem: Creating work item for {0} item" + ((itemIds.Count > 1) ? "s " : " ") + "in list.  (Title: {1}, Id: {2}, Web: {3}, Site: {4})", itemIds.Count, list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
		SPUser user = list.ParentWeb.CurrentUser;
		Guid batchId = Guid.NewGuid();
		byte[] userCredentials = GetUserCredentials(list, translatorType);
		CommonUtilities.RunWithElevatedSiteAndWebEx(list.ParentWeb.Site, list.ParentWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			SPList list2 = webElev.Lists[list.ID];
			TranslatableList translatableList = TranslatableList.GetTranslatableList(list2);
			translatableList.TranslatableSite.EnsureTranslationPackagesLibraryAccessible();
			translatableList.TranslatableWeb.EnsureTranslationListFieldsAvailable();
			if (translatorType == TranslationType.Machine && !translatableList.MachineTranslationEnabled)
			{
				ULS.SendTraceTag(1639319u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.EnqueueExplicitWorkItem: Machine translation is disabled on list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
			}
			if (translatorType == TranslationType.Vendor && !translatableList.VendorTranslationEnabled)
			{
				ULS.SendTraceTag(1639320u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.EnqueueExplicitWorkItem: Vendor translation is disabled on list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
			}
			if (itemIds.Count > 1)
			{
				translatableList.EnsureUserMayExportMultipleItems(user);
			}
			else
			{
				translatableList.EnsureUserMayExportSingleItem(user);
			}
			if (translatorType == TranslationType.Machine && !translatableList.TranslatableSite.TranslationServiceAvailable)
			{
				ULS.SendTraceTag(1639322u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.EnqueueExplicitWorkItem: Translation service application needed to translate list is not currently available.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", list.Title, list.ID, list.ParentWeb.ID, list.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceUnavailable"));
			}
			Guid tenantId = Guid.Empty;
			if (siteElev.SiteSubscription != null && siteElev.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
			{
				tenantId = siteElev.SiteSubscription.Id.Id;
			}
			ExportExplicitPayload exportExplicitPayload = new ExportExplicitPayload(emailContacts, tenantId, userCredentials, translatorType, sourceLanguage, translationLanguage, itemIds);
			string text = exportExplicitPayload.Serialize();
			siteElev.AddWorkItem(Guid.Empty, DateTime.UtcNow, WorkItemGuid, webElev.ID, list.ID, -1, false, Guid.Empty, batchId, ((SPMember)user).ID, (byte[])null, text, Guid.Empty);
		});
		RecordStateItem(batchId, list, translatorType, user);
	}

	protected sealed override ProcessWorkItemResult ProcessWorkItemCore(SPWorkItem workItem, SPWorkItemCollection workItems, SPJobState jobState, SPWeb web, DateTime yieldTime, RecordCollection records, out TranslationPayload payload)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)workItem, "workItem");
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)jobState, "jobState");
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)records, "records");
		IVariationsLog val = VariationsLogFactory.CreateLogger(TranslationResources.GetString("TranslationExportBackgroundJobTitle"), (OperationType)10, web);
		val.AddSuccess(TranslationResources.GetString("TranslationExportStarted"));
		ProcessWorkItemResult processWorkItemResult;
		try
		{
			records.Add(new WorkItemRecord(workItem.Id, RecordOperation.Export, WorkItemRecordResult.WorkItemStarted, 0L));
			records.Add(new BatchRecord(workItem.BatchId, RecordOperation.Export, BatchRecordResult.BatchBegin));
			Guid packageGroupId = Guid.Empty;
			ExportProcessor exportProcessor = new ExportProcessor(workItem, workItems, jobState, web, records, val, yieldTime);
			SPMonitoredScope val2 = new SPMonitoredScope("TranslationExportTimerJobDefinition.ProcessWorkItem", 120000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
				(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
			});
			try
			{
				processWorkItemResult = exportProcessor.Process(out payload, out packageGroupId);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			LroLoggerVisitor lroLoggerVisitor = new LroLoggerVisitor(val, RecordOperation.Export);
			records.Accept(lroLoggerVisitor, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
			lroLoggerVisitor.WriteToLog();
			if (processWorkItemResult == ProcessWorkItemResult.Delayed || processWorkItemResult == ProcessWorkItemResult.Throttled)
			{
				val.AddSuccess(TranslationResources.GetString("TranslationExportPaused"));
			}
			else
			{
				val.AddSuccess(TranslationResources.GetString("TranslationExportFinished"));
			}
		}
		catch (Exception ex)
		{
			processWorkItemResult = ProcessWorkItemResult.Failed;
			ULS.SendTraceTag(1639323u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJobDefinition.ProcessWorkItemCore: Failed due to exception.  (Exception: {0})", ex);
			LroLoggerVisitor lroLoggerVisitor2 = new LroLoggerVisitor(val, RecordOperation.Export);
			records.Accept(lroLoggerVisitor2, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
			lroLoggerVisitor2.WriteToLog();
			val.AddError(TranslationResources.GetFormattedString("TranslationExportFailedMessage", ex.Message));
			payload = null;
			records.Add(new BatchRecord(workItem.BatchId, RecordOperation.Export, BatchRecordResult.BatchEnd));
			records.Add(new WorkItemRecord(workItem.Id, RecordOperation.Export, WorkItemRecordResult.WorkItemFailed, 0L, string.Empty, string.Empty, TranslationType.Vendor, ex));
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
		}
		finally
		{
			val.CloseSiteAndWeb();
		}
		return processWorkItemResult;
	}

	private static void RecordStateItem(Guid batchId, SPList list, TranslationType translatorType, SPUser user)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		CommonUtilities.RunWithElevatedSiteAndWebEx(list.ParentWeb.Site, list.ParentWeb.Site.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			SPTimeZone timeZone = webElev.RegionalSettings.TimeZone;
			SPList val = default(SPList);
			if (CommonUtilities.TryGetListByUrl(webElev, "Translation Status", ref val))
			{
				val = webElev.Lists[val.ID];
				SPListItem listItemForBatchId = StateVisitor.GetListItemForBatchId(val, batchId, user);
				string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatestatus_choice_queued;", (string)null, webElev.Language);
				string empty = string.Empty;
				empty = ((translatorType != TranslationType.Machine) ? SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatetranslationtype_choice_vendor;", (string)null, webElev.Language) : SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatetranslationtype_choice_machine;", (string)null, webElev.Language));
				listItemForBatchId[TranslationStateFieldIds.JobId] = batchId;
				listItemForBatchId[TranslationStateFieldIds.StartTime] = timeZone.UTCToLocalTime(DateTime.UtcNow);
				listItemForBatchId[TranslationStateFieldIds.ExportingUser] = user;
				listItemForBatchId[TranslationStateFieldIds.Status] = localizedString;
				listItemForBatchId[TranslationStateFieldIds.TranslationType] = empty;
				listItemForBatchId[TranslationStateFieldIds.ListName] = list.Title;
				listItemForBatchId[TranslationStateFieldIds.WebName] = list.ParentWeb.Name;
				listItemForBatchId[TranslationStateFieldIds.TranslatedListUrl] = list.RootFolder.ServerRelativeUrl;
				((SPItem)listItemForBatchId).Update();
			}
		});
	}

	private static byte[] GetUserCredentials(SPList exportingList, TranslationType translatorType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		byte[] result = null;
		if (translatorType == TranslationType.Machine)
		{
			if (!exportingList.ParentWeb.Site.WebApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(1639324u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.GetUserCredentials: Claims based authentication is not enabled.  (Site: {0})", exportingList.ParentWeb.Site);
				throw new InvalidOperationException(TranslationResources.GetString("TranslationImportExportClaimsNotEnabled"));
			}
			try
			{
				SPIdentityContextSerializer val = new SPIdentityContextSerializer((IIdentityClaimsResolver)(object)new UserProfileIdentityClaimsResolver());
				result = val.GetBytes(SPIdentityContext.Current);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1663831u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.GetUserCredentials: Current user identity is not configured properly in the UPA, either it does not exist or it maps to more than one identity. (Site: {0}, User: {1}, Exception: {2})", exportingList.ParentWeb.Site, exportingList.ParentWeb.CurrentUser, ex);
				throw new InvalidOperationException(TranslationResources.GetString("TranslationImportExportNoUPAIdentity"), ex);
			}
			catch (ArgumentNullException ex2)
			{
				ULS.SendTraceTag(1663832u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationExportTimerJob.GetUserCredentials: Current user principal does not map to an IClaimsPrincipal, this indicates that their account has not been migrated to claims. (Site: {0}, User: {1}, Exception: {2})", exportingList.ParentWeb.Site, exportingList.ParentWeb.CurrentUser, ex2);
				throw new ArgumentNullException(TranslationResources.GetString("TranslationImportExportNoUserClaimsCredentials"), ex2);
			}
		}
		return result;
	}
}
