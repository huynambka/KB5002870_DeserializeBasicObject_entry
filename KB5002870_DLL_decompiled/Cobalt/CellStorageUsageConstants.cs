using System;
using Cobalt.Base;

namespace Cobalt;

public static class CellStorageUsageConstants
{
	public static readonly ArrayGuid OneNoteCellSchemaId = new ArrayGuid(new Guid(529759412u, 45679, 17503, 185, 248, 23, 226, 1, 96, 228, 97));

	public static readonly ArrayGuid OneNoteTocCellSchemaId = new ArrayGuid(new Guid(3839622456u, 58823, 16523, 168, 161, 14, 123, 66, 30, 31, 95));

	public static readonly ArrayGuid OneNoteSimulatorCellSchemaId = new ArrayGuid(new Guid(3839622456u, 58823, 16523, 168, 161, 14, 123, 66, 30, 31, 95));

	public static readonly ArrayGuid GenericFdaSchemaId = new ArrayGuid("{0eb93394-571d-41e9-aad3-880d92d31955}");

	public static RootId OneNoteEncryptionKeyRootId => new RootId(StaticGuids.OneNoteEncryptionKeyRootId);

	public static string GetSchemaDescription(ArrayGuid schema)
	{
		if (schema == ArrayGuid.Empty)
		{
			return "None";
		}
		if (schema == GenericFdaSchemaId)
		{
			return "GenericFDA";
		}
		if (schema == OneNoteCellSchemaId)
		{
			return "OneNote";
		}
		if (schema == OneNoteTocCellSchemaId)
		{
			return "OneNote TOC";
		}
		if (schema == OneNoteSimulatorCellSchemaId)
		{
			return "OneNote Simulator";
		}
		return schema.ToString();
	}
}
