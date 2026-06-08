using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public sealed class PublishedProjectQueryProvider : QueryProvider
{
	private static Microsoft.Office.Project.Server.Library.Project.ProjectType[] _validProjectTypes_Obsolete = new Microsoft.Office.Project.Server.Library.Project.ProjectType[3]
	{
		Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue,
		Microsoft.Office.Project.Server.Library.Project.ProjectType.InsertedProject,
		Microsoft.Office.Project.Server.Library.Project.ProjectType.MasterProject
	};

	private static Microsoft.Office.Project.Server.Library.Project.ProjectType[] _validProjectTypes = new Microsoft.Office.Project.Server.Library.Project.ProjectType[4]
	{
		Microsoft.Office.Project.Server.Library.Project.ProjectType.MinRequestValue,
		Microsoft.Office.Project.Server.Library.Project.ProjectType.InsertedProject,
		Microsoft.Office.Project.Server.Library.Project.ProjectType.MasterProject,
		Microsoft.Office.Project.Server.Library.Project.ProjectType.Template
	};

	public override object Execute(Expression expression)
	{
		Dictionary<DataStoreEnum, ProjectDataSet> dataSetsForExpression = GetDataSetsForExpression(expression);
		ProjectDataSet.ProjectDataTable project = dataSetsForExpression[DataStoreEnum.WorkingStore].Project;
		ProjectDataSet.ProjectDataTable project2 = dataSetsForExpression[DataStoreEnum.PublishedStore].Project;
		Dictionary<Guid, ProjectDataSet.ProjectRow> draftRows = project.Rows.OfType<ProjectDataSet.ProjectRow>().ToDictionary((ProjectDataSet.ProjectRow row) => row.PROJ_UID, (ProjectDataSet.ProjectRow row) => row);
		IEnumerable<PublishedProject> enumerable = project2.Rows.OfType<ProjectDataSet.ProjectRow>().Select(delegate(ProjectDataSet.ProjectRow pubRow)
		{
			ProjectDataSet.ProjectRow draftRow = null;
			draftRows.TryGetValue(pubRow.PROJ_UID, out draftRow);
			ULS.ShipAssertTag(19170130u, ULSCat.msoulscat_PS_ProjectOperations, draftRow != null, "Found a published project which does not have a draft counterpart", pubRow.PROJ_UID);
			return new PublishedProject
			{
				ClientId = pubRow.PROJ_UID,
				StatusRow = pubRow,
				IsUnpublished = false,
				LazyDraftRow = new Lazy<ProjectDataSet.ProjectRow>(() => draftRow)
			};
		});
		if (!KillSwitch.ReadTemplatesFromDraftInCSOMKillSwitch_IsActivated && !KillSwitch.draftProjectsInCSOMKillSwitch_IsActivated)
		{
			IDictionary<Guid, ProjectDataSet.ProjectRow> publishedDict = project2.Rows.OfType<ProjectDataSet.ProjectRow>().ToDictionary((ProjectDataSet.ProjectRow row) => row.PROJ_UID, (ProjectDataSet.ProjectRow row) => row);
			IDictionary<Guid, ProjectDataSet.ProjectRow> dictionary = project.Rows.OfType<ProjectDataSet.ProjectRow>().ToDictionary((ProjectDataSet.ProjectRow row) => row.PROJ_UID, (ProjectDataSet.ProjectRow row) => row);
			IEnumerable<PublishedProject> second = from draftRow in dictionary.Values.AsEnumerable()
				where !publishedDict.ContainsKey(draftRow.PROJ_UID)
				select new PublishedProject
				{
					ClientId = draftRow.PROJ_UID,
					StatusRow = draftRow,
					IsUnpublished = true,
					LazyDraftRow = new Lazy<ProjectDataSet.ProjectRow>(() => draftRow)
				};
			return enumerable.Concat(second);
		}
		return enumerable;
	}

	private static Filter CreateFilter(Expression expression)
	{
		Filter filter = ((KillSwitch.ReadTemplatesFromDraftInCSOMKillSwitch_IsActivated || KillSwitch.draftProjectsInCSOMKillSwitch_IsActivated) ? FilterTemplateForProjectSummaryFields.GetFilter(_validProjectTypes_Obsolete, Project.DataSetColumnMap.Keys.ToList()) : FilterTemplateForProjectSummaryFields.GetFilter(_validProjectTypes, Project.DataSetColumnMap.Keys.ToList()));
		ProjectDataSet projectDataSet = new ProjectDataSet();
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "ENTERPRISE_PROJECT_TYPE_UID", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "PHASE_UID", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "STAGE_UID", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "PROJ_CHECKOUTBY", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "WSTS_SERVER_UID", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "WPROJ_STS_SUBWEB_NAME", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "ProjectOwnerID", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(projectDataSet.Project.TableName, "CAL_UID", Filter.SortOrderTypeEnum.None));
		return new QueryTranslator(filter).Translate(expression);
	}

	internal Dictionary<DataStoreEnum, ProjectDataSet> GetDataSetsForExpression(Expression expression)
	{
		return GetDataSetsForProjectUidsAndExpression(null, expression);
	}

	internal Dictionary<DataStoreEnum, ProjectDataSet> GetDataSetsForProjectUidsAndExpression(Guid[] projectUids, Expression expression)
	{
		try
		{
			Filter filter = CreateFilter(expression);
			ProjectDataSet publishedProjects = null;
			ProjectDataSet draftProjects = null;
			if (!KillSwitch.ReadTemplatesFromDraftInCSOMKillSwitch_IsActivated && !KillSwitch.draftProjectsInCSOMKillSwitch_IsActivated)
			{
				DataSetProvider.ProjectReadProjectSummariesWithFilter(PJClientCallableContext.PJContext.PSI, out draftProjects, out publishedProjects, projectUids, _validProjectTypes, filter.GetXml());
			}
			else
			{
				DataSetProvider.ProjectReadProjectSummariesWithFilter(PJClientCallableContext.PJContext.PSI, out draftProjects, out publishedProjects, projectUids, _validProjectTypes_Obsolete, filter.GetXml());
			}
			Dictionary<DataStoreEnum, ProjectDataSet> dictionary = new Dictionary<DataStoreEnum, ProjectDataSet>();
			dictionary.Add(DataStoreEnum.WorkingStore, draftProjects);
			dictionary.Add(DataStoreEnum.PublishedStore, publishedProjects);
			ProjectWorkflowInstanceCollection.EnsureInstanceContainingProjects(() => from row in publishedProjects.Project.Rows.OfType<ProjectDataSet.ProjectRow>()
				select row.PROJ_UID);
			return dictionary;
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(19170131u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex.Message);
			throw;
		}
	}
}
