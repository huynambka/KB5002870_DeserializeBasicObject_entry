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

internal class ProjectsCollectionIncrementalDataProvider : IProjectCollectionDataProvider, ICollectionDataProvider<PublishedProject>, IQueryable<PublishedProject>, IEnumerable<PublishedProject>, IQueryable, IEnumerable
{
	private CultureInfo _sortCulture;

	private PublishedProjectQueryProvider _provider;

	private Query<PublishedProject> _projectsQuery;

	private Dictionary<DataStoreEnum, ProjectDataSet> _retrievedProjects;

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

	public ProjectsCollectionIncrementalDataProvider(CultureInfo sortCulture)
	{
		_provider = new PublishedProjectQueryProvider();
		_projectsQuery = new Query<PublishedProject>(_provider);
		_sortCulture = sortCulture;
		_incrementalProjects = new Dictionary<Guid, PublishedProject>();
		Func<IDictionary<Guid, PublishedProject>> valueFactory = delegate
		{
			ReadAndMergeDataForExpression(_projectsQuery.Expression);
			return CreateAndMergeDictionaryFromRetrievedData();
		};
		_projects = new Lazy<IDictionary<Guid, PublishedProject>>(valueFactory);
	}

	public PublishedProject GetByGuid(Guid uid)
	{
		IDictionary<Guid, PublishedProject> dictionary;
		PublishedProject value;
		if (_projects.IsValueCreated)
		{
			dictionary = _projects.Value;
		}
		else
		{
			if (_incrementalProjects.TryGetValue(uid, out value))
			{
				return value;
			}
			ReadAndMergeDataForExpression(_projectsQuery.MakeWhereIdEquals(uid));
			dictionary = (_incrementalProjects = CreateAndMergeDictionaryFromRetrievedData());
		}
		if (dictionary.TryGetValue(uid, out value))
		{
			return value;
		}
		return null;
	}

	public bool RetrieveDataForProjects(Guid[] projectUids)
	{
		return false;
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
		ProjectDataSet projectDataSet = _retrievedProjects[DataStoreEnum.WorkingStore];
		return projectDataSet.Project.FindByPROJ_UID(uid);
	}

	private void ReadAndMergeDataForExpression(Expression exp)
	{
		Dictionary<DataStoreEnum, ProjectDataSet> dataSetsForExpression = _provider.GetDataSetsForExpression(exp);
		if (_retrievedProjects == null)
		{
			_retrievedProjects = dataSetsForExpression;
			return;
		}
		foreach (KeyValuePair<DataStoreEnum, ProjectDataSet> item in dataSetsForExpression)
		{
			if (!_retrievedProjects.TryGetValue(item.Key, out var value))
			{
				_retrievedProjects[item.Key] = item.Value;
				continue;
			}
			value.Merge(item.Value);
			_retrievedProjects[item.Key] = value;
		}
	}

	private IDictionary<Guid, PublishedProject> CreateAndMergeDictionaryFromRetrievedData()
	{
		ProjectDataSet projectDataSet = _retrievedProjects[DataStoreEnum.WorkingStore];
		ProjectDataSet projectDataSet2 = _retrievedProjects[DataStoreEnum.PublishedStore];
		IDictionary<Guid, DataRow> draftDict = (from r in projectDataSet.Project.AsEnumerable()
			where r.Field<Guid>("PROJ_UID") != Guid.Empty
			select r).ToDictionary((DataRow r) => r.Field<Guid>("PROJ_UID"));
		IDictionary<Guid, DataRow> publishedDict = (from r in projectDataSet2.Project.AsEnumerable()
			where draftDict.ContainsKey(r.Field<Guid>("PROJ_UID"))
			select r).ToDictionary((DataRow r) => r.Field<Guid>("PROJ_UID"));
		Dictionary<Guid, PublishedProject> allProjects = (from r in publishedDict.Values.AsEnumerable()
			where ProjectCollection.CheckBasicProjectAppPermission(write: false, r.Field<Guid>("PROJ_UID"), throwError: false)
			select ProjectCollection.CreatePublishedProject(this, (ProjectDataSet.ProjectRow)r, isUnpublished: false)).ToDictionary((PublishedProject p) => p.ClientId, (PublishedProject p) => p);
		(from r in draftDict.Values.AsEnumerable()
			where !publishedDict.ContainsKey(r.Field<Guid>("PROJ_UID"))
			where ProjectCollection.CheckBasicProjectAppPermission(write: false, r.Field<Guid>("PROJ_UID"), throwError: false)
			select ProjectCollection.CreatePublishedProject(this, (ProjectDataSet.ProjectRow)r, isUnpublished: true)).Apply(delegate(PublishedProject p)
		{
			allProjects.Add(p.ClientId, p);
		});
		if (_incrementalProjects != null)
		{
			foreach (KeyValuePair<Guid, PublishedProject> incrementalProject in _incrementalProjects)
			{
				allProjects[incrementalProject.Key] = incrementalProject.Value;
			}
		}
		return allProjects;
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
