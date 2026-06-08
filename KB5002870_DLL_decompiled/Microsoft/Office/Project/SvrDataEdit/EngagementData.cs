using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class EngagementData : IEngagementData
{
	public Guid engagementGuid { get; set; }

	public string engagementName { get; set; }

	public Guid projectGuid { get; set; }

	public string projectName { get; set; }

	public Guid resourceGuid { get; set; }

	public string resourceName { get; set; }

	public Guid lastModifiedByResourceGuid { get; set; }

	public string lastModifiedByResourceName { get; set; }

	public Guid submitterResourceGuid { get; set; }

	public string submitterResourceName { get; set; }

	public Guid reviewerResourceGuid { get; set; }

	public string reviewerResourceName { get; set; }

	public DateTime createdDate { get; set; }

	public DateTime submittedDate { get; set; }

	public DateTime reviewedDate { get; set; }

	public DateTime lastModifiedDate { get; set; }

	public DateTime draftStartDate { get; set; }

	public DateTime draftFinishDate { get; set; }

	public double draftMaxUnits { get; set; }

	public double draftWork { get; set; }

	public DateTime proposedStartDate { get; set; }

	public DateTime proposedFinishDate { get; set; }

	public double proposedMaxUnits { get; set; }

	public double proposedWork { get; set; }

	public DateTime committedStartDate { get; set; }

	public DateTime committedFinishDate { get; set; }

	public double committedMaxUnits { get; set; }

	public double committedWork { get; set; }

	public ResourceEngagements.Status status { get; set; }

	public int draftRevisionCounter { get; set; }

	public int proposedRevisionCounter { get; set; }

	public int committedRevisionCounter { get; set; }

	public List<EngagementSegment> draftSegments { get; set; }

	public List<EngagementSegment> proposedSegments { get; set; }

	public List<EngagementSegment> committedSegments { get; set; }

	public bool committedCustomContour { get; set; }

	public bool proposedCustomContour { get; set; }

	public bool draftCustomContour { get; set; }

	public void Copy(IEngagementData data)
	{
		data.engagementGuid = engagementGuid;
		data.engagementName = engagementName;
		data.projectGuid = projectGuid;
		data.projectName = projectName;
		data.resourceGuid = resourceGuid;
		data.resourceName = resourceName;
		data.lastModifiedByResourceGuid = lastModifiedByResourceGuid;
		data.lastModifiedByResourceName = lastModifiedByResourceName;
		data.submitterResourceGuid = submitterResourceGuid;
		data.submitterResourceName = submitterResourceName;
		data.reviewerResourceGuid = reviewerResourceGuid;
		data.reviewerResourceName = reviewerResourceName;
		data.createdDate = createdDate;
		data.submittedDate = submittedDate;
		data.reviewedDate = reviewedDate;
		data.lastModifiedDate = lastModifiedDate;
		data.draftStartDate = draftStartDate;
		data.draftFinishDate = draftFinishDate;
		data.draftMaxUnits = draftMaxUnits;
		data.draftWork = draftWork;
		data.proposedStartDate = proposedStartDate;
		data.proposedFinishDate = proposedFinishDate;
		data.proposedMaxUnits = proposedMaxUnits;
		data.proposedWork = proposedWork;
		data.committedStartDate = committedStartDate;
		data.committedFinishDate = committedFinishDate;
		data.committedMaxUnits = committedMaxUnits;
		data.committedWork = committedWork;
		data.status = status;
		data.draftRevisionCounter = draftRevisionCounter;
		data.proposedRevisionCounter = proposedRevisionCounter;
		data.committedRevisionCounter = committedRevisionCounter;
		data.draftSegments = draftSegments;
		data.proposedSegments = proposedSegments;
		data.committedSegments = committedSegments;
		data.committedCustomContour = committedCustomContour;
		data.proposedCustomContour = proposedCustomContour;
		data.draftCustomContour = draftCustomContour;
	}

	public EngagementData()
	{
		draftSegments = new List<EngagementSegment>();
		proposedSegments = new List<EngagementSegment>();
		committedSegments = new List<EngagementSegment>();
	}
}
