using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ActionLinkDataSourceControl : AdministrationDataSourceControl, IPostBackEventHandler
{
	private const char PostBackArgumentSeparator = ':';

	private readonly Dictionary<string, Func<AdministrationDataSourceView>> viewLookup;

	private readonly string[] m_viewNames;

	public event EventHandler<ObjectModelActionEventArgs> ObjectModelAction;

	public ActionLinkDataSourceControl()
	{
		Dictionary<string, Func<AdministrationDataSourceView>> dictionary = new Dictionary<string, Func<AdministrationDataSourceView>>();
		Func<AdministrationDataSourceView> value = () => (AdministrationDataSourceView)(object)new ServiceInstanceDataSourceView(this, base.ViewName, Context);
		dictionary.Add("ServiceInstance", value);
		dictionary.Add("FarmServicesView", () => (AdministrationDataSourceView)(object)FarmServicesPage.GetDataSourceView(this, base.ViewName, Context));
		viewLookup = dictionary;
		m_viewNames = viewLookup.Keys.ToArray();
	}

	protected override AdministrationDataSourceView CreateView()
	{
		if (viewLookup.TryGetValue(base.ViewName, out var value))
		{
			return value();
		}
		return null;
	}

	protected override ICollection GetViewNames()
	{
		return m_viewNames;
	}

	protected virtual void OnObjectModelAction(ObjectModelActionEventArgs e)
	{
		if (this.ObjectModelAction != null)
		{
			this.ObjectModelAction(this, e);
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		string[] array = eventArgument.Split(':');
		if (array.Length == 2)
		{
			string operation = array[0];
			Guid guid = new Guid(array[1]);
			SPPersistedObject val = SPFarm.Local.GetObject(guid);
			if (!(val == (SPPersistedObject)null))
			{
				OnObjectModelAction(new ObjectModelActionEventArgs(operation, val));
			}
		}
	}

	public string RenderActionLink(SPActionLink actionLink, string operation, SPPersistedObject obj, string text)
	{
		return RenderActionLink(actionLink, operation, obj, text, bDisabled: false);
	}

	public string RenderActionLink(SPActionLink actionLink, string operation, SPPersistedObject obj, string text, bool bDisabled)
	{
		string text2 = string.Empty;
		string actionLinkUrl = GetActionLinkUrl(actionLink, operation, obj);
		bool flag = bDisabled || string.IsNullOrEmpty(actionLinkUrl);
		if (!flag)
		{
			string text3 = text2;
			text2 = text3 + "<a href='" + SPHttpUtility.UrlPathEncode(actionLinkUrl, true) + "'" + GetActionLinkOnClick(actionLink) + ">";
		}
		if (bDisabled)
		{
			text2 += "<font color=#808080>";
		}
		text2 += SPHttpUtility.HtmlEncode(text);
		if (bDisabled)
		{
			text2 += "</font>";
		}
		if (!flag)
		{
			text2 += "</a>";
		}
		return text2;
	}

	private string GetActionLinkOnClick(SPActionLink actionLink)
	{
		string text = string.Empty;
		if (actionLink != null)
		{
			text = actionLink.PromptMessage;
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return " onclick=\"javascript:return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')\"";
	}

	private string GetActionLinkUrl(SPActionLink actionLink, string operation, SPPersistedObject obj)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		if (actionLink != null)
		{
			SPActionLinkType linkType = actionLink.LinkType;
			switch ((int)linkType)
			{
			case 3:
				return actionLink.Url;
			case 0:
			case 1:
				return string.Empty;
			}
		}
		string argument = operation + ':' + obj.Id.ToString();
		return Page.ClientScript.GetPostBackClientHyperlink(this, argument);
	}
}
