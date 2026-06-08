using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

public class PwaSettingsPage : LayoutsPageBase
{
	private SPList _list;

	private PwaSettings _settings;

	protected HyperLink ReloadLink;

	protected HyperLink onetidListHlink;

	protected HyperLink ListSettingsLink;

	protected Button OkButton;

	protected Button CancelButton;

	protected Label ErrorLabel;

	protected TableHeaderCell HeaderCell1;

	protected TableHeaderCell HeaderCell2;

	protected TableHeaderCell HeaderCell3;

	public HyperLink CreateECFLink { get; set; }

	public Table MapTable { get; set; }

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected void Page_Load(object sender, EventArgs e)
	{
		_settings = new PwaSettings(this);
		if (!_settings.CheckPermissions())
		{
			throw new ProjectServerUnauthorizedAccessException();
		}
		_settings.Page_Load();
		_list = SPContext.Current.List;
		((Page)this).MaintainScrollPositionOnPostBack = true;
		onetidListHlink.NavigateUrl = SPHttpUtility.UrlPathEncode(SPContext.Current.List.DefaultViewUrl, true);
		onetidListHlink.Text = SPHttpUtility.HtmlEncode(SPContext.Current.List.Title);
		ListSettingsLink.NavigateUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl($"~sitecollection/{SPUtility.ContextLayoutsFolder}/listedit.aspx?List={SPContext.Current.List.ID.ToString(string.Empty, CultureInfo.InvariantCulture)}");
		HorizontalAlign horizontalAlign = ((!SPContext.Current.RegionalSettings.IsUIRightToLeft) ? HorizontalAlign.Left : HorizontalAlign.Right);
		HeaderCell1.HorizontalAlign = horizontalAlign;
		HeaderCell2.HorizontalAlign = horizontalAlign;
		HeaderCell3.HorizontalAlign = horizontalAlign;
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		string invalidMappings = _settings.GetInvalidMappings();
		if (!string.IsNullOrEmpty(invalidMappings))
		{
			ErrorLabel.Text = PJUtility.GetLocalizedString("PROJECT_PWASETTINGS_DOUBLE_MAP_ERR", invalidMappings);
		}
		else
		{
			_settings.SaveMappings();
			SPUtility.Redirect("listedit.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(_list.ID), (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}
}
