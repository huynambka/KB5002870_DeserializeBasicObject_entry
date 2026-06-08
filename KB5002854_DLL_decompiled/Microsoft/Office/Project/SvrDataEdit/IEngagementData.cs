using System;
using System.Collections.Generic;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface IEngagementData
{
	Guid engagementGuid { get; set; }

	string engagementName { get; set; }

	Guid projectGuid { get; set; }

	string projectName { get; set; }

	Guid resourceGuid { get; set; }

	string resourceName { get; set; }

	Guid lastModifiedByResourceGuid { get; set; }

	string lastModifiedByResourceName { get; set; }

	Guid submitterResourceGuid { get; set; }

	string submitterResourceName { get; set; }

	Guid reviewerResourceGuid { get; set; }

	string reviewerResourceName { get; set; }

	DateTime createdDate { get; set; }

	DateTime submittedDate { get; set; }

	DateTime reviewedDate { get; set; }

	DateTime lastModifiedDate { get; set; }

	DateTime draftStartDate { get; set; }

	DateTime draftFinishDate { get; set; }

	double draftMaxUnits { get; set; }

	double draftWork { get; set; }

	DateTime proposedStartDate { get; set; }

	DateTime proposedFinishDate { get; set; }

	double proposedMaxUnits { get; set; }

	double proposedWork { get; set; }

	DateTime committedStartDate { get; set; }

	DateTime committedFinishDate { get; set; }

	double committedMaxUnits { get; set; }

	double committedWork { get; set; }

	ResourceEngagements.Status status { get; set; }

	int draftRevisionCounter { get; set; }

	int proposedRevisionCounter { get; set; }

	int committedRevisionCounter { get; set; }

	List<EngagementSegment> draftSegments { get; set; }

	List<EngagementSegment> proposedSegments { get; set; }

	List<EngagementSegment> committedSegments { get; set; }

	bool committedCustomContour { get; set; }

	bool proposedCustomContour { get; set; }

	bool draftCustomContour { get; set; }

	void Copy(IEngagementData data);
}
