using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_DeleteSiteCollectionsDialog : TenantAdminPageBase
{
	private const char Delimiter = ';';

	protected HiddenField HiddenSiteSelections;

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		CodeToRunElevated val = null;
		string[] sites = HiddenSiteSelections.Value.Split(';');
		SPLongOperation val2 = new SPLongOperation((Page)(object)this);
		try
		{
			val2.Begin();
			SPUtility.ValidateFormDigest();
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					//IL_002a: Expected O, but got Unknown
					string[] array = sites;
					foreach (string inputSiteUrl in array)
					{
						if (TryParseSiteUrl(inputSiteUrl, out var parsedSiteUrl))
						{
							SPSite val3 = null;
							try
							{
								val3 = new SPSite(parsedSiteUrl);
								ValidateTargetSite(val3);
								val3.Delete(false, true);
							}
							catch (FileNotFoundException)
							{
							}
							finally
							{
								if (val3 != null)
								{
									val3.Dispose();
								}
							}
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write("<script type=\"text/javascript\">window.top.location.reload(true);</script>");
			((Page)(object)this).Response.End();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
