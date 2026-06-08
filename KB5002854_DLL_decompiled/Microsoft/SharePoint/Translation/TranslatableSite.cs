using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class TranslatableSite
{
	private bool packagesLibraryInitialized;

	private SPList packagesLibrary;

	private List<string> supportedMachineTranslationExtensions;

	internal bool VendorTranslationEnabled => true;

	internal bool MachineTranslationEnabled => TranslationServiceAvailable;

	internal bool TranslationServiceAvailable => TranslationJob.IsServiceEnabled(SPServiceContext.GetContext(Site));

	internal bool TranslationServiceSupportsXliff => TranslationJob.IsFileExtensionSupported(SPServiceContext.GetContext(Site), "xlf");

	internal SPList TranslationPackagesLibrary
	{
		get
		{
			if (!packagesLibraryInitialized)
			{
				packagesLibraryInitialized = true;
				packagesLibrary = TryGetTranslationPackagesLibrary(Site);
			}
			return packagesLibrary;
		}
	}

	internal SPSite Site { get; private set; }

	internal List<string> SupportedMachineTranslationFileExtensions
	{
		get
		{
			if (supportedMachineTranslationExtensions == null)
			{
				supportedMachineTranslationExtensions = new List<string>();
				SPServiceContext context = SPServiceContext.GetContext(Site);
				foreach (string item2 in TranslationJob.EnumerateSupportedFileExtensions(context))
				{
					string item = item2;
					if (!item2.StartsWith(".", StringComparison.Ordinal))
					{
						item = "." + item2;
					}
					supportedMachineTranslationExtensions.Add(item);
				}
			}
			return supportedMachineTranslationExtensions;
		}
	}

	private TranslatableSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		Site = site;
		packagesLibraryInitialized = false;
	}

	internal static bool IsTranslatableSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		try
		{
			EnsureTranslationPreconditions(site);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	internal static TranslatableSite GetTranslatableSite(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		try
		{
			EnsureTranslationPreconditions(site);
			return new TranslatableSite(site);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1639189u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableSite.GetTranslatableSite: Failed to create TranslatableSite.  (Url: {0}, Id: {1}, Exception: {2})", site.ServerRelativeUrl, site.ID, ex);
			throw;
		}
	}

	internal void EnsureTranslationPackagesLibraryAccessible()
	{
		if (TranslationPackagesLibrary == null)
		{
			ULS.SendTraceTag(1639190u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslatableSite.EnsureTranslationPackagesLibraryAccessible: Failed to retrieve translation packages library for site.  (Url: {0}, Id: {1})", Site.ServerRelativeUrl, Site.ID);
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableSiteTranslationPackagesLibraryMissing"));
		}
	}

	private static void EnsureTranslationPreconditions(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		if (!IsTranslationFeatureEnabled(site))
		{
			throw new ArgumentException(TranslationResources.GetString("ErrorTranslatableSiteFeatureDisabled"), "site");
		}
	}

	private static bool IsTranslationFeatureEnabled(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		return site.Features[TranslationFeatureIds.Translation] != null;
	}

	private static SPList TryGetTranslationPackagesLibrary(SPSite site)
	{
		CommonUtilities.ConfirmNotNull((object)site, "site");
		SPList result = null;
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		try
		{
			CommonUtilities.TryGetListByUrl(site.RootWeb, "Translation Packages", ref result);
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(1639191u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslatableSite.TryGetTranslationPackagesLibrary: UnauthorizedAccessException when attempting to retrieve library for site. (Url: {0}, Id: {1}, Exception: {2})", site.ServerRelativeUrl, site.ID, ex);
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
		return result;
	}
}
