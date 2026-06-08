using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Schema;

public static class ProjectDataSetExtensions
{
	public static ProjectDataSet ExtractSingleProject(this ProjectDataSet dataSet, Guid projectId)
	{
		ProjectDataSet result = dataSet.Clone() as ProjectDataSet;
		try
		{
			(from r in dataSet.Project.OfType<ProjectDataSet.ProjectRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.ProjectRow row)
			{
				result.Project.ImportRow(row);
			});
			(from r in dataSet.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.ProjectResourceRow row)
			{
				result.ProjectResource.ImportRow(row);
			});
			(from r in dataSet.Task.OfType<ProjectDataSet.TaskRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.TaskRow row)
			{
				result.Task.ImportRow(row);
			});
			(from r in dataSet.Assignment.OfType<ProjectDataSet.AssignmentRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.AssignmentRow row)
			{
				result.Assignment.ImportRow(row);
			});
			(from r in dataSet.Dependency.OfType<ProjectDataSet.DependencyRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.DependencyRow row)
			{
				result.Dependency.ImportRow(row);
			});
			(from r in dataSet.ProjectResourceCustomFields.OfType<ProjectDataSet.ProjectResourceCustomFieldsRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.ProjectResourceCustomFieldsRow row)
			{
				result.ProjectResourceCustomFields.ImportRow(row);
			});
			(from r in dataSet.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.ProjectCustomFieldsRow row)
			{
				result.ProjectCustomFields.ImportRow(row);
			});
			(from r in dataSet.TaskCustomFields.OfType<ProjectDataSet.TaskCustomFieldsRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.TaskCustomFieldsRow row)
			{
				result.TaskCustomFields.ImportRow(row);
			});
			(from r in dataSet.AssignmentCustomFields.OfType<ProjectDataSet.AssignmentCustomFieldsRow>()
				where r.PROJ_UID == projectId
				select r).Apply(delegate(ProjectDataSet.AssignmentCustomFieldsRow row)
			{
				result.AssignmentCustomFields.ImportRow(row);
			});
		}
		catch (ConstraintException ex)
		{
			ULS.SendExceptionTag(21084306u, ULSCat.msoulscat_PS_ProjectOperations, ex);
			throw;
		}
		return result;
	}

	public static ProjectDataSet EnsureCustomFieldDataRelationships(this ProjectDataSet dataset)
	{
		if (!dataset.Task.ChildRelations.Contains(dataset.TaskCustomFields.TableName))
		{
			dataset.Task.ChildRelations.Add(dataset.TaskCustomFields.TableName, new DataColumn[2]
			{
				dataset.Task.TASK_UIDColumn,
				dataset.Task.PROJ_UIDColumn
			}, new DataColumn[2]
			{
				dataset.TaskCustomFields.TASK_UIDColumn,
				dataset.TaskCustomFields.PROJ_UIDColumn
			}, createConstraints: false);
		}
		if (!dataset.ProjectResource.ChildRelations.Contains(dataset.ProjectResourceCustomFields.TableName))
		{
			dataset.ProjectResource.ChildRelations.Add(dataset.ProjectResourceCustomFields.TableName, new DataColumn[2]
			{
				dataset.ProjectResource.RES_UIDColumn,
				dataset.ProjectResource.PROJ_UIDColumn
			}, new DataColumn[2]
			{
				dataset.ProjectResourceCustomFields.RES_UIDColumn,
				dataset.ProjectResourceCustomFields.PROJ_UIDColumn
			}, createConstraints: false);
		}
		if (!dataset.Assignment.ChildRelations.Contains(dataset.AssignmentCustomFields.TableName))
		{
			dataset.Assignment.ChildRelations.Add(dataset.AssignmentCustomFields.TableName, new DataColumn[2]
			{
				dataset.Assignment.ASSN_UIDColumn,
				dataset.Assignment.PROJ_UIDColumn
			}, new DataColumn[2]
			{
				dataset.AssignmentCustomFields.ASSN_UIDColumn,
				dataset.AssignmentCustomFields.PROJ_UIDColumn
			}, createConstraints: false);
		}
		return dataset;
	}

	public static ProjectDataSet RemoveCustomFieldDataRelationships(this ProjectDataSet dataset)
	{
		if (dataset.Task.ChildRelations.Contains(dataset.TaskCustomFields.TableName))
		{
			dataset.Task.ChildRelations.Remove(dataset.TaskCustomFields.TableName);
		}
		if (dataset.ProjectResource.ChildRelations.Contains(dataset.ProjectResourceCustomFields.TableName))
		{
			dataset.ProjectResource.ChildRelations.Remove(dataset.ProjectResourceCustomFields.TableName);
		}
		if (dataset.Assignment.ChildRelations.Contains(dataset.AssignmentCustomFields.TableName))
		{
			dataset.Assignment.ChildRelations.Remove(dataset.AssignmentCustomFields.TableName);
		}
		return dataset;
	}

	public static IEnumerable<ProjectDataSet.TaskCustomFieldsRow> FindTaskCustomFieldRowsByProjAndTaskUids(this ProjectDataSet dataset, Guid taskUid, Guid projUid)
	{
		return FindRelatedRows(dataset.Task.FindByTASK_UIDPROJ_UID(taskUid, projUid), dataset.TaskCustomFields, (ProjectDataSet.TaskCustomFieldsRow fldRow) => fldRow.PROJ_UID == projUid && fldRow.TASK_UID == taskUid);
	}

	public static IEnumerable<ProjectDataSet.AssignmentCustomFieldsRow> FindAssnCustomFieldRowsByProjAndAssnUids(this ProjectDataSet dataset, Guid assnUid, Guid projUid)
	{
		return FindRelatedRows(dataset.Assignment.FindByASSN_UIDPROJ_UID(assnUid, projUid), dataset.AssignmentCustomFields, (ProjectDataSet.AssignmentCustomFieldsRow fldRow) => fldRow.PROJ_UID == projUid && fldRow.ASSN_UID == assnUid);
	}

	public static IEnumerable<ProjectDataSet.ProjectResourceCustomFieldsRow> FindProjResCustomFieldRowsByProjAndResUids(this ProjectDataSet dataset, Guid resUid, Guid projUid)
	{
		return FindRelatedRows(dataset.ProjectResource.FindByRES_UIDPROJ_UID(resUid, projUid), dataset.ProjectResourceCustomFields, (ProjectDataSet.ProjectResourceCustomFieldsRow fldRow) => fldRow.PROJ_UID == projUid && fldRow.RES_UID == resUid);
	}

	private static IEnumerable<T> FindRelatedRows<T>(DataRow row, DataTable childTable, Func<T, bool> isFldRowMatch) where T : DataRow
	{
		if (row == null)
		{
			return new List<T>();
		}
		DataRelation dataRelation = row.Table.ChildRelations[childTable.TableName];
		if (dataRelation == null)
		{
			dataRelation = row.Table.ChildRelations.OfType<DataRelation>().FirstOrDefault((DataRelation rel) => rel.ChildTable == childTable);
		}
		if (dataRelation != null)
		{
			return row.GetChildRows(dataRelation).OfType<T>();
		}
		if (isFldRowMatch != null)
		{
			ULS.SendTraceTag(21307746u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Reverting to data table scans to find rows in {0} because the child DataRelation was not found.", childTable.TableName);
			return from r in childTable.Rows.OfType<T>()
				where r.RowState != DataRowState.Deleted
				where isFldRowMatch(r)
				select r;
		}
		throw new InvalidOperationException("No DataRelation was found and no row matching delegate was provided.");
	}
}
