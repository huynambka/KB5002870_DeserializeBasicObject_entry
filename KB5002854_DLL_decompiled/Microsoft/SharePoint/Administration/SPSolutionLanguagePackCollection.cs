using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionLanguagePackCollection : SPPersistedChildCollection<SPSolutionLanguagePack>
{
	internal SPSolutionLanguagePackCollection(SPSolution solution)
		: base((SPPersistedObject)solution)
	{
	}

	public SPSolutionLanguagePack Add(string path, uint lcid)
	{
		SPSolution sPSolution = (SPSolution)base.Parent;
		SPSolutionLanguagePack sPSolutionLanguagePack = null;
		SPSolution.EnsureSolutionOperationPermission();
		SPFarmSolutionPackage sPFarmSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(path);
		try
		{
			return sPSolution.AddLanguagePack(sPFarmSolutionPackage, path, lcid);
		}
		finally
		{
			SPSolutionLanguagePack.DeleteTempDir(sPFarmSolutionPackage.CabFileLocation);
		}
	}

	public void Remove(uint lcid)
	{
		SPSolution sPSolution = (SPSolution)base.Parent;
		sPSolution.RemoveLanguagePack(lcid);
	}

	public override void Remove(Guid id)
	{
		SPSolutionLanguagePack sPSolutionLanguagePack = base[id];
		Remove(sPSolutionLanguagePack.LocaleId);
	}
}
