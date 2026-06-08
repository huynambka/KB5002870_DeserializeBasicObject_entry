using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryRuleGroup
{
	private class QueryRuleGroupConstants
	{
		public const int MaxNameLength = 256;
	}

	[DataMember]
	private Guid _Id;

	[DataMember]
	private string _Name;

	[DataMember]
	private SearchObjectOwner _Owner;

	[DataMember]
	private SearchObjectOwner _Consumer;

	private bool _IsDeleted;

	[DataMember]
	private bool _IsReadOnlyExplicit;

	public Guid Id
	{
		get
		{
			return _Id;
		}
		internal set
		{
			if (IsStoredInSql)
			{
				throw new InvalidOperationException("Changing the id of existing intent is not allowed");
			}
			_Id = value;
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			OnPreChange(GetType().Name);
			ThrowIfInvalidName(value);
			_Name = value;
			OnAfterChange();
		}
	}

	public bool IsReadOnly
	{
		get
		{
			bool flag = _IsReadOnlyExplicit;
			if (!flag && Owner != null && !Owner.Equals(Consumer))
			{
				flag = true;
			}
			return flag;
		}
		internal set
		{
			_IsReadOnlyExplicit = value;
		}
	}

	[DataMember]
	public DateTime LastModified { get; internal set; }

	[DataMember]
	internal DateTime CreationDate { get; set; }

	public SearchObjectOwner Owner
	{
		get
		{
			return _Owner;
		}
		set
		{
			OnPreChange(GetType().Name);
			if (IsStoredInSql)
			{
				throw new InvalidOperationException("Cannot change the owner after creation");
			}
			ThrowIfInvalidOwner(value);
			_Owner = value;
			OnAfterChange();
		}
	}

	[DataMember]
	public QueryRuleGroupMembersCollection QueryRules { get; private set; }

	internal IQueryRuleOperations Manager { get; set; }

	[DataMember]
	internal SearchObjectOwner Consumer
	{
		get
		{
			return _Consumer;
		}
		set
		{
			ThrowIfInvalidOwner(value);
			_Consumer = value;
		}
	}

	[DataMember]
	internal bool IsStoredInSql { get; set; }

	internal QueryRuleGroup(IQueryRuleOperations manager, SearchObjectOwner consumer)
	{
		Manager = manager;
		QueryRules = new QueryRuleGroupMembersCollection(this);
		Consumer = consumer;
	}

	internal QueryRuleGroup(IQueryRuleOperations manager, SearchObjectOwner consumer, QueryRuleGroupRecord record, bool isReadOnly)
	{
		Manager = manager;
		_Id = record.Id;
		_Name = record.Name;
		_Owner = record.Owner;
		LastModified = record.LastModified;
		IsStoredInSql = record.IsStoredInSql;
		Consumer = consumer;
		if (record.QueryRules == null)
		{
			QueryRules = new QueryRuleGroupMembersCollection(this);
		}
		else
		{
			QueryRules = record.QueryRules;
		}
		IsReadOnly = isReadOnly;
		CreationDate = record.CreationDate;
	}

	public void Update()
	{
		ThrowIfDeleted();
		ThrowIfInvalidOwner(Owner);
		ThrowIfReadonly(GetType().Name);
		ThrowIfNotEditable();
		ThrowIfInvalidName(Name);
		if (!IsStoredInSql)
		{
			Id = Guid.NewGuid();
			LastModified = DateTime.UtcNow;
		}
		QueryRuleGroup queryRuleGroup = this;
		Manager.CommitQueryRuleGroup(ref queryRuleGroup);
		LastModified = queryRuleGroup.LastModified;
		if (!IsStoredInSql)
		{
			Owner.DatabaseId = queryRuleGroup.Owner.DatabaseId;
		}
		IsStoredInSql = true;
	}

	internal void OnPreChange(string objectName)
	{
		ThrowIfReadonly(objectName);
	}

	internal void OnAfterChange()
	{
	}

	internal void ReparentChildren()
	{
		QueryRules.Parent = this;
		foreach (QueryRule queryRule in QueryRules)
		{
			queryRule.Manager = Manager;
			queryRule.ReparentChildren();
		}
	}

	internal void MarkAsDeleted()
	{
		_IsDeleted = true;
	}

	private static void ThrowIfInvalidName(string Name)
	{
		DataVerification.ThrowIfInvalidString(Name, "Name", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, 256);
	}

	private static void ThrowIfInvalidOwner(SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("Owner");
		}
	}

	internal void ThrowIfReadonly(string objectName)
	{
		DataVerification.ThrowIfReadOnly(IsReadOnly, objectName);
	}

	internal void ThrowIfNotEditable()
	{
		SearchObjectAccessChecker searchObjectAccessChecker = new SearchObjectAccessChecker();
		searchObjectAccessChecker.CheckChildFarmRights(Owner, SearchObjectRight.Manage, throwException: true);
	}

	private void ThrowIfDeleted()
	{
		if (_IsDeleted)
		{
			throw new DeletedConcurrencyException("Object is deleted");
		}
	}
}
