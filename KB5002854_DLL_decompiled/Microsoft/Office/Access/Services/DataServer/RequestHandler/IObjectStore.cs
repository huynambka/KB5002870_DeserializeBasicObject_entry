using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal interface IObjectStore
{
	void Create(AccessObject obj);

	void Update(AccessObject obj, string newDescription, XmlNode newDefinition);

	T GetObject<T>(int id) where T : AccessObject;

	T GetObject<T>(string name, AccessObjectType type) where T : AccessObject;

	IEnumerable<AccessObject> GetObjects();

	IEnumerable<AccessObject> GetObjectTree(int id);
}
