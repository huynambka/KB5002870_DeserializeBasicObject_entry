using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class TranslationSyncProcessor : SingleItemSyncProcessor
{
	protected override TranslationType TranslationType => TranslationType.Machine;

	private string Extension
	{
		get
		{
			string text = base.Item.Extension;
			int num = text.IndexOf('.');
			checked
			{
				if (num != -1 && num + 1 < text.Length)
				{
					text = text.Substring(num + 1);
				}
				return text;
			}
		}
	}

	private SPServiceContext ServiceContext { get; set; }

	private TranslationServiceApplicationProxy Proxy { get; set; }

	private string TranslatorName => ((SPPersistedObject)Proxy).DisplayName;

	internal TranslationSyncProcessor(TranslatableVariantItem item, Guid redirectTermSetId, Guid redirectTermId, RecordCollection records, Guid packageGroupId)
		: base(item, redirectTermSetId, redirectTermId, records, packageGroupId)
	{
		if (!base.Item.ReadOnlyMode)
		{
			RefetchReadOnlyItem(reuseListItem: true);
		}
		ServiceContext = SPServiceContext.GetContext(base.Item.TranslatableSite.Site);
		Proxy = (TranslationServiceApplicationProxy)(object)ServiceContext.GetDefaultProxy(typeof(TranslationServiceApplicationProxy));
		base.Operation = RecordOperation.Export;
		base.Translator = ((SPPersistedObject)Proxy).Name;
	}

	protected override SyncProcessor ProcessCore()
	{
		if (base.WrapperRequestedCancel)
		{
			return CreateCloseRedirector();
		}
		ULS.SendTraceTag(1639380u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationSyncProcessor.Process: Translating item. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
		try
		{
			bool shouldTranslateBinary = base.Item.ListItem.File != null && base.Item.ShouldBinaryContentBeExported && base.Item.IsBinaryMachineTranslationSupported;
			using Stream xliffStream = new MemoryStream();
			Export(xliffStream, shouldTranslateBinary, out var failureRedirector);
			if (failureRedirector != null)
			{
				return failureRedirector;
			}
			if (base.WrapperRequestedCancel)
			{
				return CreateCloseRedirector();
			}
			base.Operation = RecordOperation.Import;
			using Stream translatedXliffStream = new MemoryStream();
			using Stream translatedBinaryStream = new MemoryStream();
			Translate(xliffStream, shouldTranslateBinary, translatedXliffStream, translatedBinaryStream, out failureRedirector);
			if (failureRedirector != null)
			{
				return failureRedirector;
			}
			if (base.WrapperRequestedCancel)
			{
				return CreateCloseRedirector();
			}
			Import(translatedXliffStream, translatedBinaryStream);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639381u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Process: Translation failed for item. (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, ex);
			throw;
		}
		RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
		if (base.RedirectTermSetId != Guid.Empty && base.RedirectTermId != Guid.Empty)
		{
			redirectSyncProcessor.PrepareForTermRedirect(base.RedirectTermSetId, base.RedirectTermId);
		}
		else
		{
			redirectSyncProcessor.PrepareForDialogClosureAndRefreshment();
		}
		return redirectSyncProcessor;
	}

	private RedirectSyncProcessor CreateCloseRedirector()
	{
		RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
		redirectSyncProcessor.PrepareForDialogClosure();
		return redirectSyncProcessor;
	}

	private RedirectSyncProcessor CreateTimerJobRedirector(SyncFailureType failureType)
	{
		RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
		List<int> list = new List<int>();
		list.Add(((SPItem)base.Item.ListItem).ID);
		redirectSyncProcessor.PrepareForTranslation(list, base.Item.TranslatableWeb.SiteSourceCulture, base.Item.TranslatableWeb.MachineTranslationLanguage, failureType);
		return redirectSyncProcessor;
	}

	private RedirectSyncProcessor CreateRedirectorOrThrowOnServiceFailure(TranslationItemInfo result)
	{
		if (!result.Failed)
		{
			return null;
		}
		ULS.SendTraceTag(1639382u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.CreateRedirectorOrThrowOnServiceFailure: Synchronous translation failed.  Error: {0} - {1}", result.Result, result.ErrorMessage);
		return result.Result switch
		{
			TranslationResult.Timeout => CreateTimerJobRedirector(SyncFailureType.Timeout), 
			TranslationResult.SyncTranslationLimitExceeded => CreateTimerJobRedirector(SyncFailureType.MTQueueFull), 
			_ => throw new InvalidOperationException(result.ErrorMessage), 
		};
	}

	private bool Export(Stream xliffStream, bool shouldTranslateBinary, out RedirectSyncProcessor failureRedirector)
	{
		UpdateLROWrapperStatusText("TranslationSyncProcessorDialogExportMessage");
		failureRedirector = null;
		DateTime utcNow = DateTime.UtcNow;
		bool result = Commands.ExportItemAndAssociatedTerms(base.Item, TranslationType.Machine, xliffStream, base.PackageGroupId);
		long num = (shouldTranslateBinary ? base.Item.ListItem.File.Length : 0);
		if (xliffStream.Length == 0 && num == 0)
		{
			ULS.SendTraceTag(1639383u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Export: No translatable content found for item. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorExportSyncProcessorEmptyPackage"));
		}
		long maximumFileSizeInBytes = TranslationWorkItemProcessor.GetMaximumFileSizeInBytes(base.Item.TranslatableSite.Site.WebApplication);
		if (xliffStream.Length > maximumFileSizeInBytes || num > maximumFileSizeInBytes)
		{
			ULS.SendTraceTag(1639384u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Export: Failed to export item, file too large. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorExportProcessorResultFileIsTooBig"));
		}
		long num2 = TranslationJob.GetMaximumFileSize(ServiceContext, "xlf");
		long num3 = (shouldTranslateBinary ? TranslationJob.GetMaximumFileSize(ServiceContext, Extension) : 0);
		if (xliffStream.Length > num2 || num > num3)
		{
			ULS.SendTraceTag(1639385u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Export: Failed to export item, file too large for instant mode. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
			failureRedirector = CreateTimerJobRedirector(SyncFailureType.PackageTooLarge);
			return false;
		}
		xliffStream.Seek(0L, SeekOrigin.Begin);
		if (base.Records != null)
		{
			base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Export, BatchRecordResult.BatchEnd));
			base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Export, WorkItemRecordResult.WorkItemCompleted, xliffStream.Length, string.Empty, string.Empty, TranslationType.Machine));
		}
		UpdateState(base.List.TranslatableSite.Site, base.List.TranslatableWeb.Web, base.List.TranslatableWeb.Web.CurrentUser, utcNow);
		return result;
	}

	private void Translate(Stream xliffStream, bool shouldTranslateBinary, Stream translatedXliffStream, Stream translatedBinaryStream, out RedirectSyncProcessor failureRedirector)
	{
		UpdateLROWrapperStatusText("TranslationSyncProcessorDialogMTMessage");
		failureRedirector = null;
		if (base.Records != null)
		{
			base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Import, WorkItemRecordResult.WorkItemStarted, 0L, base.Translator, string.Empty, TranslationType.Machine));
			base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Import, BatchRecordResult.BatchBegin));
		}
		TranslationItemInfo translationItemInfo = null;
		SyncTranslator syncTranslator = new SyncTranslator(ServiceContext, base.Item.TranslatableWeb.MachineTranslationLanguage);
		if (xliffStream.Length != 0)
		{
			translationItemInfo = syncTranslator.Translate(xliffStream, translatedXliffStream, "xlf");
			if (translationItemInfo.Failed)
			{
				ULS.SendTraceTag(1639386u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Translate: Failed to translate item.  (Title: {0}, Url: {1}, Id: {2}, ErrorCode: {3} Error: {4})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, translationItemInfo.ErrorCode, translationItemInfo.ErrorMessage);
				failureRedirector = CreateRedirectorOrThrowOnServiceFailure(translationItemInfo);
			}
		}
		if (shouldTranslateBinary && (translationItemInfo == null || !translationItemInfo.Failed))
		{
			using Stream inputStream = base.Item.ListItem.File.OpenBinaryStream();
			translationItemInfo = syncTranslator.Translate(inputStream, translatedBinaryStream, Extension);
			if (translationItemInfo.Failed)
			{
				ULS.SendTraceTag(1639387u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Translate: Failed to translate binary.  (Title: {0}, Url: {1}, Id: {2}, Error: {3})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, translationItemInfo.ErrorMessage);
				failureRedirector = CreateRedirectorOrThrowOnServiceFailure(translationItemInfo);
			}
		}
		translatedXliffStream.Seek(0L, SeekOrigin.Begin);
		translatedBinaryStream.Seek(0L, SeekOrigin.Begin);
	}

	private void Import(Stream translatedXliffStream, Stream translatedBinaryStream)
	{
		UpdateLROWrapperStatusText("TranslationSyncProcessorDialogImportMessage");
		ULS.SendTraceTag(1639388u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationSyncProcessor.Import: Importing translation for item. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
		DateTime utcNow = DateTime.UtcNow;
		bool flag = false;
		try
		{
			if (base.Item.ListItem.File != null && base.Item.ListItem.File.RequiresCheckout)
			{
				base.Item.ListItem.File.CheckOut();
				flag = true;
			}
			bool flag2 = false;
			if (translatedBinaryStream.Length != 0)
			{
				base.Item.ListItem.File.SaveBinary(translatedBinaryStream);
				RefetchReadOnlyItem(reuseListItem: false);
				flag2 = true;
			}
			if (translatedXliffStream.Length != 0)
			{
				flag2 |= Commands.ImportItemAndAssociatedTerms(base.Item, translatedXliffStream, TranslatorName);
			}
			else if (translatedBinaryStream.Length != 0)
			{
				flag2 |= SetBinaryItemTranslationState();
			}
			if (flag2)
			{
				((SPItem)base.Item.ListItem).Update();
				flag2 = false;
				if (base.Records != null)
				{
					base.Records.Add(new ListItemRecord(base.Item.ListItem, RecordOperation.Import, ListItemRecordResult.VariantItemImported));
				}
			}
			if (flag)
			{
				string text = TranslationResources.GetString("TranslationImportUpdateCheckin");
				if (base.Item.TranslatableList.List.EnableMinorVersions)
				{
					base.Item.ListItem.File.CheckIn(text, (SPCheckinType)0);
				}
				else
				{
					base.Item.ListItem.File.CheckIn(text, (SPCheckinType)1);
				}
				flag = false;
			}
			if (base.Records != null)
			{
				base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Import, BatchRecordResult.BatchEnd));
				base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Import, WorkItemRecordResult.WorkItemCompleted, translatedXliffStream.Length, ((SPPersistedObject)Proxy).Name, string.Empty, TranslationType.Machine));
			}
			UpdateState(base.List.TranslatableSite.Site, base.List.TranslatableWeb.Web, base.List.TranslatableWeb.Web.CurrentUser, utcNow);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639389u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationSyncProcessor.Import: Failed to import item. (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, ex);
			throw;
		}
		finally
		{
			if (flag)
			{
				base.Item.ListItem.File.UndoCheckOut();
			}
		}
	}

	private void RefetchReadOnlyItem(bool reuseListItem)
	{
		if (reuseListItem)
		{
			base.Item = TranslatableVariantItem.GetTranslatableVariantItem(base.Item.ListItem, base.Item.TranslatableList, base.Records, readOnlyMode: true);
			return;
		}
		Guid uniqueId = base.Item.ListItem.UniqueId;
		SPList parentList = base.Item.ListItem.ParentList;
		SPListItem itemByUniqueId = parentList.GetItemByUniqueId(uniqueId);
		base.Item = TranslatableVariantItem.GetTranslatableVariantItem(itemByUniqueId, base.Item.TranslatableList, base.Records, readOnlyMode: true);
	}

	private bool SetBinaryItemTranslationState()
	{
		bool result = false;
		if (base.Item.TranslatorName != TranslatorName)
		{
			base.Item.TranslatorName = TranslatorName;
			result = true;
		}
		if (base.Item.TranslationLanguage != base.Item.TranslatableWeb.MachineTranslationLanguage.Name)
		{
			base.Item.TranslationLanguage = base.Item.TranslatableWeb.MachineTranslationLanguage.Name;
			result = true;
		}
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_completed;", (string)null, checked((uint)base.Item.TranslatableWeb.Web.Locale.LCID));
		if (base.Item.TranslationStatus != localizedString)
		{
			base.Item.TranslationStatus = localizedString;
			result = true;
		}
		string name = Enum.GetName(typeof(TranslationType), TranslationType.Machine);
		if (base.Item.TranslatorType != name)
		{
			base.Item.TranslatorType = name;
			result = true;
		}
		int uIVersion = base.Item.UIVersion;
		string text = Convert.ToString(uIVersion, CultureInfo.InvariantCulture);
		if (base.Item.TranslationSourceVersion != text)
		{
			base.Item.TranslationSourceVersion = text;
			result = true;
		}
		return result;
	}
}
