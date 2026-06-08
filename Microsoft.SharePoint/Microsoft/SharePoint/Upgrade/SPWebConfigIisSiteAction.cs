using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031ED RID: 12781
	internal abstract class SPWebConfigIisSiteAction : SPIisWebSiteWssAction
	{
		// Token: 0x17009D6A RID: 40298
		// (get) Token: 0x0601E787 RID: 124807 RVA: 0x00A7DA90 File Offset: 0x00A7BC90
		protected string AppWebConfigPath
		{
			get
			{
				return SPUtility.AppendPathSeparator(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath().ToString()) + "web.config";
			}
		}

		// Token: 0x17009D6B RID: 40299
		// (get) Token: 0x0601E788 RID: 124808 RVA: 0x00A7DAC0 File Offset: 0x00A7BCC0
		protected string AppWPResourcesWebConfigPath
		{
			get
			{
				return SPUtility.AppendPathSeparator(base.IisWebSite.GetRootVirtualDirectoryPhysicalPath().ToString()) + SPUtility.AppendPathSeparator("wpresources") + "web.config";
			}
		}

		// Token: 0x17009D6C RID: 40300
		// (get) Token: 0x0601E789 RID: 124809 RVA: 0x00A7DAFC File Offset: 0x00A7BCFC
		protected XmlDocument AppWebConfig
		{
			get
			{
				if (this.m_xdAppWebConfig == null)
				{
					string appWebConfigPath = this.AppWebConfigPath;
					FileInfo fileInfo = new FileInfo(appWebConfigPath);
					if (fileInfo.Exists)
					{
						base.Log.DebugTag(2467143U, string.Format(CultureInfo.InvariantCulture, "Application Web Config for this IIS site ({0}) is found at {1}.", new object[]
						{
							base.IisWebSite.InstanceId,
							appWebConfigPath
						}));
						this.m_xdAppWebConfig = new XmlDocument();
						this.m_xdAppWebConfig.Load(appWebConfigPath);
					}
					else
					{
						base.Log.ErrorTag(2467144U, string.Format(CultureInfo.InvariantCulture, "Application Web Config for this IIS site ({0}) could not be found at {1}.", new object[]
						{
							base.IisWebSite.InstanceId,
							appWebConfigPath
						}));
					}
				}
				return this.m_xdAppWebConfig;
			}
		}

		// Token: 0x17009D6D RID: 40301
		// (get) Token: 0x0601E78A RID: 124810 RVA: 0x00A7DBC8 File Offset: 0x00A7BDC8
		protected XmlDocument AppWPResourcesWebConfig
		{
			get
			{
				if (this.m_xdAppWPResourcesWebConfig == null)
				{
					string appWPResourcesWebConfigPath = this.AppWPResourcesWebConfigPath;
					FileInfo fileInfo = new FileInfo(appWPResourcesWebConfigPath);
					if (fileInfo.Exists)
					{
						base.Log.DebugTag(2467145U, string.Format(CultureInfo.InvariantCulture, "Application Resource Web Config for this IIS site ({0}) is found at {1}.", new object[]
						{
							base.IisWebSite.InstanceId,
							appWPResourcesWebConfigPath
						}));
						this.m_xdAppWPResourcesWebConfig = new XmlDocument();
						using (XmlTextReader xmlTextReader = new XmlTextReader(appWPResourcesWebConfigPath))
						{
							xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
							this.m_xdAppWPResourcesWebConfig.Load(xmlTextReader);
							goto IL_00D2;
						}
					}
					base.Log.ErrorTag(2467146U, string.Format(CultureInfo.InvariantCulture, "Application Resource Web Config for this IIS site ({0}) could not be found at {1}.", new object[]
					{
						base.IisWebSite.InstanceId,
						appWPResourcesWebConfigPath
					}));
				}
				IL_00D2:
				return this.m_xdAppWPResourcesWebConfig;
			}
		}

		// Token: 0x17009D6E RID: 40302
		// (get) Token: 0x0601E78B RID: 124811 RVA: 0x00A7DCC0 File Offset: 0x00A7BEC0
		// (set) Token: 0x0601E78C RID: 124812 RVA: 0x00A7DCC8 File Offset: 0x00A7BEC8
		protected bool AppWebConfigModified
		{
			get
			{
				return this.m_bAppWebConfigModified;
			}
			set
			{
				this.m_bAppWebConfigModified = value;
			}
		}

		// Token: 0x17009D6F RID: 40303
		// (get) Token: 0x0601E78D RID: 124813 RVA: 0x00A7DCD1 File Offset: 0x00A7BED1
		// (set) Token: 0x0601E78E RID: 124814 RVA: 0x00A7DCD9 File Offset: 0x00A7BED9
		protected bool AppWPResourcesWebConfigModified
		{
			get
			{
				return this.m_bAppWPResourcesWebConfigModified;
			}
			set
			{
				this.m_bAppWPResourcesWebConfigModified = value;
			}
		}

		// Token: 0x0601E78F RID: 124815 RVA: 0x00A7DCE4 File Offset: 0x00A7BEE4
		public override void Commit()
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				if (this.AppWebConfigModified)
				{
					this.AppWebConfig.Save(this.AppWebConfigPath);
				}
				if (this.AppWPResourcesWebConfigModified)
				{
					this.AppWPResourcesWebConfig.Save(this.AppWPResourcesWebConfigPath);
				}
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (this.AppWebConfigModified && !administrationOperation.DoSaveXmlDocument(this.AppWebConfig.InnerXml, this.AppWebConfigPath))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[] { this.AppWebConfigPath }));
				}
				if (this.AppWPResourcesWebConfigModified && !administrationOperation.DoSaveXmlDocument(this.AppWPResourcesWebConfig.InnerXml, this.AppWPResourcesWebConfigPath))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[] { this.AppWPResourcesWebConfigPath }));
				}
			}
			base.Commit();
		}

		// Token: 0x0601E790 RID: 124816 RVA: 0x00A7DDCC File Offset: 0x00A7BFCC
		public override void Rollback()
		{
			base.Rollback();
		}

		// Token: 0x04019316 RID: 103190
		private XmlDocument m_xdAppWebConfig;

		// Token: 0x04019317 RID: 103191
		private XmlDocument m_xdAppWPResourcesWebConfig;

		// Token: 0x04019318 RID: 103192
		private bool m_bAppWebConfigModified;

		// Token: 0x04019319 RID: 103193
		private bool m_bAppWPResourcesWebConfigModified;
	}
}
