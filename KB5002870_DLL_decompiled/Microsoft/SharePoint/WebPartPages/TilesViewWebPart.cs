using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TilesViewWebPart : WebPart
{
	private int _viewCounter = -1;

	[DefaultValue("1")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string BaseViewID { get; set; }

	protected virtual string CustomContextInfoJson => string.Empty;

	protected virtual string JSLink => "SP.UI.TileView.js";

	protected virtual int ListTemplateType => 170;

	protected virtual string ViewName => "GettingStarted";

	protected abstract string ViewTitle { get; }

	private int ViewCounter
	{
		get
		{
			if (_viewCounter < 0)
			{
				_viewCounter = XsltListViewWebPart._viewCounter;
				XsltListViewWebPart._viewCounter++;
			}
			return _viewCounter;
		}
	}

	protected abstract TileData[] GetTiles();

	protected virtual string GetWebPartQualifier()
	{
		return base.Qualifier;
	}

	private string BuildJsonData(StringBuilder jsonBuilder)
	{
		List<SPFeatureDefinition> list = null;
		jsonBuilder.Append("[");
		TileData[] tiles = GetTiles();
		if (tiles != null)
		{
			Array.Sort(tiles, delegate(TileData t1, TileData t2)
			{
				if (t1 == null || t2 == null)
				{
					throw new ArgumentNullException("TileData cannot be null");
				}
				return t1.TileOrder.CompareTo(t2.TileOrder);
			});
			int num = 0;
			foreach (TileData tileData in tiles)
			{
				if (tileData.VisibilityFeatureID != Guid.Empty)
				{
					bool flag = true;
					if (list == null && SPContext.Current != null)
					{
						list = SPElementProvider.GetFeatureGuids(SPContext.Current.Web, null, null);
					}
					if (list != null)
					{
						foreach (SPFeatureDefinition item in list)
						{
							if (item.FeatureId.Equals(tileData.VisibilityFeatureID))
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						continue;
					}
				}
				if (num > 0)
				{
					jsonBuilder.Append(",");
				}
				tileData.WriteTo(jsonBuilder);
				num++;
			}
		}
		jsonBuilder.Append("]");
		return jsonBuilder.ToString();
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.Register(this, Page, "clienttemplates.js", localizable: false, defer: false);
		ScriptLink.RegisterEachJSLink(this, Page, JSLink);
		RenderListData();
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		try
		{
			writer.AddAttribute("id", "script" + GetWebPartQualifier());
			writer.RenderBeginTag("div");
			writer.RenderEndTag();
			writer.AddAttribute("id", "scriptPaging" + GetWebPartQualifier());
			writer.RenderBeginTag("div");
			writer.RenderEndTag();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1958920u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}:{1}", "GettingStartedWebPart.RenderWebPart:Exception", ex.ToString());
			throw;
		}
	}

	protected internal override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private void RenderListData()
	{
		string listDataScript = GetListDataScript();
		if (!string.IsNullOrEmpty(listDataScript))
		{
			SPPageContentManager.RegisterStartupScript(Page, GetType(), GetWebPartQualifier(), listDataScript);
		}
	}

	private string GetListDataScript()
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.Append("var ctx=new ContextInfo();ctx.wpq='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(GetWebPartQualifier()));
		stringBuilder.Append("';ctx.ctxId=");
		stringBuilder.Append(ViewCounter);
		stringBuilder.Append(";");
		stringBuilder.Append(CustomContextInfoJson);
		stringBuilder.Append("ctx.ListTitle='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ViewTitle));
		stringBuilder.Append("';ctx.Templates={};ctx.BasePermissions=new BasePermissions();ctx.ListSchema={\"PagePath\":\"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPEncode.UrlEncodeAsUrl(Page.Request.Path)));
		stringBuilder.Append("\"};ctx.ListData={\"Row\":");
		BuildJsonData(stringBuilder);
		stringBuilder.Append("};ctx.BaseViewID=");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(BaseViewID));
		stringBuilder.Append(";ctx.ListTemplateType=");
		stringBuilder.Append(ListTemplateType);
		stringBuilder.Append(";ctx.listBaseType=0;ctx.listTemplate=");
		stringBuilder.Append(ListTemplateType);
		stringBuilder.Append(";ctx.IsClientRendering=true;ctx.view='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ViewName));
		stringBuilder.Append("';g_ctxDict['ctx");
		stringBuilder.Append(ViewCounter);
		stringBuilder.Append("']=ctx;ctx.bInitialRender=true;RenderListView(ctx, ctx.wpq);ctx.bInitialRender=false;");
		return stringBuilder.ToString();
	}
}
