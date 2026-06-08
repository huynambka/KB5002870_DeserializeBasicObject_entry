using System;
using System.Collections.Generic;

namespace Cobalt;

public abstract class HostMetadataStore
{
	public abstract class Query
	{
	}

	public class KeyQuery : Query
	{
		public string Key { get; set; }

		public Property Value { get; set; }
	}

	public class FullQuery : Query
	{
		public IEnumerable<KeyValuePair<string, Property>> Results { get; set; }
	}

	public abstract class Update
	{
		public delegate void CommitEventHandler(object sender, EventArgs e);

		public event CommitEventHandler CommitEvent;

		public abstract void Set(string key, PropertyValue value);

		public abstract void Remove(string key);

		public void Commit()
		{
			OnCommit();
			if (this.CommitEvent != null)
			{
				this.CommitEvent(this, null);
			}
		}

		public abstract void Abort();

		protected abstract void OnCommit();
	}

	public static string NewInSessionKeyPrefix = "NewInSession_";

	public abstract string UniqueIdForCurrentUser { get; }

	public string CurrentUserNewInSessionKey => NewInSessionKeyPrefix + UniqueIdForCurrentUser;

	public abstract void ExecuteQuery(IEnumerable<Query> queries);

	public void ExecuteQuery(params Query[] queries)
	{
		ExecuteQuery((IEnumerable<Query>)queries);
	}

	public abstract Update CreateUpdate();
}
