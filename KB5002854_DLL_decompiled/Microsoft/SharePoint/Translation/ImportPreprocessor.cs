using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class ImportPreprocessor : JobPreprocessor
{
	internal new class State : JobPreprocessor.State
	{
		private int? CurrentPageId { get; set; }

		private string TranslatorName { get; set; }

		private List<byte[]> Packages { get; set; }

		internal State(ImportPreprocessor preprocessor)
			: base(preprocessor)
		{
			CurrentPageId = preprocessor.CurrentPageId;
			TranslatorName = preprocessor.TranslatorName;
			Packages = null;
			if (preprocessor.Packages == null)
			{
				return;
			}
			Packages = new List<byte[]>(preprocessor.Packages.Count);
			foreach (Stream package in preprocessor.Packages)
			{
				byte[] array = new byte[package.Length];
				package.Read(array, 0, array.Length);
				Packages.Add(array);
			}
		}

		internal void WriteTo(ImportPreprocessor preprocessor)
		{
			preprocessor.CurrentPageId = CurrentPageId;
			preprocessor.TranslatorName = TranslatorName;
			preprocessor.CloseInputStreams();
			if (Packages == null)
			{
				return;
			}
			preprocessor.Packages = new List<Stream>(Packages.Count);
			foreach (byte[] package in Packages)
			{
				Stream stream = new MemoryStream(package);
				try
				{
					preprocessor.Packages.Add(stream);
					stream = null;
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
		}
	}

	private int? CurrentPageId { get; set; }

	private string TranslatorName { get; set; }

	private List<Stream> Packages { get; set; }

	internal ImportPreprocessor(SPList list, string translatorName, List<Stream> packages, int? currentPageId, Guid redirectTermSetId, Guid redirectTermId, RecordCollection records)
		: base(list, redirectTermSetId, redirectTermId, records)
	{
		CommonUtilities.ConfirmNotNull((object)translatorName, "translatorName");
		CommonUtilities.ConfirmNotNull((object)packages, "packages");
		CurrentPageId = currentPageId;
		TranslatorName = translatorName;
		Packages = packages;
	}

	internal ImportPreprocessor(ImportPreprocessorMemento memento)
		: base(memento)
	{
		memento.State.WriteTo(this);
	}

	internal override PreprocessorMemento GetMemento()
	{
		State state = new State(this);
		return new ImportPreprocessorMemento(state);
	}

	protected override SyncProcessor InternalProcess()
	{
		try
		{
			if (Packages.Count == 0)
			{
				ULS.SendTraceTag(1638917u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.Process: No packages to import");
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslationImportExportNoItemsToProcess"));
			}
			if (!base.TranslatableList.VendorTranslationEnabled)
			{
				ULS.SendTraceTag(1638918u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.Process: Import of human translation is not allowed");
				throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
			}
			CheckUserSingleImportPermissions();
			bool flag = true;
			XliffFile xliffFile = null;
			TranslatableVariantItem item = null;
			TranslationPackage package = null;
			if (Packages.Count == 1)
			{
				Stream stream = Packages[0];
				package = CreatePackageFromStream(stream);
				if ((xliffFile = ReadSingleListItemFilePackage(package)) == null)
				{
					flag = false;
				}
				if (ShouldFallbackToIndexStateList())
				{
					flag = false;
					base.FallToAsyncReason = SyncFailureType.NeedToIndexStateFields;
				}
				if (flag && (item = GetSyncProcessableItem(xliffFile)) == null)
				{
					flag = false;
				}
				stream.Seek(0L, SeekOrigin.Begin);
			}
			else
			{
				flag = false;
				base.FallToAsyncReason = SyncFailureType.MultipleItemToProcess;
				CheckUserMultipleImportPermissions();
			}
			if (flag)
			{
				CloseInputStreams();
				base.PackageGroupId = xliffFile.HeaderElement.TranslationPackageGroupId;
				if (base.Records != null)
				{
					base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Import, WorkItemRecordResult.WorkItemStarted, 0L, TranslatorName));
					base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Import, BatchRecordResult.BatchBegin));
				}
				return new ImportSyncProcessor(item, package, xliffFile, TranslatorName, base.RedirectTermSetId, base.RedirectTermId, base.Records, base.PackageGroupId);
			}
			RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.TranslatableList, base.Records, base.PackageGroupId);
			redirectSyncProcessor.PrepareForImport(Packages, TranslatorName, base.FallToAsyncReason);
			return redirectSyncProcessor;
		}
		catch
		{
			CloseInputStreams();
			throw;
		}
	}

	private static TranslationPackage CreatePackageFromStream(Stream packageStream)
	{
		CommonUtilities.ConfirmNotNull((object)packageStream, "packageStream");
		try
		{
			TranslationPackage translationPackage = TranslationPackage.ReadFrom(packageStream);
			translationPackage.EnsureNoDiscardedFiles();
			translationPackage.EnsureSingleWebAndList();
			return translationPackage;
		}
		catch (XmlSchemaException ex)
		{
			ULS.SendTraceTag(1638919u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.Process: Translation package does not comply with XLIFF 1.2 strict schema.  (Exception: {0})", ex);
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableVariantItemInvalidImportPackage"), ex);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(1638920u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.Process: Translation package has elements that cannot be imported.  (Exception: {0})", ex2);
			throw;
		}
	}

	private XliffFile ReadSingleListItemFilePackage(TranslationPackage package)
	{
		if (package.AllFiles.Count == 0)
		{
			ULS.SendTraceTag(1638921u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.ReadSingleFilePackage: No files found in package.");
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemInvalidImportPackage"));
		}
		XliffFile result = null;
		if (package.TermSetItemFiles.Count > 100 || package.ListItemFiles.Count != 1)
		{
			base.FallToAsyncReason = SyncFailureType.MultipleItemToProcess;
			if (package.ListItemFiles.Count > 1)
			{
				CheckUserMultipleImportPermissions();
			}
		}
		else
		{
			result = package.ListItemFiles[0];
		}
		return result;
	}

	private TranslatableVariantItem GetSyncProcessableItem(XliffFile fileInPackage)
	{
		if (fileInPackage.HeaderElement.HeaderType != XliffHeaderType.ListItem || fileInPackage.ListItemHeader.WebId != base.Web.ID || fileInPackage.ListItemHeader.ListId != base.List.ID)
		{
			base.FallToAsyncReason = SyncFailureType.XliffUnfocusedItem;
			ULS.SendTraceTag(1638922u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Monitorable, "ImportPreprocessor.Process: Item does not correspond to the list");
			return null;
		}
		if (!base.TranslatableList.HasTranslationFields)
		{
			ULS.SendTraceTag(1638923u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.Process: No translatable fields in list. Fall into async.");
			base.FallToAsyncReason = SyncFailureType.NoTranslationFields;
			return null;
		}
		if (CurrentPageId.HasValue)
		{
			SPListItem listItemById = GetListItemById(CurrentPageId.Value);
			if (listItemById.UniqueId != fileInPackage.Original)
			{
				base.FallToAsyncReason = SyncFailureType.XliffUnfocusedItem;
				ULS.SendTraceTag(1638924u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportPreprocessor.Process: Importing item does not correspond to the current page");
				return null;
			}
			return GetTranslatableItem(listItemById);
		}
		SPListItem listItemByUniqueId = GetListItemByUniqueId(fileInPackage.Original);
		return GetTranslatableItem(listItemByUniqueId);
	}

	private void CloseInputStreams()
	{
		if (Packages == null)
		{
			return;
		}
		foreach (Stream package in Packages)
		{
			package?.Close();
		}
		Packages.Clear();
		Packages = null;
	}

	public override void Dispose()
	{
		CloseInputStreams();
		base.Dispose();
	}
}
