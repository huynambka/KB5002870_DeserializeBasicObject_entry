using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPClaimValueTypes
{
	public static string Base64Binary
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#base64Binary";
			}
			return "http://www.w3.org/2001/XMLSchema#base64Binary";
		}
	}

	public static string Boolean
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#boolean";
			}
			return "http://www.w3.org/2001/XMLSchema#boolean";
		}
	}

	public static string Date
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#date";
			}
			return "http://www.w3.org/2001/XMLSchema#date";
		}
	}

	public static string Datetime
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#dateTime";
			}
			return "http://www.w3.org/2001/XMLSchema#dateTime";
		}
	}

	public static string DaytimeDuration
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/TR/2002/WD-xquery-operators-20020816#dayTimeDuration";
			}
			return "http://www.w3.org/TR/2002/WD-xquery-operators-20020816#dayTimeDuration";
		}
	}

	public static string Double
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#double";
			}
			return "http://www.w3.org/2001/XMLSchema#double";
		}
	}

	public static string DsaKeyValue
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2000/09/xmldsig#DSAKeyValue";
			}
			return "http://www.w3.org/2000/09/xmldsig#DSAKeyValue";
		}
	}

	public static string HexBinary
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#hexBinary";
			}
			return "http://www.w3.org/2001/XMLSchema#hexBinary";
		}
	}

	public static string Integer
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#integer";
			}
			return "http://www.w3.org/2001/XMLSchema#integer";
		}
	}

	public static string KeyInfo
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2000/09/xmldsig#KeyInfo";
			}
			return "http://www.w3.org/2000/09/xmldsig#KeyInfo";
		}
	}

	public static string Rfc822Name
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "urn:oasis:names:tc:xacml:1.0:data-type:rfc822Name";
			}
			return "urn:oasis:names:tc:xacml:1.0:data-type:rfc822Name";
		}
	}

	public static string RsaKeyValue
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2000/09/xmldsig#RSAKeyValue";
			}
			return "http://www.w3.org/2000/09/xmldsig#RSAKeyValue";
		}
	}

	public static string String
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#string";
			}
			return "http://www.w3.org/2001/XMLSchema#string";
		}
	}

	public static string Time
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/2001/XMLSchema#time";
			}
			return "http://www.w3.org/2001/XMLSchema#time";
		}
	}

	public static string X500Name
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "urn:oasis:names:tc:xacml:1.0:data-type:x500Name";
			}
			return "urn:oasis:names:tc:xacml:1.0:data-type:x500Name";
		}
	}

	public static string YearMonthDuration
	{
		get
		{
			if (!SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				return "http://www.w3.org/TR/2002/WD-xquery-operators-20020816#yearMonthDuration";
			}
			return "http://www.w3.org/TR/2002/WD-xquery-operators-20020816#yearMonthDuration";
		}
	}

	public static bool Equals(string claimValueTypeOne, string claimValueTypeTwo)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320593u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimValueTypeOne", claimValueTypeOne);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320594u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimValueTypeTwo", claimValueTypeTwo);
		return string.Equals(claimValueTypeOne, claimValueTypeTwo, StringComparison.Ordinal);
	}
}
