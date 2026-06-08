using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class ImportProcessor : TranslationWorkItemProcessor
{
	private const int ItemsPerBatch = 100;

	internal bool IsMachineTranslation => ImportPayload.TranslationJobId != Guid.Empty;

	internal string TranslatorName => ImportPayload.TranslatorName;

	private Guid CurrentBatchId { get; set; }

	private bool OpenBatch { get; set; }

	private ImportPayload ImportPayload => base.Payload as ImportPayload;

	private SPListItem TranslationPackageItem { get; set; }

	private bool IsResumed { get; set; }

	private TranslationJobStatus TranslationJobStatus { get; set; }

	private TranslatableWeb TranslatableWeb { get; set; }

	private TranslatableList TranslatableList { get; set; }

	internal ImportProcessor(SPWorkItem workItem, SPWorkItemCollection workItems, SPJobState jobState, SPWeb web, RecordCollection records, IVariationsLog lroLogger, DateTime yieldTime)
		: base(workItem, workItems, jobState, web, records, lroLogger, yieldTime)
	{
		if (ImportPayload == null)
		{
			throw new ArgumentOutOfRangeException("workItem");
		}
		IsResumed = !string.IsNullOrWhiteSpace(ImportPayload.LastFileProcessed);
	}

	internal sealed override ProcessWorkItemResult Process(out TranslationPayload updatedPayload, out Guid packageGroupId)
	{
		bool flag = false;
		ProcessWorkItemResult processWorkItemResult = ProcessWorkItemResult.Succeeded;
		packageGroupId = Guid.Empty;
		bool flag2 = false;
		if (IsMachineTranslation)
		{
			packageGroupId = base.WorkItem.BatchId;
			CurrentBatchId = base.WorkItem.BatchId;
			base.Records.Add(new BatchRecord(CurrentBatchId, RecordOperation.Import, BatchRecordResult.BatchBegin));
			OpenBatch = true;
			flag2 = IsMachineTranslationPending();
			flag = ShouldRevertForMachineTranslation(flag2);
			if (flag2)
			{
				if (flag)
				{
					processWorkItemResult = ProcessWorkItemResult.Delayed;
				}
				else
				{
					processWorkItemResult = ProcessWorkItemResult.Failed;
					if (base.Records != null)
					{
						base.Records.Add(new BatchRecord(CurrentBatchId, RecordOperation.Import, BatchRecordResult.BatchEnd, TranslationResources.GetFormattedString("TranslationImportMachineTranslationExpired", ImportPayload.TranslationJobId)));
						base.Records.Add(new WorkItemRecord(base.WorkItem.Id, RecordOperation.Import, WorkItemRecordResult.WorkItemCompleted, 0L, ImportPayload.TranslatorName, string.Empty, TranslationType.Machine));
						OpenBatch = false;
					}
				}
			}
		}
		long num = 0L;
		int num2 = int.MaxValue;
		while (ImportPayload.PackageIds.Count != 0 && processWorkItemResult == ProcessWorkItemResult.Succeeded && !flag2)
		{
			if (base.Site.ReadOnly)
			{
				ULS.SendTraceTag(1638925u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Site is marked as read only, delaying until next iteration (Site: {0}).", base.Site.ID);
				processWorkItemResult = ProcessWorkItemResult.Delayed;
				break;
			}
			TranslatableWeb = null;
			TranslatableList = null;
			if (ImportPayload.PackageIds.Count >= num2)
			{
				throw new InvalidOperationException();
			}
			num2 = ImportPayload.PackageIds.Count;
			int num3 = ImportPayload.PackageIds[0];
			if (ShouldRejectPackage(num3, out var package, out var webId, out var listId, out var message))
			{
				TranslationEmail.SendImportPackageRejectedFailureEmail(base.Web, base.Payload.EmailContacts);
				if (base.Records != null && IsMachineTranslation && OpenBatch)
				{
					base.Records.Add(new BatchRecord(CurrentBatchId, RecordOperation.Import, BatchRecordResult.BatchEnd, message));
					OpenBatch = false;
				}
				ULS.SendTraceTag(1638927u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Package was rejected. (Id: {0})", num3);
				DeleteCurrentPackage(package);
				continue;
			}
			if (webId == Guid.Empty && listId == Guid.Empty)
			{
				webId = base.Web.ID;
			}
			if (base.LroLogger != null)
			{
				base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationImportStartedImportingPackage", TranslationPackageItem.File.ServerRelativeUrl));
			}
			ULS.SendTraceTag(1638928u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ImportProcessor.Process: Validated package.  Beginning import.  (Id: {0})", ((SPItem)TranslationPackageItem).ID);
			SPWeb val = null;
			try
			{
				val = base.Site.OpenWeb(webId);
			}
			catch (FileNotFoundException ex)
			{
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportFailedToOpenWeb", webId));
				}
				ULS.SendTraceTag(1638929u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Failed to open web.  Skipping import package.  (Package: {0}, Web: {1}, Site: {2}, Exception: {3})", ((SPItem)TranslationPackageItem).ID, webId, base.Site.ID, ex);
				DeleteCurrentPackage(package);
				continue;
			}
			SPWeb val2 = val;
			try
			{
				val = null;
				SPList val3 = null;
				if (listId != Guid.Empty && !CommonUtilities.TryGetListByID(val2, listId, false, ref val3))
				{
					if (base.LroLogger != null)
					{
						base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportFailedToFindList", listId));
					}
					ULS.SendTraceTag(1638930u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Failed to retrieve list.  Skipping import package.  (Package: {0}, List: {1}, Web: {2}, Site: {3})", ((SPItem)TranslationPackageItem).ID, listId, webId, base.Site.ID);
					DeleteCurrentPackage(package);
					continue;
				}
				string text = string.Empty;
				if (val3 != null)
				{
					text = ((val3.RootFolder != null) ? val3.RootFolder.ServerRelativeUrl : CommonUtilities.ConcatUrls(val2.ServerRelativeUrl, val3.Title));
				}
				try
				{
					TranslatableWeb = TranslatableWeb.GetTranslatableWeb(val2, base.TranslatableSite);
					TranslatableWeb.EnsureTranslationListFieldsAvailable();
					TranslatableList = ((val3 != null) ? TranslatableList.GetTranslatableList(val3, TranslatableWeb) : null);
				}
				catch (ArgumentException ex2)
				{
					if (base.LroLogger != null)
					{
						base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportInvalidImportList", text, ex2.Message));
					}
					ULS.SendTraceTag(1638931u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Web or list not translatable.  Skipping import package.  (Package: {0}, List: {1}, Web: {2}, Site: {3}, Exception {4})", ((SPItem)TranslationPackageItem).ID, val3.Title, val2.ServerRelativeUrl, base.Site.ID, ex2);
					DeleteCurrentPackage(package);
					goto end_IL_0397;
				}
				if (TranslatableList == null)
				{
					goto IL_07ca;
				}
				if (IsMachineTranslation && !TranslatableList.MachineTranslationEnabled)
				{
					if (base.LroLogger != null)
					{
						base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportListMachineTranslationDisabled", text));
					}
					ULS.SendTraceTag(1638932u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Machine translation is disabled on list.  (Package: {0}, List: {1}, Web: {2}, Site: {3})", ((SPItem)TranslationPackageItem).ID, val3.Title, val2.ServerRelativeUrl, base.Site.ID);
					DeleteCurrentPackage(package);
					continue;
				}
				if (!IsMachineTranslation && !TranslatableList.VendorTranslationEnabled)
				{
					if (base.LroLogger != null)
					{
						base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportListVendorTranslationDisabled", text));
					}
					ULS.SendTraceTag(1638933u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: Vendor translation is disabled on list.  (Package: {0}, List: {1}, Web: {2}, Site: {3})", ((SPItem)TranslationPackageItem).ID, val3.Title, val2.ServerRelativeUrl, base.Site.ID);
					DeleteCurrentPackage(package);
					continue;
				}
				if (!TranslatableList.MayUserImportSingleItem(base.User) || (!TranslatableList.MayUserImportMultipleItems(base.User) && package.ListItemFiles.Count > 1))
				{
					if (base.LroLogger != null)
					{
						base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportListInsufficientPermissions", text));
					}
					ULS.SendTraceTag(1638934u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.Process: User has insufficient permissions to import this list.  (Package: {0}, List: {1}, Web: {2}, Site: {3})", ((SPItem)TranslationPackageItem).ID, val3.Title, val2.ServerRelativeUrl, base.Site.ID);
					DeleteCurrentPackage(package);
					continue;
				}
				TranslatableList.EnsureListHasTranslationFields();
				goto IL_07ca;
				IL_07ca:
				Guid translationPackageGroupId = package.AllFiles[0].HeaderElement.TranslationPackageGroupId;
				if (packageGroupId == Guid.Empty)
				{
					packageGroupId = translationPackageGroupId;
				}
				processWorkItemResult = ProcessCore(package);
				if (processWorkItemResult == ProcessWorkItemResult.Succeeded)
				{
					if (ImportPayload.PackageIds.Count == 1 && Guid.TryParse(ImportPayload.LastFileProcessed, out var result))
					{
						NotifyContacts(result);
					}
					if (TranslationPackageItem != null && TranslationPackageItem.File != null)
					{
						num = checked(num + TranslationPackageItem.File.Length);
					}
					ULS.SendTraceTag(1638935u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.Process: Import completed for package.  Deleting import package.  (Id: {0})", ((SPItem)TranslationPackageItem).ID);
					DeleteCurrentPackage(package);
					if (!IsMachineTranslation && translationPackageGroupId != Guid.Empty)
					{
						ULS.SendTraceTag(1638936u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.Process: Cleaning up export packages.");
						DeleteExportPackages(base.TranslatableSite, translationPackageGroupId);
					}
				}
				end_IL_0397:;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		TranslatableWeb = null;
		TranslatableList = null;
		updatedPayload = ImportPayload;
		if (processWorkItemResult == ProcessWorkItemResult.Succeeded || processWorkItemResult == ProcessWorkItemResult.Throttled)
		{
			if (OpenBatch)
			{
				base.Records.Add(new BatchRecord(CurrentBatchId, RecordOperation.Import, BatchRecordResult.BatchEnd));
			}
			base.Records.Add(new WorkItemRecord(base.WorkItem.Id, RecordOperation.Import, (processWorkItemResult == ProcessWorkItemResult.Succeeded) ? WorkItemRecordResult.WorkItemCompleted : WorkItemRecordResult.WorkItemThrottled, num, ImportPayload.TranslatorName, string.Empty, (!IsMachineTranslation) ? TranslationType.Vendor : TranslationType.Machine));
		}
		return processWorkItemResult;
	}

	private ProcessWorkItemResult ProcessCore(TranslationPackage package)
	{
		CommonUtilities.ConfirmNotNull((object)package, "package");
		ProcessWorkItemResult result = ProcessWorkItemResult.Succeeded;
		int num = 0;
		ContentIterator contentIterator = new ContentIterator();
		checked
		{
			while (num < package.AllFiles.Count)
			{
				ULS.SendTraceTag(1638937u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ImportProcessor.ProcessCore: Reading batch of files from import package.  (Id: {0})", ((SPItem)TranslationPackageItem).ID);
				Dictionary<string, XliffFile> dictionary = new Dictionary<string, XliffFile>();
				for (int i = num; i - num < 100 && i < package.AllFiles.Count; i++)
				{
					string key = TranslationPackage.GetKey(package.AllFiles[i]);
					dictionary.Add(key, package.AllFiles[i]);
				}
				num += dictionary.Count;
				ProcessBatch(dictionary, contentIterator);
				if (contentIterator.Cancelled)
				{
					result = ProcessWorkItemResult.Throttled;
					break;
				}
			}
			if (base.LroLogger != null)
			{
				LroLoggerVisitor lroLoggerVisitor = new LroLoggerVisitor(base.LroLogger, RecordOperation.Import);
				base.Records.Accept(lroLoggerVisitor, RecordVisitOrder.Chronological, latestSuccessesOnly: true, excludePreviouslyVisited: true);
				lroLoggerVisitor.WriteToLog();
			}
			return result;
		}
	}

	private void ProcessBatch(Dictionary<string, XliffFile> files, ContentIterator iterator)
	{
		CommonUtilities.ConfirmNotNull((object)files, "files");
		CommonUtilities.ConfirmNotNull((object)iterator, "iterator");
		Dictionary<string, XliffFile> dictionary = new Dictionary<string, XliffFile>();
		foreach (KeyValuePair<string, XliffFile> file in files)
		{
			if (file.Value.HeaderElement.HeaderType == XliffHeaderType.TermSetItem)
			{
				dictionary.Add(file.Key, file.Value);
			}
		}
		string lastFileProcessed = string.Empty;
		foreach (KeyValuePair<string, XliffFile> item in dictionary)
		{
			files.Remove(item.Key);
			XliffFile value = item.Value;
			RecordBatchChange(value);
			ProcessTerm(value);
			lastFileProcessed = item.Key;
		}
		CommitTermStores();
		if (files.Count == 0)
		{
			ImportPayload.LastFileProcessed = lastFileProcessed;
			if (base.JobState.ShouldStop || DateTime.UtcNow > base.YieldTime)
			{
				iterator.Cancel = true;
				iterator.ShouldCancel(IterationGranularity.Item);
			}
			return;
		}
		bool hasProcessedItem = false;
		SPQuery query = BuildImportQuery(files);
		iterator.ProcessListItems(TranslatableList.List, query, delegate(SPListItem item)
		{
			if (base.JobState.ShouldStop || (DateTime.UtcNow > base.YieldTime && hasProcessedItem))
			{
				iterator.Cancel = true;
			}
			else
			{
				string text = item.UniqueId.ToString();
				XliffFile xliffFile = files[text];
				files.Remove(text);
				RecordBatchChange(xliffFile);
				ProcessItem(item, xliffFile);
				ImportPayload.LastFileProcessed = text;
				hasProcessedItem = true;
			}
		}, delegate(SPListItem item, Exception exception)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(item, RecordOperation.Import, ListItemRecordResult.UnexpectedException, exception));
			}
			ULS.SendTraceTag(1638938u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ImportProcessor.ProcessBatch: Failed to process item.  Skipping item.  (Title: {0}, Url: {1}, Id:{2}, Exception {3})", item.Title, item.Url, ((SPItem)item).ID, exception);
			return CommonUtilities.IsFatalException(exception);
		});
		if (!iterator.Cancelled)
		{
			foreach (string key in files.Keys)
			{
				ULS.SendTraceTag(1638939u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.ProcessBatch: Failed to find item.  Skipping.  (Id: {0})", key);
			}
		}
		files.Clear();
	}

	private bool ProcessTerm(XliffFile file)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		TranslatableTermSet translatableTermSet = null;
		foreach (TranslatableTermSet translatableTermSet2 in TranslatableWeb.TranslatableTermSets)
		{
			if (translatableTermSet2.TaxonomyTermSet.TermStore.Id == file.TermSetItemHeader.TermStoreId && translatableTermSet2.TaxonomyTermSet.Id == file.TermSetItemHeader.TermSetId)
			{
				translatableTermSet = translatableTermSet2;
				break;
			}
		}
		if (translatableTermSet == null)
		{
			ULS.SendTraceTag(1638940u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.ProcessTerm: Term does not belong to a navigation term set for the target web.  Skipping term.  (Original: {0})", file.Original);
			return false;
		}
		TranslatableTerm term = translatableTermSet.GetTerm(file.Original, base.Records);
		if (term == null)
		{
			ULS.SendTraceTag(1638941u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.ProcessTerm: Term does not exist in navigation term set for the target web.  Skipping term.  (Original: {0})", file.Original);
			return false;
		}
		try
		{
			return term.Import(file, TaxonomySubcomponents.LocalCustomProperties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1638942u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ImportProcessor.ProcessTerm: Failed to process term due to unexpected exception.  Skipping term.  (Id: {0}, Exception {1})", term.TaxonomyTerm.Id, ex);
			if (base.Records != null)
			{
				base.Records.Add(new TermSetItemRecord(term.TaxonomyTerm, RecordOperation.Import, TermSetItemRecordResult.UnexpectedException, ex));
			}
			if (CommonUtilities.IsFatalException(ex))
			{
				throw;
			}
			return false;
		}
	}

	internal void CommitTermStores()
	{
		foreach (TranslatableTermSet translatableTermSet in TranslatableWeb.TranslatableTermSets)
		{
			translatableTermSet.AutoCommitTermStore.CommitAll();
		}
	}

	private void ProcessItem(SPListItem item, XliffFile file)
	{
		//IL_00f8: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)file, "file");
		TranslatableVariantItem translatableVariantItem = null;
		try
		{
			if (IsMachineTranslation && !DidBinUnitMachineTranslationSucceed(file, item))
			{
				return;
			}
			translatableVariantItem = TranslatableVariantItem.GetTranslatableVariantItem(item, TranslatableList, base.Records);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1638943u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ProcessItem: Item cannot be imported.  Skipping.  (Title: {0}, Url: {1}, Id: {2})", item.Title, item.Url, ((SPItem)item).ID);
		}
		if (translatableVariantItem != null)
		{
			try
			{
				bool updateRequired = false;
				translatableVariantItem.Import(file, ImportPayload.TranslatorName, out updateRequired);
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(1638944u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ProcessItem: Failed to import item.  Skipping.  (Title: {0}, Url: {1}, Id: {2}, Exception {3})", item.Title, translatableVariantItem.ServerRelativeUrl, ((SPItem)item).ID, ex2);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(1638945u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ProcessItem: Failed to import item.  Skipping.  (Title: {0}, Url: {1}, Id: {2}, Exception {3})", item.Title, translatableVariantItem.ServerRelativeUrl, ((SPItem)item).ID, ex4);
			}
		}
	}

	private void RecordBatchChange(XliffFile nextFileToProcess)
	{
		CommonUtilities.ConfirmNotNull((object)nextFileToProcess, "nextFileToProcess");
		if (base.Records != null && CurrentBatchId != nextFileToProcess.HeaderElement.TranslationPackageGroupId)
		{
			if (CurrentBatchId != Guid.Empty)
			{
				base.Records.Add(new BatchRecord(CurrentBatchId, RecordOperation.Import, BatchRecordResult.BatchEnd));
				OpenBatch = false;
			}
			CurrentBatchId = nextFileToProcess.HeaderElement.TranslationPackageGroupId;
			base.Records.Add(new BatchRecord(CurrentBatchId, RecordOperation.Import, BatchRecordResult.BatchBegin));
			OpenBatch = true;
		}
	}

	private bool DidBinUnitMachineTranslationSucceed(XliffFile file, SPListItem packageItem)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		if (file.BodyElement.BinUnitElements.Count > 1)
		{
			XliffBinUnit xliffBinUnit = file.BodyElement.BinUnitElements[0];
			if (xliffBinUnit.TargetElement.File is XliffExternalFile xliffExternalFile && !string.IsNullOrEmpty(xliffExternalFile.Href))
			{
				TranslationItemInfo machineTranslationResult = GetMachineTranslationResult(xliffExternalFile.Href);
				if (machineTranslationResult == null || !machineTranslationResult.Succeeded)
				{
					ULS.SendTraceTag(1638946u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ConfirmMachineTranslationBinarySucceeded: Bin-unit translation failed. (File: {0}, Error Message: {1})", xliffExternalFile.Href, (machineTranslationResult == null) ? string.Empty : machineTranslationResult.ErrorMessage);
					if (base.Records != null)
					{
						base.Records.Add(new ListItemRecord(packageItem, RecordOperation.Import, ListItemRecordResult.ItemMachineTranslationFailed, (Exception)new SPException(xliffExternalFile.Href)));
					}
					return false;
				}
			}
		}
		return true;
	}

	private SPQuery BuildImportQuery(Dictionary<string, XliffFile> files)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)files, "files");
		if (files.Keys.Count > 100)
		{
			throw new ArgumentOutOfRangeException("files");
		}
		if (files.Keys.Count == 0)
		{
			return null;
		}
		SPField val = TranslatableList.List.Fields[SPBuiltInFieldId.UniqueId];
		CamlQueryHelper val2 = new CamlQueryHelper();
		val2.AddOrderByClause((BuiltInOrderBy)1);
		bool flag = true;
		foreach (string key in files.Keys)
		{
			if (Guid.TryParse(key, out var _))
			{
				if (flag)
				{
					val2.AddWhereClause((OperationType)1, val.InternalName, val.Type, key.ToString());
					flag = false;
				}
				else
				{
					val2.AddWhereClause((OperationType)1, val.InternalName, val.Type, key.ToString());
					val2.AddWhereClause((OperationType)9);
				}
			}
		}
		SPQuery query = val2.Query;
		query.ViewAttributes = "Scope='Recursive'";
		query.RowLimit = 100u;
		return query;
	}

	private bool IsMachineTranslationPending()
	{
		//IL_007b: Expected O, but got Unknown
		bool result = false;
		TranslationJobStatus = null;
		if (IsMachineTranslation)
		{
			SPServiceContext context = SPServiceContext.GetContext(base.Site);
			ULS.SendTraceTag(1638947u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "ImportProcessor.IsMachineTranslationPending: Retrieving status of machine translation job.  (JobId: {0})", ImportPayload.TranslationJobId.ToString());
			try
			{
				TranslationJobStatus = new TranslationJobStatus(context, ImportPayload.TranslationJobId);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1675401u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ImportProcessor.IsMachineTranslationPending: Could not connect to Translation Service Proxy, will consider the job status to be pending.  (JobId: {0}). NativeErrorMessage: {1}. NativeStackTrace: {2}", ImportPayload.TranslationJobId.ToString(), ex2.NativeErrorMessage, ex2.NativeStackTrace);
				ULS.SendExceptionTag(18740058u, ULSCat.msoulscat_SMS_Translation, (Exception)(object)ex2, "ImportProcessor.IsMachineTranslationPending: Could not connect to Translation Service Proxy, will consider the job status to be pending.  (JobId: {0}). NativeErrorMessage: {1}. NativeStackTrace: {2}.", ImportPayload.TranslationJobId.ToString(), ex2.NativeErrorMessage, ex2.NativeStackTrace);
				return true;
			}
			if (TranslationJobStatus.Count == 0)
			{
				ULS.SendTraceTag(1638976u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ImportProcessor.IsMachineTranslationPending: Machine translation job is empty or invalid.  (JobId: {0})", ImportPayload.TranslationJobId.ToString());
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslationImportFailedToRetrieveMachineTranslationJob"));
			}
			if (TranslationJobStatus.NotStarted != 0 || TranslationJobStatus.InProgress != 0)
			{
				ULS.SendTraceTag(1638977u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.IsMachineTranslationPending: Machine translation job not yet completed.  (JobId: {0}). NotStarted count = {1}. InProgress count = {2}", ImportPayload.TranslationJobId.ToString(), TranslationJobStatus.NotStarted, TranslationJobStatus.InProgress);
				result = true;
			}
		}
		return result;
	}

	private bool ShouldRevertForMachineTranslation(bool machineTranslationPending)
	{
		bool result = false;
		if (machineTranslationPending)
		{
			if (base.LroLogger != null)
			{
				base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationImportMachineTranslationPending", ImportPayload.TranslationJobId));
			}
			TimeSpan value = new TimeSpan(1, 0, 0, 0);
			if (base.WorkItem.Created > DateTime.UtcNow.Subtract(value))
			{
				result = true;
			}
			else
			{
				ULS.SendTraceTag(1638978u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.ShouldRevertForMachineTranslation: Maximum waiting time on machine translation job exhausted.  Import will not be retried.  (JobId: {0})", ImportPayload.TranslationJobId);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(TranslationResources.GetFormattedString("TranslationImportMachineTranslationExpired", ImportPayload.TranslationJobId));
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1638979u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.ShouldRevertForMachineTranslation: Machine translation job completed.  (JobId: {0})", ImportPayload.TranslationJobId);
			if (base.LroLogger != null)
			{
				base.LroLogger.AddSuccess(TranslationResources.GetFormattedString("TranslationImportMachineTranslationCompleted", ImportPayload.TranslationJobId));
			}
		}
		return result;
	}

	private TranslationItemInfo GetMachineTranslationResult(string url)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(url, "url");
		if (TranslationJobStatus == null || TranslationJobStatus.NotStarted != 0 || TranslationJobStatus.InProgress != 0)
		{
			throw new InvalidOperationException();
		}
		ItemTypes types = ItemTypes.Succeeded | ItemTypes.Failed | ItemTypes.Canceled;
		ReadOnlyCollection<TranslationItemInfo> items = TranslationJobStatus.GetItems(types);
		TranslationItemInfo translationItemInfo = null;
		foreach (TranslationItemInfo item in items)
		{
			if (item.OutputFile == url)
			{
				translationItemInfo = item;
				break;
			}
		}
		if (translationItemInfo == null)
		{
			ULS.SendTraceTag(1638981u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.GetMachineTranslationResult: Failed to find url in machine translation job.");
		}
		return translationItemInfo;
	}

	private bool ShouldRejectPackage(int packageId, out TranslationPackage package, out Guid webId, out Guid listId, out string message)
	{
		bool flag = false;
		webId = Guid.Empty;
		listId = Guid.Empty;
		package = null;
		message = string.Empty;
		try
		{
			TranslationPackageItem = base.TranslatableSite.TranslationPackagesLibrary.GetItemById(packageId);
			flag = TranslationPackageItem.File == null;
		}
		catch (ArgumentException)
		{
			message = TranslationResources.GetFormattedString("TranslationImportPackageMissing", packageId);
			if (base.LroLogger != null)
			{
				base.LroLogger.AddError(message);
			}
			ULS.SendTraceTag(1638982u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ShouldRejectPackage: Failed to retrieve package.  (Id: {0})", packageId);
			flag = true;
			ImportPayload.PackageIds.Remove(packageId);
		}
		if (!flag && TranslationJobStatus != null)
		{
			string url = CommonUtilities.ConcatUrls(base.Site.Url, TranslationPackageItem.File.Url);
			TranslationItemInfo machineTranslationResult = GetMachineTranslationResult(url);
			if (machineTranslationResult == null || !machineTranslationResult.Succeeded)
			{
				string text = ((machineTranslationResult == null) ? TranslationResources.GetString("TranslationImportMachineTranslationFailedCouldNotFindJobUrl") : machineTranslationResult.ErrorMessage);
				message = TranslationResources.GetFormattedString("TranslationImportMachineTranslationFailed", TranslationPackageItem.File.ServerRelativeUrl, text);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(message);
				}
				ULS.SendTraceTag(1638983u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ShouldRejectPackage: Machine translation for package failed.  (Id: {0})", packageId);
				flag = true;
			}
		}
		if (!flag)
		{
			try
			{
				using (Stream stream = TranslationPackageItem.File.OpenBinaryStream())
				{
					package = TranslationPackage.ReadFrom(stream, ImportPayload.LastFileProcessed);
				}
				package.EnsureNoDiscardedFiles();
				package.EnsureSingleWebAndList();
				if (package.WebIds.Count > 0)
				{
					webId = package.WebIds[0];
					listId = package.GetListIds(webId)[0];
				}
			}
			catch (XmlSchemaException ex2)
			{
				message = TranslationResources.GetFormattedString("TranslationImportPackageNotSchemaCompliant", TranslationPackageItem.File.ServerRelativeUrl, ex2.Message);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(message);
				}
				ULS.SendTraceTag(1638984u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ShouldRejectPackage: Package does not comply with XLIFF 1.2 strict schema.  (Id: {0}, Exception: {1})", packageId, ex2);
				flag = true;
			}
			catch (InvalidOperationException ex3)
			{
				message = TranslationResources.GetFormattedString("TranslationImportPackageNotImportable", TranslationPackageItem.File.ServerRelativeUrl);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(message);
				}
				ULS.SendTraceTag(1638985u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ShouldRejectPackage: Package contains elements that cannot be imported.  (Id: {0}, Exception: {1})", packageId, ex3);
				flag = true;
			}
			catch (XmlException ex4)
			{
				message = TranslationResources.GetFormattedString("TranslationImportPackageParsingFailed", TranslationPackageItem.File.ServerRelativeUrl);
				if (base.LroLogger != null)
				{
					base.LroLogger.AddError(message);
				}
				ULS.SendTraceTag(1638986u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Unexpected, "ImportProcessor.ShouldRejectPackage: Failed to parse package.  (Id: {0}, Exception: {1})", packageId, ex4);
				flag = true;
			}
		}
		if (!flag && webId != Guid.Empty && webId != base.Web.ID)
		{
			message = TranslationResources.GetFormattedString("TranslationImportPackageDifferentWeb", TranslationPackageItem.File.ServerRelativeUrl);
			if (base.LroLogger != null)
			{
				base.LroLogger.AddError(message);
			}
			ULS.SendTraceTag(1638987u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ShouldRejectPackage: Package contains items for a different web.  (Id: {0})", packageId);
			flag = true;
		}
		if (!flag && package.AllFiles.Count == 0)
		{
			message = TranslationResources.GetFormattedString("TranslationImportPackageEmpty", TranslationPackageItem.File.ServerRelativeUrl);
			if (base.LroLogger != null)
			{
				base.LroLogger.AddError(message);
			}
			ULS.SendTraceTag(1638988u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.ShouldRejectPackage: No files found in package.  (Id: {0})", packageId);
			flag = true;
		}
		return flag;
	}

	private void DeleteCurrentPackage(TranslationPackage package)
	{
		//IL_00a0: Expected O, but got Unknown
		//IL_012b: Expected O, but got Unknown
		if (TranslationPackageItem == null)
		{
			return;
		}
		ImportPayload.PackageIds.Remove(((SPItem)TranslationPackageItem).ID);
		if (TranslationPackageItem.File != null)
		{
			SPFolder parentFolder = TranslationPackageItem.File.ParentFolder;
			string serverRelativeUrl = TranslationPackageItem.File.ServerRelativeUrl;
			if (IsMachineTranslation)
			{
				DeleteMachineTranslationBinaryFiles(package);
			}
			try
			{
				TranslationPackageItem.File.Delete();
				ULS.SendTraceTag(1638989u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.DeleteCurrentPackage: Deleted file.  (Url: {0})", serverRelativeUrl);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1638990u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.DeleteCurrentPackage: Failed to delete file.  (Url: {0}, Exception: {1})", serverRelativeUrl, ex2);
			}
			if (parentFolder != null && parentFolder.Item != null && parentFolder != parentFolder.Item.ParentList.RootFolder && parentFolder.ItemCount == 0)
			{
				string name = parentFolder.Name;
				try
				{
					parentFolder.Delete();
					ULS.SendTraceTag(1638991u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.DeleteCurrentPackage: Deleted folder.  (Name: {0})", name);
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(1638992u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.DeleteCurrentPackage: Failed to delete folder.  (Name: {0}, Exception: {1})", name, ex4);
				}
			}
		}
		ImportPayload.LastFileProcessed = null;
		TranslationPackageItem = null;
	}

	internal static void DeleteExportPackages(TranslatableSite translatableSite, Guid translationPackageGroupId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_014c: Expected O, but got Unknown
		SPField val = translatableSite.TranslationPackagesLibrary.Fields[TranslationFieldIds.TranslationPackageGroupId];
		CamlQueryHelper val2 = new CamlQueryHelper();
		val2.AddWhereClause((OperationType)1, val.InternalName, val.Type, translationPackageGroupId.ToString());
		SPQuery query = val2.Query;
		query.ViewAttributes = "Scope='Recursive'";
		query.RowLimit = 1u;
		SPListItemCollection items = translatableSite.TranslationPackagesLibrary.GetItems(query);
		SPFolder jobFolder = null;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessFiles(items, delegate(SPFile file)
		{
			jobFolder = file.ParentFolder;
		}, (SPFile file, Exception exception) => false);
		if (jobFolder == null || jobFolder == translatableSite.TranslationPackagesLibrary.RootFolder)
		{
			return;
		}
		SPFolder parentFolder = jobFolder.ParentFolder;
		try
		{
			CommonUtilities.DeleteFolder(jobFolder);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1638993u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.DeleteExportPackages: Failed to delete folder.  (Name: {0}, Exception: {1})", jobFolder.Name, ex2);
		}
		if (parentFolder.ItemCount == 0 && parentFolder != parentFolder.Item.ParentList.RootFolder)
		{
			try
			{
				CommonUtilities.DeleteFolder(parentFolder);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(2364317u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.DeleteExportPackages: Failed to delete folder.  (Name: {0}, Exception: {1})", parentFolder.Name, ex4);
			}
		}
	}

	private void DeleteMachineTranslationBinaryFiles(TranslationPackage package)
	{
		//IL_0110: Expected O, but got Unknown
		if (package == null)
		{
			try
			{
				using Stream stream = TranslationPackageItem.File.OpenBinaryStream();
				package = TranslationPackage.ReadFrom(stream);
			}
			catch (XmlSchemaException ex)
			{
				ULS.SendTraceTag(1638994u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.DeleteMachineTranslationBinaryFiles: Package does not comply with XLIFF 1.2 strict schema.  Cannot clean up machine translation binary files.  (Id: {0}, Exception: {1})", ((SPItem)TranslationPackageItem).ID, ex);
				return;
			}
		}
		foreach (XliffExternalFile binaryExternalFile in package.GetBinaryExternalFiles())
		{
			if (string.IsNullOrEmpty(binaryExternalFile.Href))
			{
				continue;
			}
			try
			{
				SPFile file = base.Site.RootWeb.GetFile(binaryExternalFile.Href);
				if (file.Exists)
				{
					if (file.Item.ParentList.ID == base.TranslatableSite.TranslationPackagesLibrary.ID)
					{
						file.Delete();
					}
				}
				else
				{
					ULS.SendTraceTag(1667718u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportProcessor.DeleteMachineTranslationBinaryFiles: File does not exist, it may have been already deleted.  (Url: {0})", binaryExternalFile.Href);
				}
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(1638995u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportProcessor.DeleteMachineTranslationBinaryFiles: Failed to delete machine translation binary file.  (Url: {0}, Exception: {1})", binaryExternalFile.Href, ex3);
			}
		}
	}

	private void NotifyContacts(Guid itemUniqueId)
	{
		if (TranslatableList == null)
		{
			return;
		}
		MetricsVisitor metricsVisitor = new MetricsVisitor();
		base.Records.Accept(metricsVisitor, RecordVisitOrder.UniqueId, latestSuccessesOnly: true, excludePreviouslyVisited: false);
		checked
		{
			bool flag = metricsVisitor.ListItemSuccesses + metricsVisitor.ListItemWarnings == 0;
			bool flag2 = metricsVisitor.ListItemSuccesses + metricsVisitor.ListItemWarnings + metricsVisitor.ListItemErrors == 1 && !IsResumed;
			if (IsMachineTranslation)
			{
				if (flag2)
				{
					SPListItem itemByUniqueId = TranslatableList.List.GetItemByUniqueId(itemUniqueId);
					if (!flag)
					{
						TranslationEmail.SendManualMachineTranslationSingleSuccessEmail(itemByUniqueId, base.Payload.EmailContacts);
					}
					else
					{
						TranslationEmail.SendManualMachineTranslationSingleFailureEmail(itemByUniqueId, base.Payload.EmailContacts);
					}
				}
				else if (!flag)
				{
					TranslationEmail.SendManualMachineTranslationBulkSuccessEmail(TranslatableList.List, base.Payload.EmailContacts);
				}
				else
				{
					TranslationEmail.SendManualMachineTranslationBulkFailureEmail(TranslatableList.List, base.Payload.EmailContacts);
				}
			}
			else if (flag2)
			{
				SPListItem itemByUniqueId2 = TranslatableList.List.GetItemByUniqueId(itemUniqueId);
				if (!flag)
				{
					TranslationEmail.SendImportSingleSuccessEmail(itemByUniqueId2, base.Payload.EmailContacts);
				}
				else
				{
					TranslationEmail.SendImportSingleFailureEmail(itemByUniqueId2, base.Payload.EmailContacts);
				}
			}
			else if (!flag)
			{
				TranslationEmail.SendImportBulkSuccessEmail(TranslatableList.List, base.Payload.EmailContacts);
			}
			else
			{
				TranslationEmail.SendImportBulkFailureEmail(TranslatableList.List, base.Payload.EmailContacts);
			}
		}
	}
}
