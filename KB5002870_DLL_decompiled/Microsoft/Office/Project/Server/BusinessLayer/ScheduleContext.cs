using System;
using System.Collections;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ScheduleContext
{
	private class ContextData
	{
		public RelationshipType Relationship;

		public ArrayList ProjectIDs;

		public ArrayList CrossProjectIDs;

		public ContextData(RelationshipType relationship)
		{
			Relationship = relationship;
			ProjectIDs = new ArrayList();
			CrossProjectIDs = new ArrayList();
		}

		public void Add(Guid projectID)
		{
			if (!ProjectIDs.Contains(projectID))
			{
				ProjectIDs.Add(projectID);
			}
		}

		private void AddCrossProject(Guid projectID)
		{
			if (!CrossProjectIDs.Contains(projectID))
			{
				CrossProjectIDs.Add(projectID);
			}
		}

		public void Add(Guid projectID, RelationshipType relationship)
		{
			if (relationship == RelationshipType.CrossProject)
			{
				AddCrossProject(projectID);
			}
			else if (CrossProjectIDs.Contains(projectID))
			{
				ProjectIDs.Clear();
			}
			else if (relationship == Relationship)
			{
				Add(projectID);
			}
			else if (relationship == RelationshipType.Direct)
			{
				ProjectIDs.Clear();
				Relationship = RelationshipType.Direct;
				Add(projectID);
			}
			else if (Relationship != RelationshipType.Direct && relationship == RelationshipType.Shared)
			{
				ProjectIDs.Clear();
				Relationship = RelationshipType.Shared;
				Add(projectID);
			}
		}
	}

	private Hashtable _relatedTo;

	private Hashtable _relatedToValid;

	public ScheduleContext()
	{
		_relatedTo = new Hashtable();
		_relatedToValid = new Hashtable();
	}

	public void Add(Guid projectID, Guid relatedToID, RelationshipType relationship)
	{
		if (!_relatedTo.ContainsKey(relatedToID))
		{
			ContextData value = new ContextData(relationship);
			_relatedTo[relatedToID] = value;
		}
		((ContextData)_relatedTo[relatedToID]).Add(projectID, relationship);
	}

	public void FilterForProjects(Hashtable validProjects)
	{
		foreach (Guid key in _relatedTo.Keys)
		{
			if (validProjects.ContainsKey(key))
			{
				_relatedToValid[key] = string.Empty;
			}
		}
	}

	public Hashtable GetRelatedProjects()
	{
		Hashtable hashtable = new Hashtable();
		foreach (Guid key in _relatedToValid.Keys)
		{
			hashtable[key] = string.Empty;
		}
		return hashtable;
	}

	public void FillDataset(IPlatformContext context, ProjectContextDataSet contextDataset, Hashtable names)
	{
		FillDataset(context, contextDataset, names, validateProject: false);
	}

	public void FillDataset(IPlatformContext context, ProjectContextDataSet contextDataset, Hashtable names, bool validateProject)
	{
		Security security = new Security(context);
		ProjectContextDataSet.RelationshipsDataTable relationships = contextDataset.Relationships;
		Project project = new Project(context);
		if (context.Error.HasErrors)
		{
			return;
		}
		if (contextDataset != null)
		{
			foreach (Guid key in _relatedToValid.Keys)
			{
				if (validateProject && !project.CheckProjectExistsInWorkingStore(key))
				{
					continue;
				}
				ContextData contextData = (ContextData)_relatedTo[key];
				if (contextData == null)
				{
					continue;
				}
				foreach (Guid projectID in contextData.ProjectIDs)
				{
					ProjectContextDataSet.RelationshipsRow relationshipsRow = relationships.NewRelationshipsRow();
					relationshipsRow.PROJ_UID = projectID;
					relationshipsRow.RelatedTo_UID = key;
					relationshipsRow.RelatedTo_NAME = (string)names[key];
					relationshipsRow.Relationship = (byte)contextData.Relationship;
					relationshipsRow.HasBuildTeamPermission = security.CheckUserProjectPermission(key, PSSecurityCategoryPermission.BuildTeamOnProject);
					relationships.AddRelationshipsRow(relationshipsRow);
				}
				foreach (Guid crossProjectID in contextData.CrossProjectIDs)
				{
					ProjectContextDataSet.RelationshipsRow relationshipsRow = relationships.NewRelationshipsRow();
					relationshipsRow.PROJ_UID = crossProjectID;
					relationshipsRow.RelatedTo_UID = key;
					relationshipsRow.RelatedTo_NAME = (string)names[key];
					relationshipsRow.Relationship = 4;
					relationshipsRow.HasBuildTeamPermission = security.CheckUserProjectPermission(key, PSSecurityCategoryPermission.BuildTeamOnProject);
					relationships.AddRelationshipsRow(relationshipsRow);
				}
			}
		}
		context.Error.ClearAllErrors();
	}
}
