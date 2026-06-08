using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal interface IDesignTimeApplication : IReadonlyDesignTimeApplication, IDisposable
{
	void Create(AccessObject obj);

	ObjectUpdateResult Update(AccessObject obj);

	List<ObjectUpdateResult> Update(List<AccessObject> objectsToUpdate);
}
