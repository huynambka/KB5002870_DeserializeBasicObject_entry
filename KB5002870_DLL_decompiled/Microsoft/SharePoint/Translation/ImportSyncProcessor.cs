using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class ImportSyncProcessor : SingleItemSyncProcessor
{
	internal XliffFile XliffFile { get; private set; }

	internal TranslationPackage TranslationPackage { get; private set; }

	internal ImportSyncProcessor(TranslatableVariantItem item, TranslationPackage package, XliffFile file, string translatorName, Guid redirectTermSetId, Guid redirectTermId, RecordCollection records, Guid packageGroupId)
		: base(item, redirectTermSetId, redirectTermId, records, packageGroupId)
	{
		if (base.Item.ReadOnlyMode)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslationImportExportReadonlyModeDisabled"), "item");
		}
		CommonUtilities.ConfirmNotNull((object)package, "package");
		CommonUtilities.ConfirmNotNull((object)file, "xlifffile");
		CommonUtilities.ConfirmNotNull((object)translatorName, "translatorName");
		TranslationPackage = package;
		XliffFile = file;
		base.Translator = translatorName;
		base.Operation = RecordOperation.Import;
	}

	protected override SyncProcessor ProcessCore()
	{
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		ElevatedSiteProcessor val = null;
		UpdateLROWrapperStatusText("ImportSyncProcessorDialogMessage");
		DateTime utcNow = DateTime.UtcNow;
		if (base.WrapperRequestedCancel)
		{
			RedirectSyncProcessor redirectSyncProcessor = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
			redirectSyncProcessor.PrepareForDialogClosure();
			return redirectSyncProcessor;
		}
		ULS.SendTraceTag(1638996u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportSyncProcessor.Process: Importing item. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
		try
		{
			Commands.ImportItemAndAssociatedTerms(base.Item, TranslationPackage, base.Translator);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1638997u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportSyncProcessor.Process: Failed to import item. (Title: {0}, Url: {1}, Id: {2}, Exception {3})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, ex);
			throw;
		}
		if (XliffFile.HeaderElement.TranslationPackageGroupId != Guid.Empty)
		{
			ULS.SendTraceTag(1638998u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "ImportSyncProcessor.Process: Successfully imported item.  Deleting export collateral. (Title: {0}, Url: {1}, Id: {2})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID);
			SPSite site = base.Item.TranslatableSite.Site;
			if (val == null)
			{
				val = (ElevatedSiteProcessor)delegate(SPSite elevSite)
				{
					try
					{
						TranslatableSite translatableSite = TranslatableSite.GetTranslatableSite(elevSite);
						ImportProcessor.DeleteExportPackages(translatableSite, XliffFile.HeaderElement.TranslationPackageGroupId);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1638999u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ImportSyncProcessor.Process: Failed to clean up export package for item. (Title: {0}, Url: {1}, Id: {2}, Exception {3})", base.Item.ListItem.Title, base.Item.ServerRelativeUrl, ((SPItem)base.Item.ListItem).ID, ex2);
						if (CommonUtilities.IsFatalException(ex2))
						{
							throw;
						}
					}
				};
			}
			CommonUtilities.RunWithElevatedSite(site, true, val);
		}
		if (base.Records != null)
		{
			MetricsVisitor metricsVisitor = new MetricsVisitor();
			base.Records.Accept(metricsVisitor, RecordVisitOrder.Chronological, latestSuccessesOnly: false, excludePreviouslyVisited: false);
			ReadOnlyCollection<string> itemsWithResult = metricsVisitor.GetItemsWithResult(ListItemRecordResult.ItemAllContentUnchanged);
			if (itemsWithResult != null && itemsWithResult.Count > 0 && metricsVisitor.TermSetItemSuccesses == 0)
			{
				throw new InvalidOperationException(TranslationResources.GetFormattedString("TranslationImportItemAllContentUnchanged", base.Item.ListItem.Url));
			}
			base.Records.Add(new BatchRecord(base.PackageGroupId, RecordOperation.Import, BatchRecordResult.BatchEnd));
			base.Records.Add(new WorkItemRecord(base.PackageGroupId, RecordOperation.Import, WorkItemRecordResult.WorkItemCompleted, TranslationPackage.Length, base.Translator));
		}
		RedirectSyncProcessor redirectSyncProcessor2 = new RedirectSyncProcessor(base.Item.TranslatableList, base.Records, base.PackageGroupId);
		if (base.RedirectTermSetId != Guid.Empty && base.RedirectTermId != Guid.Empty)
		{
			redirectSyncProcessor2.PrepareForTermRedirect(base.RedirectTermSetId, base.RedirectTermId);
		}
		else
		{
			redirectSyncProcessor2.PrepareForDialogClosureAndRefreshment();
		}
		UpdateState(base.List.TranslatableSite.Site, base.List.TranslatableWeb.Web, base.List.TranslatableWeb.Web.CurrentUser, utcNow, excludePreviouslyVisited: false);
		return redirectSyncProcessor2;
	}
}
