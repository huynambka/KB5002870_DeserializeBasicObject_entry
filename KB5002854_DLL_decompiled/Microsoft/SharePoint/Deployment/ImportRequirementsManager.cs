using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class ImportRequirementsManager : RequirementsManager
{
	private SPFeatureDefinitionCollection m_FeatureDefinitions;

	private SafeControls m_SafeControl;

	private ImportDataFileManager m_importDataFileManager;

	private static string MinCtypesFeatureDefinition = "c94c1702-30a7-454c-be15-5a895223428d";

	private List<string> SPOFeatureDefinitionlistOnly = new List<string> { MinCtypesFeatureDefinition };

	private Dictionary<Guid, bool> m_VerifiedWebParts = new Dictionary<Guid, bool>();

	private List<string> m_Warnings;

	public List<string> Warnings => m_Warnings;

	private SPFeatureDefinitionCollection FeatureDefinitions
	{
		get
		{
			if (m_FeatureDefinitions == null)
			{
				m_FeatureDefinitions = SPFarm.Local.FeatureDefinitions;
			}
			return m_FeatureDefinitions;
		}
	}

	private SafeControls SafeControl
	{
		get
		{
			if (m_SafeControl == null)
			{
				m_SafeControl = new SafeControls(base.Site.WebApplication, base.Site.Zone);
			}
			return m_SafeControl;
		}
	}

	public ImportRequirementsManager(ImportDataFileManager dataFileManager, SPSite site)
		: base(dataFileManager, site)
	{
		m_importDataFileManager = dataFileManager;
		m_Warnings = new List<string>();
	}

	public void DeserializeAndValidate()
	{
		using Stream stream = m_importDataFileManager.FileStreamFromDataFile(base.RequirementFileName);
		if (stream == null)
		{
			Warnings.Add(SPResource.GetString("ImportRequirementFileNotFound", base.RequirementFile.Name));
			return;
		}
		using XmlReader xmlReader = SPImport.CreateXmlReader(stream, "urn:deployment-requirements-schema", "DeploymentRequirements.xsd", ((SPImportSettings)m_importDataFileManager.DeploymentSettings).UseConstrainedXSDValidation);
		while (xmlReader.Read())
		{
			if (xmlReader.IsStartElement("Requirement"))
			{
				string attribute = xmlReader.GetAttribute("Type");
				string attribute2 = xmlReader.GetAttribute("Id");
				string attribute3 = xmlReader.GetAttribute("Name");
				string data = null;
				if (xmlReader.MoveToAttribute("Data"))
				{
					data = xmlReader.GetAttribute("Data");
				}
				SPRequirementObjectType type = (SPRequirementObjectType)Enum.Parse(typeof(SPRequirementObjectType), attribute);
				SPRequirementObject reqObj = new SPRequirementObject(type, attribute2, attribute3, data);
				Validate(reqObj);
			}
		}
	}

	private void Validate(SPRequirementObject reqObj)
	{
		switch (reqObj.RequirementType)
		{
		case SPRequirementObjectType.FeatureDefinition:
			VerifyFeatureDefinition(reqObj);
			break;
		case SPRequirementObjectType.WebTemplate:
			VerifyWebTemplate(reqObj);
			break;
		case SPRequirementObjectType.WebPart:
			VerifyWebPart(reqObj);
			break;
		case SPRequirementObjectType.Language:
			VerifyLanguage(reqObj);
			break;
		}
	}

	private void VerifyWebPart(SPRequirementObject reqObj)
	{
		Guid guid = new Guid(reqObj.Name);
		if (!m_VerifiedWebParts.ContainsKey(guid))
		{
			Type type = null;
			if (SafeControl.InitializationSucceeded)
			{
				type = SafeControl.GetTypeFromGuid(isAppWeb: false, guid, Guid.Empty, null, null, null, throwIfNotSafe: false);
			}
			m_VerifiedWebParts.Add(guid, type != null);
			if (!(type != null))
			{
				Warnings.Add(SPResource.GetString("WebPartNotFound", reqObj.Id, reqObj.Data));
			}
		}
	}

	private void VerifyFeatureDefinition(SPRequirementObject reqObj)
	{
		if (!SPOFeatureDefinitionlistOnly.Contains(reqObj.Id))
		{
			Guid featureId = new Guid(reqObj.Id);
			SPFeatureDefinition sPFeatureDefinition = FeatureDefinitions[featureId];
			if (null == sPFeatureDefinition)
			{
				throw new SPException(SPResource.GetString("FeatureNotFound", reqObj.Name, reqObj.Data));
			}
			Version version = SPUtility.CanonicalizeVersion(reqObj.Data);
			if (version > sPFeatureDefinition.Version)
			{
				throw new SPException(SPResource.GetString("FeatureVersionBelowMinium", reqObj.Name, sPFeatureDefinition.Version.ToString(4), version.ToString(4)));
			}
		}
	}

	private void VerifyWebTemplate(SPRequirementObject reqObj)
	{
		if (string.IsNullOrEmpty(reqObj.Data))
		{
			VerifyInstalledLanguage(reqObj.Name, reqObj.Name);
		}
		else
		{
			VerifyInstalledLanguage(reqObj.Name, reqObj.Data);
		}
		uint lCID = uint.Parse(reqObj.Name, CultureInfo.InvariantCulture);
		SPWebTemplateCollection webTemplates = base.Site.GetWebTemplates(lCID);
		for (int i = 0; i < webTemplates.Count; i++)
		{
			if (GetNormalizedWebTemplateName(webTemplates[i].Name) == GetNormalizedWebTemplateName(reqObj.Id))
			{
				return;
			}
		}
		throw new SPException(SPResource.GetString("WebTemplateNotFound", reqObj.Id, reqObj.Name));
	}

	private static string GetNormalizedWebTemplateName(string webTemplateName)
	{
		string[] array = webTemplateName.Split('#');
		return array[0].ToUpper(CultureInfo.InvariantCulture);
	}

	private void VerifyLanguage(SPRequirementObject reqObj)
	{
		VerifyInstalledLanguage(reqObj.Id, reqObj.Name);
	}

	private void VerifyInstalledLanguage(string id, string name)
	{
		uint num = uint.Parse(id, CultureInfo.InvariantCulture);
		for (int i = 0; i < base.InstalledLanguages.Count; i++)
		{
			if (base.InstalledLanguages[i].LCID == num)
			{
				return;
			}
		}
		throw new SPException(SPResource.GetString("LanguageNotFound", name));
	}
}
