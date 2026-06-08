using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class ExportProcessor : TranslationWorkItemProcessor
{
	private const int ItemsPerExplicitBatch = 100;

	private const int FolderNameRepetitionLimit = 5;

	private const int UnknownFolderId = -1;

	private ExportPayload ExportPayload => base.Payload as ExportPayload;

	private bool PayloadIsExplicit => base.Payload is ExportExplicitPayload;

	private ExportExplicitPayload ExplicitPayload
	{
		get
		{
			if (!PayloadIsExplicit)
			{
				throw new InvalidOperationException();
			}
			return base.Payload as ExportExplicitPayload;
		}
	}

	private ExportInferPayload InferPayload
	{
		get
		{
			if (PayloadIsExplicit)
			{
				throw new InvalidOperationException();
			}
			return base.Payload as ExportInferPayload;
		}
	}

	private TranslatableWeb TranslatableWeb { get; set; }

	private TranslatableList TranslatableList { get; set; }

	private Dictionary<string, long> MachineTranslationMaxFileSizeMap { get; set; }

	internal ExportProcessor(SPWorkItem workItem, SPWorkItemCollection workItems, SPJobState jobState, SPWeb web, RecordCollection records, IVariationsLog lroLogger, DateTime yieldTime)
		: base(workItem, workItems, jobState, web, records, lroLogger, yieldTime)
	{
		if (ExportPayload == null)
		{
			throw new ArgumentOutOfRangeException("workItem");
		}
		SPList listById = GetListById(base.WorkItem.ParentId);
		TranslatableWeb = TranslatableWeb.GetTranslatableWeb(web, base.TranslatableSite);
		TranslatableWeb.EnsureTranslationListFieldsAvailable();
		TranslatableList = TranslatableList.GetTranslatableList(listById, TranslatableWeb);
		if (ExportPayload.TranslatorType == TranslationType.Machine && !TranslatableList.MachineTranslationEnabled)
		{
			ULS.SendTraceTag(1638800u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor: Machine translation is disabled on list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", listById.Title, listById.ID, listById.ParentWeb.ID, listById.ParentWeb.Site.ID);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
		}
		if (ExportPayload.TranslatorType == TranslationType.Vendor && !TranslatableList.VendorTranslationEnabled)
		{
			ULS.SendTraceTag(1638801u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor: Vendor translation is disabled on list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", listById.Title, listById.ID, listById.ParentWeb.ID, listById.ParentWeb.Site.ID);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
		}
		if (!TranslatableList.MayUserExportSingleItem(base.User) || (!TranslatableList.MayUserExportMultipleItems(base.User) && (!PayloadIsExplicit || ExplicitPayload.ItemIds.Count > 1)))
		{
			ULS.SendTraceTag(1638802u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor: User has insufficient permissions to export this list.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", listById.Title, listById.ID, listById.ParentWeb.ID, listById.ParentWeb.Site.ID);
			throw new UnauthorizedAccessException(TranslationResources.GetString("ErrorTranslatableListInsufficientExportPermissions"));
		}
		if (ExportPayload.TranslatorType == TranslationType.Machine)
		{
			if (!base.TranslatableSite.TranslationServiceAvailable)
			{
				ULS.SendTraceTag(1638803u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor: Translation service application needed to translate list is not currently available.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", listById.Title, listById.ID, listById.ParentWeb.ID, listById.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceUnavailable"));
			}
			if (!base.TranslatableSite.TranslationServiceSupportsXliff)
			{
				ULS.SendTraceTag(2172352u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor: Translation service application configured to block XLIFF files.  (Title: {0}, Id: {1}, Web: {2}, Site: {3})", listById.Title, listById.ID, listById.ParentWeb.ID, listById.ParentWeb.Site.ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceXlifffDisabled"));
			}
		}
		TranslatableList.EnsureListHasTranslationFields();
	}

	internal sealed override ProcessWorkItemResult Process(out TranslationPayload updatedPayload, out Guid packageGroupId)
	{
		packageGroupId = Guid.Empty;
		if (base.LroLogger != null)
		{
			string text = ((TranslatableList.List.RootFolder != null) ? TranslatableList.List.RootFolder.ServerRelativeUrl : CommonUtilities.ConcatUrls(TranslatableWeb.Web.ServerRelativeUrl, TranslatableList.List.Title));
			base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationExportStartedExportingList", text));
		}
		ProcessWorkItemResult processWorkItemResult = ProcessWorkItemResult.Succeeded;
		if (base.Site.ReadOnly)
		{
			if (PayloadIsExplicit)
			{
				updatedPayload = ExplicitPayload;
			}
			else
			{
				updatedPayload = InferPayload;
			}
			ULS.SendTraceTag(1638804u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.Process: Site is marked as read only, delaying until next iteration (Site: {0}).", base.Site.ID);
			return ProcessWorkItemResult.Delayed;
		}
		SPFile val = CreateEmptyTranslationPackage(TranslatableList, base.WorkItem.BatchId, base.WorkItem.Created, base.User, base.LroLogger);
		TranslationPackage translationPackage = TranslationPackage.Create();
		int num = 0;
		int num2 = int.MaxValue;
		while (true)
		{
			if (PayloadIsExplicit)
			{
				if (ExplicitPayload.ItemIds.Count >= num2)
				{
					throw new InvalidOperationException();
				}
				num2 = ExplicitPayload.ItemIds.Count;
			}
			ContentIterator contentIterator = new ContentIterator();
			num = ProcessBatch(val, translationPackage, contentIterator, num);
			if (PayloadIsExplicit)
			{
				if (ExplicitPayload.ItemIds.Count == 0)
				{
					break;
				}
			}
			else if (!contentIterator.Cancelled)
			{
				break;
			}
			if (contentIterator.Cancelled)
			{
				processWorkItemResult = ProcessWorkItemResult.Throttled;
				break;
			}
		}
		if (num == 0 && base.LroLogger != null)
		{
			base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationExportNoItemsRequireExport"));
		}
		using (Stream stream = val.OpenBinaryStream())
		{
			translationPackage.WriteTo(stream);
			val.SaveBinary(stream);
			val.Update();
		}
		if (base.LroLogger != null)
		{
			LroLoggerVisitor lroLoggerVisitor = new LroLoggerVisitor(base.LroLogger, RecordOperation.Export);
			base.Records.Accept(lroLoggerVisitor, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
			lroLoggerVisitor.WriteToLog();
		}
		long length = val.Length;
		PostProcess(val, translationPackage, processWorkItemResult);
		if (PayloadIsExplicit)
		{
			updatedPayload = ExplicitPayload;
		}
		else
		{
			updatedPayload = InferPayload;
		}
		base.Records.Add(new BatchRecord(base.WorkItem.BatchId, RecordOperation.Export, BatchRecordResult.BatchEnd));
		base.Records.Add(new WorkItemRecord(base.WorkItem.Id, RecordOperation.Export, (processWorkItemResult == ProcessWorkItemResult.Succeeded) ? WorkItemRecordResult.WorkItemCompleted : WorkItemRecordResult.WorkItemThrottled, length, string.Empty, val.ParentFolder.ServerRelativeUrl, ExportPayload.TranslatorType));
		return processWorkItemResult;
	}

	private void PostProcess(SPFile file, TranslationPackage package, ProcessWorkItemResult workItemResult)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		CommonUtilities.ConfirmNotNull((object)package, "package");
		ULS.SendTraceTag(1638806u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.PostProcess: {0} items exported.", package.AllFiles.Count);
		if (package.AllFiles.Count == 0)
		{
			ULS.SendTraceTag(1638807u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.PostProcess: Deleting XLIFF package.");
			DeletePackages(file, deleteCompletedPackages: false);
			file = null;
		}
		if (ExportPayload.TranslatorType == TranslationType.Vendor)
		{
			WriteManifest();
		}
		if (workItemResult != ProcessWorkItemResult.Succeeded)
		{
			ULS.SendTraceTag(1638808u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.PostProcess: Work item was not completed.  Export will continue at a later time.");
			if (file != null)
			{
				ExportPayload.CompletedPackages.Add(((SPItem)file.Item).ID);
			}
		}
		else if (file != null || ExportPayload.CompletedPackages.Count > 0)
		{
			if (ExportPayload.TranslatorType == TranslationType.Machine)
			{
				try
				{
					EnqueueMachineTranslationJob(file, package, lastJobInBatch: true);
					return;
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(1638810u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Monitorable, "TranslationExportExplicitWorkItem.PostProcess: Failed to create machine translation job.");
					DeletePackages(file, deleteCompletedPackages: true);
					return;
				}
			}
			SPFolder val = RetrieveFolder(TranslatableList, ExportPayload, base.WorkItem.Created, base.User, create: false);
			if (val != null)
			{
				TranslationEmail.SendExportFolderSuccessEmail(val, TranslatableWeb.Web, base.Payload.EmailContacts);
			}
		}
		else
		{
			ULS.SendTraceTag(1638811u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.PostProcess: No content was exported.");
			SendFailureEmail();
		}
	}

	private void SendFailureEmail()
	{
		MetricsVisitor metricsVisitor = new MetricsVisitor();
		base.Records.Accept(metricsVisitor, RecordVisitOrder.UniqueId, latestSuccessesOnly: true, excludePreviouslyVisited: false);
		if (metricsVisitor.ListItemErrors == 0)
		{
			ReadOnlyCollection<string> itemsWithResult = metricsVisitor.GetItemsWithResult(ListItemRecordResult.ItemHasNoTranslatableContent);
			if (ExportPayload.TranslatorType == TranslationType.Machine)
			{
				if (itemsWithResult.Count == 1)
				{
					SPListItem listItem = TranslatableWeb.Web.GetListItem(itemsWithResult[0]);
					TranslationEmail.SendManualMachineTranslationSingleNoContentEmail(listItem, base.Payload.EmailContacts);
				}
				else
				{
					TranslationEmail.SendManualMachineTranslationBulkNoContentEmail(TranslatableList.List, base.Payload.EmailContacts);
				}
			}
			else if (itemsWithResult.Count == 1)
			{
				SPListItem listItem2 = TranslatableWeb.Web.GetListItem(itemsWithResult[0]);
				TranslationEmail.SendExportSingleNoContentEmail(listItem2, base.Payload.EmailContacts);
			}
			else
			{
				TranslationEmail.SendExportBulkNoContentEmail(TranslatableList.List, base.Payload.EmailContacts);
			}
			return;
		}
		bool flag = metricsVisitor.ListItemSuccesses == 0 && metricsVisitor.ListItemWarnings == 0 && metricsVisitor.ListItemErrors == 1;
		ReadOnlyCollection<string> itemsWithResult2 = metricsVisitor.GetItemsWithResult(RecordResult.Error);
		if (ExportPayload.TranslatorType == TranslationType.Machine)
		{
			if (flag)
			{
				SPListItem listItem3 = TranslatableWeb.Web.GetListItem(itemsWithResult2[0]);
				TranslationEmail.SendManualMachineTranslationSingleFailureEmail(listItem3, base.Payload.EmailContacts);
			}
			else
			{
				TranslationEmail.SendManualMachineTranslationBulkFailureEmail(TranslatableList.List, base.Payload.EmailContacts);
			}
		}
		else if (flag)
		{
			SPListItem listItem4 = TranslatableWeb.Web.GetListItem(itemsWithResult2[0]);
			TranslationEmail.SendExportSingleFailureEmail(listItem4, base.Payload.EmailContacts);
		}
		else
		{
			TranslationEmail.SendExportBulkFailureEmail(TranslatableList.List, base.Payload.EmailContacts);
		}
	}

	private int ProcessBatch(SPFile file, TranslationPackage package, ContentIterator iterator, int itemsProcessed)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		CommonUtilities.ConfirmNotNull((object)package, "package");
		CommonUtilities.ConfirmNotNull((object)iterator, "iterator");
		List<int> itemsInExplicitBatch = null;
		bool hasProcessedItem = false;
		SPQuery query = ((!PayloadIsExplicit) ? BuildInferQuery() : BuildExplicitQuery(out itemsInExplicitBatch));
		iterator.ProcessListItems(TranslatableList.List, query, checked(delegate(SPListItem item)
		{
			if (base.JobState.ShouldStop || (DateTime.UtcNow > base.YieldTime && hasProcessedItem))
			{
				iterator.Cancel = true;
				if (PayloadIsExplicit && itemsInExplicitBatch != null)
				{
					ExplicitPayload.ItemIds.AddRange(itemsInExplicitBatch);
				}
			}
			else if (PayloadIsExplicit || IsValidForInferExport(item))
			{
				ProcessItem(item, package, iterator);
				hasProcessedItem = true;
				if (!iterator.Cancel)
				{
					itemsProcessed++;
					if (!PayloadIsExplicit)
					{
						InferPayload.LastItemProcessed = ((SPItem)item).ID;
					}
					else if (itemsInExplicitBatch != null)
					{
						itemsInExplicitBatch.Remove(((SPItem)item).ID);
					}
				}
				else if (PayloadIsExplicit && itemsInExplicitBatch != null)
				{
					ExplicitPayload.ItemIds.AddRange(itemsInExplicitBatch);
				}
			}
		}), delegate(SPListItem item, Exception exception)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(item, RecordOperation.Export, ListItemRecordResult.UnexpectedException, exception));
			}
			ULS.SendTraceTag(1638812u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ExportProcessor.ProcessBatch: Failed to process item due to unexpected exception.  Cleaning up and aborting export. (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", item.Title, item.Url, ((SPItem)item).ID, exception);
			if (base.LroLogger != null)
			{
				LroLoggerVisitor lroLoggerVisitor = new LroLoggerVisitor(base.LroLogger, RecordOperation.Import);
				base.Records.Accept(lroLoggerVisitor, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
				lroLoggerVisitor.WriteToLog();
			}
			DeletePackages(file, deleteCompletedPackages: true);
			return true;
		});
		return itemsProcessed;
	}

	private static bool IsValidForInferExport(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		try
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_completed;", (string)null, item.Web.Language);
			string text = item[FieldId.TranslationStatusFieldId] as string;
			if (text == localizedString)
			{
				return false;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				return true;
			}
		}
		catch (ArgumentException)
		{
		}
		if (PublishingPage.IsPublishingPage(item))
		{
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(item);
			if (!string.IsNullOrWhiteSpace(publishingPage.ReconciledSourcePageVersion))
			{
				return true;
			}
			ULS.SendTraceTag(1638813u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.IsValidForInferExport: Page was variated prior to site upgrade, will not export. (Title: {0}, Url: {1}, Id: {2})", item.Title, item.Url, ((SPItem)item).ID);
		}
		else
		{
			try
			{
				string value = item[FieldId.VariationsItemGroupId] as string;
				if (!string.IsNullOrWhiteSpace(value))
				{
					return true;
				}
				ULS.SendTraceTag(1638814u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.IsValidForInferExport: Item does not have valid VariationsItemGroupId, will not export. (Title: {0}, Url: {1}, Id: {2})", item.Title, item.Url, ((SPItem)item).ID);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1638815u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.IsValidForInferExport: Item was not propogated by variations, will not export. (Title: {0}, Url: {1}, Id: {2})", item.Title, item.Url, ((SPItem)item).ID);
			}
		}
		return false;
	}

	private void ProcessItem(SPListItem item, TranslationPackage package, ContentIterator iterator)
	{
		//IL_01e5: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)package, "package");
		TranslatableVariantItem translatableVariantItem = null;
		string text = CommonUtilities.ConcatUrls(item.ParentList.ParentWeb.ServerRelativeUrl, item.Url);
		try
		{
			translatableVariantItem = TranslatableVariantItem.GetTranslatableVariantItem(item, TranslatableList, base.Records);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1638816u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessItem: Item cannot be exported.  Skipping.  (Title: {0}, Url: {1}, Id: {2})", item.Title, text, ((SPItem)item).ID);
		}
		if (translatableVariantItem == null)
		{
			return;
		}
		XliffFile xliffFile = null;
		long maximumFileSizeInBytes = TranslationWorkItemProcessor.GetMaximumFileSizeInBytes(base.Site, ExportPayload.TranslatorType, "xlf");
		checked
		{
			try
			{
				SPFile targetFile = null;
				if (ExportPayload.TranslatorType == TranslationType.Machine && translatableVariantItem.ListItem.File != null)
				{
					try
					{
						targetFile = CopyVariantToTranslationPackagesLibrary(translatableVariantItem);
					}
					catch (InvalidOperationException)
					{
						return;
					}
				}
				xliffFile = translatableVariantItem.Export(ExportPayload.TranslatorType, ExportPayload.SourceLanguage, ExportPayload.TargetLanguage, out var _, targetFile);
				if (xliffFile != null)
				{
					xliffFile.HeaderElement.TranslationPackageGroupId = base.WorkItem.BatchId;
					xliffFile.EnsureValidForExport();
					if (xliffFile.Length + XliffRoot.Length > maximumFileSizeInBytes)
					{
						ULS.SendTraceTag(1638817u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessItem: Failed to export item, XLIFF package too large.  Skipping.  (Title: {0}, Url: {1}, Id: {2})", item.Title, text, ((SPItem)item).ID);
						if (base.Records != null)
						{
							base.Records.Add(new ListItemRecord(item, RecordOperation.Export, ListItemRecordResult.ItemTooLargeToExport));
						}
						xliffFile = null;
					}
				}
			}
			catch (InvalidOperationException ex3)
			{
				ULS.SendTraceTag(1638818u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessItem: Failed to export item.  Skipping.  (Title: {0}, Url: {1}, Id: {2}, Exception {3})", item.Title, text, ((SPItem)item).ID, ex3);
				xliffFile = null;
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				ULS.SendTraceTag(1638819u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessItem: Failed to export item.  Skipping.  (Title: {0}, Url: {1}, Id: {2}, Exception {3})", item.Title, text, ((SPItem)item).ID, ex5);
				xliffFile = null;
			}
			List<XliffFile> list = new List<XliffFile>();
			if (xliffFile != null)
			{
				list.Add(xliffFile);
			}
			ProcessTranslatableTerms(list, translatableVariantItem);
			long num = XliffRoot.Length;
			foreach (XliffFile item2 in list)
			{
				num += item2.Length;
			}
			if (num > maximumFileSizeInBytes)
			{
				ULS.SendTraceTag(1638848u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessItem: Failed to export item, XLIFF package too large. Skipping.  (Title: {0}, Url: {1}, Id: {2})", item.Title, text, ((SPItem)item).ID);
				if (base.Records != null)
				{
					base.Records.Add(new ListItemRecord(item, RecordOperation.Export, ListItemRecordResult.ItemTooLargeToExport));
				}
				return;
			}
			if (num + package.Length > maximumFileSizeInBytes)
			{
				ULS.SendTraceTag(1638849u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessItem: Failed to export item, XLIFF package too large. Resuming next Timer Job run.  (Title: {0}, Url: {1}, Id: {2})", item.Title, text, ((SPItem)item).ID);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationExportPausedPackageTooLarge", item.Name));
				}
				iterator.Cancel = true;
				return;
			}
			foreach (XliffFile item3 in list)
			{
				package.AddFile(item3);
			}
		}
	}

	private void ProcessTranslatableTerms(List<XliffFile> files, TranslatableVariantItem variant)
	{
		CommonUtilities.ConfirmNotNull((object)files, "files");
		CommonUtilities.ConfirmNotNull((object)variant, "variant");
		IList<TranslatableTerm> associatedTranslatableTerms = variant.GetAssociatedTranslatableTerms();
		if (associatedTranslatableTerms == null)
		{
			return;
		}
		long maximumFileSizeInBytes = TranslationWorkItemProcessor.GetMaximumFileSizeInBytes(base.Site, ExportPayload.TranslatorType, "xlf");
		foreach (TranslatableTerm item in associatedTranslatableTerms)
		{
			XliffFile xliffFile = null;
			CultureInfo cultureInfo = TranslatableWeb.Locale;
			if (cultureInfo == null)
			{
				cultureInfo = ExportPayload.TargetLanguage;
			}
			xliffFile = item.Export(ExportPayload.TranslatorType, ExportPayload.SourceLanguage, cultureInfo, TaxonomySubcomponents.LocalCustomProperties, changesOnly: true);
			if (xliffFile != null)
			{
				xliffFile.HeaderElement.TranslationPackageGroupId = base.WorkItem.BatchId;
				xliffFile.EnsureValidForExport();
				if (checked(xliffFile.Length + XliffRoot.Length) > maximumFileSizeInBytes)
				{
					ULS.SendTraceTag(1638850u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessTranslatableTerms: Failed to export term, XLIFF package too large.  Skipping.  (Name: {0}, Id: {1})", item.TaxonomyTerm.Name, item.TaxonomyTerm.Id);
					if (base.Records != null)
					{
						base.Records.Add(new TermSetItemRecord(item.TaxonomyTerm, RecordOperation.Export, TermSetItemRecordResult.TermTooLargeToExport));
					}
					xliffFile = null;
				}
			}
			if (xliffFile != null)
			{
				files.Add(xliffFile);
			}
		}
	}

	private SPFile CopyVariantToTranslationPackagesLibrary(TranslatableVariantItem variant)
	{
		//IL_01a3: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)variant.ListItem.File, "variant.ListItem.File");
		SPFolder val = RetrieveFolder(TranslatableList, ExportPayload, base.WorkItem.Created, base.User, create: true);
		string newFileName = GetNewFileName(TranslatableList, val, variant.Extension);
		SPFile val2 = null;
		if (variant.IsBinaryMachineTranslationSupported && variant.ShouldBinaryContentBeExported)
		{
			try
			{
				long num = 0L;
				if (MachineTranslationMaxFileSizeMap == null)
				{
					MachineTranslationMaxFileSizeMap = new Dictionary<string, long>();
				}
				if (!MachineTranslationMaxFileSizeMap.ContainsKey(variant.Extension))
				{
					num = TranslationWorkItemProcessor.GetMaximumFileSizeInBytes(base.Site, ExportPayload.TranslatorType, variant.Extension);
					MachineTranslationMaxFileSizeMap.Add(variant.Extension, num);
				}
				else
				{
					num = MachineTranslationMaxFileSizeMap[variant.Extension];
				}
				if (variant.ListItem.File.Length > num)
				{
					ULS.SendTraceTag(1638851u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.CopyVariantToTranslationPackagesLibrary: File too large for Machine Translation. Skipping.  (Title: {0}, URL: {1}, File Size: {2}, Maxium Size: {3})", variant.ListItem.Title, variant.ListItem.Url, variant.ListItem.File.Length, num);
					if (base.Records != null)
					{
						base.Records.Add(new ListItemRecord(variant.ListItem, RecordOperation.Export, ListItemRecordResult.ItemTooLargeForTranslationService));
					}
					throw new InvalidOperationException();
				}
				using Stream stream = variant.ListItem.File.OpenBinaryStream();
				val2 = val.Files.Add(newFileName, stream);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1638852u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.CopyVariantToTranslationPackagesLibrary: Could not copy list item to Translation Packages libary.  (Name: {0}, Exception: {1})", variant.ListItem.Name, ex2);
			}
		}
		else if (!variant.IsBinaryMachineTranslationSupported)
		{
			ULS.SendTraceTag(1638853u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.CopyVariantToTranslationPackagesLibrary: Variant item extension is not supported by Translation Service.  (Name: {0})", variant.ListItem.Name);
		}
		if (val2 != null)
		{
			ULS.SendTraceTag(1638854u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.CopyVariantToTranslationPackagesLibrary: Successfully copied variant to TPL.  (Name: {0}, TPL Name: {1})", variant.ListItem.Name, val2.Name);
		}
		return val2;
	}

	private void EnqueueMachineTranslationJob(SPFile file, TranslationPackage package, bool lastJobInBatch)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		if (file == null && ExportPayload.CompletedPackages.Count == 0)
		{
			throw new InvalidOperationException();
		}
		SPServiceContext context = SPServiceContext.GetContext(base.Site);
		TranslationServiceApplicationProxy translationServiceApplicationProxy = (TranslationServiceApplicationProxy)(object)context.GetDefaultProxy(typeof(TranslationServiceApplicationProxy));
		if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null)
		{
			ThreadCultureScope val = new ThreadCultureScope(base.Site.RootWeb);
			try
			{
				SPGroup byName = base.Site.RootWeb.SiteGroups.GetByName(TranslationResources.GetString("TranslatorsGroupName"));
				byName.AddUser(base.User);
			}
			catch (SPException)
			{
				ULS.SendTraceTag(2490591u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.EnqueueMachineTranslationJob: Translators group does not exist on the RootWeb, it may have been deleted or renamed. Machine Translation operations may fail.");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			TranslationJob translationJob = new TranslationJob(context, ExportPayload.TargetLanguage);
			ULS.SendTraceTag(1638855u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.EnqueueMachineTranslationJob: Creating TranslationJob with service application.  (Id: {0})", translationJob.JobId);
			if (ExportPayload.UserCredentials == null)
			{
				ULS.SendTraceTag(1638856u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.EnqueueMachineTranslationJob: No valid user token provided, cannot proceed.  (Id: {0})", translationJob.JobId);
				throw new InvalidOperationException();
			}
			translationJob.UserToken = ExportPayload.UserCredentials;
			ULS.SendTraceTag(1638857u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.EnqueueMachineTranslationJob: Successfully added OAuth token to timer job.  (Id: {0})", translationJob.JobId);
			List<int> list = new List<int>();
			if (file != null)
			{
				string text = CommonUtilities.ConcatUrls(base.Site.Url, file.Url);
				translationJob.AddFile(text, text);
				ProcessBinUnit(package, translationJob);
				list.Add(((SPItem)file.Item).ID);
			}
			foreach (int completedPackage in ExportPayload.CompletedPackages)
			{
				try
				{
					SPListItem itemById = base.TranslatableSite.TranslationPackagesLibrary.GetItemById(completedPackage);
					string text2 = CommonUtilities.ConcatUrls(base.Site.Url, itemById.File.Url);
					translationJob.AddFile(text2, text2);
					list.Add(((SPItem)itemById).ID);
					TranslationPackage translationPackage = null;
					if (itemById.File != null && itemById.File.Exists)
					{
						using Stream stream = itemById.File.OpenBinaryStream();
						translationPackage = TranslationPackage.ReadFrom(stream);
					}
					if (translationPackage != null)
					{
						ProcessBinUnit(translationPackage, translationJob);
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1638858u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.EnqueueMachineTranslationJob: Failed to retrieve previously exported package.  Lost content will not be machine translated.  (Id: {0})", completedPackage);
				}
			}
			translationJob.Start();
			EnqueueMachineTranslationImportWorkItem(((SPPersistedObject)translationServiceApplicationProxy).DisplayName, list, translationJob.JobId, lastJobInBatch);
			if (base.LroLogger != null)
			{
				base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationExportCreateTranslationJob", translationJob.JobId));
			}
			return;
		}
		ULS.SendTraceTag(1638859u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.EnqueueMachineTranslationJob: Failed to find proxy for translation service application.");
		throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableSiteMachineTranslationServiceUnavailable"));
	}

	private void ProcessBinUnit(TranslationPackage package, TranslationJob job)
	{
		CommonUtilities.ConfirmNotNull((object)package, "package");
		CommonUtilities.ConfirmNotNull((object)job, "job");
		foreach (XliffExternalFile sourceBinaryExternalFile in package.GetSourceBinaryExternalFiles())
		{
			if (string.IsNullOrEmpty(sourceBinaryExternalFile.Href))
			{
				continue;
			}
			ULS.SendTraceTag(1638860u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.ProcessBinUnit: Adding binary file to Machine Translation job (File: {0})", sourceBinaryExternalFile.Href);
			try
			{
				job.AddFile(sourceBinaryExternalFile.Href, sourceBinaryExternalFile.Href);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1638861u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.ProcessBinUnit: Could not enqueue file in Job, skipping. (File: {0}, Exception: {1})", sourceBinaryExternalFile.Href, ex);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationMachineExportBinUnitFailed", sourceBinaryExternalFile.Href));
				}
			}
		}
	}

	private void EnqueueMachineTranslationImportWorkItem(string translatorName, List<int> packageIds, Guid jobId, bool lastJobInBatch)
	{
		CommonUtilities.ConfirmNotNull((object)jobId, "jobId");
		CommonUtilities.ConfirmNotNull((object)packageIds, "packageIds");
		ULS.SendTraceTag(1638862u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ExportProcessor.EnqueueMachineTranslationImportWorkItem: Creating work item to import after successful machine translation of job.  (Id: {0})", jobId);
		Guid tenantId = Guid.Empty;
		if (base.Site.SiteSubscription != null && base.Site.SiteSubscription.Id != (SPSiteSubscriptionIdentifier)null)
		{
			tenantId = base.Site.SiteSubscription.Id.Id;
		}
		List<string> emailContacts = null;
		if (lastJobInBatch)
		{
			emailContacts = base.Payload.EmailContacts;
		}
		ImportPayload importPayload = new ImportPayload(emailContacts, tenantId, translatorName, packageIds, jobId);
		string text = importPayload.Serialize();
		base.Site.AddWorkItem(Guid.Empty, DateTime.UtcNow, TranslationImportTimerJobDefinition.WorkItemGuid, base.Web.ID, base.TranslatableSite.TranslationPackagesLibrary.ID, -1, false, Guid.Empty, base.WorkItem.BatchId, base.WorkItem.UserId, (byte[])null, text, Guid.Empty);
	}

	private void WriteManifest()
	{
		SPFolder val = RetrieveFolder(TranslatableList, ExportPayload, base.WorkItem.Created, base.User, create: false);
		if (val == null)
		{
			ULS.SendTraceTag(1638863u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.WriteManifest: Failed to retrieve folder.  Not writing manifest.");
			return;
		}
		SPFile val2 = RetrieveManifest(val, create: true);
		if (val2 == null)
		{
			ULS.SendTraceTag(1638864u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.WriteManifest: Failed to retrieve or create manifest file.  Not writing manifest.");
			return;
		}
		ULS.SendTraceTag(1638865u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.WriteManifest: Writing manifest.");
		Stream stream = null;
		try
		{
			stream = val2.OpenBinaryStream();
			stream.Position = stream.Length;
			using StreamWriter streamWriter = new StreamWriter(stream);
			stream = null;
			ManifestVisitor visitor = new ManifestVisitor(streamWriter);
			base.Records.Accept(visitor, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: false);
			streamWriter.Flush();
			val2.SaveBinary(streamWriter.BaseStream);
			val2.Update();
		}
		finally
		{
			if (stream != null)
			{
				stream.Dispose();
				stream = null;
			}
		}
	}

	internal SPFile CreateEmptyTranslationPackage(TranslatableList translatableList, Guid uniqMarker, DateTime timeStampMarker, SPUser permissionsUser, IVariationsLog lroLogger = null)
	{
		string extension = ".xlf";
		SPFolder val = RetrieveFolder(translatableList, ExportPayload, timeStampMarker, permissionsUser, create: true);
		string newFileName = GetNewFileName(translatableList, val, extension);
		byte[] array = new byte[0];
		SPFile val2 = val.Files.Add(newFileName, array);
		if (uniqMarker != Guid.Empty)
		{
			val2.Item[TranslationFieldIds.TranslationPackageGroupId] = uniqMarker;
			val2.Item.SystemUpdate(false);
		}
		ULS.SendTraceTag(1638872u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ExportProcessor.CreateEmptyTranslationPackage: Created file {0}.", val2.Name);
		if (lroLogger != null)
		{
			lroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationExportPackageCreated", val2.ServerRelativeUrl));
		}
		return val2;
	}

	internal static SPFolder RetrieveFolder(TranslatableList translatableList, int uniqMarker, DateTime timeStampMarker, SPUser permissionsUser, bool create)
	{
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		CommonUtilities.ConfirmNotNull((object)permissionsUser, "permissionsUser");
		int folderId = -1;
		return RetrieveFolderCore(translatableList, uniqMarker, timeStampMarker, permissionsUser, create, out folderId);
	}

	private static SPFolder RetrieveFolder(TranslatableList translatableList, ExportPayload payload, DateTime timeStampMarker, SPUser permissionsUser, bool create)
	{
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		CommonUtilities.ConfirmNotNull((object)permissionsUser, "permissionsUser");
		CommonUtilities.ConfirmNotNull((object)payload, "payload");
		int folderId = -1;
		SPFolder val = RetrieveFolderCore(translatableList, payload.FolderId, timeStampMarker, permissionsUser, create, out folderId);
		if (payload.FolderId == -1 && val != null)
		{
			payload.FolderId = folderId;
		}
		return val;
	}

	private static SPFolder RetrieveFolderCore(TranslatableList translatableList, int uniqMarker, DateTime timeStampMarker, SPUser permissionsUser, bool create, out int folderId)
	{
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		CommonUtilities.ConfirmNotNull((object)permissionsUser, "permissionsUser");
		SPFolder userParentFolder = RetrieveUserFolder(translatableList, permissionsUser, create);
		return RetrieveJobFolder(translatableList, userParentFolder, uniqMarker, timeStampMarker, create, out folderId);
	}

	private static SPFolder RetrieveUserFolder(TranslatableList translatableList, SPUser permissionsUser, bool create)
	{
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		CommonUtilities.ConfirmNotNull((object)permissionsUser, "permissionsUser");
		string text = CommonUtilities.GetFolderNameForUser(permissionsUser);
		if (text.Length > 128 || !SPUrlUtility.IsLegalFileName(text))
		{
			text = ((SPMember)permissionsUser).ID.ToString("D", CultureInfo.InvariantCulture);
		}
		SPFolderCollection subFolders = translatableList.TranslatableSite.TranslationPackagesLibrary.RootFolder.SubFolders;
		SPFolder val = null;
		try
		{
			val = subFolders[text];
		}
		catch (ArgumentException)
		{
		}
		if (val == null && create)
		{
			val = subFolders.Add(text);
			SPListItem item = val.Item;
			SPRoleDefinition byType = translatableList.TranslatableSite.TranslationPackagesLibrary.ParentWeb.RoleDefinitions.GetByType((SPRoleType)3);
			if (!((SPSecurableObject)translatableList.TranslatableSite.TranslationPackagesLibrary).HasUniqueRoleAssignments)
			{
				((SPSecurableObject)translatableList.TranslatableSite.TranslationPackagesLibrary).BreakRoleInheritance(true);
			}
			ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)translatableList.TranslatableSite.TranslationPackagesLibrary).RoleAssignments, (SPPrincipal)(object)permissionsUser, byType, true);
			((SPSecurableObject)item).BreakRoleInheritance(false);
			ProvisioningHelper.AddRoleAssignment(((SPSecurableObject)item).RoleAssignments, (SPPrincipal)(object)permissionsUser, byType, true);
		}
		return val;
	}

	private static SPFolder RetrieveJobFolder(TranslatableList translatableList, SPFolder userParentFolder, int uniqMarker, DateTime timeStampMarker, bool create, out int folderId)
	{
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		if (userParentFolder == null)
		{
			folderId = -1;
			return null;
		}
		string text = timeStampMarker.ToString("yyyyMMddThhmmssffffZ", CultureInfo.InvariantCulture);
		string text2 = ((translatableList.List.RootFolder != null) ? translatableList.List.RootFolder.Name : translatableList.List.Title);
		string name = translatableList.TranslatableWeb.Web.Name;
		string format = "{0}{1}";
		string empty = string.Empty;
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}-{1}-{2}-", new object[3] { name, text2, text });
		checked
		{
			if (text3.Length + 10 > 128 || !SPUrlUtility.IsLegalFileName(text3))
			{
				text3 = string.Empty;
			}
			SPFolderCollection subFolders = userParentFolder.SubFolders;
			SPFolder val = null;
			bool flag = false;
			if (uniqMarker == -1)
			{
				int num = 0;
				for (num = 0; num < 5; num++)
				{
					try
					{
						empty = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text3, num });
						val = subFolders[empty];
					}
					catch (ArgumentException)
					{
						val = null;
						break;
					}
				}
				if (num < 5)
				{
					empty = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text3, num });
				}
				else
				{
					int num2 = 0;
					while (num2 < 100)
					{
						num = new Random().Next();
						try
						{
							empty = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text3, num });
							val = subFolders[empty];
							num2++;
						}
						catch (ArgumentException)
						{
							val = null;
							break;
						}
					}
					empty = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text3, num });
				}
				folderId = num;
			}
			else
			{
				flag = true;
				empty = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text3, uniqMarker });
				folderId = uniqMarker;
			}
			if (flag)
			{
				try
				{
					val = subFolders[empty];
				}
				catch (ArgumentException)
				{
				}
			}
			if (val == null && create)
			{
				val = subFolders.Add(empty);
			}
			return val;
		}
	}

	private SPFile RetrieveManifest(SPFolder folder, bool create)
	{
		//IL_00fd: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)folder, "folder");
		CommonUtilities.ConfirmNotNull((object)folder.Item, "folder.Item");
		SPFile val = null;
		if (ExportPayload.Manifest >= 1)
		{
			SPList parentList = folder.Item.ParentList;
			try
			{
				SPListItem itemById = parentList.GetItemById(ExportPayload.Manifest);
				val = itemById.File;
			}
			catch (ArgumentException)
			{
			}
		}
		if (val == null && create)
		{
			string text = TranslationResources.GetString("TranslationExportManifestFileName") + ".txt";
			byte[] array = new byte[0];
			try
			{
				val = folder.Files.Add(text, array);
				val.Item[TranslationFieldIds.TranslationPackageGroupId] = base.WorkItem.BatchId;
				val.Item.SystemUpdate(false);
				ExportPayload.Manifest = ((SPItem)val.Item).ID;
				ULS.SendTraceTag(1638873u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.RetrieveManifest: Created manifest file {0}.", val.Name);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(1638874u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.RetrieveManifest: Failed to create manifest file.  (Exception: {0})", ex3);
			}
		}
		return val;
	}

	internal static string GetNewFileNameUsingIdentifier(TranslatableList translatableList, SPFolder folder, string fileIdentifer, string extension)
	{
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		CommonUtilities.ConfirmNotNull((object)folder, "folder");
		CommonUtilities.ConfirmNotNullOrEmptyString(extension, "extension");
		CommonUtilities.ConfirmNotNullOrEmptyString(fileIdentifer, "fileIdentifier");
		return GetNewFileName(translatableList, extension, fileIdentifer, useGuid: false);
	}

	private static string GetNewFileName(TranslatableList translatableList, string extension, string fileIdentifier, bool useGuid)
	{
		return GetNewFileNameCore(translatableList, extension, fileIdentifier, useGuid);
	}

	private static string GetNewFileName(TranslatableList translatableList, string extension, int number, bool useGuid)
	{
		return GetNewFileNameCore(translatableList, extension, number.ToString("D4", CultureInfo.InvariantCulture), useGuid);
	}

	private static string GetNewFileNameCore(TranslatableList translatableList, string extension, string fileIdentifier, bool useGuid)
	{
		string text = null;
		if (!useGuid)
		{
			string text2 = ((translatableList.List.RootFolder != null) ? translatableList.List.RootFolder.Name : translatableList.List.Title);
			text = translatableList.TranslatableWeb.Web.Name + "-" + text2 + "-" + fileIdentifier + extension;
			if (text.Length > 128)
			{
				text = fileIdentifier + extension;
			}
		}
		if (string.IsNullOrWhiteSpace(text) || text.Length > 128 || !SPUrlUtility.IsLegalFileName(text))
		{
			text = Guid.NewGuid().ToString() + extension;
		}
		return text;
	}

	private string GetNewFileName(TranslatableList translatableList, SPFolder folder, string extension)
	{
		int count = ((SPBaseCollection)folder.Files).Count;
		int number = ((ExportPayload.Manifest >= 1) ? count : checked(count + 1));
		return GetNewFileName(translatableList, extension, number, useGuid: false);
	}

	private void DeletePackages(SPFile file, bool deleteCompletedPackages)
	{
		//IL_0046: Expected O, but got Unknown
		//IL_0180: Expected O, but got Unknown
		if (file != null)
		{
			SPFolder parentFolder = file.ParentFolder;
			SPFolder parentFolder2 = parentFolder.ParentFolder;
			string serverRelativeUrl = file.ServerRelativeUrl;
			try
			{
				file.Delete();
				ULS.SendTraceTag(1638876u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.DeletePackages: Deleted file.  (Url: {0})", serverRelativeUrl);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1638877u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.DeletePackages: Failed to delete file. (Url: {0}, Exception: {1})", serverRelativeUrl, ex2);
			}
			DeleteFolder(parentFolder);
			DeleteFolder(parentFolder2);
		}
		if (!deleteCompletedPackages)
		{
			return;
		}
		List<int> list = new List<int>(ExportPayload.CompletedPackages);
		if (ExportPayload.Manifest >= 1)
		{
			list.Add(ExportPayload.Manifest);
		}
		foreach (int item in list)
		{
			SPFolder val = null;
			SPFolder folder = null;
			try
			{
				SPListItem itemById = base.TranslatableSite.TranslationPackagesLibrary.GetItemById(item);
				if (itemById.File != null)
				{
					string serverRelativeUrl2 = itemById.File.ServerRelativeUrl;
					val = itemById.File.ParentFolder;
					folder = val.ParentFolder;
					itemById.File.Delete();
					ULS.SendTraceTag(1638880u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.DeletePackages: Deleted file.  (Url: {0})", serverRelativeUrl2);
				}
			}
			catch (ArgumentException ex3)
			{
				ULS.SendTraceTag(1638881u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.DeletePackages: Failed to retrieve package.  (Id: {0}, Exception: {1})", item, ex3);
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				ULS.SendTraceTag(1638882u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.DeletePackages: Failed to delete package.  (Id: {0}, Exception: {1}).", item, ex5);
			}
			DeleteFolder(val);
			DeleteFolder(folder);
		}
	}

	private static void DeleteFolder(SPFolder folder)
	{
		//IL_0059: Expected O, but got Unknown
		if (folder == null || folder.Item == null)
		{
			return;
		}
		string name = folder.Name;
		if (folder != folder.Item.ParentList.RootFolder && folder.ItemCount == 0)
		{
			try
			{
				folder.Delete();
				ULS.SendTraceTag(2364314u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.DeleteFolder: Deleted folder.  (Name: {0})", name);
				return;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2364315u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportProcessor.DeleteFolder: Failed to delete folder. (Name: {0}, Exception: {1})", name, ex2);
				return;
			}
		}
		ULS.SendTraceTag(2364316u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportProcessor.DeleteFolder: Failed to delete folder, not empty or RootFolder of Translation Packages Library. (Name: {0})", name);
	}

	private SPQuery BuildInferQuery()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		SPField val = TranslatableList.List.Fields[SPBuiltInFieldId.ID];
		SPField val2 = TranslatableList.List.Fields[TranslationFieldIds.TranslationStatus];
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_completed;", (string)null, checked((uint)base.Web.Locale.LCID));
		CamlQueryHelper val3 = new CamlQueryHelper();
		val3.AddOrderByClause((BuiltInOrderBy)1);
		val3.AddWhereClause((OperationType)8, val2.InternalName, val2.Type, localizedString);
		if (InferPayload.LastItemProcessed > 0)
		{
			val3.AddWhereClause((OperationType)3, val.InternalName, val.Type, InferPayload.LastItemProcessed.ToString(CultureInfo.InvariantCulture));
			val3.AddWhereClause((OperationType)0);
		}
		SPQuery query = val3.Query;
		query.ViewAttributes = "Scope='Recursive'";
		query.RowLimit = 100u;
		return query;
	}

	private SPQuery BuildExplicitQuery(out List<int> itemsInExplicitBatch)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		List<int> itemIds = ExplicitPayload.ItemIds;
		if (itemIds.Count == 0)
		{
			itemsInExplicitBatch = null;
			return null;
		}
		itemIds.Sort();
		SPField val = TranslatableList.List.Fields[SPBuiltInFieldId.ID];
		CamlQueryHelper val2 = new CamlQueryHelper();
		val2.AddOrderByClause((BuiltInOrderBy)1);
		val2.AddWhereClause((OperationType)1, val.InternalName, val.Type, itemIds[0].ToString(CultureInfo.InvariantCulture));
		int i;
		for (i = 1; i < itemIds.Count && i < 100; i = checked(i + 1))
		{
			val2.AddWhereClause((OperationType)1, val.InternalName, val.Type, itemIds[i].ToString(CultureInfo.InvariantCulture));
			val2.AddWhereClause((OperationType)9);
		}
		itemsInExplicitBatch = itemIds.GetRange(0, i);
		itemIds.RemoveRange(0, i);
		SPQuery query = val2.Query;
		query.ViewAttributes = "Scope='Recursive'";
		query.RowLimit = 100u;
		return query;
	}
}
