using System;
using System.Collections;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Translation;

internal abstract class TranslatableListItem
{
	private const string PropertyNameTranslatorType = "_sms_TranslatorType";

	private const string PropertyNameTranslationSourceVersion = "_sms_TranslationSourceVersion";

	private string serverRelativeUrl;

	internal string TranslatorName
	{
		get
		{
			try
			{
				return CommonUtilities.GetTextFieldValue(ListItem, TranslationFieldIds.TranslatorName);
			}
			catch (ArgumentException)
			{
				return string.Empty;
			}
		}
		set
		{
			try
			{
				CommonUtilities.SetTextFieldValue(ListItem, TranslationFieldIds.TranslatorName, value);
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException(TranslationResources.GetFormattedString("ErrorTranslatableListItemListMissingFields", ListItem.Name));
			}
		}
	}

	internal string TranslationLanguage
	{
		get
		{
			try
			{
				return CommonUtilities.GetTextFieldValue(ListItem, TranslationFieldIds.TranslationLanguage);
			}
			catch (ArgumentException)
			{
				return string.Empty;
			}
		}
		set
		{
			try
			{
				CommonUtilities.SetTextFieldValue(ListItem, TranslationFieldIds.TranslationLanguage, value);
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException(TranslationResources.GetFormattedString("ErrorTranslatableListItemListMissingFields", ListItem.Name));
			}
		}
	}

	internal string TranslationStatus
	{
		get
		{
			try
			{
				return CommonUtilities.GetTextFieldValue(ListItem, TranslationFieldIds.TranslationStatus);
			}
			catch (ArgumentException)
			{
				return string.Empty;
			}
		}
		set
		{
			try
			{
				CommonUtilities.SetTextFieldValue(ListItem, TranslationFieldIds.TranslationStatus, value);
			}
			catch (ArgumentException)
			{
				throw new InvalidOperationException(TranslationResources.GetFormattedString("ErrorTranslatableListItemListMissingFields", ListItem.Name));
			}
		}
	}

	internal string TranslationSourceVersion
	{
		get
		{
			string text = "_sms_TranslationSourceVersion";
			Hashtable properties = ListItem.Properties;
			return CommonUtilities.GetStringProperty(properties, text, string.Empty);
		}
		set
		{
			string text = "_sms_TranslationSourceVersion";
			Hashtable properties = ListItem.Properties;
			if (value == null && properties.ContainsKey(text))
			{
				properties.Remove(text);
			}
			else
			{
				CommonUtilities.SetStringProperty(properties, text, value);
			}
		}
	}

	internal string TranslatorType
	{
		get
		{
			string text = "_sms_TranslatorType";
			Hashtable properties = ListItem.Properties;
			return CommonUtilities.GetStringProperty(properties, text, string.Empty);
		}
		set
		{
			string text = "_sms_TranslatorType";
			Hashtable properties = ListItem.Properties;
			if (value == null && properties.ContainsKey(text))
			{
				properties.Remove(text);
			}
			else
			{
				CommonUtilities.SetStringProperty(properties, text, value);
			}
		}
	}

	internal int UIVersion
	{
		get
		{
			object fieldValueIfContains = CommonUtilities.GetFieldValueIfContains(ListItem, SPBuiltInFieldId._UIVersion);
			if (fieldValueIfContains == null)
			{
				return -1;
			}
			return (int)fieldValueIfContains;
		}
	}

	internal string ServerRelativeUrl
	{
		get
		{
			if (string.IsNullOrEmpty(serverRelativeUrl))
			{
				serverRelativeUrl = CommonUtilities.ConcatUrls(TranslatableWeb.Web.ServerRelativeUrl, ListItem.Url);
			}
			return serverRelativeUrl;
		}
	}

	internal TranslatableSite TranslatableSite => TranslatableList.TranslatableSite;

	internal TranslatableWeb TranslatableWeb => TranslatableList.TranslatableWeb;

	protected internal TranslatableList TranslatableList { get; protected set; }

	protected internal SPListItem ListItem { get; protected set; }

	protected internal RecordCollection Records { get; protected set; }

	protected internal bool ReadOnlyMode { get; protected set; }

	internal static bool IsTranslatableListItem(SPListItem item, TranslatableList translatableList = null, RecordCollection records = null, bool readOnlyMode = false)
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

	internal static bool ResetTranslationState(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull((object)item, "item");
		bool result = false;
		SPFieldCollection fields = ((SPItem)item).Fields;
		if (fields.Contains(TranslationFieldIds.TranslatorName) && !string.IsNullOrEmpty(CommonUtilities.GetTextFieldValue(item, TranslationFieldIds.TranslatorName)))
		{
			CommonUtilities.SetTextFieldValue(item, TranslationFieldIds.TranslatorName, string.Empty);
			result = true;
		}
		if (fields.Contains(TranslationFieldIds.TranslationLanguage) && !string.IsNullOrEmpty(CommonUtilities.GetTextFieldValue(item, TranslationFieldIds.TranslationLanguage)))
		{
			CommonUtilities.SetTextFieldValue(item, TranslationFieldIds.TranslationLanguage, string.Empty);
			result = true;
		}
		if (fields.Contains(TranslationFieldIds.TranslationStatus))
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:smscore,column_translationstatus_choice_required;", (string)null, checked((uint)item.ParentList.ParentWeb.Locale.LCID));
			if (localizedString != CommonUtilities.GetTextFieldValue(item, TranslationFieldIds.TranslationStatus))
			{
				CommonUtilities.SetTextFieldValue(item, TranslationFieldIds.TranslationStatus, localizedString);
				result = true;
			}
		}
		Hashtable properties = item.Properties;
		string key = "_sms_TranslationSourceVersion";
		if (properties.ContainsKey(key))
		{
			properties.Remove(key);
			result = true;
		}
		string key2 = "_sms_TranslatorType";
		if (properties.ContainsKey(key2))
		{
			properties.Remove(key2);
			result = true;
		}
		return result;
	}

	internal abstract XliffFile Export(TranslationType translatortype, CultureInfo sourceLanguage, CultureInfo targetLanguage, out bool updateRequired, SPFile targetFile = null);

	internal abstract void Import(XliffFile file, string translatorName, out bool updateRequired);

	internal bool MayUserExport(SPUser user)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)user, "user");
		return ListItem.DoesUserHavePermissions(user, TranslatableList.RightsRequiredToExportSingleItem);
	}

	internal bool MayUserImport(SPUser user)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)user, "user");
		return ListItem.DoesUserHavePermissions(user, TranslatableList.RightsRequiredToExportSingleItem);
	}

	protected static void EnsureTranslationPreconditions(SPListItem item, ref TranslatableList translatableList, RecordCollection records, bool readOnlyMode)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull((object)item, "item");
		if (translatableList == null)
		{
			if (!TranslatableList.IsTranslatableList(item.ParentList))
			{
				records?.Add(new ListItemRecord(item, RecordOperation.Instantiate, ListItemRecordResult.ListUntranslatable));
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListItemListNotTranslatable"), "item");
			}
			translatableList = TranslatableList.GetTranslatableList(item.ParentList);
		}
		if (!readOnlyMode && item.File != null && (int)item.File.CheckOutType != 2)
		{
			records?.Add(new ListItemRecord(item, RecordOperation.Instantiate, ListItemRecordResult.ItemCheckedOut));
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListItemFileCheckedOut"), "item");
		}
		if (item.File != null && (int)item.File.LockType != 2)
		{
			records?.Add(new ListItemRecord(item, RecordOperation.Instantiate, ListItemRecordResult.FileLocked));
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListItemFileLocked"), "item");
		}
		if (item.File != null && item.File.IsIRMed)
		{
			records?.Add(new ListItemRecord(item, RecordOperation.Instantiate, ListItemRecordResult.FileIRMed));
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableListItemFileIrmEnabled"), "item");
		}
	}

	protected void Update(string comment)
	{
		bool flag = ListItem.File != null && ListItem.File.CheckedOutByUser != null;
		try
		{
			if (ListItem.File != null && ListItem.File.RequiresCheckout && !flag)
			{
				ListItem.File.CheckOut();
				flag = true;
			}
			((SPItem)ListItem).Update();
			if (flag)
			{
				if (TranslatableList.List.EnableMinorVersions)
				{
					ListItem.File.CheckIn(comment, (SPCheckinType)0);
				}
				else
				{
					ListItem.File.CheckIn(comment, (SPCheckinType)1);
				}
				flag = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639188u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableListItem.Update: Failed to update item.  (Title: {0}, Url: {1}, Id: {2}, Exception: {3})", ListItem.Title, ServerRelativeUrl, ((SPItem)ListItem).ID, ex);
			throw;
		}
		finally
		{
			if (flag)
			{
				ListItem.File.UndoCheckOut();
			}
		}
	}
}
