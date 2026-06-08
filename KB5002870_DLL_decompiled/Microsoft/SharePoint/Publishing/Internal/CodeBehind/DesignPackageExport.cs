using System;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DesignPackageExport : DesignPage
{
	internal static string PackageFileNameQueryStringKey = "PackageFileName";

	private DesignPackageInfo packageInfo;

	protected TextBox nameInput;

	protected Label versionInfo;

	protected HtmlAnchor exportMessage;

	protected CheckBox includeSearchConfigCheckBox;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		base.SubTitle = Resources.GetString("HtmlDesignManagerExportPackage");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Web.Site.IsSmallBusinessWebsite())
		{
			includeSearchConfigCheckBox.Visible = false;
		}
		if (((Page)(object)this).IsPostBack)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
			}
		}
		else
		{
			packageInfo = DesignPackageUtilities.DetermineNewPackageInfo(((UnsecuredLayoutsPageBase)this).Web, null);
			nameInput.Text = packageInfo.PackageName;
			nameInput.MaxLength = DesignPackageUtilities.DeterminePackageNameMaxLength(packageInfo);
			versionInfo.Text = SPHttpUtility.HtmlEncode(DesignPackageUtilities.GetPackageVersionFolderName(packageInfo));
			nameInput.Focus();
		}
		string text = HttpContext.Current.Request.QueryString[PackageFileNameQueryStringKey];
		if (text != null)
		{
			string text2 = CommonUtilities.ConcatUrls(((UnsecuredLayoutsPageBase)this).Web.Site.ServerRelativeUrl, CommonUtilities.ConcatUrls("_catalogs/solutions", HttpUtility.UrlPathEncode(text)));
			exportMessage.InnerText = Resources.GetString("HtmlDesignDesignPackageExportSuccessful");
			exportMessage.HRef = SPHttpUtility.HtmlUrlAttributeEncode(text2);
			exportMessage.Visible = true;
		}
	}

	protected void ButtonExport_Click(object sender, EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation longOperation)
		{
			SPSite site = ((UnsecuredLayoutsPageBase)this).Web.Site;
			string text = nameInput.Text;
			try
			{
				packageInfo = DesignPackage.Export(site, text, includeSearchConfigCheckBox.Checked);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1709385u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Design Package Export: an error occurred while exporting design '{0}' at web {1}. Error: {2} Stacktrace: {3}", text, SPContext.Current.Web.ServerRelativeUrl, ex.Message, ex.StackTrace);
				throw;
			}
			string createdPackageFileName = DesignPackageUtilities.GetCreatedPackageFileName(packageInfo);
			createdPackageFileName = SPHttpUtility.UrlKeyValueEncode(createdPackageFileName);
			FinishUrl = CommonUtilities.CurrentUri.ToString();
			longOperation.End(FinishUrl, (SPRedirectFlags)1, HttpContext.Current, PackageFileNameQueryStringKey + "=" + createdPackageFileName);
		});
	}
}
