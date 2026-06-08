using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ProjectsCollectionIncrementalDataProviderV2 : IProjectCollectionDataProvider, ICollectionDataProvider<PublishedProject>, IQueryable<PublishedProject>, IEnumerable<PublishedProject>, IQueryable, IEnumerable
{
	private CultureInfo _sortCulture;

	private PublishedProjectQueryProvider _provider;

	private Query<PublishedProject> _projectsQuery;

	private Dictionary<DataStoreEnum, ProjectDataSet> _retrievedProjectData;

	private HashSet<Guid> _retrievedProjects;

	private Lazy<IDictionary<Guid, PublishedProject>> _projects;

	private IDictionary<Guid, PublishedProject> _incrementalProjects;

	private IDictionary<Guid, PublishedProject> ActiveDictionary
	{
		get
		{
			if (!_projects.IsValueCreated)
			{
				return _incrementalProjects;
			}
			return _projects.Value;
		}
	}

	public Expression Expression => _projectsQuery.AsQueryable().Expression;

	public Type ElementType => typeof(PublishedProject);

	public IQueryProvider Provider => _provider;

	public ProjectsCollectionIncrementalDataProviderV2(CultureInfo sortCulture)
	{
		_provider = new PublishedProjectQueryProvider();
		_projectsQuery = new Query<PublishedProject>(_provider);
		_sortCulture = sortCulture;
		_incrementalProjects = new Dictionary<Guid, PublishedProject>();
		Func<IDictionary<Guid, PublishedProject>> valueFactory = delegate
		{
			ReadAndMergeDataForExpression(_projectsQuery.Expression);
			IDictionary<Guid, PublishedProject> dictionary = MakePublishedProjectsFromDataSets(_retrievedProjectData).ToDictionary((PublishedProject pp) => pp.ClientId);
			if (_incrementalProjects != null)
			{
				foreach (KeyValuePair<Guid, PublishedProject> incrementalProject in _incrementalProjects)
				{
					dictionary[incrementalProject.Key] = incrementalProject.Value;
				}
			}
			return dictionary;
		};
		_projects = new Lazy<IDictionary<Guid, PublishedProject>>(valueFactory);
	}

	public PublishedProject GetByGuid(Guid uid)
	{
		RetrieveDataForProjects(new Guid[1] { uid });
		if (ActiveDictionary.TryGetValue(uid, out var value))
		{
			return value;
		}
		return null;
	}

	public bool RetrieveDataForProjects(Guid[] projectUids)
	{
		IDictionary<Guid, PublishedProject> activeDictionary = ActiveDictionary;
		IEnumerable<Guid> source = ((_retrievedProjects == null) ? projectUids : projectUids.Where((Guid id) => !_retrievedProjects.Contains(id)));
		if (source.Any())
		{
			Dictionary<DataStoreEnum, ProjectDataSet> dataSetsForProjectUidsAndExpression = _provider.GetDataSetsForProjectUidsAndExpression(source.ToArray(), Expression.Constant(1));
			MergeData(dataSetsForProjectUidsAndExpression);
			IEnumerable<PublishedProject> enumerable = MakePublishedProjectsFromDataSets(dataSetsForProjectUidsAndExpression);
			foreach (PublishedProject item in enumerable)
			{
				activeDictionary[item.ClientId] = item;
			}
		}
		return true;
	}

	public void Add(Guid id, PublishedProject obj)
	{
		ActiveDictionary[id] = obj;
	}

	public bool Remove(PublishedProject obj)
	{
		return ActiveDictionary.Remove(obj.ClientId);
	}

	public ProjectDataSet.ProjectRow GetDraftRowById(Guid uid)
	{
		ProjectDataSet projectDataSet = _retrievedProjectData[DataStoreEnum.WorkingStore];
		return projectDataSet.Project.FindByPROJ_UID(uid);
	}

	private void ReadAndMergeDataForExpression(Expression exp)
	{
		Dictionary<DataStoreEnum, ProjectDataSet> dataSetsForExpression = _provider.GetDataSetsForExpression(exp);
		MergeData(dataSetsForExpression);
	}

	private void MergeData(Dictionary<DataStoreEnum, ProjectDataSet> newData)
	{
		if (_retrievedProjectData == null)
		{
			_retrievedProjectData = newData;
			_retrievedProjects = newData.SelectMany((KeyValuePair<DataStoreEnum, ProjectDataSet> kvp) => from row in kvp.Value.Project.OfType<ProjectDataSet.ProjectRow>()
				select row.PROJ_UID).ToSet();
			return;
		}
		foreach (KeyValuePair<DataStoreEnum, ProjectDataSet> newDatum in newData)
		{
			if (!_retrievedProjectData.TryGetValue(newDatum.Key, out var value))
			{
				_retrievedProjectData[newDatum.Key] = newDatum.Value;
				continue;
			}
			value.Merge(newDatum.Value);
			_retrievedProjectData[newDatum.Key] = value;
		}
		newData.Apply(delegate(KeyValuePair<DataStoreEnum, ProjectDataSet> kvp)
		{
			kvp.Value.Project.OfType<ProjectDataSet.ProjectRow>().Apply(delegate(ProjectDataSet.ProjectRow row)
			{
				_retrievedProjects.Add(row.PROJ_UID);
			});
		});
	}

	private IEnumerable<PublishedProject> MakePublishedProjectsFromDataSets(Dictionary<DataStoreEnum, ProjectDataSet> data)
	{
		ProjectDataSet projectDataSet = data[DataStoreEnum.WorkingStore];
		ProjectDataSet projectDataSet2 = data[DataStoreEnum.PublishedStore];
		IDictionary<Guid, DataRow> draftDict = (from r in projectDataSet.Project.AsEnumerable()
			where r.Field<Guid>("PROJ_UID") != Guid.Empty
			select r).ToDictionary((DataRow r) => r.Field<Guid>("PROJ_UID"));
		IDictionary<Guid, DataRow> publishedDict = (from r in projectDataSet2.Project.AsEnumerable()
			where draftDict.ContainsKey(r.Field<Guid>("PROJ_UID"))
			select r).ToDictionary((DataRow r) => r.Field<Guid>("PROJ_UID"));
		IEnumerable<PublishedProject> second = from r in draftDict.Values.AsEnumerable()
			where !publishedDict.ContainsKey(r.Field<Guid>("PROJ_UID"))
			where ProjectCollection.CheckBasicProjectAppPermission(write: false, r.Field<Guid>("PROJ_UID"), throwError: false)
			select ProjectCollection.CreatePublishedProject(this, (ProjectDataSet.ProjectRow)r, isUnpublished: true);
		return (from r in publishedDict.Values.AsEnumerable()
			where ProjectCollection.CheckBasicProjectAppPermission(write: false, r.Field<Guid>("PROJ_UID"), throwError: false)
			select ProjectCollection.CreatePublishedProject(this, (ProjectDataSet.ProjectRow)r, isUnpublished: false)).Concat(second);
	}

	public IEnumerator<PublishedProject> GetEnumerator()
	{
		return _projects.Value.Values.OrderBy((PublishedProject p) => p.Name, StringComparer.Create(_sortCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
