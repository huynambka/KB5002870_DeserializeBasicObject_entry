using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class TextConverterFactory
{
	public static TextConverter GetInstanceForProject(PJContext context, Guid projUid)
	{
		return GetInstance(context, context.PSI.PWAWebService.ProjectReadProjectEntities(projUid, 1, DataStoreEnum.PublishedStore));
	}

	public static TextConverter GetInstanceForEPT(PJContext context, Guid eptUid)
	{
		return GetInstance(context, context.PSI.PWAWebService.WorkflowReadProjectEntitiesForEPT(eptUid));
	}

	protected static TextConverter GetInstance(ITextConvCultureProvider cultureProvider, ProjectDataSet projectDataSet)
	{
		TextConverter textConverter = new TextConverter(cultureProvider);
		ProjectDataSet.ProjectRow projectRow = GetProjectRow(projectDataSet);
		if (projectRow != null)
		{
			ConfigureForProject(textConverter.Configuration, projectRow);
		}
		return textConverter;
	}

	private static void ConfigureForProject(TextConverterConfiguration config, ProjectDataSet.ProjectRow projectRow)
	{
		config.DateDefaultStartSecs = projectRow.PROJ_OPT_DEF_START_TIME.TimeOfDay.TotalSeconds;
	}

	private static ProjectDataSet.ProjectRow GetProjectRow(ProjectDataSet projectDataSet)
	{
		if (!AssertOneProject(projectDataSet))
		{
			return null;
		}
		return (ProjectDataSet.ProjectRow)projectDataSet.Project.Rows[0];
	}

	private static bool AssertOneProject(ProjectDataSet projectDataSet)
	{
		if (projectDataSet != null && projectDataSet.Project != null && projectDataSet.Project.Rows.Count == 1)
		{
			return true;
		}
		ULS.SendTraceTag(1731685490u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Failed to initialize the TextConverter for the project, was unable to locate valid project data.");
		return false;
	}

	protected TextConverterFactory()
	{
	}
}
