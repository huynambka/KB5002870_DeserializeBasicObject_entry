using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ConsumerCollection : IEnumerable
{
	private Dictionary<string, Consumer> consumers;

	private ScopesManager scopesManager;

	private bool populated;

	private object readWriteLock;

	internal Consumer this[string name] => EnsureRegistered(name);

	public IEnumerator GetEnumerator()
	{
		EnsurePopulated();
		return consumers.Values.GetEnumerator();
	}

	internal ConsumerCollection(ScopesManager scopesManager)
	{
		readWriteLock = new object();
		consumers = new Dictionary<string, Consumer>(StringComparer.InvariantCultureIgnoreCase);
		this.scopesManager = scopesManager;
		populated = false;
	}

	internal void Refresh()
	{
		Populate();
	}

	internal void Remove(Consumer consumer)
	{
		lock (readWriteLock)
		{
			consumers.Remove(consumer.Name);
		}
	}

	private Consumer Add(string name)
	{
		Consumer consumer = scopesManager.AddConsumer(name, this);
		consumers[name] = consumer;
		return consumer;
	}

	private void EnsurePopulated()
	{
		if (!populated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		ULS.SendTraceTag(1684681841u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ConsumerCollection::Populate");
		lock (readWriteLock)
		{
			Dictionary<string, Consumer> dictionary = new Dictionary<string, Consumer>();
			try
			{
				IList<string> list = scopesManager.GetConsumers();
				foreach (string item in list)
				{
					Consumer value = new Consumer(item, this, scopesManager);
					dictionary.Add(item, value);
				}
				populated = true;
			}
			catch (Exception innerException)
			{
				throw new Exception(StringResourceManager.GetString(LocStringId.DatabaseErrorException), innerException);
			}
			consumers = dictionary;
			ULS.SendTraceTag(1684681842u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ConsumerCollection::Populate complete successfully");
		}
	}

	internal Consumer EnsureRegistered(string name)
	{
		if (!consumers.TryGetValue(name, out var value))
		{
			lock (readWriteLock)
			{
				if (consumers.TryGetValue(name, out value))
				{
					return value;
				}
				return Add(name);
			}
		}
		return value;
	}
}
