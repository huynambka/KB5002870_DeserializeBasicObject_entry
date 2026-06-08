using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001544 RID: 5444
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPModule
	{
		// Token: 0x0600DF0D RID: 57101 RVA: 0x0057F277 File Offset: 0x0057D477
		internal SPModule(SPWeb web, string strName, string strUrl, bool enabled)
		{
			this.m_strName = strName;
			this.m_strUrl = strUrl;
			this.m_fEnabled = enabled;
			this.m_web = web;
		}

		// Token: 0x17004469 RID: 17513
		// (get) Token: 0x0600DF0E RID: 57102 RVA: 0x0057F29C File Offset: 0x0057D49C
		public string Name
		{
			get
			{
				return this.m_strName;
			}
		}

		// Token: 0x1700446A RID: 17514
		// (get) Token: 0x0600DF0F RID: 57103 RVA: 0x0057F2A4 File Offset: 0x0057D4A4
		public string Url
		{
			get
			{
				return this.m_strUrl;
			}
		}

		// Token: 0x1700446B RID: 17515
		// (get) Token: 0x0600DF10 RID: 57104 RVA: 0x0057F2AC File Offset: 0x0057D4AC
		// (set) Token: 0x0600DF11 RID: 57105 RVA: 0x0057F2B4 File Offset: 0x0057D4B4
		public bool Enabled
		{
			get
			{
				return this.m_fEnabled;
			}
			set
			{
				if (value != this.m_fEnabled)
				{
					this.m_web.Request.EnableModule(this.m_web.Url, this.m_strName, value);
					this.m_fEnabled = value;
				}
			}
		}

		// Token: 0x1700446C RID: 17516
		// (get) Token: 0x0600DF12 RID: 57106 RVA: 0x0057F2E8 File Offset: 0x0057D4E8
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x1700446D RID: 17517
		// (get) Token: 0x0600DF13 RID: 57107 RVA: 0x0057F2F0 File Offset: 0x0057D4F0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.NestedClass)]
		public SPModule.SPModulePropertyBag Properties
		{
			get
			{
				if (this.m_properties == null)
				{
					this.m_properties = new SPModule.SPModulePropertyBag(this);
				}
				return this.m_properties;
			}
		}

		// Token: 0x0600DF14 RID: 57108 RVA: 0x0057F30C File Offset: 0x0057D50C
		internal static void ActivateFromFeature(SPFeatureDefinition featdef, XmlNode xnModule, SPWeb web)
		{
			string outerXml = xnModule.OuterXml;
			web.AllowUnsafeUpdates = true;
			ISPEnableModuleCallback enableModuleCallback = featdef.SPFeatureDefinitionContext.GetEnableModuleCallback(featdef);
			string text;
			string text2;
			if (enableModuleCallback != null)
			{
				text = enableModuleCallback.GetTemplatePath();
				text2 = enableModuleCallback.GetTemplateRelativePathForFeature();
			}
			else
			{
				text = Path.Combine(featdef.SetupFullPath, "Template");
				text2 = Path.Combine("Features", featdef.DirectoryName);
			}
			bool forceUnghost = featdef.ForceUnghost;
			web.Request.EnableModuleFromXml(text, text2, web.Url, outerXml, forceUnghost, enableModuleCallback);
		}

		// Token: 0x04008C41 RID: 35905
		private string m_strName;

		// Token: 0x04008C42 RID: 35906
		private string m_strUrl;

		// Token: 0x04008C43 RID: 35907
		private bool m_fEnabled;

		// Token: 0x04008C44 RID: 35908
		private SPWeb m_web;

		// Token: 0x04008C45 RID: 35909
		private SPModule.SPModulePropertyBag m_properties;

		// Token: 0x02001545 RID: 5445
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public class SPModulePropertyBag
		{
			// Token: 0x0600DF15 RID: 57109 RVA: 0x0057F388 File Offset: 0x0057D588
			internal SPModulePropertyBag(SPModule module)
			{
				this.m_strName = module.Name;
				this.m_properties = module.ParentWeb.Properties;
			}

			// Token: 0x1700446E RID: 17518
			public string this[string strKey]
			{
				get
				{
					return this.m_properties[this.m_strName + strKey];
				}
				set
				{
					this.m_properties[this.m_strName + strKey] = value;
				}
			}

			// Token: 0x0600DF18 RID: 57112 RVA: 0x0057F3E0 File Offset: 0x0057D5E0
			public void Update()
			{
				this.m_properties.Update();
			}

			// Token: 0x04008C46 RID: 35910
			private string m_strName;

			// Token: 0x04008C47 RID: 35911
			private SPPropertyBag m_properties;
		}
	}
}
