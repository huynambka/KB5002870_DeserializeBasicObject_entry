using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal interface IMSysAsoItem
{
	int ID { get; }

	string Name { get; }

	AccessServerObjectType ObjectType { get; }

	string ServerObject { get; set; }

	string ServerObjectProperties { get; set; }

	UniqueList<Dependency> SupportingObjects { get; }

	Guid ObjectGuid { get; set; }

	bool IsSystemObject { get; }

	AccessServerObjectStatus ObjectStatus { get; }

	void Update();

	void Refresh();

	SPList EnsureList(SPWeb web);
}
