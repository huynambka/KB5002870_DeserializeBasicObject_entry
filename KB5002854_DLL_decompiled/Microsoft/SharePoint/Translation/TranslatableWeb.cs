using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableWeb
{
	private CultureInfo sourceCulture;

	private bool termSetsInitialized;

	private ReadOnlyCollection<TranslatableTermSet> termSets;

	internal bool VendorTranslationEnabled
	{
		get
		{
			if (!TranslatableSite.VendorTranslationEnabled)
			{
				return false;
			}
			if (IsVariationTarget)
			{
				PublishingWeb publishingWeb = PublishingWeb;
				if (publishingWeb.Label != null && publishingWeb.Label.TranslationSettings != null)
				{
					return publishingWeb.Label.TranslationSettings.IsHumanTranslationEnabled;
				}
				return false;
			}
			return false;
		}
	}

	internal bool MachineTranslationEnabled
	{
		get
		{
			if (!TranslatableSite.MachineTranslationEnabled)
			{
				return false;
			}
			if (IsVariationTarget)
			{
				PublishingWeb publishingWeb = PublishingWeb;
				if (publishingWeb.Label != null && publishingWeb.Label.TranslationSettings != null)
				{
					return publishingWeb.Label.TranslationSettings.IsMachineTranslationEnabled;
				}
				return false;
			}
			return false;
		}
	}

	internal CultureInfo VendorTranslationLanguage
	{
		get
		{
			if (!VendorTranslationEnabled)
			{
				return null;
			}
			if (IsVariationTarget)
			{
				PublishingWeb publishingWeb = PublishingWeb;
				if (publishingWeb.Label != null && publishingWeb.Label.TranslationSettings != null)
				{
					return publishingWeb.Label.TranslationSettings.HumanTranslationLanguage;
				}
			}
			return null;
		}
	}

	internal CultureInfo MachineTranslationLanguage
	{
		get
		{
			if (!MachineTranslationEnabled)
			{
				return null;
			}
			if (IsVariationTarget)
			{
				PublishingWeb publishingWeb = PublishingWeb;
				if (publishingWeb.Label != null && publishingWeb.Label.TranslationSettings != null)
				{
					return publishingWeb.Label.TranslationSettings.MachineTranslationLanguage;
				}
			}
			return null;
		}
	}

	internal CultureInfo Locale
	{
		get
		{
			if (IsVariationTarget)
			{
				PublishingWeb publishingWeb = PublishingWeb;
				if (publishingWeb.Label != null && !string.IsNullOrWhiteSpace(publishingWeb.Label.Locale) && int.TryParse(publishingWeb.Label.Locale, out var result))
				{
					return CultureInfo.GetCultureInfo(result);
				}
			}
			return null;
		}
	}

	internal CultureInfo SiteSourceCulture
	{
		get
		{
			if (sourceCulture == null && IsVariationTarget)
			{
				try
				{
					CachedVariationSettings val = CachedVariationSettings.CreateVariationSettings(Web.Site);
					int culture = Convert.ToInt32(val.SourceLabel.Locale, CultureInfo.InvariantCulture);
					sourceCulture = CultureInfo.GetCultureInfo(culture);
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(1639308u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.SiteSourceCulture: Error parsing Source Locale Id. Exception: {0}", ex);
					throw;
				}
				catch (OverflowException ex2)
				{
					ULS.SendTraceTag(1639309u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.SiteSourceCulture: Error parsing Source Locale Id. Exception: {0}", ex2);
					throw;
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(1639310u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "JobPreprocessor.SiteSourceCulture: Error Instantiation CultureInfo from Source Locale Id. Exception: {0}", ex3);
					throw;
				}
			}
			return sourceCulture;
		}
	}

	internal bool TranslationListFieldsAvailable
	{
		get
		{
			SPFieldCollection availableFields = Web.AvailableFields;
			foreach (Guid translationListFieldId in TranslatableList.TranslationListFieldIds)
			{
				if (!availableFields.Contains(translationListFieldId))
				{
					return false;
				}
			}
			return true;
		}
	}

	internal bool IsVariationTarget
	{
		get
		{
			if (PublishingWeb != null)
			{
				return IsWebVariationTarget(PublishingWeb);
			}
			return false;
		}
	}

	internal TranslatableSite TranslatableSite { get; private set; }

	internal ReadOnlyCollection<TranslatableTermSet> TranslatableTermSets
	{
		get
		{
			InitializeTermSets();
			return termSets;
		}
	}

	internal SPWeb Web { get; private set; }

	private PublishingWeb PublishingWeb { get; set; }

	private TranslatableWeb(PublishingWeb pubWeb, TranslatableSite translatableSite)
	{
		CommonUtilities.ConfirmNotNull((object)pubWeb, "pubWeb");
		CommonUtilities.ConfirmNotNull((object)translatableSite, "translatableSite");
		Web = pubWeb.Web;
		PublishingWeb = pubWeb;
		TranslatableSite = translatableSite;
		termSetsInitialized = false;
		termSets = new ReadOnlyCollection<TranslatableTermSet>(new List<TranslatableTermSet>());
	}

	internal static bool IsTranslatableWeb(SPWeb web, TranslatableSite translatableSite = null)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		if (translatableSite != null && translatableSite.Site != web.Site)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebSiteNotParent"), "translatableSite");
		}
		try
		{
			PublishingWeb pubWeb = null;
			EnsureTranslationPreconditions(web, ref pubWeb, ref translatableSite);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static bool IsTranslatableWeb(PublishingWeb pubWeb, TranslatableSite translatableSite = null)
	{
		CommonUtilities.ConfirmNotNull((object)pubWeb, "pubWeb");
		if (translatableSite != null && translatableSite.Site != pubWeb.Web.Site)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebSiteNotParent"), "translatableSite");
		}
		try
		{
			EnsureTranslationPreconditions(pubWeb.Web, ref pubWeb, ref translatableSite);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static TranslatableWeb GetTranslatableWeb(SPWeb web, TranslatableSite translatableSite = null)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		if (translatableSite != null && translatableSite.Site != web.Site)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebSiteNotParent"), "translatableSite");
		}
		try
		{
			PublishingWeb pubWeb = null;
			EnsureTranslationPreconditions(web, ref pubWeb, ref translatableSite);
			return new TranslatableWeb(pubWeb, translatableSite);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639305u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableWeb.GetTranslatableWeb: Failed to create TranslatableWeb.  (Name: {0}, Url: {1}, Id: {2}, Site: {3}, Exception: {4})", web.Name, web.ServerRelativeUrl, web.ID, web.Site.ID, ex);
			throw;
		}
	}

	internal static TranslatableWeb GetTranslatableWeb(PublishingWeb pubWeb, TranslatableSite translatableSite = null)
	{
		CommonUtilities.ConfirmNotNull((object)pubWeb, "web");
		if (translatableSite != null && translatableSite.Site != pubWeb.Web.Site)
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebSiteNotParent"), "translatableSite");
		}
		try
		{
			EnsureTranslationPreconditions(pubWeb.Web, ref pubWeb, ref translatableSite);
			return new TranslatableWeb(pubWeb, translatableSite);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639306u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableWeb.GetTranslatableWeb: Failed to create TranslatableWeb.  (Name: {0}, Url: {1}, Id: {2}, Site: {3}, Exception: {4})", pubWeb.Web.Name, pubWeb.Web.ServerRelativeUrl, pubWeb.Web.ID, pubWeb.Web.Site.ID, ex);
			throw;
		}
	}

	internal void EnsureTranslationListFieldsAvailable()
	{
		if (!TranslationListFieldsAvailable)
		{
			ULS.SendTraceTag(1639307u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableSite.EnsureTranslationListFieldsAvailable: Failed to find translation fields for web.  (Url: {0}, Id: {1})", Web.ServerRelativeUrl, Web.ID);
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebListFieldsMissing"));
		}
	}

	private static void EnsureTranslationPreconditions(SPWeb web, ref PublishingWeb pubWeb, ref TranslatableSite translatableSite)
	{
		CommonUtilities.ConfirmNotNull((object)web, "web");
		if (translatableSite == null)
		{
			if (!TranslatableSite.IsTranslatableSite(web.Site))
			{
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebSiteNotTranslatable"), "web");
			}
			translatableSite = TranslatableSite.GetTranslatableSite(web.Site);
		}
		if (pubWeb == null || pubWeb.Web != web)
		{
			if (!PublishingWeb.IsPublishingWeb(web))
			{
				throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebNotVariationTarget"), "web");
			}
			pubWeb = PublishingWeb.GetPublishingWeb(web);
		}
		if (!IsWebVariationTarget(pubWeb))
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableWebNotVariationTarget"), "web");
		}
	}

	private static bool IsWebVariationTarget(PublishingWeb pubWeb)
	{
		CommonUtilities.ConfirmNotNull((object)pubWeb, "pubWeb");
		if (pubWeb.IsInVariationHierarchy)
		{
			return !pubWeb.IsInVariationSourceHierarchy;
		}
		return false;
	}

	private void InitializeTermSets()
	{
		if (termSetsInitialized)
		{
			return;
		}
		termSetsInitialized = true;
		if (PublishingWeb == null)
		{
			return;
		}
		TaxonomySession taxonomySession = Commands.CreateTaxonomySessionForTranslation(PublishingWeb.Web);
		Dictionary<string, NavigationTermSet> editableNavigationTermSets = PublishingWeb.GetEditableNavigationTermSets(true, taxonomySession);
		if (editableNavigationTermSets == null || editableNavigationTermSets.Count == 0)
		{
			return;
		}
		PublishingWeb val = null;
		CachedVariationSettings val2 = CachedVariationSettings.CreateVariationSettings(PublishingWeb.Web.Site);
		if (val2.SourceLabel != null)
		{
			val = PublishingWeb.GetVariation(val2.SourceLabel);
		}
		Dictionary<string, NavigationTermSet> dictionary = null;
		if (val != null)
		{
			try
			{
				dictionary = val.GetCachedNavigationTermSets(true, false, false);
			}
			finally
			{
				val.Close();
			}
		}
		VariationsPropagationHelpers.RemoveCommonTermSets(dictionary, editableNavigationTermSets);
		Dictionary<Guid, TranslatableTermSet> dictionary2 = new Dictionary<Guid, TranslatableTermSet>();
		Dictionary<Guid, AutoCommitTermStore> dictionary3 = new Dictionary<Guid, AutoCommitTermStore>();
		foreach (NavigationTermSet value2 in editableNavigationTermSets.Values)
		{
			NavigationTermSetAttachedWeb attachedWeb = value2.GetAttachedWeb();
			if (attachedWeb == null || attachedWeb.SiteId != PublishingWeb.Web.Site.ID)
			{
				continue;
			}
			TermSet taxonomyTermSet = value2.GetTaxonomyTermSet();
			if (!dictionary2.ContainsKey(taxonomyTermSet.Id))
			{
				if (!dictionary3.TryGetValue(taxonomyTermSet.TermStore.Id, out var value))
				{
					value = new AutoCommitTermStore(taxonomyTermSet.TermStore);
					dictionary3.Add(value.TaxonomyTermStore.Id, value);
				}
				TranslatableTermSet translatableTermSet = TranslatableTermSet.GetTranslatableTermSet(taxonomyTermSet, value, PublishingWeb);
				dictionary2.Add(taxonomyTermSet.Id, translatableTermSet);
				if (dictionary2.Count != 0)
				{
					termSets = new ReadOnlyCollection<TranslatableTermSet>(new List<TranslatableTermSet>(dictionary2.Values));
				}
			}
		}
	}
}
