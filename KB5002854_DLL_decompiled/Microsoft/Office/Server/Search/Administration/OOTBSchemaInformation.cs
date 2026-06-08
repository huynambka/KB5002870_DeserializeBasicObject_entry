using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Administration;

public class OOTBSchemaInformation
{
	private static OOTBSchemaDefinitionOSS OOTBschema = new OOTBSchemaDefinitionOSS((SqlSession)null);

	public static void Dump()
	{
		OOTBschema.Dump();
	}

	internal static bool ContainsProperty(int pid)
	{
		return OOTBschema.ContainsProperty(pid);
	}
}
