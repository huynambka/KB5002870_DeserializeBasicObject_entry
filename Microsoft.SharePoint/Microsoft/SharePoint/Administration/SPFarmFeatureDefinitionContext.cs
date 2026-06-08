using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008AB RID: 2219
	internal sealed class SPFarmFeatureDefinitionContext : SPFeatureDefinitionContext
	{
		// Token: 0x06005B92 RID: 23442 RVA: 0x002BB808 File Offset: 0x002B9A08
		internal override string GetSetupFullPath(SPFeatureDefinition featdef)
		{
			string text = this.FeatureRelativeToTemplateRelativePath(featdef, "feature.xml");
			string text2 = "Template" + Path.DirectorySeparatorChar + text;
			return SPUtility.GetGenericSetupPathRootWithFallback(text2, featdef.CompatibilityLevel);
		}

		// Token: 0x06005B93 RID: 23443 RVA: 0x002BB844 File Offset: 0x002B9A44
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

		// Token: 0x06005B94 RID: 23444 RVA: 0x002BB8B4 File Offset: 0x002B9AB4
		internal override bool IsPathSubsumed(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string text = this.FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
			return SPUtility.IsPathSubsumed(text, featdef.RootDirectory);
		}

		// Token: 0x06005B95 RID: 23445 RVA: 0x002BB8D8 File Offset: 0x002B9AD8
		internal override bool FileExists(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string text = this.FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
			return File.Exists(text);
		}

		// Token: 0x06005B96 RID: 23446 RVA: 0x002BB8F4 File Offset: 0x002B9AF4
		internal override Stream LoadFileAsStream(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string text = this.FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
			return File.OpenRead(text);
		}

		// Token: 0x06005B97 RID: 23447 RVA: 0x002BB910 File Offset: 0x002B9B10
		internal override XmlTextReader LoadFileAsXmlTextReader(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string text = this.FeatureRelativeToAbsolutePath(featdef, featureRelativePath);
			return new XmlTextReader(text)
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
		}

		// Token: 0x06005B98 RID: 23448 RVA: 0x002BB938 File Offset: 0x002B9B38
		internal override XmlDocument LoadFileAsXmlDocument(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string text = this.FeatureRelativeToTemplateRelativePath(featdef, featureRelativePath);
			return SPXmlDocCache.GetGlobalXmlDocument(text, featdef);
		}

		// Token: 0x06005B99 RID: 23449 RVA: 0x002BB95C File Offset: 0x002B9B5C
		internal override XmlDocument LoadFileAsLocalizedXmlDocument(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo ciFeatureCulture)
		{
			string text = this.FeatureRelativeToTemplateRelativePath(featdef, featureRelativePath);
			return SPXmlDocCache.GetLocalizedXmlDocument(text, featdef, ciFeatureCulture);
		}

		// Token: 0x06005B9A RID: 23450 RVA: 0x002BB97E File Offset: 0x002B9B7E
		internal override bool SupportsLanguage(SPFeatureDefinition featdef, CultureInfo culture)
		{
			return this.FileExists(featdef, SPFeatureDefinition.GetResourceFileFeatureRelativePath(culture));
		}

		// Token: 0x06005B9B RID: 23451 RVA: 0x002BB98D File Offset: 0x002B9B8D
		internal override void Invalidate(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture)
		{
		}

		// Token: 0x06005B9C RID: 23452 RVA: 0x002BB98F File Offset: 0x002B9B8F
		internal override ISPEnableModuleCallback GetEnableModuleCallback(SPFeatureDefinition featdef)
		{
			return null;
		}

		// Token: 0x170019A0 RID: 6560
		// (get) Token: 0x06005B9D RID: 23453 RVA: 0x002BB992 File Offset: 0x002B9B92
		internal override string SolutionSignature
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170019A1 RID: 6561
		// (get) Token: 0x06005B9E RID: 23454 RVA: 0x002BB998 File Offset: 0x002B9B98
		internal override Guid? SolutionWebId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170019A2 RID: 6562
		// (get) Token: 0x06005B9F RID: 23455 RVA: 0x002BB9AE File Offset: 0x002B9BAE
		internal override SPSolutionLevel SolutionLevel
		{
			get
			{
				return SPSolutionLevel.Active;
			}
		}

		// Token: 0x170019A3 RID: 6563
		// (get) Token: 0x06005BA0 RID: 23456 RVA: 0x002BB9B1 File Offset: 0x002B9BB1
		internal override bool ForceUnghost
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170019A4 RID: 6564
		// (get) Token: 0x06005BA1 RID: 23457 RVA: 0x002BB9B4 File Offset: 0x002B9BB4
		internal override bool ShouldRegisterSolutionIdWithEvents
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170019A5 RID: 6565
		// (get) Token: 0x06005BA2 RID: 23458 RVA: 0x002BB9B7 File Offset: 0x002B9BB7
		internal override SPFeatureDefinitionScope FeatureDefinitionScope
		{
			get
			{
				return SPFeatureDefinitionScope.Farm;
			}
		}

		// Token: 0x06005BA3 RID: 23459 RVA: 0x002BB9BC File Offset: 0x002B9BBC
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

		// Token: 0x06005BA4 RID: 23460 RVA: 0x002BBA10 File Offset: 0x002B9C10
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
}
