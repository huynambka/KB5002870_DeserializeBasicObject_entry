using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class MultiplePermissionsRecord<PermissionRec, SqlPermission> where PermissionRec : PermissionRecord<SqlPermission>
{
	private readonly ConcurrentDictionary<SqlPermission, PermissionRec> _permissions = new ConcurrentDictionary<SqlPermission, PermissionRec>();

	public IEnumerable<PermissionRec> Permissions => _permissions.Values;

	public void Add(PermissionRec permissionRecord)
	{
		if (!_permissions.TryAdd(permissionRecord.Permission, permissionRecord))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "There already is an entry for [{0}] permission", new object[1] { permissionRecord.Permission }), "permissionRecord");
		}
	}

	public void Clear()
	{
		_permissions.Clear();
	}
}
