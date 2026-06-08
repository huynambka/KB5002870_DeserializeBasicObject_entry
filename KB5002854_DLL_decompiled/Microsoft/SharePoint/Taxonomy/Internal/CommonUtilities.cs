using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class CommonUtilities
{
	private const string XmlAttrCanToggleHidden = "CanToggleHidden";

	private const string XmlAttrValueTrue = "TRUE";

	private const string XmlAttrValueFalse = "FALSE";

	internal const char TaxonomyGuidLabelDelimiter = '|';

	internal const char TaxonomyMultipleTermDelimiter = ';';

	internal const char SynonymDelimiter = ';';

	internal const char SemicolonDelimiter = ';';

	internal const char PipeDelimiter = '|';

	internal const char SlashSeparator = '\\';

	internal const char PathDelimiter = ':';

	internal const char CustomSortOrderDelimiter = ':';

	internal const string ExternalXMLRoot = "TermStore";

	internal const string ValidatedId = "VI";

	internal const string InvalidId = "II";

	internal const int GuidByteCount = 16;

	internal static Guid AllPartitionsId = new Guid("920F3485-0C3A-4940-850B-AD4D8D97B536");

	internal static string LayoutsVersionUrl => "/" + RelativeLayoutsVersionUrl;

	internal static string RelativeLayoutsVersionUrl => SPUtility.ContextLayoutsFolder + "/";

	internal static string GetCurrentUserName()
	{
		string text = "";
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (current.User.Identity is IClaimsIdentity)
			{
				return SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(current.User.Identity);
			}
			return current.User.Identity.Name;
		}
		return WindowsIdentity.GetCurrent().Name;
	}

	internal static T GetFromUserProfileStorage<T>(string key) where T : class
	{
		return GetFromUserProfileStorage<T>(key, useCurrentWeb: false);
	}

	internal static T GetFromUserProfileStorage<T>(string key, bool useCurrentWeb) where T : class
	{
		SPWeb val = null;
		if (useCurrentWeb)
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
		}
		else
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			val = contextSite.RootWeb;
		}
		SPList siteUserInfoList = val.SiteUserInfoList;
		SPUser currentUser = val.CurrentUser;
		SPListItem itemById = siteUserInfoList.GetItemById(((SPMember)currentUser).ID);
		Hashtable properties = itemById.Properties;
		return properties[key] as T;
	}

	internal static void SaveToUserProfileStorage<T>(string key, T data) where T : class
	{
		SaveToUserProfileStorage(key, data, useCurrentWeb: false);
	}

	internal static void SaveToUserProfileStorage<T>(string key, T data, bool useCurrentWeb) where T : class
	{
		SPWeb val = null;
		if (useCurrentWeb)
		{
			val = SPControl.GetContextWeb(HttpContext.Current);
		}
		else
		{
			SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
			val = contextSite.RootWeb;
		}
		bool allowUnsafeUpdates = false;
		try
		{
			allowUnsafeUpdates = val.AllowUnsafeUpdates;
			val.AllowUnsafeUpdates = true;
			SPList siteUserInfoList = val.SiteUserInfoList;
			SPUser currentUser = val.CurrentUser;
			SPListItem itemById = siteUserInfoList.GetItemById(((SPMember)currentUser).ID);
			Hashtable properties = itemById.Properties;
			properties.Remove(key);
			properties.Add(key, data);
			((SPItem)itemById).Update();
		}
		finally
		{
			if (val != null)
			{
				val.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	internal static Collection<T> Clone<T>(Collection<T> collection)
	{
		if (collection == null)
		{
			return null;
		}
		Collection<T> collection2 = new Collection<T>();
		foreach (T item in collection)
		{
			collection2.Add(item);
		}
		return collection2;
	}

	internal static List<T> Clone<T>(List<T> list)
	{
		if (list == null)
		{
			return null;
		}
		List<T> list2 = new List<T>();
		foreach (T item in list)
		{
			list2.Add(item);
		}
		return list2;
	}

	internal static Dictionary<int, List<Guid>> Clone(Dictionary<int, List<Guid>> dictionary)
	{
		if (dictionary == null)
		{
			return null;
		}
		Dictionary<int, List<Guid>> dictionary2 = new Dictionary<int, List<Guid>>();
		foreach (KeyValuePair<int, List<Guid>> item in dictionary)
		{
			dictionary2[item.Key] = Clone(item.Value);
		}
		return dictionary2;
	}

	internal static int CombineHashCodes(int h1, int h2)
	{
		return ((h1 << 5) + h1) ^ h2;
	}

	internal static void ConfirmNotNull(object value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void ConfirmNotNull(Guid value, string parameterName)
	{
		if (Guid.Empty == value)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static void ConfirmNotNullOrEmpty(string value, string parameterName)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	internal static string GetListString<T>(ICollection<T> list, char separator)
	{
		if (list == null || list.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (T item in list)
		{
			if (!flag)
			{
				stringBuilder.Append(separator);
			}
			flag = false;
			stringBuilder.Append(item.ToString());
		}
		return stringBuilder.ToString();
	}

	internal static MemoryStream GetMemoryStream(Stream stream)
	{
		MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	internal static string GetDualTokenGuidString(Dictionary<Guid, List<Guid>> guids)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Guid key in guids.Keys)
		{
			stringBuilder.Append(key.ToString("D"));
			stringBuilder.Append('|');
			stringBuilder.Append(GetListString(guids[key], '|'));
			stringBuilder.Append('\\');
		}
		return stringBuilder.ToString();
	}

	internal static DateTime[] GetDateTimesFromXmlTicks(string dateTimes)
	{
		List<DateTime> list = new List<DateTime>();
		if (!string.IsNullOrEmpty(dateTimes))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(dateTimes));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (!string.IsNullOrEmpty(xmlTextReader.Value))
				{
					DateTime item;
					try
					{
						long ticks = long.Parse(xmlTextReader.Value, CultureInfo.InvariantCulture);
						item = new DateTime(ticks);
					}
					catch
					{
						item = DateTime.MinValue;
					}
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	internal static string GetListString<T>(ICollection<T> list)
	{
		return GetListString(list, '\\');
	}

	internal static ICollection<int> GetIdList(string idString)
	{
		return GetIdList(idString, '\\');
	}

	internal static ICollection<int> GetIdList(string idString, char separator)
	{
		if (string.IsNullOrEmpty(idString))
		{
			return null;
		}
		char[] separator2 = new char[1] { separator };
		string[] array = idString.Split(separator2, StringSplitOptions.RemoveEmptyEntries);
		List<int> list = new List<int>();
		string[] array2 = array;
		foreach (string s in array2)
		{
			list.Add(int.Parse(s, CultureInfo.InvariantCulture));
		}
		return list;
	}

	internal static Guid[] GetGuidsFromXml(string guids)
	{
		List<Guid> list = new List<Guid>();
		if (!string.IsNullOrEmpty(guids))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(guids));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (!string.IsNullOrEmpty(xmlTextReader.Value))
				{
					try
					{
						Guid item = new Guid(xmlTextReader.Value);
						list.Add(item);
					}
					catch (FormatException)
					{
					}
				}
			}
		}
		return list.ToArray();
	}

	internal static int[] GetIntsFromXml(string ints)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(ints))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(ints));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (!string.IsNullOrEmpty(xmlTextReader.Value))
				{
					try
					{
						list.Add(int.Parse(xmlTextReader.Value, CultureInfo.InvariantCulture));
					}
					catch (FormatException)
					{
					}
				}
			}
		}
		return list.ToArray();
	}

	internal static string SerializeToExternalFormat<T>(List<TermStore> termStores, List<T> itemList, int clientLcid, int termSetId, List<Guid> validatedGuids, List<Guid> invalidGuids, List<string> itemWssIds) where T : SharedItem
	{
		return SerializeToExternalFormat(termStores, itemList, clientLcid, termSetId, validatedGuids, invalidGuids, includeStartDocument: true, itemWssIds);
	}

	internal static string SerializeToExternalFormat<T>(List<TermStore> termStores, List<T> itemList, int clientLcid, int termSetId, List<Guid> validatedGuids, List<Guid> invalidGuids) where T : SharedItem
	{
		return SerializeToExternalFormat(termStores, itemList, clientLcid, termSetId, validatedGuids, invalidGuids, includeStartDocument: true, null);
	}

	internal static string SerializeToExternalFormat<T>(List<TermStore> termStores, List<T> itemList, int clientLcid, int termSetId, List<Guid> validatedGuids, List<Guid> invalidGuids, bool includeStartDocument, List<string> itemWssIds) where T : SharedItem
	{
		SerializationContext<T> context = new SerializationContext<T>(itemList);
		return SerializeToExternalFormat(termStores, context, clientLcid, termSetId, validatedGuids, invalidGuids, includeStartDocument, itemWssIds);
	}

	internal static string SerializeToExternalFormat<T>(List<TermStore> termStores, SerializationContext<T> context, int clientLcid, int termSetId, List<Guid> validatedGuids, List<Guid> invalidGuids, bool includeStartDocument) where T : SharedItem
	{
		return SerializeToExternalFormat(termStores, context, clientLcid, termSetId, validatedGuids, invalidGuids, includeStartDocument, null);
	}

	internal static string SerializeToExternalFormat<T>(List<TermStore> termStores, SerializationContext<T> context, int clientLcid, int termSetId, List<Guid> validatedGuids, List<Guid> invalidGuids, bool includeStartDocument, List<string> itemWssIds) where T : SharedItem
	{
		if (termStores.Count != context.Count || (itemWssIds != null && itemWssIds.Count != context.Count))
		{
			throw new ArgumentException(Resources.GetString("InvalidParameterObject"));
		}
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = !includeStartDocument;
		checked
		{
			using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
			if (includeStartDocument)
			{
				xmlWriter.WriteStartDocument();
			}
			xmlWriter.WriteStartElement("TermStore");
			if (context.IsForWholeTermSet)
			{
				if (context.ItemIdToOrder.Count > 0)
				{
					int num = 0;
					int num2 = 0;
					while (num2 < context.ItemIdToOrder.Count)
					{
						if (context.OrderToItemId.ContainsKey(num))
						{
							T val = context.ItemCollection[context.OrderToItemId[num]];
							val.SerializeToExternalFormat(xmlWriter, termStores[num2].ObjectManager, context, clientLcid, termSetId, itemWssIds?[num2]);
							num2++;
						}
						num++;
					}
				}
				else
				{
					Dictionary<int, T>.Enumerator enumerator = context.ItemCollection.GetEnumerator();
					int num3 = 0;
					while (enumerator.MoveNext())
					{
						T value = enumerator.Current.Value;
						value.SerializeToExternalFormat(xmlWriter, termStores[num3].ObjectManager, context, clientLcid, termSetId, itemWssIds?[num3]);
						num3++;
					}
				}
			}
			else
			{
				for (int i = 0; i < context.ItemList.Count; i++)
				{
					T val2 = context.ItemList[i];
					val2.SerializeToExternalFormat(xmlWriter, termStores[i].ObjectManager, context, clientLcid, termSetId, itemWssIds?[i]);
				}
			}
			if (validatedGuids != null && validatedGuids.Count > 0)
			{
				foreach (Guid validatedGuid in validatedGuids)
				{
					xmlWriter.WriteStartElement("VI");
					xmlWriter.WriteAttributeString("a9", XmlConvert.ToString(validatedGuid));
					xmlWriter.WriteEndElement();
				}
			}
			if (invalidGuids != null && invalidGuids.Count > 0)
			{
				foreach (Guid invalidGuid in invalidGuids)
				{
					xmlWriter.WriteStartElement("II");
					xmlWriter.WriteAttributeString("a9", XmlConvert.ToString(invalidGuid));
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
			xmlWriter.Flush();
			return stringBuilder.ToString();
		}
	}

	internal static string SerializeToExternalFormat<T>(List<TermStore> termStores, SerializationContext<T> context, int clientLcid, int termSetId, List<Guid> validatedGuids, List<Guid> invalidGuids) where T : SharedItem
	{
		return SerializeToExternalFormat(termStores, context, clientLcid, termSetId, validatedGuids, invalidGuids, includeStartDocument: true, null);
	}

	internal static Dictionary<string, string> JsonToDictionary(string source)
	{
		if (!string.IsNullOrWhiteSpace(source))
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<Dictionary<string, string>>(source);
		}
		return new Dictionary<string, string>();
	}

	internal static void GetValidatedTermIds(TaxonomySession session, List<TermStore> termStores, List<SharedTerm> sharedTerms, string termIds, List<Guid> validatedGuids, List<Guid> invalidGuids)
	{
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(termIds));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			if (string.IsNullOrEmpty(xmlTextReader.Value))
			{
				continue;
			}
			Guid guid;
			try
			{
				guid = new Guid(xmlTextReader.Value);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(926509670u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not parse Guid {0}", xmlTextReader.Value);
				continue;
			}
			catch (OverflowException)
			{
				ULS.SendTraceTag(926509671u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not parse Guid {0}", xmlTextReader.Value);
				continue;
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(926509672u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not parse Guid {0}", xmlTextReader.Value);
				continue;
			}
			Term term = null;
			foreach (TermStore termStore in session.TermStores)
			{
				term = termStore.GetTerm(guid);
				if (term == null)
				{
					continue;
				}
				if (term.IsDeprecated)
				{
					break;
				}
				validatedGuids.Add(guid);
				bool flag = true;
				foreach (SharedTerm sharedTerm in sharedTerms)
				{
					if (sharedTerm.UniqueId == guid)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					sharedTerms.Add(term.SharedTerm);
					termStores.Add(termStore);
				}
				break;
			}
			if (term == null || term.IsDeprecated)
			{
				invalidGuids.Add(guid);
			}
		}
	}

	internal static string GetCopiedName(string nameToCopy, List<string> existingNames)
	{
		string formattedString = Resources.GetFormattedString("CopyOfNameFirst", nameToCopy);
		string text = null;
		if (formattedString.Length > 255)
		{
			text = Resources.GetFormattedString("CopyOfNameFirst", "");
			string trimmedName = GetTrimmedName(nameToCopy, text);
			formattedString = Resources.GetFormattedString("CopyOfNameFirst", trimmedName);
		}
		int num = 1;
		bool flag = true;
		string text2 = null;
		while (flag)
		{
			flag = false;
			foreach (string existingName in existingNames)
			{
				if (existingName.Equals(formattedString, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				formattedString = Resources.GetFormattedString("CopyOfName", nameToCopy, num.ToString(CultureInfo.InvariantCulture));
				if (formattedString.Length > 255)
				{
					text2 = Resources.GetFormattedString("CopyOfName", "", num.ToString(CultureInfo.InvariantCulture));
					string trimmedName = GetTrimmedName(nameToCopy, text2);
					formattedString = Resources.GetFormattedString("CopyOfName", trimmedName, num.ToString(CultureInfo.InvariantCulture));
				}
				num = checked(num + 1);
			}
		}
		return formattedString;
	}

	private static string GetTrimmedName(string name, string placeholder)
	{
		string result = name;
		checked
		{
			int num = name.Length + placeholder.Length - 255;
			if (num > 0)
			{
				result = name.Remove(255 - placeholder.Length, num);
			}
			return result;
		}
	}

	internal static List<T> GetListWithoutDuplicates<T>(ICollection<T> inputList)
	{
		ConfirmNotNull(inputList, "inputList");
		Dictionary<T, bool> dictionary = new Dictionary<T, bool>(inputList.Count);
		List<T> list = new List<T>(inputList.Count);
		foreach (T input in inputList)
		{
			if (!dictionary.ContainsKey(input))
			{
				dictionary.Add(input, value: true);
				list.Add(input);
			}
		}
		return list;
	}

	internal static bool ContainsString(ICollection<string> stringList, string value, StringComparison comparisionOption)
	{
		ConfirmNotNull(stringList, "stringList");
		ConfirmNotNullOrEmpty(value, "value");
		bool result = false;
		foreach (string @string in stringList)
		{
			if (value.Equals(@string, comparisionOption))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal static string GetPSCredentialUserName(PSCredential credential)
	{
		ConfirmNotNull(credential, "credential");
		if (!credential.UserName.Contains("@"))
		{
			return credential.GetNetworkCredential().UserName;
		}
		return credential.UserName;
	}

	internal static List<Guid> GetCustomSortOrder(string customSortOrder)
	{
		List<Guid> list = null;
		if (!string.IsNullOrEmpty(customSortOrder))
		{
			string[] array = customSortOrder.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
			list = new List<Guid>(array.Length);
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				if (Guid.TryParse(array[i], out var result))
				{
					if (!list.Contains(result))
					{
						list.Add(result);
					}
				}
				else
				{
					ULS.SendTraceTag(1857754u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Custom sort order contains invalid Guid");
				}
			}
		}
		return list;
	}

	internal static List<Guid> MergeSortOrder(List<Guid> databaseOrderList, string customSortOrder)
	{
		ConfirmNotNull(customSortOrder, "customSortOrder");
		Dictionary<Guid, KeyValuePair<int, bool>> dictionary = new Dictionary<Guid, KeyValuePair<int, bool>>();
		string[] array = customSortOrder.Split(':');
		int num = 0;
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					dictionary.Add(new Guid(array[i]), new KeyValuePair<int, bool>(num++, value: false));
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1647802984u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Custom sort order contains invalid Guid");
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1647802985u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Custom sort order contains duplicate Guid");
				}
			}
			foreach (Guid databaseOrder in databaseOrderList)
			{
				if (dictionary.ContainsKey(databaseOrder))
				{
					dictionary[databaseOrder] = new KeyValuePair<int, bool>(dictionary[databaseOrder].Key, value: true);
				}
				else
				{
					dictionary.Add(databaseOrder, new KeyValuePair<int, bool>(num++, value: true));
				}
			}
			SortedList<int, Guid> sortedList = new SortedList<int, Guid>(dictionary.Count);
			foreach (KeyValuePair<Guid, KeyValuePair<int, bool>> item in dictionary)
			{
				if (item.Value.Value)
				{
					sortedList.Add(item.Value.Key, item.Key);
				}
			}
			return new List<Guid>(sortedList.Values);
		}
	}

	internal static string ConvertToTermSetDBName(int lcid, string termSetName)
	{
		return lcid.ToString(CultureInfo.InvariantCulture) + '|' + termSetName;
	}

	internal static bool SplitTermsString(string termsString, bool isUseCommaAsDelimiter, out string[] terms)
	{
		char[] separator = new char[1] { ';' };
		char[] array = new char[2] { '"', '＂' };
		string text = new string(array);
		terms = termsString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (!isUseCommaAsDelimiter)
		{
			return true;
		}
		string text2 = TaxonomyField.INVALID_GUID.ToString();
		List<string> list = new List<string>();
		string[] array2 = terms;
		checked
		{
			foreach (string text3 in array2)
			{
				string[] array3 = text3.Split('|');
				if (array3.Length < 2 || string.IsNullOrEmpty(array3[0]))
				{
					ULS.SendTraceTag(1702179892u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Missing delimiter or empty term in result string: " + termsString);
					return false;
				}
				string text4 = array3[0];
				string text5 = array3[array3.Length - 1];
				if (text5 != text2 && text5 != "11111111-1111-1111-1111-111111111111")
				{
					list.Add(text3);
					continue;
				}
				int j = 0;
				int startIndex = 0;
				for (; j < text4.Length; j++)
				{
					if (text.IndexOf(text4[j]) != -1)
					{
						if (j + 1 < text4.Length)
						{
							j = text4.IndexOfAny(array, j + 1);
							if (j == -1)
							{
								j = text4.Length - 1;
							}
						}
					}
					else if (text4[j] == ',')
					{
						AddTrimmedSubstringToList(list, text4, startIndex, j, text5);
						startIndex = j + 1;
					}
				}
				AddTrimmedSubstringToList(list, text4, startIndex, j, text5);
			}
			terms = list.ToArray();
			return true;
		}
	}

	private static void AddTrimmedSubstringToList(List<string> terms, string term, int startIndex, int endIndex, string guid)
	{
		char[] array = new char[2] { '"', '＂' };
		string text = new string(array);
		checked
		{
			if (endIndex > startIndex)
			{
				string text2 = term.Substring(startIndex, endIndex - startIndex).Trim();
				while (text2.Length >= 2 && text.IndexOf(text2[0]) != -1 && text.IndexOf(text2[text2.Length - 1]) != -1)
				{
					text2 = text2.Trim(array).Trim();
				}
				if (!string.IsNullOrEmpty(text2))
				{
					terms.Add(text2 + '|' + guid);
				}
			}
		}
	}

	internal static XmlDocument LoadXml(string xml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		if (!string.IsNullOrEmpty(xml))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return xmlDocument;
	}

	internal static void SetCanToggleHidden(SPField field, bool canToggleHidden)
	{
		ULS.SendTraceTag(2418076u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Begin TaxonomyFeatureReceiver.SetCanToggleHidden: field = {0} ({1}), canToggleHidden = {2}", field.Title, field.Id.ToString(), canToggleHidden);
		string schemaXml = field.SchemaXml;
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(schemaXml);
				using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				stringReader = null;
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			finally
			{
				stringReader?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2418077u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "XmlDocument.LoadXml threw.  Removing control characters.  Exception: " + ex.ToString());
			StringReader stringReader2 = null;
			try
			{
				stringReader2 = new StringReader(SPStringUtility.RemoveControlChars(schemaXml));
				using XmlTextReader xmlTextReader2 = new XmlTextReader(stringReader2);
				stringReader2 = null;
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader2);
			}
			finally
			{
				stringReader2?.Dispose();
			}
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlAttributeCollection attributes = documentElement.Attributes;
		XmlNode namedItem = attributes.GetNamedItem("CanToggleHidden");
		bool flag = false;
		if (namedItem == null)
		{
			ULS.SendTraceTag(2418078u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyFeatureReceiver.SetCanToggleHidden: CanToggleHidden is currently not set.");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("CanToggleHidden");
			xmlAttribute.Value = (canToggleHidden ? "TRUE" : "FALSE");
			attributes.SetNamedItem(xmlAttribute);
			flag = true;
		}
		else if (!field.CanToggleHidden.Equals(canToggleHidden))
		{
			ULS.SendTraceTag(2418079u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyFeatureReceiver.SetCanToggleHidden: CanToggleHidden is currently set to '{0}'. Updating.", namedItem.Value);
			namedItem.Value = (canToggleHidden ? "TRUE" : "FALSE");
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(2418080u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyFeatureReceiver.SetCanToggleHidden: field = {0} ({1}), canToggleHidden is already = {2}.  No update required.", field.Title, field.Id.ToString(), canToggleHidden);
		}
		if (flag)
		{
			bool flag2 = field.Sealed;
			field.PushChangesToLists = true;
			if (flag2)
			{
				field.Sealed = false;
			}
			field.SchemaXml = xmlDocument.OuterXml;
			field.Update(true);
			if (flag2)
			{
				field.Sealed = true;
			}
		}
		ULS.SendTraceTag(2418081u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "End TaxonomyFeatureReceiver.SetCanToggleHidden: field = {0} ({1}), canToggleHidden = {2}", field.Title, field.Id.ToString(), canToggleHidden);
	}

	internal static void RunCsomQueryWithRetries(Action codeToRunWithRetries, int maxAttempts)
	{
		if (maxAttempts < 1)
		{
			throw new ArgumentOutOfRangeException("maxAttempts");
		}
		int num = 1;
		while (num <= maxAttempts)
		{
			try
			{
				codeToRunWithRetries();
				break;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22639956u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Exception occurred when run the csom query. Attempt times: {0}, exception: {1}", num, ex.ToString());
				if ((ex is WebException || ex is ServerException) && checked(num++) < maxAttempts)
				{
					ULS.SendTraceTag(22639957u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Monitorable, "Get WebException or ServerException. Will retry.");
					Thread.Sleep(5000);
					continue;
				}
				throw;
			}
		}
	}
}
