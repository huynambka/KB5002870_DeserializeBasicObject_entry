using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200182B RID: 6187
	internal sealed class SPWebScopeSolutionInstaller : ISPWebScopeSolutionInstaller
	{
		// Token: 0x0600FFB9 RID: 65465 RVA: 0x00649924 File Offset: 0x00647B24
		public SPWebScopeSolutionInstaller(SPWeb web)
		{
			this.web = web;
		}

		// Token: 0x0600FFBA RID: 65466 RVA: 0x00649934 File Offset: 0x00647B34
		private SPUserSolution GetUserSolution(string name, SPFileStream solutionWsp, SPFileStream webPartDataFile, string hashAsString, Guid solutionId, SPSolutionLevel solutionLevel, SPFeatureDefinitionScope featureDefinitionScope, bool hasAssemblies, SPUserSolutionFlags flags)
		{
			Guid id = this.web.ID;
			Guid appInstanceId = this.web.AppInstanceId;
			SPUserSolutionStatus spuserSolutionStatus = SPUserSolutionStatus.Activated;
			byte[] array = null;
			if (solutionWsp.Length != 0L)
			{
				array = new byte[solutionWsp.Length];
				solutionWsp.Read(array, 0, array.Length);
			}
			byte[] array2 = null;
			if (webPartDataFile.Length != 0L)
			{
				array2 = new byte[webPartDataFile.Length];
				webPartDataFile.Read(array2, 0, array2.Length);
			}
			return new SPUserSolution(name, solutionId, new Guid?(id), solutionLevel, new Guid?(appInstanceId), featureDefinitionScope, hashAsString, spuserSolutionStatus, hasAssemblies, flags, false, array, array2);
		}

		// Token: 0x0600FFBB RID: 65467 RVA: 0x006499D8 File Offset: 0x00647BD8
		private void AddSolution(SPUserSolution userSolution, string hashAsString, Dictionary<string, SPUserSolutionFile> solutionFiles)
		{
			int num = -1;
			SPSite site = this.web.Site;
			SPUserCodeSolutionPackage.AddToSolutionsTable(site, userSolution, hashAsString, num, solutionFiles);
			this.web.FlushFeatureDefinitions();
		}

		// Token: 0x0600FFBC RID: 65468 RVA: 0x00649A08 File Offset: 0x00647C08
		public void Add(string name, SPFileStream solutionWsp, SPFileStream webPartDataFile, string hashAsString, Guid solutionId, SPSolutionLevel solutionLevel, SPFeatureDefinitionScope featureDefinitionScope, bool hasAssemblies, SPUserSolutionFlags flags, Dictionary<string, SPUserSolutionFile> solutionFiles)
		{
			SPUserSolution userSolution = this.GetUserSolution(name, solutionWsp, webPartDataFile, hashAsString, solutionId, solutionLevel, featureDefinitionScope, hasAssemblies, flags);
			this.AddSolution(userSolution, hashAsString, solutionFiles);
		}

		// Token: 0x04009DA5 RID: 40357
		private SPWeb web;
	}
}
