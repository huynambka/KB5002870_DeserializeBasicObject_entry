using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomyItemEventReceiver : SPItemEventReceiver
{
	internal const string WssKeywordsIndex = "Keywords";

	internal const string WssFolderObjectType = "Folder";

	public override void ItemAdding(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(1634165554u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ItemAdding taxonomy Event Receiver");
		if (properties != null && properties.List != null)
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("ItemAdding taxonomy Event Receiver");
			monitoredScopeWrapper.RunWithMonitoredScope(delegate
			{
				ULS.SendTraceTag(1634165555u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Retreived fields");
				SyncHiddenField(properties, fieldAdding: true);
			});
		}
		((SPItemEventReceiver)this).ItemAdding(properties);
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(1634165556u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "ItemUpdating taxonomy Event Receiver");
		if (properties != null && properties.List != null)
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("ItemUpdating taxonomy Event Receiver");
			monitoredScopeWrapper.RunWithMonitoredScope(delegate
			{
				SyncHiddenField(properties, fieldAdding: false);
			});
		}
		((SPItemEventReceiver)this).ItemUpdating(properties);
	}

	private static void GetWssTermsUsed(Hashtable wssTermsUsed, string[] keywordSplits)
	{
		char[] separator = new char[1] { ',' };
		foreach (string text in keywordSplits)
		{
			string text2 = text.Trim();
			if (text2.Contains(","))
			{
				if (text2.StartsWith("\"", StringComparison.Ordinal) && text2.EndsWith("\"", StringComparison.Ordinal))
				{
					wssTermsUsed[text2.Remove(checked(text2.Length - 1)).Remove(0, 1)] = string.Empty;
					continue;
				}
				string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					wssTermsUsed[text3.Trim()] = string.Empty;
				}
			}
			else
			{
				wssTermsUsed[text2] = string.Empty;
			}
		}
	}

	private static bool SyncKeywordsFields(SPItemEventProperties props, TaxonomyField emmKeywordsField, Hashtable catchAllUsedTerms, string keywordIndex, string keywordHiddenIndex, bool serverUpdate, bool itemAdding)
	{
		bool result = false;
		string text = props.AfterProperties[keywordIndex] as string;
		Hashtable hashtable = new Hashtable();
		if (!string.IsNullOrEmpty(text))
		{
			result = true;
			TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection(text, (SPField)(object)emmKeywordsField);
			foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
			{
				hashtable[item.Label] = item.TermGuid;
			}
		}
		if (serverUpdate)
		{
			UpdateKeywordsTextFieldFromHash(hashtable, props);
		}
		else if (props.AfterProperties["Keywords"] is string wssKeywords)
		{
			result = true;
			Hashtable emmKeywordsFromWssKeywordsPrivate = GetEmmKeywordsFromWssKeywordsPrivate(wssKeywords, emmKeywordsField, hashtable, catchAllUsedTerms, props.Web.Site, validate: true);
			UpdateMVLFieldFromHash(emmKeywordsFromWssKeywordsPrivate, props, keywordIndex, itemAdding);
			UpdateHiddenTextFieldFromHash(emmKeywordsFromWssKeywordsPrivate, props, keywordHiddenIndex, itemAdding);
		}
		return result;
	}

	private static Hashtable GetEmmKeywordsFromWssKeywordsPrivate(string wssKeywords, TaxonomyField emmKeywordsField, Hashtable emmKeywords, Hashtable catchAllUsedTerms, SPSite site, bool validate)
	{
		char[] separator = new char[1] { ';' };
		string[] keywordSplits = (string.IsNullOrEmpty(wssKeywords) ? new string[0] : wssKeywords.Split(separator, StringSplitOptions.RemoveEmptyEntries));
		Hashtable hashtable = new Hashtable();
		GetWssTermsUsed(hashtable, keywordSplits);
		Hashtable hashtable2 = new Hashtable();
		TaxonomySession taxonomySession = new TaxonomySession(site);
		bool keywordsAdded = false;
		foreach (string key in hashtable.Keys)
		{
			AddToEmmKeywordsHash(key, taxonomySession, catchAllUsedTerms, emmKeywordsField, hashtable2, emmKeywords, validate, ref keywordsAdded);
		}
		if (keywordsAdded)
		{
			taxonomySession.DefaultKeywordsTermStore.CommitAll();
		}
		return hashtable2;
	}

	internal static Hashtable GetEmmKeywordsFromWssKeywords(string wssKeywords, TaxonomyField emmKeywordsField, SPSite site)
	{
		return GetEmmKeywordsFromWssKeywordsPrivate(wssKeywords, emmKeywordsField, new Hashtable(), new Hashtable(), site, validate: false);
	}

	private static bool ShouldRun()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		bool result = true;
		SPImportContext current = SPImportContext.Current;
		if ((current.IsRunning && (int)current.Status == 10) || (current.IsRunning && current.FixingBrokenLookups))
		{
			result = false;
		}
		return result;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "3067afc8-5e8e-44c3-a4e3-21e7c229af83" })]
	private static void SyncHiddenField(SPItemEventProperties props, bool fieldAdding)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Invalid comparison between Unknown and I4
		if (!ShouldRun())
		{
			return;
		}
		ULS.SendTraceTag(1634165557u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Starting sync of hidden fields for taxonomy");
		if (!string.IsNullOrEmpty(props.AfterUrl))
		{
			string[] array = props.AfterUrl.Split('/');
			if (array.Length > 1 && string.Compare(array[1], "Forms", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return;
			}
		}
		Hashtable hashtable = new Hashtable();
		TaxonomyField taxonomyField = null;
		string keywordHiddenIndex = string.Empty;
		string keywordIndex = string.Empty;
		bool serverUpdate = false;
		bool flag = false;
		bool flag2 = true;
		SPList list = props.List;
		if (list == null)
		{
			return;
		}
		SPFieldCollection fields = list.Fields;
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if (!(val is TaxonomyField taxonomyField2))
			{
				continue;
			}
			SPField val2 = null;
			try
			{
				val2 = fields[taxonomyField2.TextField];
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(845376360u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Hidden Text field did not exist when updating column");
			}
			if (val2 == null)
			{
				continue;
			}
			string unescapedInternalName = GetUnescapedInternalName(((SPField)taxonomyField2).InternalName);
			string unescapedInternalName2 = GetUnescapedInternalName(val2.InternalName);
			string taxonomyFieldAfterPropertyIndex = string.Empty;
			string hiddenFieldAfterPropertyIndex = string.Empty;
			if (((SPFieldLookup)taxonomyField2).AllowMultipleValues)
			{
				bool keywordsServerUpdate = false;
				bool flag3 = UpdateMultipleValueTaxColumn(taxonomyField2, val2, props, hashtable, unescapedInternalName, unescapedInternalName2, out taxonomyFieldAfterPropertyIndex, out hiddenFieldAfterPropertyIndex, out keywordsServerUpdate);
				flag = flag3 || flag;
				flag2 = flag2 && flag3;
				if (taxonomyField2.IsKeyword)
				{
					serverUpdate = keywordsServerUpdate;
					taxonomyField = taxonomyField2;
					keywordIndex = (string.IsNullOrEmpty(taxonomyFieldAfterPropertyIndex) ? ((SPField)taxonomyField2).InternalName : taxonomyFieldAfterPropertyIndex);
					keywordHiddenIndex = (string.IsNullOrEmpty(hiddenFieldAfterPropertyIndex) ? val2.InternalName : hiddenFieldAfterPropertyIndex);
				}
			}
			else
			{
				bool flag4 = UpdateSingleValueTaxColumn(taxonomyField2, val2, props, hashtable, unescapedInternalName, unescapedInternalName2, out taxonomyFieldAfterPropertyIndex, out hiddenFieldAfterPropertyIndex, fieldAdding);
				flag = flag4 || flag;
				flag2 = flag2 && flag4;
			}
			if (!fieldAdding || ((SPField)taxonomyField2).DefaultValueTyped == null || ((!string.IsNullOrEmpty(taxonomyFieldAfterPropertyIndex) || !string.IsNullOrEmpty(hiddenFieldAfterPropertyIndex)) && (props.AfterProperties[taxonomyFieldAfterPropertyIndex] != null || props.AfterProperties[hiddenFieldAfterPropertyIndex] != null)))
			{
				continue;
			}
			if (string.IsNullOrEmpty(hiddenFieldAfterPropertyIndex) && props.AfterProperties[props.FileSystemObjectTypePropertyName] as string != "Folder")
			{
				hiddenFieldAfterPropertyIndex = unescapedInternalName2;
			}
			if (((SPFieldLookup)taxonomyField2).AllowMultipleValues)
			{
				if (!(((SPField)taxonomyField2).DefaultValueTyped is TaxonomyFieldValueCollection taxonomyFieldValueCollection))
				{
					continue;
				}
				foreach (TaxonomyFieldValue item2 in taxonomyFieldValueCollection)
				{
					hashtable[item2.WssId] = item2.Label;
				}
				if (!string.IsNullOrEmpty(hiddenFieldAfterPropertyIndex))
				{
					props.AfterProperties[hiddenFieldAfterPropertyIndex] = taxonomyFieldValueCollection.ToString();
				}
				flag = true;
			}
			else if (((SPField)taxonomyField2).DefaultValueTyped is TaxonomyFieldValue taxonomyFieldValue)
			{
				hashtable[taxonomyFieldValue.WssId] = taxonomyFieldValue.Label;
				if (!string.IsNullOrEmpty(hiddenFieldAfterPropertyIndex))
				{
					props.AfterProperties[hiddenFieldAfterPropertyIndex] = taxonomyFieldValue.ToString();
				}
				flag = true;
			}
		}
		if (taxonomyField != null && (int)props.List.BaseType == 1 && props.AfterProperties[props.FileSystemObjectTypePropertyName] as string != "Folder")
		{
			bool flag5 = SyncKeywordsFields(props, taxonomyField, hashtable, keywordIndex, keywordHiddenIndex, serverUpdate, fieldAdding);
			flag = flag5 || flag;
			flag2 = flag2 && flag5;
		}
		try
		{
			if (flag)
			{
				SPField obj = fields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
				SPFieldLookup val3 = (SPFieldLookup)(object)((obj is SPFieldLookup) ? obj : null);
				if (val3 != null)
				{
					UpdateMVLFieldFromHash(hashtable, props, "TaxCatchAll", fieldAdding);
				}
				if (!flag2 && !fieldAdding)
				{
					try
					{
						ULS.SendTraceTag(1731294518u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Some but not all taxonomy values were found, this can lead to the catch all being incorrect.  Use TaxonomyField.SetFieldValue to update taxonomy values.  Stack trace is {0}", new StackTrace().ToString());
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(1884426u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "Some but not all taxonomy values were found, this can lead to the catch all being incorrect.  Use TaxonomyField.SetFieldValue to update taxonomy values.");
					}
				}
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(943027046u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy Catch All Field did not exist during list item events");
		}
		ULS.SendTraceTag(1634165558u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Finishing sync of hidden fields for taxonomy");
	}

	private static void UpdateMVLFieldFromHash(Hashtable usedTerms, SPItemEventProperties props, string property, bool itemAdding)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		SPFieldLookupValueCollection val = new SPFieldLookupValueCollection();
		foreach (int key in usedTerms.Keys)
		{
			SPFieldLookupValue item = new SPFieldLookupValue(key, (string)usedTerms[key]);
			((List<SPFieldLookupValue>)(object)val).Add(item);
		}
		string value = ((object)val).ToString();
		if (props.AfterProperties[property] != null || !string.IsNullOrEmpty(value) || !itemAdding)
		{
			props.AfterProperties[property] = ((object)val).ToString();
		}
	}

	private static void UpdateHiddenTextFieldFromHash(Hashtable usedTerms, SPItemEventProperties props, string property, bool itemAdding)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string value in usedTerms.Values)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(';');
			}
			stringBuilder.Append(value);
		}
		if (props.AfterProperties[property] != null || stringBuilder.Length > 0 || !itemAdding)
		{
			props.AfterProperties[property] = stringBuilder.ToString();
		}
	}

	private static void UpdateKeywordsTextFieldFromHash(Hashtable usedTerms, SPItemEventProperties props)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string key in usedTerms.Keys)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append("; ");
			}
			bool flag2 = key.Contains(",");
			if (flag2)
			{
				stringBuilder.Append("\"");
			}
			stringBuilder.Append(key);
			if (flag2)
			{
				stringBuilder.Append("\"");
			}
		}
		if (props.AfterProperties["Keywords"] != null || stringBuilder.Length > 0)
		{
			props.AfterProperties["Keywords"] = stringBuilder.ToString();
		}
	}

	private static bool GetAfterPropertyIndices(TaxonomyField taxField, SPField hiddenField, SPItemEventProperties props, string unescapedTaxonomyInternalName, string unescapedHiddenTextInternalName, out string taxFieldIndex, out string hiddenFieldIndex, out bool keywordsServerUpdate)
	{
		hiddenFieldIndex = string.Empty;
		taxFieldIndex = string.Empty;
		keywordsServerUpdate = false;
		bool result = false;
		if (props.AfterProperties[unescapedTaxonomyInternalName] != null)
		{
			if (taxField.IsKeyword && props.AfterProperties[unescapedTaxonomyInternalName].ToString().Equals(";#"))
			{
				keywordsServerUpdate = true;
			}
			result = true;
			taxFieldIndex = unescapedTaxonomyInternalName;
			hiddenFieldIndex = unescapedHiddenTextInternalName;
			ULS.SendTraceTag(6398368u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The taxonomy index retrieved from unescapedTaxonomyInternalName is " + taxFieldIndex);
		}
		else if (props.AfterProperties[((SPField)taxField).InternalName] != null)
		{
			if (taxField.IsKeyword && props.AfterProperties[((SPField)taxField).InternalName].ToString().Equals(";#"))
			{
				keywordsServerUpdate = true;
			}
			result = true;
			taxFieldIndex = ((SPField)taxField).InternalName;
			hiddenFieldIndex = hiddenField.InternalName;
			ULS.SendTraceTag(6398369u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The taxonomy index retrieved from InternalName is " + taxFieldIndex);
		}
		else
		{
			ULS.SendTraceTag(845376361u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "After Properties for taxonomy field not set for item updating/adding event");
		}
		if (props.AfterProperties[unescapedHiddenTextInternalName] != null)
		{
			result = true;
			hiddenFieldIndex = unescapedHiddenTextInternalName;
			if (string.IsNullOrEmpty(taxFieldIndex))
			{
				taxFieldIndex = unescapedTaxonomyInternalName;
			}
		}
		else if (props.AfterProperties[hiddenField.InternalName] != null)
		{
			result = true;
			hiddenFieldIndex = hiddenField.InternalName;
			if (string.IsNullOrEmpty(taxFieldIndex))
			{
				taxFieldIndex = ((SPField)taxField).InternalName;
			}
		}
		else
		{
			ULS.SendTraceTag(845376362u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "After Properties for taxonomy hidden field not set for item updating/adding event");
		}
		return result;
	}

	private static string GetValidatedSaveValue(TaxonomyField field, TaxonomyFieldValueCollection value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (TaxonomyFieldValue item in value)
		{
			if (!flag)
			{
				stringBuilder.Append(SPFieldMultiChoiceValue.Delimiter);
			}
			flag = false;
			stringBuilder.Append(GetValidatedSaveValue(field, item));
		}
		return stringBuilder.ToString();
	}

	private static string GetValidatedSaveValue(TaxonomyField field, TaxonomyFieldValue value)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(value.TermGuid))
		{
			return string.Empty;
		}
		try
		{
			result = field.ValidTaxonomyFieldValue(value);
		}
		catch (SPFieldValidationException)
		{
			int num = field.AddInvalidTermToHiddenList(value);
			if (num != -1)
			{
				value.WssId = num;
				try
				{
					result = field.ValidTaxonomyFieldValue(value);
				}
				catch (SPFieldValidationException)
				{
					ULS.SendTraceTag(845376363u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not retreive validated string for taxonomy value object");
				}
			}
		}
		return result;
	}

	private static string GetUnescapedInternalName(string internalName)
	{
		Regex regex = new Regex("_x([A-Fa-f0-9]{4}|[A-Fa-f0-9]{8})_");
		MatchCollection matchCollection = regex.Matches(internalName);
		foreach (Match item in matchCollection)
		{
			if (item.Success)
			{
				try
				{
					string newValue = char.ConvertFromUtf32(int.Parse(item.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture));
					internalName = internalName.Replace(item.Groups[0].Value, newValue);
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
		}
		return internalName;
	}

	private static bool UpdateSingleValueTaxColumn(TaxonomyField taxField, SPField hiddenField, SPItemEventProperties props, Hashtable catchAllFieldValues, string unescapedTaxonomyInternalName, string unescapedHiddenTextInternalName, out string taxonomyFieldAfterPropertyIndex, out string hiddenFieldAfterPropertyIndex, bool adding)
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		bool result = false;
		if (GetAfterPropertyIndices(taxField, hiddenField, props, unescapedTaxonomyInternalName, unescapedHiddenTextInternalName, out taxonomyFieldAfterPropertyIndex, out hiddenFieldAfterPropertyIndex, out var _))
		{
			result = true;
			string text = props.AfterProperties[taxonomyFieldAfterPropertyIndex] as string;
			string text2 = props.AfterProperties[hiddenFieldAfterPropertyIndex] as string;
			if (!string.IsNullOrEmpty(text2) && !text2.Contains("|") && !string.IsNullOrEmpty(text))
			{
				text2 = null;
			}
			bool flag = false;
			if (text2 != null)
			{
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)taxField);
				taxonomyFieldValue.PopulateFromLabelGuidPair(text2);
				try
				{
					if (!string.IsNullOrEmpty(text2))
					{
						new Guid(taxonomyFieldValue.TermGuid);
					}
					props.AfterProperties[taxonomyFieldAfterPropertyIndex] = GetValidatedSaveValue(taxField, taxonomyFieldValue);
					flag = true;
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1664563505u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The hidden text field had a bad value: " + text2);
				}
			}
			if (!flag)
			{
				if (text != null)
				{
					TaxonomyFieldValue taxonomyFieldValue2 = new TaxonomyFieldValue(text, taxField);
					props.AfterProperties[hiddenFieldAfterPropertyIndex] = taxonomyFieldValue2.ToString();
				}
				else if (props.AfterProperties[taxonomyFieldAfterPropertyIndex] != null)
				{
					int wssId = (int)props.AfterProperties[taxonomyFieldAfterPropertyIndex];
					TaxonomyFieldValue taxonomyFieldValue3 = new TaxonomyFieldValue((SPField)(object)taxField);
					taxonomyFieldValue3.WssId = wssId;
					TaxonomySession taxonomySession = new TaxonomySession(props.Web.Site);
					try
					{
						Term term = taxonomySession.GetTerm(new Guid(taxonomyFieldValue3.TermGuid));
						if (term != null)
						{
							taxonomyFieldValue3.Label = term.Name;
						}
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(2101514u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "TermGuid not formatted correctly: " + taxonomyFieldValue3.TermGuid);
					}
					props.AfterProperties[hiddenFieldAfterPropertyIndex] = taxonomyFieldValue3.ToString();
					props.AfterProperties[taxonomyFieldAfterPropertyIndex] = ((SPField)taxField).GetValidatedString((object)taxonomyFieldValue3);
				}
			}
			if (!string.IsNullOrEmpty((string)props.AfterProperties[taxonomyFieldAfterPropertyIndex]))
			{
				SPFieldLookupValue val = new SPFieldLookupValue((string)props.AfterProperties[taxonomyFieldAfterPropertyIndex]);
				catchAllFieldValues[val.LookupId] = val.LookupValue;
			}
		}
		else if (adding && !string.IsNullOrEmpty(((SPField)taxField).DefaultValue))
		{
			SPFieldLookupValue val2 = new SPFieldLookupValue(((SPField)taxField).DefaultValue);
			catchAllFieldValues[val2.LookupId] = val2.LookupValue;
			result = true;
		}
		return result;
	}

	private static bool UpdateMultipleValueTaxColumn(TaxonomyField taxField, SPField hiddenField, SPItemEventProperties props, Hashtable catchAllField, string unescapedTaxonomyInternalName, string unescapedHiddenTextInternalName, out string taxonomyFieldAfterPropertyIndex, out string hiddenFieldAfterPropertyIndex, out bool keywordsServerUpdate)
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		bool afterPropertyIndices = GetAfterPropertyIndices(taxField, hiddenField, props, unescapedTaxonomyInternalName, unescapedHiddenTextInternalName, out taxonomyFieldAfterPropertyIndex, out hiddenFieldAfterPropertyIndex, out keywordsServerUpdate);
		if (afterPropertyIndices)
		{
			string text = props.AfterProperties[hiddenFieldAfterPropertyIndex] as string;
			string text2 = props.AfterProperties[taxonomyFieldAfterPropertyIndex] as string;
			if (!string.IsNullOrEmpty(text) && !text.Contains("|") && !string.IsNullOrEmpty(text2))
			{
				text = null;
			}
			if (text != null)
			{
				TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)taxField);
				taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(text);
				TaxonomyFieldValueCollection taxonomyFieldValueCollection2 = new TaxonomyFieldValueCollection((SPField)(object)taxField);
				bool flag = false;
				foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
				{
					try
					{
						new Guid(item.TermGuid);
						taxonomyFieldValueCollection2.Add(item);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(1664563506u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The hidden text field had a bad value: " + text);
						flag = true;
					}
				}
				props.AfterProperties[taxonomyFieldAfterPropertyIndex] = GetValidatedSaveValue(taxField, taxonomyFieldValueCollection2);
				if (flag)
				{
					props.AfterProperties[hiddenFieldAfterPropertyIndex] = taxonomyFieldValueCollection2.ToString();
				}
			}
			else if (text2 != null)
			{
				TaxonomyFieldValueCollection taxonomyFieldValueCollection3 = new TaxonomyFieldValueCollection(text2, (SPField)(object)taxField);
				props.AfterProperties[hiddenFieldAfterPropertyIndex] = taxonomyFieldValueCollection3.ToString();
			}
			else if (taxField.IsKeyword)
			{
				props.AfterProperties[taxonomyFieldAfterPropertyIndex] = string.Empty;
			}
			SPFieldLookupValueCollection val = new SPFieldLookupValueCollection((string)props.AfterProperties[taxonomyFieldAfterPropertyIndex]);
			foreach (SPFieldLookupValue item2 in (List<SPFieldLookupValue>)(object)val)
			{
				catchAllField[item2.LookupId] = item2.LookupValue;
			}
		}
		return afterPropertyIndices;
	}

	internal static void AddToEmmKeywordsHash(string label, TaxonomySession session, Hashtable catchAllFieldUsedTerms, TaxonomyField keywordsField, Hashtable emmKeywords, Hashtable originalEmmKeywords, bool validate, ref bool keywordsAdded)
	{
		try
		{
			if (originalEmmKeywords.ContainsKey(label))
			{
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)keywordsField);
				taxonomyFieldValue.Label = label;
				taxonomyFieldValue.TermGuid = originalEmmKeywords[label] as string;
				taxonomyFieldValue = keywordsField.ValidateTaxonomyFieldValue(taxonomyFieldValue);
				catchAllFieldUsedTerms[taxonomyFieldValue.WssId] = taxonomyFieldValue.Label;
				emmKeywords[taxonomyFieldValue.WssId] = taxonomyFieldValue.ToString();
				return;
			}
			TermCollection terms = session.GetTerms(label, -2, defaultLabelOnly: false, StringMatchOption.ExactMatch, 50, trimUnavailable: true, trimDeprecated: true);
			if (terms.Count == 0)
			{
				if (validate)
				{
					if (session.DefaultKeywordsTermStore != null)
					{
						SPSite siteOrNull = session.Context.SiteOrNull;
						if (siteOrNull != null)
						{
							Term term = session.DefaultKeywordsTermStore.KeywordsTermSet.CreateTerm(label, session.DefaultKeywordsTermStore.WorkingLanguage);
							session.DefaultKeywordsTermStore.CommitAll();
							int num = TaxonomyField.AddTaxonomyGuidToWss(siteOrNull, term, isKeywordField: true);
							emmKeywords[num] = label + TaxonomyField.TaxonomyGuidLabelDelimiter + term.Id.ToString();
							catchAllFieldUsedTerms[num] = label;
							keywordsAdded = true;
						}
						else
						{
							ULS.SendTraceTag(1668165940u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "AddToEmmKeywordsHash:  AddTaxonomyGuidToWss() skipped because TaxonomySession was not constructed with an SPSite.");
						}
					}
				}
				else
				{
					emmKeywords.Add(Guid.NewGuid(), label + TaxonomyField.TaxonomyGuidLabelDelimiter + "22222222-2222-2222-2222-222222222222");
				}
				return;
			}
			bool flag = true;
			foreach (Term item in terms)
			{
				TaxonomyFieldValue taxonomyFieldValue2 = new TaxonomyFieldValue((SPField)(object)keywordsField);
				taxonomyFieldValue2.Label = item.GetDefaultLabel(item.TermStore.WorkingLanguage);
				taxonomyFieldValue2.TermGuid = item.Id.ToString();
				if (validate)
				{
					taxonomyFieldValue2 = keywordsField.ValidateTaxonomyFieldValue(taxonomyFieldValue2);
				}
				catchAllFieldUsedTerms[taxonomyFieldValue2.WssId] = taxonomyFieldValue2.Label;
				if (!flag)
				{
					continue;
				}
				flag = false;
				if (terms.Count > 1)
				{
					if (!validate)
					{
						emmKeywords.Add(Guid.NewGuid(), label + TaxonomyField.TaxonomyGuidLabelDelimiter + "11111111-1111-1111-1111-111111111111");
						break;
					}
					taxonomyFieldValue2 = keywordsField.GetUnvalidatedTaxonomyFieldValue(label);
				}
				emmKeywords[taxonomyFieldValue2.WssId] = taxonomyFieldValue2.ToString();
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(963210608u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Argument exception thrown while trying to add a WSS keyword to the EMM keyword hash");
		}
	}
}
