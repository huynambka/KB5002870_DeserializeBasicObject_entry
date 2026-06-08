using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200179A RID: 6042
	internal interface ISPWebScopeSolutionInstaller
	{
		// Token: 0x0600FAFD RID: 64253
		void Add(string name, SPFileStream solutionWsp, SPFileStream webPartDataFile, string hashAsString, Guid solutionId, SPSolutionLevel solutionLevel, SPFeatureDefinitionScope featureDefinitionScope, bool hasAssemblies, SPUserSolutionFlags flags, Dictionary<string, SPUserSolutionFile> solutionFiles);
	}
}
