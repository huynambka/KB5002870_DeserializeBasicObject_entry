using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AEF RID: 2799
	public class WebServiceManifestStore : IManifestStore
	{
		// Token: 0x1700231A RID: 8986
		// (get) Token: 0x06007892 RID: 30866 RVA: 0x0037E376 File Offset: 0x0037C576
		public string ManifestEndpoint
		{
			get
			{
				return this.manifestEndpoint;
			}
		}

		// Token: 0x06007893 RID: 30867 RVA: 0x0037E37E File Offset: 0x0037C57E
		public WebServiceManifestStore(string manifestEndpoint)
		{
			this.manifestEndpoint = manifestEndpoint;
		}

		// Token: 0x06007894 RID: 30868 RVA: 0x0037E390 File Offset: 0x0037C590
		public virtual IDictionary<string, ProjectManifestInfo> GetProjectManifests()
		{
			IDictionary<string, ProjectManifestInfo> dictionary = new Dictionary<string, ProjectManifestInfo>();
			ULS.SendTraceTag(34940003U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: Retrieving WebServiceManifests from [{0}].", new object[] { this.ManifestEndpoint });
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.ManifestEndpoint);
			httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
			if (httpWebRequest != null)
			{
				using (WebResponse response = httpWebRequest.GetResponse())
				{
					using (Stream responseStream = response.GetResponseStream())
					{
						ManifestInfo[] array = this.DeserializeManifestList(responseStream, this.ManifestEndpoint);
						dictionary = this.GenerateManifestsListPerProject(array);
					}
				}
			}
			ULS.SendTraceTag(20558161U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: found [{0}] manifests from WebServiceManifestStore.", new object[] { dictionary.Count });
			return dictionary;
		}

		// Token: 0x06007895 RID: 30869 RVA: 0x0037E474 File Offset: 0x0037C674
		public virtual bool SaveProjectManifests(IDictionary<string, ProjectManifestInfo> projectManifestInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007896 RID: 30870 RVA: 0x0037E47B File Offset: 0x0037C67B
		public virtual bool SaveProjectManifestRollouts(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests, out List<ProjectManifestRolloutInput> newProjectRollouts)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007897 RID: 30871 RVA: 0x0037E482 File Offset: 0x0037C682
		public virtual void AckSaveProjectManifests(List<ProjectManifestRolloutInput> newProjectRollouts)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007898 RID: 30872 RVA: 0x0037E48C File Offset: 0x0037C68C
		internal virtual ManifestInfo[] DeserializeManifestList(Stream stream, string fileLocation)
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ManifestInfo[]), new List<Type>
			{
				typeof(ManifestInfo[]),
				typeof(ManifestInfo),
				typeof(DateTime),
				typeof(bool),
				typeof(int),
				typeof(string),
				typeof(Guid)
			});
			return (ManifestInfo[])dataContractJsonSerializer.ReadObject(stream);
		}

		// Token: 0x06007899 RID: 30873 RVA: 0x0037E530 File Offset: 0x0037C730
		internal virtual Dictionary<string, ProjectManifestInfo> GenerateManifestsListPerProject(ManifestInfo[] manifests)
		{
			Dictionary<string, ProjectManifestInfo> dictionary = new Dictionary<string, ProjectManifestInfo>();
			if (manifests != null)
			{
				foreach (ManifestInfo manifestInfo in manifests)
				{
					if (manifestInfo.IsLiveManifest())
					{
						string text = ManifestInfo.NormalizeProjectName(manifestInfo.Project);
						ProjectManifestInfo projectManifestInfo;
						if (!dictionary.ContainsKey(text))
						{
							projectManifestInfo = new ProjectManifestInfo();
						}
						else
						{
							projectManifestInfo = dictionary[text];
						}
						if (manifestInfo.IsDogfood)
						{
							if (this.IsCurrentManifestNullOrOlderThanLatest(projectManifestInfo.Dogfood, manifestInfo))
							{
								projectManifestInfo.Dogfood = manifestInfo;
							}
						}
						else if (this.IsCurrentManifestNullOrOlderThanLatest(projectManifestInfo.NewProductionManifest, manifestInfo))
						{
							projectManifestInfo.OldProductionManifest = projectManifestInfo.NewProductionManifest;
							projectManifestInfo.NewProductionManifest = manifestInfo;
						}
						else if (this.IsCurrentManifestNullOrOlderThanLatest(projectManifestInfo.OldProductionManifest, manifestInfo))
						{
							projectManifestInfo.OldProductionManifest = manifestInfo;
						}
						dictionary[text] = projectManifestInfo;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600789A RID: 30874 RVA: 0x0037E5FE File Offset: 0x0037C7FE
		internal virtual bool IsCurrentManifestNullOrOlderThanLatest(ManifestInfo currentManifest, ManifestInfo latestManifest)
		{
			return currentManifest == null || currentManifest.IsOlderThan(latestManifest);
		}

		// Token: 0x0400448C RID: 17548
		private readonly string manifestEndpoint;
	}
}
