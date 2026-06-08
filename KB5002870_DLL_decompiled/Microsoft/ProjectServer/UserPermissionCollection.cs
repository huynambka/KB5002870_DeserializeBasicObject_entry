using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "021936c7-841f-4156-b122-11a02b7d092d", CollectionChildItemType = typeof(UserPermission), ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionIndexerMethodClientName = "GetByName", ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "ProjectServer/UserPermissions")]
public class UserPermissionCollection : PJClientCallable, IEnumerable<UserPermission>, IEnumerable
{
	internal const string UrlSegment = "UserPermissions";

	internal const string SampleUrl = "ProjectServer/UserPermissions";

	internal PermissionMapping.PermissionType Type;

	private IClientCallable _parent;

	private Lazy<Uri> _urlPath;

	private Lazy<Dictionary<string, UserPermission>> _permissions;

	private Lazy<PermissionBitmask> _globalPermissionBitMask;

	private Lazy<PermissionBitmask> _categoryPermissionBitMask;

	internal static UserPermissionCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new UserPermissionCollection
	{
		Type = PermissionMapping.PermissionType.Global
	}).Value;

	internal Uri UrlPath => _urlPath.Value;

	internal UserPermissionCollection(IClientCallable parent = null)
	{
		if (parent != null)
		{
			_parent = parent;
		}
		_urlPath = new Lazy<Uri>(delegate
		{
			string text = ((_parent != null) ? _parent.UrlPath.ToString() : "ProjectServer".ToString());
			return new Uri(string.Format(CultureInfo.InvariantCulture, text + "/UserPermissions"), UriKind.Relative);
		});
		_globalPermissionBitMask = new Lazy<PermissionBitmask>(() => DataSetProvider.ReadPermissions(PermissionMapping.PermissionType.Global, Guid.Empty));
		_categoryPermissionBitMask = new Lazy<PermissionBitmask>(delegate
		{
			PermissionBitmask result = null;
			switch (Type)
			{
			case PermissionMapping.PermissionType.Project:
			case PermissionMapping.PermissionType.Resource:
				result = DataSetProvider.ReadPermissions(Type, _parent.Id);
				break;
			}
			return result;
		});
		_permissions = new Lazy<Dictionary<string, UserPermission>>(delegate
		{
			Dictionary<string, UserPermission> dictionary = new Dictionary<string, UserPermission>();
			string[] array = PermissionMapping.PermissionTypeToNameMap[Type];
			string[] array2 = array;
			foreach (string text in array2)
			{
				dictionary.Add(text, CreatePermission(text));
			}
			return dictionary;
		});
	}

	private UserPermission CreatePermission(string permName)
	{
		UserPermission userPermission = new UserPermission();
		userPermission.GlobalPermissionBitMask = _globalPermissionBitMask.Value;
		userPermission.CategoryPermissionBitMask = _categoryPermissionBitMask.Value;
		userPermission.PermissionName = permName;
		userPermission.UrlPrefix = ((_parent != null) ? _parent.UrlPath.ToString() : "ProjectServer".ToString());
		return userPermission;
	}

	public IEnumerator<UserPermission> GetEnumerator()
	{
		return _permissions.Value.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, CacheReturnValue = true)]
	public UserPermission GetByName(string name)
	{
		return _permissions.Value[name];
	}
}
