using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:VisualBestBet")]
public class VisualBestBetWebPart : WebPart
{
	private QueryManager queryManager;

	internal IQueryUIError error;

	private IList<VisualBestBetHelper> visualBestBets;

	private int iframeHeight = 150;

	private bool _ShowMessages;

	private QueryId _qryID;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int IFrameHeight
	{
		get
		{
			return iframeHeight;
		}
		set
		{
			iframeHeight = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_ShowMessages", "", "SearchResults_ShowMessages_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowMessages
	{
		get
		{
			return _ShowMessages;
		}
		set
		{
			_ShowMessages = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_QueryId", "", "SearchResults_QueryId_ToolTip")]
	[WebBrowsable(true)]
	public QueryId QueryID
	{
		get
		{
			return _qryID;
		}
		set
		{
			_qryID = value;
		}
	}

	public VisualBestBetWebPart()
	{
		error = WebPartPlatform.Current.CreateQueryUIErrorObject();
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			queryManager = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryID).QueryManager;
			((WebPart)this).OnInit(e);
		}
		catch (Exception ex)
		{
			error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
		}
	}

	public override ToolPart[] GetToolParts()
	{
		ToolPart[] array = (ToolPart[])(object)new ToolPart[((WebPart)this).GetToolParts().Length + 1];
		array[0] = (ToolPart)(object)new VisualBestBetToolPart();
		int num = 1;
		ToolPart[] toolParts = ((WebPart)this).GetToolParts();
		foreach (ToolPart val in toolParts)
		{
			array[num++] = val;
		}
		return array;
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			FullResultLocationList fullResultLocationList = null;
			foreach (LocationList item in queryManager)
			{
				if (item is FullResultLocationList)
				{
					fullResultLocationList = (FullResultLocationList)item;
				}
			}
			if (fullResultLocationList == null)
			{
				return;
			}
			foreach (Location item2 in fullResultLocationList)
			{
				if (item2.LocationRuntime is FASTSearchRuntime fASTSearchRuntime)
				{
					visualBestBets = fASTSearchRuntime.VisualBestBets;
					break;
				}
			}
			if (visualBestBets == null || visualBestBets.Count == 0)
			{
				((Part)(object)this).ChromeState = PartChromeState.Minimized;
				if ((SPContext.Current != null && SPContext.Current.IsDesignTime) || ((Control)(object)this).Parent is WebPartPreview)
				{
					((Part)(object)this).ChromeState = PartChromeState.Normal;
				}
			}
			else
			{
				((Part)(object)this).ChromeState = PartChromeState.Normal;
			}
			((Control)this).OnLoad(e);
		}
		catch (Exception ex)
		{
			error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, ShowMessages));
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (SPContext.Current != null && SPContext.Current.IsDesignTime)
		{
			output.Write("<p>");
			output.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.VisualBestBetPreviewString));
			output.Write("</p>");
			return;
		}
		if (((Control)(object)this).Parent is WebPartPreview)
		{
			output.Write("<p>");
			output.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.VisualBestBetPreviewString));
			output.Write("</p>");
			return;
		}
		if (visualBestBets != null)
		{
			foreach (VisualBestBetHelper visualBestBet in visualBestBets)
			{
				string displayTitle = ((WebPart)this).DisplayTitle;
				output.AddAttribute("title", HttpUtility.HtmlEncode(displayTitle), fEndode: false);
				output.AddAttribute("scrolling", "no", fEndode: false);
				output.AddAttribute("frameborder", "0px", fEndode: false);
				output.AddAttribute("class", "srch-ext-visualbestbet", fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Height, IFrameHeight + "px", fEncode: false);
				output.AddAttribute("src", visualBestBet.Uri);
				output.RenderBeginTag(HtmlTextWriterTag.Iframe);
				output.RenderEndTag();
			}
		}
		((WebPart)this).RenderWebPart(output);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		string stringByStringId = WebPartPlatform.Current.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return ((WebPart)this).LoadResource(strId);
	}
}
