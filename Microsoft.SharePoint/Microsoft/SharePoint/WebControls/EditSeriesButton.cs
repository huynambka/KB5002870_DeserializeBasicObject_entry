using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200234E RID: 9038
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EditSeriesButton : FormButton
	{
		// Token: 0x170069AA RID: 27050
		// (get) Token: 0x0601626B RID: 90731 RVA: 0x0087A70D File Offset: 0x0087890D
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidDispSeries";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069AB RID: 27051
		// (get) Token: 0x0601626C RID: 90732 RVA: 0x0087A723 File Offset: 0x00878923
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x0601626D RID: 90733 RVA: 0x0087A72C File Offset: 0x0087892C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.Visible = false;
			base.OnLoad(e);
			if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
			{
				string text;
				if (!base.InDesign && base.ListItem != null && !string.IsNullOrEmpty(base.ListItem.RecurrenceID))
				{
					if (!base.ListItem.IsInstanceId && !base.ListItem.IsExceptionId)
					{
						return;
					}
					text = base.ListItem.RecurrenceID;
				}
				else
				{
					text = base.ItemId.ToString(CultureInfo.InvariantCulture);
					if (!SPUtility.IsExceptionID(text) && !SPUtility.IsInstanceID(text))
					{
						return;
					}
				}
				base.Visible = true;
				string id = SPUtility.GetID(text, SPUtility.SPItemIdType.MasterSeriesId);
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextEditSeries", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/recurrence.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextEditSeriesAK", new object[0]);
				}
				string text2 = base.List.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				string text3 = 6.ToString(CultureInfo.InvariantCulture);
				string text4 = string.Concat(new string[]
				{
					base.Web.Url,
					"/",
					SPUtility.ContextLayoutsFolder,
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(text2),
					"&PageType=",
					text3
				});
				base.NavigateUrl = string.Concat(new string[]
				{
					base.Web.GetServerRelativeUrlFromUrl(text4),
					"&ID=",
					SPHttpUtility.UrlKeyValueEncode(id),
					"&Source=",
					SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.UrlPathEncodeEx(this.RedirectUrl, true))
				});
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.EditListItems;
			}
		}

		// Token: 0x0400E358 RID: 58200
		private string m_command = "Ribbon.ListForm.Display.Manage.EditSeries";
	}
}
