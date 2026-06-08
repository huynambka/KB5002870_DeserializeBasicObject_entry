using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Translation;

internal static class Commands
{
	internal static void ExportTermSet(TermSet taxonomyTermSet, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, bool changesOnly, bool forceLocalCustomProperties, Stream stream)
	{
		CommonUtilities.ConfirmNotNull((object)taxonomyTermSet, "taxonomyTermSet");
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		TranslationPackage translationPackage = TranslationPackage.Create();
		ExportTermSet(taxonomyTermSet, translatorType, sourceLanguage, targetLanguage, changesOnly, forceLocalCustomProperties, translationPackage);
		if (translationPackage.AllFiles.Count > 0)
		{
			translationPackage.WriteTo(stream);
		}
	}

	internal static void ExportTermSet(TermSet taxonomyTermSet, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, bool changesOnly, bool forceLocalCustomProperties, TranslationPackage package)
	{
		CommonUtilities.ConfirmNotNull((object)taxonomyTermSet, "taxonomyTermSet");
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNull((object)package, "package");
		ExecuteTranslatableTermSetAction(taxonomyTermSet, delegate(TranslatableTermSet termSet)
		{
			ExportTermSetCore(termSet, translatorType, sourceLanguage, targetLanguage, changesOnly, forceLocalCustomProperties, package);
		});
	}

	private static RecordCollection ExecuteTranslatableTermSetAction(TermSet taxonomyTermSet, Action<TranslatableTermSet> action, AutoCommitTermStore termStore = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		RecordCollection recordCollection = new RecordCollection();
		NavigationTermSetAttachedWeb val = null;
		NavigationTermSet asResolvedByView = NavigationTermSet.GetAsResolvedByView(taxonomyTermSet, NavigationTermSetView.Empty);
		bool flag = false;
		val = asResolvedByView.GetAttachedWeb();
		if (val != null && val.SiteId != Guid.Empty && val.WebId != Guid.Empty)
		{
			SPSite val2 = new SPSite(val.SiteId);
			try
			{
				SPWeb val3 = val2.OpenWeb(val.WebId);
				try
				{
					if (PublishingWeb.IsPublishingWeb(val3))
					{
						flag = true;
						PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val3);
						TranslatableTermSet translatableTermSet = TranslatableTermSet.GetTranslatableTermSet(taxonomyTermSet, termStore, publishingWeb, recordCollection);
						action(translatableTermSet);
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		if (!flag)
		{
			TranslatableTermSet translatableTermSet2 = TranslatableTermSet.GetTranslatableTermSet(taxonomyTermSet, termStore, null, recordCollection);
			action(translatableTermSet2);
		}
		return recordCollection;
	}

	private static void ExportTermSetCore(TranslatableTermSet termSet, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, bool changesOnly, bool forceLocalCustomProperties, TranslationPackage package)
	{
		XliffFile xliffFile = ((!changesOnly) ? termSet.Export(translatorType, sourceLanguage, targetLanguage) : null);
		if (xliffFile != null)
		{
			package.AddFile(xliffFile);
		}
		TaxonomySubcomponents taxonomySubcomponents = ((termSet.SourceNavigationTermSet != null) ? TaxonomySubcomponents.FullTerm : TaxonomySubcomponents.StandardTermStoreManagerExport);
		if (forceLocalCustomProperties)
		{
			taxonomySubcomponents |= TaxonomySubcomponents.LocalCustomProperties;
		}
		foreach (Term allTerm in termSet.TaxonomyTermSet.GetAllTerms())
		{
			TranslatableTerm translatableTerm = TranslatableTerm.GetTranslatableTerm(allTerm, termSet);
			xliffFile = translatableTerm.Export(translatorType, sourceLanguage, targetLanguage, taxonomySubcomponents, changesOnly);
			if (xliffFile != null)
			{
				package.AddFile(xliffFile);
			}
		}
	}

	internal static RecordCollection ImportTermSet(TermSet taxonomyTermSet, Stream stream)
	{
		CommonUtilities.ConfirmNotNull((object)taxonomyTermSet, "taxonomyTermSet");
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		TranslationPackage package = TranslationPackage.ReadFrom(stream);
		return ImportTermSet(taxonomyTermSet, package);
	}

	internal static RecordCollection ImportTermSet(TermSet taxonomyTermSet, TranslationPackage package)
	{
		CommonUtilities.ConfirmNotNull((object)taxonomyTermSet, "taxonomyTermSet");
		CommonUtilities.ConfirmNotNull((object)package, "package");
		AutoCommitTermStore termStore = new AutoCommitTermStore(taxonomyTermSet.TermStore);
		return ExecuteTranslatableTermSetAction(taxonomyTermSet, delegate(TranslatableTermSet termSet)
		{
			ImportTermSetCore(termSet, package);
		}, termStore);
	}

	private static void ImportTermSetCore(TranslatableTermSet termSet, TranslationPackage package)
	{
		foreach (XliffFile termSetItemFile in package.TermSetItemFiles)
		{
			if (termSetItemFile.TermSetItemHeader.TermStoreId != termSet.TaxonomyTermSet.TermStore.Id || termSetItemFile.TermSetItemHeader.TermSetId != termSet.TaxonomyTermSet.Id)
			{
				ULS.SendTraceTag(1638790u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Commands.ImportTermSetCore: Skipped item because it does not correspond to the current term set.  (Original: {0})", termSetItemFile.Original);
				continue;
			}
			if (termSetItemFile.Original == termSet.TaxonomyTermSet.Id)
			{
				termSet.Import(termSetItemFile);
				continue;
			}
			TranslatableTerm term = termSet.GetTerm(termSetItemFile.Original, termSet.Records);
			if (term == null)
			{
				ULS.SendTraceTag(1638791u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Commands.ImportTermSetCore: Skipped term because it could not be found in the current term set.  (Original: {0})", termSetItemFile.Original);
			}
			else
			{
				TaxonomySubcomponents requestedSubcomponents = ((termSet.SourceNavigationTermSet != null) ? TaxonomySubcomponents.FullTerm : TaxonomySubcomponents.FullTerm);
				term.Import(termSetItemFile, requestedSubcomponents);
			}
		}
		termSet.AutoCommitTermStore.CommitAll();
	}

	internal static void MachineTranslateTermSet(TermSet taxonomyTermSet, CultureInfo sourceLanguage, CultureInfo targetLanguage, bool changesOnly, bool forceLocalCustomProperties)
	{
		CommonUtilities.ConfirmNotNull((object)taxonomyTermSet, "taxonomyTermSet");
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		TranslationPackage translationPackage = TranslationPackage.Create();
		ExportTermSet(taxonomyTermSet, TranslationType.Machine, sourceLanguage, targetLanguage, changesOnly, forceLocalCustomProperties, translationPackage);
		long chunkSizeInBytes = TranslationJob.GetMaximumFileSize(SPServiceContext.Current, "xlf");
		int position = 0;
		List<TranslationPackage> list = new List<TranslationPackage>();
		while (position < translationPackage.AllFiles.Count)
		{
			TranslationPackage translationPackage2 = MachineTranslateChunk(targetLanguage, translationPackage, chunkSizeInBytes, ref position);
			if (translationPackage2 != null)
			{
				list.Add(translationPackage2);
			}
		}
		foreach (TranslationPackage item in list)
		{
			ImportTermSet(taxonomyTermSet, item);
		}
	}

	private static TranslationPackage MachineTranslateChunk(CultureInfo targetLanguage, TranslationPackage package, long chunkSizeInBytes, ref int position)
	{
		if (position < 0 || position >= package.AllFiles.Count)
		{
			return null;
		}
		TranslationPackage translationPackage = TranslationPackage.Create();
		long num = translationPackage.Length;
		checked
		{
			int i;
			for (i = position; i < package.AllFiles.Count; i++)
			{
				XliffFile xliffFile = package.AllFiles[i];
				num += xliffFile.Length;
				if (num > chunkSizeInBytes)
				{
					if (translationPackage.AllFiles.Count != 0)
					{
						break;
					}
					ULS.SendTraceTag(1638792u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "Commands.MachineTranslateTermSetChunk: Item is too large to be machine translated.  Discarding.  (Original: {0})", xliffFile.Original);
					num -= xliffFile.Length;
				}
				else
				{
					translationPackage.AddFile(xliffFile);
				}
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				translationPackage.WriteTo(memoryStream);
				using MemoryStream memoryStream2 = new MemoryStream();
				memoryStream.Seek(0L, SeekOrigin.Begin);
				SyncTranslator syncTranslator = new SyncTranslator(SPServiceContext.Current, targetLanguage);
				TranslationItemInfo translationItemInfo = syncTranslator.Translate(memoryStream, memoryStream2, "xlf");
				if (!translationItemInfo.Succeeded)
				{
					throw new OperationCanceledException(translationItemInfo.ErrorMessage);
				}
				memoryStream2.Seek(0L, SeekOrigin.Begin);
				translationPackage = TranslationPackage.ReadFrom(memoryStream2);
			}
			position = i;
			return translationPackage;
		}
	}

	internal static bool ExportItemAndAssociatedTerms(TranslatableVariantItem item, TranslationType translatorType, Stream stream, Guid? packageGroupId = null)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		TranslationPackage translationPackage = TranslationPackage.Create();
		CultureInfo siteSourceCulture = item.TranslatableWeb.SiteSourceCulture;
		CultureInfo targetLanguage = ((translatorType == TranslationType.Machine) ? item.TranslatableWeb.MachineTranslationLanguage : item.TranslatableWeb.VendorTranslationLanguage);
		bool updateRequired = false;
		XliffFile file = item.Export(translatorType, siteSourceCulture, targetLanguage, out updateRequired);
		StampAndAddFileToPackage(file, translationPackage, packageGroupId);
		IList<TranslatableTerm> associatedTranslatableTerms = item.GetAssociatedTranslatableTerms();
		if (associatedTranslatableTerms != null)
		{
			targetLanguage = item.TranslatableWeb.Locale;
			foreach (TranslatableTerm item2 in associatedTranslatableTerms)
			{
				file = item2.Export(translatorType, siteSourceCulture, targetLanguage, TaxonomySubcomponents.LocalCustomProperties, changesOnly: true);
				StampAndAddFileToPackage(file, translationPackage, packageGroupId);
			}
		}
		if (translationPackage.AllFiles.Count > 0)
		{
			translationPackage.WriteTo(stream);
		}
		return updateRequired;
	}

	private static void StampAndAddFileToPackage(XliffFile file, TranslationPackage package, Guid? packageGroupId)
	{
		if (file != null && package != null)
		{
			if (packageGroupId.HasValue)
			{
				file.HeaderElement.TranslationPackageGroupId = packageGroupId.Value;
			}
			package.AddFile(file);
		}
	}

	internal static bool ImportItemAndAssociatedTerms(TranslatableVariantItem item, Stream stream, string translatorName)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		TranslationPackage package = TranslationPackage.ReadFrom(stream);
		return ImportItemAndAssociatedTerms(item, package, translatorName);
	}

	internal static bool ImportItemAndAssociatedTerms(TranslatableVariantItem item, TranslationPackage package, string translatorName)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)package, "package");
		bool updateRequired = false;
		foreach (XliffFile listItemFile in package.ListItemFiles)
		{
			if (listItemFile.ListItemHeader.WebId != item.TranslatableWeb.Web.ID || listItemFile.ListItemHeader.ListId != item.TranslatableList.List.ID || listItemFile.Original != item.ListItem.UniqueId)
			{
				ULS.SendTraceTag(1638793u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Commands.ImportItemAndAssociatedTerms: Skipped item because it does not correspond to the current item.  (Original: {0})", listItemFile.Original);
			}
			else
			{
				item.Import(listItemFile, translatorName, out updateRequired);
			}
		}
		foreach (XliffFile termSetItemFile in package.TermSetItemFiles)
		{
			TranslatableTermSet translatableTermSet = null;
			foreach (TranslatableTermSet translatableTermSet2 in item.TranslatableWeb.TranslatableTermSets)
			{
				if (translatableTermSet2.TaxonomyTermSet.Id == termSetItemFile.TermSetItemHeader.TermSetId && translatableTermSet2.TaxonomyTermSet.TermStore.Id == termSetItemFile.TermSetItemHeader.TermStoreId)
				{
					translatableTermSet = translatableTermSet2;
				}
			}
			if (translatableTermSet == null)
			{
				ULS.SendTraceTag(1638794u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Commands.ImportItemAndAssociatedTerms: Skipped term set item because it does not correspond to a term set associated with the current item.  (Original: {0})", termSetItemFile.Original);
				continue;
			}
			TranslatableTerm term = translatableTermSet.GetTerm(termSetItemFile.Original, item.Records);
			if (term == null)
			{
				ULS.SendTraceTag(1638795u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "Commands.ImportItemAndAssociatedTerms: Skipped term because it could not be found in the term set.  (Original: {0})", termSetItemFile.Original);
			}
			else
			{
				term.Import(termSetItemFile, TaxonomySubcomponents.LocalCustomProperties);
			}
		}
		foreach (TranslatableTermSet translatableTermSet3 in item.TranslatableWeb.TranslatableTermSets)
		{
			translatableTermSet3.AutoCommitTermStore.CommitAll();
		}
		return updateRequired;
	}

	internal static TaxonomySession CreateTaxonomySessionForTranslation(SPWeb contextWeb)
	{
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(contextWeb);
		TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession);
		TaxonomyNavigation.BeginReaderElevationForTermStores(taxonomySession);
		return taxonomySession;
	}
}
