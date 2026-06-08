namespace Microsoft.Office.Access.Server.Query;

internal abstract class QueryReferenceResolver
{
	public string Resolve(string fieldName)
	{
		string fieldName2 = CanonicalizeName(fieldName);
		return ResolveCore(fieldName2);
	}

	protected static string CanonicalizeName(string fieldName)
	{
		return fieldName.Replace('!', '.');
	}

	protected abstract string ResolveCore(string fieldName);
}
