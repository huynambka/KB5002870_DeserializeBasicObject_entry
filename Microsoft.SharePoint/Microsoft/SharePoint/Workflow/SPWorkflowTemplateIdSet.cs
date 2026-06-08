using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002510 RID: 9488
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Serializable]
	internal class SPWorkflowTemplateIdSet : SPAutoSerializingObject
	{
		// Token: 0x060173DA RID: 95194 RVA: 0x008E260C File Offset: 0x008E080C
		public SPWorkflowTemplateIdSet()
		{
		}

		// Token: 0x060173DB RID: 95195 RVA: 0x008E2614 File Offset: 0x008E0814
		internal SPWorkflowTemplateIdSet(Guid templateId, Guid baseId, string workflowClass, string workflowAssm, string codeBesideClass, string codeBesideAssm, string hostClass, string hostAssm, string engineClass, string engineAssm)
		{
			this.m_templateId = templateId;
			this.m_baseId = baseId;
			if (workflowAssm != null && workflowClass != null)
			{
				this.m_workflowClass = workflowClass;
				this.m_workflowAssm = workflowAssm;
			}
			else
			{
				this.m_workflowClass = ((workflowClass == null) ? SPWorkflowTemplateIdSet.m_defaultWorkflowClassName : workflowClass);
				this.m_workflowAssm = workflowAssm;
			}
			if (this.m_workflowClass.Contains("SPWinOe") && codeBesideAssm == null)
			{
				throw new ArgumentNullException();
			}
			this.m_codeBesideClass = codeBesideClass;
			this.m_codeBesideAssm = codeBesideAssm;
			if (this.m_workflowClass.Contains("SPWinOe") && (hostClass == null || hostClass == SPWorkflowTemplateIdSet.m_defaultHostClassName))
			{
				this.m_hostServiceClass = ((hostClass == null) ? SPWorkflowTemplateIdSet.m_defaultHostClassName : hostClass);
				this.m_hostServiceAssm = ((hostAssm == null) ? SPWorkflowTemplateIdSet.m_defaultHostAssemblyName : hostAssm);
			}
			else
			{
				this.m_hostServiceClass = hostClass;
				this.m_hostServiceAssm = hostAssm;
			}
			if (this.m_workflowClass.Contains("SPWinOe") && (engineClass == null || engineClass == SPWorkflowTemplateIdSet.m_defaultEngineClassName))
			{
				this.m_engineClass = ((engineClass == null) ? SPWorkflowTemplateIdSet.m_defaultEngineClassName : engineClass);
				this.m_engineAssm = ((engineAssm == null) ? SPWorkflowTemplateIdSet.m_defaultEngineAssemblyName : engineAssm);
				return;
			}
			if (engineClass == null || engineAssm == null)
			{
				throw new ArgumentNullException();
			}
			this.m_engineClass = engineClass;
			this.m_engineAssm = engineAssm;
		}

		// Token: 0x060173DC RID: 95196 RVA: 0x008E2758 File Offset: 0x008E0958
		internal SPWorkflowTemplateIdSet(Guid templateId, string codeBesideClass, string codeBesideAssm)
		{
			this.m_templateId = templateId;
			this.m_baseId = templateId;
			this.m_codeBesideClass = codeBesideClass;
			this.m_codeBesideAssm = codeBesideAssm;
			this.m_workflowClass = SPWorkflowTemplateIdSet.m_defaultWorkflowClassName;
			this.m_engineClass = SPWorkflowTemplateIdSet.m_defaultEngineClassName;
			this.m_hostServiceClass = SPWorkflowTemplateIdSet.m_defaultHostClassName;
		}

		// Token: 0x060173DD RID: 95197 RVA: 0x008E27A8 File Offset: 0x008E09A8
		internal SPWorkflowTemplateIdSet CreateNewAssociation()
		{
			return this.Factory(Guid.NewGuid());
		}

		// Token: 0x060173DE RID: 95198 RVA: 0x008E27B8 File Offset: 0x008E09B8
		internal SPWorkflowTemplateIdSet Factory(Guid id)
		{
			return new SPWorkflowTemplateIdSet(id, this.m_baseId, this.m_workflowClass, this.m_workflowAssm, this.m_codeBesideClass, this.m_codeBesideAssm, this.m_hostServiceClass, this.m_hostServiceAssm, this.m_engineClass, this.m_engineAssm);
		}

		// Token: 0x17006EFC RID: 28412
		// (get) Token: 0x060173DF RID: 95199 RVA: 0x008E2801 File Offset: 0x008E0A01
		// (set) Token: 0x060173E0 RID: 95200 RVA: 0x008E2809 File Offset: 0x008E0A09
		internal Guid TemplateId
		{
			get
			{
				return this.m_templateId;
			}
			set
			{
				this.m_templateId = value;
			}
		}

		// Token: 0x17006EFD RID: 28413
		// (get) Token: 0x060173E1 RID: 95201 RVA: 0x008E2812 File Offset: 0x008E0A12
		// (set) Token: 0x060173E2 RID: 95202 RVA: 0x008E281A File Offset: 0x008E0A1A
		internal Guid BaseId
		{
			get
			{
				return this.m_baseId;
			}
			set
			{
				this.m_baseId = value;
			}
		}

		// Token: 0x17006EFE RID: 28414
		// (get) Token: 0x060173E3 RID: 95203 RVA: 0x008E2823 File Offset: 0x008E0A23
		// (set) Token: 0x060173E4 RID: 95204 RVA: 0x008E282B File Offset: 0x008E0A2B
		internal string WorkflowClass
		{
			get
			{
				return this.m_workflowClass;
			}
			set
			{
				this.m_workflowClass = value;
			}
		}

		// Token: 0x17006EFF RID: 28415
		// (get) Token: 0x060173E5 RID: 95205 RVA: 0x008E2834 File Offset: 0x008E0A34
		// (set) Token: 0x060173E6 RID: 95206 RVA: 0x008E283C File Offset: 0x008E0A3C
		internal string WorkflowAssm
		{
			get
			{
				return this.m_workflowAssm;
			}
			set
			{
				this.m_workflowAssm = value;
			}
		}

		// Token: 0x17006F00 RID: 28416
		// (get) Token: 0x060173E7 RID: 95207 RVA: 0x008E2845 File Offset: 0x008E0A45
		// (set) Token: 0x060173E8 RID: 95208 RVA: 0x008E284D File Offset: 0x008E0A4D
		internal string CodeBesideClass
		{
			get
			{
				return this.m_codeBesideClass;
			}
			set
			{
				this.m_codeBesideClass = value;
			}
		}

		// Token: 0x17006F01 RID: 28417
		// (get) Token: 0x060173E9 RID: 95209 RVA: 0x008E2856 File Offset: 0x008E0A56
		// (set) Token: 0x060173EA RID: 95210 RVA: 0x008E285E File Offset: 0x008E0A5E
		internal string CodeBesideAssm
		{
			get
			{
				return this.m_codeBesideAssm;
			}
			set
			{
				this.m_codeBesideAssm = value;
			}
		}

		// Token: 0x17006F02 RID: 28418
		// (get) Token: 0x060173EB RID: 95211 RVA: 0x008E2867 File Offset: 0x008E0A67
		// (set) Token: 0x060173EC RID: 95212 RVA: 0x008E286F File Offset: 0x008E0A6F
		internal string HostServiceClass
		{
			get
			{
				return this.m_hostServiceClass;
			}
			set
			{
				this.m_hostServiceClass = value;
			}
		}

		// Token: 0x17006F03 RID: 28419
		// (get) Token: 0x060173ED RID: 95213 RVA: 0x008E2878 File Offset: 0x008E0A78
		// (set) Token: 0x060173EE RID: 95214 RVA: 0x008E2880 File Offset: 0x008E0A80
		internal string HostServiceAssm
		{
			get
			{
				return this.m_hostServiceAssm;
			}
			set
			{
				this.m_hostServiceAssm = value;
			}
		}

		// Token: 0x17006F04 RID: 28420
		// (get) Token: 0x060173EF RID: 95215 RVA: 0x008E2889 File Offset: 0x008E0A89
		// (set) Token: 0x060173F0 RID: 95216 RVA: 0x008E2891 File Offset: 0x008E0A91
		internal string EngineClass
		{
			get
			{
				return this.m_engineClass;
			}
			set
			{
				this.m_engineClass = value;
			}
		}

		// Token: 0x17006F05 RID: 28421
		// (get) Token: 0x060173F1 RID: 95217 RVA: 0x008E289A File Offset: 0x008E0A9A
		// (set) Token: 0x060173F2 RID: 95218 RVA: 0x008E28A2 File Offset: 0x008E0AA2
		internal string EngineAssm
		{
			get
			{
				return this.m_engineAssm;
			}
			set
			{
				this.m_engineAssm = value;
			}
		}

		// Token: 0x17006F06 RID: 28422
		// (get) Token: 0x060173F3 RID: 95219 RVA: 0x008E28AC File Offset: 0x008E0AAC
		internal string Xml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteStartElement("WorkflowTemplateIdSet");
				xmlTextWriter.WriteAttributeString("TemplateId", this.TemplateId.ToString());
				xmlTextWriter.WriteAttributeString("BaseId", this.BaseId.ToString());
				xmlTextWriter.WriteAttributeString("WorkflowClass", this.WorkflowClass);
				xmlTextWriter.WriteAttributeString("WorkflowAssm", this.WorkflowAssm);
				xmlTextWriter.WriteAttributeString("CodeBesideClass", this.CodeBesideClass);
				xmlTextWriter.WriteAttributeString("CodeBesideAssm", this.CodeBesideAssm);
				xmlTextWriter.WriteAttributeString("HostServiceClass", this.HostServiceClass);
				xmlTextWriter.WriteAttributeString("HostServiceAssm", this.HostServiceAssm);
				xmlTextWriter.WriteAttributeString("EngineClass", this.EngineClass);
				xmlTextWriter.WriteAttributeString("EngineAssm", this.EngineAssm);
				xmlTextWriter.WriteEndElement();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0400F0AC RID: 61612
		[Persisted]
		private Guid m_templateId;

		// Token: 0x0400F0AD RID: 61613
		[Persisted]
		private Guid m_baseId;

		// Token: 0x0400F0AE RID: 61614
		[Persisted]
		private string m_workflowClass;

		// Token: 0x0400F0AF RID: 61615
		[Persisted]
		private string m_workflowAssm;

		// Token: 0x0400F0B0 RID: 61616
		[Persisted]
		private string m_codeBesideClass;

		// Token: 0x0400F0B1 RID: 61617
		[Persisted]
		private string m_codeBesideAssm;

		// Token: 0x0400F0B2 RID: 61618
		[Persisted]
		private string m_hostServiceClass;

		// Token: 0x0400F0B3 RID: 61619
		[Persisted]
		private string m_engineClass;

		// Token: 0x0400F0B4 RID: 61620
		[Persisted]
		private string m_hostServiceAssm;

		// Token: 0x0400F0B5 RID: 61621
		[Persisted]
		private string m_engineAssm;

		// Token: 0x0400F0B6 RID: 61622
		private static readonly string m_defaultWorkflowClassName = typeof(SPWinOeWorkflow).FullName;

		// Token: 0x0400F0B7 RID: 61623
		private static readonly string m_defaultWorkflowAssemblyName = typeof(SPWinOeWorkflow).Assembly.FullName;

		// Token: 0x0400F0B8 RID: 61624
		private static readonly string m_defaultHostClassName = typeof(SPWinOeHostServices).FullName;

		// Token: 0x0400F0B9 RID: 61625
		private static readonly string m_defaultHostAssemblyName = typeof(SPWinOeHostServices).Assembly.FullName;

		// Token: 0x0400F0BA RID: 61626
		private static readonly string m_defaultEngineClassName = typeof(SPWinOeEngine).FullName;

		// Token: 0x0400F0BB RID: 61627
		private static readonly string m_defaultEngineAssemblyName = typeof(SPWinOeEngine).Assembly.FullName;
	}
}
