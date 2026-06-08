using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CallbackScriptManager
{
	internal const string PJUpdatePrepareXmlGrids = "PJUpdatePrepareXmlGrids";

	private Page page;

	private List<ICallbackAction> actions = new List<ICallbackAction>();

	private ICallbackAction redirectAction;

	public CallbackScriptManager(Page page)
	{
		this.page = page;
	}

	public static string GetCallbackScriptReference(Control control, string eventArgument, string clientCallback = null)
	{
		if (control == null)
		{
			return string.Empty;
		}
		return GetCallbackScriptReference(control.Page, control.UniqueID, eventArgument, clientCallback);
	}

	public static string GetCallbackScriptReference(Page page, string eventTarget, string eventArgument, string clientCallback)
	{
		if (page == null || page.ClientScript == null)
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(clientCallback))
		{
			clientCallback = "PWAUpdate.WebForm_EventCallback";
		}
		return string.Format(CultureInfo.InvariantCulture, "PWAUpdate.WebForm_DoCallback('{0}', '{1}', {2}, null, true );", new object[3] { eventTarget, eventArgument, clientCallback });
	}

	public void Add(ICallbackAction action)
	{
		actions.Add(action);
		if (action is RedirectPWAPageAction && redirectAction == null)
		{
			redirectAction = action;
		}
	}

	public void AddScript(string script)
	{
		Add(new CallbackScriptAction(script));
	}

	public string GetScript()
	{
		if (redirectAction != null)
		{
			return redirectAction.GetScript();
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IValidator validator in page.Validators)
		{
			if (validator is BaseValidator baseValidator)
			{
				if (baseValidator.IsValid)
				{
					stringBuilder.Append("try{");
					stringBuilder.AppendFormat("$get('{0}').style.display=\"none\";", baseValidator.ClientID);
					stringBuilder.Append("} catch(e){}");
				}
				else
				{
					stringBuilder.Append("try{");
					stringBuilder.AppendFormat("$get('{0}').style.display=\"block\";", baseValidator.ClientID);
					stringBuilder.AppendFormat("XUI.Html.SetText($get('{0}'), unescape(\"{1}\"));", baseValidator.ClientID, PJUtility.PJEscape(baseValidator.ErrorMessage));
					stringBuilder.Append("} catch(e){}");
				}
				stringBuilder.AppendLine();
			}
		}
		if (page.Master is PJWebMasterPage pJWebMasterPage)
		{
			string controlHtml = PJUtility.GetControlHtml(pJWebMasterPage.PageErrorInfo);
			stringBuilder.AppendFormat("$get('idPageErrorContainer').innerHTML=unescape(\"{0}\" );", PJUtility.PJEscape(controlHtml));
			stringBuilder.AppendLine();
		}
		foreach (ICallbackAction action in actions)
		{
			stringBuilder.AppendLine(action.GetScript());
		}
		if (page is IPJWebPage iPJWebPage)
		{
			stringBuilder.AppendLine(iPJWebPage.GetClientIDMapCallbackScript());
		}
		stringBuilder.AppendLine("if( typeof(Workspace_OnInitialize) != \"undefined\" ) window.setTimeout( Workspace_OnInitialize, 100 );");
		return stringBuilder.ToString();
	}
}
