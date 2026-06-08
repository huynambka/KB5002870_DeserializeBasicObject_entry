using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:TaggedUrlListWebPart")]
public sealed class TaggedUrlListWebPart : WebPartLoc
{
	private Guid _termID;

	private string _termName;

	private bool _isAvailableSearch;

	private bool _isFASTSearch;

	private int scopeDay = 60;

	[DefaultValue(60)]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("TaggedUrl_ScopeDate", "Webpart__Custome_Property_Text", "TaggedUrl_ScopeDate")]
	[WebBrowsable(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int ScopeDay
	{
		get
		{
			return scopeDay;
		}
		set
		{
			scopeDay = value;
		}
	}

	private string MainID => ((Control)(object)this).ClientID + "mainArea";

	private string Main2ID => ((Control)(object)this).ClientID + "main2Area";

	private string ContentsID => ((Control)(object)this).ClientID + "contensArea";

	private string LoadingID => ((Control)(object)this).ClientID + "loadlingArea";

	private string ErrorID => ((Control)(object)this).ClientID + "errorArea";

	private string InitObjAllFunc => ((Control)(object)this).ClientID + "fnSwitchToAll";

	private string InitObjWithinFunc => ((Control)(object)this).ClientID + "fnSwitchToWithin";

	private string ObjAll => ((Control)(object)this).ClientID + "objAll";

	private string ObjWithin => ((Control)(object)this).ClientID + "objWithin";

	private string LnkIDAll => ((Control)(object)this).ClientID + "lnka";

	private string LnkIDWithin => ((Control)(object)this).ClientID + "lnkw";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		((Control)(object)this).OnLoad(e);
		if (!(((Control)(object)this).Page is TagProfileWebPartPage))
		{
			((WebControl)(object)this).Enabled = false;
			return;
		}
		try
		{
			_termID = new Guid(((Control)(object)this).Page.Request[SocialTagUtility.TermIDQueryString]);
			SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				_isAvailableSearch = false;
			}
			else
			{
				_isAvailableSearch = true;
				SearchServiceApplicationInfo searchServiceApplicationInfo = val.GetSearchServiceApplicationInfo();
				if (searchServiceApplicationInfo != null && (int)searchServiceApplicationInfo.DefaultSearchProvider == 2)
				{
					_isFASTSearch = true;
				}
			}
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
		catch (SearchServiceNotFoundException)
		{
			_isAvailableSearch = false;
		}
		if (((WebControl)(object)this).Enabled)
		{
			Term term = SocialTagUtility.GetTerm(_termID);
			_termName = term.Name;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)this).OnPreRender(e);
		if (((WebControl)(object)this).Enabled)
		{
			CssRegistration.Register("core.css");
			CssRegistration.Register("Themable/portal.css");
			CssRegistration.Register("socialdata.css");
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false, true);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.Core.js", false, true);
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SocialTag.js", false, true);
			RenderScript();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (!((WebControl)(object)this).Enabled)
		{
			writer.Write("<div disabled=\"disabled\">");
			writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7572)));
			writer.Write("</div>");
			return;
		}
		if (!_isFASTSearch)
		{
			writer.Write("<div class='ms-taggedItemsView'>");
			writer.Write("<span class='view'>" + StringResourceManager.GetString((LocStringId)7547) + " </span>");
			writer.Write(CreateLinkAllHtml());
			writer.Write(" | ");
			writer.Write(CreateLinkWithinHtml());
			writer.Write("</div>");
		}
		writer.Write("<span id=\"" + MainID + "\"></span>");
		writer.Write("<span id=\"" + Main2ID + "\"></span>");
		writer.Write("<div id=\"" + ContentsID + "\"></div>");
		writer.Write("<div id=\"" + LoadingID + "\" style=\"display:none\"><center><img src=\"" + ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "hig_progcircle_loading24.gif") + "\" alt=\"" + StringResourceManager.GetString((LocStringId)6000) + "\" style=\"border-width:0px;margin-top:5px;\" /></center></div>");
		writer.Write("<div style=\"display:none;padding:5px;\" class=\"ms-errorinl\" id=\"" + ErrorID + "\">");
		writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7553)));
		writer.Write("</div>");
	}

	private void RenderScript()
	{
		string text = SearchUrlHandler.BuildSearchUrlWithKeyword("SocialTagId:\"" + _termID.ToString("D", CultureInfo.InvariantCulture) + "\"");
		string text2 = WCUtil.EcmaText(false, (LocStringId)7543, SPHttpUtility.HtmlEncode(_termName), SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text)));
		if (!_isFASTSearch)
		{
			string value = WCUtil.EcmaText(true, (LocStringId)7541, _termName);
			string value2 = WCUtil.EcmaText(false, (LocStringId)7544, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(text)));
			string value3 = WCUtil.EcmaText(htmlEncode: true, (LocStringId)7545);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var " + ObjAll + ";");
			stringBuilder.Append("function ");
			stringBuilder.Append(InitObjAllFunc);
			stringBuilder.Append("(){var o = new Microsoft.SharePoint.SocialData.TaggedSearchControl($get('");
			stringBuilder.Append(MainID);
			stringBuilder.Append("'),$get('");
			stringBuilder.Append(ContentsID);
			stringBuilder.Append("'),$get('");
			stringBuilder.Append(LoadingID);
			stringBuilder.Append("'),$get('");
			stringBuilder.Append(ErrorID);
			stringBuilder.Append("'));");
			stringBuilder.Append("o['TermID']='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_termID.ToString("D", CultureInfo.InvariantCulture)));
			stringBuilder.Append("';");
			stringBuilder.Append("o['MaxItems']='");
			stringBuilder.Append("15");
			stringBuilder.Append("';");
			stringBuilder.Append("o['ResError']='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7553))));
			stringBuilder.Append("';");
			stringBuilder.Append("o['ResAltOfTag']='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7551))));
			stringBuilder.Append("';");
			stringBuilder.Append("o['MsgNoDataL1']='");
			stringBuilder.Append(value);
			stringBuilder.Append("';");
			stringBuilder.Append("o['MsgNoDataL2']='");
			stringBuilder.Append(text2);
			stringBuilder.Append("';");
			stringBuilder.Append("o['MsgSeeAll']='");
			stringBuilder.Append(value2);
			stringBuilder.Append("';");
			stringBuilder.Append("o['MsgUnavailableSearch']='");
			stringBuilder.Append(value3);
			stringBuilder.Append("';");
			stringBuilder.Append("o['IsAvailableSearch']='");
			stringBuilder.Append(_isAvailableSearch ? '1' : '0');
			stringBuilder.Append("';");
			stringBuilder.Append(ObjAll + " = o;");
			stringBuilder.Append("o.initialize();");
			stringBuilder.Append("}");
			stringBuilder.Append("ExecuteOrDelayUntilScriptLoaded(");
			stringBuilder.Append(InitObjAllFunc);
			stringBuilder.Append(",'SocialTag.js');");
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), InitObjAllFunc, stringBuilder.ToString());
		}
		string value4 = WCUtil.EcmaText(true, (LocStringId)7542, _termName, scopeDay.ToString(CultureInfo.InvariantCulture));
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("var " + ObjWithin + ";");
		stringBuilder2.Append("function ");
		stringBuilder2.Append(InitObjWithinFunc);
		stringBuilder2.Append("(){");
		stringBuilder2.Append("var o = new Microsoft.SharePoint.SocialData.TaggedUrlList($get('");
		stringBuilder2.Append(Main2ID);
		stringBuilder2.Append("'),$get('");
		stringBuilder2.Append(ContentsID);
		stringBuilder2.Append("'),$get('");
		stringBuilder2.Append(LoadingID);
		stringBuilder2.Append("'),$get('");
		stringBuilder2.Append(ErrorID);
		stringBuilder2.Append("'));");
		stringBuilder2.Append("o[\"ScopeDay\"]=");
		stringBuilder2.Append(checked(-1 * ScopeDay).ToString(CultureInfo.InvariantCulture));
		stringBuilder2.Append(";");
		stringBuilder2.Append("o[\"TermID\"]='");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_termID.ToString("D", CultureInfo.InvariantCulture)));
		stringBuilder2.Append("';");
		stringBuilder2.Append("o[\"TermName\"]='");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_termName));
		stringBuilder2.Append("';");
		stringBuilder2.Append("o[\"ResTaggedBy\"]='");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)7555)));
		stringBuilder2.Append("';");
		stringBuilder2.Append("o[\"ResPersonCount\"]='");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7556))));
		stringBuilder2.Append("';");
		stringBuilder2.Append("o[\"ResDialgTitle\"]='");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7557))));
		stringBuilder2.Append("';");
		stringBuilder2.Append("o[\"ResAltOfPeople\"]='");
		stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)7550))));
		stringBuilder2.Append("';");
		stringBuilder2.Append("o['MsgNoDataL1']='");
		stringBuilder2.Append(value4);
		stringBuilder2.Append("';");
		stringBuilder2.Append("o['MsgNoDataL2']='");
		stringBuilder2.Append((!_isFASTSearch) ? text2 : string.Empty);
		stringBuilder2.Append("';");
		stringBuilder2.Append(ObjWithin + " = o;");
		if (_isFASTSearch)
		{
			stringBuilder2.Append("o.initialize();");
		}
		stringBuilder2.Append("}");
		stringBuilder2.Append("ExecuteOrDelayUntilScriptLoaded(");
		stringBuilder2.Append(InitObjWithinFunc);
		stringBuilder2.Append(",'SocialTag.js');");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), InitObjWithinFunc, stringBuilder2.ToString());
	}

	private string CreateLinkAllHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a id='");
		stringBuilder.Append(LnkIDAll);
		stringBuilder.Append("' class='select' href='javascript:;' onclick=\"javascript:$get('");
		stringBuilder.Append(ContentsID);
		stringBuilder.Append("').innerHTML='';");
		stringBuilder.Append("$get('" + LnkIDAll + "').className='select';");
		stringBuilder.Append("$get('" + LnkIDWithin + "').className='default';");
		stringBuilder.Append(ObjAll);
		stringBuilder.Append(".initialize();return false;");
		stringBuilder.Append("\">");
		stringBuilder.Append(WCUtil.Text(htmlEncode: true, (LocStringId)7548));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}

	private string CreateLinkWithinHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<a id='");
		stringBuilder.Append(LnkIDWithin);
		stringBuilder.Append("' class='default' href='javascript:;' onclick=\"javascript:$get('");
		stringBuilder.Append(ContentsID);
		stringBuilder.Append("').innerHTML='';");
		stringBuilder.Append("$get('" + LnkIDAll + "').className='default';");
		stringBuilder.Append("$get('" + LnkIDWithin + "').className='select';");
		stringBuilder.Append(ObjWithin);
		stringBuilder.Append(".initialize();return false;");
		stringBuilder.Append("\">");
		stringBuilder.Append(WCUtil.Text(true, (LocStringId)7549, scopeDay.ToString(CultureInfo.InvariantCulture)));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}
}
