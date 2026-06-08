using System;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SubmitRepair : LayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		RepairItems();
	}

	private void RepairItems()
	{
		//IL_022c: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		bool flag = false;
		if (!(((Page)this).Request.RequestType == "POST"))
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SubmitRepairDocs", (SPRequestParameterSource)1);
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SubmitRepairRedirectFolder", (SPRequestParameterSource)1);
		SPList val = contextWeb.Lists[SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "SubmitRepairRedirectList", (SPRequestParameterSource)1).Value];
		SPDocumentLibrary val2 = (SPDocumentLibrary)val;
		string solutionUrl = SPHttpUtility.UrlPathEncode(contextWeb.Url + "/" + val2.DocumentTemplateUrl, true);
		string redirectUrl = GetRedirectUrl(contextWeb, val, value2);
		if (value == null || value.Length <= 0)
		{
			return;
		}
		CheckForceCheckoutSetting(val, redirectUrl);
		if (value == "*")
		{
			ULS.SendTraceTag(1681160496u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Executing Relink All Documents on library {0}.", new object[1] { val.RootFolderUrl });
			SPLongOperation val3 = new SPLongOperation((Page)(object)this);
			try
			{
				val3.Begin();
				try
				{
					SPQuery val4 = new SPQuery();
					val4.ViewFields = "<FieldRef Name='ID'/>";
					val4.ViewAttributes = "Scope='Recursive'";
					SPFolder folder = (SPKillSwitch.IsActivated(new Guid("FC680A1E-1DAC-4626-9B23-62505DF0ADA5"), "09/05/2016", "Use SPResourcePath KillSwitch") ? contextWeb.GetFolder(value2) : contextWeb.GetFolder(SPResourcePath.FromDecodedUrl(value2)));
					val4.Folder = folder;
					SPListItemCollection items = val.GetItems(val4);
					foreach (SPListItem item in (SPBaseCollection)items)
					{
						SPListItem val5 = item;
						SPListItem itemByIdSelectedFields = val.GetItemByIdSelectedFields(((SPItem)val5).ID, new string[2] { "TemplateUrl", "ContentTypeId" });
						if (!RepairOneItem(itemByIdSelectedFields, val, contextWeb, solutionUrl))
						{
							flag = true;
						}
					}
					if (flag)
					{
						SPUtility.TransferToErrorPage(SPResource.GetString("RelinkCheckoutError", new object[0]), SPResource.GetString("RelinkDocumentsPageLinkText", new object[0]), redirectUrl);
					}
					else
					{
						val3.End(redirectUrl, (SPRedirectFlags)17, ((Control)(object)this).Context, (string)null);
					}
					return;
				}
				catch (SPQueryThrottledException ex)
				{
					SPQueryThrottledException ex2 = ex;
					ULS.SendTraceTag(1681160497u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Throttling Error occurred during Relink All Documents operation.  Exception: {0}", new object[1] { ((Exception)(object)ex2).Message });
					string text = SPUtility.ThrottleErrorMessage(contextWeb, val, (SPException)(object)ex2);
					text = SPHttpUtility.ConvertSimpleHtmlToText(text, -1);
					SPUtility.TransferToErrorPage(text, SPResource.GetString("RelinkDocumentsPageLinkText", new object[0]), redirectUrl);
					return;
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		ULS.SendTraceTag(1681160498u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Executing Relink Documents on library {0}.", new object[1] { val.RootFolderUrl });
		string[] array = value.Split(' ');
		foreach (string s in array)
		{
			if (int.TryParse(s, out var result))
			{
				SPListItem itemByIdSelectedFields2 = val.GetItemByIdSelectedFields(result, new string[2] { "TemplateUrl", "ContentTypeId" });
				if (!RepairOneItem(itemByIdSelectedFields2, val, contextWeb, solutionUrl))
				{
					flag = true;
				}
			}
		}
		SPUtility.Redirect(redirectUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
	}

	private void CheckForceCheckoutSetting(SPList spList, string strRedirectUrl)
	{
		if (spList.ForceCheckout)
		{
			SPUtility.TransferToErrorPage(SPResource.GetString("RelinkRequireCheckout", new object[0]), SPResource.GetString("RelinkDocumentsPageLinkText", new object[0]), strRedirectUrl);
		}
	}

	private string GetRedirectUrl(SPWeb spWeb, SPList spRedirectList, string strRedirectListFolder)
	{
		string text = "";
		try
		{
			text = spWeb.Url + "/" + spRedirectList.RootFolder.Url + "/Forms/repair.aspx";
			if (strRedirectListFolder != null && strRedirectListFolder.Length > 0)
			{
				text = text + "?RootFolder=" + SPHttpUtility.UrlKeyValueEncode(strRedirectListFolder);
			}
		}
		catch (SPException)
		{
			text = spWeb.Url;
		}
		return text;
	}

	protected bool RepairOneItem(SPListItem spItem, SPList spList, SPWeb spWeb, string solutionUrl)
	{
		return RepairOneItem(spItem, spList, spWeb, new Uri(solutionUrl));
	}

	protected bool RepairOneItem(SPListItem spItem, SPList spList, SPWeb spWeb, Uri solutionUrl)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = spItem.ContentTypeId;
		if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.Folder))
		{
			return true;
		}
		try
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(1681160499u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Executing Relink operation on document {0}.", new object[1] { spItem.File.ServerRelativeUrl });
			}
			SPFieldCollection fields = ((SPItem)spItem).Fields;
			foreach (SPField item in (SPBaseCollection)fields)
			{
				SPField val = item;
				if ((int)val.Type != 12 && (int)val.Type != 0 && !val.ReadOnlyField)
				{
					try
					{
						((SPItem)spItem)[val.InternalName] = ((SPItem)spItem)[val.InternalName];
					}
					catch (Exception)
					{
					}
				}
			}
			string templateURL = GetTemplateURL(spItem, spList, spWeb, solutionUrl.ToString());
			if (((SPItem)spItem)["TemplateUrl"] != null)
			{
				((SPItem)spItem)["TemplateUrl"] = templateURL;
				((SPItem)spItem).Update();
			}
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(1681160500u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Relink operation failed for document {0} with error {1}.", new object[2]
			{
				spItem.File.ServerRelativeUrl,
				((object)ex3).ToString()
			});
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			ULS.SendTraceTag(1718446131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "Relink operation failed on document {0} due to insufficient permissions.", new object[1] { spItem.Name });
		}
		return true;
	}

	private string GetTemplateURL(SPListItem spItem, SPList spList, SPWeb spWeb, string strSolutionURL)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = spList.ContentTypes[(SPContentTypeId)((SPItem)spItem)["ContentTypeId"]];
		if (val != null)
		{
			string documentTemplate = val.DocumentTemplate;
			if (documentTemplate.StartsWith("http://", StringComparison.Ordinal) || documentTemplate.StartsWith("https://", StringComparison.Ordinal))
			{
				return SPHttpUtility.UrlPathEncode(documentTemplate, true);
			}
			if (documentTemplate.StartsWith("/", StringComparison.Ordinal))
			{
				return SPHttpUtility.UrlPathEncode(spWeb.Site.MakeFullUrl(documentTemplate), true);
			}
			return SPHttpUtility.UrlPathEncode(string.Concat(spWeb.Url, '/', spList.RootFolder, '/', documentTemplate), true);
		}
		return strSolutionURL;
	}
}
