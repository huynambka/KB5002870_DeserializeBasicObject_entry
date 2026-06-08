using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AlternateCssPage : BasePublishingPage
{
	protected HtmlTextArea textArea;

	protected Literal cssUrl;

	protected Button saveAndPublish;

	protected Button save;

	protected Button cancel;

	private string url;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected string Url => url ?? (url = ((UnsecuredLayoutsPageBase)this).Web.GetAlternateCssUrl());

	private SPFile CreateEmptyFile()
	{
		ULS.SendTraceTag(1892829u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: CreateEmptyFile called for {0}.", Url);
		SPFile file = null;
		CmsSecurityUtilities.RunWithAllowUnsafeUpdates(((UnsecuredLayoutsPageBase)this).Web, delegate
		{
			SPFolder folder = ((UnsecuredLayoutsPageBase)this).Web.GetFolder(SPUrlUtility.CombineUrl("_catalogs/masterpage", Thread.CurrentThread.CurrentUICulture.Name));
			string s = "/*" + (((TemplateControl)(object)this).GetGlobalResourceObject("cms", "alternatecss_defaultheader") as string) + "*/" + Environment.NewLine;
			file = folder.Files.Add(Path.GetFileName(Url), Encoding.UTF8.GetBytes(s), true);
		});
		return file;
	}

	private void EnsureFile(SPWeb web, Action<SPFile> action)
	{
		ULS.SendTraceTag(1892830u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: EnsureFile called for {0}.", Url);
		if (!web.TryGetAlternateCssFile(out var file))
		{
			ULS.SendTraceTag(1892831u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File '{0}' couldn't be retrieved from the SPWeb, creating it.", Url);
			file = CreateEmptyFile();
		}
		action(file);
	}

	private void UpdateWeb()
	{
		SPWeb web = ((UnsecuredLayoutsPageBase)this).Web;
		string alternateCssUrl = Url;
		bool flag = true;
		if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)1073741824))
		{
			if (flag)
			{
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(((UnsecuredLayoutsPageBase)this).Web, delegate
				{
					UpdateCssUrlWithVersion(web, alternateCssUrl);
				});
			}
			else
			{
				UpdateCssUrlWithVersion(web, alternateCssUrl);
			}
		}
		else
		{
			CommonUtilities.RunWithElevatedSiteAndWebEx(web.Site, web, flag, isImpersonationStateCheckBypassed: false, delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool refreshSite)
			{
				UpdateCssUrlWithVersion(elevatedWeb, alternateCssUrl);
			});
		}
	}

	private bool WebNeedsUpdate(SPWeb web)
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			return true;
		}
		int num = Url.IndexOf('?');
		int num2 = web.AlternateCssUrl.IndexOf('?');
		if (num == 0)
		{
			return false;
		}
		string text = ((num > 0) ? Url.Substring(0, num) : Url);
		string value = ((num2 > 0) ? web.AlternateCssUrl.Substring(0, num2) : web.AlternateCssUrl);
		return !text.Equals(value, StringComparison.Ordinal);
	}

	private static void UpdateCssUrlWithVersion(SPWeb web, string fileUrl)
	{
		string text = (web.AlternateCssUrl = SmallBusinessWebsiteFeature.GetVersionedFileUrl(fileUrl));
		web.Update();
		ULS.SendTraceTag(3028430u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: Set web property AlternateCssUrl = '{0}'.", text);
	}

	private void OpenFile()
	{
		EnsureFile(((UnsecuredLayoutsPageBase)this).Web, delegate(SPFile file)
		{
			using Stream stream = file.OpenBinaryStream();
			textArea.Value = new StreamReader(stream, Encoding.UTF8).ReadToEnd();
			ULS.SendTraceTag(1892832u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File '{0}' opened.", Url);
		});
		if (WebNeedsUpdate(((UnsecuredLayoutsPageBase)this).Web))
		{
			ULS.SendTraceTag(3028431u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File opened and needs update.", Url);
			UpdateWeb();
		}
	}

	private void Save(bool keepFileCheckedOut)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions(((LayoutsPageBase)this).RightsRequired))
		{
			throw new UnauthorizedAccessException();
		}
		EnsureFile(((UnsecuredLayoutsPageBase)this).Web, delegate(SPFile file)
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Invalid comparison between Unknown and I4
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Invalid comparison between Unknown and I4
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Invalid comparison between Unknown and I4
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Invalid comparison between Unknown and I4
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Invalid comparison between Unknown and I4
			byte[] bytes = Encoding.UTF8.GetBytes(textArea.Value);
			using (MemoryStream memoryStream = new MemoryStream(bytes, writable: true))
			{
				file.SaveBinary((Stream)memoryStream);
				ULS.SendTraceTag(2213698u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File '{0}' is saved.", Url);
			}
			bool flag = (int)file.Level == 255 || (int)file.CheckOutType != 2;
			bool enableMinorVersions = file.Item.ParentList.EnableMinorVersions;
			ULS.SendTraceTag(3028432u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File level = '{0}'. CheckedOutType = '{1}'.", file.Level, file.CheckOutType);
			if (keepFileCheckedOut && !flag)
			{
				file.CheckOut();
				ULS.SendTraceTag(3028433u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File '{0}' is checked-out.", Url);
				if ((int)file.Item.ParentList.DraftVersionVisibility != 1)
				{
					file.Item.ParentList.DraftVersionVisibility = (DraftVisibilityType)1;
					file.Item.ParentList.Update();
					ULS.SendTraceTag(3028434u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: Master page galery DraftVersionVisibility is set to 'Author'.");
				}
			}
			else if (!keepFileCheckedOut && (flag || (int)file.Level != 1))
			{
				if (flag)
				{
					file.CheckIn(string.Empty, (SPCheckinType)(!enableMinorVersions));
				}
				if ((int)file.Level != 1 && enableMinorVersions)
				{
					file.Publish(string.Empty);
				}
				ULS.SendTraceTag(3028435u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "AlternateCssPage: File '{0}' is checked-in and published.", Url);
			}
		});
		UpdateWeb();
	}

	private void ShowInfoStatus()
	{
		string text = ((TemplateControl)(object)this).GetGlobalResourceObject("cms", "alternatecss_info_title") as string;
		string text2 = string.Format(CultureInfo.CurrentCulture, ((TemplateControl)(object)this).GetGlobalResourceObject("cms", "alternatecss_info") as string, new object[1] { Url });
		StringBuilder stringBuilder = new StringBuilder("_spBodyOnLoadFunctions.push(function(){", 256);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "setStatusPriColor(addStatus(\"{0}\",\"{1}\",false),\"white\");", new object[2] { text, text2 });
		SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(AlternateCssPage), "status", stringBuilder.Append("});").ToString());
	}

	protected override void OnLoad(EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			OpenFile();
		}
		ShowInfoStatus();
		cssUrl.Text = ((UnsecuredLayoutsPageBase)this).Web.GetAlternateCssUrl();
		base.OnLoad(e);
	}

	protected void save_Click(object sender, EventArgs e)
	{
		Save(keepFileCheckedOut: true);
		EndRequest();
	}

	protected void saveAndPublish_Click(object sender, EventArgs e)
	{
		Save(keepFileCheckedOut: false);
		EndRequest();
	}

	private void EndRequest()
	{
		if ("1".Equals(((Page)(object)this).Request.QueryString["IsDlg"], StringComparison.Ordinal))
		{
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write("<script type=\"text/javascript\">frameElement.commonModalDialogClose(true,null);</script>");
			((Page)(object)this).Response.End();
		}
		else
		{
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}
}
