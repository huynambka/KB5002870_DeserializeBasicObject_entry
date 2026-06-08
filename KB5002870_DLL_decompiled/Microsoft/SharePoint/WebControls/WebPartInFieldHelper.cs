using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal class WebPartInFieldHelper
{
	internal const string s_strWebPart = "ms-rtestate-read ";

	internal const int i_GuidLen = 36;

	private BaseFieldControl m_bfc;

	private bool? m_mayHaveWebParts;

	private Microsoft.SharePoint.WebPartPages.WebPartZone m_wpz;

	private HttpContext Context => m_bfc.InternalContext;

	private SPWeb Web => m_bfc.Web;

	private Page Page => m_bfc.Page;

	private Control Parent => m_bfc.Parent;

	private SPField Field => m_bfc.Field;

	private SPContext ItemContext => m_bfc.ItemContext;

	internal bool MayHaveWebParts
	{
		get
		{
			if (!m_mayHaveWebParts.HasValue)
			{
				m_mayHaveWebParts = false;
				SPListItem listItem = ItemContext.ListItem;
				if (listItem != null)
				{
					string text = listItem.GetFieldValue("FileRef") as string;
					string text2 = null;
					if (Context != null && Context.Request != null && Context.Request.FilePath != null)
					{
						text2 = HttpUtility.UrlDecode(Context.Request.FilePath).ToLowerInvariant();
					}
					if (text != null)
					{
						text = HttpUtility.UrlDecode(text).ToLowerInvariant();
						if (text.EndsWith(".aspx") && text == text2)
						{
							m_mayHaveWebParts = true;
						}
					}
				}
			}
			return m_mayHaveWebParts.Value;
		}
	}

	internal SPWebPartManager Wpmgr
	{
		get
		{
			if (Web == null)
			{
				return null;
			}
			return Web.WebPartManager;
		}
	}

	internal Microsoft.SharePoint.WebPartPages.WebPartZone HiddenZone
	{
		get
		{
			if (m_wpz == null && Wpmgr != null)
			{
				m_wpz = Wpmgr.FindWikiWebPartZone();
			}
			return m_wpz;
		}
	}

	internal bool WpcmEnabled => MayHaveWebParts;

	private bool IgnoreWebpartDeletion => WikiPageWebPartSaver.ShouldRichTextFieldIgnoreWebPartDeletion(Page);

	internal WebPartInFieldHelper(BaseFieldControl fieldControl)
	{
		m_bfc = fieldControl;
	}

	internal void OnWebPartDeleted(object sender, WebPartEventArgs args)
	{
		if (IgnoreWebpartDeletion || !(args.WebPart is Microsoft.SharePoint.WebPartPages.WebPart { ZoneID: "wpz" } webPart))
		{
			return;
		}
		SPListItem listItem = ItemContext.ListItem;
		string text = listItem[Field.InternalName] as string;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Guid guid = Utility.IDToStorageKey(webPart.ID);
		if (guid != Guid.Empty)
		{
			string text2 = WikiPageWebPartSaver.RemoveWebPartPlaceHolder(text, guid);
			if (text2 != text)
			{
				listItem[Field.InternalName] = text;
				listItem.Update();
			}
		}
	}

	internal void RegisterScriptsForWebParts()
	{
		if (!WpcmEnabled)
		{
			return;
		}
		Control control = Context.Items["WikiField"] as Control;
		if (control == null)
		{
			control = Page;
		}
		string initWpcmScript = WikiEditPage.GetInitWpcmScript(Wpmgr, reset: false);
		string text = null;
		if (!string.IsNullOrEmpty(initWpcmScript))
		{
			text = initWpcmScript + "InitPageEditor();";
		}
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (current != null && current.IsInAsyncPostBack)
		{
			ScriptLink.RegisterForControl(control, Page, "form.js", SPUtility.ContextCompatibilityLevel < 15, defer: false, loadAfterUI: false, null, injectNoDefer: true, controlRegistration: true);
			ScriptLink.RegisterForControl(control, Page, "wpcm.js", localizable: false, defer: false, loadAfterUI: false, null, injectNoDefer: true, controlRegistration: true);
			ScriptLink.RegisterForControl(control, Page, "inplview.js", localizable: false, defer: false, loadAfterUI: false, null, injectNoDefer: true, controlRegistration: true);
			ScriptLink.RegisterForControl(control, Page, "SP.UI.Rte.js", localizable: false, defer: false, loadAfterUI: false, null, injectNoDefer: true, controlRegistration: true);
			ScriptLink.RegisterForControl(control, Page, "SP.js", localizable: false, defer: false, loadAfterUI: false, null, injectNoDefer: true, controlRegistration: true);
			ScriptLink.RegisterForControl(control, Page, "SP.Runtime.js", localizable: false, defer: false, loadAfterUI: false, null, injectNoDefer: true, controlRegistration: true);
			SPPageContentManager.RegisterStartupScript(control, typeof(FormField), "wpcm2", "var _fV4UI = true;var vurlLayouts = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(Web.ServerRelativeUrl + ((Web.ServerRelativeUrl == "/") ? SPUtility.ContextLayoutsFolder : ("/" + SPUtility.ContextLayoutsFolder))) + "\";");
			if (!string.IsNullOrEmpty(text))
			{
				SPPageContentManager.RegisterStartupScript(control, typeof(FormField), "rte3", text);
			}
		}
		else
		{
			ScriptLink.RegisterScriptAfterUI(control, Page, "wpcm.js", localizable: false, defer: true);
			ScriptLink.RegisterScriptAfterUI(control, Page, "inplview.js", localizable: false, defer: true);
			SPPageContentManager.RegisterClientScriptBlock(control, typeof(FormField), "wpcm2", "var _fV4UI = true;var vurlLayouts = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(Web.ServerRelativeUrl + ((Web.ServerRelativeUrl == "/") ? SPUtility.ContextLayoutsFolder : ("/" + SPUtility.ContextLayoutsFolder))) + "\";");
			if (!string.IsNullOrEmpty(text))
			{
				SPPageContentManager.RegisterStartupScript(control, typeof(FormField), "rte3", "\r\nExecuteOrDelayUntilScriptLoaded(\r\n    function(){\r\n        ExecuteOrDelayUntilScriptLoaded(function(){" + text + "},'wpcm.js');\r\n    },\r\n    'core.js');");
			}
		}
	}

	internal void RenderHtmlWithWebParts(HtmlTextWriter output, SPChunkedStringBuffer bufHtml)
	{
		if (Wpmgr == null)
		{
			bufHtml.WriteTo(output);
			return;
		}
		if (HiddenZone == null)
		{
			bufHtml.WriteTo(output);
			return;
		}
		WebPartCollection webParts = HiddenZone.WebParts;
		IDictionary<string, System.Web.UI.WebControls.WebParts.WebPart> dictionary = new Dictionary<string, System.Web.UI.WebControls.WebParts.WebPart>();
		foreach (System.Web.UI.WebControls.WebParts.WebPart item in webParts)
		{
			dictionary[item.ID] = item;
		}
		int num = bufHtml.IndexOf("ms-rtestate-read ");
		int num2 = 0;
		while (num > 0)
		{
			int i = num + "ms-rtestate-read ".Length;
			if (bufHtml.Length - i > 36)
			{
				string text = bufHtml.Substring(i, 36);
				if (SPUtility.IsGuid(text))
				{
					for (i += 36; i < bufHtml.Length && bufHtml[i] != '>'; i++)
					{
					}
					if (i < bufHtml.Length)
					{
						i++;
					}
					bufHtml.WriteTo(output, num2, i - num2);
					string key = "g_" + text.Replace("-", "_");
					if (dictionary.ContainsKey(key))
					{
						System.Web.UI.WebControls.WebParts.WebPart part = dictionary[key];
						if (SPUtility.IsCompatibilityLevel15Up)
						{
							HiddenZone.RenderZoneCell(output, bMoreParts: false, part);
						}
						else
						{
							output.Write("<table style='width:100%' cellpadding='0' cellspacing='0'><tr>");
							HiddenZone.RenderZoneCell(output, bMoreParts: false, part);
							output.Write("</tr></table>");
						}
					}
					num2 = i;
				}
			}
			num = bufHtml.IndexOf("ms-rtestate-read ", i);
		}
		if (num2 < bufHtml.Length)
		{
			bufHtml.WriteTo(output, num2, bufHtml.Length - num2);
		}
	}

	internal void RegisterScriptsForWebPartUpdates()
	{
		ScriptManager current = ScriptManager.GetCurrent(Page);
		if (current == null || !current.IsInAsyncPostBack || Context.Request.Browser.Browser == "Firefox")
		{
			Control parent = Parent;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (typeof(vwpcm) != 'undefined') {vwpcm.SetWpcmVal();}");
			ScriptManager.RegisterOnSubmitStatement(parent, typeof(FormField), "setWpcmVal", stringBuilder.ToString());
		}
	}

	internal int SaveWebPartUpdates()
	{
		WikiPageWebPartSaver.SaveWebPartsInRichText(Wpmgr);
		return 0;
	}

	internal string RemoveWebPartsRendering(string strOrig)
	{
		string result = strOrig;
		if (!string.IsNullOrEmpty(strOrig))
		{
			result = WikiPageWebPartSaver.RemoveWebPartsRendering(Wpmgr, strOrig);
		}
		return result;
	}
}
