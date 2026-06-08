using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal interface IProjectCollectionDataProvider : ICollectionDataProvider<PublishedProject>, IQueryable<PublishedProject>, IEnumerable<PublishedProject>, IQueryable, IEnumerable
{
	ProjectDataSet.ProjectRow GetDraftRowById(Guid uid);

	bool RetrieveDataForProjects(Guid[] projectIds);
}
