using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Manifest;

public class SPManifestStore : IManifestStore
{
	internal SPManifestsSettings ManifestsSettings { get; set; }

	internal string ManifestEndpoint => ManifestsSettings.ManifestsEndpoint;

	internal IDictionary<string, SPProjectManifestInfo> Manifests => ManifestsSettings.Manifests;

	internal Dictionary<string, ProjectManifestInfo> ConvertedManifests
	{
		get
		{
			return ManifestsSettings.ConvertedManifests;
		}
		set
		{
			ManifestsSettings.ConvertedManifests = value;
		}
	}

	internal int GridFarmId => SPFarm.Local.InitializationSettings.GetValue<int>("GridFarmId");

	internal string GridFarmLabel => SPFarm.Local.InitializationSettings.GetValue<string>("GridFarmLabel");

	public SPManifestStore()
	{
		ManifestsSettings = SPManifestsSettings.Current;
	}

	public virtual IDictionary<string, ProjectManifestInfo> GetProjectManifests()
	{
		if (ConvertedManifests == null)
		{
			IDictionary<string, SPProjectManifestInfo> manifests = Manifests;
			Dictionary<string, ProjectManifestInfo> dictionary = ConvertFromSPManifests(manifests);
			ULS.SendTraceTag(20558159u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: converted [{0}] manifests from SPManifestStore.", dictionary.Count);
			ConvertedManifests = dictionary;
		}
		ULS.SendTraceTag(34939998u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GetProjectManifests: found [{0}] manifests from SPManifestStore.", ConvertedManifests.Count);
		return ConvertedManifests;
	}

	public virtual bool SaveProjectManifests(IDictionary<string, ProjectManifestInfo> projectManifests)
	{
		ULS.SendTraceTag(20489114u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifests: starting...");
		bool flag = false;
		int millisecondsTimeout;
		for (int i = 1; i < 5; millisecondsTimeout = (int)Math.Pow(5.0, i) * 1000, Thread.Sleep(millisecondsTimeout), i++)
		{
			try
			{
				ManifestsSettings.Manifests = ConvertToSPManifests(projectManifests);
				ManifestsSettings.Update();
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20489115u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifests: Unexpected exception [{0}].", ex);
				continue;
			}
			break;
		}
		ULS.SendTraceTag(20489116u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifests: done [isSaveSuccessful={0}].", flag);
		return flag;
	}

	public virtual bool SaveProjectManifestRollouts(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests, out List<ProjectManifestRolloutInput> newProjectRollouts)
	{
		ULS.SendTraceTag(20259410u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: starting...");
		newProjectRollouts = new List<ProjectManifestRolloutInput>();
		if (GridFarmId <= 0 || string.IsNullOrEmpty(GridFarmLabel))
		{
			ULS.SendTraceTag(20558160u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifestRollouts: GridFarmId or GridFarmLabel is not defined in SPFarmInitializationSettings.");
			return true;
		}
		bool flag = false;
		string text = "No manifests needed to be saved";
		int siteHashValue = SPOManifestSynchronizer.GetSiteHashValue();
		bool allowDogfood = SPManifests.AllowDogfood;
		foreach (KeyValuePair<string, ProjectManifestInfo> latestProjectManifest in latestProjectManifests)
		{
			string key = latestProjectManifest.Key;
			ULS.SendTraceTag(23135703u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Processing [Project={0}, AllowDogfood={1}].", key, allowDogfood);
			try
			{
				ProjectManifestInfo projectManifestInfo = null;
				if (currentProjectManifests != null && currentProjectManifests.ContainsKey(key))
				{
					projectManifestInfo = currentProjectManifests[key];
				}
				ProjectManifestInfo value = latestProjectManifest.Value;
				ManifestInfo manifestInfo = null;
				ManifestInfo manifestInfo2 = null;
				if (projectManifestInfo != null)
				{
					manifestInfo = projectManifestInfo.DetermineManifest("OldManifests", allowDogfood, siteHashValue);
				}
				manifestInfo2 = value.DetermineManifest("NewManifests", allowDogfood, siteHashValue);
				bool flag2 = false;
				string text2 = string.Empty;
				if (manifestInfo2 == null)
				{
					ULS.SendTraceTag(23135704u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Project [{0}] has no new manifest to be saved.", key);
				}
				else if (manifestInfo == null)
				{
					flag2 = true;
					text2 = "NULL oldManifestInfo";
				}
				else
				{
					ULS.SendTraceTag(34939999u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Comparing manifests Old [Id={0}, CreateDate={1}] with New [Id={2}, CreateDate={3}].", manifestInfo.ManifestId, manifestInfo.CreateDateString, manifestInfo2.ManifestId, manifestInfo2.CreateDateString);
					if (manifestInfo.ManifestId != manifestInfo2.ManifestId)
					{
						flag2 = true;
						text2 = string.Format(CultureInfo.InvariantCulture, "Old ManifestId={0}, New ManifestId={1}", new object[2] { manifestInfo.ManifestId, manifestInfo2.ManifestId });
					}
					else if ((manifestInfo2.CreateDate - manifestInfo.CreateDate).TotalSeconds > 1.0)
					{
						flag2 = true;
						text2 = string.Format(CultureInfo.InvariantCulture, "Old CreateDate={0}, New CreateDate={1}", new object[2] { manifestInfo.CreateDateString, manifestInfo2.CreateDateString });
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(23135705u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: Project [{0}] hasManifestChangedReason [{1}].", key, text2);
				}
				if (flag2)
				{
					Guid manifestId = manifestInfo2.ManifestId;
					string rowKey = manifestInfo2.RowKey;
					DateTime utcNow = DateTime.UtcNow;
					ULS.SendTraceTag(23135706u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "SaveProjectManifestRollouts: ProjectManifestRolloutInput [ManifestId={0}, ManifestName={1}, BuildNumber={2}, Project={3}, FarmId={4}, FarmLabel={5}, RolloutDate={6}].", manifestId, rowKey, rowKey, key, GridFarmId, GridFarmLabel, utcNow);
					newProjectRollouts.Add(new ProjectManifestRolloutInput
					{
						ManifestId = manifestId,
						ManifestName = rowKey,
						BuildNumber = rowKey,
						Project = key,
						FarmId = GridFarmId,
						FarmLabel = GridFarmLabel,
						RolloutDate = utcNow
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23135707u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifestRollouts: Unexpected exception processing Project [{0}]: {1} - {2}.", key, ex.Message, ex.StackTrace);
			}
		}
		ULS.SendTraceTag(20259412u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: found [{0}] new rollouts to save to ManifestServer.", newProjectRollouts.Count);
		if (newProjectRollouts.Count > 0)
		{
			HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;
			for (int i = 1; i <= 5; i++)
			{
				ULS.SendTraceTag(20259413u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: Calling UpdateManifestsToServer [Attempt={0}].", i);
				httpStatusCode = UpdateManifestsToServer(newProjectRollouts, ackOnly: false);
				if (httpStatusCode == HttpStatusCode.OK)
				{
					ULS.SendTraceTag(20259414u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: Call to UpdateManifestsToServer succeeded [Attempt={0}].", i);
					flag = true;
					break;
				}
				int millisecondsTimeout = (int)Math.Pow(5.0, i) * 1000;
				Thread.Sleep(millisecondsTimeout);
			}
			if (httpStatusCode != HttpStatusCode.OK)
			{
				ULS.SendTraceTag(20259415u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "SaveProjectManifestRollouts: Call to UpdateManifestsToServer returned [{0}].", httpStatusCode);
			}
			text = string.Format(CultureInfo.InvariantCulture, "IsSaveSuccessful={0}", new object[1] { flag });
		}
		ULS.SendTraceTag(34940000u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "SaveProjectManifestRollouts: done [{0}].", text);
		return flag;
	}

	public virtual void AckSaveProjectManifests(List<ProjectManifestRolloutInput> newProjectRollouts)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AckSaveProjectManifests", TaggingUtilities.ReserveTag(20489117u), TaggingUtilities.ReserveTag(20489118u), TaggingUtilities.ReserveTag(20489119u), SPLogType.Diagnostic);
		ULS.SendTraceTag(20489120u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "AckSaveProjectManifests: starting...");
		bool flag = false;
		string text = "Ack to Manifest server not needed";
		if (newProjectRollouts.Count > 0)
		{
			HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;
			for (int i = 1; i <= 5; i++)
			{
				ULS.SendTraceTag(20489121u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "AckSaveProjectManifests: Calling UpdateManifestsToServer [Attempt={0}].", i);
				httpStatusCode = UpdateManifestsToServer(newProjectRollouts, ackOnly: true);
				if (httpStatusCode == HttpStatusCode.OK)
				{
					ULS.SendTraceTag(20489122u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "AckSaveProjectManifests: Call to UpdateManifestsToServer succeeded [Attempt={0}].", i);
					flag = true;
					break;
				}
				int millisecondsTimeout = (int)Math.Pow(5.0, i) * 1000;
				Thread.Sleep(millisecondsTimeout);
			}
			text = string.Format(CultureInfo.InvariantCulture, "IsAckSuccessful={0}", new object[1] { flag });
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("GridFarmId", GridFarmId);
			dictionary.Add("GridFarmLabel", GridFarmLabel);
			dictionary.Add("HttpStatusCode", httpStatusCode);
			if (httpStatusCode != HttpStatusCode.OK)
			{
				sPReliabilityMonitor.UnexpectedFailure("Call to UpdateManifestsToServer failed.", dictionary);
				ULS.SendTraceTag(20489123u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "AckSaveProjectManifests: Call to UpdateManifestsToServer returned [{0}].", httpStatusCode);
			}
			else
			{
				sPReliabilityMonitor.Success(dictionary);
			}
		}
		ULS.SendTraceTag(34940001u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "AckSaveProjectManifests: done [{0}].", text);
	}

	public virtual void SetManifestEndpoint(string endpoint)
	{
		ManifestsSettings.ManifestsEndpoint = endpoint;
		ManifestsSettings.Update();
	}

	public virtual string GetManifestEndpoint()
	{
		return ManifestEndpoint;
	}

	public virtual DateTime GetManifestLastUpdated()
	{
		return ManifestsSettings.ManifestsLastUpdate;
	}

	internal virtual Dictionary<string, ProjectManifestInfo> ConvertFromSPManifests(IDictionary<string, SPProjectManifestInfo> spManifests)
	{
		Dictionary<string, ProjectManifestInfo> dictionary = new Dictionary<string, ProjectManifestInfo>();
		foreach (KeyValuePair<string, SPProjectManifestInfo> spManifest in spManifests)
		{
			ProjectManifestInfo value = ConvertFromSPProjectManifestInfo(spManifest.Value);
			dictionary.Add(spManifest.Key, value);
		}
		return dictionary;
	}

	internal virtual Dictionary<string, SPProjectManifestInfo> ConvertToSPManifests(IDictionary<string, ProjectManifestInfo> projectManifests)
	{
		Dictionary<string, SPProjectManifestInfo> dictionary = new Dictionary<string, SPProjectManifestInfo>();
		foreach (KeyValuePair<string, ProjectManifestInfo> projectManifest in projectManifests)
		{
			SPProjectManifestInfo value = ConvertToSPProjectManifestInfo(projectManifest.Value);
			dictionary.Add(projectManifest.Key, value);
		}
		return dictionary;
	}

	internal virtual ProjectManifestInfo ConvertFromSPProjectManifestInfo(SPProjectManifestInfo spProjectManifestInfo)
	{
		SPManifestInfo sPManifestInfo = null;
		SPManifestInfo sPManifestInfo2 = null;
		SPManifestInfo sPManifestInfo3 = null;
		ManifestInfo dogfood = null;
		ManifestInfo newProductionManifest = null;
		ManifestInfo oldProductionManifest = null;
		if (spProjectManifestInfo != null)
		{
			sPManifestInfo = spProjectManifestInfo.Dogfood;
			sPManifestInfo2 = spProjectManifestInfo.NewProductionManifest;
			sPManifestInfo3 = spProjectManifestInfo.OldProductionManifest;
			if (sPManifestInfo != null)
			{
				ManifestInfo manifestInfo = new ManifestInfo();
				manifestInfo.ManifestId = sPManifestInfo.ManifestId;
				manifestInfo.Project = sPManifestInfo.Project;
				manifestInfo.IsLive = sPManifestInfo.IsLive;
				manifestInfo.IsDogfood = sPManifestInfo.IsDogfood;
				manifestInfo.EntryState = sPManifestInfo.EntryState;
				manifestInfo.Data = sPManifestInfo.Data;
				manifestInfo.DeploymentPercentage = sPManifestInfo.DeploymentPercentage;
				manifestInfo.CreateDate = sPManifestInfo.CreateDate;
				manifestInfo.RowKey = sPManifestInfo.RowKey;
				manifestInfo.Type = sPManifestInfo.Type;
				dogfood = manifestInfo;
			}
			if (sPManifestInfo2 != null)
			{
				ManifestInfo manifestInfo2 = new ManifestInfo();
				manifestInfo2.ManifestId = sPManifestInfo2.ManifestId;
				manifestInfo2.Project = sPManifestInfo2.Project;
				manifestInfo2.IsLive = sPManifestInfo2.IsLive;
				manifestInfo2.IsDogfood = sPManifestInfo2.IsDogfood;
				manifestInfo2.EntryState = sPManifestInfo2.EntryState;
				manifestInfo2.Data = sPManifestInfo2.Data;
				manifestInfo2.DeploymentPercentage = sPManifestInfo2.DeploymentPercentage;
				manifestInfo2.CreateDate = sPManifestInfo2.CreateDate;
				manifestInfo2.RowKey = sPManifestInfo2.RowKey;
				manifestInfo2.Type = sPManifestInfo2.Type;
				newProductionManifest = manifestInfo2;
			}
			if (sPManifestInfo3 != null)
			{
				ManifestInfo manifestInfo3 = new ManifestInfo();
				manifestInfo3.ManifestId = sPManifestInfo3.ManifestId;
				manifestInfo3.Project = sPManifestInfo3.Project;
				manifestInfo3.IsLive = sPManifestInfo3.IsLive;
				manifestInfo3.IsDogfood = sPManifestInfo3.IsDogfood;
				manifestInfo3.EntryState = sPManifestInfo3.EntryState;
				manifestInfo3.Data = sPManifestInfo3.Data;
				manifestInfo3.DeploymentPercentage = sPManifestInfo3.DeploymentPercentage;
				manifestInfo3.CreateDate = sPManifestInfo3.CreateDate;
				manifestInfo3.RowKey = sPManifestInfo3.RowKey;
				manifestInfo3.Type = sPManifestInfo3.Type;
				oldProductionManifest = manifestInfo3;
			}
		}
		return new ProjectManifestInfo(dogfood, oldProductionManifest, newProductionManifest);
	}

	internal virtual SPProjectManifestInfo ConvertToSPProjectManifestInfo(ProjectManifestInfo projectManifestInfo)
	{
		SPProjectManifestInfo sPProjectManifestInfo = new SPProjectManifestInfo();
		if (projectManifestInfo != null)
		{
			ManifestInfo dogfood = projectManifestInfo.Dogfood;
			ManifestInfo oldProductionManifest = projectManifestInfo.OldProductionManifest;
			ManifestInfo newProductionManifest = projectManifestInfo.NewProductionManifest;
			sPProjectManifestInfo.Dogfood = ((dogfood == null) ? null : new SPManifestInfo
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
			sPProjectManifestInfo.OldProductionManifest = ((oldProductionManifest == null) ? null : new SPManifestInfo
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
			sPProjectManifestInfo.NewProductionManifest = ((newProductionManifest == null) ? null : new SPManifestInfo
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
		return sPProjectManifestInfo;
	}

	internal virtual HttpStatusCode UpdateManifestsToServer(List<ProjectManifestRolloutInput> newProjectRollouts, bool ackOnly)
	{
		ULS.SendTraceTag(20259417u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "UpdateManifestsToServer: starting for [{0}] new rollouts...", newProjectRollouts.Count);
		string text = string.Format(CultureInfo.InvariantCulture, "{0}/method/PostRollouts?ackOnly={1}", new object[2]
		{
			ManifestEndpoint,
			ackOnly.ToString(CultureInfo.InvariantCulture)
		});
		HttpStatusCode result = HttpStatusCode.BadRequest;
		try
		{
			ULS.SendTraceTag(20259418u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "UpdateManifestsToServer: posting manifest changes to {0}.", text);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Method = "POST";
			using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
			{
				string value = new JavaScriptSerializer().Serialize(newProjectRollouts);
				streamWriter.Write(value);
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			if (httpWebResponse != null)
			{
				result = httpWebResponse.StatusCode;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20259419u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "UpdateManifestsToServer: Unexpected exception [{0}].", ex);
		}
		ULS.SendTraceTag(20259420u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Monitorable, "UpdateManifestsToServer: done.");
		return result;
	}
}
