using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x020006D4 RID: 1748
	[Guid("446E8769-69EB-473C-A269-10D1EF13BA0A")]
	internal sealed class SPAppScaleProfilePersistedObject : SPPersistedObject
	{
		// Token: 0x06004470 RID: 17520 RVA: 0x0021BC9A File Offset: 0x00219E9A
		public SPAppScaleProfilePersistedObject()
		{
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x0021BCA2 File Offset: 0x00219EA2
		public SPAppScaleProfilePersistedObject(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x06004472 RID: 17522 RVA: 0x0021BCAD File Offset: 0x00219EAD
		// (set) Token: 0x06004473 RID: 17523 RVA: 0x0021BCB5 File Offset: 0x00219EB5
		internal int RemoteWebHostInstanceCount
		{
			get
			{
				return this.remoteWebSiteInstanceCount;
			}
			set
			{
				this.remoteWebSiteInstanceCount = value;
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06004474 RID: 17524 RVA: 0x0021BCBE File Offset: 0x00219EBE
		// (set) Token: 0x06004475 RID: 17525 RVA: 0x0021BCC6 File Offset: 0x00219EC6
		internal string MaxDatabaseSize
		{
			get
			{
				return this.maxDatabaseSize;
			}
			set
			{
				this.maxDatabaseSize = value;
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06004476 RID: 17526 RVA: 0x0021BCCF File Offset: 0x00219ECF
		// (set) Token: 0x06004477 RID: 17527 RVA: 0x0021BCD7 File Offset: 0x00219ED7
		internal bool IsEnabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				this.isEnabled = value;
			}
		}

		// Token: 0x06004478 RID: 17528 RVA: 0x0021BCE0 File Offset: 0x00219EE0
		internal static SPAppScaleProfile GetScaleProfile()
		{
			SPAppScaleProfilePersistedObject orCreate = SPAppScaleProfilePersistedObject.GetOrCreate();
			ULS.SendTraceTag(1979585U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppScaleProfilePersistedObject: GetScaleProfile: Current scale profile is RemoteWebSiteInstanceCount='{0}', MaxDatabaseSize='{1}', IsEnabled='{2}'.", new object[] { orCreate.RemoteWebHostInstanceCount, orCreate.MaxDatabaseSize, orCreate.IsEnabled });
			return new SPAppScaleProfile(orCreate.RemoteWebHostInstanceCount, orCreate.MaxDatabaseSize);
		}

		// Token: 0x06004479 RID: 17529 RVA: 0x0021BD48 File Offset: 0x00219F48
		internal static SPAppScaleProfilePersistedObject GetOrCreate()
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPAppScaleProfilePersistedObject spappScaleProfilePersistedObject = localOrThrow.GetObject(SPAppScaleProfilePersistedObjectConstants.Id) as SPAppScaleProfilePersistedObject;
			if (spappScaleProfilePersistedObject == null)
			{
				spappScaleProfilePersistedObject = new SPAppScaleProfilePersistedObject(SPAppScaleProfilePersistedObjectConstants.Name, localOrThrow, SPAppScaleProfilePersistedObjectConstants.Id);
				spappScaleProfilePersistedObject.RemoteWebHostInstanceCount = SPAppScaleProfilePersistedObject.defaultRemoteWebHostInstanceCount;
				spappScaleProfilePersistedObject.MaxDatabaseSize = SPAppScaleProfilePersistedObject.defaultMaxDatabaseSize;
				spappScaleProfilePersistedObject.IsEnabled = SPAppScaleProfilePersistedObject.defaultIsEnabled;
				spappScaleProfilePersistedObject.Update();
			}
			return spappScaleProfilePersistedObject;
		}

		// Token: 0x0600447A RID: 17530 RVA: 0x0021BDB0 File Offset: 0x00219FB0
		internal static SPAppScaleProfilePersistedObject Get()
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			return localOrThrow.GetObject(SPAppScaleProfilePersistedObjectConstants.Id) as SPAppScaleProfilePersistedObject;
		}

		// Token: 0x04002B75 RID: 11125
		[Persisted]
		private int remoteWebSiteInstanceCount;

		// Token: 0x04002B76 RID: 11126
		[Persisted]
		private string maxDatabaseSize;

		// Token: 0x04002B77 RID: 11127
		[Persisted]
		private bool isEnabled;

		// Token: 0x04002B78 RID: 11128
		private static int defaultRemoteWebHostInstanceCount = 1;

		// Token: 0x04002B79 RID: 11129
		private static string defaultMaxDatabaseSize = "1 GB";

		// Token: 0x04002B7A RID: 11130
		private static bool defaultIsEnabled = true;
	}
}
