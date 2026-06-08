using System;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Security;
using System.Threading;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal static class CmsSecurityUtilities
{
	public delegate void CodeToRun();

	public static void RunWithAllowUnsafeUpdates(SPWeb web, CodeToRun secureCode)
	{
		SecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
		{
			secureCode();
		});
	}

	internal static void EnsureFarmAdministrator()
	{
		if (SPFarm.Joined)
		{
			SPFarm val = null;
			val = SPFarm.Local;
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				throw new InvalidProgramException(Resources.GetString("NoLocalFarmFound"));
			}
			if (!val.CurrentUserIsAdministrator())
			{
				throw new SecurityException(Resources.GetBrandString("SecurityErrorNotFarmAdmin"));
			}
		}
	}

	internal static void RunWithWebCulture(SPWeb web, CodeToRun webCultureDependentCode)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		CommonUtilities.ConfirmNotNull(webCultureDependentCode, "webCultureDependentCode");
		CultureUtility.RunWithWebCulture(web, delegate
		{
			webCultureDependentCode();
		});
	}

	internal static void RunWithCollationLCID(CultureInfo collationCultureInfo, CodeToRun collationDependentCode)
	{
		CommonUtilities.ConfirmNotNull(collationDependentCode, "collationDependentCode");
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			if (collationCultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = collationCultureInfo;
			}
			else
			{
				CommonUtilities.ConfirmNotNull(SPContext.Current.Web, "SPContext.Current.Web");
				SPUser currentUser = SPContext.Current.Web.Site.RootWeb.CurrentUser;
				uint num = 0u;
				num = ((currentUser == null || currentUser.RegionalSettings == null) ? SPContext.Current.Web.RegionalSettings.CollationLCID : currentUser.RegionalSettings.CollationLCID);
				Thread.CurrentThread.CurrentCulture = new CultureInfo(checked((int)num));
			}
			collationDependentCode();
		}
		catch
		{
			throw;
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}

	internal static void EnsureEvaluationNotExpired()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Licensing.HasExpired)
		{
			string text = null;
			try
			{
				text = Resources.GetStringFromAssembly("Microsoft.SharePoint.Portal.intl", "Microsoft.SharePoint.Portal.WebControls", "MultiPage_TrialExpired_Text");
			}
			catch (FileNotFoundException)
			{
				text = null;
			}
			catch (MissingManifestResourceException)
			{
				text = null;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "The trial period for this product has expired.";
			}
			try
			{
				ULS.SendTraceTag(959997238u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, text);
			}
			finally
			{
				throw new SPException(text);
			}
		}
	}
}
