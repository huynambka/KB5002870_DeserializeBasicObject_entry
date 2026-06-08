using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200231F RID: 8991
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RelatedItemsFieldControl : BaseFieldControl
	{
		// Token: 0x0601610C RID: 90380 RVA: 0x0086F379 File Offset: 0x0086D579
		public RelatedItemsFieldControl()
		{
			this._RelatedItemsHost = new HtmlGenericControl("div");
		}

		// Token: 0x17006941 RID: 26945
		// (get) Token: 0x0601610D RID: 90381 RVA: 0x0086F391 File Offset: 0x0086D591
		protected override string DefaultTemplateName
		{
			get
			{
				if (base.ControlMode != SPControlMode.Display)
				{
					return "RelatedItemsFieldControl";
				}
				return this.DisplayTemplateName;
			}
		}

		// Token: 0x17006942 RID: 26946
		// (get) Token: 0x0601610E RID: 90382 RVA: 0x0086F3A8 File Offset: 0x0086D5A8
		// (set) Token: 0x0601610F RID: 90383 RVA: 0x0086F3AF File Offset: 0x0086D5AF
		public override string DisplayTemplateName
		{
			get
			{
				return "RelatedItemsFieldControlForDisplay";
			}
			set
			{
				base.DisplayTemplateName = value;
			}
		}

		// Token: 0x06016110 RID: 90384 RVA: 0x0086F3B8 File Offset: 0x0086D5B8
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			string text = SPContext.Current.List.ID.ToString();
			int id = SPContext.Current.ListItem.ID;
			string text2 = this.ItemFieldValue as string;
			bool flag = text2 == null || text2.Length == 0;
			Panel panel = (Panel)this.TemplateContainer.FindControl("MainPanel");
			panel.Controls.Add(this._RelatedItemsHost);
			SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			if (!this.Page.IsPostBack && spwebPartManager != null && !spwebPartManager.InDesignMode)
			{
				string text3 = "sp.ui.relateditems.js";
				ScriptLink.RegisterOnDemand(this.Page, text3, false);
				string text4 = ((!SPKillSwitch.IsActivated(RelatedItemsFieldControl.UseListLevelPermissions, "5/19/2018", "ProjectServer_UseListLevelPermissions")) ? (SPContext.Current.List.DoesUserHavePermissions(SPBasePermissions.EditListItems) ? "true" : "false") : (SPContext.Current.ListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems) ? "true" : "false"));
				string text5 = ScriptLink.BuildInteractiveOnDemandScript(text3, "SP.UI.RelatedItems.RelatedItemsServerSideFieldTemplate.RenderRelatedItemsField", new string[]
				{
					SPHttpUtility.AddQuoteAndEscape(this._RelatedItemsHost.ClientID),
					SPHttpUtility.EcmaScriptStringLiteralEncode(id.ToString(CultureInfo.InvariantCulture)),
					SPHttpUtility.AddQuoteAndEscape(text),
					text4,
					flag ? "true" : "false"
				});
				SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), this.ClientID + "_InitRelatedItems", text5);
			}
		}

		// Token: 0x0400E233 RID: 57907
		private const string MainPanelLabelName = "MainPanel";

		// Token: 0x0400E234 RID: 57908
		private const string DisplayRenderingTemplateName = "RelatedItemsFieldControlForDisplay";

		// Token: 0x0400E235 RID: 57909
		private const string EditRenderingTemplateName = "RelatedItemsFieldControl";

		// Token: 0x0400E236 RID: 57910
		internal static readonly Guid UseListLevelPermissions = new Guid("9A840255-9FAD-4505-9BF5-9582127BF3CA");

		// Token: 0x0400E237 RID: 57911
		private HtmlGenericControl _RelatedItemsHost;
	}
}
