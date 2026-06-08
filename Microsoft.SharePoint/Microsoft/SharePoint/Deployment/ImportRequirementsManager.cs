using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001799 RID: 6041
	internal class ImportRequirementsManager : RequirementsManager
	{
		// Token: 0x0600FAF0 RID: 64240 RVA: 0x00629C30 File Offset: 0x00627E30
		public ImportRequirementsManager(ImportDataFileManager dataFileManager, SPSite site)
			: base(dataFileManager, site)
		{
			this.m_importDataFileManager = dataFileManager;
			this.m_Warnings = new List<string>();
		}

		// Token: 0x17004D3B RID: 19771
		// (get) Token: 0x0600FAF1 RID: 64241 RVA: 0x00629C7A File Offset: 0x00627E7A
		public List<string> Warnings
		{
			get
			{
				return this.m_Warnings;
			}
		}

		// Token: 0x0600FAF2 RID: 64242 RVA: 0x00629C84 File Offset: 0x00627E84
		public void DeserializeAndValidate()
		{
			using (Stream stream = this.m_importDataFileManager.FileStreamFromDataFile(base.RequirementFileName))
			{
				if (stream == null)
				{
					this.Warnings.Add(SPResource.GetString("ImportRequirementFileNotFound", new object[] { base.RequirementFile.Name }));
				}
				else
				{
					using (XmlReader xmlReader = SPImport.CreateXmlReader(stream, "urn:deployment-requirements-schema", "DeploymentRequirements.xsd", ((SPImportSettings)this.m_importDataFileManager.DeploymentSettings).UseConstrainedXSDValidation))
					{
						while (xmlReader.Read())
						{
							if (xmlReader.IsStartElement("Requirement"))
							{
								string attribute = xmlReader.GetAttribute("Type");
								string attribute2 = xmlReader.GetAttribute("Id");
								string attribute3 = xmlReader.GetAttribute("Name");
								string text = null;
								if (xmlReader.MoveToAttribute("Data"))
								{
									text = xmlReader.GetAttribute("Data");
								}
								SPRequirementObjectType sprequirementObjectType = (SPRequirementObjectType)Enum.Parse(typeof(SPRequirementObjectType), attribute);
								SPRequirementObject sprequirementObject = new SPRequirementObject(sprequirementObjectType, attribute2, attribute3, text);
								this.Validate(sprequirementObject);
							}
						}
					}
				}
			}
		}

		// Token: 0x17004D3C RID: 19772
		// (get) Token: 0x0600FAF3 RID: 64243 RVA: 0x00629DBC File Offset: 0x00627FBC
		private SPFeatureDefinitionCollection FeatureDefinitions
		{
			get
			{
				if (this.m_FeatureDefinitions == null)
				{
					this.m_FeatureDefinitions = SPFarm.Local.FeatureDefinitions;
				}
				return this.m_FeatureDefinitions;
			}
		}

		// Token: 0x17004D3D RID: 19773
		// (get) Token: 0x0600FAF4 RID: 64244 RVA: 0x00629DDC File Offset: 0x00627FDC
		private SafeControls SafeControl
		{
			get
			{
				if (this.m_SafeControl == null)
				{
					this.m_SafeControl = new SafeControls(base.Site.WebApplication, base.Site.Zone);
				}
				return this.m_SafeControl;
			}
		}

		// Token: 0x0600FAF5 RID: 64245 RVA: 0x00629E10 File Offset: 0x00628010
		private void Validate(SPRequirementObject reqObj)
		{
			switch (reqObj.RequirementType)
			{
			case SPRequirementObjectType.FeatureDefinition:
				this.VerifyFeatureDefinition(reqObj);
				return;
			case SPRequirementObjectType.WebTemplate:
				this.VerifyWebTemplate(reqObj);
				return;
			case SPRequirementObjectType.WebPart:
				this.VerifyWebPart(reqObj);
				return;
			case SPRequirementObjectType.Language:
				this.VerifyLanguage(reqObj);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FAF6 RID: 64246 RVA: 0x00629E5C File Offset: 0x0062805C
		private void VerifyWebPart(SPRequirementObject reqObj)
		{
			Guid guid = new Guid(reqObj.Name);
			if (this.m_VerifiedWebParts.ContainsKey(guid))
			{
				return;
			}
			Type type = null;
			if (this.SafeControl.InitializationSucceeded)
			{
				type = this.SafeControl.GetTypeFromGuid(false, guid, Guid.Empty, null, null, null, false);
			}
			this.m_VerifiedWebParts.Add(guid, type != null);
			if (type != null)
			{
				return;
			}
			this.Warnings.Add(SPResource.GetString("WebPartNotFound", new object[] { reqObj.Id, reqObj.Data }));
		}

		// Token: 0x0600FAF7 RID: 64247 RVA: 0x00629F00 File Offset: 0x00628100
		private void VerifyFeatureDefinition(SPRequirementObject reqObj)
		{
			if (this.SPOFeatureDefinitionlistOnly.Contains(reqObj.Id))
			{
				return;
			}
			Guid guid = new Guid(reqObj.Id);
			SPFeatureDefinition spfeatureDefinition = this.FeatureDefinitions[guid];
			if (null == spfeatureDefinition)
			{
				throw new SPException(SPResource.GetString("FeatureNotFound", new object[] { reqObj.Name, reqObj.Data }));
			}
			Version version = SPUtility.CanonicalizeVersion(reqObj.Data);
			if (version > spfeatureDefinition.Version)
			{
				throw new SPException(SPResource.GetString("FeatureVersionBelowMinium", new object[]
				{
					reqObj.Name,
					spfeatureDefinition.Version.ToString(4),
					version.ToString(4)
				}));
			}
		}

		// Token: 0x0600FAF8 RID: 64248 RVA: 0x00629FC8 File Offset: 0x006281C8
		private void VerifyWebTemplate(SPRequirementObject reqObj)
		{
			if (string.IsNullOrEmpty(reqObj.Data))
			{
				this.VerifyInstalledLanguage(reqObj.Name, reqObj.Name);
			}
			else
			{
				this.VerifyInstalledLanguage(reqObj.Name, reqObj.Data);
			}
			uint num = uint.Parse(reqObj.Name, CultureInfo.InvariantCulture);
			SPWebTemplateCollection webTemplates = base.Site.GetWebTemplates(num);
			for (int i = 0; i < webTemplates.Count; i++)
			{
				if (ImportRequirementsManager.GetNormalizedWebTemplateName(webTemplates[i].Name) == ImportRequirementsManager.GetNormalizedWebTemplateName(reqObj.Id))
				{
					return;
				}
			}
			throw new SPException(SPResource.GetString("WebTemplateNotFound", new object[] { reqObj.Id, reqObj.Name }));
		}

		// Token: 0x0600FAF9 RID: 64249 RVA: 0x0062A084 File Offset: 0x00628284
		private static string GetNormalizedWebTemplateName(string webTemplateName)
		{
			string[] array = webTemplateName.Split(new char[] { '#' });
			return array[0].ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600FAFA RID: 64250 RVA: 0x0062A0B2 File Offset: 0x006282B2
		private void VerifyLanguage(SPRequirementObject reqObj)
		{
			this.VerifyInstalledLanguage(reqObj.Id, reqObj.Name);
		}

		// Token: 0x0600FAFB RID: 64251 RVA: 0x0062A0C8 File Offset: 0x006282C8
		private void VerifyInstalledLanguage(string id, string name)
		{
			uint num = uint.Parse(id, CultureInfo.InvariantCulture);
			for (int i = 0; i < base.InstalledLanguages.Count; i++)
			{
				if ((long)base.InstalledLanguages[i].LCID == (long)((ulong)num))
				{
					return;
				}
			}
			throw new SPException(SPResource.GetString("LanguageNotFound", new object[] { name }));
		}

		// Token: 0x04009B14 RID: 39700
		private SPFeatureDefinitionCollection m_FeatureDefinitions;

		// Token: 0x04009B15 RID: 39701
		private SafeControls m_SafeControl;

		// Token: 0x04009B16 RID: 39702
		private ImportDataFileManager m_importDataFileManager;

		// Token: 0x04009B17 RID: 39703
		private static string MinCtypesFeatureDefinition = "c94c1702-30a7-454c-be15-5a895223428d";

		// Token: 0x04009B18 RID: 39704
		private List<string> SPOFeatureDefinitionlistOnly = new List<string> { ImportRequirementsManager.MinCtypesFeatureDefinition };

		// Token: 0x04009B19 RID: 39705
		private Dictionary<Guid, bool> m_VerifiedWebParts = new Dictionary<Guid, bool>();

		// Token: 0x04009B1A RID: 39706
		private List<string> m_Warnings;
	}
}
