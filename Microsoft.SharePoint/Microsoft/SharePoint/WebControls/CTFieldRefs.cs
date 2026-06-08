using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200224E RID: 8782
	[NonVisualControl]
	[ParseChildren(ChildrenAsProperties = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CTFieldRefs : SPControl, INamingContainer
	{
		// Token: 0x0601582F RID: 88111 RVA: 0x008432F7 File Offset: 0x008414F7
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
		}

		// Token: 0x06015830 RID: 88112 RVA: 0x008432F9 File Offset: 0x008414F9
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CreateChildControls();
		}

		// Token: 0x1700662A RID: 26154
		// (get) Token: 0x06015831 RID: 88113 RVA: 0x00843308 File Offset: 0x00841508
		// (set) Token: 0x06015832 RID: 88114 RVA: 0x00843310 File Offset: 0x00841510
		public string FieldList
		{
			get
			{
				return this.m_fieldList;
			}
			set
			{
				this.m_fieldList = value;
			}
		}

		// Token: 0x1700662B RID: 26155
		// (get) Token: 0x06015833 RID: 88115 RVA: 0x00843319 File Offset: 0x00841519
		// (set) Token: 0x06015834 RID: 88116 RVA: 0x00843321 File Offset: 0x00841521
		public string Prefix
		{
			get
			{
				return this.m_prefix;
			}
			set
			{
				this.m_prefix = value;
			}
		}

		// Token: 0x06015835 RID: 88117 RVA: 0x0084332A File Offset: 0x0084152A
		protected override void OnDataBinding(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnDataBinding(e);
		}

		// Token: 0x1700662C RID: 26156
		// (get) Token: 0x06015836 RID: 88118 RVA: 0x00843339 File Offset: 0x00841539
		// (set) Token: 0x06015837 RID: 88119 RVA: 0x00843341 File Offset: 0x00841541
		[TemplateContainer(typeof(CTFieldRefsContainer))]
		public ITemplate Xml
		{
			get
			{
				return this.m_template;
			}
			set
			{
				this.m_template = value;
			}
		}

		// Token: 0x06015838 RID: 88120 RVA: 0x0084334C File Offset: 0x0084154C
		protected override void CreateChildControls()
		{
			if (!this.m_bChildControlsCreated)
			{
				if (this.Xml != null)
				{
					this.m_container = new CTFieldRefsContainer(this);
					this.Xml.InstantiateIn(this.m_container);
					this.Controls.Add(this.m_container);
				}
				else
				{
					this.Controls.Add(new LiteralControl());
				}
				foreach (object obj in this.m_container.Controls)
				{
					Control control = (Control)obj;
					if (control is LiteralControl)
					{
						LiteralControl literalControl = control as LiteralControl;
						this.ParsePropertyXml(literalControl.Text);
						break;
					}
				}
				this.m_bChildControlsCreated = true;
			}
		}

		// Token: 0x06015839 RID: 88121 RVA: 0x0084341C File Offset: 0x0084161C
		private void ParsePropertyXml(string strXml)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			SPRequest request = contextWeb.Request;
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			request.ParseOfficeXml(strXml, this.Prefix, sp2DSafeArrayWriter);
			for (int i = 0; i < sp2DSafeArrayWriter.RowCount; i++)
			{
				SPDemotedFieldKey spdemotedFieldKey = new SPDemotedFieldKey(sp2DSafeArrayWriter.DataArray[0, i] as string);
				if (spcontext.ItemFromPage.ContainsKey(spdemotedFieldKey))
				{
					string text = spcontext.ItemFromPage[spdemotedFieldKey] as string;
					if (text != sp2DSafeArrayWriter.DataArray[1, i] as string)
					{
						ULS.SendTraceTag(1664313713U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Unexpected, "ParsePropertyXml: duplicate entries with different values found: Field=[{0}], OldValue=[{1}], BlobValue=[{2}]", new object[]
						{
							spdemotedFieldKey.ToString(),
							text,
							sp2DSafeArrayWriter.DataArray[1, i]
						});
					}
				}
				else
				{
					spcontext.ItemFromPage.Add(spdemotedFieldKey, sp2DSafeArrayWriter.DataArray[1, i] as string);
				}
			}
		}

		// Token: 0x0400DE96 RID: 56982
		private string m_fieldList;

		// Token: 0x0400DE97 RID: 56983
		private string m_prefix;

		// Token: 0x0400DE98 RID: 56984
		private ITemplate m_template;

		// Token: 0x0400DE99 RID: 56985
		private SPControl m_container;

		// Token: 0x0400DE9A RID: 56986
		private bool m_bChildControlsCreated;
	}
}
