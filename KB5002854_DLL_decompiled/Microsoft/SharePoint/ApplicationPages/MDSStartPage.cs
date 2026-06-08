using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class MDSStartPage : UnsecuredLayoutsPageBase
{
	protected override bool AllowAnonymousAccess => true;

	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreInit(e);
		if (SPContext.Current.Site.CompatibilityLevel < 15)
		{
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)0, SPContext.Current.HttpRequestContext);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MDSStartAppCache)) || (SPContext.Current == null && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.MDSStartAppCache)))
		{
			CacheManifestLink val = new CacheManifestLink();
			val.src = "mdsstartappcachemanifest.aspx";
			val.ReloadOnUpdateReady = true;
			val.ExpFeature = "MDSStartAppCache";
			((Control)(object)this).Controls.Add((Control)(object)val);
		}
		((Page)this).Response.Cache.SetCacheability(HttpCacheability.Private);
		((Page)this).Response.Cache.SetExpires(DateTime.Now.AddSeconds(86400.0).ToUniversalTime());
		((Page)this).Response.Cache.SetOmitVaryStar(omit: true);
		((Page)this).Response.Cache.SetMaxAge(new TimeSpan(1, 0, 0, 0, 0));
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, "start.js", false, false);
		((Control)(object)this).Page.Form.Attributes["onsubmit"] = "if (typeof(_spFormOnSubmitWrapper) == \"function\") return _spFormOnSubmitWrapper();";
		Page page = ((Control)(object)this).Page;
		DeltaPage val = (DeltaPage)(object)((page is DeltaPage) ? page : null);
		if (val != null && DeltaPage.IsStartPage)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(StartScript), "filesVerify", "\r\nvar filesExist = true;\r\nif (typeof(initJsLoaded) === 'undefined') { filesExist = false; }\r\nelse if (typeof(Sys) === 'undefined') { filesExist = false; }\r\nelse if (typeof(Sys.WebForms) === 'undefined') { filesExist = false; }\r\nelse if (typeof(startJsLoaded) === 'undefined') { filesExist = false; }\r\nvar sessionStorageEnabled = window.sessionStorage != null;\r\nif (!filesExist) {\r\n if (!sessionStorageEnabled || window.sessionStorage['spFilesExist'] === 'false'){\r\n  if ('undefined' != typeof(g_initUrl) && null != g_initUrl && '' != g_initUrl)\r\n  {\r\n   try\r\n   {\r\n    if (sessionStorageEnabled) \r\n    {\r\n     window.sessionStorage['spFilesExist'] = 'true';\r\n    }\r\n   }\r\n   catch (e) {}\r\n   var tempAnchor = document.createElement('a');\r\n   tempAnchor.href = g_initUrl;\r\n   var redir = tempAnchor.href;\r\n   tempAnchor = null;\r\n   window.location.href=redir;\r\n  }\r\n }else{\r\n  try\r\n  {\r\n   window.sessionStorage['spFilesExist'] = 'false';\r\n   window.location.reload(true);\r\n  }\r\n  catch (e) {}\r\n }\r\n} else {\r\n if (sessionStorageEnabled)\r\n {\r\ntry\r\n{\r\n  window.sessionStorage['spFilesExist'] = 'true';\r\n}\r\ncatch(e){}\r\n }\r\n}\r\nvar workingOnIt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("wss", "WorkingOnIt")) + "';");
		}
		DeltaPage.RenderExceptionList(((Control)(object)this).Page);
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(MDSStartPage), "MDSStartPageOnError", "if ('undefined' != typeof(AsyncDeltaManager$onError)) window.onerror = AsyncDeltaManager$onError;\n");
		if (SPUtility.EnableCdn && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CDNPreLoad))
		{
			ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "clienttemplates.js", false, true);
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (((Control)(object)this).Page.Header != null && ((Control)(object)this).Page.Header.Controls != null)
		{
			foreach (Control control in ((Control)(object)this).Page.Header.Controls)
			{
				if (control is HtmlMeta htmlMeta && "Expires" == htmlMeta.Attributes["http-equiv"])
				{
					htmlMeta.Attributes["content"] = DateTime.Now.AddSeconds(2592000.0).ToUniversalTime().ToString("r", CultureInfo.InvariantCulture);
				}
			}
		}
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}
}
