using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008AA RID: 2218
	internal abstract class SPFeatureDefinitionContext : IDisposable
	{
		// Token: 0x06005B7E RID: 23422
		internal abstract string GetSetupFullPath(SPFeatureDefinition featdef);

		// Token: 0x06005B7F RID: 23423
		internal abstract string GetRootDirectoryFullPath(SPFeatureDefinition featdef);

		// Token: 0x06005B80 RID: 23424
		internal abstract bool IsPathSubsumed(SPFeatureDefinition featdef, string featureRelativePath);

		// Token: 0x06005B81 RID: 23425
		internal abstract bool FileExists(SPFeatureDefinition featdef, string featureRelativePath);

		// Token: 0x06005B82 RID: 23426
		internal abstract Stream LoadFileAsStream(SPFeatureDefinition featdef, string featureRelativePath);

		// Token: 0x06005B83 RID: 23427
		internal abstract XmlTextReader LoadFileAsXmlTextReader(SPFeatureDefinition featdef, string featureRelativePath);

		// Token: 0x06005B84 RID: 23428
		internal abstract XmlDocument LoadFileAsXmlDocument(SPFeatureDefinition featdef, string featureRelativePath);

		// Token: 0x06005B85 RID: 23429
		internal abstract XmlDocument LoadFileAsLocalizedXmlDocument(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo ciFeatureCulture);

		// Token: 0x06005B86 RID: 23430
		internal abstract bool SupportsLanguage(SPFeatureDefinition featdef, CultureInfo culture);

		// Token: 0x06005B87 RID: 23431
		internal abstract void Invalidate(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture);

		// Token: 0x06005B88 RID: 23432
		internal abstract ISPEnableModuleCallback GetEnableModuleCallback(SPFeatureDefinition featdef);

		// Token: 0x1700199A RID: 6554
		// (get) Token: 0x06005B89 RID: 23433
		internal abstract string SolutionSignature { get; }

		// Token: 0x1700199B RID: 6555
		// (get) Token: 0x06005B8A RID: 23434
		internal abstract Guid? SolutionWebId { get; }

		// Token: 0x1700199C RID: 6556
		// (get) Token: 0x06005B8B RID: 23435
		internal abstract SPSolutionLevel SolutionLevel { get; }

		// Token: 0x1700199D RID: 6557
		// (get) Token: 0x06005B8C RID: 23436
		internal abstract bool ForceUnghost { get; }

		// Token: 0x1700199E RID: 6558
		// (get) Token: 0x06005B8D RID: 23437
		internal abstract bool ShouldRegisterSolutionIdWithEvents { get; }

		// Token: 0x1700199F RID: 6559
		// (get) Token: 0x06005B8E RID: 23438
		internal abstract SPFeatureDefinitionScope FeatureDefinitionScope { get; }

		// Token: 0x06005B8F RID: 23439 RVA: 0x002BB7F4 File Offset: 0x002B99F4
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06005B90 RID: 23440 RVA: 0x002BB7F6 File Offset: 0x002B99F6
		public virtual void Dispose()
		{
			this.Dispose(true);
		}
	}
}
