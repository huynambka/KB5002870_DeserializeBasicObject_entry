using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class BestBet
{
	[DataMember]
	private SearchObjectOwner _Owner;

	[DataMember]
	private string _Title;

	[DataMember]
	private Uri _Url;

	[DataMember]
	private string _Description;

	[DataMember]
	private bool _IsVisualBestBet;

	[DataMember]
	private bool _DeleteIfUnused;

	[DataMember]
	private bool _IsReadOnlyExplicit;

	private bool _IsDeleted;

	[DataMember]
	internal SearchObjectOwner Consumer { get; set; }

	[DataMember]
	public Guid Id { get; internal set; }

	[DataMember]
	public DateTime LastModified { get; internal set; }

	[DataMember]
	internal bool IsStoredInSql { get; set; }

	internal IQueryRuleOperations Manager { get; set; }

	internal BestBetCollection Parent { get; set; }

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

	public Uri Url
	{
		get
		{
			return _Url;
		}
		set
		{
			OnPreChange(GetType().Name);
			_Url = value;
			OnAfterChange();
		}
	}

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			OnPreChange(GetType().Name);
			DataVerification.ThrowIfInvalidString(value, "Title", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, SpecialTermsCommon.MaxCharactersInTitle);
			_Title = value;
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

	public bool IsVisualBestBet
	{
		get
		{
			return _IsVisualBestBet;
		}
		set
		{
			OnPreChange(GetType().Name);
			_IsVisualBestBet = value;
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

	internal BestBet(IQueryRuleOperations manager, SearchObjectOwner consumer, bool isReadOnly)
	{
		Manager = manager;
		IsReadOnly = isReadOnly;
		Consumer = consumer;
	}

	internal BestBet(IQueryRuleOperations manager, SearchObjectOwner consumer, BestBetRecord record, bool isReadOnly)
	{
		Manager = manager;
		Id = record.Id;
		_Owner = record.Owner;
		LastModified = record.LastModified;
		IsStoredInSql = record.IsStoredInSql;
		Consumer = consumer;
		IsReadOnly = isReadOnly;
		Title = record.Title;
		Url = record.Url;
		Description = record.Description;
		IsVisualBestBet = record.IsVisualBestBet;
		DeleteIfUnused = record.DeleteIfUnused;
	}

	internal BestBet(BestBet source)
	{
		Manager = source.Manager;
		_Owner = source.Consumer;
		IsStoredInSql = false;
		Consumer = source.Consumer;
		Title = source.Title;
		Url = source.Url;
		Description = source.Description;
		IsVisualBestBet = source.IsVisualBestBet;
		DeleteIfUnused = source.DeleteIfUnused;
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
		BestBet bestBet = this;
		Manager.CommitBestBet(ref bestBet);
		LastModified = bestBet.LastModified;
		if (!IsStoredInSql)
		{
			Owner.DatabaseId = bestBet.Owner.DatabaseId;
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
		return $"BestBet: Id={Id}, Title={Title}, Url={((Url != null) ? Url.ToString() : string.Empty)}. ";
	}
}
