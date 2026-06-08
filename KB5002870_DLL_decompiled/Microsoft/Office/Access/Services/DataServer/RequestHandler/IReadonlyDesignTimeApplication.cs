using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal interface IReadonlyDesignTimeApplication
{
	T GetObject<T>(int id) where T : AccessObject;

	T GetObject<T>(string name, AccessObjectType type) where T : AccessObject;

	IEnumerable<AccessObject> GetObjects();

	IEnumerable<AccessObject> GetObjectTree(int id);
}
