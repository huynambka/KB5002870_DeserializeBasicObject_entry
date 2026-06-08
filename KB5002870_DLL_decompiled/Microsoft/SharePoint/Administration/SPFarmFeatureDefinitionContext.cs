using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPFarmFeatureDefinitionContext : SPFeatureDefinitionContext
{
	internal override string SolutionSignature => null;

	internal override Guid? SolutionWebId => null;

	internal override SPSolutionLevel SolutionLevel => SPSolutionLevel.Active;

	internal override bool ForceUnghost => false;

	internal override bool ShouldRegisterSolutionIdWithEvents => false;

	internal override SPFeatureDefinitionScope FeatureDefinitionScope => SPFeatureDefinitionScope.Farm;

	internal override string GetSetupFullPath(SPFeatureDefinition featdef)
	{
		string text = FeatureRelativeToTemplateRelativePath(featdef, "feature.xml");
		string setupRelativePath = "Template" + Path.DirectorySeparatorChar + text;
		return SPUtility.GetGenericSetupPathRootWithFallback(setupRelativePath, featdef.CompatibilityLevel);
	}

	internal override string GetRootDirectoryFullPath(SPFeatureDefinition featdef)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(featdef.SetupFullPath);
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append("Template");
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append("Features");
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append(featdef.DirectoryName);
		return stringBuilder.ToString();
	}

	internal override bool IsPathSubsumed(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string pathSubsumed = FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
		return SPUtility.IsPathSubsumed(pathSubsumed, featdef.RootDirectory);
	}

	internal override bool FileExists(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string path = FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
		return File.Exists(path);
	}

	internal override Stream LoadFileAsStream(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string path = FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
		return File.OpenRead(path);
	}

	internal override XmlTextReader LoadFileAsXmlTextReader(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string url = FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
		XmlTextReader xmlTextReader = new XmlTextReader(url);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return xmlTextReader;
	}

	internal override XmlDocument LoadFileAsXmlDocument(SPFeatureDefinition featdef, string featureRelativePath)
	{
		XmlDocument xmlDocument = null;
		string pathTemplateRelativeXml = FeatureRelativeToTemplateRelativePath(featdef, featureRelativePath);
		return SPXmlDocCache.GetGlobalXmlDocument(pathTemplateRelativeXml, featdef);
	}

	internal override XmlDocument LoadFileAsLocalizedXmlDocument(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo ciFeatureCulture)
	{
		XmlDocument xmlDocument = null;
		string pathTemplateRelativeXml = FeatureRelativeToTemplateRelativePath(featdef, featureRelativePath);
		return SPXmlDocCache.GetLocalizedXmlDocument(pathTemplateRelativeXml, featdef, ciFeatureCulture);
	}

	internal override bool SupportsLanguage(SPFeatureDefinition featdef, CultureInfo culture)
	{
		return FileExists(featdef, SPFeatureDefinition.GetResourceFileFeatureRelativePath(culture));
	}

	internal override void Invalidate(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture)
	{
	}

	internal override ISPEnableModuleCallback GetEnableModuleCallback(SPFeatureDefinition featdef)
	{
		return null;
	}

	private string FeatureRelativeToTemplateRelativePath(SPFeatureDefinition featdef, string featureRelativePath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Features");
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append(featdef.DirectoryName);
		stringBuilder.Append(Path.DirectorySeparatorChar);
		stringBuilder.Append(featureRelativePath);
		return stringBuilder.ToString();
	}

	private string FeatureRelativeToAbsolutePath(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string text = featdef.RootDirectory;
		if (!string.IsNullOrEmpty(featureRelativePath))
		{
			text = text + Path.DirectorySeparatorChar + featureRelativePath;
		}
		return text;
	}
}
