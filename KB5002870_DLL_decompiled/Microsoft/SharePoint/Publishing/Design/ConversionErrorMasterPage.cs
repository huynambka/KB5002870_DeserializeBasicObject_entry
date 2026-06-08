using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConversionErrorMasterPage : MasterPage
{
	public ConversionErrorMasterPage()
	{
		if (HttpContext.Current != null && SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Web != null && !HttpContext.Current.Request.CurrentExecutionFilePath.Contains("/" + SPUtility.GetLayoutsFolder(SPContext.Current.Site) + "/preview.aspx"))
		{
			if (HttpContext.Current.Items["MasterPageUrl"] is string fileUrl)
			{
				string webRelativeUrlForFile = CommonUtilities.GetWebRelativeUrlForFile(fileUrl, SPContext.Current.Web);
				DesignUtilities.ShowPreviewWithStatus(webRelativeUrlForFile);
			}
			else
			{
				SPUtility.TransferToErrorPage(Resources.GetString("ErrorHtmlConversion"));
			}
		}
	}
}
