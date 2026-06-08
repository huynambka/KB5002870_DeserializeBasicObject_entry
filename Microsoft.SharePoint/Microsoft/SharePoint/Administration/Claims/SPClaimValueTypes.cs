using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B42 RID: 6978
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPClaimValueTypes
	{
		// Token: 0x170054D5 RID: 21717
		// (get) Token: 0x060115E9 RID: 71145 RVA: 0x006C3F73 File Offset: 0x006C2173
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

		// Token: 0x170054D6 RID: 21718
		// (get) Token: 0x060115EA RID: 71146 RVA: 0x006C3F87 File Offset: 0x006C2187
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

		// Token: 0x170054D7 RID: 21719
		// (get) Token: 0x060115EB RID: 71147 RVA: 0x006C3F9B File Offset: 0x006C219B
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

		// Token: 0x170054D8 RID: 21720
		// (get) Token: 0x060115EC RID: 71148 RVA: 0x006C3FAF File Offset: 0x006C21AF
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

		// Token: 0x170054D9 RID: 21721
		// (get) Token: 0x060115ED RID: 71149 RVA: 0x006C3FC3 File Offset: 0x006C21C3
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

		// Token: 0x170054DA RID: 21722
		// (get) Token: 0x060115EE RID: 71150 RVA: 0x006C3FD7 File Offset: 0x006C21D7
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

		// Token: 0x170054DB RID: 21723
		// (get) Token: 0x060115EF RID: 71151 RVA: 0x006C3FEB File Offset: 0x006C21EB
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

		// Token: 0x170054DC RID: 21724
		// (get) Token: 0x060115F0 RID: 71152 RVA: 0x006C3FFF File Offset: 0x006C21FF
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

		// Token: 0x170054DD RID: 21725
		// (get) Token: 0x060115F1 RID: 71153 RVA: 0x006C4013 File Offset: 0x006C2213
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

		// Token: 0x170054DE RID: 21726
		// (get) Token: 0x060115F2 RID: 71154 RVA: 0x006C4027 File Offset: 0x006C2227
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

		// Token: 0x170054DF RID: 21727
		// (get) Token: 0x060115F3 RID: 71155 RVA: 0x006C403B File Offset: 0x006C223B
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

		// Token: 0x170054E0 RID: 21728
		// (get) Token: 0x060115F4 RID: 71156 RVA: 0x006C404F File Offset: 0x006C224F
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

		// Token: 0x170054E1 RID: 21729
		// (get) Token: 0x060115F5 RID: 71157 RVA: 0x006C4063 File Offset: 0x006C2263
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

		// Token: 0x170054E2 RID: 21730
		// (get) Token: 0x060115F6 RID: 71158 RVA: 0x006C4077 File Offset: 0x006C2277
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

		// Token: 0x170054E3 RID: 21731
		// (get) Token: 0x060115F7 RID: 71159 RVA: 0x006C408B File Offset: 0x006C228B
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

		// Token: 0x170054E4 RID: 21732
		// (get) Token: 0x060115F8 RID: 71160 RVA: 0x006C409F File Offset: 0x006C229F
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

		// Token: 0x060115F9 RID: 71161 RVA: 0x006C40B4 File Offset: 0x006C22B4
		public static bool Equals(string claimValueTypeOne, string claimValueTypeTwo)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320593U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimValueTypeOne", claimValueTypeOne);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36320594U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claimValueTypeTwo", claimValueTypeTwo);
			return string.Equals(claimValueTypeOne, claimValueTypeTwo, StringComparison.Ordinal);
		}
	}
}
