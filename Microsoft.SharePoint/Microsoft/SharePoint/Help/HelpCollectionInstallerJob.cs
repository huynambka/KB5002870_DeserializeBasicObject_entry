using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001ADB RID: 6875
	[Guid("FF3D0E64-1B4F-40F9-B149-987534476FDC")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class HelpCollectionInstallerJob : SPServerJobDefinition
	{
		// Token: 0x06011232 RID: 70194 RVA: 0x006A49F9 File Offset: 0x006A2BF9
		public HelpCollectionInstallerJob()
		{
		}

		// Token: 0x06011233 RID: 70195 RVA: 0x006A4A01 File Offset: 0x006A2C01
		public HelpCollectionInstallerJob(string jobName, SPServer server)
			: base(jobName, server)
		{
			this._pathToHelpCollections = null;
			this._lcid = 0U;
			this._helpCabs = null;
		}

		// Token: 0x06011234 RID: 70196 RVA: 0x006A4A20 File Offset: 0x006A2C20
		public HelpCollectionInstallerJob(string jobName, SPServer server, string pathToHelpCabDirectory, uint locale, string[] hcCabNames)
			: base(jobName, server)
		{
			this._pathToHelpCollections = pathToHelpCabDirectory;
			this._lcid = locale;
			this._helpCabs = hcCabNames;
		}

		// Token: 0x06011235 RID: 70197 RVA: 0x006A4A41 File Offset: 0x006A2C41
		public HelpCollectionInstallerJob(string jobName, SPServer server, string pathToHelpCab)
			: base(jobName, server)
		{
			this._pathToHelpCollections = pathToHelpCab;
			this._installOneCollection = true;
		}

		// Token: 0x17005405 RID: 21509
		// (get) Token: 0x06011236 RID: 70198 RVA: 0x006A4A5C File Offset: 0x006A2C5C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleHelpCollectionInstallation", new object[] { (base.Server != null) ? base.Server.DisplayName : string.Empty });
			}
		}

		// Token: 0x17005406 RID: 21510
		// (get) Token: 0x06011237 RID: 70199 RVA: 0x006A4A9E File Offset: 0x006A2C9E
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobTitleHelpCollectionInstallationDescription", new object[0]);
			}
		}

		// Token: 0x06011238 RID: 70200 RVA: 0x006A4AB0 File Offset: 0x006A2CB0
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void Execute(SPJobState jobState)
		{
			if (this._installOneCollection)
			{
				base.UpdateProgress(0);
				HelpCollectionManager.InstallOneHelpCollection(this._pathToHelpCollections);
				base.UpdateProgress(100);
				return;
			}
			List<string> helpCabsInPath = HelpCollectionManager.GetHelpCabsInPath(this._pathToHelpCollections, this._lcid, this._helpCabs);
			if (helpCabsInPath.Count == 0)
			{
				return;
			}
			int num = (int)Math.Floor(100.0 / (double)helpCabsInPath.Count);
			int num2 = 0;
			Exception ex = null;
			base.UpdateProgress(num2);
			foreach (string text in helpCabsInPath)
			{
				try
				{
					HelpCollectionManager.InstallOneHelpCollection(text);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1664579446U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex2.ToString() });
					ex = ex2;
				}
				num2 += num;
				base.UpdateProgress(num2);
			}
			if (num2 < 100)
			{
				num2 = 100;
				base.UpdateProgress(num2);
			}
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x0400B569 RID: 46441
		internal const string JobNamePrefix = "HcInstall_JobDef";

		// Token: 0x0400B56A RID: 46442
		[Persisted]
		private string _pathToHelpCollections;

		// Token: 0x0400B56B RID: 46443
		[Persisted]
		private uint _lcid;

		// Token: 0x0400B56C RID: 46444
		[Persisted]
		private string[] _helpCabs;

		// Token: 0x0400B56D RID: 46445
		[Persisted]
		private bool _installOneCollection;
	}
}
