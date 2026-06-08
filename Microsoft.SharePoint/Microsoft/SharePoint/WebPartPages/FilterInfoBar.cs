using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF1 RID: 12273
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class FilterInfoBar : WebControl
	{
		// Token: 0x0601DBC0 RID: 121792 RVA: 0x00A46956 File Offset: 0x00A44B56
		public void AddMessage(string message)
		{
			this.AddMessage(message, false, false);
		}

		// Token: 0x0601DBC1 RID: 121793 RVA: 0x00A46961 File Offset: 0x00A44B61
		public void AddMessage(string message, bool showFilterIcon)
		{
			this.AddMessage(message, showFilterIcon, false);
		}

		// Token: 0x0601DBC2 RID: 121794 RVA: 0x00A4696C File Offset: 0x00A44B6C
		public void AddMessage(string message, bool showFilterIcon, bool dontEncode)
		{
			this.messages.Add(new FilterInfoBar.MessageInfo(message, showFilterIcon, dontEncode));
		}

		// Token: 0x0601DBC3 RID: 121795 RVA: 0x00A46981 File Offset: 0x00A44B81
		public void ClearMessages()
		{
			this.messages.Clear();
		}

		// Token: 0x170098E4 RID: 39140
		// (get) Token: 0x0601DBC4 RID: 121796 RVA: 0x00A4698E File Offset: 0x00A44B8E
		protected SPWebPartManager WebPartManager
		{
			get
			{
				if (this.webPartManager == null)
				{
					this.webPartManager = (SPWebPartManager)global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page);
				}
				return this.webPartManager;
			}
		}

		// Token: 0x0601DBC5 RID: 121797 RVA: 0x00A469B4 File Offset: 0x00A44BB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderContents(HtmlTextWriter writer)
		{
			if (this.messages.Count > 0)
			{
				Panel panel = new Panel();
				panel.CssClass = "ms-infobar";
				int num = 0;
				foreach (FilterInfoBar.MessageInfo messageInfo in this.messages)
				{
					string text = string.Empty;
					if (num < this.messages.Count - 1)
					{
						text = "<br/>";
					}
					if (messageInfo.ShowFilterIcon)
					{
						Image image = new Image();
						image.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/filter.gif";
						image.ID = "filtimg";
						image.AlternateText = messageInfo.Message;
						panel.Controls.Add(image);
					}
					string text2 = (messageInfo.dontEncode ? messageInfo.Message : SPHttpUtility.HtmlEncode(messageInfo.Message));
					panel.Controls.Add(new LiteralControl(text2 + text));
				}
				panel.RenderControl(writer);
			}
		}

		// Token: 0x04018EBB RID: 102075
		private Collection<FilterInfoBar.MessageInfo> messages = new Collection<FilterInfoBar.MessageInfo>();

		// Token: 0x04018EBC RID: 102076
		private SPWebPartManager webPartManager;

		// Token: 0x02002FF2 RID: 12274
		private struct MessageInfo
		{
			// Token: 0x0601DBC7 RID: 121799 RVA: 0x00A46AEB File Offset: 0x00A44CEB
			public MessageInfo(string message, bool showIcon, bool dontEncode)
			{
				this.Message = message;
				this.ShowFilterIcon = showIcon;
				this.dontEncode = dontEncode;
			}

			// Token: 0x04018EBD RID: 102077
			public string Message;

			// Token: 0x04018EBE RID: 102078
			public bool ShowFilterIcon;

			// Token: 0x04018EBF RID: 102079
			public bool dontEncode;
		}
	}
}
