using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class TagProfileWebPartPage : WebPartPage
{
	protected TagProfileTitleControl tagProfileTitle;

	protected PageLevelError pageLevelError;

	private Guid _termID;

	private string _termName;

	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		try
		{
			_termID = new Guid(((Control)(object)this).Page.Request[SocialTagUtility.TermIDQueryString]);
		}
		catch (ArgumentNullException)
		{
			((Control)(object)this).Visible = false;
			return;
		}
		catch (FormatException)
		{
			((Control)(object)this).Visible = false;
			return;
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		SocialItemType availableSocialItemType = SocialDataGlobal.GetAvailableSocialItemType(((Control)(object)this).Context);
		if (0 == (availableSocialItemType & SocialItemType.Tag))
		{
			tagProfileTitle.Enabled = false;
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
			foreach (WebPart webPart in currentWebPartManager.WebParts)
			{
				webPart.Enabled = false;
				webPart.Hidden = true;
			}
			pageLevelError.ErrorTextLocId = (LocStringId)7538;
		}
		else
		{
			Term term = SocialTagUtility.GetTerm(_termID);
			_termName = term.Name;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((WebPartPage)this).OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.TrackTab");
		}
		Control control = ((Page)this).Master.FindControl("PlaceHolderPageTitle");
		if (control != null)
		{
			string text = StringResourceManager.GetString((LocStringId)7537);
			if (!string.IsNullOrEmpty(_termName))
			{
				text = text + " - " + _termName;
			}
			control.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(text)));
		}
	}

	protected override void OnError(EventArgs e)
	{
		((TemplateControl)this).OnError(e);
		Exception lastError = ((Page)this).Server.GetLastError();
		ULS.SendTraceTag(1702063923u, ULSCat.msoulscat_MOSS_SocialData, ULSTraceLevel.High, "Exception in TagProfileWebPartPage. : {0}.", lastError);
		((Page)this).Server.ClearError();
		if (lastError is SqlException)
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)7539));
		}
		else
		{
			ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)7540));
		}
	}
}
