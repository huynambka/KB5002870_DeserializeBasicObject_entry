using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TraceSummary
{
	private Guid _Id;

	private Guid _CorrelationId;

	private string _Title;

	private double _InclusiveTime;

	private double _ExclusiveTime;

	private List<TraceInformation> _Traces;

	[DataMember]
	public Guid ID
	{
		get
		{
			return _Id;
		}
		set
		{
			_Id = value;
		}
	}

	[DataMember]
	public Guid CorrelationId
	{
		get
		{
			return _CorrelationId;
		}
		set
		{
			_CorrelationId = value;
		}
	}

	[DataMember]
	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
		}
	}

	[DataMember]
	public double InclusiveTime
	{
		get
		{
			return _InclusiveTime;
		}
		set
		{
			_InclusiveTime = value;
		}
	}

	[DataMember]
	public double ExclusiveTime
	{
		get
		{
			return _ExclusiveTime;
		}
		set
		{
			_ExclusiveTime = value;
		}
	}

	[DataMember]
	public List<TraceInformation> Traces
	{
		get
		{
			return _Traces;
		}
		internal set
		{
			_Traces = value;
		}
	}

	public TraceSummary(Guid id, Guid correlationId, string title, double inclusiveTime, double exclusiveTime)
	{
		_Id = id;
		_CorrelationId = correlationId;
		_Title = title;
		_InclusiveTime = inclusiveTime;
		_ExclusiveTime = exclusiveTime;
		_Traces = new List<TraceInformation>();
	}
}
