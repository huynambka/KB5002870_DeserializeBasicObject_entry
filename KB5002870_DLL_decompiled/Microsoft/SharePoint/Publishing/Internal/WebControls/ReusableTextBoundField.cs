using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ReusableTextBoundField : SPBoundField
{
	protected override Control GetChildControlInstance()
	{
		return new HyperLink();
	}

	protected override void ChildControlDataBinding(Control childControl, object dataItem, MemberDescriptor dataFieldPropertyDescriptor)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		HyperLink hyperLink = (HyperLink)childControl;
		SPDataSourceViewResultItem val = (SPDataSourceViewResultItem)((dataItem is SPDataSourceViewResultItem) ? dataItem : null);
		if (val == null)
		{
			return;
		}
		object resultItem = val.ResultItem;
		SPListItem val2 = (SPListItem)((resultItem is SPListItem) ? resultItem : null);
		if (val2 == null)
		{
			return;
		}
		if (dataFieldPropertyDescriptor.Name == "DocIcon")
		{
			if ((int)val2.FileSystemObjectType == 1)
			{
				hyperLink.ImageUrl = HttpEncodingUtility.UrlPathEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(SPUtility.SiteRelativeUrlPrefix + "_layouts/images/folder.gif"));
			}
			else if (val2.File != null)
			{
				hyperLink.ImageUrl = HttpEncodingUtility.UrlPathEncode(val2.File.IconUrl);
			}
			if (string.IsNullOrEmpty(hyperLink.ImageUrl))
			{
				hyperLink.ImageUrl = HttpEncodingUtility.UrlPathEncode(SPUtility.GetServerRelativeUrlFromPrefixedUrl(SPUtility.SiteRelativeUrlPrefix + "_layouts/images/icgen.gif"));
			}
		}
		else
		{
			string propertyValueAsHtml = ((SPBoundField)this).GetPropertyValueAsHtml(dataItem, dataFieldPropertyDescriptor.Name);
			if (!string.IsNullOrEmpty(propertyValueAsHtml))
			{
				hyperLink.Text = SPHttpUtility.NoEncode(propertyValueAsHtml);
			}
		}
		if ((int)val2.FileSystemObjectType == 1)
		{
			string postBackEventReference = childControl.Page.ClientScript.GetPostBackEventReference(childControl.Page, "__POSTBACKPARAMETER__");
			hyperLink.Attributes.Add("onclick", "ListItemIcon_OnClick(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(postBackEventReference) + "')");
			hyperLink.NavigateUrl = "#";
		}
	}
}
