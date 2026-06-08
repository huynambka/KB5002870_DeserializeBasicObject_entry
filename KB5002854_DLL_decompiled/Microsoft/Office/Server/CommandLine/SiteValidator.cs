using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.CommandLine;

internal class SiteValidator : ParameterValidator
{
	public override string Validate(Field[] fields)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		string strFailureMessage = base.Validate(fields);
		if (strFailureMessage == null)
		{
			SPSite val = (SPSite)ValidatedValue(fields[0].Value, ref strFailureMessage);
			if (val != null)
			{
				val.Dispose();
			}
		}
		return strFailureMessage;
	}

	internal override object ValidatedValue(string strIn, ref string strFailureMessage)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		SPSite val = null;
		try
		{
			val = new SPSite(strIn);
			if (!UrlUtility.EquivalentUris(new Uri(strIn), new Uri(val.Url)))
			{
				strFailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Validator_Site_Error_InvalidSite"), new object[1] { strIn });
				return null;
			}
			return val;
		}
		catch (Exception ex)
		{
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
			ULS.SendTraceTag(929462633u, ULSCat.msoulscat_validators_cs, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Failure to get site from URL '{0}': {1}", new object[2]
			{
				strIn,
				ex.ToString()
			}));
		}
		if (val == null)
		{
			strFailureMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Validator_Site_Error_InvalidSite"), new object[1] { strIn });
		}
		return null;
	}
}
