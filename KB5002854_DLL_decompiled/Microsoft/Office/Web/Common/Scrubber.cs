namespace Microsoft.Office.Web.Common;

public static class Scrubber
{
	public static string ScrubIdIfNecessary(IdNamespace idNamespace, string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return id;
		}
		switch (idNamespace)
		{
		case IdNamespace.MsaCid:
		case IdNamespace.MsaPuid:
		case IdNamespace.OrgIdPuid:
			return id.ToLowerInvariant();
		default:
			return PiiHelper.GetPiiHash(Pii.Scrub(id));
		}
	}
}
