using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment;

internal interface ISPWebScopeSolutionInstaller
{
	void Add(string name, SPFileStream solutionWsp, SPFileStream webPartDataFile, string hashAsString, Guid solutionId, SPSolutionLevel solutionLevel, SPFeatureDefinitionScope featureDefinitionScope, bool hasAssemblies, SPUserSolutionFlags flags, Dictionary<string, SPUserSolutionFile> solutionFiles);
}
