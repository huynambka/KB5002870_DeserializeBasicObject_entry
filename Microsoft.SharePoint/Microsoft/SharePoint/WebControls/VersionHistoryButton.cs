using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002361 RID: 9057
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class VersionHistoryButton : FormButton
	{
		// Token: 0x170069D3 RID: 27091
		// (get) Token: 0x060162D1 RID: 90833 RVA: 0x0087CC91 File Offset: 0x0087AE91
		// (set) Token: 0x060162D2 RID: 90834 RVA: 0x0087CCC2 File Offset: 0x0087AEC2
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && base.List.EnableVersioning && !base.ItemContext.FormContext.IsFolder && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069D4 RID: 27092
		// (get) Token: 0x060162D3 RID: 90835 RVA: 0x0087CCCB File Offset: 0x0087AECB
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x170069D5 RID: 27093
		// (get) Token: 0x060162D4 RID: 90836 RVA: 0x0087CCD3 File Offset: 0x0087AED3
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOVersions";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x060162D5 RID: 90837 RVA: 0x0087CCEC File Offset: 0x0087AEEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextVersionHistory", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/versions.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextVersionHistoryAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.NavigateUrl))
				{
					base.NavigateUrl = "javascript:";
				}
				if (string.IsNullOrEmpty(base.OnClientClick))
				{
					string text = string.Concat(new string[]
					{
						"list=",
						base.ListIdForUrlKeyValue,
						"&FileName=",
						SPHttpUtility.UrlKeyValueEncode((string)base.Item["FileRef"]),
						"&Id=",
						SPHttpUtility.UrlKeyValueEncode(base.Item.ID.ToString(CultureInfo.InvariantCulture))
					});
					base.OnClientClick = string.Concat(new string[]
					{
						"javascript:CoreInvoke('NavigateToVersionsAspx','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.MakeFullUrl(base.List.ParentWebUrl)),
						"','",
						SPHttpUtility.EcmaScriptStringLiteralEncode(text),
						"');return false;"
					});
				}
				base.PermissionContext = PermissionContext.CurrentItem;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.ViewVersions;
				}
			}
		}

		// Token: 0x0400E36C RID: 58220
		private string m_command = "Ribbon.ListForm.Display.Manage.VersionHistory";
	}
}
