using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AE8 RID: 2792
	[DataContract]
	public class ManifestInfo
	{
		// Token: 0x170022FB RID: 8955
		// (get) Token: 0x06007822 RID: 30754 RVA: 0x0037C284 File Offset: 0x0037A484
		// (set) Token: 0x06007823 RID: 30755 RVA: 0x0037C28C File Offset: 0x0037A48C
		[DataMember]
		public virtual Guid ManifestId { get; set; }

		// Token: 0x170022FC RID: 8956
		// (get) Token: 0x06007824 RID: 30756 RVA: 0x0037C295 File Offset: 0x0037A495
		// (set) Token: 0x06007825 RID: 30757 RVA: 0x0037C29D File Offset: 0x0037A49D
		[DataMember]
		public virtual string Project { get; set; }

		// Token: 0x170022FD RID: 8957
		// (get) Token: 0x06007826 RID: 30758 RVA: 0x0037C2A6 File Offset: 0x0037A4A6
		// (set) Token: 0x06007827 RID: 30759 RVA: 0x0037C2AE File Offset: 0x0037A4AE
		[DataMember]
		public virtual bool IsLive { get; set; }

		// Token: 0x170022FE RID: 8958
		// (get) Token: 0x06007828 RID: 30760 RVA: 0x0037C2B7 File Offset: 0x0037A4B7
		// (set) Token: 0x06007829 RID: 30761 RVA: 0x0037C2BF File Offset: 0x0037A4BF
		[DataMember]
		public virtual bool IsDogfood { get; set; }

		// Token: 0x170022FF RID: 8959
		// (get) Token: 0x0600782A RID: 30762 RVA: 0x0037C2C8 File Offset: 0x0037A4C8
		// (set) Token: 0x0600782B RID: 30763 RVA: 0x0037C2D0 File Offset: 0x0037A4D0
		[DataMember]
		public virtual int EntryState { get; set; }

		// Token: 0x17002300 RID: 8960
		// (get) Token: 0x0600782C RID: 30764 RVA: 0x0037C2D9 File Offset: 0x0037A4D9
		// (set) Token: 0x0600782D RID: 30765 RVA: 0x0037C2E1 File Offset: 0x0037A4E1
		[DataMember]
		public virtual string Data { get; set; }

		// Token: 0x17002301 RID: 8961
		// (get) Token: 0x0600782E RID: 30766 RVA: 0x0037C2EA File Offset: 0x0037A4EA
		// (set) Token: 0x0600782F RID: 30767 RVA: 0x0037C2F2 File Offset: 0x0037A4F2
		[DataMember]
		public virtual int DeploymentPercentage { get; set; }

		// Token: 0x17002302 RID: 8962
		// (get) Token: 0x06007830 RID: 30768 RVA: 0x0037C2FB File Offset: 0x0037A4FB
		// (set) Token: 0x06007831 RID: 30769 RVA: 0x0037C30E File Offset: 0x0037A50E
		[DataMember(Name = "CreateDate")]
		public string CreateDateString
		{
			get
			{
				return this.m_CreateDate.ToString();
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					this.m_CreateDate = DateTime.Parse(value, CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x17002303 RID: 8963
		// (get) Token: 0x06007832 RID: 30770 RVA: 0x0037C329 File Offset: 0x0037A529
		// (set) Token: 0x06007833 RID: 30771 RVA: 0x0037C331 File Offset: 0x0037A531
		public DateTime CreateDate
		{
			get
			{
				return this.m_CreateDate;
			}
			set
			{
				this.m_CreateDate = value;
			}
		}

		// Token: 0x17002304 RID: 8964
		// (get) Token: 0x06007834 RID: 30772 RVA: 0x0037C33A File Offset: 0x0037A53A
		// (set) Token: 0x06007835 RID: 30773 RVA: 0x0037C342 File Offset: 0x0037A542
		[DataMember]
		public string RowKey { get; set; }

		// Token: 0x17002305 RID: 8965
		// (get) Token: 0x06007836 RID: 30774 RVA: 0x0037C34B File Offset: 0x0037A54B
		// (set) Token: 0x06007837 RID: 30775 RVA: 0x0037C353 File Offset: 0x0037A553
		[DataMember]
		internal ManifestType Type { get; set; }

		// Token: 0x06007838 RID: 30776 RVA: 0x0037C35C File Offset: 0x0037A55C
		public ManifestInfo()
		{
		}

		// Token: 0x06007839 RID: 30777 RVA: 0x0037C364 File Offset: 0x0037A564
		public ManifestInfo(Guid manifestId, string project, bool isLive, bool isDogfood, int entryState, string data, int deploymentPercentage, DateTime createDate, string rowKey)
		{
			this.ManifestId = manifestId;
			this.Project = project;
			this.IsLive = isLive;
			this.IsDogfood = isDogfood;
			this.EntryState = entryState;
			this.Data = data;
			this.DeploymentPercentage = deploymentPercentage;
			this.CreateDate = createDate;
			this.RowKey = rowKey;
		}

		// Token: 0x0600783A RID: 30778 RVA: 0x0037C3BC File Offset: 0x0037A5BC
		public static bool AreNullOrSameCreateDate(ManifestInfo currentManifest, ManifestInfo newManifest)
		{
			string text = string.Empty;
			bool flag;
			if (currentManifest == null && newManifest == null)
			{
				flag = true;
				text = "Current and new manifests do not exist";
			}
			else if (currentManifest == null)
			{
				flag = false;
				text = "Current manifest is null";
			}
			else if (newManifest == null)
			{
				flag = false;
				text = "New manifest is null";
			}
			else
			{
				flag = Math.Abs((newManifest.CreateDate - currentManifest.CreateDate).TotalSeconds) < 1.0;
				if (!flag)
				{
					text = string.Format(CultureInfo.InvariantCulture, "Different Current [ManifestId={0}, CreateDate={1}], New [ManifestId={2}, CreateDate={3}] manifests", new object[] { currentManifest.ManifestId, currentManifest.CreateDateString, newManifest.ManifestId, newManifest.CreateDateString });
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(20754754U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "AreNullOrSameCreateDate: reason=[{0}].", new object[] { text });
			}
			return flag;
		}

		// Token: 0x0600783B RID: 30779 RVA: 0x0037C4A2 File Offset: 0x0037A6A2
		public virtual bool IsLiveManifest()
		{
			return this.Project != null && (this.EntryState != 1 && !string.IsNullOrEmpty(this.Project)) && ((this.IsLive && this.DeploymentPercentage > 0) || this.IsDogfood);
		}

		// Token: 0x0600783C RID: 30780 RVA: 0x0037C4DF File Offset: 0x0037A6DF
		public virtual bool IsOlderThan(ManifestInfo manifest)
		{
			return this.CreateDate < manifest.CreateDate;
		}

		// Token: 0x0600783D RID: 30781 RVA: 0x0037C4F2 File Offset: 0x0037A6F2
		public static string NormalizeProjectName(string projectName)
		{
			return projectName.ToUpperInvariant();
		}

		// Token: 0x0400446F RID: 17519
		private DateTime m_CreateDate;
	}
}
