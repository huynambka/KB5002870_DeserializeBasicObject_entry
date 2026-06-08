using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E1 RID: 9185
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class EditDocumentLink : HyperLink
	{
		// Token: 0x17006C2D RID: 27693
		// (get) Token: 0x06016908 RID: 92424 RVA: 0x008A10D9 File Offset: 0x0089F2D9
		// (set) Token: 0x06016909 RID: 92425 RVA: 0x008A10E1 File Offset: 0x0089F2E1
		public string DocumentUrl
		{
			get
			{
				return this.m_documentUrl;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				this.m_documentUrl = value;
			}
		}

		// Token: 0x17006C2E RID: 27694
		// (get) Token: 0x0601690A RID: 92426 RVA: 0x008A10F4 File Offset: 0x0089F2F4
		// (set) Token: 0x0601690B RID: 92427 RVA: 0x008A10FC File Offset: 0x0089F2FC
		public bool IsXmlForm
		{
			get
			{
				return this.m_isXmlForm;
			}
			set
			{
				this.m_isXmlForm = value;
			}
		}

		// Token: 0x17006C2F RID: 27695
		// (get) Token: 0x0601690C RID: 92428 RVA: 0x008A1108 File Offset: 0x0089F308
		public string RuntimeErrorText
		{
			get
			{
				return SPResource.GetString("EditDocumentRuntimeError", new object[] { "\n" });
			}
		}

		// Token: 0x17006C30 RID: 27696
		// (get) Token: 0x0601690D RID: 92429 RVA: 0x008A112F File Offset: 0x0089F32F
		public string DocumentErrorText
		{
			get
			{
				if (this.IsXmlForm)
				{
					return SPResource.GetString("EditDocumentError2", new object[0]);
				}
				return SPResource.GetString("EditDocumentError", new object[0]);
			}
		}

		// Token: 0x17006C31 RID: 27697
		// (get) Token: 0x0601690E RID: 92430 RVA: 0x008A115A File Offset: 0x0089F35A
		private SPWeb Web
		{
			get
			{
				return SPControl.GetContextWeb(this.Context);
			}
		}

		// Token: 0x0601690F RID: 92431 RVA: 0x008A1167 File Offset: 0x0089F367
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.UpdateProperties();
			if (this.m_documentUrl.Length > 0)
			{
				ScriptLink.Register(this, this.Page, "groupeditempicker.js", false);
			}
		}

		// Token: 0x06016910 RID: 92432 RVA: 0x008A1190 File Offset: 0x0089F390
		private void UpdateProperties()
		{
			if (this.m_documentUrl.Length > 0)
			{
				try
				{
					string text = string.Empty;
					string text2 = string.Empty;
					SPSecurableObject securableObjectFromUrl = SPUtility.GetSecurableObjectFromUrl(this.Web, this.m_documentUrl);
					if (securableObjectFromUrl != null && securableObjectFromUrl.DoesUserHavePermissions(SPBasePermissions.UseClientIntegration))
					{
						text = SPUtility.MapToControl(this.Web, this.m_documentUrl, "");
						text2 = SPUtility.MapToApp(this.Web, this.m_documentUrl, "");
					}
					base.NavigateUrl = this.m_documentUrl;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("javascript:EditDocumentTemplate('");
					stringBuilder.Append(SPHttpUtility.UrlPathEncodeEx(this.m_documentUrl, true));
					stringBuilder.Append("','");
					if (this.IsXmlForm)
					{
						stringBuilder.Append("SharePoint.OpenXMLDocuments");
					}
					else
					{
						stringBuilder.Append(text);
					}
					stringBuilder.Append("',");
					if (this.IsXmlForm)
					{
						stringBuilder.Append("1");
					}
					else
					{
						stringBuilder.Append("0");
					}
					stringBuilder.Append(",'");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.RuntimeErrorText));
					stringBuilder.Append("','");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(this.DocumentErrorText));
					stringBuilder.Append("','");
					stringBuilder.Append(text2);
					stringBuilder.Append("');return false;");
					base.Attributes["onclick"] = stringBuilder.ToString();
					this.Visible = true;
					return;
				}
				catch
				{
					base.NavigateUrl = "";
					base.Attributes["onclick"] = null;
					this.Visible = false;
					return;
				}
			}
			base.NavigateUrl = "";
			base.Attributes["onclick"] = null;
			this.Visible = false;
		}

		// Token: 0x0400E6C0 RID: 59072
		private string m_documentUrl = "";

		// Token: 0x0400E6C1 RID: 59073
		private bool m_isXmlForm;
	}
}
