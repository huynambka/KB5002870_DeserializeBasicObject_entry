namespace Microsoft.SharePoint.Portal.WebControls;

internal class PortalApiCall
{
	public EHttpMethod Method;

	public string[] ParamsIn;

	public string[] ParamsOut;

	public string[] QueryStringNames;

	public string[] QueryStringValues;

	public string QueryString;

	public EPage Page;

	public ResourceFileContext RFC;

	public PortalApiCall(EHttpMethod ehttpmethod, string[] rgstrParamsIn, string[] rgstrParamsOut, string[] rgstrQueryStringNames, string[] rgstrQueryStringValues, EPage epage, ResourceFileContext rfc)
	{
		Method = ehttpmethod;
		if (rgstrParamsIn == null)
		{
			ParamsIn = new string[0];
		}
		else
		{
			ParamsIn = rgstrParamsIn;
		}
		if (rgstrParamsOut == null)
		{
			ParamsOut = new string[0];
		}
		else
		{
			ParamsOut = rgstrParamsOut;
		}
		if (rgstrQueryStringNames == null)
		{
			QueryStringNames = new string[0];
		}
		else
		{
			QueryStringNames = rgstrQueryStringNames;
		}
		if (rgstrQueryStringValues == null)
		{
			QueryStringValues = new string[0];
		}
		else
		{
			QueryStringValues = rgstrQueryStringValues;
		}
		Page = epage;
		RFC = rfc;
	}
}
