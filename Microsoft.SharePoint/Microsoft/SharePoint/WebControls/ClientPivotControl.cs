using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200227A RID: 8826
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClientPivotControl : WebControl
	{
		// Token: 0x06015A85 RID: 88709 RVA: 0x0084EB5A File Offset: 0x0084CD5A
		public ClientPivotControl()
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				throw new NotSupportedException();
			}
			this.m_allOptions = new ArrayList();
			this.m_surfacedPivotCount = 3;
		}

		// Token: 0x170066E9 RID: 26345
		// (get) Token: 0x06015A86 RID: 88710 RVA: 0x0084EB83 File Offset: 0x0084CD83
		// (set) Token: 0x06015A87 RID: 88711 RVA: 0x0084EB8B File Offset: 0x0084CD8B
		public string PivotContainerId { get; set; }

		// Token: 0x170066EA RID: 26346
		// (get) Token: 0x06015A88 RID: 88712 RVA: 0x0084EB94 File Offset: 0x0084CD94
		// (set) Token: 0x06015A89 RID: 88713 RVA: 0x0084EB9C File Offset: 0x0084CD9C
		public int SurfacedPivotCount
		{
			get
			{
				return this.m_surfacedPivotCount;
			}
			set
			{
				this.m_surfacedPivotCount = value;
			}
		}

		// Token: 0x170066EB RID: 26347
		// (get) Token: 0x06015A8A RID: 88714 RVA: 0x0084EBA5 File Offset: 0x0084CDA5
		// (set) Token: 0x06015A8B RID: 88715 RVA: 0x0084EBAD File Offset: 0x0084CDAD
		public bool ShowMenuCloseOption { get; set; }

		// Token: 0x170066EC RID: 26348
		// (get) Token: 0x06015A8C RID: 88716 RVA: 0x0084EBB6 File Offset: 0x0084CDB6
		// (set) Token: 0x06015A8D RID: 88717 RVA: 0x0084EBBE File Offset: 0x0084CDBE
		public bool ShowMenuCheckboxes { get; set; }

		// Token: 0x170066ED RID: 26349
		// (get) Token: 0x06015A8E RID: 88718 RVA: 0x0084EBC7 File Offset: 0x0084CDC7
		// (set) Token: 0x06015A8F RID: 88719 RVA: 0x0084EBCF File Offset: 0x0084CDCF
		public bool ShowMenuIcons { get; set; }

		// Token: 0x170066EE RID: 26350
		// (get) Token: 0x06015A90 RID: 88720 RVA: 0x0084EBD8 File Offset: 0x0084CDD8
		internal ArrayList AllOptions
		{
			get
			{
				return this.m_allOptions;
			}
		}

		// Token: 0x170066EF RID: 26351
		// (get) Token: 0x06015A91 RID: 88721 RVA: 0x0084EBE0 File Offset: 0x0084CDE0
		private Dictionary<string, object> ControlProperties
		{
			get
			{
				if (this.m_dictControlProperties == null)
				{
					this.m_dictControlProperties = new Dictionary<string, object>();
					this.m_dictControlProperties["PivotParentId"] = this.ClientID;
					this.m_dictControlProperties["PivotContainerId"] = this.PivotContainerId;
					this.m_dictControlProperties["SurfacedPivotCount"] = this.SurfacedPivotCount;
					this.m_dictControlProperties["ShowMenuIcons"] = this.ShowMenuIcons;
					this.m_dictControlProperties["ShowMenuClose"] = this.ShowMenuCloseOption;
					this.m_dictControlProperties["ShowMenuCheckboxes"] = this.ShowMenuCheckboxes;
					this.m_dictControlProperties["Width"] = this.Width.ToString();
					this.m_dictControlProperties["AllOptions"] = this.m_allOptions;
				}
				return this.m_dictControlProperties;
			}
		}

		// Token: 0x06015A92 RID: 88722 RVA: 0x0084ECDB File Offset: 0x0084CEDB
		public void AddMenuOption(ClientPivotControlMenuOption option)
		{
			this.m_allOptions.Add(option);
		}

		// Token: 0x06015A93 RID: 88723 RVA: 0x0084ECEC File Offset: 0x0084CEEC
		public void AddMenuSeparator()
		{
			int count = this.m_allOptions.Count;
			if (count == 0)
			{
				return;
			}
			if (this.m_allOptions[count - 1].GetType() == typeof(ClientPivotControlMenuSeparator))
			{
				return;
			}
			this.m_allOptions.Add(new ClientPivotControlMenuSeparator());
		}

		// Token: 0x06015A94 RID: 88724 RVA: 0x0084ED40 File Offset: 0x0084CF40
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			ScriptLink.Register(this, this.Page, "clienttemplates.js", false, false);
			ScriptLink.RegisterOnDemand(this, this.Page, "core.js", false);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ClientPivotControl_InitStandaloneControlWrapper(");
			stringBuilder.Append(javaScriptSerializer.Serialize(this.ControlProperties));
			stringBuilder.Append(");");
			string text = "InitPivotControl" + this.ClientID;
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(ClientPivotControl), text))
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ClientPivotControl), text, stringBuilder.ToString());
			}
		}

		// Token: 0x06015A95 RID: 88725 RVA: 0x0084EDF5 File Offset: 0x0084CFF5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.RenderEndTag();
		}

		// Token: 0x0400DF99 RID: 57241
		private const int DEFAULT_SURFACED_PIVOT_COUNT = 3;

		// Token: 0x0400DF9A RID: 57242
		private ArrayList m_allOptions;

		// Token: 0x0400DF9B RID: 57243
		private int m_surfacedPivotCount;

		// Token: 0x0400DF9C RID: 57244
		private Dictionary<string, object> m_dictControlProperties;
	}
}
