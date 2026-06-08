using System;

namespace Microsoft.PerformancePoint.Scorecards;

public class ReportViewReference
{
	public enum OwnerTypes
	{
		Scorecard,
		Kpi
	}

	private OwnerTypes ownerType;

	private RepositoryLocation ownerLoc = new RepositoryLocation();

	private Guid subOwnerId;

	public OwnerTypes OwnerType
	{
		get
		{
			return ownerType;
		}
		set
		{
			ownerType = value;
		}
	}

	public RepositoryLocation OwnerLocation
	{
		get
		{
			return ownerLoc;
		}
		set
		{
			ownerLoc = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	public Guid SubOwnerId
	{
		get
		{
			return subOwnerId;
		}
		set
		{
			subOwnerId = value;
		}
	}

	public ReportViewReference()
	{
	}

	public ReportViewReference(OwnerTypes ownerType, RepositoryLocation ownerLocation)
	{
		this.ownerType = ownerType;
		OwnerLocation = ownerLocation;
	}

	public ReportViewReference(OwnerTypes ownerType, RepositoryLocation ownerLocation, Guid subOwnerId)
	{
		this.ownerType = ownerType;
		OwnerLocation = ownerLocation;
		this.subOwnerId = subOwnerId;
	}
}
