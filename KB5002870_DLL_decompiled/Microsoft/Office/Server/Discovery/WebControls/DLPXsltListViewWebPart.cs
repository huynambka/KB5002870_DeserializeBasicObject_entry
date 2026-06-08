using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DLPXsltListViewWebPart")]
public sealed class DLPXsltListViewWebPart : WebPart
{
	private string _listUrl;

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ConditionalRender { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DescTitle { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DescText { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ListUrl
	{
		get
		{
			return _listUrl;
		}
		set
		{
			_listUrl = value.Replace("\"", "");
		}
	}

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PartIconLarge { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string BaseViewID { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DescTitleUrl { get; set; }

	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string UsingFabricIcon { get; set; }

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (!(ConditionalRender == "1") || ShouldRenderWebPart())
		{
			writer.Write("<table width=\"100%\" cellpadding=\"0\" cellspacing=\"5\"><tr><td valign=\"top\" style=\"width: 100px;\"><a href=\"");
			writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(DescTitleUrl));
			writer.Write("\">");
			if (UsingFabricIcon == "true")
			{
				writer.Write("<i class=\"");
				writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(PartIconLarge));
				writer.Write("\"></i>");
			}
			else
			{
				writer.Write("<img src=");
				writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(PartIconLarge));
				writer.Write("/>");
			}
			writer.Write("</a></td>");
			writer.Write("<td><h2><a href=\"");
			writer.Write(SPHttpUtility.HtmlUrlAttributeEncode(DescTitleUrl));
			writer.Write("\">");
			writer.Write(SPHttpUtility.HtmlEncode(DescTitle));
			writer.Write("</a></h2>");
			writer.Write("<div class=\"ms-textLarge\">");
			writer.Write(SPHttpUtility.HtmlEncode(DescText));
			writer.Write("</div>");
			writer.Write("<div class='ms-webpart-zone ms-fullWidth'><div class='ms-webpartzone-cell ms-webpart-cell-vertical ms-fullWidth  s4-wpActive'");
			((WebPart)this).RenderWebPart(writer);
			writer.Write("</div></div></td></tr></table>");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		CssRegistration.Register("dlcicons.css");
	}

	protected override void OnLoad(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		((Control)this).OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		if (ConditionalRender == "1" && !ShouldRenderWebPart())
		{
			return;
		}
		XsltListViewWebPart val = new XsltListViewWebPart();
		SPWeb web = SPContext.Current.Web;
		if (web == null)
		{
			ULS.SendTraceTag(9209880u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "DLPXsltListViewWebPart createhChildControls:cannot get currentweb");
			return;
		}
		string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, ListUrl);
		SPList list = web.GetList(text);
		if (list == null)
		{
			ULS.SendTraceTag(9209881u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "DLPXsltListViewWebPart createhChildControls:cannot get list using listurl {0}", text);
			return;
		}
		SPView val2 = list.DefaultView;
		foreach (SPView item in (SPBaseCollection)list.Views)
		{
			SPView val3 = item;
			if (val3 != null && val3.BaseViewID.Equals(BaseViewID, StringComparison.OrdinalIgnoreCase))
			{
				val2 = val3;
				break;
			}
		}
		((DataFormWebPart)val).XmlDefinition = val2.HtmlSchemaXml;
		((BaseXsltListWebPart)val).ViewGuid = val2.ID.ToString("B");
		((DataFormWebPart)val).ListDisplayName = list.Title;
		((DataFormWebPart)val).ListUrl = text;
		((WebPart)(object)val).AllowConnect = true;
		val.DisableViewSelectorMenu = true;
		((Part)(object)val).ChromeType = PartChromeType.None;
		val.InplaceSearchEnabled = true;
		val.DisableSaveAsNewViewButton = true;
		((DataFormWebPart)val).PageSize = 3;
		((Control)(object)this).Controls.Add((Control)(object)val);
	}

	private bool ShouldRenderWebPart()
	{
		return !Utility.IsSPOOrDlpEnableHybrid();
	}
}
