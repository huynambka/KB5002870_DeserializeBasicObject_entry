namespace Cobalt;

public static class CoauthExtensionsRequestCategoryExtensions
{
	public static AmIAloneRequest AmIAlone(this Roundtrip roundtrip)
	{
		return roundtrip.CreateRequest<AmIAloneRequest>();
	}
}
