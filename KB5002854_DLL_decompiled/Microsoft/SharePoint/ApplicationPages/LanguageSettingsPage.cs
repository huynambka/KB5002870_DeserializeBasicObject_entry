using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class LanguageSettingsPage : WebAdminPageBase
{
	private static readonly Guid languagePermissionOverrideKillSwitch = new Guid("01644458-2093-4057-953e-39d721e3696b");

	protected MUISettingsControl MUISettings;

	protected Button BtnCreate;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4611686018427387904L;

	protected void BtnUpdateMUISettings_Click(object sender, EventArgs e)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		IEnumerable<CultureInfo> oldLanguages = ((UnsecuredLayoutsPageBase)this).Web.SupportedUICultures;
		((UnsecuredLayoutsPageBase)this).Web.AlternateUICultures = MUISettings.AlternateLanguages;
		((UnsecuredLayoutsPageBase)this).Web.IsMultilingual = !string.IsNullOrEmpty(((UnsecuredLayoutsPageBase)this).Web.AlternateUICultures);
		((UnsecuredLayoutsPageBase)this).Web.OverwriteTranslationsOnChange = MUISettings.OverwriteTranslations;
		string urlForRedirect = "settings.aspx";
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation op)
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Expected O, but got Unknown
			SPUtility.ValidateFormDigest();
			if (((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel < 15)
			{
				ThmxTheme.EnforceThemedStylesForWeb(((UnsecuredLayoutsPageBase)this).Web);
			}
			else
			{
				HashSet<CultureInfo> hashSet = new HashSet<CultureInfo>(((UnsecuredLayoutsPageBase)this).Web.SupportedUICultures);
				hashSet.RemoveWhere((CultureInfo culture) => oldLanguages.Contains(culture));
				if (hashSet.Count > 0)
				{
					HashSet<int> hashSet2 = new HashSet<int>(hashSet.Select((CultureInfo culture) => culture.LCID));
					if (!SPTheme.EnsureThemedStylesForLocales(((UnsecuredLayoutsPageBase)this).Web, hashSet2))
					{
						ULS.SendTraceTag(2110156u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Unable to generate theme files for the following new locale IDs: {0}", new object[1] { string.Join(", ", hashSet2) });
					}
				}
			}
			if (!SPKillSwitch.IsActivated(languagePermissionOverrideKillSwitch, "4/07/2017", "FIX_LANGUAGE_SELECTOR"))
			{
				GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
				try
				{
					((UnsecuredLayoutsPageBase)this).Web.Update();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			else
			{
				((UnsecuredLayoutsPageBase)this).Web.Update();
			}
			op.End(urlForRedirect, (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null);
		});
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			BtnCreate.Enabled = !base.IsReadOnly;
		}
	}
}
