using System;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class LocalCustomFieldDataSetExtensions
{
	internal static LocalCustomFieldDataSet ExtractSingleProject(this LocalCustomFieldDataSet multipleProjects, Guid projectUid)
	{
		LocalCustomFieldDataSet singleProject = (LocalCustomFieldDataSet)multipleProjects.Clone();
		(from r in multipleProjects.CustomFields.OfType<LocalCustomFieldDataSet.CustomFieldsRow>()
			where r.PROJ_UID == projectUid
			select r).Apply(delegate(LocalCustomFieldDataSet.CustomFieldsRow r)
		{
			singleProject.CustomFields.ImportRow(r);
		});
		return singleProject;
	}
}
