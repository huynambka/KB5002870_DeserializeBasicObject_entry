using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003251 RID: 12881
	internal abstract class SPWebConfigWebServerAction : SPWebServerAction
	{
		// Token: 0x17009DDC RID: 40412
		// (get) Token: 0x0601E911 RID: 125201 RVA: 0x00A8688C File Offset: 0x00A84A8C
		protected static string LayoutsWebConfigPath
		{
			get
			{
				return SPUtility.AppendPathSeparator(SPUtility.GetLayoutsSetupPath()) + "web.config";
			}
		}

		// Token: 0x17009DDD RID: 40413
		// (get) Token: 0x0601E912 RID: 125202 RVA: 0x00A868A2 File Offset: 0x00A84AA2
		protected static string IsapiWebConfigPath
		{
			get
			{
				return SPUtility.AppendPathSeparator(SPUtility.GetCurrentGenericSetupPath("isapi")) + "web.config";
			}
		}

		// Token: 0x17009DDE RID: 40414
		// (get) Token: 0x0601E913 RID: 125203 RVA: 0x00A868BD File Offset: 0x00A84ABD
		protected static string WPResourcesWebConfigPath
		{
			get
			{
				return SPUtility.AppendPathSeparator(SPUtility.GetRootSetupPath("wpresources")) + "web.config";
			}
		}

		// Token: 0x17009DDF RID: 40415
		// (get) Token: 0x0601E914 RID: 125204 RVA: 0x00A868D8 File Offset: 0x00A84AD8
		protected static string ConfigWebConfigPath
		{
			get
			{
				return SPUtility.AppendPathSeparator(SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH)) + "web.config";
			}
		}

		// Token: 0x17009DE0 RID: 40416
		// (get) Token: 0x0601E915 RID: 125205 RVA: 0x00A868F4 File Offset: 0x00A84AF4
		protected XmlDocument ConfigWebConfig
		{
			get
			{
				if (this.m_xdConfigWebConfig == null)
				{
					string configWebConfigPath = SPWebConfigWebServerAction.ConfigWebConfigPath;
					FileInfo fileInfo = new FileInfo(configWebConfigPath);
					if (fileInfo.Exists)
					{
						base.Log.DebugTag(2458584U, string.Format(CultureInfo.InvariantCulture, "Config Web Config is found at {0}", new object[] { configWebConfigPath }));
						this.m_xdConfigWebConfig = new XmlDocument();
						this.m_xdConfigWebConfig.Load(configWebConfigPath);
					}
					else
					{
						base.Log.ErrorTag(2458585U, string.Format(CultureInfo.InvariantCulture, "Config Web Config could not be found: {0}", new object[] { configWebConfigPath }));
					}
				}
				return this.m_xdConfigWebConfig;
			}
		}

		// Token: 0x17009DE1 RID: 40417
		// (get) Token: 0x0601E916 RID: 125206 RVA: 0x00A86998 File Offset: 0x00A84B98
		protected XmlDocument LayoutsWebConfig
		{
			get
			{
				if (this.m_xdLayoutsWebConfig == null)
				{
					string layoutsWebConfigPath = SPWebConfigWebServerAction.LayoutsWebConfigPath;
					FileInfo fileInfo = new FileInfo(layoutsWebConfigPath);
					if (fileInfo.Exists)
					{
						base.Log.DebugTag(2458586U, string.Format(CultureInfo.InvariantCulture, "Layouts Web Config is found at {0}", new object[] { layoutsWebConfigPath }));
						this.m_xdLayoutsWebConfig = new XmlDocument();
						this.m_xdLayoutsWebConfig.Load(layoutsWebConfigPath);
					}
					else
					{
						base.Log.ErrorTag(2458587U, string.Format(CultureInfo.InvariantCulture, "Layouts Web Config could not be found: {0}", new object[] { layoutsWebConfigPath }));
					}
				}
				return this.m_xdLayoutsWebConfig;
			}
		}

		// Token: 0x17009DE2 RID: 40418
		// (get) Token: 0x0601E917 RID: 125207 RVA: 0x00A86A3C File Offset: 0x00A84C3C
		protected XmlDocument IsapiWebConfig
		{
			get
			{
				if (this.m_xdIsapiWebConfig == null)
				{
					string isapiWebConfigPath = SPWebConfigWebServerAction.IsapiWebConfigPath;
					FileInfo fileInfo = new FileInfo(isapiWebConfigPath);
					if (fileInfo.Exists)
					{
						base.Log.DebugTag(2458588U, string.Format(CultureInfo.InvariantCulture, "Isapi Web Config is found at {0}", new object[] { isapiWebConfigPath }));
						this.m_xdIsapiWebConfig = new XmlDocument();
						this.m_xdIsapiWebConfig.Load(isapiWebConfigPath);
					}
					else
					{
						base.Log.ErrorTag(2458589U, string.Format(CultureInfo.InvariantCulture, "Isapi Web Config could not be found: {0}", new object[] { isapiWebConfigPath }));
					}
				}
				return this.m_xdIsapiWebConfig;
			}
		}

		// Token: 0x17009DE3 RID: 40419
		// (get) Token: 0x0601E918 RID: 125208 RVA: 0x00A86AE0 File Offset: 0x00A84CE0
		protected XmlDocument WPResourcesWebConfig
		{
			get
			{
				if (this.m_xdWPResourcesWebConfig == null)
				{
					string wpresourcesWebConfigPath = SPWebConfigWebServerAction.WPResourcesWebConfigPath;
					FileInfo fileInfo = new FileInfo(wpresourcesWebConfigPath);
					if (fileInfo.Exists)
					{
						base.Log.DebugTag(2458590U, string.Format(CultureInfo.InvariantCulture, "Resource Web Config is found at {0}", new object[] { wpresourcesWebConfigPath }));
						this.m_xdWPResourcesWebConfig = new XmlDocument();
						this.m_xdWPResourcesWebConfig.Load(wpresourcesWebConfigPath);
					}
					else
					{
						base.Log.ErrorTag(2458591U, string.Format(CultureInfo.InvariantCulture, "Resource Web Config could not be found: {0}", new object[] { wpresourcesWebConfigPath }));
					}
				}
				return this.m_xdWPResourcesWebConfig;
			}
		}

		// Token: 0x17009DE4 RID: 40420
		// (get) Token: 0x0601E919 RID: 125209 RVA: 0x00A86B82 File Offset: 0x00A84D82
		// (set) Token: 0x0601E91A RID: 125210 RVA: 0x00A86B8A File Offset: 0x00A84D8A
		protected bool LayoutsWebConfigModified
		{
			get
			{
				return this.m_bLayoutsWebConfigModified;
			}
			set
			{
				this.m_bLayoutsWebConfigModified = value;
			}
		}

		// Token: 0x17009DE5 RID: 40421
		// (get) Token: 0x0601E91B RID: 125211 RVA: 0x00A86B93 File Offset: 0x00A84D93
		// (set) Token: 0x0601E91C RID: 125212 RVA: 0x00A86B9B File Offset: 0x00A84D9B
		protected bool IsapiWebConfigModified
		{
			get
			{
				return this.m_bIsapiWebConfigModified;
			}
			set
			{
				this.m_bIsapiWebConfigModified = value;
			}
		}

		// Token: 0x17009DE6 RID: 40422
		// (get) Token: 0x0601E91D RID: 125213 RVA: 0x00A86BA4 File Offset: 0x00A84DA4
		// (set) Token: 0x0601E91E RID: 125214 RVA: 0x00A86BAC File Offset: 0x00A84DAC
		protected bool WPResourcesWebConfigModified
		{
			get
			{
				return this.m_bWPResourcesWebConfigModified;
			}
			set
			{
				this.m_bWPResourcesWebConfigModified = value;
			}
		}

		// Token: 0x17009DE7 RID: 40423
		// (get) Token: 0x0601E91F RID: 125215 RVA: 0x00A86BB5 File Offset: 0x00A84DB5
		// (set) Token: 0x0601E920 RID: 125216 RVA: 0x00A86BBD File Offset: 0x00A84DBD
		protected bool ConfigWebConfigModified
		{
			get
			{
				return this.m_bConfigWebConfigModified;
			}
			set
			{
				this.m_bConfigWebConfigModified = value;
			}
		}

		// Token: 0x0601E921 RID: 125217 RVA: 0x00A86BC8 File Offset: 0x00A84DC8
		public override void Commit()
		{
			if (Microsoft.SharePoint.Administration.SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				if (this.LayoutsWebConfigModified)
				{
					this.LayoutsWebConfig.Save(SPWebConfigWebServerAction.LayoutsWebConfigPath);
				}
				if (this.IsapiWebConfigModified)
				{
					this.IsapiWebConfig.Save(SPWebConfigWebServerAction.IsapiWebConfigPath);
				}
				if (this.WPResourcesWebConfigModified)
				{
					this.WPResourcesWebConfig.Save(SPWebConfigWebServerAction.WPResourcesWebConfigPath);
				}
				if (this.ConfigWebConfigModified)
				{
					this.ConfigWebConfig.Save(SPWebConfigWebServerAction.ConfigWebConfigPath);
				}
			}
			else
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (this.LayoutsWebConfigModified && !administrationOperation.DoSaveXmlDocument(this.LayoutsWebConfig.InnerXml, SPWebConfigWebServerAction.LayoutsWebConfigPath))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[] { SPWebConfigWebServerAction.LayoutsWebConfigPath }));
				}
				if (this.IsapiWebConfigModified && !administrationOperation.DoSaveXmlDocument(this.IsapiWebConfig.InnerXml, SPWebConfigWebServerAction.IsapiWebConfigPath))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[] { SPWebConfigWebServerAction.IsapiWebConfigPath }));
				}
				if (this.WPResourcesWebConfigModified && !administrationOperation.DoSaveXmlDocument(this.WPResourcesWebConfig.InnerXml, SPWebConfigWebServerAction.WPResourcesWebConfigPath))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[] { SPWebConfigWebServerAction.WPResourcesWebConfigPath }));
				}
				if (this.ConfigWebConfigModified && !administrationOperation.DoSaveXmlDocument(this.ConfigWebConfig.InnerXml, SPWebConfigWebServerAction.ConfigWebConfigPath))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "DoSaveXmlDocument {0} failed.", new object[] { SPWebConfigWebServerAction.ConfigWebConfigPath }));
				}
			}
			base.Commit();
		}

		// Token: 0x0601E922 RID: 125218 RVA: 0x00A86D67 File Offset: 0x00A84F67
		public override void Rollback()
		{
			base.Rollback();
		}

		// Token: 0x0401937B RID: 103291
		private XmlDocument m_xdLayoutsWebConfig;

		// Token: 0x0401937C RID: 103292
		private XmlDocument m_xdWPResourcesWebConfig;

		// Token: 0x0401937D RID: 103293
		private XmlDocument m_xdIsapiWebConfig;

		// Token: 0x0401937E RID: 103294
		private bool m_bLayoutsWebConfigModified;

		// Token: 0x0401937F RID: 103295
		private bool m_bWPResourcesWebConfigModified;

		// Token: 0x04019380 RID: 103296
		private bool m_bIsapiWebConfigModified;

		// Token: 0x04019381 RID: 103297
		private XmlDocument m_xdConfigWebConfig;

		// Token: 0x04019382 RID: 103298
		private bool m_bConfigWebConfigModified;
	}
}
