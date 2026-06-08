using System;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class LocalLookupTableDataSetExtensions
{
	internal static LocalLookupTableDataSet ExtractSingleProject(this LocalLookupTableDataSet multipleProjects, Guid projectUid)
	{
		LocalLookupTableDataSet singleProject = (LocalLookupTableDataSet)multipleProjects.Clone();
		(from r in multipleProjects.LookupTables.OfType<LocalLookupTableDataSet.LookupTablesRow>()
			where r.PROJ_UID == projectUid
			select r).Apply(delegate(LocalLookupTableDataSet.LookupTablesRow r)
		{
			singleProject.LookupTables.ImportRow(r);
		});
		(from r in multipleProjects.LookupTableMasks.OfType<LocalLookupTableDataSet.LookupTableMasksRow>()
			where r.PROJ_UID == projectUid
			select r).Apply(delegate(LocalLookupTableDataSet.LookupTableMasksRow r)
		{
			singleProject.LookupTableMasks.ImportRow(r);
		});
		(from r in multipleProjects.LookupTableTrees.OfType<LocalLookupTableDataSet.LookupTableTreesRow>()
			where r.PROJ_UID == projectUid
			select r).Apply(delegate(LocalLookupTableDataSet.LookupTableTreesRow r)
		{
			singleProject.LookupTableTrees.ImportRow(r);
		});
		return singleProject;
	}
}
