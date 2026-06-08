using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserSegmentCollection : IEnumerable<UserSegment>, IEnumerable
{
	private List<UserSegment> _UserSegments;

	private Dictionary<string, UserSegment> UserSegmentDisplayNames;

	private Dictionary<Guid, UserSegment> _UserSegmentIds;

	internal IQueryRuleOperations Manager { get; set; }

	[DataMember]
	internal SearchObjectOwner Owner { get; set; }

	public int Count => _UserSegments.Count;

	public UserSegment this[string displayNames] => UserSegmentDisplayNames[displayNames];

	public UserSegment this[Guid id] => _UserSegmentIds[id];

	public bool IsReadOnly { get; internal set; }

	[DataMember]
	private List<UserSegment> UserSegments
	{
		get
		{
			return _UserSegments;
		}
		set
		{
			_UserSegmentIds = new Dictionary<Guid, UserSegment>();
			UserSegmentDisplayNames = new Dictionary<string, UserSegment>();
			if (value == null)
			{
				_UserSegments = new List<UserSegment>();
				return;
			}
			_UserSegments = value;
			foreach (UserSegment userSegment in _UserSegments)
			{
				_UserSegmentIds.Add(userSegment.Id, userSegment);
				UserSegmentDisplayNames.Add(userSegment.DisplayName, userSegment);
			}
		}
	}

	internal UserSegmentCollection(IQueryRuleOperations searchApplicationOrProxy, SearchObjectOwner owner)
	{
		Manager = searchApplicationOrProxy;
		_UserSegments = new List<UserSegment>();
		_UserSegmentIds = new Dictionary<Guid, UserSegment>();
		UserSegmentDisplayNames = new Dictionary<string, UserSegment>();
		Owner = owner;
	}

	public UserSegment CreateUserSegment(string displayName, string description, bool deleteIfUnused = false)
	{
		ThrowIfReadOnly();
		UserSegment userSegment = new UserSegment(Manager, Owner, IsReadOnly);
		userSegment.Id = Guid.NewGuid();
		userSegment.DisplayName = displayName;
		userSegment.Description = description;
		userSegment.DeleteIfUnused = deleteIfUnused;
		userSegment.Owner = Owner;
		userSegment.Parent = this;
		UserSegment userSegment2 = userSegment;
		OnPreAddInternal(userSegment2);
		userSegment2.Update();
		return userSegment2;
	}

	public void RemoveUserSegment(UserSegment userSegment)
	{
		ThrowIfReadOnly();
		DataVerification.ThrowIfNull(userSegment, "userSegment");
		userSegment.ThrowIfReadonly(userSegment.GetType().Name);
		userSegment.ThrowIfNotEditable();
		userSegment.Manager.RemoveUserSegment(userSegment);
		RemoveInternal(userSegment);
		userSegment.MarkAsDeleted();
	}

	public bool Contains(Guid id)
	{
		return _UserSegmentIds.ContainsKey(id);
	}

	public bool Contains(string displayName)
	{
		return UserSegmentDisplayNames.ContainsKey(displayName);
	}

	public int IndexOf(UserSegment userSegment)
	{
		if (userSegment == null)
		{
			throw new ArgumentNullException("userSegment");
		}
		return _UserSegments.FindIndex((UserSegment currItem) => object.ReferenceEquals(currItem, userSegment));
	}

	public IEnumerator<UserSegment> GetEnumerator()
	{
		return _UserSegments.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _UserSegments.GetEnumerator();
	}

	internal void OnPreAddInternal(UserSegment userSegment)
	{
		if (_UserSegmentIds.ContainsKey(userSegment.Id))
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection_Parameterized), "Id", userSegment.Id.ToString()));
		}
		if (UserSegmentDisplayNames.ContainsKey(userSegment.DisplayName))
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection_Parameterized), "Url", userSegment.DisplayName.ToString()));
		}
	}

	internal void OnAfterUpdate(UserSegment userSegment)
	{
		if (userSegment != null)
		{
			UserSegment userSegment2 = null;
			if (_UserSegmentIds.ContainsKey(userSegment.Id))
			{
				userSegment2 = _UserSegmentIds[userSegment.Id];
				_UserSegmentIds.Remove(userSegment.Id);
			}
			if (UserSegmentDisplayNames.ContainsKey(userSegment.DisplayName))
			{
				UserSegmentDisplayNames.Remove(userSegment.DisplayName);
			}
			int num = -1;
			if (userSegment2 != null)
			{
				num = IndexOf(userSegment2);
			}
			if (num > -1)
			{
				_UserSegments[num] = userSegment;
			}
			else
			{
				_UserSegments.Add(userSegment);
			}
			_UserSegmentIds.Add(userSegment.Id, userSegment);
			UserSegmentDisplayNames.Add(userSegment.DisplayName, userSegment);
		}
	}

	internal void AddInternal(UserSegment userSegment)
	{
		_UserSegments.Add(userSegment);
		_UserSegmentIds.Add(userSegment.Id, userSegment);
		UserSegmentDisplayNames.Add(userSegment.DisplayName, userSegment);
	}

	internal void RemoveInternal(UserSegment userSegment)
	{
		int index = IndexOf(userSegment);
		_UserSegments.RemoveAt(index);
		_UserSegmentIds.Remove(userSegment.Id);
		UserSegmentDisplayNames.Remove(userSegment.DisplayName);
	}

	private void ThrowIfReadOnly()
	{
		DataVerification.ThrowIfReadOnly(IsReadOnly, GetType().Name);
	}
}
