using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormTextEditorButton : InputFormButton, IPostBackDataHandler
{
	public string EditableText
	{
		get
		{
			object obj = ViewState["EditableText"];
			if (obj == null)
			{
				return string.Empty;
			}
			return SafeHtmlWrapper.MakeSafe((string)obj);
		}
		set
		{
			ViewState["EditableText"] = TextEditor.MakeTextSafe(value);
		}
	}

	public string HiddenFieldID => "__" + ClientID + "_EditableText";

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.RegisterRequiresPostBack(this);
	}

	protected override void OnPreRender(EventArgs ea)
	{
	}

	bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		string text = postCollection[HiddenFieldID];
		if (text != null)
		{
			bool result = StringSupport.StringCompareInvariantCulture(text, EditableText, ignoreCase: true) != 0;
			EditableText = text;
			return result;
		}
		return false;
	}

	void IPostBackDataHandler.RaisePostDataChangedEvent()
	{
	}
}
