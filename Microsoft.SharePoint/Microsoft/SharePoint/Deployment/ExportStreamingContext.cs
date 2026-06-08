using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017BA RID: 6074
	internal class ExportStreamingContext : DeploymentStreamingContext
	{
		// Token: 0x0600FC96 RID: 64662 RVA: 0x00636DBD File Offset: 0x00634FBD
		public ExportStreamingContext()
		{
		}

		// Token: 0x0600FC97 RID: 64663 RVA: 0x00636DC5 File Offset: 0x00634FC5
		public ExportStreamingContext(XmlTextWriter xmlWriter, SPExportSettings settings, ExportObjectManager objectManager, ExportDataFileManager exportFileManager, ExportRequirementsManager requirementsManager, ViewFormsList viewForms)
			: base(objectManager, exportFileManager, viewForms)
		{
			this.m_xmlWriter = xmlWriter;
			this.m_settings = settings;
			this.m_RequirementsManager = requirementsManager;
			this.m_ProcessLast = new List<DeploymentObject>();
		}

		// Token: 0x17004D9E RID: 19870
		// (get) Token: 0x0600FC98 RID: 64664 RVA: 0x00636DF3 File Offset: 0x00634FF3
		internal List<DeploymentObject> ProcessLast
		{
			get
			{
				return this.m_ProcessLast;
			}
		}

		// Token: 0x17004D9F RID: 19871
		// (get) Token: 0x0600FC99 RID: 64665 RVA: 0x00636DFB File Offset: 0x00634FFB
		internal ExportDataFileManager ExportFileManager
		{
			get
			{
				return base.FileManager as ExportDataFileManager;
			}
		}

		// Token: 0x17004DA0 RID: 19872
		// (get) Token: 0x0600FC9A RID: 64666 RVA: 0x00636E08 File Offset: 0x00635008
		internal new ExportObjectManager ObjectManager
		{
			get
			{
				return base.ObjectManager as ExportObjectManager;
			}
		}

		// Token: 0x17004DA1 RID: 19873
		// (get) Token: 0x0600FC9B RID: 64667 RVA: 0x00636E15 File Offset: 0x00635015
		internal ExportRequirementsManager RequirementsManager
		{
			get
			{
				return this.m_RequirementsManager;
			}
		}

		// Token: 0x17004DA2 RID: 19874
		// (get) Token: 0x0600FC9C RID: 64668 RVA: 0x00636E1D File Offset: 0x0063501D
		// (set) Token: 0x0600FC9D RID: 64669 RVA: 0x00636E25 File Offset: 0x00635025
		internal XmlTextWriter XmlWriter
		{
			get
			{
				return this.m_xmlWriter;
			}
			set
			{
				this.m_xmlWriter = value;
			}
		}

		// Token: 0x17004DA3 RID: 19875
		// (get) Token: 0x0600FC9E RID: 64670 RVA: 0x00636E2E File Offset: 0x0063502E
		// (set) Token: 0x0600FC9F RID: 64671 RVA: 0x00636E36 File Offset: 0x00635036
		internal SPExportSettings Settings
		{
			get
			{
				return this.m_settings;
			}
			set
			{
				this.m_settings = value;
			}
		}

		// Token: 0x04009BAF RID: 39855
		private XmlTextWriter m_xmlWriter;

		// Token: 0x04009BB0 RID: 39856
		private SPExportSettings m_settings;

		// Token: 0x04009BB1 RID: 39857
		private ExportRequirementsManager m_RequirementsManager;

		// Token: 0x04009BB2 RID: 39858
		private List<DeploymentObject> m_ProcessLast;
	}
}
