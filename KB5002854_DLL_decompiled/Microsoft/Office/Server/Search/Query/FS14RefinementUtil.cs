namespace Microsoft.Office.Server.Search.Query;

internal class FS14RefinementUtil
{
	internal static string GetRefinementToken(string label, string property, string value)
	{
		return new FS14Refinement(label, property, value).Token;
	}

	internal static void GetRefinementTokenData(string token, out string label, out string property, out string value)
	{
		IFS14Refinement iFS14Refinement = new FS14Refinement(token);
		label = iFS14Refinement.Name;
		property = iFS14Refinement.Field;
		value = iFS14Refinement.Value;
	}
}
