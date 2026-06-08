using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FilterInfoBar : WebControl
{
	private struct MessageInfo
	{
		public string Message;

		public bool ShowFilterIcon;

		public bool dontEncode;

		public MessageInfo(string message, bool showIcon, bool dontEncode)
		{
			Message = message;
			ShowFilterIcon = showIcon;
			this.dontEncode = dontEncode;
		}
	}

	private Collection<MessageInfo> messages = new Collection<MessageInfo>();

	private SPWebPartManager webPartManager;

	protected SPWebPartManager WebPartManager
	{
		get
		{
			if (webPartManager == null)
			{
				webPartManager = (SPWebPartManager)System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page);
			}
			return webPartManager;
		}
	}

	public void AddMessage(string message)
	{
		AddMessage(message, showFilterIcon: false, dontEncode: false);
	}

	public void AddMessage(string message, bool showFilterIcon)
	{
		AddMessage(message, showFilterIcon, dontEncode: false);
	}

	public void AddMessage(string message, bool showFilterIcon, bool dontEncode)
	{
		messages.Add(new MessageInfo(message, showFilterIcon, dontEncode));
	}

	public void ClearMessages()
	{
		messages.Clear();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (messages.Count <= 0)
		{
			return;
		}
		Panel panel = new Panel();
		panel.CssClass = "ms-infobar";
		int num = 0;
		foreach (MessageInfo message in messages)
		{
			string text = string.Empty;
			if (num < messages.Count - 1)
			{
				text = "<br/>";
			}
			if (message.ShowFilterIcon)
			{
				Image image = new Image();
				image.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/filter.gif";
				image.ID = "filtimg";
				image.AlternateText = message.Message;
				panel.Controls.Add(image);
			}
			string text2 = (message.dontEncode ? message.Message : SPHttpUtility.HtmlEncode(message.Message));
			panel.Controls.Add(new LiteralControl(text2 + text));
		}
		panel.RenderControl(writer);
	}
}
