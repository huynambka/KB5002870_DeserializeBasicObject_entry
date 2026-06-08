using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageContentManager
{
	private BaseXsltDataWebPart _baseXsltDataWebPart;

	private StringBuilder _script;

	private int counter;

	internal PageContentManager(BaseXsltDataWebPart baseXsltDataWebPart)
	{
		_baseXsltDataWebPart = baseXsltDataWebPart;
		_script = new StringBuilder();
	}

	internal void Flush(string Id)
	{
		SPPageContentManager.RegisterStartupScript(_baseXsltDataWebPart.Page, typeof(BaseXsltDataWebPart), Id, _script.ToString());
		_script = new StringBuilder();
	}

	public void RegisterScriptLink(string script)
	{
		ScriptManager.RegisterClientScriptInclude(_baseXsltDataWebPart, typeof(BaseXsltDataWebPart), GetUniqueKey(), script);
	}

	public void RegisterLayoutsScriptLink(string script)
	{
		RegisterScriptLink(SPUtility.MakeBrowserCacheSafeLayoutsUrl(script, SPUtility.SideBySideToken, localizable: false));
	}

	public void RegisterStyleSheetLink(string styleSheetName)
	{
		CssRegistration.Register(styleSheetName);
	}

	private string GetUniqueKey()
	{
		return typeof(BaseXsltDataWebPart).Name + "scriptLink" + counter++;
	}

	public void RegisterScriptBlock(string key, string javaScriptBlock)
	{
		_script.Append(javaScriptBlock);
	}
}
