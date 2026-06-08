using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration.Query;

public sealed class FederationManager
{
	private HashSet<Guid> _InternalSources;

	private IQuerypipelineManager _queryPipelineManager;

	private ISearchObjectAccessChecker _checker;

	internal SearchServiceApplication SearchApplication { get; private set; }

	public FederationManager(SearchServiceApplication app)
	{
		Init(new QueryPipelineDatabase(app), new SearchObjectAccessChecker());
		SearchApplication = app;
	}

	public FederationManager(SearchServiceApplicationProxy app)
	{
		Init(app, new SearchObjectAccessChecker());
	}

	internal FederationManager(IQuerypipelineManager manager, ISearchObjectAccessChecker checker)
	{
		Init(manager, checker);
	}

	public IEnumerable<Source> ListSources(SearchObjectFilter filter, bool includeInactive)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		if (filter.IncludeLowerLevels)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Do_Not_List_Writeable_Sources_From_Lower_Levels));
		}
		List<Source> list = new List<Source>();
		foreach (SourceRecord item in ListSourceRecords(filter, includeInactive, overrideSecurity: false))
		{
			if (!_InternalSources.Contains(item.Id))
			{
				list.Add(SourceFromRecord(item, filter.Owner));
			}
		}
		return list;
	}

	public IEnumerable<ReadOnlySource> ListReadOnlySources(SearchObjectFilter filter, bool includeInactive)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		List<ReadOnlySource> list = new List<ReadOnlySource>();
		foreach (SourceRecord item in ListSourceRecords(filter, includeInactive, overrideSecurity: false))
		{
			if (!_InternalSources.Contains(item.Id))
			{
				list.Add(new ReadOnlySource(item));
			}
		}
		return list;
	}

	internal List<SourceRecord> ListSourceRecords(SearchObjectFilter filter, bool includeInactive, bool overrideSecurity)
	{
		if (!overrideSecurity)
		{
			EnsureCanRead(filter.Owner, throwException: true);
		}
		return _queryPipelineManager.GetResultSourceList(filter, includeInactive);
	}

	public Source GetSource(Guid sourceId, SearchObjectOwner owner)
	{
		SourceRecord sourceRecord = GetSourceRecord(sourceId, owner, overrideSecurity: false);
		return SourceFromRecord(sourceRecord, owner);
	}

	internal SourceRecord GetSourceRecord(Guid sourceId, SearchObjectOwner owner, bool overrideSecurity)
	{
		if (!overrideSecurity)
		{
			EnsureCanRead(owner, throwException: true);
		}
		return _queryPipelineManager.GetResultSourceById(sourceId, owner);
	}

	internal void UpdateSource(SourceRecord source, bool overrideSecurity)
	{
		if (overrideSecurity)
		{
			_queryPipelineManager.UpdateResultSource(source);
			return;
		}
		throw new NotImplementedException("Cannot override security.");
	}

	public Source GetSourceByName(string name, SearchObjectOwner owner)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentNullException("name");
		}
		EnsureCanRead(owner, throwException: true);
		SourceRecord resultSourceByName = _queryPipelineManager.GetResultSourceByName(name, owner);
		return SourceFromRecord(resultSourceByName, owner);
	}

	public IEnumerable<Source> ListSourcesWithDefault(SearchObjectFilter filter, bool includeInactive, out Source defaultSource)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		List<Source> list = new List<Source>();
		List<SourceRecord> list2 = ListSourceRecordsWithDefault(filter, includeInactive, out defaultSource);
		foreach (SourceRecord item in list2)
		{
			if (!_InternalSources.Contains(item.Id))
			{
				Source source = SourceFromRecord(item, filter.Owner);
				list.Add(source);
				if (defaultSource != null && defaultSource.Id == source.Id)
				{
					defaultSource = source;
				}
			}
		}
		return list;
	}

	public Source GetDefaultSource(SearchObjectOwner owner)
	{
		EnsureCanRead(owner, throwException: true);
		SourceRecord defaultResultSource = _queryPipelineManager.GetDefaultResultSource(owner);
		return SourceFromRecord(defaultResultSource, owner);
	}

	public Source UpdateDefaultSource(Guid sourceId, SearchObjectOwner owner)
	{
		EnsureCanRead(owner, throwException: true);
		SourceRecord record = _queryPipelineManager.UpdateDefaultResultSource(sourceId, owner);
		return SourceFromRecord(record, owner);
	}

	public IDictionary<string, SearchProvider> ListProviders()
	{
		return _queryPipelineManager.GetSearchProviderList().ToDictionary((SearchProvider provider) => provider.Name);
	}

	public Source CreateSource(SearchObjectOwner owner)
	{
		EnsureCanCreate(owner, throwException: true);
		SourceRecord sourceRecord = new SourceRecord();
		sourceRecord.Owner = owner;
		return new Source(this, sourceRecord);
	}

	public void RemoveSource(Source source)
	{
		EnsureCanEdit(source, throwException: true);
		_queryPipelineManager.DeleteResultSource(source.Name, source.Owner);
	}

	private void Init(IQuerypipelineManager app, ISearchObjectAccessChecker checker)
	{
		if (app == null)
		{
			throw new ArgumentNullException("app");
		}
		_queryPipelineManager = app;
		if (checker == null)
		{
			throw new ArgumentNullException("checker");
		}
		_checker = checker;
		_InternalSources = new HashSet<Guid>();
		_InternalSources.Add(Guid.Parse("88279E87-6B55-4CD7-99A3-2CC5CC2E4924"));
		_InternalSources.Add(Guid.Parse("50fe6aad-274f-4f99-a5f4-5ed05999db7c"));
		_InternalSources.Add(Guid.Parse("CD0B4EA8-749C-4bcb-9C27-3CD8355BB774"));
	}

	private Source SourceFromRecord(SourceRecord record, SearchObjectOwner owner)
	{
		if (record == null)
		{
			return null;
		}
		Source source = new Source(this, record);
		source.Owner.GetContextFrom(owner);
		return source;
	}

	internal void CommitSource(SourceRecord source)
	{
		VerifySourceURLIsSafe(source);
		DateTime utcNow = DateTime.UtcNow;
		if (source.Id == Guid.Empty)
		{
			EnsureCanCreate(source.Owner, throwException: true);
			source.Id = Guid.NewGuid();
			source.LastModifiedDate = utcNow;
			source.CreatedDate = utcNow;
			_queryPipelineManager.AddResultSource(source);
		}
		else
		{
			EnsureCanEdit(source, throwException: true);
			SourceRecord sourceRecord = _queryPipelineManager.UpdateResultSource(source);
			source.LastModifiedDate = sourceRecord.LastModifiedDate;
		}
	}

	private void VerifySourceURLIsSafe(SourceRecord source)
	{
		if (source.Owner.SPSiteSubscriptionId != SearchObjectOwner.DefaultTenantId && source.Owner.SPSiteSubscriptionId != Guid.Empty && !string.IsNullOrWhiteSpace(source.ConnectionUrlTemplate))
		{
			try
			{
				SPWebRequest.SafeCreate(new Uri(source.ConnectionUrlTemplate), SPContext.Current);
			}
			catch (SocketException)
			{
			}
		}
	}

	internal void UpdateResultSourceActiveValue(SourceRecord source, bool active)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		EnsureCanEdit(source, throwException: true);
		if (source.Active != active)
		{
			DateTime? dateTime = _queryPipelineManager.UpdateResultSourceActiveValue(source.Id, source.Owner, active);
			if (dateTime.HasValue)
			{
				source.Active = active;
				source.LastModifiedDate = dateTime.Value;
			}
		}
	}

	internal List<SourceRecord> ListSourceRecordsWithDefault(SearchObjectFilter filter, bool includeInactive, out Source defaultSource)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("filter");
		}
		EnsureCanRead(filter.Owner, throwException: true);
		SourceRecord defaultSource2;
		List<SourceRecord> resultSourceListWithDefault = _queryPipelineManager.GetResultSourceListWithDefault(filter, includeInactive, out defaultSource2);
		defaultSource = SourceFromRecord(defaultSource2, filter.Owner);
		return resultSourceListWithDefault;
	}

	private bool EnsureCanRead(SearchObjectOwner owner, bool throwException)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		return _checker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException);
	}

	private bool EnsureCanCreate(SearchObjectOwner owner, bool throwException)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		return _checker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException);
	}

	internal bool EnsureCanEdit(ISource source, bool throwException)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (source.BuiltIn)
		{
			if (throwException)
			{
				throw new InvalidOperationException("Cannot edit or remove a built in source!");
			}
			return false;
		}
		return _checker.CheckChildFarmRights(source.Owner, SearchObjectRight.Manage, throwException);
	}

	internal IDictionary<Guid, string> GetSourceNamesByIds(IEnumerable<Guid> sourceIds)
	{
		return _queryPipelineManager.GetResultSourceNamesByIds(sourceIds);
	}
}
