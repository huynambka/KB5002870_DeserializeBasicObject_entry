using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ExportCreate : WebPartPage
{
	private const char SelectedItemsDelimiter = '|';

	protected XsltListViewWebPart listView;

	protected Literal exportNewHeader;

	protected Literal exportNewDescription;

	protected override void OnLoad(EventArgs e)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		exportNewHeader.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportNewHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		exportNewDescription.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExportNewDescription;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		SPList list = EcmCommonUrls.GetList(SPContext.Current.Web, EcmCommonUrls.Id.EDiscoverySavedSearchesList);
		SPView val = list.DefaultView;
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val2 = item;
			if (val2.BaseViewID == "7")
			{
				val = val2;
				break;
			}
		}
		listView.ViewFlag = "1";
		((BaseXsltListWebPart)listView).ViewGuid = val.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		((DataFormWebPart)listView).ListId = list.ID;
		((DataFormWebPart)listView).ListName = list.ID.ToString();
		listView.DisableViewSelectorMenu = true;
		listView.DisableSaveAsNewViewButton = true;
		listView.InplaceSearchEnabled = false;
		((Part)(object)listView).ChromeType = PartChromeType.None;
		((Control)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((WebPartPage)this).OnPreRender(e);
	}

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4);
		((WebPartPage)this).OnInit(e);
	}

	public void CancelBtn_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("", (SPRedirectFlags)16, ((Control)(object)this).Context);
	}
}
