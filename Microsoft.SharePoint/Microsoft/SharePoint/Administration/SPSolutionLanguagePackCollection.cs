using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A05 RID: 2565
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSolutionLanguagePackCollection : SPPersistedChildCollection<SPSolutionLanguagePack>
	{
		// Token: 0x06006B90 RID: 27536 RVA: 0x0032A864 File Offset: 0x00328A64
		internal SPSolutionLanguagePackCollection(SPSolution solution)
			: base(solution)
		{
		}

		// Token: 0x06006B91 RID: 27537 RVA: 0x0032A870 File Offset: 0x00328A70
		public SPSolutionLanguagePack Add(string path, uint lcid)
		{
			SPSolution spsolution = (SPSolution)base.Parent;
			SPSolutionLanguagePack spsolutionLanguagePack = null;
			SPSolution.EnsureSolutionOperationPermission();
			SPFarmSolutionPackage spfarmSolutionPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(path);
			try
			{
				spsolutionLanguagePack = spsolution.AddLanguagePack(spfarmSolutionPackage, path, lcid);
			}
			finally
			{
				SPSolutionLanguagePack.DeleteTempDir(spfarmSolutionPackage.CabFileLocation);
			}
			return spsolutionLanguagePack;
		}

		// Token: 0x06006B92 RID: 27538 RVA: 0x0032A8C0 File Offset: 0x00328AC0
		public void Remove(uint lcid)
		{
			SPSolution spsolution = (SPSolution)base.Parent;
			spsolution.RemoveLanguagePack(lcid);
		}

		// Token: 0x06006B93 RID: 27539 RVA: 0x0032A8E0 File Offset: 0x00328AE0
		public override void Remove(Guid id)
		{
			SPSolutionLanguagePack spsolutionLanguagePack = base[id];
			this.Remove(spsolutionLanguagePack.LocaleId);
		}
	}
}
