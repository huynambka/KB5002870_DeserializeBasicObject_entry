using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Translation;

internal class ExportSyncProcessor : SingleItemSyncProcessor
{
	internal ExportSyncProcessor(TranslatableVariantItem item, RecordCollection records, Guid packageGroupId)
		: base(item, records, packageGroupId)
	{
		if (base.Item.ReadOnlyMode)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslationImportExportReadonlyModeDisabled"), "item");
		}
		base.Operation = RecordOperation.Export;
	}

	protected override SyncProcessor ProcessCore()
	{
		DateTime utcNow = DateTime.UtcNow;
		UpdateLROWrapperStatusText("ExportSyncProcessorDialogMessage");
		if (base.WrapperRequestedCancel)
		{
			RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
			redirectSyncProcessor.PrepareForDialogClosure();
			return redirectSyncProcessor;
		}
		ULS.SendTraceTag(1638913u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ExportSyncProcessor.Process: Exporting item. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
		Stream stream = null;
		bool flag = false;
		try
		{
			stream = new MemoryStream();
			Commands.ExportItemAndAssociatedTerms(base.Item, TranslationType.Vendor, stream, base.PackageGroupId);
			if (stream.Length == 0)
			{
				ULS.SendTraceTag(1638914u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportSyncProcessor.Process: No translatable content found for item. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorExportSyncProcessorEmptyPackage"));
			}
			long maximumFileSizeInBytes = TranslationWorkItemProcessor.GetMaximumFileSizeInBytes(base.Item.TranslatableSite.Site.WebApplication);
			if (stream.Length > maximumFileSizeInBytes)
			{
				ULS.SendTraceTag(1638915u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportSyncProcessor.Process: Failed to export item, file too large. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
				throw new InvalidOperationException(TranslationResources.GetString("ErrorExportProcessorResultFileIsTooBig"));
			}
			stream.Seek(0L, SeekOrigin.Begin);
			RedirectSyncProcessor redirectSyncProcessor2 = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
			redirectSyncProcessor2.PrepareForFileDownload(stream, base.Item.ListItem.Name, base.PackageGroupId, utcNow);
			flag = true;
			return redirectSyncProcessor2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1638916u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ExportSyncProcessor.Process: Failed to export item. (Title: {0}, Url: {1}, Id: {2}, Exception {3})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, ex);
			throw;
		}
		finally
		{
			if (!flag)
			{
				stream.Close();
				stream = null;
			}
		}
	}
}
