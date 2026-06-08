using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AED RID: 2797
	public class SPManifestStore : IManifestStore
	{
		// Token: 0x17002313 RID: 8979
		// (get) Token: 0x0600786C RID: 30828 RVA: 0x0037CCD6 File Offset: 0x0037AED6
		// (set) Token: 0x0600786D RID: 30829 RVA: 0x0037CCDE File Offset: 0x0037AEDE
		internal SPManifestsSettings ManifestsSettings { get; set; }

		// Token: 0x17002314 RID: 8980
		// (get) Token: 0x0600786E RID: 30830 RVA: 0x0037CCE7 File Offset: 0x0037AEE7
		internal string ManifestEndpoint
		{
			get
			{
				return this.ManifestsSettings.ManifestsEndpoint;
			}
		}

		// Token: 0x17002315 RID: 8981
		// (get) Token: 0x0600786F RID: 30831 RVA: 0x0037CCF4 File Offset: 0x0037AEF4
		internal IDictionary<string, SPProjectManifestInfo> Manifests
		{
			get
			{
				return this.ManifestsSettings.Manifests;
			}
		}

		// Token: 0x17002316 RID: 8982
		// (get) Token: 0x06007870 RID: 30832 RVA: 0x0037CD01 File Offset: 0x0037AF01
		// (set) Token: 0x06007871 RID: 30833 RVA: 0x0037CD0E File Offset: 0x0037AF0E
		internal Dictionary<string, ProjectManifestInfo> ConvertedManifests
		{
			get
			{
				return this.ManifestsSettings.ConvertedManifests;
			}
			set
			{
				this.ManifestsSettings.ConvertedManifests = value;
			}
		}

		// Token: 0x17002317 RID: 8983
		// (get) Token: 0x06007872 RID: 30834 RVA: 0x0037CD1C File Offset: 0x0037AF1C
		internal int GridFarmId
		{
			get
			{
				return SPFarm.Local.InitializationSettings.GetValue<int>("GridFarmId");
			}
		}

		// Token: 0x17002318 RID: 8984
		// (get) Token: 0x06007873 RID: 30835 RVA: 0x0037CD32 File Offset: 0x0037AF32
		internal string GridFarmLabel
		{
			get
			{
				return SPFarm.Local.InitializationSettings.GetValue<string>("GridFarmLabel");
			}
		}

		// Token: 0x06007874 RID: 30836 RVA: 0x0037CD48 File Offset: 0x0037AF48
		public SPManifestStore()
		{
			this.ManifestsSettings = SPManifestsSettings.Current;
		}

		// Token: 0x06007875 RID: 30837 RVA: 0x0037CD5C File Offset: 0x0037AF5C
		public virtual IDictionary<string, ProjectManifestInfo> GetProjectManifests()
		{
			if (this.ConvertedManifests == null)
			{
				IDictionary<string, SPProjectManifestInfo> manifests = this.Manifests;
				Dictionary<string, ProjectManifestInfo> dictionary = this.ConvertFromSPManifests(manifests);
				ULS.SendTraceTag(20558159U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: converted [{0}] manifests from SPManifestStore.", new object[] { dictionary.Count });
				this.ConvertedManifests = dictionary;
			}
			ULS.SendTraceTag(34939998U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: found [{0}] manifests from SPManifestStore.", new object[] { this.ConvertedManifests.Count });
			return this.ConvertedManifests;
		}

		// Token: 0x06007876 RID: 30838 RVA: 0x0037CDEC File Offset: 0x0037AFEC
		public virtual bool SaveProjectManifests(IDictionary<string, ProjectManifestInfo> projectManifests)
		{
			ULS.SendTraceTag(20489114U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifests: starting...");
			bool flag = false;
			for (int i = 1; i < 5; i++)
			{
				try
				{
					this.ManifestsSettings.Manifests = this.ConvertToSPManifests(projectManifests);
					this.ManifestsSettings.Update();
					flag = true;
					break;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20489115U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifests: Unexpected exception [{0}].", new object[] { ex });
				}
				int num = (int)Math.Pow(5.0, (double)i) * 1000;
				Thread.Sleep(num);
			}
			ULS.SendTraceTag(20489116U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifests: done [isSaveSuccessful={0}].", new object[] { flag });
			return flag;
		}

		// Token: 0x06007877 RID: 30839 RVA: 0x0037CEC0 File Offset: 0x0037B0C0
		public virtual bool SaveProjectManifestRollouts(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests, out List<ProjectManifestRolloutInput> newProjectRollouts)
		{
			ULS.SendTraceTag(20259410U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: starting...");
			newProjectRollouts = new List<ProjectManifestRolloutInput>();
			if (this.GridFarmId <= 0 || string.IsNullOrEmpty(this.GridFarmLabel))
			{
				ULS.SendTraceTag(20558160U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifestRollouts: GridFarmId or GridFarmLabel is not defined in SPFarmInitializationSettings.");
				return true;
			}
			bool flag = false;
			string text = "No manifests needed to be saved";
			int siteHashValue = SPOManifestSynchronizer.GetSiteHashValue();
			bool allowDogfood = SPManifests.AllowDogfood;
			foreach (KeyValuePair<string, ProjectManifestInfo> keyValuePair in latestProjectManifests)
			{
				string key = keyValuePair.Key;
				ULS.SendTraceTag(23135703U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Processing [Project={0}, AllowDogfood={1}].", new object[] { key, allowDogfood });
				try
				{
					ProjectManifestInfo projectManifestInfo = null;
					if (currentProjectManifests != null && currentProjectManifests.ContainsKey(key))
					{
						projectManifestInfo = currentProjectManifests[key];
					}
					ProjectManifestInfo value = keyValuePair.Value;
					ManifestInfo manifestInfo = null;
					if (projectManifestInfo != null)
					{
						manifestInfo = projectManifestInfo.DetermineManifest("OldManifests", allowDogfood, siteHashValue);
					}
					ManifestInfo manifestInfo2 = value.DetermineManifest("NewManifests", allowDogfood, siteHashValue);
					bool flag2 = false;
					string text2 = string.Empty;
					if (manifestInfo2 == null)
					{
						ULS.SendTraceTag(23135704U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Project [{0}] has no new manifest to be saved.", new object[] { key });
					}
					else if (manifestInfo == null)
					{
						flag2 = true;
						text2 = "NULL oldManifestInfo";
					}
					else
					{
						ULS.SendTraceTag(34939999U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Comparing manifests Old [Id={0}, CreateDate={1}] with New [Id={2}, CreateDate={3}].", new object[] { manifestInfo.ManifestId, manifestInfo.CreateDateString, manifestInfo2.ManifestId, manifestInfo2.CreateDateString });
						if (manifestInfo.ManifestId != manifestInfo2.ManifestId)
						{
							flag2 = true;
							text2 = string.Format(CultureInfo.InvariantCulture, "Old ManifestId={0}, New ManifestId={1}", new object[] { manifestInfo.ManifestId, manifestInfo2.ManifestId });
						}
						else if ((manifestInfo2.CreateDate - manifestInfo.CreateDate).TotalSeconds > 1.0)
						{
							flag2 = true;
							text2 = string.Format(CultureInfo.InvariantCulture, "Old CreateDate={0}, New CreateDate={1}", new object[] { manifestInfo.CreateDateString, manifestInfo2.CreateDateString });
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(23135705U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Project [{0}] hasManifestChangedReason [{1}].", new object[] { key, text2 });
					}
					if (flag2)
					{
						Guid manifestId = manifestInfo2.ManifestId;
						string rowKey = manifestInfo2.RowKey;
						DateTime utcNow = DateTime.UtcNow;
						ULS.SendTraceTag(23135706U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: ProjectManifestRolloutInput [ManifestId={0}, ManifestName={1}, BuildNumber={2}, Project={3}, FarmId={4}, FarmLabel={5}, RolloutDate={6}].", new object[] { manifestId, rowKey, rowKey, key, this.GridFarmId, this.GridFarmLabel, utcNow });
						newProjectRollouts.Add(new ProjectManifestRolloutInput
						{
							ManifestId = manifestId,
							ManifestName = rowKey,
							BuildNumber = rowKey,
							Project = key,
							FarmId = this.GridFarmId,
							FarmLabel = this.GridFarmLabel,
							RolloutDate = utcNow
						});
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23135707U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifestRollouts: Unexpected exception processing Project [{0}]: {1} - {2}.", new object[] { key, ex.Message, ex.StackTrace });
				}
			}
			ULS.SendTraceTag(20259412U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: found [{0}] new rollouts to save to ManifestServer.", new object[] { newProjectRollouts.Count });
			if (newProjectRollouts.Count > 0)
			{
				HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;
				for (int i = 1; i <= 5; i++)
				{
					ULS.SendTraceTag(20259413U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: Calling UpdateManifestsToServer [Attempt={0}].", new object[] { i });
					httpStatusCode = this.UpdateManifestsToServer(newProjectRollouts, false);
					if (httpStatusCode == HttpStatusCode.OK)
					{
						ULS.SendTraceTag(20259414U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: Call to UpdateManifestsToServer succeeded [Attempt={0}].", new object[] { i });
						flag = true;
						break;
					}
					int num = (int)Math.Pow(5.0, (double)i) * 1000;
					Thread.Sleep(num);
				}
				if (httpStatusCode != HttpStatusCode.OK)
				{
					ULS.SendTraceTag(20259415U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifestRollouts: Call to UpdateManifestsToServer returned [{0}].", new object[] { httpStatusCode });
				}
				text = string.Format(CultureInfo.InvariantCulture, "IsSaveSuccessful={0}", new object[] { flag });
			}
			ULS.SendTraceTag(34940000U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: done [{0}].", new object[] { text });
			return flag;
		}

		// Token: 0x06007878 RID: 30840 RVA: 0x0037D420 File Offset: 0x0037B620
		public virtual void AckSaveProjectManifests(List<ProjectManifestRolloutInput> newProjectRollouts)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AckSaveProjectManifests", TaggingUtilities.ReserveTag(20489117U), TaggingUtilities.ReserveTag(20489118U), TaggingUtilities.ReserveTag(20489119U), SPLogType.Diagnostic, null))
			{
				ULS.SendTraceTag(20489120U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "AckSaveProjectManifests: starting...");
				bool flag = false;
				string text = "Ack to Manifest server not needed";
				if (newProjectRollouts.Count > 0)
				{
					HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;
					for (int i = 1; i <= 5; i++)
					{
						ULS.SendTraceTag(20489121U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "AckSaveProjectManifests: Calling UpdateManifestsToServer [Attempt={0}].", new object[] { i });
						httpStatusCode = this.UpdateManifestsToServer(newProjectRollouts, true);
						if (httpStatusCode == HttpStatusCode.OK)
						{
							ULS.SendTraceTag(20489122U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "AckSaveProjectManifests: Call to UpdateManifestsToServer succeeded [Attempt={0}].", new object[] { i });
							flag = true;
							break;
						}
						int num = (int)Math.Pow(5.0, (double)i) * 1000;
						Thread.Sleep(num);
					}
					text = string.Format(CultureInfo.InvariantCulture, "IsAckSuccessful={0}", new object[] { flag });
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("GridFarmId", this.GridFarmId);
					dictionary.Add("GridFarmLabel", this.GridFarmLabel);
					dictionary.Add("HttpStatusCode", httpStatusCode);
					if (httpStatusCode != HttpStatusCode.OK)
					{
						spreliabilityMonitor.UnexpectedFailure("Call to UpdateManifestsToServer failed.", dictionary);
						ULS.SendTraceTag(20489123U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "AckSaveProjectManifests: Call to UpdateManifestsToServer returned [{0}].", new object[] { httpStatusCode });
					}
					else
					{
						spreliabilityMonitor.Success(dictionary);
					}
				}
				ULS.SendTraceTag(34940001U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "AckSaveProjectManifests: done [{0}].", new object[] { text });
			}
		}

		// Token: 0x06007879 RID: 30841 RVA: 0x0037D628 File Offset: 0x0037B828
		public virtual void SetManifestEndpoint(string endpoint)
		{
			this.ManifestsSettings.ManifestsEndpoint = endpoint;
			this.ManifestsSettings.Update();
		}

		// Token: 0x0600787A RID: 30842 RVA: 0x0037D641 File Offset: 0x0037B841
		public virtual string GetManifestEndpoint()
		{
			return this.ManifestEndpoint;
		}

		// Token: 0x0600787B RID: 30843 RVA: 0x0037D649 File Offset: 0x0037B849
		public virtual DateTime GetManifestLastUpdated()
		{
			return this.ManifestsSettings.ManifestsLastUpdate;
		}

		// Token: 0x0600787C RID: 30844 RVA: 0x0037D658 File Offset: 0x0037B858
		internal virtual Dictionary<string, ProjectManifestInfo> ConvertFromSPManifests(IDictionary<string, SPProjectManifestInfo> spManifests)
		{
			Dictionary<string, ProjectManifestInfo> dictionary = new Dictionary<string, ProjectManifestInfo>();
			foreach (KeyValuePair<string, SPProjectManifestInfo> keyValuePair in spManifests)
			{
				ProjectManifestInfo projectManifestInfo = this.ConvertFromSPProjectManifestInfo(keyValuePair.Value);
				dictionary.Add(keyValuePair.Key, projectManifestInfo);
			}
			return dictionary;
		}

		// Token: 0x0600787D RID: 30845 RVA: 0x0037D6BC File Offset: 0x0037B8BC
		internal virtual Dictionary<string, SPProjectManifestInfo> ConvertToSPManifests(IDictionary<string, ProjectManifestInfo> projectManifests)
		{
			Dictionary<string, SPProjectManifestInfo> dictionary = new Dictionary<string, SPProjectManifestInfo>();
			foreach (KeyValuePair<string, ProjectManifestInfo> keyValuePair in projectManifests)
			{
				SPProjectManifestInfo spprojectManifestInfo = this.ConvertToSPProjectManifestInfo(keyValuePair.Value);
				dictionary.Add(keyValuePair.Key, spprojectManifestInfo);
			}
			return dictionary;
		}

		// Token: 0x0600787E RID: 30846 RVA: 0x0037D720 File Offset: 0x0037B920
		internal virtual ProjectManifestInfo ConvertFromSPProjectManifestInfo(SPProjectManifestInfo spProjectManifestInfo)
		{
			ManifestInfo manifestInfo = null;
			ManifestInfo manifestInfo2 = null;
			ManifestInfo manifestInfo3 = null;
			if (spProjectManifestInfo != null)
			{
				SPManifestInfo dogfood = spProjectManifestInfo.Dogfood;
				SPManifestInfo newProductionManifest = spProjectManifestInfo.NewProductionManifest;
				SPManifestInfo oldProductionManifest = spProjectManifestInfo.OldProductionManifest;
				if (dogfood != null)
				{
					manifestInfo = new ManifestInfo
					{
						ManifestId = dogfood.ManifestId,
						Project = dogfood.Project,
						IsLive = dogfood.IsLive,
						IsDogfood = dogfood.IsDogfood,
						EntryState = dogfood.EntryState,
						Data = dogfood.Data,
						DeploymentPercentage = dogfood.DeploymentPercentage,
						CreateDate = dogfood.CreateDate,
						RowKey = dogfood.RowKey,
						Type = dogfood.Type
					};
				}
				if (newProductionManifest != null)
				{
					manifestInfo2 = new ManifestInfo
					{
						ManifestId = newProductionManifest.ManifestId,
						Project = newProductionManifest.Project,
						IsLive = newProductionManifest.IsLive,
						IsDogfood = newProductionManifest.IsDogfood,
						EntryState = newProductionManifest.EntryState,
						Data = newProductionManifest.Data,
						DeploymentPercentage = newProductionManifest.DeploymentPercentage,
						CreateDate = newProductionManifest.CreateDate,
						RowKey = newProductionManifest.RowKey,
						Type = newProductionManifest.Type
					};
				}
				if (oldProductionManifest != null)
				{
					manifestInfo3 = new ManifestInfo
					{
						ManifestId = oldProductionManifest.ManifestId,
						Project = oldProductionManifest.Project,
						IsLive = oldProductionManifest.IsLive,
						IsDogfood = oldProductionManifest.IsDogfood,
						EntryState = oldProductionManifest.EntryState,
						Data = oldProductionManifest.Data,
						DeploymentPercentage = oldProductionManifest.DeploymentPercentage,
						CreateDate = oldProductionManifest.CreateDate,
						RowKey = oldProductionManifest.RowKey,
						Type = oldProductionManifest.Type
					};
				}
			}
			return new ProjectManifestInfo(manifestInfo, manifestInfo3, manifestInfo2);
		}

		// Token: 0x0600787F RID: 30847 RVA: 0x0037D918 File Offset: 0x0037BB18
		internal virtual SPProjectManifestInfo ConvertToSPProjectManifestInfo(ProjectManifestInfo projectManifestInfo)
		{
			SPProjectManifestInfo spprojectManifestInfo = new SPProjectManifestInfo();
			if (projectManifestInfo != null)
			{
				ManifestInfo dogfood = projectManifestInfo.Dogfood;
				ManifestInfo oldProductionManifest = projectManifestInfo.OldProductionManifest;
				ManifestInfo newProductionManifest = projectManifestInfo.NewProductionManifest;
				spprojectManifestInfo.Dogfood = ((dogfood == null) ? null : new SPManifestInfo
				{
					ManifestId = dogfood.ManifestId,
					Project = dogfood.Project,
					IsLive = dogfood.IsLive,
					IsDogfood = dogfood.IsDogfood,
					EntryState = dogfood.EntryState,
					Data = dogfood.Data,
					DeploymentPercentage = dogfood.DeploymentPercentage,
					CreateDate = dogfood.CreateDate,
					RowKey = dogfood.RowKey,
					Type = dogfood.Type
				});
				spprojectManifestInfo.OldProductionManifest = ((oldProductionManifest == null) ? null : new SPManifestInfo
				{
					ManifestId = oldProductionManifest.ManifestId,
					Project = oldProductionManifest.Project,
					IsLive = oldProductionManifest.IsLive,
					IsDogfood = oldProductionManifest.IsDogfood,
					EntryState = oldProductionManifest.EntryState,
					Data = oldProductionManifest.Data,
					DeploymentPercentage = oldProductionManifest.DeploymentPercentage,
					CreateDate = oldProductionManifest.CreateDate,
					RowKey = oldProductionManifest.RowKey,
					Type = oldProductionManifest.Type
				});
				spprojectManifestInfo.NewProductionManifest = ((newProductionManifest == null) ? null : new SPManifestInfo
				{
					ManifestId = newProductionManifest.ManifestId,
					Project = newProductionManifest.Project,
					IsLive = newProductionManifest.IsLive,
					IsDogfood = newProductionManifest.IsDogfood,
					EntryState = newProductionManifest.EntryState,
					Data = newProductionManifest.Data,
					DeploymentPercentage = newProductionManifest.DeploymentPercentage,
					CreateDate = newProductionManifest.CreateDate,
					RowKey = newProductionManifest.RowKey,
					Type = newProductionManifest.Type
				});
			}
			return spprojectManifestInfo;
		}

		// Token: 0x06007880 RID: 30848 RVA: 0x0037DB18 File Offset: 0x0037BD18
		internal virtual HttpStatusCode UpdateManifestsToServer(List<ProjectManifestRolloutInput> newProjectRollouts, bool ackOnly)
		{
			ULS.SendTraceTag(20259417U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "UpdateManifestsToServer: starting for [{0}] new rollouts...", new object[] { newProjectRollouts.Count });
			string text = string.Format(CultureInfo.InvariantCulture, "{0}/method/PostRollouts?ackOnly={1}", new object[]
			{
				this.ManifestEndpoint,
				ackOnly.ToString(CultureInfo.InvariantCulture)
			});
			HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;
			try
			{
				ULS.SendTraceTag(20259418U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "UpdateManifestsToServer: posting manifest changes to {0}.", new object[] { text });
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.Method = "POST";
				using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
				{
					string text2 = new JavaScriptSerializer().Serialize(newProjectRollouts);
					streamWriter.Write(text2);
				}
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				if (httpWebResponse != null)
				{
					httpStatusCode = httpWebResponse.StatusCode;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20259419U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "UpdateManifestsToServer: Unexpected exception [{0}].", new object[] { ex });
			}
			ULS.SendTraceTag(20259420U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "UpdateManifestsToServer: done.");
			return httpStatusCode;
		}
	}
}
