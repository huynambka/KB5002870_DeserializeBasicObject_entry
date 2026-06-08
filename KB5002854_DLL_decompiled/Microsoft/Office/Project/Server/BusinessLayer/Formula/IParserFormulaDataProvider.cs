using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal interface IParserFormulaDataProvider
{
	int GetField(int entityId, string name);

	int GetFieldType(Guid entityUid, string name);

	int GetEntityTypeFromPropId(int propId);
}
