using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001530 RID: 5424
	internal class SPMailMessage
	{
		// Token: 0x0600DE1F RID: 56863 RVA: 0x00575DC1 File Offset: 0x00573FC1
		public SPMailMessage(SPWeb web)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1585483U, ULSCat.msoulscat_WSS_Email, "web", typeof(ArgumentNullException));
			}
			this.m_context = new Dictionary<string, string>();
			this.m_web = web;
		}

		// Token: 0x17004451 RID: 17489
		// (get) Token: 0x0600DE20 RID: 56864 RVA: 0x00575DFC File Offset: 0x00573FFC
		// (set) Token: 0x0600DE21 RID: 56865 RVA: 0x00575E04 File Offset: 0x00574004
		public string Subject { get; set; }

		// Token: 0x17004452 RID: 17490
		// (get) Token: 0x0600DE22 RID: 56866 RVA: 0x00575E0D File Offset: 0x0057400D
		// (set) Token: 0x0600DE23 RID: 56867 RVA: 0x00575E15 File Offset: 0x00574015
		public string Body { get; set; }

		// Token: 0x17004453 RID: 17491
		// (get) Token: 0x0600DE24 RID: 56868 RVA: 0x00575E1E File Offset: 0x0057401E
		// (set) Token: 0x0600DE25 RID: 56869 RVA: 0x00575E26 File Offset: 0x00574026
		internal SPEmailTemplateElement Template { get; set; }

		// Token: 0x17004454 RID: 17492
		// (get) Token: 0x0600DE26 RID: 56870 RVA: 0x00575E2F File Offset: 0x0057402F
		public Dictionary<string, string> Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x17004455 RID: 17493
		// (get) Token: 0x0600DE27 RID: 56871 RVA: 0x00575E37 File Offset: 0x00574037
		// (set) Token: 0x0600DE28 RID: 56872 RVA: 0x00575E3F File Offset: 0x0057403F
		public string TemplateName { get; set; }

		// Token: 0x0600DE29 RID: 56873 RVA: 0x00575E48 File Offset: 0x00574048
		protected virtual void LoadTemplate()
		{
			if (this.Template == null)
			{
				if (string.IsNullOrEmpty(this.TemplateName))
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(1451717U, ULSCat.msoulscat_WSS_Email, "TemplateName", typeof(ArgumentNullException));
				}
				List<SPEmailTemplateElement> list = SPElementProvider.QueryForEmailTemplates(this.m_web, this.TemplateName);
				if (list.Count == 1)
				{
					this.Template = list[0];
				}
				else if (list.Count > 1)
				{
					this.Template = SPEmailTemplateElement.FindMatchingEmailTemplate(this.m_web.Locale.ToString(), list);
				}
				else
				{
					SPUtility.ThrowSPExceptionWithTraceTag(1451718U, ULSCat.msoulscat_WSS_Email, "CannotFindTemplateException", new object[] { this.TemplateName, this.m_web });
				}
				this.m_dom = this.Template.GetLocalizedTemplateXml(this.m_web.LanguageCulture);
			}
		}

		// Token: 0x0600DE2A RID: 56874 RVA: 0x00575F26 File Offset: 0x00574126
		protected virtual void RenderSubject()
		{
			this.LoadTemplate();
			this.Subject = this.RenderNode("/EmailContent/Subject");
		}

		// Token: 0x0600DE2B RID: 56875 RVA: 0x00575F3F File Offset: 0x0057413F
		protected virtual void RenderBody()
		{
			this.LoadTemplate();
			this.Body = this.RenderNode("/EmailContent/Body");
		}

		// Token: 0x0600DE2C RID: 56876 RVA: 0x00575F58 File Offset: 0x00574158
		private string RenderNode(string nodeName)
		{
			if (this.m_dom == null)
			{
				ULS.SendTraceTag(1585485U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Medium, "Xml dom for template {0} is null. Selecting node: {1}", new object[] { this.TemplateName, nodeName });
				return string.Empty;
			}
			XmlNode xmlNode = this.m_dom.SelectSingleNode(nodeName);
			if (xmlNode != null)
			{
				string innerXml = xmlNode.InnerXml;
				SPCamlRenderer spcamlRenderer = new SPCamlRenderer(innerXml, this.Context);
				return spcamlRenderer.Render();
			}
			ULS.SendTraceTag(1585484U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Medium, "Cannot find Xml node with name {0} for template {1}", new object[] { nodeName, this.TemplateName });
			return string.Empty;
		}

		// Token: 0x0600DE2D RID: 56877 RVA: 0x00575FFD File Offset: 0x005741FD
		public virtual void Render()
		{
			this.RenderSubject();
			this.RenderBody();
		}

		// Token: 0x04008BE4 RID: 35812
		private SPWeb m_web;

		// Token: 0x04008BE5 RID: 35813
		private Dictionary<string, string> m_context;

		// Token: 0x04008BE6 RID: 35814
		private XmlDocument m_dom;
	}
}
