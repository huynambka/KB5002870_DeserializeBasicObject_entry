using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal abstract class EntityInstanceEnumerator<T> : IEnumerator<T>, IDisposable, IEnumerator where T : class
{
	private IFilterCollection filters;

	private IEntityInstanceEnumerator entityInstanceEnumerator;

	private SynchronizationCookieContainer cookieContainer;

	private bool isDisposed;

	internal SynchronizationCookieContainer Cookies
	{
		set
		{
			cookieContainer = value;
		}
	}

	public T Current
	{
		get
		{
			if (entityInstanceEnumerator == null)
			{
				throw new InvalidOperationException();
			}
			return MorphEntityInstance(((IEnumerator<IEntityInstance>)entityInstanceEnumerator).Current);
		}
	}

	object IEnumerator.Current => Current;

	private void EnsureFilters()
	{
		if (filters == null)
		{
			filters = GetFilters();
		}
	}

	internal void SetLastModifiedTimestampCriterea(DateTime lastModifiedTimeStamp)
	{
		EnsureFilters();
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			IUserInputFilter val = (IUserInputFilter)(object)((item is IUserInputFilter) ? item : null);
			INamedPropertyDictionary properties = ((IMetadataObject)item.FilterDescriptor).GetProperties();
			if (val != null && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("CrawlStartTime"))
			{
				for (int i = 0; i < val.ValueCount; i++)
				{
					val[i] = lastModifiedTimeStamp;
				}
			}
		}
	}

	internal void SetIdsOnlyCriterea(bool idsOnly)
	{
		EnsureFilters();
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			IUserInputFilter val = (IUserInputFilter)(object)((item is IUserInputFilter) ? item : null);
			INamedPropertyDictionary properties = ((IMetadataObject)item.FilterDescriptor).GetProperties();
			if (val != null && ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("EnumerateIdsOnly"))
			{
				for (int i = 0; i < val.ValueCount; i++)
				{
					val[i] = idsOnly;
				}
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected void Dispose(bool disposing)
	{
		if (isDisposed)
		{
			return;
		}
		isDisposed = true;
		if (entityInstanceEnumerator != null)
		{
			((ICloseable)entityInstanceEnumerator).Close();
			if (cookieContainer != null)
			{
				cookieContainer.SetCookiesFromFilters(filters);
			}
			((IDisposable)entityInstanceEnumerator).Dispose();
		}
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	public bool MoveNext()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (entityInstanceEnumerator == null)
		{
			EnsureFilters();
			if (cookieContainer != null)
			{
				cookieContainer.SetFiltersFromCookie(filters);
			}
			entityInstanceEnumerator = Execute(filters);
			IEntityInstanceEnumerator obj = entityInstanceEnumerator;
			IBatchableEntityInstanceEnumerator val = (IBatchableEntityInstanceEnumerator)(object)((obj is IBatchableEntityInstanceEnumerator) ? obj : null);
			if (val != null)
			{
				val.IsBatchingEnabled = true;
				val.OnBatchCompletion += new BatchCompletionEventHandler(OnBatchCompletion);
			}
		}
		return ((IEnumerator)entityInstanceEnumerator).MoveNext();
	}

	private void OnBatchCompletion(object sender, BatchCompletionEventArgs args)
	{
		args.AdvanceToNextBatch = true;
	}

	public void Reset()
	{
		throw new NotSupportedException();
	}

	protected abstract IFilterCollection GetFilters();

	protected abstract IEntityInstanceEnumerator Execute(IFilterCollection filters);

	protected abstract T MorphEntityInstance(IEntityInstance iei);
}
