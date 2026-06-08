using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableVariantItem : TranslatableListItem
{
	private const string AspxExtension = ".aspx";

	private ReadOnlyCollection<Guid> translatableFieldIds;

	private string fileExtension;

	private List<string> translationErrorStrings = new List<string> { "li", "nav", "video", "track", "audio", "source" };

	private static ReadOnlyCollection<string> additionalTranslationErrorStrings = SPFarm.Local.GetGenericAllowedListValues(SPFarm.ExcludedMachineTranslationTagsListName);

	private Dictionary<string, string> replacedTranslationErrorStringsDict = new Dictionary<string, string>();

	internal ReadOnlyCollection<Guid> TranslatableFieldIds
	{
		get
		{
			if (translatableFieldIds == null)
			{
				List<Guid> list = new List<Guid>();
				TranslatableColumnsStorage translatableColumnsStorage = TranslatableColumnsStorage.Create(base.TranslatableSite);
				List<SPField> listFields = translatableColumnsStorage.GetListFields(base.TranslatableList);
				foreach (SPField item in listFields)
				{
					list.Add(item.Id);
				}
				translatableFieldIds = new ReadOnlyCollection<Guid>(list);
			}
			return translatableFieldIds;
		}
	}

	internal string Extension
	{
		get
		{
			if (fileExtension == null)
			{
				int num = base.ListItem.Name.LastIndexOf('.');
				if (num != -1)
				{
					fileExtension = base.ListItem.Name.Substring(num);
				}
				else
				{
					fileExtension = string.Empty;
				}
			}
			return fileExtension;
		}
	}

	internal bool ShouldBinaryContentBeExported
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId contentTypeId = base.ListItem.ContentTypeId;
			if (base.ListItem.File != null && base.ListItem.File.Length != 0 && Extension != ".aspx")
			{
				if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.BasicPage) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.WebPartPage) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.WikiDocument) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.BlogPost) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.BlogComment) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Announcement) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.ArticlePage) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.EnterpriseWikiPage) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.HtmlPageLayout) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.RedirectPage) && !((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.WelcomePage))
				{
					return !((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeId.ErrorPage);
				}
				return false;
			}
			return false;
		}
	}

	internal bool IsBinaryMachineTranslationSupported => base.TranslatableSite.SupportedMachineTranslationFileExtensions.Contains(Extension);

	private TranslatableVariantItem(SPListItem item, TranslatableList translatableList, RecordCollection records, bool readOnlyMode)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		CommonUtilities.ConfirmNotNull((object)translatableList, "translatableList");
		base.ListItem = item;
		base.TranslatableList = translatableList;
		base.Records = records;
		base.ReadOnlyMode = readOnlyMode;
		records?.Add(new ListItemRecord(item, RecordOperation.Instantiate, ListItemRecordResult.VariantItemInstantiated));
	}

	internal static bool IsTranslatableVariantItem(SPListItem item, TranslatableList translatableList = null, RecordCollection records = null, bool readOnlyMode = false)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		if (translatableList != null && translatableList.List != item.ParentList)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListItemListNotParent"), "translatableList");
		}
		try
		{
			EnsureTranslationPreconditions(item, ref translatableList, records, readOnlyMode);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static TranslatableVariantItem GetTranslatableVariantItem(SPListItem item, TranslatableList translatableList = null, RecordCollection records = null, bool readOnlyMode = false)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		if (translatableList != null && translatableList.List != item.ParentList)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemListNotParent"), "translatableList");
		}
		try
		{
			EnsureTranslationPreconditions(item, ref translatableList, records, readOnlyMode);
			return new TranslatableVariantItem(item, translatableList, records, readOnlyMode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639245u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetTranslatableVariantItem: Failed to create TranslatableVariantListItem.  (Title: {0}, Url: {1}, Id: {2}, List: {3}, Web: {4}, Site: {5}, Exception: {6})", item.Title, item.Url, ((SPItem)item).ID, item.ParentList.ID, item.ParentList.ParentWeb.ID, item.ParentList.ParentWeb.Site.ID, ex);
			throw;
		}
	}

	internal override XliffFile Export(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, out bool updateRequired, SPFile targetFile = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslatableVariantItem.Export", 3000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			return ExportCore(translatorType, sourceLanguage, targetLanguage, targetFile, out updateRequired);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private XliffFile ExportCore(TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage, SPFile targetFile, out bool updateRequired)
	{
		//IL_039d: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)translatorType, "translationType");
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(sourceLanguage.Name, "sourceLanguage.Name");
		CommonUtilities.ConfirmNotNullOrEmptyString(targetLanguage.Name, "targetLanguage.Name");
		EnsureValidForExport(translatorType);
		ULS.SendTraceTag(1639246u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.Export: Exporting item.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		XliffFile xliffFile = null;
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_completed;", (string)null, checked((uint)base.TranslatableWeb.Web.Locale.LCID));
		bool flag = base.TranslationStatus == localizedString;
		SPListItemVersion val = null;
		SPListItemVersion targetVersion = null;
		SPFileVersion mostRecentUntranslatedFile = null;
		SPFileVersion mostRecentTranslatedFile = null;
		if (flag)
		{
			val = FindMostRecentUntranslatedVersion(out mostRecentUntranslatedFile);
			TranslationType translationType = ((translatorType == TranslationType.Machine) ? TranslationType.Vendor : TranslationType.Machine);
			if (base.TranslationLanguage != targetLanguage.Name && !LanguageMatchesPresetLanguage(translationType, base.TranslationLanguage))
			{
				targetVersion = FindMostRecentTranslatedVersion(translatorType, targetLanguage, out mostRecentTranslatedFile);
			}
		}
		else
		{
			targetVersion = FindMostRecentTranslatedVersion(translatorType, targetLanguage, out mostRecentTranslatedFile);
		}
		if (flag)
		{
			if (val != null)
			{
				ULS.SendTraceTag(1639247u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.Export: Current version is already translated.  Using most recent untranslated version ({0}) as source.  (Title: {1}, Url: {2}, Id: {3})", val.VersionId, base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
			}
			else
			{
				ULS.SendTraceTag(1639248u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.Export: Failed to positively identify an untranslated version.  Exporting current version.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
			}
		}
		List<XliffTransUnit> list = new List<XliffTransUnit>();
		foreach (Guid translatableFieldId in TranslatableFieldIds)
		{
			if (((SPItem)base.ListItem).Fields.Contains(translatableFieldId))
			{
				XliffTransUnit xliffTransUnit = ExportField(translatorType, targetLanguage, translatableFieldId, val, targetVersion);
				if (xliffTransUnit != null)
				{
					list.Add(xliffTransUnit);
				}
			}
		}
		List<XliffBinUnit> list2 = new List<XliffBinUnit>();
		XliffBinUnit xliffBinUnit = ExportBinary(translatorType, targetLanguage, targetFile, mostRecentUntranslatedFile, mostRecentTranslatedFile);
		if (xliffBinUnit != null)
		{
			list2.Add(xliffBinUnit);
		}
		updateRequired = false;
		if (list.Count == 0 && list2.Count == 0)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Export, ListItemRecordResult.ItemHasNoTranslatableContent));
			}
			ULS.SendTraceTag(1639249u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.Export: Item has no content to export.  Skipping.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		}
		else
		{
			int sourceVersion = ((val != null) ? val.VersionId : base.UIVersion);
			XliffHeader headerElement = new XliffListItemHeader(translatorType, Guid.Empty, base.TranslatableWeb.Web.ID, base.TranslatableList.List.ID, base.ListItem.Url, sourceVersion);
			XliffBody bodyElement = new XliffBody(list, list2);
			xliffFile = new XliffFile(base.ListItem.UniqueId, sourceLanguage, targetLanguage, headerElement, bodyElement);
			if (!flag)
			{
				updateRequired = SetTranslationStateForExport(translatorType, targetLanguage, val);
			}
			if (updateRequired && !base.ReadOnlyMode)
			{
				try
				{
					string comment = TranslationResources.GetString("TranslationExportUpdateCheckin");
					Update(comment);
					updateRequired = false;
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (base.Records != null)
					{
						base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Export, ListItemRecordResult.ItemUpdateFailed, (Exception)(object)ex2));
					}
					ULS.SendTraceTag(1639250u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.Export: Export for item aborted due to update failure.  (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID, ex2);
					throw;
				}
			}
		}
		if (xliffFile != null)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Export, ListItemRecordResult.VariantItemExported));
			}
			ULS.SendTraceTag(1639251u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableVariantItem.Export: Successfully exported item.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		}
		return xliffFile;
	}

	internal override void Import(XliffFile file, string translatorName, out bool updateRequired)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("TranslatableVariantItem.Import", 3000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter()
		});
		try
		{
			updateRequired = ImportCore(file, translatorName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool ImportCore(XliffFile file, string translatorName)
	{
		//IL_0128: Expected O, but got Unknown
		//IL_0320: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)file, "file");
		EnsureValidForImport(file);
		ULS.SendTraceTag(1639252u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.Import: Importing item.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		bool flag = false;
		bool flag2 = true;
		bool flag3 = HasBinUnits(file);
		if (flag3)
		{
			using Stream stream = GetBinaryStream(file);
			if (stream != null)
			{
				try
				{
					flag2 = IsBinaryUnchanged(stream);
					if (!flag2)
					{
						Guid uniqueId = base.ListItem.UniqueId;
						SPList parentList = base.ListItem.ParentList;
						base.ListItem.File.CheckOut();
						base.ListItem.File.SaveBinary(stream);
						base.ListItem = parentList.GetItemByUniqueId(uniqueId);
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(1639253u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.Import: Bin-unit binary content matches file's content, skipping.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(1639254u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.Import: Bin-unit checkout or save failed, skipping.  (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID, ex2);
					if (base.Records != null)
					{
						base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ItemBinarySaveFailed, (Exception)(object)ex2));
					}
					throw;
				}
			}
		}
		int num = ImportFields(file);
		if (num == 0)
		{
			ULS.SendTraceTag(1639258u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.Import: All translated fields already contain translated values.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		}
		if (base.Records != null)
		{
			if (num == 0 && flag2)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ItemAllContentUnchanged));
			}
			else if (flag2 && flag3)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ItemBinaryContentUnchanged));
			}
			else if (num == 0)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ItemFieldContentUnchanged));
			}
		}
		bool flag4 = SetTranslationStateForImport(file, translatorName) || num != 0 || flag;
		if (flag4 && !base.ReadOnlyMode)
		{
			try
			{
				string comment = TranslationResources.GetString("TranslationImportUpdateCheckin");
				Update(comment);
				ULS.SendTraceTag(1639259u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableVariantItem.Import: Successfully imported item.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
				if (base.Records != null)
				{
					base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.VariantItemImported));
				}
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				if (base.Records != null)
				{
					base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ItemUpdateFailed, (Exception)(object)ex4));
				}
				ULS.SendTraceTag(1639260u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.Import: Import for item aborted due to update failure.  (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID, ex4);
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(1639261u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.Import: No changes made to item.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		}
		return flag4;
	}

	internal IList<TranslatableTerm> GetAssociatedTranslatableTerms()
	{
		List<TranslatableTerm> list = new List<TranslatableTerm>();
		foreach (TranslatableTermSet translatableTermSet in base.TranslatableWeb.TranslatableTermSets)
		{
			if (translatableTermSet.NavigationTermSetLookup == null)
			{
				continue;
			}
			List<NavigationTerm> list2 = translatableTermSet.NavigationTermSetLookup.FindTermsForListItem(base.ListItem);
			if (list2 == null)
			{
				continue;
			}
			foreach (NavigationTerm item in list2)
			{
				Term taxonomyTerm = item.GetTaxonomyTerm();
				TranslatableTerm translatableTerm = TranslatableTerm.GetTranslatableTerm(taxonomyTerm, translatableTermSet, base.Records);
				list.Add(translatableTerm);
			}
		}
		return list;
	}

	private new static void EnsureTranslationPreconditions(SPListItem item, ref TranslatableList translatableList, RecordCollection records, bool readOnlyMode)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		TranslatableListItem.EnsureTranslationPreconditions(item, ref translatableList, records, readOnlyMode);
		if (!translatableList.TranslatableWeb.IsVariationTarget)
		{
			records?.Add(new ListItemRecord(item, RecordOperation.Instantiate, ListItemRecordResult.ItemNotInVariationTarget));
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemNotVariationTarget"), "item");
		}
	}

	private int ImportFields(XliffFile file)
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (XliffTransUnit transUnitElement in file.BodyElement.TransUnitElements)
		{
			if (!Guid.TryParse(transUnitElement.Id, out var result) || !TranslatableFieldIds.Contains(result))
			{
				ULS.SendTraceTag(1639255u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.ImportFields: Field {0} ({1}) is not configured as a translatable column.  Skipping field.  (Title: {2}, Url: {3}, Id: {4})", transUnitElement.FieldTitle, transUnitElement.Id, base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
				continue;
			}
			if (transUnitElement.TargetElement == null)
			{
				ULS.SendTraceTag(1639256u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.ImportFields: TransUnit for field {0} ({1}) does not have a Target element.  Skipping TransUnit.  (Title: {2}, Url: {3}, Id: {4})", transUnitElement.FieldTitle, transUnitElement.Id, base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
				continue;
			}
			string textFieldValue = CommonUtilities.GetTextFieldValue(base.ListItem, result);
			if (textFieldValue != transUnitElement.TargetElement.Content && textFieldValue != SPHttpUtility.HtmlDecode(transUnitElement.TargetElement.Content))
			{
				SPField val = CommonUtilities.TryGetField(((SPItem)base.ListItem).Fields, result);
				if ((int)val.Type == 2)
				{
					SPFieldText val2 = (SPFieldText)(object)((val is SPFieldText) ? val : null);
					if (transUnitElement.TargetElement.Content.Length > val2.MaxLength)
					{
						ULS.SendTraceTag(2209679u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.ImportFields: TransUnit for field {0} ({1}) contains data in excess of the maximum allowed by the field.  Skipping field.  (Title: {2}, Url: {3}, Id: {4}, Max Length: {5})", transUnitElement.FieldTitle, transUnitElement.Id, base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID, val2.MaxLength);
						if (base.Records != null)
						{
							base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ItemContentTooLargeToImport, new InvalidOperationException(((SPField)val2).Title)));
						}
						continue;
					}
				}
				num = checked(num + 1);
				string text = transUnitElement.TargetElement.Content;
				foreach (string key in replacedTranslationErrorStringsDict.Keys)
				{
					string text2 = replacedTranslationErrorStringsDict[key];
					if (transUnitElement.TargetElement.Content.Contains(text2))
					{
						text = text.Replace(text2, key);
					}
				}
				CommonUtilities.SetTextFieldValue(base.ListItem, result, text);
			}
			else
			{
				ULS.SendTraceTag(1639257u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableVariantItem.ImportFields: Field {0} ({1}) already contains translated value.  Skipping field.  (Title: {2}, Url: {3}, Id: {4})", transUnitElement.FieldTitle, transUnitElement.Id, base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
			}
		}
		return num;
	}

	private XliffTransUnit ExportField(TranslationType translatorType, CultureInfo targetLanguage, Guid fieldId, SPListItemVersion sourceVersion, SPListItemVersion targetVersion)
	{
		CommonUtilities.ConfirmNotNull((object)fieldId, "fieldId");
		XliffDataType xliffDataType = XliffDataType.PlainText;
		SPField val = ((SPItem)base.ListItem).Fields[fieldId];
		SPFieldMultiLineText val2 = (SPFieldMultiLineText)(object)((val is SPFieldMultiLineText) ? val : null);
		if (val2 != null && val2.RichText)
		{
			xliffDataType = XliffDataType.Html;
		}
		string text = ((sourceVersion == null) ? ((xliffDataType == XliffDataType.Html) ? val.GetFieldValueAsHtml(((SPItem)base.ListItem)[val.InternalName]) : val.GetFieldValueAsText(((SPItem)base.ListItem)[val.InternalName])) : ((xliffDataType == XliffDataType.Html) ? val.GetFieldValueAsHtml(sourceVersion[val.InternalName]) : val.GetFieldValueAsText(sourceVersion[val.InternalName])));
		string text2 = null;
		if (targetVersion != null)
		{
			text2 = ((xliffDataType == XliffDataType.Html) ? val.GetFieldValueAsHtml(targetVersion[val.InternalName]) : val.GetFieldValueAsText(targetVersion[val.InternalName]));
		}
		else
		{
			TranslationType translationType = ((translatorType == TranslationType.Machine) ? TranslationType.Vendor : TranslationType.Machine);
			if (base.TranslationLanguage == targetLanguage.Name || LanguageMatchesPresetLanguage(translationType, base.TranslationLanguage))
			{
				text2 = ((xliffDataType == XliffDataType.Html) ? val.GetFieldValueAsHtml(((SPItem)base.ListItem)[val.InternalName]) : val.GetFieldValueAsText(((SPItem)base.ListItem)[val.InternalName]));
			}
		}
		if ((sourceVersion == null && targetVersion == null) || translatorType == TranslationType.Machine)
		{
			text2 = null;
		}
		if (text != null && xliffDataType == XliffDataType.Html && fieldId.Equals(ContentManagementFieldIds.PublishingPageContent))
		{
			text = text.Replace("class=\"ms-rtestate-read  ms-reusableTextView\"", "").Replace("id=\"__publishingReusableFragment\"", "");
			if (additionalTranslationErrorStrings != null)
			{
				foreach (string additionalTranslationErrorString in additionalTranslationErrorStrings)
				{
					if (!translationErrorStrings.Contains(additionalTranslationErrorString))
					{
						translationErrorStrings.Add(additionalTranslationErrorString);
					}
				}
			}
			foreach (string translationErrorString in translationErrorStrings)
			{
				string pattern = "<" + translationErrorString + "\\b[^>]*>|</" + translationErrorString + ">";
				Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled);
				MatchCollection matchCollection = regex.Matches(text);
				foreach (Match item in matchCollection)
				{
					if (!replacedTranslationErrorStringsDict.ContainsKey(item.Value))
					{
						string text3 = ConvertTranslationErrorStringToHarmlessString(item.Value);
						replacedTranslationErrorStringsDict.Add(item.Value, text3);
						text = text.Replace(item.Value, text3);
					}
				}
			}
		}
		XliffTransUnit result = null;
		if (!string.IsNullOrEmpty(text))
		{
			XliffSource sourceElement = new XliffSource(text);
			XliffTarget targetElement = (string.IsNullOrEmpty(text2) ? null : new XliffTarget(text2));
			result = new XliffTransUnit(fieldId.ToString(), xliffDataType, sourceElement, targetElement, val.Title);
		}
		else
		{
			ULS.SendTraceTag(1639263u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableVariantItem.ExportField: Field contains no valid string or html data, skipping.  (Item: {0}, Field Internal Name: {1},  Field Id: {2})", base.ListItem.Name, val.InternalName, val.Id);
		}
		return result;
	}

	private string ConvertTranslationErrorStringToHarmlessString(string ErrorString)
	{
		string text = "";
		foreach (char c in ErrorString)
		{
			string text2 = text;
			int num = c;
			text = text2 + num;
		}
		return "<p>" + text + "</p>";
	}

	private XliffBinUnit ExportBinary(TranslationType translationType, CultureInfo targetLanguage, SPFile targetFile, SPFileVersion mostRecentUntranslated, SPFileVersion mostRecentTranslated)
	{
		if (!ShouldBinaryContentBeExported)
		{
			return null;
		}
		SPFile file = base.ListItem.File;
		if (file != null)
		{
			string mimeTypeFromFile = MimeTypeMap.GetMimeTypeFromFile(file);
			XliffBinSource xliffBinSource = null;
			XliffBinTarget targetElement = null;
			if (translationType == TranslationType.Machine)
			{
				if (targetFile == null)
				{
					ULS.SendTraceTag(1639264u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.ExportBinary: Null SPFile provided for Machine Translation, skipping. (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
					return null;
				}
				if (!IsBinaryMachineTranslationSupported)
				{
					ULS.SendTraceTag(1639265u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.ExportBinary: File extension is not supported, skipping bin-unit.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
					return null;
				}
				string href = CommonUtilities.ConcatUrls(base.TranslatableSite.Site.RootWeb.Url, targetFile.Url);
				XliffExternalFile binFile = new XliffExternalFile(href);
				xliffBinSource = new XliffBinSource(binFile);
				targetElement = new XliffBinTarget(binFile);
			}
			else
			{
				string text = null;
				string text2 = null;
				try
				{
					XliffInternalFile xliffInternalFile = null;
					text = ((mostRecentUntranslated == null) ? Convert.ToBase64String(file.OpenBinary(), Base64FormattingOptions.None) : Convert.ToBase64String(mostRecentUntranslated.OpenBinary(), Base64FormattingOptions.None));
					xliffInternalFile = new XliffInternalFile(text);
					xliffBinSource = new XliffBinSource(xliffInternalFile);
					if (mostRecentTranslated != null)
					{
						text2 = Convert.ToBase64String(mostRecentTranslated.OpenBinary(), Base64FormattingOptions.None);
					}
					else if (base.TranslationLanguage == targetLanguage.Name || LanguageMatchesPresetLanguage(TranslationType.Machine, base.TranslationLanguage))
					{
						text2 = Convert.ToBase64String(file.OpenBinary(), Base64FormattingOptions.None);
					}
					if (mostRecentUntranslated == null && mostRecentTranslated == null)
					{
						text2 = null;
					}
					if (text2 != null)
					{
						xliffInternalFile = new XliffInternalFile(text2);
						targetElement = new XliffBinTarget(xliffInternalFile);
					}
				}
				catch (ArgumentNullException)
				{
					ULS.SendTraceTag(1639266u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.ExportBinary: No binary content found in the file.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
					XliffBinUnit xliffBinUnit = null;
					return null;
				}
			}
			return new XliffBinUnit(file.UniqueId, mimeTypeFromFile, xliffBinSource, targetElement);
		}
		ULS.SendTraceTag(1639267u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Verbose, "TranslatableVariantItem.ExportBinary: List item does not have an associated file, skipping.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
		return null;
	}

	private SPListItemVersion FindMostRecentUntranslatedVersion(out SPFileVersion mostRecentUntranslatedFile)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		SPListItemVersion val = null;
		mostRecentUntranslatedFile = null;
		int num = -1;
		if (!string.IsNullOrEmpty(base.TranslationSourceVersion))
		{
			try
			{
				num = Convert.ToInt32(base.TranslationSourceVersion, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
		}
		SPListItemVersionCollection versions = base.ListItem.Versions;
		SPFileVersionCollection val2 = ((base.ListItem.File != null) ? base.ListItem.File.Versions : null);
		List<int> list = new List<int>();
		foreach (SPListItemVersion item in (SPBaseCollection)versions)
		{
			SPListItemVersion val3 = item;
			if (val3.VersionId >= num)
			{
				list.Add(val3.VersionId);
			}
		}
		checked
		{
			if (list.Count != 0)
			{
				list.Sort();
				SPField val4 = ((SPItem)base.ListItem).Fields[TranslationFieldIds.TranslationStatus];
				string internalName = val4.InternalName;
				string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_required;", (string)null, (uint)base.TranslatableWeb.Web.Locale.LCID);
				string localizedString2 = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_pending;", (string)null, (uint)base.TranslatableWeb.Web.Locale.LCID);
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					SPListItemVersion versionFromID = versions.GetVersionFromID(list[num2]);
					SPFileVersion val5 = null;
					string text = (string)versionFromID[internalName];
					if (val2 != null)
					{
						val5 = val2.GetVersionFromID(versionFromID.VersionId);
					}
					if (string.IsNullOrEmpty(text) || text == localizedString || text == localizedString2)
					{
						if (val == null)
						{
							val = versionFromID;
						}
						if (val5 != null || val2 == null)
						{
							mostRecentUntranslatedFile = val5;
							break;
						}
					}
				}
			}
			return val;
		}
	}

	private SPListItemVersion FindMostRecentTranslatedVersion(TranslationType translatorType, CultureInfo targetLanguage, out SPFileVersion mostRecentTranslatedFile)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		SPListItemVersion val = null;
		mostRecentTranslatedFile = null;
		SPField val2 = ((SPItem)base.ListItem).Fields[TranslationFieldIds.TranslationStatus];
		SPField val3 = ((SPItem)base.ListItem).Fields[TranslationFieldIds.TranslationLanguage];
		string internalName = val2.InternalName;
		string internalName2 = val3.InternalName;
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_completed;", (string)null, checked((uint)base.TranslatableWeb.Web.Locale.LCID));
		SPListItemVersionCollection versions = base.ListItem.Versions;
		SPFileVersionCollection val4 = ((base.ListItem.File != null) ? base.ListItem.File.Versions : null);
		foreach (SPListItemVersion item in (SPBaseCollection)versions)
		{
			SPListItemVersion val5 = item;
			string text = (string)val5[internalName];
			if (!(text == localizedString) || (val != null && val5.VersionId <= val.VersionId))
			{
				continue;
			}
			string text2 = (string)val5[internalName2];
			TranslationType translationType = ((translatorType == TranslationType.Machine) ? TranslationType.Vendor : TranslationType.Machine);
			if (text2 == targetLanguage.Name || LanguageMatchesPresetLanguage(translationType, text2))
			{
				val = val5;
				if (val4 != null)
				{
					mostRecentTranslatedFile = val4.GetVersionFromID(val.VersionId);
				}
			}
		}
		return val;
	}

	private bool LanguageMatchesPresetLanguage(TranslationType translationType, string language)
	{
		CultureInfo cultureInfo = ((translationType == TranslationType.Machine) ? base.TranslatableWeb.MachineTranslationLanguage : base.TranslatableWeb.VendorTranslationLanguage);
		if (string.IsNullOrWhiteSpace(language) && cultureInfo == null)
		{
			return true;
		}
		if (string.IsNullOrWhiteSpace(language) || cultureInfo == null)
		{
			return false;
		}
		return language == cultureInfo.Name;
	}

	private bool SetTranslationStateForExport(TranslationType translationType, CultureInfo targetLanguage, SPListItemVersion mostRecentUntranslated)
	{
		CommonUtilities.ConfirmNotNull((object)translationType, "translationType");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		CommonUtilities.ConfirmNotNullOrEmptyString(targetLanguage.Name, "targetLanguage.Name");
		bool flag = false;
		if (base.TranslationLanguage != targetLanguage.Name)
		{
			base.TranslationLanguage = targetLanguage.Name;
			flag = true;
		}
		if (!string.IsNullOrEmpty(base.TranslatorName))
		{
			base.TranslatorName = string.Empty;
			flag = true;
		}
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_pending;", (string)null, checked((uint)base.TranslatableWeb.Web.Locale.LCID));
		if (base.TranslationStatus != localizedString)
		{
			base.TranslationStatus = localizedString;
			flag = true;
		}
		if (flag)
		{
			string name = Enum.GetName(typeof(TranslationType), translationType);
			if (base.TranslatorType != name)
			{
				base.TranslatorType = name;
			}
			int num = -1;
			try
			{
				num = Convert.ToInt32(base.TranslationSourceVersion, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
			}
			if (mostRecentUntranslated != null && num != mostRecentUntranslated.VersionId)
			{
				base.TranslationSourceVersion = Convert.ToString(mostRecentUntranslated.VersionId, CultureInfo.InvariantCulture);
			}
			else if (mostRecentUntranslated == null && base.UIVersion != -1 && base.UIVersion != num)
			{
				base.TranslationSourceVersion = Convert.ToString(base.UIVersion, CultureInfo.InvariantCulture);
			}
		}
		return flag;
	}

	private bool SetTranslationStateForImport(XliffFile file, string translatorName)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		bool result = false;
		if (base.TranslatorName != translatorName)
		{
			base.TranslatorName = translatorName;
			result = true;
		}
		if (base.TranslationLanguage != file.TargetLanguage.Name)
		{
			base.TranslationLanguage = file.TargetLanguage.Name;
			result = true;
		}
		string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_completed;", (string)null, checked((uint)base.TranslatableWeb.Web.Locale.LCID));
		if (base.TranslationStatus != localizedString)
		{
			base.TranslationStatus = localizedString;
			result = true;
		}
		string name = Enum.GetName(typeof(TranslationType), file.HeaderElement.TranslatorType);
		if (base.TranslatorType != name)
		{
			base.TranslatorType = name;
			result = true;
		}
		int num = -1;
		try
		{
			num = file.ListItemHeader.SourceVersion;
		}
		catch (FormatException)
		{
		}
		if (num > base.UIVersion)
		{
			num = -1;
		}
		string text = Convert.ToString(num, CultureInfo.InvariantCulture);
		if (base.TranslationSourceVersion != text)
		{
			base.TranslationSourceVersion = text;
			result = true;
		}
		return result;
	}

	private void EnsureValidForExport(TranslationType translatorType)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (translatorType == TranslationType.Machine && !base.TranslatableList.MachineTranslationEnabled)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Export, ListItemRecordResult.ListMachineTranslationDisabled));
			}
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
		}
		if (translatorType == TranslationType.Vendor && !base.TranslatableList.VendorTranslationEnabled)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Export, ListItemRecordResult.ListVendorTranslationDisabled));
			}
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
		}
		if (!base.TranslatableList.MayUserExportSingleItem(base.TranslatableWeb.Web.CurrentUser) || !((SPSecurableObject)base.ListItem).DoesUserHavePermissions(base.TranslatableList.RightsRequiredToExportSingleItem))
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Export, ListItemRecordResult.InsufficientPermissions));
			}
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableVariantItemInsufficientExportPermissions"));
		}
	}

	private void EnsureValidForImport(XliffFile file)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (!file.IsImportable())
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableVariantItemInvalidImportPackage"), "file");
		}
		if (file.HeaderElement.HeaderType != XliffHeaderType.ListItem)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableVariantItemNonListItemPackage"));
		}
		if (file.Original != base.ListItem.UniqueId)
		{
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableVariantItemWrongOriginal"));
		}
		if (file.HeaderElement.TranslatorType == TranslationType.Machine && !base.TranslatableList.MachineTranslationEnabled)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ListMachineTranslationDisabled));
			}
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListMachineTranslationDisabled"));
		}
		if (file.HeaderElement.TranslatorType == TranslationType.Vendor && !base.TranslatableList.VendorTranslationEnabled)
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.ListVendorTranslationDisabled));
			}
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableListVendorTranslationDisabled"));
		}
		if (!base.TranslatableList.MayUserImportSingleItem(base.TranslatableWeb.Web.CurrentUser) || !((SPSecurableObject)base.ListItem).DoesUserHavePermissions(base.TranslatableList.RightsRequiredToImportSingleItem))
		{
			if (base.Records != null)
			{
				base.Records.Add(new ListItemRecord(base.ListItem, RecordOperation.Import, ListItemRecordResult.InsufficientPermissions));
			}
			throw new InvalidOperationException(TranslationResources.GetString("ErrorTranslatableVariantItemInsufficientImportPermissions"));
		}
	}

	private static bool HasBinUnits(XliffFile file)
	{
		if (file.BodyElement.BinUnitElements != null)
		{
			return file.BodyElement.BinUnitElements.Count > 0;
		}
		return false;
	}

	private Stream GetBinaryStream(XliffFile file)
	{
		Stream result = null;
		SPFile file2 = base.ListItem.File;
		if (file2 != null)
		{
			foreach (XliffBinUnit binUnitElement in file.BodyElement.BinUnitElements)
			{
				if (binUnitElement.TargetElement == null)
				{
					ULS.SendTraceTag(1639296u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.GetBinaryStream: bin-unit with id {0} does not have a target element.  Skipping bin-unit.  (Title: {1}, Url: {2}, Id: {3})", binUnitElement.Id, base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
					continue;
				}
				XliffBinFile file3 = binUnitElement.TargetElement.File;
				if (file3 is XliffInternalFile xliffInternalFile)
				{
					try
					{
						result = new MemoryStream(Convert.FromBase64String(xliffInternalFile.Content));
					}
					catch (ArgumentNullException)
					{
						ULS.SendTraceTag(1639297u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetBinaryStream: internal-file in bin-target was null or empty, skiping binary import.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
						throw;
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1639298u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetBinaryStream: internal-file in bin-target did not contain valid base64 data, skiping binary import.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
						throw;
					}
					break;
				}
				if (file3 is XliffExternalFile { Href: var href })
				{
					try
					{
						SPFile file4 = base.TranslatableSite.Site.RootWeb.GetFile(href);
						if (file4.Exists)
						{
							result = file4.OpenBinaryStream();
							break;
						}
						ULS.SendTraceTag(1639299u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetBinaryStream: bin-target's external-file href does not exist, skipping.  (Title: {0}, Url: {1})", base.ListItem.Title, href);
						throw new InvalidOperationException(TranslationResources.GetFormattedString("TranslationExportItemNoBinaryContent", href));
					}
					catch (DirectoryNotFoundException)
					{
						ULS.SendTraceTag(1639300u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetBinaryStream: bin-target's external-file href does not contain a valid path, skipping.  (Title: {0}, Url: {1})", base.ListItem.Title, href);
						throw;
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(1639301u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetBinaryStream: bin-target's external-file href does not point to a valid list item, skipping.  (Title: {0}, Url: {1})", base.ListItem.Title, href);
						throw;
					}
				}
				ULS.SendTraceTag(1639302u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.GetBinaryStream: Invalid bin-unit, skipping.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
				throw new InvalidOperationException();
			}
			return result;
		}
		ULS.SendTraceTag(1639303u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableVariantItem.GetBinaryStream: ListItem does not map to a valid spfile, skipping bin-unit.  (Id: {0}, Url: {1})", base.ListItem.UniqueId, base.ServerRelativeUrl);
		throw new InvalidOperationException();
	}

	private bool IsBinaryUnchanged(Stream binaryStream)
	{
		CommonUtilities.ConfirmNotNull((object)binaryStream, "xliffStream");
		CommonUtilities.ConfirmNotNull((object)base.ListItem.File, "this.ListItem.File");
		bool result = true;
		try
		{
			binaryStream.Seek(0L, SeekOrigin.Begin);
			using Stream stream = base.ListItem.File.OpenBinaryStream();
			if (stream.Length == binaryStream.Length)
			{
				int num = stream.ReadByte();
				int num2 = binaryStream.ReadByte();
				while (num != -1 && num2 != -1)
				{
					if (num != num2)
					{
						result = false;
						break;
					}
					num = stream.ReadByte();
					num2 = binaryStream.ReadByte();
				}
			}
			else
			{
				result = false;
			}
		}
		catch (SPException)
		{
			ULS.SendTraceTag(1639304u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableVariantItem.IsBinaryUnchanged: Could not open ListItem's binary data stream.  (Title: {0}, Url: {1}, Id: {2})", base.ListItem.Title, base.ServerRelativeUrl, ((SPItem)base.ListItem).ID);
			throw;
		}
		return result;
	}
}
