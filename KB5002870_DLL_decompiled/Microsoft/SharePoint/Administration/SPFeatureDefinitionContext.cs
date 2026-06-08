using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPFeatureDefinitionContext : IDisposable
{
	internal abstract string SolutionSignature { get; }

	internal abstract Guid? SolutionWebId { get; }

	internal abstract SPSolutionLevel SolutionLevel { get; }

	internal abstract bool ForceUnghost { get; }

	internal abstract bool ShouldRegisterSolutionIdWithEvents { get; }

	internal abstract SPFeatureDefinitionScope FeatureDefinitionScope { get; }

	internal abstract string GetSetupFullPath(SPFeatureDefinition featdef);

	internal abstract string GetRootDirectoryFullPath(SPFeatureDefinition featdef);

	internal abstract bool IsPathSubsumed(SPFeatureDefinition featdef, string featureRelativePath);

	internal abstract bool FileExists(SPFeatureDefinition featdef, string featureRelativePath);

	internal abstract Stream LoadFileAsStream(SPFeatureDefinition featdef, string featureRelativePath);

	internal abstract XmlTextReader LoadFileAsXmlTextReader(SPFeatureDefinition featdef, string featureRelativePath);

	internal abstract XmlDocument LoadFileAsXmlDocument(SPFeatureDefinition featdef, string featureRelativePath);

	internal abstract XmlDocument LoadFileAsLocalizedXmlDocument(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo ciFeatureCulture);

	internal abstract bool SupportsLanguage(SPFeatureDefinition featdef, CultureInfo culture);

	internal abstract void Invalidate(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture);

	internal abstract ISPEnableModuleCallback GetEnableModuleCallback(SPFeatureDefinition featdef);

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual void Dispose()
	{
		Dispose(disposing: true);
	}
}
