using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB1 RID: 6833
	[Guid("7c64a639-5920-412f-9816-1915c513beaa")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPProdCustomerSet : SPPersistedObject
	{
		// Token: 0x170053C7 RID: 21447
		// (get) Token: 0x06011112 RID: 69906 RVA: 0x0069BEA5 File Offset: 0x0069A0A5
		// (set) Token: 0x06011113 RID: 69907 RVA: 0x0069BEAD File Offset: 0x0069A0AD
		public int ProdCustomerSetVersion
		{
			get
			{
				return this.version;
			}
			internal set
			{
				this.version = value;
			}
		}

		// Token: 0x170053C8 RID: 21448
		// (get) Token: 0x06011114 RID: 69908 RVA: 0x0069BEB6 File Offset: 0x0069A0B6
		// (set) Token: 0x06011115 RID: 69909 RVA: 0x0069BEBE File Offset: 0x0069A0BE
		public string ProdCustomerSetMemberList
		{
			get
			{
				return this.memberList;
			}
			internal set
			{
				this.memberList = value;
			}
		}

		// Token: 0x06011116 RID: 69910 RVA: 0x0069BEC7 File Offset: 0x0069A0C7
		public SPProdCustomerSet()
		{
		}

		// Token: 0x06011117 RID: 69911 RVA: 0x0069BECF File Offset: 0x0069A0CF
		internal SPProdCustomerSet(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
			this.version = -1;
		}

		// Token: 0x06011118 RID: 69912 RVA: 0x0069BEE1 File Offset: 0x0069A0E1
		internal static SPProdCustomerSet SetProdCustomerSet(string name, int version, string memberList, bool isDeleted)
		{
			if (isDeleted)
			{
				SPProdCustomerSet.RemoveProdCustomerSet(name);
				return null;
			}
			return SPProdCustomerSet.SetProdCustomerSet(name, version, memberList);
		}

		// Token: 0x06011119 RID: 69913 RVA: 0x0069BEF8 File Offset: 0x0069A0F8
		internal static SPProdCustomerSet GetProdCustomerSetByName(string name, bool ensure)
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed. The local farm cannot be found.");
			}
			SPProdCustomerSet spprodCustomerSet = local.GetChild<SPProdCustomerSet>(name);
			if (spprodCustomerSet == null)
			{
				ULS.SendTraceTag(21760202U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPProdCustomerSet object for {1} does not exist", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					name
				});
				if (ensure)
				{
					spprodCustomerSet = new SPProdCustomerSet(name, local, Guid.NewGuid());
				}
			}
			else
			{
				ULS.SendTraceTag(21760203U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPProdCustomerSet object for {1} exists: version = {2}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					name,
					spprodCustomerSet.version
				});
			}
			return spprodCustomerSet;
		}

		// Token: 0x0601111A RID: 69914 RVA: 0x0069BFE4 File Offset: 0x0069A1E4
		private static SPProdCustomerSet SetProdCustomerSet(string name, int version, string memberList)
		{
			SPProdCustomerSet group = SPProdCustomerSet.GetProdCustomerSetByName(name, true);
			if (version <= group.version)
			{
				ULS.SendTraceTag(21760204U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set ProdCustomerSet {1} to a version ({2}) less than or equal to its current version ({3})", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					name,
					version,
					group.version
				});
				return group;
			}
			group.RunWithConcurrencyRetries(delegate
			{
				group.version = version;
				group.memberList = memberList;
				group.Update();
				SPProdCustomerSetGlobalVersion.IncrementHighestGlobalVersion();
			});
			return group;
		}

		// Token: 0x0601111B RID: 69915 RVA: 0x0069C094 File Offset: 0x0069A294
		private static void RemoveProdCustomerSet(string name)
		{
			SPProdCustomerSet prodCustomerSetByName = SPProdCustomerSet.GetProdCustomerSetByName(name, false);
			if (prodCustomerSetByName != null)
			{
				prodCustomerSetByName.Delete();
				SPProdCustomerSetGlobalVersion.IncrementHighestGlobalVersion();
			}
		}

		// Token: 0x170053C9 RID: 21449
		// (get) Token: 0x0601111C RID: 69916 RVA: 0x0069C0C0 File Offset: 0x0069A2C0
		internal static SPProdCustomerSetCollection ProdCustomerSets
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
				}
				return new SPProdCustomerSetCollection(local);
			}
		}

		// Token: 0x0400AEFA RID: 44794
		[Persisted]
		private int version;

		// Token: 0x0400AEFB RID: 44795
		[Persisted]
		private string memberList;
	}
}
