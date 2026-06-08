using System;

namespace Microsoft.Office.Access.Server.Data;

internal interface IObjectMetaData
{
	string Name { get; }

	SchemaFields Fields { get; }

	AccessServerObjectType ObjectType { get; }

	IMSysAsoItem MSysAsoItem { get; }

	int ItemCount { get; }

	Guid ObjectGuid { get; }
}
