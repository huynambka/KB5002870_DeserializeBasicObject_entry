using System;
using System.DirectoryServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

[DirectoryServicesPermission(SecurityAction.LinkDemand, Unrestricted = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ContentMigration
{
	internal const string MigratedSitePropertyKey = "__CMS2002MigratedSite";

	internal const string FileExtension = ".aspx";

	internal const string SourceChannelPrefix = "/Channels";

	private ContentMigration()
	{
	}

	internal static void DisableUrlRedirection(string destinationSiteUrl)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(destinationSiteUrl, "destinationSiteUrl");
		ULS.SendTraceTag(909260140u, ULSCat.msoulscat_CMS_Migration, ULSTraceLevel.Verbose, "UrlRedirection: start");
		CleanUpUrlRedirectionList(destinationSiteUrl);
		RemoveModuleFromWebConfig(destinationSiteUrl);
		ULS.SendTraceTag(909260141u, ULSCat.msoulscat_CMS_Migration, ULSTraceLevel.Verbose, "UrlRedirection: end");
	}

	private static void CleanUpUrlRedirectionList(string destinationSiteUrl)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		ULS.SendTraceTag(909260144u, ULSCat.msoulscat_CMS_Migration, ULSTraceLevel.Verbose, "CleanUpUrlRedirectionList: start");
		SPSite val = new SPSite(destinationSiteUrl);
		try
		{
			SPWeb rootWeb = val.RootWeb;
			SPList val2 = null;
			try
			{
				val2 = rootWeb.Lists[MigrationUrlRedirection.UrlRedirectListName];
			}
			catch (ArgumentException)
			{
				val2 = null;
			}
			if (val2 != null)
			{
				val2.Delete();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(909260145u, ULSCat.msoulscat_CMS_Migration, ULSTraceLevel.Verbose, "CleanUpUrlRedirectionList: end");
	}

	private static void RemoveModuleFromWebConfig(string destinationSiteUrl)
	{
		SPWebApplication val = SPWebApplication.Lookup(new Uri(destinationSiteUrl));
		if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
		{
			return;
		}
		SPWebConfigModification val2 = null;
		foreach (SPWebConfigModification webConfigModification in val.WebConfigModifications)
		{
			if (webConfigModification.Name.Equals("add[@name='MigrationHttpModule']", StringComparison.OrdinalIgnoreCase))
			{
				val2 = webConfigModification;
				break;
			}
		}
		if (val2 != null)
		{
			val.WebConfigModifications.Remove(val2);
		}
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>();
		value.ApplyWebConfigModifications();
	}
}
