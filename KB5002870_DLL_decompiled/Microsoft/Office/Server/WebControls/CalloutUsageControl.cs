using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.WebControls;

internal class CalloutUsageControl : Control, IFormDelegateControlSource
{
	private static void RegisterRequiredStartupScripts(XsltListViewWebPart xlvwp)
	{
		Page page = ((Control)(object)xlvwp).Page;
		if (page != null)
		{
			ScriptLink.RegisterOnDemand(page, "sp.search.apps.js", false);
			ScriptLink.RegisterScriptAfterUI(page, "calloutusagecontrolscript.js", false);
		}
	}

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
		if (objOfInterest is KeyValuePair<object, object> keyValuePair)
		{
			object key = keyValuePair.Key;
			XsltListViewWebPart val = (XsltListViewWebPart)((key is XsltListViewWebPart) ? key : null);
			object value = keyValuePair.Value;
			SPSite val2 = (SPSite)((value is SPSite) ? value : null);
			if (val != null && val2 != null)
			{
				RegisterRequiredStartupScripts(val);
			}
		}
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
	}
}
