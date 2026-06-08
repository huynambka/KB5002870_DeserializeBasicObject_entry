using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConsoleErrorDisplay : WebControl, IPostBackEventHandler
{
	internal const string MessageSuppressed = "message suppressed";

	internal const string MessageSuppressionPrefix = "ConsoleErrorDisplayMessage_";

	internal const string CheckinReminder = "checkinReminder";

	private ConsoleErrorDisplayType displayType;

	private ConsoleNode persistedActionTree;

	private ConsoleNode trimmedActionTree;

	private string messageCssClass;

	private string errorIconUrl;

	private string messageIconUrl;

	private ConsoleNode TrimmedActionTree
	{
		get
		{
			if (trimmedActionTree == null)
			{
				ConsoleNode actions = CurrentError.Actions;
				if (actions != null)
				{
					actions.UserRights = (SPBasePermissions)0;
				}
				trimmedActionTree = ConsoleNode.TrimNodeForSecurity(this, actions);
				return trimmedActionTree;
			}
			return trimmedActionTree;
		}
	}

	public static ConsoleError CurrentError => ConsoleUtilities.GetCurrentError();

	internal static ConsoleReminder CurrentReminder => ConsoleUtilities.GetCurrentReminder();

	internal static ConsoleMessage CurrentMessage => ConsoleUtilities.GetCurrentMessage();

	internal static bool ShowError => CurrentError != null;

	internal static bool ShowReminder
	{
		get
		{
			if (CurrentError == null && CurrentReminder != null)
			{
				return ConsoleVisibleUtilities.GetConsoleFullyVisible();
			}
			return false;
		}
	}

	internal static bool ShowMessage
	{
		get
		{
			if (CurrentError == null && CurrentReminder == null && CurrentMessage != null)
			{
				return ConsoleVisibleUtilities.GetConsoleFullyVisible();
			}
			return false;
		}
	}

	public ConsoleErrorDisplayType DisplayType
	{
		get
		{
			return displayType;
		}
		set
		{
			displayType = value;
		}
	}

	public string ErrorImageUrl
	{
		get
		{
			return errorIconUrl;
		}
		set
		{
			errorIconUrl = value;
		}
	}

	public string MessageImageUrl
	{
		get
		{
			return messageIconUrl;
		}
		set
		{
			messageIconUrl = value;
		}
	}

	public string MessageCssClass
	{
		get
		{
			return messageCssClass;
		}
		set
		{
			messageCssClass = value;
		}
	}

	private string CssClassHtml
	{
		get
		{
			string empty = string.Empty;
			empty = ((!ShowMessage) ? CssClass : messageCssClass);
			if (empty.Length != 0)
			{
				return "class=\"" + HttpEncodingUtility.HtmlAttributeEncode(empty) + "\"";
			}
			return string.Empty;
		}
	}

	public ConsoleErrorDisplay()
	{
		displayType = ConsoleErrorDisplayType.Message;
		trimmedActionTree = null;
		messageCssClass = string.Empty;
	}

	private void RetrieveErrorActions()
	{
		if (DisplayType != ConsoleErrorDisplayType.Message)
		{
			return;
		}
		Type[] array = (Type[])ViewState["persistedErrorActionTree"];
		string[] array2 = (string[])ViewState["persistedErrorActionTreeIds"];
		persistedActionTree = new ConsoleNode();
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			ConstructorInfo constructor = array[i].GetConstructor(Type.EmptyTypes);
			if (constructor != null)
			{
				object obj = constructor.Invoke(new object[0]);
				if (obj is ConsoleAction consoleAction)
				{
					consoleAction.ID = array2[i];
					Controls.Add(consoleAction);
					ConsoleNode consoleNode = new ConsoleNode();
					consoleNode.Action = consoleAction;
					persistedActionTree.ChildConsoleNodes.Add(consoleNode);
				}
			}
		}
	}

	private void PersistErrorActions()
	{
		if (DisplayType != ConsoleErrorDisplayType.Message)
		{
			return;
		}
		foreach (ConsoleNode childConsoleNode in persistedActionTree.ChildConsoleNodes)
		{
			Controls.Remove(childConsoleNode.Action);
		}
		Type[] array = null;
		string[] array2 = null;
		if (CurrentError != null && TrimmedActionTree != null)
		{
			int count = TrimmedActionTree.ChildConsoleNodes.Count;
			array = new Type[count];
			array2 = new string[count];
			for (int i = 0; i < count; i = checked(i + 1))
			{
				ConsoleNode consoleNode2 = TrimmedActionTree.ChildConsoleNodes[i];
				if (consoleNode2.Action != null)
				{
					Controls.Add(consoleNode2.Action);
					array[i] = consoleNode2.Action.GetType();
					array2[i] = consoleNode2.Action.ID;
				}
			}
		}
		ViewState["persistedErrorActionTree"] = array;
		ViewState["persistedErrorActionTreeIds"] = array2;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		RetrieveErrorActions();
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument != null && eventArgument.StartsWith("ConsoleErrorDisplayMessage_", StringComparison.OrdinalIgnoreCase))
		{
			CommonUtilities.SaveToUserProfileStorage(eventArgument, "message suppressed");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!ConsoleVisibleUtilities.CurrentCachedPageIsPublishedVersion() && ConsoleUtilities.IsCheckedOutToCurrentUser() && CommonUtilities.GetFromUserProfileStorage<string>("ConsoleErrorDisplayMessage_checkinReminder") != "message suppressed")
		{
			ConsoleUtilities.SetCurrentMessage(new ConsoleMessage(Resources.GetFormattedString("ErrorMessageDontForgetToCheckin"), "checkinReminder", suppressable: true));
		}
		if (!Page.IsPostBack)
		{
			string text = HttpContext.Current.Request.QueryString.Get("AuthoringError");
			if (text == null)
			{
				text = string.Empty;
			}
			if (text.Length != 0)
			{
				if (text == "AlreadyCheckedOut" && ConsoleUtilities.IsCheckedOutByOtherUser(ConsoleUtilities.ContextualFile))
				{
					ConsoleUtilities.SetCurrentError(new ConsoleError(Resources.GetFormattedString("CheckOutFailedOtherUser", CommonUtilities.GetCheckoutUserName(ConsoleUtilities.ContextualFile))));
				}
				if (text == "NoUpdatesOnGetRequest")
				{
					ConsoleUtilities.SetCurrentError(new ConsoleError(Resources.GetFormattedString("CheckOutFailedGetRequest", Resources.GetString("SwitchToAuthoringMode"))));
				}
				if (text == "NoBackButtonToEditMode")
				{
					ConsoleUtilities.SetCurrentMessage(new ConsoleMessage(Resources.GetFormattedString("NoClickingBackToEditMode")));
				}
				if (text == "EditModeLockedByWorkflow")
				{
					ConsoleNode consoleNode = new ConsoleNode();
					ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
					consoleNode2.Action = new SwitchToAuthoringModeAction(forceEditMode: true);
					consoleNode2.Action.ID = "editModeActionWithWorkflows";
					consoleNode.ChildConsoleNodes.Add(consoleNode2);
					ConsoleUtilities.SetCurrentError(new ConsoleError(Resources.GetString("EditModeLockedByWorkflowErrorMessage"), consoleNode));
				}
			}
		}
		PersistErrorActions();
		if (ShowReminder)
		{
			ScriptLink.Register(Page, "EditingMenu.js", SPUtility.ContextCompatibilityLevel < 15);
		}
		base.OnPreRender(e);
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (DisplayType == ConsoleErrorDisplayType.Message)
		{
			if (ShowError)
			{
				ConsoleError currentError = CurrentError;
				if (currentError == null)
				{
					return;
				}
				writer.Write(encodedMessageHtml(currentError.Message, currentError.AlreadyEncoded));
				ConsoleNode consoleNode = TrimmedActionTree;
				ConsoleNodeCollection consoleNodeCollection = new ConsoleNodeCollection(new ConsoleNode());
				if (consoleNode != null)
				{
					consoleNodeCollection = TrimmedActionTree.ChildConsoleNodes;
				}
				if (consoleNodeCollection.Count == 0)
				{
					return;
				}
				writer.Write("<table><tr>");
				writer.Write("<td " + CssClassHtml + " >" + SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.GetString("RecommendedActions"))) + "&nbsp;</td>");
				for (int i = 0; i < consoleNodeCollection.Count; i = checked(i + 1))
				{
					if (i > 0)
					{
						writer.Write("<td " + CssClassHtml + " >&nbsp|&nbsp</td>");
					}
					writer.Write("<td " + CssClassHtml + " >");
					writer.Write(getActionHtml(consoleNodeCollection[i]));
					writer.Write("</td>");
				}
				writer.Write("</tr></table>");
			}
			else if (ShowReminder)
			{
				writer.Write(SPHttpUtility.NoEncode(Resources.GetFormattedString("ConsoleFriendlyReminder", ConsoleUtilities.GenerateReminderAnchorTag(CurrentReminder.Action, Page))));
			}
			else if (ShowMessage)
			{
				writer.Write(encodedMessageHtml(CurrentMessage.Message, CurrentMessage.AlreadyEncoded));
			}
		}
		else if (DisplayType == ConsoleErrorDisplayType.Image)
		{
			if (ShowError)
			{
				writer.Write(encodedImageTag(ErrorImageUrl, Resources.GetFormattedString("ConsoleErrorImageAltText")));
			}
			else if (ShowReminder)
			{
				writer.Write(encodedImageTag(MessageImageUrl, string.Empty));
			}
			else if (ShowMessage)
			{
				writer.Write(encodedImageTag(MessageImageUrl, Resources.GetFormattedString("ConsoleMessageImageAltText")));
			}
		}
		else if (DisplayType == ConsoleErrorDisplayType.DismissalLink && ShowMessage && CurrentMessage.IsSuppressable && CurrentMessage.MessageId.Length > 0)
		{
			writer.Write(ConsoleUtilities.GenerateActionAnchorTag("javascript:" + Page.ClientScript.GetPostBackEventReference(this, "ConsoleErrorDisplayMessage_" + CurrentMessage.MessageId), Resources.GetFormattedString("ErrorMessageDismissalLinkText")));
		}
	}

	private static string encodedImageTag(string url, string altText)
	{
		return "<img src=\"" + SPHttpUtility.HtmlEncode(url) + "\" alt=\"" + SPHttpUtility.HtmlEncode(altText) + "\">";
	}

	private string encodedMessageHtml(string message, bool alreadyEncoded)
	{
		if (alreadyEncoded)
		{
			return "<table width=\"100%\"><tr><td " + CssClassHtml + " >" + SPHttpUtility.NoEncode(message) + "</td></tr></table>";
		}
		return "<table width=\"100%\"><tr><td " + CssClassHtml + " >" + SPHttpUtility.HtmlEncode(message) + "</td></tr></table>";
	}

	private string getActionHtml(ConsoleNode node)
	{
		return ConsoleUtilities.GenerateActionAnchorTag(node, Page);
	}
}
