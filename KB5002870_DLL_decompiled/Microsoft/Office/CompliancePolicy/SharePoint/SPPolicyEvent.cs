using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.Server.Diagnostics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[Serializable]
public class SPPolicyEvent
{
	public string AssetId { get; set; }

	public Guid EventTypeId { get; set; }

	public Guid PolicyVersion { get; set; }

	public Guid Id { get; set; }

	public string Name { get; set; }

	public string[] EventTags { get; set; }

	public Dictionary<Workload, string> AssetIdContentQuery { get; set; }

	public DateTime EventDateTime { get; set; }

	public DateTime WhenCreatedUTC { get; set; }

	public DateTime WhenChangedUTC { get; set; }

	public Workload Workload { get; set; }

	public int Workload_Client
	{
		get
		{
			return (int)Workload;
		}
		set
		{
			Workload = (Workload)value;
		}
	}

	public string StatusData { get; set; }

	public EventStatus EventStatus { get; set; }

	public string CanonicalId => SPComplianceObjectFactory.CreateObjectId(this);

	public SPPolicyDefinition ToPolicyConfig()
	{
		ULS.SendTraceTag(22930257u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Converting event to policy. EventId {0}, EventName {1}, EventDateTime {2}", Id, Name, EventDateTime);
		SPPolicyDefinition sPPolicyDefinition = SPPolicyStore.CreatePolicyDefinition();
		sPPolicyDefinition.Name = Name;
		sPPolicyDefinition.Identity = Id;
		sPPolicyDefinition.Mode = Mode.Enforce;
		sPPolicyDefinition.Enabled = true;
		sPPolicyDefinition.Scenario = PolicyScenario.Event;
		sPPolicyDefinition.Workload = Workload;
		sPPolicyDefinition.Version = Microsoft.Office.CompliancePolicy.PolicyConfiguration.PolicyVersion.Create(PolicyVersion);
		sPPolicyDefinition.PolicyBlob = JsonConvert.SerializeObject((object)JObject.FromObject((object)new { EventTypeId, EventTags, AssetId, AssetIdContentQuery, EventDateTime }));
		sPPolicyDefinition.WhenCreatedUTC = WhenCreatedUTC;
		sPPolicyDefinition.WhenChangedUTC = WhenChangedUTC;
		sPPolicyDefinition.ResetChangeTracking();
		return sPPolicyDefinition;
	}

	public static SPPolicyEvent FromPolicyConfig(SPPolicyDefinition policy)
	{
		if (policy == null)
		{
			return null;
		}
		ULS.SendTraceTag(22930258u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Converting policy to event. PolicyId {0}, PolicyName {1}, PolicyVersion {2}", policy.Identity, policy.Name, (policy.Version == null) ? Guid.Empty : policy.Version.InternalStorage);
		SPPolicyEvent sPPolicyEvent = null;
		sPPolicyEvent = (string.IsNullOrEmpty(policy.PolicyBlob) ? JsonConvert.DeserializeObject<SPPolicyEvent>(policy.Comment) : JsonConvert.DeserializeObject<SPPolicyEvent>(policy.PolicyBlob));
		sPPolicyEvent.Workload = policy.Workload;
		sPPolicyEvent.WhenChangedUTC = (policy.WhenChangedUTC.HasValue ? policy.WhenChangedUTC.Value : DateTime.UtcNow);
		sPPolicyEvent.WhenCreatedUTC = (policy.WhenCreatedUTC.HasValue ? policy.WhenCreatedUTC.Value : DateTime.UtcNow);
		sPPolicyEvent.Id = policy.Identity;
		sPPolicyEvent.Name = policy.Name;
		sPPolicyEvent.PolicyVersion = policy.Version.InternalStorage;
		return sPPolicyEvent;
	}
}
