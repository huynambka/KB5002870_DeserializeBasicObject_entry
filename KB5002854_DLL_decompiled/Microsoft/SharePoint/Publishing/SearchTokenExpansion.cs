using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SearchTokenExpansion
{
	private const char TOKENSEPARATOR = '.';

	internal static readonly Regex TokenReplaceRegex = new Regex("\\{[^\\{]*?\\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static readonly Guid SPContextFallbackKillSwitch = new Guid("D49FAC5F-7615-461B-A1FF-3EE614D954E2");

	internal static void UpdateBoundVariableValues(QueryProperties properties, SearchTokenExpansionContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.GetSPContext() == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> property in properties)
		{
			if (!property.Key.Equals("Scope", StringComparison.OrdinalIgnoreCase) && !property.Key.Equals("RecsUrl", StringComparison.OrdinalIgnoreCase) && !property.Key.Equals("Tag", StringComparison.OrdinalIgnoreCase) && !property.Key.Equals("ContentTypeId", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text = property.Value as string;
			if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("{", StringComparison.Ordinal) && text.EndsWith("}", StringComparison.Ordinal))
			{
				text = text.Substring(1, checked(text.Length - 2));
				object tokenValue = GetTokenValue(text, context);
				dictionary.Add(property.Key, tokenValue);
			}
			else
			{
				if (string.IsNullOrWhiteSpace(text) || !text.Contains("{") || !text.Contains("}"))
				{
					continue;
				}
				Dictionary<string, bool> templateParameters = QueryTemplateHelper.GetTemplateParameters(text, (List<string>)null);
				foreach (string key in templateParameters.Keys)
				{
					object tokenValue2 = GetTokenValue(key, context);
					if (tokenValue2 != null && tokenValue2 is string newValue)
					{
						text = text.Replace("{" + key + "}", newValue);
					}
				}
				dictionary.Add(property.Key, text);
			}
		}
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			properties._Properties.InternalSet(item.Key, item.Value);
		}
	}

	internal static Dictionary<string, object> GetTokenValues(IEnumerable<string> tokens, SearchTokenExpansionContext context)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (string token in tokens)
		{
			if (!dictionary.ContainsKey(token))
			{
				dictionary.Add(token, GetTokenValue(token, context));
			}
		}
		return dictionary;
	}

	internal static object GetTokenValue(string token, SearchTokenExpansionContext context)
	{
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected O, but got Unknown
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected O, but got Unknown
		object obj = null;
		bool flag = true;
		Term term = context.Term;
		IDisposable disposable = null;
		if (term != null)
		{
			disposable = term.TermStore.BeginReaderElevation();
		}
		try
		{
			if (token.StartsWith("TODAY+", StringComparison.OrdinalIgnoreCase) || token.StartsWith("TODAY-", StringComparison.OrdinalIgnoreCase))
			{
				obj = GetDateValue(DateTime.UtcNow, token);
			}
			else if (token.StartsWith("TODAYLOCAL+", StringComparison.OrdinalIgnoreCase) || token.StartsWith("TODAYLOCAL-", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(8759115u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Parsing TODAYLOCAL+/- tag: timezone is {0}", (context.TimeZone != null) ? Convert.ToString(context.TimeZone.ID) : "UTC");
				obj = ((context.TimeZone != null) ? GetDateValue(context.TimeZone.UTCToLocalTime(DateTime.UtcNow), token) : GetDateValue(DateTime.UtcNow, token));
			}
			else
			{
				string[] array = token.Split('.');
				if (array[0].Trim().Substring(0, 1) == "\\")
				{
					flag = false;
					array[0] = array[0].Trim().Substring(1);
				}
				switch (array[0].ToUpper(CultureInfo.InvariantCulture).Trim())
				{
				case "SITE":
				case "WEB":
				{
					ICachedArea cachedArea = null;
					try
					{
						if (!SPKillSwitch.IsActivated(SPContextFallbackKillSwitch, "1/12/2017", "SPContextFallbackKillswitch"))
						{
							if (CacheManagerUtils.SPContext != null && CacheManagerUtils.SPContext.Site != null)
							{
								cachedArea = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(context.GetSPContext().Web));
							}
							else if (context.SiteId != Guid.Empty && context.WebId != Guid.Empty)
							{
								SPSite val = new SPSite(context.SiteId);
								try
								{
									cachedArea = CacheManagerFactory.GetManager(val).ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(context.GetSPContext().Web));
								}
								finally
								{
									((IDisposable)val)?.Dispose();
								}
							}
						}
						else
						{
							cachedArea = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(context.GetSPContext().Web));
						}
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(2429794u, ULSCat.msoulscat_CMS_Publishing, ex, "Failed to get the ICachedArea object.");
					}
					if (cachedArea != null)
					{
						obj = GetWebProperty(cachedArea, array, context);
					}
					break;
				}
				case "SITECOLLECTION":
				case "ROOTWEB":
				case "ROOTSITE":
				{
					ICachedArea cachedArea2 = null;
					try
					{
						if (!SPKillSwitch.IsActivated(SPContextFallbackKillSwitch, "1/12/2017", "SPContextFallbackKillswitch"))
						{
							if (CacheManagerUtils.SPContext != null && CacheManagerUtils.SPContext.Site != null)
							{
								cachedArea2 = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.RootArea;
							}
							else if (context.SiteId != Guid.Empty && context.WebId != Guid.Empty)
							{
								SPSite val2 = new SPSite(context.SiteId);
								try
								{
									cachedArea2 = CacheManagerFactory.GetManager(val2).ObjectFactory.RootArea;
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							}
						}
						else
						{
							cachedArea2 = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.RootArea;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(2429795u, ULSCat.msoulscat_CMS_Publishing, ex2, "Failed to get the ICachedArea object.");
					}
					if (cachedArea2 != null)
					{
						obj = GetWebProperty(cachedArea2, array, context);
					}
					break;
				}
				case "LIST":
					obj = GetListProperty(context, array);
					break;
				case "PAGE":
				case "ITEM":
				case "LISTITEM":
					obj = GetItemProperty(context, array);
					break;
				case "TERM":
				case "TOPIC":
					obj = ((!IsSPFSKU()) ? GetTermProperty(context.Term, array) : null);
					break;
				case "TERMSET":
					if (context.Term != null)
					{
						obj = ((!IsSPFSKU()) ? GetTermSetProperty(context.Term.TermSet, array) : null);
					}
					break;
				case "USER":
					if (context.GetSPContext() != null && context.GetSPContext().Web != null)
					{
						obj = GetUserProperty(context.GetSPContext().Web.CurrentUser, array);
					}
					break;
				case "URLTOKEN":
					if (HttpContext.Current != null && !string.IsNullOrEmpty(context.Url))
					{
						obj = GetUrlProperty(context.GetSPContext().Site.MakeFullUrl(context.Url), array);
					}
					break;
				case "QUERYSTRING":
					obj = GetQueryStringProperty(array, context.Url);
					break;
				case "REQUEST":
					obj = GetRequestProperty(array);
					break;
				case "CURRENTDISPLAYLANGUAGE":
					obj = Thread.CurrentThread.CurrentUICulture.Name;
					break;
				case "CURRENTDISPLAYLCID":
					obj = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
					break;
				case "TODAY":
					obj = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
					break;
				case "TODAYLOCAL":
					ULS.SendTraceTag(8759116u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Parsing TODAYLOCAL tag: timezone is {0}", (context.TimeZone != null) ? Convert.ToString(context.TimeZone.ID) : "UTC");
					obj = ((context.TimeZone != null) ? context.TimeZone.UTCToLocalTime(DateTime.UtcNow) : DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
					break;
				case "INDEX":
					obj = GetRandomStringToken();
					break;
				}
			}
			if (flag && obj != null && !token.Equals("ListItem.Keyphrases", StringComparison.OrdinalIgnoreCase))
			{
				if (obj is string input)
				{
					obj = QuoteStringIfNeeded(input);
				}
				if (obj is List<string> { Count: >0 } list)
				{
					List<string> list2 = new List<string>();
					foreach (string item in list)
					{
						list2.Add(QuoteStringIfNeeded(item));
					}
					obj = list2;
				}
			}
		}
		finally
		{
			disposable?.Dispose();
		}
		return obj;
	}

	private static string QuoteStringIfNeeded(string input)
	{
		string result = input;
		char[] anyOf = new char[7] { ' ', '(', ')', ':', '<', '>', '=' };
		if (input != null && input.IndexOfAny(anyOf) != -1 && (!input.StartsWith("\"", StringComparison.OrdinalIgnoreCase) || !input.EndsWith("\"", StringComparison.OrdinalIgnoreCase)))
		{
			result = "\"" + input + "\"";
		}
		return result;
	}

	private static string GetDateValue(DateTime refTime, string date)
	{
		char[] trimChars = new char[4] { '[', ']', '{', '}' };
		date = date.Trim(trimChars).Trim();
		int dateOffsetValue = GetDateOffsetValue(date);
		string s = date.Substring(dateOffsetValue);
		int result = 0;
		if (int.TryParse(s, out result))
		{
			return refTime.AddDays(result).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		}
		return refTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	}

	private static int GetDateOffsetValue(string date)
	{
		int num = date.IndexOf("+", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return date.IndexOf("-", StringComparison.OrdinalIgnoreCase);
		}
		return num;
	}

	private static string GetTermProperty(Term term, string[] matchSegments)
	{
		if (term != null)
		{
			if (matchSegments.Length == 1)
			{
				return "#0" + term.Id.ToString();
			}
			switch (matchSegments[1].ToUpper(CultureInfo.InvariantCulture))
			{
			case "NAME":
				return term.Name;
			case "ID":
			case "IDNOCHILDREN":
				return "#0" + term.Id.ToString();
			case "IDWITHCHILDREN":
				return "#" + term.Id.ToString();
			default:
				if (term.LocalCustomProperties.ContainsKey(matchSegments[1]))
				{
					return term.LocalCustomProperties[matchSegments[1]];
				}
				if (term.CustomProperties.ContainsKey(matchSegments[1]))
				{
					return term.CustomProperties[matchSegments[1]];
				}
				return null;
			}
		}
		return null;
	}

	private static string GetTermSetProperty(TermSet termset, string[] matchSegments)
	{
		if (termset != null)
		{
			if (matchSegments.Length > 1)
			{
				switch (matchSegments[1].ToUpper(CultureInfo.InvariantCulture).Trim())
				{
				case "NAME":
					return termset.Name;
				case "ID":
					return termset.Id.ToString();
				default:
					if (termset.CustomProperties.ContainsKey(matchSegments[1]))
					{
						return termset.CustomProperties[matchSegments[1]];
					}
					return null;
				}
			}
			return termset.Id.ToString();
		}
		return null;
	}

	internal static bool IsSPFSKU()
	{
		if (object.Equals(SetupLicensing.DominantInstalledProduct, SetupLicensingConstants.Acid.Wss))
		{
			return true;
		}
		return false;
	}

	private static object GetUserProperty(SPUser user, string[] matchSegments)
	{
		if (user == null)
		{
			return null;
		}
		if (matchSegments.Length > 1)
		{
			switch (matchSegments[1].ToUpper(CultureInfo.InvariantCulture).Trim())
			{
			case "NAME":
				return ((SPPrincipal)user).Name;
			case "LOGIN":
			case "LOGINNAME":
				return ((SPPrincipal)user).LoginName;
			case "ENCODEDLOGIN":
			case "ENCODEDLOGINNAME":
				return GetEncodedToken(((SPPrincipal)user).LoginName);
			case "ENCODEDACCOUNTNAME":
				return GetEncodedToken(SafeGetUserPropertyInner(new string[2]
				{
					matchSegments[0],
					"AccountName"
				}) as string);
			case "EMAIL":
				return user.Email;
			case "SID":
				return user.Sid;
			case "PREFERREDCONTENTLANGUAGE":
				if (user.LanguageSettings != null && ((SPBaseCollection)user.LanguageSettings.PreferredContentLanguages).Count > 0)
				{
					return user.LanguageSettings.PreferredContentLanguages[0].LCID.ToString(CultureInfo.InvariantCulture);
				}
				return null;
			case "PREFERREDDISPLAYLANGUAGE":
				if (user.LanguageSettings != null && ((SPBaseCollection)user.LanguageSettings.PreferredDisplayLanguages).Count > 0)
				{
					return user.LanguageSettings.PreferredDisplayLanguages[0].LCID.ToString(CultureInfo.InvariantCulture);
				}
				return null;
			case "LCID":
				if (user.RegionalSettings != null)
				{
					return user.RegionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture);
				}
				return null;
			default:
				return SafeGetUserPropertyInner(matchSegments);
			}
		}
		return ((SPPrincipal)user).Name;
	}

	private static object SafeGetUserPropertyInner(string[] matchSegments)
	{
		try
		{
			if (IsSPFSKU())
			{
				return null;
			}
			return GetUserPropertyInner(matchSegments);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(820181u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Failed to get user property from profile service.\n Segments: {0}.\n Details: {1}", new object[2] { matchSegments, ex }));
			return null;
		}
	}

	private static object GetEncodedToken(string token)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			return token;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(token);
		return string.Concat(bytes.Select((byte b) => b.ToString("X2", CultureInfo.InvariantCulture)));
	}

	private static object GetRandomStringToken()
	{
		return Guid.NewGuid().ToString("N");
	}

	private static object GetUserPropertyInner(string[] matchSegments)
	{
		UserProfileManager userProfileManager = ProfileLoader.GetProfileLoader().GetUserProfileManager();
		UserProfile userProfile = userProfileManager.GetUserProfile(bCreateIfNotExist: false);
		checked
		{
			if (userProfile != null)
			{
				try
				{
					ProfileSubtypeProperty propertyByName = userProfile.Properties.GetPropertyByName(matchSegments[1]);
					if (propertyByName.CoreProperty.IsTaxonomic)
					{
						Term[] taxonomyTerms = userProfile.GetProfileValueCollection(matchSegments[1]).GetTaxonomyTerms();
						string[] array = new string[matchSegments.Length - 1];
						for (int i = 1; i < matchSegments.Length; i++)
						{
							array[i - 1] = matchSegments[i];
						}
						List<string> list = new List<string>();
						Term[] array2 = taxonomyTerms;
						foreach (Term term in array2)
						{
							string termProperty = GetTermProperty(term, array);
							if (termProperty != null)
							{
								list.Add(termProperty);
							}
						}
						return list;
					}
				}
				catch (ArgumentException)
				{
				}
				catch (IndexOutOfRangeException)
				{
				}
				return userProfile[matchSegments[1]].Value?.ToString();
			}
			return null;
		}
	}

	private static string GetListProperty(SearchTokenExpansionContext context, string[] matchSegments)
	{
		try
		{
			if (context.List == null)
			{
				return null;
			}
			if (matchSegments.Length > 1)
			{
				switch (matchSegments[1].ToUpper(CultureInfo.InvariantCulture).Trim())
				{
				case "URL":
					return UrlUtility.EnsureTrailingSlash(context.GetSPContext().Web.Url) + context.List.RootFolder.Url;
				case "EXACTURL":
					return UrlUtility.EnsureTrailingSlash(context.GetSPContext().Web.Url) + context.List.RootFolder.Url;
				case "SERVERRELATIVEURL":
					return context.List.RootFolder.ServerRelativeUrl;
				case "TITLE":
					return context.List.Title;
				case "ID":
					return context.List.ID.ToString();
				default:
					if (context.List.RootFolder.Properties.ContainsKey(matchSegments[1]))
					{
						return context.List.RootFolder.Properties[matchSegments[1]].ToString();
					}
					return null;
				}
			}
			return UrlUtility.EnsureTrailingSlash(context.GetSPContext().Web.Url) + context.List.RootFolder.Url;
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	private static string GetListItemUrl(SearchTokenExpansionContext context)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		SPListItem listItem = context.ListItem;
		string url = listItem.ParentList.ParentWeb.Url;
		Term term = context.Term;
		if (term != null)
		{
			NavigationTerm navigationTermFromTargetUrlGuids = TaxonomyNavigation.GetNavigationTermFromTargetUrlGuids(listItem.Web, term.TermStore.Id, term.TermSet.Id, term.Id, includeInheritedSettings: true, enableExclusions: true);
			if (navigationTermFromTargetUrlGuids != null)
			{
				return SPUtility.ConcatUrls(url, navigationTermFromTargetUrlGuids.GetWebRelativeFriendlyUrl());
			}
		}
		if ((int)listItem.FileSystemObjectType == 0 && listItem.File == null)
		{
			string text = string.Empty;
			if (listItem.ContentType != null)
			{
				text = listItem.ContentType.DisplayFormUrl;
			}
			if (string.IsNullOrEmpty(text) && listItem.ParentList != null && listItem.ParentList.Forms[(PAGETYPE)4] != null)
			{
				text = listItem.ParentList.Forms[(PAGETYPE)4].Url;
			}
			if (!string.IsNullOrEmpty(text))
			{
				bool flag = text.StartsWith("_layouts/", StringComparison.CurrentCultureIgnoreCase);
				text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}?ID={2}", new object[3]
				{
					url,
					text,
					((SPItem)listItem).ID
				});
				if (flag)
				{
					text = string.Format(CultureInfo.InvariantCulture, "{0}&List={1}", new object[2]
					{
						text,
						SPEncode.UrlEncode(string.Concat(listItem.ParentList.ID))
					});
				}
			}
			else
			{
				text = UrlUtility.EnsureTrailingSlash(url) + listItem.Url;
			}
			return text;
		}
		return UrlUtility.EnsureTrailingSlash(url) + listItem.Url;
	}

	private static object GetItemProperty(SearchTokenExpansionContext context, string[] matchSegments)
	{
		SPListItem listItem = context.ListItem;
		if (listItem == null)
		{
			return null;
		}
		if (matchSegments.Length > 1)
		{
			switch (matchSegments[1].ToUpper(CultureInfo.InvariantCulture).Trim())
			{
			case "SHAREPOINTURL":
				return UrlUtility.EnsureTrailingSlash(context.GetSPContext().Web.Url) + listItem.Url;
			case "URL":
				return GetListItemUrl(context);
			case "QUOTEDURL":
				return "\"" + GetListItemUrl(context) + "\"";
			case "SERVERRELATIVEURL":
				return listItem.Url;
			case "KEYPHRASES":
			{
				string[] array = KeyphraseUtility.ExtractKeywords(listItem);
				if (array.Length == 0)
				{
					return string.Empty;
				}
				return string.Format(CultureInfo.InvariantCulture, "({0})", new object[1] { string.Join(" OR ", array) });
			}
			default:
				try
				{
					SPField field = null;
					if (((SPItem)listItem).Fields.ContainsField(matchSegments[1]))
					{
						field = ((SPItem)listItem).Fields.GetField(matchSegments[1]);
					}
					else if (((SPItem)listItem).Fields.ContainsFieldWithStaticName(matchSegments[1]))
					{
						field = ((SPItem)listItem).Fields.TryGetFieldByStaticName(matchSegments[1]);
					}
					return GetItemFieldValue(listItem, field, matchSegments);
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
		}
		return GetListItemUrl(context);
	}

	private static object GetItemFieldValue(SPListItem listItem, SPField field, string[] matchSegments)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (listItem == null || field == null)
		{
			return null;
		}
		if (matchSegments.Length > 1)
		{
			try
			{
				object obj = ((SPItem)listItem)[matchSegments[1]];
				SPFieldType type = field.Type;
				if ((int)type == 0 || (int)type == 11)
				{
					return GetCustomFieldValue(listItem, field, obj, matchSegments);
				}
				return field.GetFieldValueAsText(obj);
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		return null;
	}

	private static object GetCustomFieldValue(SPListItem listItem, SPField field, object fieldValue, string[] matchSegments)
	{
		if (listItem == null || field == null || matchSegments == null || fieldValue == null)
		{
			return null;
		}
		switch (field.TypeAsString)
		{
		case "PublishingCatalogSourceFieldType":
		case "URL":
		{
			SPFieldUrlValue val = (SPFieldUrlValue)((fieldValue is SPFieldUrlValue) ? fieldValue : null);
			if (val != null)
			{
				return val.Url;
			}
			return fieldValue.ToString();
		}
		case "TaxonomyFieldType":
		{
			TaxonomyField taxonomyField2 = field as TaxonomyField;
			if (fieldValue is TaxonomyFieldValue fieldValue2)
			{
				return GetTaxonomyFieldValue(fieldValue2, taxonomyField2.TermSetId, isKeywords: false, field.ParentList.ParentWeb.Site, matchSegments);
			}
			return null;
		}
		case "TaxonomyFieldTypeMulti":
		{
			TaxonomyField taxonomyField = field as TaxonomyField;
			if (fieldValue is TaxonomyFieldValueCollection taxonomyFieldValueCollection)
			{
				List<string> list = new List<string>();
				{
					foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
					{
						string taxonomyFieldValue = GetTaxonomyFieldValue(item, taxonomyField.TermSetId, taxonomyField.IsKeyword, field.ParentList.ParentWeb.Site, matchSegments);
						if (taxonomyFieldValue != null)
						{
							list.Add(taxonomyFieldValue);
						}
					}
					return list;
				}
			}
			return null;
		}
		default:
			return field.GetFieldValueAsText(fieldValue);
		}
	}

	private static string GetTaxonomyFieldValue(TaxonomyFieldValue fieldValue, Guid termSetId, bool isKeywords, SPSite site, string[] matchSegments)
	{
		TaxonomySession taxonomySession = new TaxonomySession(site);
		Guid termId = new Guid(fieldValue.TermGuid);
		Term term = taxonomySession.GetTerm(termId);
		Term term2 = term;
		if (term.TermSet.Id != termSetId && !isKeywords)
		{
			term2 = taxonomySession.TermStores[term.TermStore.Id].GetTermSet(termSetId).GetTerm(termId);
		}
		checked
		{
			string[] array = new string[matchSegments.Length - 1];
			for (int i = 1; i < matchSegments.Length; i++)
			{
				array[i - 1] = matchSegments[i];
			}
			return GetTermProperty(term2, array);
		}
	}

	private static string GetWebProperty(ICachedArea cachedArea, string[] matchSegments, SearchTokenExpansionContext context)
	{
		if (matchSegments.Length > 1)
		{
			switch (matchSegments[1].ToUpper(CultureInfo.InvariantCulture).Trim())
			{
			case "URL":
				return context.GetSPContext().Site.MakeFullUrl(cachedArea.Url);
			case "EXACTURL":
				return UrlUtility.EnsureTrailingSlash(context.GetSPContext().Site.MakeFullUrl(cachedArea.Url));
			case "SERVERRELATIVEURL":
				return cachedArea.Url;
			case "ID":
				return cachedArea.UniqueId.ToString();
			case "LCID":
				return cachedArea.LocaleLcid.ToString(CultureInfo.InvariantCulture);
			case "LOCALE":
				return cachedArea.Locale;
			default:
				if (cachedArea.Properties.ContainsKey(matchSegments[1]))
				{
					return cachedArea.Properties[matchSegments[1]].ToString();
				}
				return null;
			}
		}
		return context.GetSPContext().Site.MakeFullUrl(cachedArea.Url);
	}

	private static string GetUrlProperty(string url, string[] matchSegments)
	{
		int result = 1;
		if (matchSegments.Length > 1 && !int.TryParse(matchSegments[1], out result))
		{
			return null;
		}
		Uri uri = new Uri(url);
		if (result < 1 || result > uri.Segments.Length)
		{
			return null;
		}
		string text = uri.Segments[checked(uri.Segments.Length - 1 - result + 1)].Trim('/');
		if (!string.IsNullOrEmpty(text))
		{
			return HttpUtility.UrlDecode(text);
		}
		return string.Empty;
	}

	private static string GetQueryStringProperty(string[] matchSegments, string originalPath)
	{
		string text = "";
		checked
		{
			if (matchSegments.Length > 1)
			{
				string text2 = matchSegments[1].Trim();
				for (int i = 2; i < matchSegments.Length; i++)
				{
					text2 = text2 + "." + matchSegments[i].Trim();
				}
				if (originalPath != null)
				{
					int num = originalPath.IndexOf('?');
					if (num >= 0)
					{
						string text3 = ((num < originalPath.Length - 1) ? originalPath.Substring(num + 1) : string.Empty);
						int num2 = text3.IndexOf('#');
						if (num2 >= 0)
						{
							text3 = text3.Substring(0, num2);
						}
						text = HttpUtility.ParseQueryString(text3)[text2];
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = null;
			}
			return text;
		}
	}

	private static string GetRequestProperty(string[] matchSegments)
	{
		string text = "";
		if (matchSegments.Length > 1)
		{
			string text2 = matchSegments[1].Trim();
			for (int i = 2; i < matchSegments.Length; i = checked(i + 1))
			{
				text2 = text2 + "." + matchSegments[i];
			}
			if (HttpContext.Current != null)
			{
				text = HttpContext.Current.Request[text2];
			}
			else
			{
				ULS.SendTraceTag(20324823u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "HttpContext.Current is null. Unable to extract request property");
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = null;
		}
		return text;
	}
}
