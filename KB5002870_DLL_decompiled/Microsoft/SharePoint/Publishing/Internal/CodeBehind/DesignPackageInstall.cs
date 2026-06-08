using System;
using System.IO;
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
public class DesignPackageInstall : BasePublishingPage
{
	internal static string PackageNameQueryStringKey = "PackageName";

	protected EncodedLiteral pageTitle;

	protected EncodedLiteral pageTitleInTitleArea;

	protected HtmlInputFile inputFile;

	protected Label installMessage;

	protected Button installButton;

	protected HtmlGenericControl requiredCheckOutOnDiv;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((Page)(object)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		string text = HttpContext.Current.Request.QueryString[PackageNameQueryStringKey];
		if (text != null)
		{
			installMessage.Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("HtmlDesignDesignPackageInstallSuccessful", text));
		}
		SPList catalog = SPContext.Current.Site.RootWeb.GetCatalog((SPListTemplateType)116);
		if (catalog.ForceCheckout)
		{
			requiredCheckOutOnDiv.Visible = true;
			installButton.Enabled = false;
		}
		else
		{
			requiredCheckOutOnDiv.Visible = false;
		}
	}

	private void SetErrorInstallMessage(string errorMessage)
	{
		installMessage.Text = errorMessage;
		installMessage.CssClass = "ms-error";
	}

	private static bool IsPackageFileExtensionValid(string fileName)
	{
		string extension = Path.GetExtension(fileName);
		return string.Compare(extension, ".wsp", StringComparison.OrdinalIgnoreCase) == 0;
	}

	private bool PackageAlreadyExistsOnSolutionGallery(string fileName)
	{
		bool result = false;
		if (fileName != null)
		{
			SPFile file = ((UnsecuredLayoutsPageBase)this).Web.GetFile(CommonUtilities.ConcatUrls("_catalogs/solutions", fileName));
			result = file != null && file.Exists;
		}
		return result;
	}

	protected void ButtonInstall_Click(object sender, EventArgs e)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		if (inputFile == null || inputFile.PostedFile == null)
		{
			return;
		}
		string fileName = inputFile.PostedFile.FileName;
		string fileName2 = Path.GetFileName(fileName);
		if (!IsPackageFileExtensionValid(fileName2))
		{
			SetErrorInstallMessage(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("HtmlDesignDesignPackageInstallErrorInvalidPackageFileExtension", fileName2)));
			return;
		}
		if (PackageAlreadyExistsOnSolutionGallery(fileName2))
		{
			SetErrorInstallMessage(SPHttpUtility.HtmlEncode(Resources.GetFormattedString("HtmlDesignDesignPackageInstallErrorPackageAlreadyExists", fileName2)));
			return;
		}
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation longOperation)
		{
			DesignPackageInfo designPackageInfo = new DesignPackageInfo(fileName2);
			SPSite site = SPContext.Current.Site;
			try
			{
				DesignPackage.Install(site, designPackageInfo, inputFile.PostedFile.InputStream);
				if (!site.IsSmallBusinessWebsite())
				{
					DesignPackage.Apply(site, designPackageInfo);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1709386u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Design Package Install: an error occurred while installing package '{0}' at web {1}. Error: {2} Stacktrace: {3}", designPackageInfo.PackageFileName, SPContext.Current.Web.ServerRelativeUrl, ex.Message, ex.StackTrace);
				throw;
			}
			FinishUrl = CommonUtilities.CurrentUri.ToString();
			designPackageInfo.PackageFileName = SPHttpUtility.UrlKeyValueEncode(designPackageInfo.PackageFileName);
			longOperation.End(FinishUrl, (SPRedirectFlags)1, HttpContext.Current, PackageNameQueryStringKey + "=" + designPackageInfo.PackageFileName);
		});
	}
}
