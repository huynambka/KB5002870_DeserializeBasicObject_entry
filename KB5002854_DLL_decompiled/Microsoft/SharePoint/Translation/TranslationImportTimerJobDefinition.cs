using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class TranslationImportTimerJobDefinition : TranslationTimerJobDefinition
{
	public override string DisplayName => TranslationResources.GetString("TranslationImportJobTitle");

	public override string Description => TranslationResources.GetString("TranslationImportJobDescription");

	internal static string TimerJobName => "TranslationImport";

	internal static Guid WorkItemGuid => new Guid("8872C5B7-D0DD-4216-A240-2349D2CEBC77");

	internal override string JobName => TimerJobName;

	public TranslationImportTimerJobDefinition()
	{
	}

	public TranslationImportTimerJobDefinition(SPWebApplication webApp)
		: base(TimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return WorkItemGuid;
	}

	internal static void EnqueueWorkItem(List<string> emailContacts, string translatorName, SPSite packageSite, SPWeb targetWeb, List<int> packageIds)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)packageSite, "packageSite");
		CommonUtilities.ConfirmNotNull((object)packageIds, "packageIds");
		if (packageIds.Count == 0)
		{
			throw new ArgumentOutOfRangeException("packageIds");
		}
		ULS.SendTraceTag(1639331u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationImportTimerJob.EnqueueWorkItem: Creating import work item for {0} translation package" + ((packageIds.Count > 1) ? "s " : " ") + "on site.  (Url: {1}, Id: {2})", packageIds.Count, packageSite.ServerRelativeUrl, packageSite.ID);
		SPUser user = packageSite.RootWeb.CurrentUser;
		CommonUtilities.RunWithElevatedSiteAndWebEx(packageSite, packageSite.RootWeb, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(siteElev);
			translatableSite.EnsureTranslationPackagesLibraryAccessible();
			SPList translationPackagesLibrary = translatableSite.TranslationPackagesLibrary;
			List<int> list = new List<int>(packageIds.Count);
			foreach (int packageId in packageIds)
			{
				if (!list.Contains(packageId))
				{
					list.Add(packageId);
					SPListItem itemById;
					try
					{
						itemById = translationPackagesLibrary.GetItemById(packageId);
					}
					catch (ArgumentException ex)
					{
						ULS.SendTraceTag(1639360u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportTimerJob.EnqueueWorkItem: Failed to retrieve translation package.  (Id: {0}, List: {1}, Web: {2}, Site: {3}, Exception: {4})", packageId, translationPackagesLibrary.ID, translationPackagesLibrary.ParentWeb.ID, translationPackagesLibrary.ParentWeb.Site.ID, ex);
						throw;
					}
					catch (UnauthorizedAccessException ex2)
					{
						ULS.SendTraceTag(1639361u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportTimerJob.EnqueueWorkItem: Failed to retrieve translation package.  (Id: {0}, List: {1}, Web: {2}, Site: {3}, Exception: {4})", packageId, translationPackagesLibrary.ID, translationPackagesLibrary.ParentWeb.ID, translationPackagesLibrary.ParentWeb.Site.ID, ex2);
						throw;
					}
					Guid guid = Guid.Empty;
					Guid guid2 = Guid.Empty;
					bool flag = false;
					try
					{
						TranslationPackage translationPackage = null;
						using (Stream stream = itemById.File.OpenBinaryStream())
						{
							translationPackage = TranslationPackage.ReadFrom(stream);
						}
						translationPackage.EnsureNoDiscardedFiles();
						translationPackage.EnsureSingleWebAndList();
						if (translationPackage.WebIds.Count == 1)
						{
							guid = translationPackage.WebIds[0];
							ReadOnlyCollection<Guid> listIds = translationPackage.GetListIds(guid);
							if (listIds.Count == 1)
							{
								guid2 = listIds[0];
							}
							flag = translationPackage.ListItemFiles.Count > 1;
						}
					}
					catch (XmlSchemaException ex3)
					{
						ULS.SendTraceTag(1639362u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportTimerJob.EnqueueWorkItem: Translation package does not comply with XLIFF 1.2 strict schema.  (Id: {0}, List: {1}, Web: {2}, Site: {3}, Exception: {4})", packageId, translationPackagesLibrary.ID, translationPackagesLibrary.ParentWeb.ID, translationPackagesLibrary.ParentWeb.Site.ID, ex3);
						throw new XmlSchemaException(packageId.ToString(CultureInfo.InvariantCulture), ex3);
					}
					catch (InvalidOperationException ex4)
					{
						ULS.SendTraceTag(1639363u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportTimerJob.EnqueueWorkItem: Translation package has elements that cannot be imported.  (Id: {0}, List: {1}, Web: {2}, Site: {3}, Exception: {4})", packageId, translationPackagesLibrary.ID, translationPackagesLibrary.ParentWeb.ID, translationPackagesLibrary.ParentWeb.Site.ID, ex4);
						throw new XmlSchemaException(packageId.ToString(CultureInfo.InvariantCulture), ex4);
					}
					if (guid != Guid.Empty)
					{
						if (guid != targetWeb.ID)
						{
							ULS.SendTraceTag(1639364u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportTimerJob.EnqueueWorkItem: Provided web does not match web in package.  (Package Id: {0}, Web: {1}, Web Id: {2}, Web Id in Package: {3})", packageId, targetWeb.Name, targetWeb.ID, guid);
							throw new InvalidOperationException(TranslationResources.GetString("ErrorXliffReaderWebDoesNotMatchWebInPackage"));
						}
						if (guid2 != Guid.Empty)
						{
							SPList list2 = targetWeb.Lists[guid2];
							TranslatableWeb translatableWeb = TranslatableWeb.GetTranslatableWeb(targetWeb);
							TranslatableList translatableList = TranslatableList.GetTranslatableList(list2, translatableWeb);
							if (flag)
							{
								translatableList.EnsureUserMayImportMultipleItems(user);
							}
							else
							{
								translatableList.EnsureUserMayImportSingleItem(user);
							}
						}
					}
				}
			}
			Guid tenantId = Guid.Empty;
			if (siteElev.SiteSubscription != null && siteElev.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
			{
				tenantId = siteElev.SiteSubscription.Id.Id;
			}
			ImportPayload importPayload = new ImportPayload(emailContacts, tenantId, translatorName, list);
			string text = importPayload.Serialize();
			siteElev.AddWorkItem(Guid.Empty, DateTime.UtcNow, WorkItemGuid, targetWeb.ID, translationPackagesLibrary.ID, -1, false, Guid.Empty, Guid.Empty, ((SPMember)user).ID, (byte[])null, text, Guid.Empty);
		});
	}

	protected override ProcessWorkItemResult ProcessWorkItemCore(SPWorkItem workItem, SPWorkItemCollection workItems, SPJobState jobState, SPWeb web, DateTime yieldTime, RecordCollection records, out TranslationPayload payload)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)workItem, "workItem");
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)jobState, "timerJobState");
		CommonUtilities.ConfirmNotNull((object)web, "web");
		IVariationsLog val = VariationsLogFactory.CreateLogger(TranslationResources.GetString("TranslationImportBackgroundJobTitle"), (OperationType)11, web);
		val.AddSuccess(TranslationResources.GetString("TranslationImportStarted"));
		ProcessWorkItemResult processWorkItemResult = ProcessWorkItemResult.Succeeded;
		Guid packageGroupId = Guid.Empty;
		bool flag = false;
		string translatorName = string.Empty;
		try
		{
			records.Add(new WorkItemRecord(workItem.Id, RecordOperation.Import, WorkItemRecordResult.WorkItemStarted, 0L));
			ImportProcessor importProcessor = new ImportProcessor(workItem, workItems, jobState, web, records, val, yieldTime);
			translatorName = importProcessor.TranslatorName;
			flag = importProcessor.IsMachineTranslation;
			SPMonitoredScope val2 = new SPMonitoredScope("TranslationImportTimerJobDefinition.ProcessWorkItem", 120000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
				(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
			});
			try
			{
				processWorkItemResult = importProcessor.Process(out payload, out packageGroupId);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			LroLoggerVisitor lroLoggerVisitor = new LroLoggerVisitor(val, RecordOperation.Import);
			records.Accept(lroLoggerVisitor, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
			lroLoggerVisitor.WriteToLog();
			if (processWorkItemResult == ProcessWorkItemResult.Delayed || processWorkItemResult == ProcessWorkItemResult.Throttled)
			{
				val.AddSuccess(TranslationResources.GetString("TranslationImportPaused"));
			}
			else
			{
				val.AddSuccess(TranslationResources.GetString("TranslationImportFinished"));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639365u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationImportTimerJobDefinition.ProcessWorkItemCore: Failed due to exception.  (Exception: {0})", ex);
			LroLoggerVisitor lroLoggerVisitor2 = new LroLoggerVisitor(val, RecordOperation.Import);
			records.Accept(lroLoggerVisitor2, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
			lroLoggerVisitor2.WriteToLog();
			val.AddError(TranslationResources.GetFormattedString("TranslationImportFailedMessage", ex.Message));
			payload = null;
			processWorkItemResult = ProcessWorkItemResult.Failed;
			if (packageGroupId != Guid.Empty)
			{
				records.Add(new BatchRecord(packageGroupId, RecordOperation.Import, BatchRecordResult.BatchEnd));
				records.Add(new WorkItemRecord(workItem.Id, RecordOperation.Import, WorkItemRecordResult.WorkItemFailed, 0L, translatorName, string.Empty, (!flag) ? TranslationType.Vendor : TranslationType.Machine, ex));
			}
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
}
