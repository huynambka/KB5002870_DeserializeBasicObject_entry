using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002217 RID: 8727
	[ToolboxData("<{0}:ListItemProperty runat=\"server\" />")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ListItemProperty : SPControl
	{
		// Token: 0x170065DA RID: 26074
		// (get) Token: 0x060156C4 RID: 87748 RVA: 0x0083D184 File Offset: 0x0083B384
		// (set) Token: 0x060156C5 RID: 87749 RVA: 0x0083D1C9 File Offset: 0x0083B3C9
		public string List
		{
			get
			{
				if (this.m_strList == null)
				{
					Guid listId = SPContext.Current.ListId;
					if (listId != Guid.Empty)
					{
						this.m_strList = listId.ToString("B");
					}
				}
				return this.m_strList;
			}
			set
			{
				this.m_strList = value;
			}
		}

		// Token: 0x170065DB RID: 26075
		// (get) Token: 0x060156C6 RID: 87750 RVA: 0x0083D1D4 File Offset: 0x0083B3D4
		// (set) Token: 0x060156C7 RID: 87751 RVA: 0x0083D20F File Offset: 0x0083B40F
		public string ListItemID
		{
			get
			{
				if (this.m_strListItemID == null)
				{
					int itemId = SPContext.Current.ItemId;
					if (itemId != 0)
					{
						this.m_strListItemID = itemId.ToString(CultureInfo.InvariantCulture);
					}
				}
				return this.m_strListItemID;
			}
			set
			{
				this.m_strListItemID = value;
			}
		}

		// Token: 0x170065DC RID: 26076
		// (get) Token: 0x060156C8 RID: 87752 RVA: 0x0083D218 File Offset: 0x0083B418
		// (set) Token: 0x060156C9 RID: 87753 RVA: 0x0083D2A4 File Offset: 0x0083B4A4
		public string ListItemVersion
		{
			get
			{
				if (this.m_strListItemVersion == null)
				{
					if (SPContext.Current.FormContext.FormMode != SPControlMode.Invalid)
					{
						this.m_strListItemVersion = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "VersionNo");
						if (string.IsNullOrEmpty(this.m_strListItemVersion))
						{
							this.m_strListItemVersion = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "PageVersion");
						}
					}
					else
					{
						this.m_strListItemVersion = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "PageVersion");
					}
				}
				return this.m_strListItemVersion;
			}
			set
			{
				this.m_strListItemVersion = value;
			}
		}

		// Token: 0x170065DD RID: 26077
		// (get) Token: 0x060156CA RID: 87754 RVA: 0x0083D2AD File Offset: 0x0083B4AD
		// (set) Token: 0x060156CB RID: 87755 RVA: 0x0083D2B5 File Offset: 0x0083B4B5
		public string Property
		{
			get
			{
				return this.m_strProperty;
			}
			set
			{
				this.m_strProperty = value;
			}
		}

		// Token: 0x170065DE RID: 26078
		// (get) Token: 0x060156CC RID: 87756 RVA: 0x0083D2BE File Offset: 0x0083B4BE
		// (set) Token: 0x060156CD RID: 87757 RVA: 0x0083D2C6 File Offset: 0x0083B4C6
		public int MaxLength
		{
			get
			{
				return this.m_iMaxLength;
			}
			set
			{
				this.m_iMaxLength = value;
			}
		}

		// Token: 0x060156CE RID: 87758 RVA: 0x0083D2D0 File Offset: 0x0083B4D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ListItemProperty Control Render"))
			{
				if (this.Context != null && !SPContext.Current.InSavePostBack)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					string text = base.PageUri.ToString();
					string text2 = null;
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
					if (!string.IsNullOrEmpty(value))
					{
						text2 = "RootFolder";
					}
					string text3 = null;
					if (!string.IsNullOrEmpty(this.ListItemID))
					{
						text3 = "ID";
					}
					string text4 = null;
					string listItemVersion = this.ListItemVersion;
					if (!string.IsNullOrEmpty(listItemVersion))
					{
						text4 = "VersionNo";
					}
					if (string.IsNullOrEmpty(this.Property))
					{
						SPContext spcontext = SPContext.Current;
						string text5;
						if (spcontext.List != null && spcontext.List.HasExternalDataSource)
						{
							text5 = SPExternalList.GetEntityName(spcontext.List);
						}
						else
						{
							text5 = spcontext.ListItemDisplayName;
						}
						if (text5 != null)
						{
							output.Write(SPHttpUtility.HtmlEncode(text5));
							return;
						}
					}
					if (!string.IsNullOrEmpty(this.List) && !string.IsNullOrEmpty(this.ListItemID))
					{
						SPStringCallback spstringCallback = new SPStringCallback();
						contextWeb.Request.RenderColumn(text, this.List, this.Property, this.MaxLength, false, text2, value, text3, this.ListItemID, text4, listItemVersion, spstringCallback);
						output.Write(spstringCallback.StringResult);
						if (!string.IsNullOrEmpty(listItemVersion))
						{
							contextWeb.Request.SetVar(text, "VersionNo", null);
						}
					}
				}
			}
		}

		// Token: 0x0400DE2A RID: 56874
		private string m_strList;

		// Token: 0x0400DE2B RID: 56875
		private string m_strListItemID;

		// Token: 0x0400DE2C RID: 56876
		private string m_strListItemVersion;

		// Token: 0x0400DE2D RID: 56877
		private string m_strProperty;

		// Token: 0x0400DE2E RID: 56878
		private int m_iMaxLength = -1;
	}
}
