using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Manifest;

public class WebServiceManifestStore : IManifestStore
{
	private readonly string manifestEndpoint;

	public string ManifestEndpoint => manifestEndpoint;

	public WebServiceManifestStore(string manifestEndpoint)
	{
		this.manifestEndpoint = manifestEndpoint;
	}

	public virtual IDictionary<string, ProjectManifestInfo> GetProjectManifests()
	{
		IDictionary<string, ProjectManifestInfo> dictionary = new Dictionary<string, ProjectManifestInfo>();
		ULS.SendTraceTag(34940003u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: Retrieving WebServiceManifests from [{0}].", ManifestEndpoint);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(ManifestEndpoint);
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		if (httpWebRequest != null)
		{
			using WebResponse webResponse = httpWebRequest.GetResponse();
			using Stream stream = webResponse.GetResponseStream();
			ManifestInfo[] manifests = DeserializeManifestList(stream, ManifestEndpoint);
			dictionary = GenerateManifestsListPerProject(manifests);
		}
		ULS.SendTraceTag(20558161u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: found [{0}] manifests from WebServiceManifestStore.", dictionary.Count);
		return dictionary;
	}

	public virtual bool SaveProjectManifests(IDictionary<string, ProjectManifestInfo> projectManifestInfo)
	{
		throw new NotImplementedException();
	}

	public virtual bool SaveProjectManifestRollouts(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests, out List<ProjectManifestRolloutInput> newProjectRollouts)
	{
		throw new NotImplementedException();
	}

	public virtual void AckSaveProjectManifests(List<ProjectManifestRolloutInput> newProjectRollouts)
	{
		throw new NotImplementedException();
	}

	internal virtual ManifestInfo[] DeserializeManifestList(Stream stream, string fileLocation)
	{
		ManifestInfo[] array = null;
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

	internal virtual Dictionary<string, ProjectManifestInfo> GenerateManifestsListPerProject(ManifestInfo[] manifests)
	{
		Dictionary<string, ProjectManifestInfo> dictionary = new Dictionary<string, ProjectManifestInfo>();
		if (manifests != null)
		{
			foreach (ManifestInfo manifestInfo in manifests)
			{
				if (!manifestInfo.IsLiveManifest())
				{
					continue;
				}
				string key = ManifestInfo.NormalizeProjectName(manifestInfo.Project);
				ProjectManifestInfo projectManifestInfo = (dictionary.ContainsKey(key) ? dictionary[key] : new ProjectManifestInfo());
				if (manifestInfo.IsDogfood)
				{
					if (IsCurrentManifestNullOrOlderThanLatest(projectManifestInfo.Dogfood, manifestInfo))
					{
						projectManifestInfo.Dogfood = manifestInfo;
					}
				}
				else if (IsCurrentManifestNullOrOlderThanLatest(projectManifestInfo.NewProductionManifest, manifestInfo))
				{
					projectManifestInfo.OldProductionManifest = projectManifestInfo.NewProductionManifest;
					projectManifestInfo.NewProductionManifest = manifestInfo;
				}
				else if (IsCurrentManifestNullOrOlderThanLatest(projectManifestInfo.OldProductionManifest, manifestInfo))
				{
					projectManifestInfo.OldProductionManifest = manifestInfo;
				}
				dictionary[key] = projectManifestInfo;
			}
		}
		return dictionary;
	}

	internal virtual bool IsCurrentManifestNullOrOlderThanLatest(ManifestInfo currentManifest, ManifestInfo latestManifest)
	{
		return currentManifest?.IsOlderThan(latestManifest) ?? true;
	}
}
