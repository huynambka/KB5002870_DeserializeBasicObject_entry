using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AEA RID: 2794
	[DataContract]
	public class ProjectManifestInfo
	{
		// Token: 0x17002306 RID: 8966
		// (get) Token: 0x06007846 RID: 30790 RVA: 0x0037C77D File Offset: 0x0037A97D
		// (set) Token: 0x06007847 RID: 30791 RVA: 0x0037C785 File Offset: 0x0037A985
		[DataMember]
		public ManifestInfo Dogfood
		{
			get
			{
				return this.dogfood;
			}
			set
			{
				this.dogfood = value;
				this.DogfoodManifestDeserialized = null;
			}
		}

		// Token: 0x17002307 RID: 8967
		// (get) Token: 0x06007848 RID: 30792 RVA: 0x0037C795 File Offset: 0x0037A995
		// (set) Token: 0x06007849 RID: 30793 RVA: 0x0037C79D File Offset: 0x0037A99D
		[DataMember]
		public ManifestInfo NewProductionManifest
		{
			get
			{
				return this.newProductionManifest;
			}
			set
			{
				this.newProductionManifest = value;
				this.NewProductionManifestDeserialized = null;
			}
		}

		// Token: 0x17002308 RID: 8968
		// (get) Token: 0x0600784A RID: 30794 RVA: 0x0037C7AD File Offset: 0x0037A9AD
		// (set) Token: 0x0600784B RID: 30795 RVA: 0x0037C7B5 File Offset: 0x0037A9B5
		[DataMember]
		public ManifestInfo OldProductionManifest
		{
			get
			{
				return this.oldProductionManifest;
			}
			set
			{
				this.oldProductionManifest = value;
				this.OldProductionManifestDeserialized = null;
			}
		}

		// Token: 0x17002309 RID: 8969
		// (get) Token: 0x0600784C RID: 30796 RVA: 0x0037C7C5 File Offset: 0x0037A9C5
		// (set) Token: 0x0600784D RID: 30797 RVA: 0x0037C7CD File Offset: 0x0037A9CD
		private object DogfoodManifestDeserialized { get; set; }

		// Token: 0x1700230A RID: 8970
		// (get) Token: 0x0600784E RID: 30798 RVA: 0x0037C7D6 File Offset: 0x0037A9D6
		// (set) Token: 0x0600784F RID: 30799 RVA: 0x0037C7DE File Offset: 0x0037A9DE
		private object NewProductionManifestDeserialized { get; set; }

		// Token: 0x1700230B RID: 8971
		// (get) Token: 0x06007850 RID: 30800 RVA: 0x0037C7E7 File Offset: 0x0037A9E7
		// (set) Token: 0x06007851 RID: 30801 RVA: 0x0037C7EF File Offset: 0x0037A9EF
		private object OldProductionManifestDeserialized { get; set; }

		// Token: 0x06007852 RID: 30802 RVA: 0x0037C7F8 File Offset: 0x0037A9F8
		public ProjectManifestInfo()
		{
		}

		// Token: 0x06007853 RID: 30803 RVA: 0x0037C800 File Offset: 0x0037AA00
		public ProjectManifestInfo(ManifestInfo dogfood, ManifestInfo oldProductionManifest, ManifestInfo newProductionManifest)
		{
			this.Dogfood = dogfood;
			this.NewProductionManifest = newProductionManifest;
			this.OldProductionManifest = oldProductionManifest;
		}

		// Token: 0x06007854 RID: 30804 RVA: 0x0037C820 File Offset: 0x0037AA20
		public virtual bool HasChangedFrom(ProjectManifestInfo oldProjectManifestInfo)
		{
			ManifestInfo manifestInfo = null;
			ManifestInfo manifestInfo2 = null;
			ManifestInfo manifestInfo3 = null;
			if (oldProjectManifestInfo != null)
			{
				manifestInfo = oldProjectManifestInfo.Dogfood;
				manifestInfo2 = oldProjectManifestInfo.OldProductionManifest;
				manifestInfo3 = oldProjectManifestInfo.NewProductionManifest;
			}
			return this.ManifestsHaveChanged(manifestInfo, manifestInfo2, manifestInfo3);
		}

		// Token: 0x06007855 RID: 30805 RVA: 0x0037C854 File Offset: 0x0037AA54
		public virtual ManifestInfo DetermineManifest(bool allowDogfood, int hashValue)
		{
			ProjectManifestInfo.ManifestSource manifestSource;
			return this.DetermineManifest(allowDogfood, hashValue, out manifestSource);
		}

		// Token: 0x06007856 RID: 30806 RVA: 0x0037C86C File Offset: 0x0037AA6C
		public virtual ManifestInfo DetermineManifest(string manifestType, bool allowDogfood, int hashValue)
		{
			ProjectManifestInfo.ManifestSource manifestSource;
			return this.DetermineManifest(manifestType, allowDogfood, hashValue, out manifestSource);
		}

		// Token: 0x06007857 RID: 30807 RVA: 0x0037C884 File Offset: 0x0037AA84
		internal T DetermineManifestAndGetDeserializedObject<T>(bool allowDogfood, int hashValue, out ManifestInfo manifestInfo) where T : class
		{
			T t = default(T);
			ProjectManifestInfo.ManifestSource manifestSource;
			manifestInfo = this.DetermineManifest(allowDogfood, hashValue, out manifestSource);
			if (manifestInfo != null)
			{
				switch (manifestSource)
				{
				case ProjectManifestInfo.ManifestSource.Dogfood:
					if (this.DogfoodManifestDeserialized == null)
					{
						this.DogfoodManifestDeserialized = this.DeserializeManifestInfo<T>(manifestInfo);
					}
					t = this.DogfoodManifestDeserialized as T;
					break;
				case ProjectManifestInfo.ManifestSource.NewProduction:
					if (this.NewProductionManifestDeserialized == null)
					{
						this.NewProductionManifestDeserialized = this.DeserializeManifestInfo<T>(manifestInfo);
					}
					t = this.NewProductionManifestDeserialized as T;
					break;
				case ProjectManifestInfo.ManifestSource.OldProduction:
					if (this.OldProductionManifestDeserialized == null)
					{
						this.OldProductionManifestDeserialized = this.DeserializeManifestInfo<T>(manifestInfo);
					}
					t = this.OldProductionManifestDeserialized as T;
					break;
				}
			}
			return t;
		}

		// Token: 0x06007858 RID: 30808 RVA: 0x0037C950 File Offset: 0x0037AB50
		private ManifestInfo DetermineManifest(bool allowDogfood, int hashValue, out ProjectManifestInfo.ManifestSource source)
		{
			string text = string.Empty;
			ManifestInfo manifestInfo;
			if (allowDogfood)
			{
				if (this.Dogfood != null)
				{
					source = ProjectManifestInfo.ManifestSource.Dogfood;
					manifestInfo = this.Dogfood;
					text = "AllowDogfood: Dogfood is not null";
				}
				else if (this.NewProductionManifest != null)
				{
					source = ProjectManifestInfo.ManifestSource.NewProduction;
					manifestInfo = this.NewProductionManifest;
					text = "AllowDogfood: New manifest is not null";
				}
				else
				{
					source = ProjectManifestInfo.ManifestSource.OldProduction;
					manifestInfo = this.OldProductionManifest;
					text = "AllowDogfood: New manifest is null";
				}
			}
			else if (this.NewProductionManifest != null && this.OldProductionManifest != null)
			{
				if (this.InNewProductionFlight(hashValue))
				{
					source = ProjectManifestInfo.ManifestSource.NewProduction;
					manifestInfo = this.NewProductionManifest;
					text = "Old and new: Farm is in new flight";
				}
				else
				{
					source = ProjectManifestInfo.ManifestSource.OldProduction;
					manifestInfo = this.OldProductionManifest;
					text = "Old and new: Farm is NOT in new flight";
				}
			}
			else if (this.NewProductionManifest != null)
			{
				source = ProjectManifestInfo.ManifestSource.NewProduction;
				manifestInfo = this.NewProductionManifest;
				text = "New manifest is NOT null";
			}
			else
			{
				source = ProjectManifestInfo.ManifestSource.OldProduction;
				manifestInfo = this.OldProductionManifest;
				text = "New manifest is null";
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(25428501U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "DetermineManifest: {0}.", new object[] { text });
			}
			return manifestInfo;
		}

		// Token: 0x06007859 RID: 30809 RVA: 0x0037CA44 File Offset: 0x0037AC44
		private ManifestInfo DetermineManifest(string manifestType, bool allowDogfood, int hashValue, out ProjectManifestInfo.ManifestSource source)
		{
			string text = string.Empty;
			ManifestInfo manifestInfo;
			if (allowDogfood)
			{
				if (this.Dogfood != null)
				{
					source = ProjectManifestInfo.ManifestSource.Dogfood;
					manifestInfo = this.Dogfood;
					text = "AllowDogfood: Dogfood is not null";
				}
				else if (this.NewProductionManifest != null)
				{
					source = ProjectManifestInfo.ManifestSource.NewProduction;
					manifestInfo = this.NewProductionManifest;
					text = "AllowDogfood: New manifest is not null";
				}
				else
				{
					source = ProjectManifestInfo.ManifestSource.OldProduction;
					manifestInfo = this.OldProductionManifest;
					text = "AllowDogfood: New manifest is null";
				}
			}
			else if (this.NewProductionManifest != null && this.OldProductionManifest != null)
			{
				if (this.InNewProductionFlight(hashValue))
				{
					source = ProjectManifestInfo.ManifestSource.NewProduction;
					manifestInfo = this.NewProductionManifest;
					text = "Old and new: Farm is in new flight";
				}
				else
				{
					source = ProjectManifestInfo.ManifestSource.OldProduction;
					manifestInfo = this.OldProductionManifest;
					text = "Old and new: Farm is NOT in new flight";
				}
			}
			else if (this.NewProductionManifest != null)
			{
				source = ProjectManifestInfo.ManifestSource.NewProduction;
				manifestInfo = this.NewProductionManifest;
				text = "New manifest is NOT null";
			}
			else
			{
				source = ProjectManifestInfo.ManifestSource.OldProduction;
				manifestInfo = this.OldProductionManifest;
				text = "New manifest is null";
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(34939997U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "DetermineManifest: {0} - {1}.", new object[] { manifestType, text });
			}
			return manifestInfo;
		}

		// Token: 0x0600785A RID: 30810 RVA: 0x0037CB44 File Offset: 0x0037AD44
		private T DeserializeManifestInfo<T>(ManifestInfo manifestInfo) where T : class
		{
			T t;
			try
			{
				t = JsonConvert.DeserializeObject<T>(manifestInfo.Data);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21292003U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "Exception occured while deserializing manifest. Exception : {0}", new object[] { ex });
				t = default(T);
			}
			return t;
		}

		// Token: 0x0600785B RID: 30811 RVA: 0x0037CBA0 File Offset: 0x0037ADA0
		public virtual bool ManifestsHaveChanged(ManifestInfo dogfoodManifest, ManifestInfo prodOldManifests, ManifestInfo prodNewManifests)
		{
			bool flag = false;
			string text = string.Empty;
			if (!ManifestInfo.AreNullOrSameCreateDate(dogfoodManifest, this.Dogfood))
			{
				flag = true;
				text = "Dogfood manifests are both NOT NULL, or have different CreateDate";
			}
			else if (!ManifestInfo.AreNullOrSameCreateDate(prodOldManifests, this.OldProductionManifest))
			{
				flag = true;
				text = "ProdOld manifests are both NOT NULL, or have different CreateDate";
			}
			else if (!ManifestInfo.AreNullOrSameCreateDate(prodNewManifests, this.NewProductionManifest))
			{
				flag = true;
				text = "ProdNew manifests are both NOT NULL, or have different CreateDate";
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(20754756U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ManifestsHaveChanged: reason=[{0}].", new object[] { text });
			}
			return flag;
		}

		// Token: 0x0600785C RID: 30812 RVA: 0x0037CC26 File Offset: 0x0037AE26
		public virtual bool InNewProductionFlight(int value)
		{
			return this.NewProductionManifest.DeploymentPercentage >= 100 || (this.NewProductionManifest.DeploymentPercentage > 0 && value < this.NewProductionManifest.DeploymentPercentage);
		}

		// Token: 0x04004479 RID: 17529
		private ManifestInfo dogfood;

		// Token: 0x0400447A RID: 17530
		private ManifestInfo newProductionManifest;

		// Token: 0x0400447B RID: 17531
		private ManifestInfo oldProductionManifest;

		// Token: 0x02000AEB RID: 2795
		private enum ManifestSource
		{
			// Token: 0x04004480 RID: 17536
			Dogfood,
			// Token: 0x04004481 RID: 17537
			NewProduction,
			// Token: 0x04004482 RID: 17538
			OldProduction
		}
	}
}
