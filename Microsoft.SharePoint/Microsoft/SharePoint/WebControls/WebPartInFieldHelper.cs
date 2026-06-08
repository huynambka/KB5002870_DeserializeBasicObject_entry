using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200229F RID: 8863
	internal class WebPartInFieldHelper
	{
		// Token: 0x06015C29 RID: 89129 RVA: 0x008553D9 File Offset: 0x008535D9
		internal WebPartInFieldHelper(BaseFieldControl fieldControl)
		{
			this.m_bfc = fieldControl;
		}

		// Token: 0x17006774 RID: 26484
		// (get) Token: 0x06015C2A RID: 89130 RVA: 0x008553E8 File Offset: 0x008535E8
		private HttpContext Context
		{
			get
			{
				return this.m_bfc.InternalContext;
			}
		}

		// Token: 0x17006775 RID: 26485
		// (get) Token: 0x06015C2B RID: 89131 RVA: 0x008553F5 File Offset: 0x008535F5
		private SPWeb Web
		{
			get
			{
				return this.m_bfc.Web;
			}
		}

		// Token: 0x17006776 RID: 26486
		// (get) Token: 0x06015C2C RID: 89132 RVA: 0x00855402 File Offset: 0x00853602
		private Page Page
		{
			get
			{
				return this.m_bfc.Page;
			}
		}

		// Token: 0x17006777 RID: 26487
		// (get) Token: 0x06015C2D RID: 89133 RVA: 0x0085540F File Offset: 0x0085360F
		private Control Parent
		{
			get
			{
				return this.m_bfc.Parent;
			}
		}

		// Token: 0x17006778 RID: 26488
		// (get) Token: 0x06015C2E RID: 89134 RVA: 0x0085541C File Offset: 0x0085361C
		private SPField Field
		{
			get
			{
				return this.m_bfc.Field;
			}
		}

		// Token: 0x17006779 RID: 26489
		// (get) Token: 0x06015C2F RID: 89135 RVA: 0x00855429 File Offset: 0x00853629
		private SPContext ItemContext
		{
			get
			{
				return this.m_bfc.ItemContext;
			}
		}

		// Token: 0x1700677A RID: 26490
		// (get) Token: 0x06015C30 RID: 89136 RVA: 0x00855438 File Offset: 0x00853638
		internal bool MayHaveWebParts
		{
			get
			{
				if (this.m_mayHaveWebParts == null)
				{
					this.m_mayHaveWebParts = new bool?(false);
					SPListItem listItem = this.ItemContext.ListItem;
					if (listItem != null)
					{
						string text = listItem.GetFieldValue("FileRef") as string;
						string text2 = null;
						if (this.Context != null && this.Context.Request != null && this.Context.Request.FilePath != null)
						{
							text2 = HttpUtility.UrlDecode(this.Context.Request.FilePath).ToLowerInvariant();
						}
						if (text != null)
						{
							text = HttpUtility.UrlDecode(text).ToLowerInvariant();
							if (text.EndsWith(".aspx") && text == text2)
							{
								this.m_mayHaveWebParts = new bool?(true);
							}
						}
					}
				}
				return this.m_mayHaveWebParts.Value;
			}
		}

		// Token: 0x1700677B RID: 26491
		// (get) Token: 0x06015C31 RID: 89137 RVA: 0x00855504 File Offset: 0x00853704
		internal SPWebPartManager Wpmgr
		{
			get
			{
				if (this.Web == null)
				{
					return null;
				}
				return this.Web.WebPartManager;
			}
		}

		// Token: 0x1700677C RID: 26492
		// (get) Token: 0x06015C32 RID: 89138 RVA: 0x0085551B File Offset: 0x0085371B
		internal Microsoft.SharePoint.WebPartPages.WebPartZone HiddenZone
		{
			get
			{
				if (this.m_wpz == null && this.Wpmgr != null)
				{
					this.m_wpz = this.Wpmgr.FindWikiWebPartZone();
				}
				return this.m_wpz;
			}
		}

		// Token: 0x1700677D RID: 26493
		// (get) Token: 0x06015C33 RID: 89139 RVA: 0x00855544 File Offset: 0x00853744
		internal bool WpcmEnabled
		{
			get
			{
				return this.MayHaveWebParts;
			}
		}

		// Token: 0x1700677E RID: 26494
		// (get) Token: 0x06015C34 RID: 89140 RVA: 0x0085554C File Offset: 0x0085374C
		private bool IgnoreWebpartDeletion
		{
			get
			{
				return WikiPageWebPartSaver.ShouldRichTextFieldIgnoreWebPartDeletion(this.Page);
			}
		}

		// Token: 0x06015C35 RID: 89141 RVA: 0x0085555C File Offset: 0x0085375C
		internal void OnWebPartDeleted(object sender, WebPartEventArgs args)
		{
			if (this.IgnoreWebpartDeletion)
			{
				return;
			}
			Microsoft.SharePoint.WebPartPages.WebPart webPart = args.WebPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart != null && webPart.ZoneID == "wpz")
			{
				SPListItem listItem = this.ItemContext.ListItem;
				string text = listItem[this.Field.InternalName] as string;
				if (!string.IsNullOrEmpty(text))
				{
					Guid guid = Utility.IDToStorageKey(webPart.ID);
					if (guid != Guid.Empty)
					{
						string text2 = WikiPageWebPartSaver.RemoveWebPartPlaceHolder(text, guid);
						if (text2 != text)
						{
							listItem[this.Field.InternalName] = text;
							listItem.Update();
						}
					}
				}
			}
		}

		// Token: 0x06015C36 RID: 89142 RVA: 0x00855608 File Offset: 0x00853808
		internal void RegisterScriptsForWebParts()
		{
			if (!this.WpcmEnabled)
			{
				return;
			}
			Control control = this.Context.Items["WikiField"] as Control;
			if (control == null)
			{
				control = this.Page;
			}
			string initWpcmScript = WikiEditPage.GetInitWpcmScript(this.Wpmgr, false);
			string text = null;
			if (!string.IsNullOrEmpty(initWpcmScript))
			{
				text = initWpcmScript + "InitPageEditor();";
			}
			ScriptManager current = ScriptManager.GetCurrent(this.Page);
			if (current != null && current.IsInAsyncPostBack)
			{
				ScriptLink.RegisterForControl(control, this.Page, "form.js", SPUtility.ContextCompatibilityLevel < 15, false, false, null, true, true, false, false);
				ScriptLink.RegisterForControl(control, this.Page, "wpcm.js", false, false, false, null, true, true, false, false);
				ScriptLink.RegisterForControl(control, this.Page, "inplview.js", false, false, false, null, true, true, false, false);
				ScriptLink.RegisterForControl(control, this.Page, "SP.UI.Rte.js", false, false, false, null, true, true, false, false);
				ScriptLink.RegisterForControl(control, this.Page, "SP.js", false, false, false, null, true, true, false, false);
				ScriptLink.RegisterForControl(control, this.Page, "SP.Runtime.js", false, false, false, null, true, true, false, false);
				SPPageContentManager.RegisterStartupScript(control, typeof(FormField), "wpcm2", "var _fV4UI = true;var vurlLayouts = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.Web.ServerRelativeUrl + ((this.Web.ServerRelativeUrl == "/") ? SPUtility.ContextLayoutsFolder : ("/" + SPUtility.ContextLayoutsFolder))) + "\";");
				if (!string.IsNullOrEmpty(text))
				{
					SPPageContentManager.RegisterStartupScript(control, typeof(FormField), "rte3", text);
					return;
				}
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(control, this.Page, "wpcm.js", false, true);
				ScriptLink.RegisterScriptAfterUI(control, this.Page, "inplview.js", false, true);
				SPPageContentManager.RegisterClientScriptBlock(control, typeof(FormField), "wpcm2", "var _fV4UI = true;var vurlLayouts = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.Web.ServerRelativeUrl + ((this.Web.ServerRelativeUrl == "/") ? SPUtility.ContextLayoutsFolder : ("/" + SPUtility.ContextLayoutsFolder))) + "\";");
				if (!string.IsNullOrEmpty(text))
				{
					SPPageContentManager.RegisterStartupScript(control, typeof(FormField), "rte3", "\r\nExecuteOrDelayUntilScriptLoaded(\r\n    function(){\r\n        ExecuteOrDelayUntilScriptLoaded(function(){" + text + "},'wpcm.js');\r\n    },\r\n    'core.js');");
				}
			}
		}

		// Token: 0x06015C37 RID: 89143 RVA: 0x00855864 File Offset: 0x00853A64
		internal void RenderHtmlWithWebParts(HtmlTextWriter output, SPChunkedStringBuffer bufHtml)
		{
			if (this.Wpmgr == null)
			{
				bufHtml.WriteTo(output);
				return;
			}
			if (this.HiddenZone == null)
			{
				bufHtml.WriteTo(output);
				return;
			}
			WebPartCollection webParts = this.HiddenZone.WebParts;
			IDictionary<string, global::System.Web.UI.WebControls.WebParts.WebPart> dictionary = new Dictionary<string, global::System.Web.UI.WebControls.WebParts.WebPart>();
			foreach (object obj in webParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				dictionary[webPart.ID] = webPart;
			}
			int i = bufHtml.IndexOf("ms-rtestate-read ");
			int num = 0;
			while (i > 0)
			{
				int num2 = i + "ms-rtestate-read ".Length;
				if (bufHtml.Length - num2 > 36)
				{
					string text = bufHtml.Substring(num2, 36);
					if (SPUtility.IsGuid(text))
					{
						num2 += 36;
						while (num2 < bufHtml.Length && bufHtml[num2] != '>')
						{
							num2++;
						}
						if (num2 < bufHtml.Length)
						{
							num2++;
						}
						bufHtml.WriteTo(output, num, num2 - num);
						string text2 = "g_" + text.Replace("-", "_");
						if (dictionary.ContainsKey(text2))
						{
							global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = dictionary[text2];
							if (SPUtility.IsCompatibilityLevel15Up)
							{
								this.HiddenZone.RenderZoneCell(output, false, webPart2);
							}
							else
							{
								output.Write("<table style='width:100%' cellpadding='0' cellspacing='0'><tr>");
								this.HiddenZone.RenderZoneCell(output, false, webPart2);
								output.Write("</tr></table>");
							}
						}
						num = num2;
					}
				}
				i = bufHtml.IndexOf("ms-rtestate-read ", num2);
			}
			if (num < bufHtml.Length)
			{
				bufHtml.WriteTo(output, num, bufHtml.Length - num);
			}
		}

		// Token: 0x06015C38 RID: 89144 RVA: 0x00855A28 File Offset: 0x00853C28
		internal void RegisterScriptsForWebPartUpdates()
		{
			ScriptManager current = ScriptManager.GetCurrent(this.Page);
			if (current == null || !current.IsInAsyncPostBack || this.Context.Request.Browser.Browser == "Firefox")
			{
				Control parent = this.Parent;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("if (typeof(vwpcm) != 'undefined') {vwpcm.SetWpcmVal();}");
				ScriptManager.RegisterOnSubmitStatement(parent, typeof(FormField), "setWpcmVal", stringBuilder.ToString());
			}
		}

		// Token: 0x06015C39 RID: 89145 RVA: 0x00855AA1 File Offset: 0x00853CA1
		internal int SaveWebPartUpdates()
		{
			WikiPageWebPartSaver.SaveWebPartsInRichText(this.Wpmgr);
			return 0;
		}

		// Token: 0x06015C3A RID: 89146 RVA: 0x00855AB0 File Offset: 0x00853CB0
		internal string RemoveWebPartsRendering(string strOrig)
		{
			string text = strOrig;
			if (!string.IsNullOrEmpty(strOrig))
			{
				text = WikiPageWebPartSaver.RemoveWebPartsRendering(this.Wpmgr, strOrig);
			}
			return text;
		}

		// Token: 0x0400E018 RID: 57368
		internal const string s_strWebPart = "ms-rtestate-read ";

		// Token: 0x0400E019 RID: 57369
		internal const int i_GuidLen = 36;

		// Token: 0x0400E01A RID: 57370
		private BaseFieldControl m_bfc;

		// Token: 0x0400E01B RID: 57371
		private bool? m_mayHaveWebParts;

		// Token: 0x0400E01C RID: 57372
		private Microsoft.SharePoint.WebPartPages.WebPartZone m_wpz;
	}
}
