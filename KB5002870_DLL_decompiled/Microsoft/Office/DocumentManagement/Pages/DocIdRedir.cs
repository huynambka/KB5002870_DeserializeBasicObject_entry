using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocIdRedir : LayoutsPageBase
{
	private static Guid s_guidUseSPResourcePath = new Guid("{EA88DF93-F0A2-4517-92A8-9ACEB966FB53}");

	protected override void TryToRedirectMobileAccess()
	{
	}

	private static string GetWacUrl(SPListItem spListItem)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SPList parentList = spListItem.ParentList;
		if ((int)parentList.DefaultItemOpen == 0 || spListItem.File == null)
		{
			return string.Empty;
		}
		string text = SPUrlUtility.CombineUrl(parentList.ParentWeb.ServerRelativeUrl, spListItem.Url);
		return SPUtility.MapToServerFileRedirect(parentList.ParentWeb, text, spListItem.File.ProgID);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		DocIdSearcher docIdSearcher = new DocIdSearcher();
		DocIdSearcherUtility.InitializeDocIdSearcher(docIdSearcher);
		((LayoutsPageBase)this).OnLoad(e);
		string text = ((Page)this).Request.QueryString["ID"];
		if (string.IsNullOrEmpty(text))
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocIdSettings_Error_InvalidArguments"));
			return;
		}
		bool flag = false;
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		if (!DocumentId.IsFeatureEnabled(contextSite))
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocIdSettings_Error_NotEnabled"));
			return;
		}
		string text2 = ((Page)this).Request.QueryString["hintUrl"];
		string[] array = null;
		if (!string.IsNullOrEmpty(text2))
		{
			bool flag2 = false;
			SPWeb val = null;
			try
			{
				val = SPControl.GetContextWeb(((Control)(object)this).Context);
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocIdRedir.OnLoadKillSwitchId"))
				{
					SPResourcePath hintPath = SPResourcePath.FromDecodedUrl(text2);
					flag2 = docIdSearcher.DocIdMatchesHintPath(val, text, hintPath);
				}
				else
				{
					flag2 = docIdSearcher.DocIdMatchesHintUrl(val, text, text2);
				}
			}
			catch
			{
			}
			if (flag2)
			{
				array = new string[1] { UrlUtility.EnsureTrailingSlash(val.Url) + text2 };
			}
		}
		if (array == null || array.Length == 0)
		{
			try
			{
				array = docIdSearcher.FindUrlsById(contextSite, text);
			}
			catch (Exception ex)
			{
				SPUtility.TransferToErrorPage(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocIdSettings_Error_Lookup_Exception_Format_2"), new object[2] { text, ex.Message }));
			}
		}
		if (array == null || array.Length == 0)
		{
			Uri uri = new Uri(((Control)(object)this).Context.Request.Url, ((Control)(object)this).Context.Request.RawUrl);
			DocIdSearcherUtility.CheckAndAcceptInvitationsWithDocId(uri.ToString());
			SPUtility.TransferToSuccessPage(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocIdSettings_Error_NotFound"), new object[1] { text }));
		}
		else if (array.Length == 1)
		{
			string text3 = array[0];
			if (string.IsNullOrEmpty(text3))
			{
				flag = true;
			}
			else if (!text3.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					SPSite val2 = new SPSite(text3);
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							SPFile file = val3.GetFile(text3);
							if (file != null)
							{
								SPListItem item = file.Item;
								if (item != null)
								{
									string wacUrl = GetWacUrl(item);
									if (!string.IsNullOrEmpty(wacUrl))
									{
										text3 = wacUrl;
									}
								}
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch
				{
				}
			}
			if (!flag)
			{
				SPUtility.Redirect(text3, (SPRedirectFlags)65, ((Control)(object)this).Context);
			}
		}
		else
		{
			docIdSearcher.RedirectToSearchUrl(text);
		}
		if (flag)
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocIdSettings_Error_Unexpected"));
		}
	}
}
