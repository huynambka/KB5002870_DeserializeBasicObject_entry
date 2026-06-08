using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ObjectCache;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPCache
{
	void Put(string objectTypeName, SPCachedObject cacheObject);

	void Put(string objectTypeName, SPCachedObject[] cacheObjects);

	void Delete(string objectTypeName, string id);

	void DeleteByIndexedValue(string objectTypeName, string indexedProperty, string IndexedValue);

	void Delete(string objectTypeName, string id, bool recursive);

	SPCachedObject GetCacheObject(string objectTypeName, string id);

	object Get(string objectTypeName, string id);

	void GetTree(string objectTypeName, string id, out List<SPCachedObject> cacheObjects);

	List<SPCachedObject> GetByIndex(string objectTypeName, string propertyName, string value);

	void Enum(string objectTypeName, out SPCachedObject[] cacheObjects);

	List<string> EnumObjectList(string objectTypeName);

	void Clear(string objectTypeName);

	void Trim();

	void Trim(string objectTypeName, DateTime trimBefore);

	void Trim(DateTime trimBefore);

	uint GetItemCount(string objectTypeName);
}
