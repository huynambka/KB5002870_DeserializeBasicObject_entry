using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Deployment;

internal sealed class SPWebScopeSolutionInstaller : ISPWebScopeSolutionInstaller
{
	private SPWeb web;

	public SPWebScopeSolutionInstaller(SPWeb web)
	{
		this.web = web;
	}

	private SPUserSolution GetUserSolution(string name, SPFileStream solutionWsp, SPFileStream webPartDataFile, string hashAsString, Guid solutionId, SPSolutionLevel solutionLevel, SPFeatureDefinitionScope featureDefinitionScope, bool hasAssemblies, SPUserSolutionFlags flags)
	{
		Guid iD = web.ID;
		Guid appInstanceId = web.AppInstanceId;
		SPUserSolutionStatus status = SPUserSolutionStatus.Activated;
		byte[] array = null;
		if (solutionWsp.Length != 0)
		{
			array = new byte[solutionWsp.Length];
			solutionWsp.Read(array, 0, array.Length);
		}
		byte[] array2 = null;
		if (webPartDataFile.Length != 0)
		{
			array2 = new byte[webPartDataFile.Length];
			webPartDataFile.Read(array2, 0, array2.Length);
		}
		return new SPUserSolution(name, solutionId, iD, solutionLevel, appInstanceId, featureDefinitionScope, hashAsString, status, hasAssemblies, flags, delayLoad: false, array, array2);
	}

	private void AddSolution(SPUserSolution userSolution, string hashAsString, Dictionary<string, SPUserSolutionFile> solutionFiles)
	{
		int solutionGalleryItemId = -1;
		SPSite site = web.Site;
		SPUserCodeSolutionPackage.AddToSolutionsTable(site, userSolution, hashAsString, solutionGalleryItemId, solutionFiles);
		web.FlushFeatureDefinitions();
	}

	public void Add(string name, SPFileStream solutionWsp, SPFileStream webPartDataFile, string hashAsString, Guid solutionId, SPSolutionLevel solutionLevel, SPFeatureDefinitionScope featureDefinitionScope, bool hasAssemblies, SPUserSolutionFlags flags, Dictionary<string, SPUserSolutionFile> solutionFiles)
	{
		SPUserSolution userSolution = GetUserSolution(name, solutionWsp, webPartDataFile, hashAsString, solutionId, solutionLevel, featureDefinitionScope, hasAssemblies, flags);
		AddSolution(userSolution, hashAsString, solutionFiles);
	}
}
