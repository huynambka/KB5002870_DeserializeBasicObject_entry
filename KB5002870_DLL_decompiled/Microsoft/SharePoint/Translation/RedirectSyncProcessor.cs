using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal class RedirectSyncProcessor : SyncProcessor
{
	private List<int> itemsToExport;

	private List<Stream> filesToImport;

	private string translator = string.Empty;

	private Stream fileToDownload;

	private string fileIdentifier;

	private CultureInfo sourceCulture;

	private CultureInfo targetCulture;

	private SyncFailureType syncFailureReason;

	private Guid exportBatchGuid;

	private DateTime startTime;

	private RedirectType RedirectType { get; set; }

	private Guid TermSetId { get; set; }

	private Guid TermId { get; set; }

	protected string DialogUrl => CommonUtilities.ConcatUrls(CommonUtilities.ConcatUrls(base.List.List.ParentWebUrl, SPUtility.ContextLayoutsFolder), "/TranslationImportExport.aspx");

	protected string DialogWithLROJIdUrl => DialogUrl + '?' + "LROJ" + '=' + base.LongRunningOperationWrapper.JobId.ToString("B");

	internal RedirectSyncProcessor(TranslatableList list, RecordCollection records, Guid packageGroupId)
		: base(list, records, packageGroupId)
	{
	}

	internal void PrepareForExport(List<int> items, CultureInfo source, CultureInfo target, SyncFailureType reason)
	{
		CommonUtilities.ConfirmNotNull((object)source, "source");
		CommonUtilities.ConfirmNotNull((object)target, "target");
		ClearFields();
		RedirectType = RedirectType.Export;
		itemsToExport = items;
		sourceCulture = source;
		targetCulture = target;
		syncFailureReason = reason;
	}

	internal void PrepareForImport(List<Stream> files, string translatorName, SyncFailureType reason)
	{
		CommonUtilities.ConfirmNotNull((object)files, "files");
		CommonUtilities.ConfirmNotNull((object)translatorName, "translatorName");
		ClearFields();
		RedirectType = RedirectType.Import;
		filesToImport = files;
		syncFailureReason = reason;
		translator = translatorName;
	}

	internal void PrepareForTranslation(List<int> items, CultureInfo source, CultureInfo target, SyncFailureType reason)
	{
		CommonUtilities.ConfirmNotNull((object)source, "source");
		CommonUtilities.ConfirmNotNull((object)target, "target");
		ClearFields();
		RedirectType = RedirectType.Translation;
		itemsToExport = items;
		sourceCulture = source;
		targetCulture = target;
		syncFailureReason = reason;
	}

	internal void PrepareForDialogClosureAndRefreshment()
	{
		ClearFields();
		RedirectType = RedirectType.CloseAndRefresh;
	}

	internal void PrepareForDialogClosure()
	{
		ClearFields();
		RedirectType = RedirectType.Close;
	}

	internal void PrepareForFileDownload(Stream file, string exportingFileName, Guid batchGuid, DateTime itemStartTime)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		ClearFields();
		fileToDownload = file;
		fileIdentifier = exportingFileName;
		RedirectType = RedirectType.FileDownload;
		exportBatchGuid = batchGuid;
		startTime = itemStartTime;
	}

	internal void PrepareForTermRedirect(Guid termSetId, Guid termId)
	{
		if (termSetId == Guid.Empty || termId == Guid.Empty)
		{
			PrepareForDialogClosureAndRefreshment();
			return;
		}
		ClearFields();
		RedirectType = RedirectType.Term;
		TermSetId = termSetId;
		TermId = termId;
	}

	protected override SyncProcessor ProcessCore()
	{
		try
		{
			if (RedirectType == RedirectType.Export || RedirectType == RedirectType.Import || RedirectType == RedirectType.Translation)
			{
				if (base.WrapperRequestedCancel)
				{
					RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.List, base.Records, base.PackageGroupId);
					redirectSyncProcessor.PrepareForDialogClosure();
					return redirectSyncProcessor;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("querystring:");
				stringBuilder.AppendFormat("{0}={1}", "sourcelist", base.List.List.ID.ToString("B"));
				stringBuilder.AppendFormat("&{0}={1}", "type", (RedirectType == RedirectType.Import) ? "import" : "export");
				stringBuilder.AppendFormat("&{0}={1}", "fallbackReason", (int)syncFailureReason);
				switch (RedirectType)
				{
				case RedirectType.Export:
					if (itemsToExport == null)
					{
						stringBuilder.Append('&' + "infer=1&ids" + '=');
					}
					else
					{
						stringBuilder.Append('&' + "infer=0&ids" + '=');
						foreach (int item in itemsToExport)
						{
							stringBuilder.AppendFormat("{0}{1}", item, '|');
						}
					}
					stringBuilder.AppendFormat("&{0}={1}", "sourceLocale", sourceCulture.LCID);
					stringBuilder.AppendFormat("&{0}={1}", "targetLocale", targetCulture.LCID);
					break;
				case RedirectType.Import:
				{
					List<int> list = UploadFilesToPackagesLibrary(filesToImport, Guid.Empty);
					stringBuilder.Append('&' + "infer=1&ids=&packages" + '=');
					foreach (int item2 in list)
					{
						stringBuilder.AppendFormat("{0}{1}", item2, '|');
					}
					stringBuilder.AppendFormat("&{0}={1}", "translator", SPHttpUtility.UrlKeyValueEncode(translator));
					break;
				}
				case RedirectType.Translation:
					stringBuilder.AppendFormat("&{0}={1}", "mt", "1");
					if (itemsToExport == null)
					{
						stringBuilder.Append('&' + "infer=1&ids" + '=');
					}
					else
					{
						stringBuilder.Append('&' + "infer=0&ids" + '=');
						foreach (int item3 in itemsToExport)
						{
							stringBuilder.AppendFormat("{0}{1}", item3, '|');
						}
					}
					stringBuilder.AppendFormat("&{0}={1}", "sourceLocale", sourceCulture.LCID);
					stringBuilder.AppendFormat("&{0}={1}", "targetLocale", targetCulture.LCID);
					break;
				}
				base.LongRunningOperationWrapper.AddSuccess(stringBuilder.ToString());
				base.LongRunningOperationWrapper.NavigateWhenDoneUrl = DialogWithLROJIdUrl;
				base.LongRunningOperationWrapper.UpdateStatusRunning();
			}
			else if (RedirectType == RedirectType.CloseAndRefresh)
			{
				base.LongRunningOperationWrapper.NavigateWhenDoneUrl = DialogUrl + '?' + "refreshPage=1";
				base.LongRunningOperationWrapper.UpdateStatusRunning();
			}
			else if (RedirectType == RedirectType.Close)
			{
				base.LongRunningOperationWrapper.NavigateWhenDoneUrl = DialogUrl + '?' + "refreshPage=0";
				base.LongRunningOperationWrapper.UpdateStatusRunning();
			}
			else if (RedirectType == RedirectType.FileDownload)
			{
				List<Stream> list2 = new List<Stream>();
				list2.Add(fileToDownload);
				List<int> list3 = UploadFilesToPackagesLibrary(list2, exportBatchGuid);
				base.LongRunningOperationWrapper.NavigateWhenDoneUrl = DialogUrl + string.Format(CultureInfo.InvariantCulture, "?{0}={1}", new object[2]
				{
					"downloadFile",
					list3[0]
				});
				base.LongRunningOperationWrapper.UpdateStatusRunning();
			}
			else if (RedirectType == RedirectType.Term)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "?{0}={1}&{2}={3}", "termSet", TermSetId, "term", TermId);
				base.LongRunningOperationWrapper.NavigateWhenDoneUrl = DialogUrl + text;
				base.LongRunningOperationWrapper.UpdateStatusRunning();
			}
			return null;
		}
		finally
		{
			ClearFields();
		}
	}

	private void ClearFields()
	{
		itemsToExport = null;
		if (filesToImport != null)
		{
			foreach (Stream item in filesToImport)
			{
				item.Close();
			}
			filesToImport = null;
		}
		translator = string.Empty;
		if (fileToDownload != null)
		{
			fileToDownload.Close();
		}
		fileToDownload = null;
		sourceCulture = null;
		targetCulture = null;
		syncFailureReason = SyncFailureType.None;
		exportBatchGuid = Guid.Empty;
	}

	private List<int> UploadFilesToPackagesLibrary(List<Stream> files, Guid uniqMarker)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		ULS.SendTraceTag(1639108u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "RedirectSyncProcessor.UploadFilesToPackagesLibrary: Will try to upload files to packages library");
		SPUser realUser = base.List.TranslatableWeb.Web.CurrentUser;
		List<int> result = new List<int>();
		int tplFileId = -1;
		string folderUrl = string.Empty;
		long length = 0L;
		CommonUtilities.RunWithElevatedSiteAndWebEx(base.List.TranslatableSite.Site, base.List.TranslatableWeb.Web, true, false, (ElevatedSiteAndWebProcessor)checked(delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
		{
			SPList list = webElev.Lists[base.List.List.ID];
			TranslatableList translatableList = TranslatableList.GetTranslatableList(list);
			SPFolder val = ExportProcessor.RetrieveFolder(translatableList, -1, DateTime.UtcNow, realUser, create: true);
			folderUrl = val.ServerRelativeUrl;
			foreach (Stream file in files)
			{
				using Stream stream = file;
				try
				{
					string text = fileIdentifier;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = (((SPBaseCollection)val.Files).Count + 1).ToString(CultureInfo.InvariantCulture);
					}
					string newFileNameUsingIdentifier = ExportProcessor.GetNewFileNameUsingIdentifier(translatableList, val, text, ".xlf");
					SPListItem item = val.Files.Add(newFileNameUsingIdentifier, stream).Item;
					if (RedirectType == RedirectType.FileDownload)
					{
						tplFileId = ((SPItem)item).ID;
					}
					if (uniqMarker != Guid.Empty)
					{
						item[TranslationFieldIds.TranslationPackageGroupId] = uniqMarker;
						item.SystemUpdate(false);
					}
					ULS.SendTraceTag(1639109u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "RedirectSyncProcessor.UploadFilesToPackagesLibrary: File was successfully uploaded: (Name:{0})", newFileNameUsingIdentifier);
					result.Add(((SPItem)item).ID);
					if (item.File != null)
					{
						length += item.File.Length;
					}
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(1639110u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "RedirectSyncProcessor.UploadFilesToPackagesLibrary: Uploaded package is not homogenious. (Message: {0}, Inner Exception {1}).", ex.Message, ex.InnerException);
					throw;
				}
			}
		}));
		if (RedirectType == RedirectType.FileDownload && tplFileId != -1 && base.Records != null)
		{
			AddCompletedExportRecords(length, folderUrl);
			UpdateState(base.List.TranslatableSite.Site, base.List.TranslatableWeb.Web, base.List.TranslatableWeb.Web.CurrentUser, startTime);
		}
		ULS.SendTraceTag(1639111u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "RedirectSyncProcessor.UploadFilesToPackagesLibrary: All files were successfully uploaded");
		return result;
	}

	private void AddCompletedExportRecords(long length, string folderUrl)
	{
		if (base.Records != null)
		{
			base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Export, BatchRecordResult.BatchEnd));
			base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Export, WorkItemRecordResult.WorkItemCompleted, length, string.Empty, folderUrl));
		}
	}
}
