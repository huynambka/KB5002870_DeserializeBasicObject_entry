using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002363 RID: 9059
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ViewWebPartXmlButton : FormButton
	{
		// Token: 0x170069D8 RID: 27096
		// (get) Token: 0x060162DB RID: 90843 RVA: 0x0087CFB1 File Offset: 0x0087B1B1
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOViewXML";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x170069D9 RID: 27097
		// (get) Token: 0x060162DC RID: 90844 RVA: 0x0087CFC7 File Offset: 0x0087B1C7
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162DD RID: 90845 RVA: 0x0087CFD0 File Offset: 0x0087B1D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextViewXml", new object[0]));
			}
			if (string.IsNullOrEmpty(this.AccessKey))
			{
				this.AccessKey = SPResource.GetString("ButtonTextViewXmlAK", new object[0]);
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/icxml.gif";
			}
			if (string.IsNullOrEmpty(base.NavigateUrl))
			{
				string text = (string)base.Item["FileRef"];
				if (!string.IsNullOrEmpty(text))
				{
					base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(text);
				}
				else
				{
					ULS.SendTraceTag(7153873U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Failed to fetch NavigationUrl for list {0}, Item {1}. Item[SPGlobal.FieldNames.strFileRef] is empty", new object[]
					{
						(base.List == null) ? base.Web.Url : base.List.DefaultViewUrl,
						base.Item.ID
					});
				}
			}
			base.PermissionContext = PermissionContext.CurrentItem;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.ViewListItems;
			}
		}

		// Token: 0x0400E36E RID: 58222
		private string m_command = "Ribbon.DocLibListForm.Edit.Actions.ViewWebPartXml";
	}
}
