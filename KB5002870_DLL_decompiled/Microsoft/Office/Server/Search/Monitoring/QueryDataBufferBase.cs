using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class QueryDataBufferBase<TAggregatedBuffer, TVerboseBuffer> : DataBuffer where TAggregatedBuffer : DataBuffer, new() where TVerboseBuffer : DataBuffer, new()
{
	private List<TAggregatedBuffer> aggregatedQueryTimings14 = new List<TAggregatedBuffer>();

	private List<TVerboseBuffer> verboseQueryTimings14 = new List<TVerboseBuffer>();

	private Dictionary<string, TAggregatedBuffer> aggregatedQueryTimings = new Dictionary<string, TAggregatedBuffer>();

	private Dictionary<string, TVerboseBuffer> verboseQueryTimings = new Dictionary<string, TVerboseBuffer>();

	[DataMember(Name = "AggregatedQueryTimings")]
	public List<TAggregatedBuffer> AggregatedQueryTimings14
	{
		get
		{
			return aggregatedQueryTimings14;
		}
		set
		{
			aggregatedQueryTimings14 = value;
		}
	}

	[DataMember(Name = "VerboseQueryTimings")]
	public List<TVerboseBuffer> VerboseQueryTimings14
	{
		get
		{
			return verboseQueryTimings14;
		}
		set
		{
			verboseQueryTimings14 = value;
		}
	}

	[DataMember(Name = "m_AggregatedQueryTimings", Order = 2)]
	public Dictionary<string, TAggregatedBuffer> AggregatedQueryTimings
	{
		get
		{
			return aggregatedQueryTimings;
		}
		set
		{
			aggregatedQueryTimings = value;
		}
	}

	[DataMember(Name = "m_VerboseQueryTimings", Order = 2)]
	public Dictionary<string, TVerboseBuffer> VerboseQueryTimings
	{
		get
		{
			return verboseQueryTimings;
		}
		set
		{
			verboseQueryTimings = value;
		}
	}

	public override bool IsSizeGreaterThanThreshold
	{
		get
		{
			QueryHealthMonitoringSettings aggregatorSettings = TraceDiagnosticsProvider.GetAggregatorSettings(base.ApplicationId, "Overall");
			if (VerboseQueryTimings.Count > aggregatorSettings.BufferFlushThreshold || AggregatedQueryTimings.Count > aggregatorSettings.BufferFlushThreshold)
			{
				return true;
			}
			return false;
		}
	}

	[OnDeserialized]
	private void OnDeserializedMethod(StreamingContext context)
	{
		if (AggregatedQueryTimings == null)
		{
			AggregatedQueryTimings = new Dictionary<string, TAggregatedBuffer>();
		}
		if (VerboseQueryTimings == null)
		{
			VerboseQueryTimings = new Dictionary<string, TVerboseBuffer>();
		}
		if (AggregatedQueryTimings14 != null)
		{
			int num = 0;
			foreach (TAggregatedBuffer item in AggregatedQueryTimings14)
			{
				AggregatedQueryTimings.Add(num.ToString(), item);
				num++;
			}
		}
		if (VerboseQueryTimings14 == null)
		{
			return;
		}
		int num2 = 0;
		foreach (TVerboseBuffer item2 in VerboseQueryTimings14)
		{
			VerboseQueryTimings.Add(num2.ToString(), item2);
			num2++;
		}
	}
}
