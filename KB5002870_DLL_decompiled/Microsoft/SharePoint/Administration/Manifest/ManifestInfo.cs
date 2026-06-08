using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Manifest;

[DataContract]
public class ManifestInfo
{
	private DateTime m_CreateDate;

	[DataMember]
	public virtual Guid ManifestId { get; set; }

	[DataMember]
	public virtual string Project { get; set; }

	[DataMember]
	public virtual bool IsLive { get; set; }

	[DataMember]
	public virtual bool IsDogfood { get; set; }

	[DataMember]
	public virtual int EntryState { get; set; }

	[DataMember]
	public virtual string Data { get; set; }

	[DataMember]
	public virtual int DeploymentPercentage { get; set; }

	[DataMember(Name = "CreateDate")]
	public string CreateDateString
	{
		get
		{
			return m_CreateDate.ToString();
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_CreateDate = DateTime.Parse(value, CultureInfo.InvariantCulture);
			}
		}
	}

	public DateTime CreateDate
	{
		get
		{
			return m_CreateDate;
		}
		set
		{
			m_CreateDate = value;
		}
	}

	[DataMember]
	public string RowKey { get; set; }

	[DataMember]
	internal ManifestType Type { get; set; }

	public ManifestInfo()
	{
	}

	public ManifestInfo(Guid manifestId, string project, bool isLive, bool isDogfood, int entryState, string data, int deploymentPercentage, DateTime createDate, string rowKey)
	{
		ManifestId = manifestId;
		Project = project;
		IsLive = isLive;
		IsDogfood = isDogfood;
		EntryState = entryState;
		Data = data;
		DeploymentPercentage = deploymentPercentage;
		CreateDate = createDate;
		RowKey = rowKey;
	}

	public static bool AreNullOrSameCreateDate(ManifestInfo currentManifest, ManifestInfo newManifest)
	{
		bool flag = false;
		string text = string.Empty;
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
				text = string.Format(CultureInfo.InvariantCulture, "Different Current [ManifestId={0}, CreateDate={1}], New [ManifestId={2}, CreateDate={3}] manifests", currentManifest.ManifestId, currentManifest.CreateDateString, newManifest.ManifestId, newManifest.CreateDateString);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(20754754u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "AreNullOrSameCreateDate: reason=[{0}].", text);
		}
		return flag;
	}

	public virtual bool IsLiveManifest()
	{
		if (Project != null)
		{
			if (EntryState != 1 && !string.IsNullOrEmpty(Project))
			{
				if (!IsLive || DeploymentPercentage <= 0)
				{
					return IsDogfood;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public virtual bool IsOlderThan(ManifestInfo manifest)
	{
		return CreateDate < manifest.CreateDate;
	}

	public static string NormalizeProjectName(string projectName)
	{
		return projectName.ToUpperInvariant();
	}
}
