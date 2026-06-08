using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class SPAddReportPage : LayoutsPageBase
{
	public InputFormTextBox TextBoxFileName;

	public InputFormTextBox TextBoxDescription;

	public InputFormCustomValidator PageLevelError;

	protected bool fileNameValid = true;

	protected bool attemptedCreation;

	private SPDocumentLibrary listFromCookie;

	private string folderFromCookie;

	private SPDocumentLibrary listFromQs;

	private string ListCookieName => "AddDashboardPage_DocLib_" + SPContext.Current.Web.ID.ToString();

	private string FolderCookieName => "AddDashboardPage_Folder_" + SPContext.Current.Web.ID.ToString();

	protected virtual SPDocumentLibrary CurrentDocLib => GetListFromQueryString(throwIfNotFound: true);

	public override void Validate()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			((Page)this).Validate();
		}
	}

	protected SPDocumentLibrary GetListFromQueryString(bool throwIfNotFound)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		if (listFromQs == null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "List");
			SPWeb web = SPContext.Current.Web;
			if (string.IsNullOrEmpty(value))
			{
				if (throwIfNotFound)
				{
					ULS.SendTraceTag(930116196u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List ID is missing when trying to create report page: {0}.  Url is {1}", ((TextBox)(object)TextBoxFileName).Text, SPAlternateUrl.ContextUri.OriginalString);
					throw new ArgumentException(StringResourceManager.GetString((LocStringId)2421));
				}
			}
			else
			{
				try
				{
					listFromQs = (SPDocumentLibrary)web.Lists[new Guid(value)];
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(930116197u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "List ID is invalid when trying to create report page: {0}.  Report ID is: {1}.  Exception: {2}", ((TextBox)(object)TextBoxFileName).Text, value, ex.ToString());
					throw new ArgumentException(StringResourceManager.GetString((LocStringId)2422));
				}
			}
		}
		return listFromQs;
	}

	protected SPDocumentLibrary GetListFromCookie()
	{
		EnsureListAndFolderFromCookie();
		return listFromCookie;
	}

	protected string GetFolderFromCookie()
	{
		EnsureListAndFolderFromCookie();
		return folderFromCookie;
	}

	protected void SaveListAndFolderToCookies(string list, string folder)
	{
		HttpCookieCollection cookies = HttpContext.Current.Response.Cookies;
		cookies[ListCookieName].Value = list;
		cookies[FolderCookieName].Value = folder;
	}

	private void EnsureListAndFolderFromCookie()
	{
		if (listFromCookie != null && !string.IsNullOrEmpty(folderFromCookie))
		{
			return;
		}
		HttpCookieCollection cookies = HttpContext.Current.Request.Cookies;
		string text = ((cookies[ListCookieName] == null) ? string.Empty : cookies[ListCookieName].Value);
		string value = ((cookies[FolderCookieName] == null) ? string.Empty : cookies[FolderCookieName].Value);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(value))
		{
			return;
		}
		try
		{
			Guid guid = new Guid(text);
			ref SPDocumentLibrary reference = ref listFromCookie;
			SPList obj = SPContext.Current.Web.Lists[guid];
			reference = (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
			if (listFromCookie != null)
			{
				folderFromCookie = value;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926036586u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Encountered an error while trying to decode cookies containing new dashboard location information: {0}.", new object[1] { ex.ToString() }));
			listFromCookie = null;
			folderFromCookie = string.Empty;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		SetLimits();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string value = ((!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source")) && SPUtility.RedirectValidate(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source"), ((Control)(object)this).Context)) ? SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Source") : ((((Control)(object)this).Page.Request.UrlReferrer != null && SPUtility.RedirectValidate(((Control)(object)this).Page.Request.UrlReferrer.AbsoluteUri, ((Control)(object)this).Context)) ? ((Control)(object)this).Page.Request.UrlReferrer.AbsoluteUri : ((CurrentDocLib == null) ? SPContext.Current.Web.Url : ((SPList)CurrentDocLib).DefaultViewUrl)));
			((Control)(object)this).ViewState["Referrer"] = value;
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (((Control)(object)this).Page.IsPostBack && !attemptedCreation && !string.IsNullOrEmpty(((TextBox)(object)TextBoxFileName).Text) && fileNameValid)
		{
			createPage();
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected abstract string CreateReportPage();

	protected void ButtonCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	protected void ButtonOk_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid && !attemptedCreation && fileNameValid)
		{
			createPage();
		}
	}

	protected void TextBoxFileName_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		if (string.IsNullOrEmpty(((TextBox)(object)TextBoxFileName).Text))
		{
			e.IsValid = false;
			fileNameValid = false;
			((BaseValidator)(InputFormCustomValidator)sender).ErrorMessage = StringResourceManager.GetString((LocStringId)2420);
		}
		else if (SPHttpUtility.UrlKeyValueDecode(((TextBox)(object)TextBoxFileName).Text).IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || SPHttpUtility.UrlKeyValueDecode(((TextBox)(object)TextBoxFileName).Text).IndexOfAny(new char[2] { '{', '}' }) >= 0)
		{
			e.IsValid = false;
			fileNameValid = false;
			((BaseValidator)(InputFormCustomValidator)sender).ErrorMessage = StringResourceManager.GetString((LocStringId)2424);
		}
		else
		{
			e.IsValid = true;
		}
	}

	private void SetLimits()
	{
		((TextBox)(object)TextBoxFileName).MaxLength = 123;
		((Control)(object)TextBoxFileName).Focus();
		((TextBox)(object)TextBoxDescription).MaxLength = 255;
	}

	private void Redirect()
	{
		if (!SPUtility.Redirect(((Control)(object)this).ViewState["Referrer"].ToString(), (SPRedirectFlags)64, ((Control)(object)this).Context))
		{
			ULS.SendTraceTag(930116200u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "why does redirect fail!, url: {0}", ((Control)(object)this).ViewState["Referrer"].ToString());
		}
	}

	private void createPage()
	{
		attemptedCreation = true;
		string text;
		try
		{
			text = CreateReportPage();
		}
		catch (ArgumentException ex)
		{
			((BaseValidator)(object)PageLevelError).ErrorMessage = ex.Message;
			((BaseValidator)(object)PageLevelError).IsValid = false;
			return;
		}
		if (text != null)
		{
			SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	protected WebPart AddWebPart(string dwpFileName, SPSite currentSite, SPLimitedWebPartManager currentWPManager, string zoneID)
	{
		//IL_00b7: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		if (currentSite == null || currentWPManager == null)
		{
			ULS.SendTraceTag(930116201u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Why is currentSite or currentWPManager null?");
			return null;
		}
		try
		{
			SPWeb rootWeb = currentSite.RootWeb;
			string text = rootWeb.Url + "/_catalogs/wp/" + dwpFileName;
			string fileAsString = rootWeb.GetFileAsString(text);
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(fileAsString));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			string text2 = default(string);
			WebPart webPart = (WebPart)(WebPart)currentWPManager.ImportWebPart((XmlReader)xmlTextReader, ref text2);
			currentWPManager.AddWebPart(webPart, zoneID, 1);
			currentWPManager.SaveChanges(webPart);
			return webPart;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(930116202u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cannot find the dwp file {0}, exception is {1}", dwpFileName, ex.Message);
			return null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(930116203u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occurred when adding the dwp {0}, exception is {1}", dwpFileName, ((Exception)(object)ex3).Message);
			return null;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(930116204u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occurred when adding the dwp {0}, exception is {1}", dwpFileName, ex4.Message);
			return null;
		}
	}
}
