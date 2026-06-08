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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DF0 RID: 11760
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class TilesViewWebPart : WebPart
	{
		// Token: 0x17009420 RID: 37920
		// (get) Token: 0x0601C82F RID: 116783 RVA: 0x009BDC77 File Offset: 0x009BBE77
		// (set) Token: 0x0601C830 RID: 116784 RVA: 0x009BDC7F File Offset: 0x009BBE7F
		[WebBrowsable(false)]
		[DefaultValue("1")]
		[Personalizable(PersonalizationScope.Shared)]
		public string BaseViewID { get; set; }

		// Token: 0x17009421 RID: 37921
		// (get) Token: 0x0601C831 RID: 116785 RVA: 0x009BDC88 File Offset: 0x009BBE88
		protected virtual string CustomContextInfoJson
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17009422 RID: 37922
		// (get) Token: 0x0601C832 RID: 116786 RVA: 0x009BDC8F File Offset: 0x009BBE8F
		protected virtual string JSLink
		{
			get
			{
				return "SP.UI.TileView.js";
			}
		}

		// Token: 0x17009423 RID: 37923
		// (get) Token: 0x0601C833 RID: 116787 RVA: 0x009BDC96 File Offset: 0x009BBE96
		protected virtual int ListTemplateType
		{
			get
			{
				return 170;
			}
		}

		// Token: 0x17009424 RID: 37924
		// (get) Token: 0x0601C834 RID: 116788 RVA: 0x009BDC9D File Offset: 0x009BBE9D
		protected virtual string ViewName
		{
			get
			{
				return "GettingStarted";
			}
		}

		// Token: 0x17009425 RID: 37925
		// (get) Token: 0x0601C835 RID: 116789
		protected abstract string ViewTitle { get; }

		// Token: 0x0601C836 RID: 116790
		protected abstract TileData[] GetTiles();

		// Token: 0x0601C837 RID: 116791 RVA: 0x009BDCA4 File Offset: 0x009BBEA4
		protected virtual string GetWebPartQualifier()
		{
			return base.Qualifier;
		}

		// Token: 0x0601C838 RID: 116792 RVA: 0x009BDCE0 File Offset: 0x009BBEE0
		private string BuildJsonData(StringBuilder jsonBuilder)
		{
			List<SPFeatureDefinition> list = null;
			jsonBuilder.Append("[");
			TileData[] tiles = this.GetTiles();
			if (tiles != null)
			{
				Array.Sort<TileData>(tiles, delegate(TileData t1, TileData t2)
				{
					if (t1 == null || t2 == null)
					{
						throw new ArgumentNullException("TileData cannot be null");
					}
					return t1.TileOrder.CompareTo(t2.TileOrder);
				});
				int num = 0;
				int i = 0;
				while (i < tiles.Length)
				{
					TileData tileData = tiles[i];
					if (!(tileData.VisibilityFeatureID != Guid.Empty))
					{
						goto IL_00CF;
					}
					bool flag = true;
					if (list == null && SPContext.Current != null)
					{
						list = SPElementProvider.GetFeatureGuids(SPContext.Current.Web, null, null);
					}
					if (list != null)
					{
						foreach (SPFeatureDefinition spfeatureDefinition in list)
						{
							if (spfeatureDefinition.FeatureId.Equals(tileData.VisibilityFeatureID))
							{
								flag = false;
								break;
							}
						}
					}
					if (!flag)
					{
						goto IL_00CF;
					}
					IL_00EB:
					i++;
					continue;
					IL_00CF:
					if (num > 0)
					{
						jsonBuilder.Append(",");
					}
					tileData.WriteTo(jsonBuilder);
					num++;
					goto IL_00EB;
				}
			}
			jsonBuilder.Append("]");
			return jsonBuilder.ToString();
		}

		// Token: 0x17009426 RID: 37926
		// (get) Token: 0x0601C839 RID: 116793 RVA: 0x009BDE08 File Offset: 0x009BC008
		private int ViewCounter
		{
			get
			{
				if (this._viewCounter < 0)
				{
					this._viewCounter = XsltListViewWebPart._viewCounter;
					XsltListViewWebPart._viewCounter++;
				}
				return this._viewCounter;
			}
		}

		// Token: 0x0601C83A RID: 116794 RVA: 0x009BDE30 File Offset: 0x009BC030
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ScriptLink.Register(this, this.Page, "clienttemplates.js", false, false);
			ScriptLink.RegisterEachJSLink(this, this.Page, this.JSLink);
			this.RenderListData();
		}

		// Token: 0x0601C83B RID: 116795 RVA: 0x009BDE64 File Offset: 0x009BC064
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			try
			{
				writer.AddAttribute("id", "script" + this.GetWebPartQualifier());
				writer.RenderBeginTag("div");
				writer.RenderEndTag();
				writer.AddAttribute("id", "scriptPaging" + this.GetWebPartQualifier());
				writer.RenderBeginTag("div");
				writer.RenderEndTag();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1958920U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}:{1}", new object[]
				{
					"GettingStartedWebPart.RenderWebPart:Exception",
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0601C83C RID: 116796 RVA: 0x009BDF10 File Offset: 0x009BC110
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601C83D RID: 116797 RVA: 0x009BDF14 File Offset: 0x009BC114
		private void RenderListData()
		{
			string listDataScript = this.GetListDataScript();
			if (!string.IsNullOrEmpty(listDataScript))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), this.GetWebPartQualifier(), listDataScript);
			}
		}

		// Token: 0x0601C83E RID: 116798 RVA: 0x009BDF48 File Offset: 0x009BC148
		private string GetListDataScript()
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			stringBuilder.Append("var ctx=new ContextInfo();ctx.wpq='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.GetWebPartQualifier()));
			stringBuilder.Append("';ctx.ctxId=");
			stringBuilder.Append(this.ViewCounter);
			stringBuilder.Append(";");
			stringBuilder.Append(this.CustomContextInfoJson);
			stringBuilder.Append("ctx.ListTitle='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.ViewTitle));
			stringBuilder.Append("';ctx.Templates={};ctx.BasePermissions=new BasePermissions();ctx.ListSchema={\"PagePath\":\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPEncode.UrlEncodeAsUrl(this.Page.Request.Path)));
			stringBuilder.Append("\"};ctx.ListData={\"Row\":");
			this.BuildJsonData(stringBuilder);
			stringBuilder.Append("};ctx.BaseViewID=");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.BaseViewID));
			stringBuilder.Append(";ctx.ListTemplateType=");
			stringBuilder.Append(this.ListTemplateType);
			stringBuilder.Append(";ctx.listBaseType=0;ctx.listTemplate=");
			stringBuilder.Append(this.ListTemplateType);
			stringBuilder.Append(";ctx.IsClientRendering=true;ctx.view='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.ViewName));
			stringBuilder.Append("';g_ctxDict['ctx");
			stringBuilder.Append(this.ViewCounter);
			stringBuilder.Append("']=ctx;ctx.bInitialRender=true;RenderListView(ctx, ctx.wpq);ctx.bInitialRender=false;");
			return stringBuilder.ToString();
		}

		// Token: 0x04017C57 RID: 97367
		private int _viewCounter = -1;
	}
}
