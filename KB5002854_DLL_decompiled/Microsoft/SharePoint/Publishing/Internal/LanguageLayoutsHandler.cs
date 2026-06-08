using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class LanguageLayoutsHandler
{
	internal const string RegisteredLanguagesKey = "vti_cmslayoutlanguages";

	internal const char LanguageSeparator = ';';

	private readonly SPWeb rootWeb;

	internal LanguageLayoutsHandler(SPWeb rootWeb)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!rootWeb.IsRootWeb)
		{
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Provided SPWeb object is not a root web: '{0}'", new object[1] { rootWeb.Url }));
		}
		this.rootWeb = rootWeb;
	}

	private SPLanguageCollection GetInstalledLanguages()
	{
		return SPLanguageSettings.GetGlobalInstalledLanguages(rootWeb.Site.CompatibilityLevel);
	}

	private ICollection<int> GetRegisteredLanguages()
	{
		object obj = null;
		if (rootWeb.AllProperties.Contains("vti_cmslayoutlanguages"))
		{
			obj = rootWeb.AllProperties["vti_cmslayoutlanguages"];
		}
		return PropertyValueToIntCollection(obj);
	}

	internal static ICollection<int> PropertyValueToIntCollection(object obj)
	{
		ICollection<int> collection = new List<int>();
		if (!(obj is string text))
		{
			return collection;
		}
		string[] array = text.Split(';');
		foreach (string s in array)
		{
			collection.Add(int.Parse(s, CultureInfo.InvariantCulture));
		}
		return collection;
	}

	internal ICollection<SPLanguage> GetNewLanguages()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		ICollection<SPLanguage> collection = new List<SPLanguage>();
		ICollection<int> registeredLanguages = GetRegisteredLanguages();
		foreach (SPLanguage item in (SPBaseCollection)GetInstalledLanguages())
		{
			SPLanguage val = item;
			if (!registeredLanguages.Contains(val.LCID))
			{
				collection.Add(val);
			}
		}
		return collection;
	}

	internal void AddLanguages(ICollection<SPLanguage> languages)
	{
		ICollection<int> registeredLanguages = GetRegisteredLanguages();
		foreach (SPLanguage language in languages)
		{
			if (!registeredLanguages.Contains(language.LCID))
			{
				registeredLanguages.Add(language.LCID);
			}
		}
		rootWeb.AllProperties["vti_cmslayoutlanguages"] = string.Join(';'.ToString(), registeredLanguages);
	}
}
