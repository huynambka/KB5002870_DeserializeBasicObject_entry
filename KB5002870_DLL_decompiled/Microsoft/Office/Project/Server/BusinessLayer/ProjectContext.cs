using System;
using System.Collections;
using System.Data;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectContext
{
	private ProjectMain _project;

	private IAdjacencyManager _adjacencyManager;

	public ProjectContext(ProjectMain project)
	{
		_project = project;
		_adjacencyManager = new AdjacencyManager();
	}

	private void AddResultsToContext(DataTable table, string from, string to, RelationshipType relationship)
	{
		for (int i = 0; i < table.Rows.Count; i++)
		{
			AddLink((Guid)table.Rows[i][from], (Guid)table.Rows[i][to], relationship);
		}
	}

	public ScheduleContext DetermineContext(Guid[] projectIDs, Guid[] resourceIDs)
	{
		ArrayList arrayList = new ArrayList();
		Hashtable hashtable = new Hashtable();
		Guid[] array = (Guid[])projectIDs.Clone();
		do
		{
			DataSet dataSet = _project.Context.Dal.Working.Project.NavigateProjectResources(array.ToSet(), resourceIDs.ToSet());
			if (dataSet != null)
			{
				for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
				{
					if (!hashtable.ContainsKey(dataSet.Tables[0].Rows[i]["PROJ_UID"]))
					{
						arrayList.Add(dataSet.Tables[0].Rows[i]["PROJ_UID"]);
						hashtable[dataSet.Tables[0].Rows[i]["PROJ_UID"]] = string.Empty;
					}
				}
			}
			AddResultsToContext(dataSet.Tables[1], "PROJ_UID", "RES_UID", RelationshipType.Direct);
			array = (Guid[])arrayList.ToArray(typeof(Guid));
			arrayList.Clear();
			DataSet dataSet2 = _project.Context.Dal.Working.Project.NavigateProjectLinks(array.ToSet());
			if (dataSet2 != null)
			{
				for (int j = 0; j < dataSet2.Tables[0].Rows.Count; j++)
				{
					if (!hashtable.ContainsKey(dataSet2.Tables[0].Rows[j]["PROJ_UID"]))
					{
						arrayList.Add(dataSet2.Tables[0].Rows[j]["PROJ_UID"]);
					}
				}
			}
			AddResultsToContext(dataSet2.Tables[1], "PROJ_UID", "RELATED_PROJ_UID", RelationshipType.CrossProject);
			array = (Guid[])arrayList.ToArray(typeof(Guid));
			arrayList.Clear();
			resourceIDs = null;
		}
		while (array.Length > 0);
		return GetContext(projectIDs, hashtable);
	}

	public void AddLink(Guid item1, Guid item2, RelationshipType relationship)
	{
		if (item1 != item2)
		{
			_adjacencyManager.AddLink(item1, item2, relationship);
		}
	}

	public ScheduleContext GetContext(ICollection colItems, Hashtable allItems)
	{
		return _adjacencyManager.GetContext(colItems, allItems);
	}

	public override string ToString()
	{
		return _adjacencyManager.ToString();
	}
}
