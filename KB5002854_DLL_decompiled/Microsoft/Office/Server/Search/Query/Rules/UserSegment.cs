using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserSegment
{
	[DataMember]
	private SearchObjectOwner _Owner;

	[DataMember]
	private string _DisplayName;

	[DataMember]
	private string _Description;

	[DataMember]
	private bool _DeleteIfUnused;

	[DataMember]
	private bool _IsReadOnlyExplicit;

	private bool _IsDeleted;

	[DataMember]
	private UserSegmentTermCollection _Terms;

	[DataMember]
	internal SearchObjectOwner Consumer { get; set; }

	[DataMember]
	public Guid Id { get; internal set; }

	[DataMember]
	public DateTime LastModified { get; internal set; }

	[DataMember]
	internal bool IsStoredInSql { get; set; }

	internal IQueryRuleOperations Manager { get; set; }

	internal UserSegmentCollection Parent { get; set; }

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

	public string DisplayName
	{
		get
		{
			return _DisplayName;
		}
		set
		{
			OnPreChange(GetType().Name);
			DataVerification.ThrowIfInvalidString(value, "DisplayName", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTitle);
			_DisplayName = value;
			OnAfterChange();
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			OnPreChange(GetType().Name);
			DataVerification.ThrowIfInvalidString(value, "Description", StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInDescription);
			_Description = value;
			OnAfterChange();
		}
	}

	public bool DeleteIfUnused
	{
		get
		{
			return _DeleteIfUnused;
		}
		set
		{
			OnPreChange(GetType().Name);
			_DeleteIfUnused = value;
			OnAfterChange();
		}
	}

	public UserSegmentTermCollection Terms
	{
		get
		{
			return _Terms;
		}
		internal set
		{
			if (value != null)
			{
				_Terms = value;
				_Terms.Parent = this;
			}
		}
	}

	internal UserSegment(IQueryRuleOperations manager, SearchObjectOwner consumer, bool isReadOnly)
	{
		Manager = manager;
		IsReadOnly = isReadOnly;
		Consumer = consumer;
		_Terms = new UserSegmentTermCollection(this);
	}

	internal UserSegment(IQueryRuleOperations manager, SearchObjectOwner consumer, UserSegmentRecord record, bool isReadOnly)
	{
		Manager = manager;
		Id = record.Id;
		_Owner = record.Owner;
		LastModified = record.LastModified;
		IsStoredInSql = record.IsStoredInSql;
		Consumer = consumer;
		_DisplayName = record.DisplayName;
		_Description = record.Description;
		_DeleteIfUnused = record.DeleteIfUnused;
		_Terms = new UserSegmentTermCollection(this);
		IsReadOnly = isReadOnly;
	}

	internal UserSegment(UserSegment source)
	{
		Manager = source.Manager;
		_Owner = source.Consumer;
		IsStoredInSql = false;
		Consumer = source.Consumer;
		DisplayName = source.DisplayName;
		Description = source.Description;
		DeleteIfUnused = source.DeleteIfUnused;
		_Terms = new UserSegmentTermCollection(this);
		foreach (Guid term in source.Terms)
		{
			_Terms.AddInternal(term);
		}
	}

	public void Update()
	{
		ThrowIfDeleted();
		ThrowIfInvalidOwner(Owner);
		ThrowIfReadonly(GetType().Name);
		ThrowIfNotEditable();
		if (!IsStoredInSql)
		{
			LastModified = DateTime.UtcNow;
		}
		UserSegment userSegment = this;
		Manager.CommitUserSegment(ref userSegment);
		LastModified = userSegment.LastModified;
		if (!IsStoredInSql)
		{
			Owner.DatabaseId = userSegment.Owner.DatabaseId;
		}
		IsStoredInSql = true;
		if (Parent != null)
		{
			Parent.OnAfterUpdate(this);
		}
	}

	internal void OnPreChange(string objectName)
	{
		ThrowIfDeleted();
		ThrowIfReadonly(objectName);
	}

	internal void MarkAsDeleted()
	{
		_IsDeleted = true;
	}

	internal void OnAfterChange()
	{
	}

	private static void ThrowIfInvalidOwner(SearchObjectOwner owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("Owner");
		}
	}

	private void ThrowIfDeleted()
	{
		if (_IsDeleted)
		{
			throw new DeletedConcurrencyException("Object is deleted");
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

	public override string ToString()
	{
		return $"User Segment: Id={Id}, DisplayName={DisplayName}. ";
	}
}
