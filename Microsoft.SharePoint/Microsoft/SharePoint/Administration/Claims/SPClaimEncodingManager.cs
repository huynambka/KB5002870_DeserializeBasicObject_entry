using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IdentityModel.Claims;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B11 RID: 6929
	[Guid("8990FD20-76A5-486d-84B1-489D58B820D9")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPClaimEncodingManager : SPPersistedObject, IBackupRestore
	{
		// Token: 0x06011393 RID: 70547 RVA: 0x006AEFAC File Offset: 0x006AD1AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPClaimEncodingManager()
		{
		}

		// Token: 0x06011394 RID: 70548 RVA: 0x006AEFB4 File Offset: 0x006AD1B4
		internal SPClaimEncodingManager(SPPersistedObject parent)
			: base("ClaimEncodingManager", parent)
		{
			this.m_ClaimTypeEncoding = new SPClaimEncodingManager.ClaimsTypeEncoding(true);
			this.m_ClaimValueTypeEncoding = new SPClaimEncodingManager.ClaimsValueTypeEncoding(true);
		}

		// Token: 0x06011395 RID: 70549 RVA: 0x006AEFDC File Offset: 0x006AD1DC
		private static bool IsClaimValueEncodable(string claimValue, int maxLength)
		{
			bool flag = true;
			if (SPClaimEncodingManager.Encoding.EncodeForFormsClaimsSafety(claimValue).Length > maxLength)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011396 RID: 70550 RVA: 0x006AEFFC File Offset: 0x006AD1FC
		private static string EncodeClaimValue(string claimValue, int maxLength)
		{
			string text = SPClaimEncodingManager.Encoding.EncodeForFormsClaimsSafety(claimValue);
			if (text.Length > maxLength)
			{
				throw new ArgumentException(null, "claimValue");
			}
			return text;
		}

		// Token: 0x06011397 RID: 70551 RVA: 0x006AF028 File Offset: 0x006AD228
		private static bool TryEncodeClaimValue(string claimValue, int maxLength, out string encodedClaimValue)
		{
			bool flag = false;
			encodedClaimValue = null;
			try
			{
				if (claimValue == null)
				{
					flag = false;
				}
				else
				{
					encodedClaimValue = SPClaimEncodingManager.Encoding.EncodeForFormsClaimsSafety(claimValue);
					if (encodedClaimValue.Length > maxLength)
					{
						encodedClaimValue = null;
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06011398 RID: 70552 RVA: 0x006AF074 File Offset: 0x006AD274
		private static string DecodeClaimValue(string encodedValue)
		{
			return SPClaimEncodingManager.Encoding.DecodeForFormsClaimsSafety(encodedValue);
		}

		// Token: 0x06011399 RID: 70553 RVA: 0x006AF08C File Offset: 0x006AD28C
		private static bool IsOriginalIssuerEncodable(string originalIssuer)
		{
			return SPOriginalIssuers.IsValidIssuer(originalIssuer);
		}

		// Token: 0x0601139A RID: 70554 RVA: 0x006AF0A4 File Offset: 0x006AD2A4
		private static void EncodeOriginalIssuer(string originalIssuer, out char originalIssuerIndex, out string originalIssuerEncoded)
		{
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(originalIssuer);
			originalIssuerEncoded = string.Empty;
			SPOriginalIssuerType sporiginalIssuerType = issuerType;
			if (sporiginalIssuerType != SPOriginalIssuerType.ClaimProvider && sporiginalIssuerType != SPOriginalIssuerType.Forms)
			{
				switch (sporiginalIssuerType)
				{
				case SPOriginalIssuerType.SecurityTokenService:
				case SPOriginalIssuerType.Windows:
					originalIssuerEncoded = string.Empty;
					goto IL_0058;
				case SPOriginalIssuerType.TrustedProvider:
					goto IL_0042;
				}
				throw new ArgumentException(null, "originalIssuer");
			}
			IL_0042:
			originalIssuerEncoded = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer);
			IL_0058:
			originalIssuerIndex = (char)issuerType;
		}

		// Token: 0x0601139B RID: 70555 RVA: 0x006AF110 File Offset: 0x006AD310
		private static bool TryEncodeOriginalIssuer(string originalIssuer, out char originalIssuerIndex, out string originalIssuerEncoded)
		{
			bool flag = false;
			originalIssuerEncoded = string.Empty;
			originalIssuerIndex = ' ';
			try
			{
				if (string.IsNullOrEmpty(originalIssuer))
				{
					flag = false;
				}
				else
				{
					SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(originalIssuer);
					originalIssuerEncoded = string.Empty;
					SPOriginalIssuerType sporiginalIssuerType = issuerType;
					if (sporiginalIssuerType != SPOriginalIssuerType.ClaimProvider && sporiginalIssuerType != SPOriginalIssuerType.Forms)
					{
						switch (sporiginalIssuerType)
						{
						case SPOriginalIssuerType.SecurityTokenService:
						case SPOriginalIssuerType.Windows:
							originalIssuerEncoded = string.Empty;
							originalIssuerIndex = (char)issuerType;
							flag = true;
							goto IL_0073;
						case SPOriginalIssuerType.TrustedProvider:
							goto IL_0061;
						}
						flag = false;
						goto IL_0073;
					}
					IL_0061:
					originalIssuerEncoded = SPOriginalIssuers.GetIssuerIdentifier(originalIssuer);
					originalIssuerIndex = (char)issuerType;
					flag = true;
				}
				IL_0073:;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601139C RID: 70556 RVA: 0x006AF1A8 File Offset: 0x006AD3A8
		private static string DecodeOriginalIssuer(char originalIssuerIndex, string originalIssuerEncoded)
		{
			return SPOriginalIssuers.Format((SPOriginalIssuerType)originalIssuerIndex, originalIssuerEncoded);
		}

		// Token: 0x0601139D RID: 70557 RVA: 0x006AF1B4 File Offset: 0x006AD3B4
		private static SPClaimEncodingManager GetCurrentEncodingManager()
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPSecurityTokenService local2 = SPSecurityTokenService.Local;
			if (null == local2)
			{
				throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject", new object[0]));
			}
			SPClaimEncodingManager spclaimEncodingManager = local.GetObject("ClaimEncodingManager", local2.Id, typeof(SPClaimEncodingManager)) as SPClaimEncodingManager;
			if (null == spclaimEncodingManager)
			{
				throw new InvalidOperationException(SPResource.GetString("NoClaimEncodingManagerObject", new object[0]));
			}
			return spclaimEncodingManager;
		}

		// Token: 0x17005448 RID: 21576
		// (get) Token: 0x0601139E RID: 70558 RVA: 0x006AF24C File Offset: 0x006AD44C
		public static SPClaimEncodingManager Local
		{
			get
			{
				SPClaimEncodingManager currentEncodingManager = SPClaimEncodingManager.s_LocalInstance;
				if (null == currentEncodingManager)
				{
					currentEncodingManager = SPClaimEncodingManager.GetCurrentEncodingManager();
					SPClaimEncodingManager.s_LocalInstance = currentEncodingManager;
				}
				return currentEncodingManager;
			}
		}

		// Token: 0x0601139F RID: 70559 RVA: 0x006AF278 File Offset: 0x006AD478
		public static IEnumerable<KeyValuePair<char, string>> GetClaimTypeEncodings()
		{
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			return local.ClaimsTypeEncodingObject.GetEncodings();
		}

		// Token: 0x060113A0 RID: 70560 RVA: 0x006AF298 File Offset: 0x006AD498
		public static void AddEncodingForClaimType(char encodingCharacter, string claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (string.IsNullOrEmpty(claimType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "claimType");
			}
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			local.ClaimsTypeEncodingObject.AddEncodingForClaimType(encodingCharacter, claimType);
		}

		// Token: 0x060113A1 RID: 70561 RVA: 0x006AF2EC File Offset: 0x006AD4EC
		public static char GetEncodingForClaimType(string claimType)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (string.IsNullOrEmpty(claimType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "claimType");
			}
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			int num = local.ClaimsTypeEncodingObject.EncodeValue(claimType);
			if (-1 == num)
			{
				throw new ArgumentException(null, "claimType");
			}
			return (char)num;
		}

		// Token: 0x060113A2 RID: 70562 RVA: 0x006AF354 File Offset: 0x006AD554
		public static string GetClaimTypeForEncoding(char encodingValue)
		{
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			return local.ClaimsTypeEncodingObject.DecodeValue((int)encodingValue);
		}

		// Token: 0x060113A3 RID: 70563 RVA: 0x006AF378 File Offset: 0x006AD578
		public static bool IsClaimEncodable(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPClaimEncodingManager.IsClaimEncodable(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x060113A4 RID: 70564 RVA: 0x006AF3B4 File Offset: 0x006AD5B4
		public static bool IsClaimEncodable(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			bool flag;
			if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType))
			{
				flag = false;
			}
			else if (SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claimType))
			{
				flag = false;
			}
			else if (SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, claimType))
			{
				flag = false;
			}
			else if (-1 == local.ClaimsTypeEncodingObject.EncodeValue(claimType) || -1 == local.ClaimsValueTypeEncodingObject.EncodeValue(claimValueType) || !SPClaimEncodingManager.IsOriginalIssuerEncodable(claimOriginalIssuer))
			{
				flag = false;
			}
			else
			{
				char c;
				string text;
				SPClaimEncodingManager.EncodeOriginalIssuer(claimOriginalIssuer, out c, out text);
				int num = SPClaimEncodingManager.CalculateMaximumEncodedClaimValueSize(c, text);
				flag = SPClaimEncodingManager.IsClaimValueEncodable(claimValue, num);
			}
			return flag;
		}

		// Token: 0x060113A5 RID: 70565 RVA: 0x006AF47C File Offset: 0x006AD67C
		public static string EncodeClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPClaimEncodingManager.EncodeClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x060113A6 RID: 70566 RVA: 0x006AF4B8 File Offset: 0x006AD6B8
		public static string EncodeClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType))
			{
				throw new ArgumentException(null, "claimType");
			}
			if (SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claimType))
			{
				throw new ArgumentException(null, "claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			string text;
			if (SPClaimProviderManager.IsIdentityClaim(claimType, claimOriginalIssuer))
			{
				text = SPClaimEncodingManager.ConvertClaimToMembership(claimType, claimValue, claimValueType, claimOriginalIssuer);
			}
			else
			{
				text = SPClaimEncodingManager.ConvertClaimToRole(claimType, claimValue, claimValueType, claimOriginalIssuer);
			}
			return text;
		}

		// Token: 0x060113A7 RID: 70567 RVA: 0x006AF554 File Offset: 0x006AD754
		public static SPClaim DecodeClaim(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!SPClaimEncodingManager.IsEncodedClaim(value))
			{
				throw new ArgumentException(null, "value");
			}
			string accountName = SPUtility.GetAccountName(value);
			return SPClaimEncodingManager.DecodeClaimFromFormsSuffix(accountName);
		}

		// Token: 0x060113A8 RID: 70568 RVA: 0x006AF594 File Offset: 0x006AD794
		public static string EncodeClaimIntoFormsSuffix(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			int num;
			if (-1 == (num = local.ClaimsTypeEncodingObject.EncodeValue(claimType)))
			{
				throw new ArgumentException(null, "claimType: " + claimType);
			}
			int num2;
			if (-1 == (num2 = local.ClaimsValueTypeEncodingObject.EncodeValue(claimValueType)))
			{
				throw new ArgumentException(null, "claimValueType: " + claimValueType);
			}
			int num3 = 48;
			char c = '0';
			string text = null;
			SPClaimEncodingManager.EncodeOriginalIssuer(claimOriginalIssuer, out c, out text);
			int num4 = SPClaimEncodingManager.CalculateMaximumEncodedClaimValueSize(c, text);
			string text2 = SPClaimEncodingManager.EncodeClaimValue(claimValue, num4);
			StringBuilder stringBuilder = new StringBuilder("");
			stringBuilder.Append((char)num3);
			stringBuilder.Append((char)num);
			stringBuilder.Append((char)num2);
			stringBuilder.Append(c);
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append('|');
				stringBuilder.Append(text);
			}
			stringBuilder.Append('|');
			stringBuilder.Append(text2);
			string text3 = stringBuilder.ToString();
			return text3.ToLowerInvariant();
		}

		// Token: 0x060113A9 RID: 70569 RVA: 0x006AF6CC File Offset: 0x006AD8CC
		public bool TryToEncodeClaimIntoFormsSuffix(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer, out string encodeClaimIntoFormsSuffix)
		{
			bool flag = false;
			encodeClaimIntoFormsSuffix = null;
			try
			{
				if (claimType == null)
				{
					flag = false;
				}
				else if (claimValue == null)
				{
					flag = false;
				}
				else if (claimValueType == null)
				{
					flag = false;
				}
				else if (claimOriginalIssuer == null)
				{
					flag = false;
				}
				else if (SPClaimTypes.Equals(SPClaimTypes.UserIdentifier, claimType) || SPClaimTypes.Equals("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name", claimType) || SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, claimType))
				{
					flag = false;
				}
				else
				{
					int num = this.ClaimsTypeEncodingObject.EncodeValue(claimType);
					int num2 = this.ClaimsValueTypeEncodingObject.EncodeValue(claimValueType);
					char c = '0';
					string text = null;
					if (-1 == num || -1 == num2)
					{
						flag = false;
					}
					else if (!SPClaimEncodingManager.TryEncodeOriginalIssuer(claimOriginalIssuer, out c, out text))
					{
						flag = false;
					}
					else
					{
						int num3 = 48;
						int num4 = SPClaimEncodingManager.CalculateMaximumEncodedClaimValueSize(c, text);
						string text2 = null;
						if (!SPClaimEncodingManager.TryEncodeClaimValue(claimValue, num4, out text2))
						{
							flag = false;
						}
						else
						{
							StringBuilder stringBuilder = new StringBuilder("");
							stringBuilder.Append((char)num3);
							stringBuilder.Append((char)num);
							stringBuilder.Append((char)num2);
							stringBuilder.Append(c);
							if (!string.IsNullOrEmpty(text))
							{
								stringBuilder.Append('|');
								stringBuilder.Append(text);
							}
							stringBuilder.Append('|');
							stringBuilder.Append(text2);
							encodeClaimIntoFormsSuffix = stringBuilder.ToString();
							encodeClaimIntoFormsSuffix = encodeClaimIntoFormsSuffix.ToLowerInvariant();
							flag = true;
						}
					}
				}
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060113AA RID: 70570 RVA: 0x006AF83C File Offset: 0x006ADA3C
		internal static bool IsFormsEncodedClaimSafeCharacter(char character)
		{
			bool flag = SPClaim.IsClaimXmlSafeCharacter(character);
			if (flag && (character == ':' || character == ',' || character == ';' || character == '|' || char.IsControl(character)))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x17005449 RID: 21577
		// (get) Token: 0x060113AB RID: 70571 RVA: 0x006AF872 File Offset: 0x006ADA72
		private SPClaimEncodingManager.ClaimsTypeEncoding ClaimsTypeEncodingObject
		{
			get
			{
				return this.m_ClaimTypeEncoding;
			}
		}

		// Token: 0x1700544A RID: 21578
		// (get) Token: 0x060113AC RID: 70572 RVA: 0x006AF87A File Offset: 0x006ADA7A
		private SPClaimEncodingManager.ClaimsValueTypeEncoding ClaimsValueTypeEncodingObject
		{
			get
			{
				return this.m_ClaimValueTypeEncoding;
			}
		}

		// Token: 0x060113AD RID: 70573 RVA: 0x006AF884 File Offset: 0x006ADA84
		public static bool IsEncodedClaim(string value)
		{
			bool flag = true;
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			string providerName = SPUtility.GetProviderName(value);
			if (!string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase) && !string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			else
			{
				string accountName = SPUtility.GetAccountName(value);
				if (string.IsNullOrEmpty(accountName))
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x060113AE RID: 70574 RVA: 0x006AF8DC File Offset: 0x006ADADC
		internal static bool IsEncodedClaimUser(string value)
		{
			bool flag = false;
			string providerName = SPUtility.GetProviderName(value);
			if (string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060113AF RID: 70575 RVA: 0x006AF904 File Offset: 0x006ADB04
		internal static bool IsEncodedClaimNonUser(string value)
		{
			bool flag;
			if (value == null)
			{
				flag = false;
			}
			else
			{
				string providerName = SPUtility.GetProviderName(value);
				if (!string.Equals(providerName, "c", StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
				}
				else
				{
					string accountName = SPUtility.GetAccountName(value);
					flag = !string.IsNullOrEmpty(accountName);
				}
			}
			return flag;
		}

		// Token: 0x060113B0 RID: 70576 RVA: 0x006AF94C File Offset: 0x006ADB4C
		public static SPClaim DecodeClaimFromFormsSuffix(string encodedValue)
		{
			if (encodedValue == null)
			{
				throw new ArgumentNullException("encodedValue");
			}
			if (encodedValue.Length < 6)
			{
				throw new ArgumentException(null, "encodedValue");
			}
			if (encodedValue[4] != '|')
			{
				throw new ArgumentException(null, "encodedValue");
			}
			string text = encodedValue.Substring(5);
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(null, "encodedValue");
			}
			int num = text.IndexOf('|');
			string text2 = null;
			string text3 = text;
			if (num != -1)
			{
				text2 = text.Substring(0, num);
				text3 = text.Substring(num + 1);
			}
			else if (encodedValue[3] != 'w' && encodedValue[3] != 's')
			{
				throw new ArgumentException(null, "encodedValue");
			}
			SPClaimEncodingManager local = SPClaimEncodingManager.Local;
			string text4 = local.ClaimsTypeEncodingObject.DecodeValue((int)encodedValue[1]);
			string text5 = local.ClaimsValueTypeEncodingObject.DecodeValue((int)encodedValue[2]);
			string text6 = SPClaimEncodingManager.DecodeOriginalIssuer(encodedValue[3], text2);
			string text7 = SPClaimEncodingManager.DecodeClaimValue(text3);
			return new SPClaim(text4, text7, text5, text6);
		}

		// Token: 0x060113B1 RID: 70577 RVA: 0x006AFA4C File Offset: 0x006ADC4C
		public static bool TryDecodeClaimFromFormsSuffix(string encodedValue, out SPClaim decodedClaim)
		{
			bool flag = false;
			decodedClaim = null;
			try
			{
				if (encodedValue == null)
				{
					return flag;
				}
				if (encodedValue.Length < 6)
				{
					return flag;
				}
				if (encodedValue[4] != '|')
				{
					return flag;
				}
				string text = encodedValue.Substring(5);
				if (string.IsNullOrEmpty(text))
				{
					return flag;
				}
				int num = text.IndexOf('|');
				string text2 = null;
				string text3 = text;
				if (num != -1)
				{
					text2 = text.Substring(0, num);
					text3 = text.Substring(num + 1);
				}
				else if (encodedValue[3] != 'w' && encodedValue[3] != 's')
				{
					return flag;
				}
				SPClaimEncodingManager local = SPClaimEncodingManager.Local;
				string text4 = local.ClaimsTypeEncodingObject.DecodeValue((int)encodedValue[1]);
				string text5 = local.ClaimsValueTypeEncodingObject.DecodeValue((int)encodedValue[2]);
				string text6 = SPClaimEncodingManager.DecodeOriginalIssuer(encodedValue[3], text2);
				string text7 = SPClaimEncodingManager.DecodeClaimValue(text3);
				decodedClaim = new SPClaim(text4, text7, text5, text6);
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				decodedClaim = null;
				ULS.SendTraceTag(25031184U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Exception in TryDecodeClaimFromFormsSuffix. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x060113B2 RID: 70578 RVA: 0x006AFB8C File Offset: 0x006ADD8C
		public static string ConvertClaimToMembership(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			string text = null;
			string text2 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer);
			if (text2 != null)
			{
				text = SPUtility.FormatAccountName("i", text2);
			}
			return text;
		}

		// Token: 0x060113B3 RID: 70579 RVA: 0x006AFBB8 File Offset: 0x006ADDB8
		public static string ConvertClaimToRole(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			string text = null;
			string text2 = SPClaimEncodingManager.EncodeClaimIntoFormsSuffix(claimType, claimValue, claimValueType, claimOriginalIssuer);
			if (text2 != null)
			{
				text = SPUtility.FormatAccountName("c", text2);
			}
			return text;
		}

		// Token: 0x060113B4 RID: 70580 RVA: 0x006AFBE4 File Offset: 0x006ADDE4
		public static int CalculateMaximumEncodedClaimValueSize(char claimOriginalIssuerIndex, string claimOriginalIssuerEncoded)
		{
			int num = 2;
			if ('w' == claimOriginalIssuerIndex || 's' == claimOriginalIssuerIndex)
			{
				num = 1;
			}
			return 494 - num - claimOriginalIssuerEncoded.Length;
		}

		// Token: 0x060113B5 RID: 70581 RVA: 0x006AFC0D File Offset: 0x006ADE0D
		public void Refresh(SPClaimProviderManager claimProviderManager)
		{
			this.m_ClaimTypeEncoding.Refresh(claimProviderManager);
			this.m_ClaimValueTypeEncoding.Refresh(claimProviderManager);
			this.Update();
		}

		// Token: 0x060113B6 RID: 70582 RVA: 0x006AFC30 File Offset: 0x006ADE30
		internal bool RefreshWithoutUpdate(SPClaimProviderManager claimProviderManager)
		{
			return this.m_ClaimTypeEncoding.Refresh(claimProviderManager) || this.m_ClaimValueTypeEncoding.Refresh(claimProviderManager);
		}

		// Token: 0x060113B7 RID: 70583 RVA: 0x006AFC5C File Offset: 0x006ADE5C
		internal bool Initialize()
		{
			return this.m_ClaimTypeEncoding.Initialize() || this.m_ClaimValueTypeEncoding.Initialize();
		}

		// Token: 0x060113B8 RID: 70584 RVA: 0x006AFC88 File Offset: 0x006ADE88
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", SPResource.GetString("ClaimEncodingManagerTypeName", new object[0]));
			spbackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
		}

		// Token: 0x1700544B RID: 21579
		// (get) Token: 0x060113B9 RID: 70585 RVA: 0x006AFCD2 File Offset: 0x006ADED2
		bool IBackupRestore.CanRenameOnRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x1700544C RID: 21580
		// (get) Token: 0x060113BA RID: 70586 RVA: 0x006AFCD5 File Offset: 0x006ADED5
		// (set) Token: 0x060113BB RID: 70587 RVA: 0x006AFCD8 File Offset: 0x006ADED8
		bool IBackupRestore.CanSelectForBackup
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
			}
		}

		// Token: 0x1700544D RID: 21581
		// (get) Token: 0x060113BC RID: 70588 RVA: 0x006AFCDA File Offset: 0x006ADEDA
		// (set) Token: 0x060113BD RID: 70589 RVA: 0x006AFCDD File Offset: 0x006ADEDD
		bool IBackupRestore.CanSelectForRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
			}
		}

		// Token: 0x1700544E RID: 21582
		// (get) Token: 0x060113BE RID: 70590 RVA: 0x006AFCDF File Offset: 0x006ADEDF
		ulong IBackupRestore.DiskSizeRequired
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x1700544F RID: 21583
		// (get) Token: 0x060113BF RID: 70591 RVA: 0x006AFCE3 File Offset: 0x006ADEE3
		// (set) Token: 0x060113C0 RID: 70592 RVA: 0x006AFCEB File Offset: 0x006ADEEB
		Guid IBackupRestore.Id
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return base.Id;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
				base.Id = value;
			}
		}

		// Token: 0x17005450 RID: 21584
		// (get) Token: 0x060113C1 RID: 70593 RVA: 0x006AFCF4 File Offset: 0x006ADEF4
		// (set) Token: 0x060113C2 RID: 70594 RVA: 0x006AFCFC File Offset: 0x006ADEFC
		string IBackupRestore.Name
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return this.Name;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x060113C3 RID: 70595 RVA: 0x006AFD05 File Offset: 0x006ADF05
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x060113C4 RID: 70596 RVA: 0x006AFD08 File Offset: 0x006ADF08
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x060113C5 RID: 70597 RVA: 0x006AFD0B File Offset: 0x006ADF0B
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x060113C6 RID: 70598 RVA: 0x006AFD0E File Offset: 0x006ADF0E
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x060113C7 RID: 70599 RVA: 0x006AFD11 File Offset: 0x006ADF11
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x060113C8 RID: 70600 RVA: 0x006AFD14 File Offset: 0x006ADF14
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
		{
			args.CurrentProgress = 50;
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			SPClaimEncodingManager spclaimEncodingManager = args.Self.IBackupRestore as SPClaimEncodingManager;
			SPClaimEncodingManager local2 = SPClaimEncodingManager.Local;
			bool flag = true;
			if (local2 == null)
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsEncodingManagerNotFound", new object[0]));
				args.ChangePersistedObjectParentId(local.Id);
				spclaimEncodingManager.Update();
			}
			else
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("ClaimsBRClaimsEncodingManagerFoundAndOverwritten", new object[0]));
				args.MergeSPPersistedObjectState(local2);
				local2.Update();
			}
			args.CurrentProgress = 100;
			return flag;
		}

		// Token: 0x060113C9 RID: 70601 RVA: 0x006AFDC8 File Offset: 0x006ADFC8
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x0400B6D8 RID: 46808
		internal const string ObjectName = "ClaimEncodingManager";

		// Token: 0x0400B6D9 RID: 46809
		private const char ClaimEncodingSeperator = '|';

		// Token: 0x0400B6DA RID: 46810
		private const int MaxEncodedClaimSize = 500;

		// Token: 0x0400B6DB RID: 46811
		[Persisted]
		private SPClaimEncodingManager.ClaimsTypeEncoding m_ClaimTypeEncoding;

		// Token: 0x0400B6DC RID: 46812
		[Persisted]
		private SPClaimEncodingManager.ClaimsValueTypeEncoding m_ClaimValueTypeEncoding;

		// Token: 0x0400B6DD RID: 46813
		private static SPClaimEncodingManager s_LocalInstance;

		// Token: 0x02001B12 RID: 6930
		internal abstract class Encoding : SPAutoSerializingObject
		{
			// Token: 0x060113CB RID: 70603 RVA: 0x006AFDCD File Offset: 0x006ADFCD
			public Encoding()
			{
				this.m_ReverseEncodingScheme = new Dictionary<string, int>();
				this.m_ShadowEncodingScheme = this.m_ShadowEncodingScheme ?? new Dictionary<int, string>();
			}

			// Token: 0x060113CC RID: 70604 RVA: 0x006AFDF5 File Offset: 0x006ADFF5
			protected internal Encoding(bool initialize)
			{
				this.m_EncodingScheme = new Hashtable();
				this.m_ReverseEncodingScheme = new Dictionary<string, int>();
				this.m_ShadowEncodingScheme = new Dictionary<int, string>();
				this.m_NextIndex = 500;
				if (initialize)
				{
					this.Initialize();
				}
			}

			// Token: 0x060113CD RID: 70605 RVA: 0x006AFE34 File Offset: 0x006AE034
			protected override void OnDeserialization()
			{
				foreach (object obj in this.m_EncodingScheme)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					int num = (int)dictionaryEntry.Key;
					string text = (string)dictionaryEntry.Value;
					this.m_ShadowEncodingScheme[num] = text;
					this.m_ReverseEncodingScheme[text] = num;
				}
			}

			// Token: 0x060113CE RID: 70606 RVA: 0x006AFEC0 File Offset: 0x006AE0C0
			private int GetNextSafeIndex()
			{
				this.m_NextIndex = this.GenerateNextSafeIndex(this.m_NextIndex);
				return this.m_NextIndex;
			}

			// Token: 0x060113CF RID: 70607 RVA: 0x006AFEDC File Offset: 0x006AE0DC
			private int GenerateNextSafeIndex(int index)
			{
				int num = 0;
				num = SPClaimEncodingManager.Encoding.GenerateNextSafeIndexWithRangeCheck(index, num);
				char c = (char)num;
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					if (c == ':' || c == ',' || c == ';' || c == '|' || char.IsWhiteSpace(c) || char.IsUpper(c) || this.m_ShadowEncodingScheme.ContainsKey(num))
					{
						num = this.GenerateNextSafeIndex(num);
					}
				}
				else if (c == ':' || c == ',' || c == ';' || c == '|' || char.IsWhiteSpace(c) || char.IsUpper(c) || this.m_EncodingScheme.ContainsKey(num))
				{
					num = this.GenerateNextSafeIndex(num);
				}
				return num;
			}

			// Token: 0x060113D0 RID: 70608 RVA: 0x006AFF88 File Offset: 0x006AE188
			private static int GenerateNextSafeIndexWithRangeCheck(int index, int result)
			{
				if (index < 32)
				{
					if (index < 9)
					{
						result = 9;
					}
					else if (9 <= index)
					{
						result = 32;
					}
				}
				else if (32 <= index && index < 55295)
				{
					result = index + 1;
				}
				else if (55295 <= index && index < 57343)
				{
					result = 57344;
				}
				else if (57344 <= index && index < 65533)
				{
					result = index + 1;
				}
				else if (65533 <= index && index < 65536)
				{
					result = 65536;
				}
				else if (65536 <= index && index < 1114111)
				{
					result = index + 1;
				}
				else
				{
					result = -1;
				}
				return result;
			}

			// Token: 0x060113D1 RID: 70609 RVA: 0x006B002C File Offset: 0x006AE22C
			protected bool IsValueInScheme(string value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentException(null, "value");
				}
				bool flag;
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					flag = this.m_ShadowEncodingScheme.ContainsValue(value);
				}
				else
				{
					flag = this.m_EncodingScheme.ContainsValue(value);
				}
				return flag;
			}

			// Token: 0x060113D2 RID: 70610 RVA: 0x006B0090 File Offset: 0x006AE290
			protected bool IsKeyInScheme(int key)
			{
				bool flag;
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					flag = this.m_ShadowEncodingScheme.ContainsKey(key);
				}
				else
				{
					flag = this.m_EncodingScheme.ContainsKey(key);
				}
				return flag;
			}

			// Token: 0x060113D3 RID: 70611 RVA: 0x006B00D8 File Offset: 0x006AE2D8
			protected bool IsValidKey(int key)
			{
				bool flag = false;
				if (key < 500)
				{
					flag = false;
				}
				else
				{
					int num = this.GenerateNextSafeIndex(key - 1);
					if (num == key)
					{
						flag = true;
					}
				}
				return flag;
			}

			// Token: 0x060113D4 RID: 70612 RVA: 0x006B0104 File Offset: 0x006AE304
			protected bool AddValueToScheme(string value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				bool flag = false;
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					if (!this.m_ShadowEncodingScheme.ContainsValue(value))
					{
						int nextSafeIndex = this.GetNextSafeIndex();
						this.m_EncodingScheme[nextSafeIndex] = value;
						this.m_ShadowEncodingScheme[nextSafeIndex] = value;
						flag = true;
					}
				}
				else if (!this.m_EncodingScheme.ContainsValue(value))
				{
					int nextSafeIndex2 = this.GetNextSafeIndex();
					this.m_EncodingScheme[nextSafeIndex2] = value;
					flag = true;
				}
				return flag;
			}

			// Token: 0x060113D5 RID: 70613 RVA: 0x006B019C File Offset: 0x006AE39C
			protected bool AddValueToScheme(int key, string value)
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					string text;
					if (this.m_ShadowEncodingScheme.TryGetValue(key, out text) && !string.IsNullOrEmpty(text) && string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					if (this.m_ShadowEncodingScheme.ContainsKey(key))
					{
						throw new ArgumentException(null, "key");
					}
					if (this.m_ShadowEncodingScheme.ContainsValue(value))
					{
						throw new ArgumentException(null, "value");
					}
					this.m_EncodingScheme[key] = value;
					this.m_ShadowEncodingScheme[key] = value;
					return true;
				}
				else
				{
					if (this.m_EncodingScheme.ContainsKey(key))
					{
						string text2 = this.m_EncodingScheme[key] as string;
						if (!string.IsNullOrEmpty(text2) && string.Equals(value, text2, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
					if (this.m_EncodingScheme.ContainsKey(key))
					{
						throw new ArgumentException(null, "key");
					}
					if (this.m_EncodingScheme.ContainsValue(value))
					{
						throw new ArgumentException(null, "value");
					}
					this.m_EncodingScheme[key] = value;
					return true;
				}
			}

			// Token: 0x060113D6 RID: 70614 RVA: 0x006B02D0 File Offset: 0x006AE4D0
			public static string DecodeForFormsClaimsSafety(string input)
			{
				if (input == null)
				{
					throw new ArgumentNullException("input");
				}
				if (SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					string text = input.Replace("%2C", ",");
					text = text.Replace("%2c", ",");
					text = text.Replace("%3A", ":");
					text = text.Replace("%3a", ":");
					text = text.Replace("%3B", ";");
					text = text.Replace("%3b", ";");
					text = text.Replace("%0A", "\n");
					text = text.Replace("%0a", "\n");
					text = text.Replace("%0D", "\r");
					text = text.Replace("%0d", "\r");
					text = text.Replace("%7C", new string(new char[] { '|' }));
					text = text.Replace("%7c", new string(new char[] { '|' }));
					return text.Replace("%25", "%");
				}
				if (!input.Contains("%"))
				{
					return input;
				}
				StringBuilder stringBuilder = new StringBuilder(input);
				stringBuilder = stringBuilder.Replace("%2C", ",");
				stringBuilder = stringBuilder.Replace("%2c", ",");
				stringBuilder = stringBuilder.Replace("%3A", ":");
				stringBuilder = stringBuilder.Replace("%3a", ":");
				stringBuilder = stringBuilder.Replace("%3B", ";");
				stringBuilder = stringBuilder.Replace("%3b", ";");
				stringBuilder = stringBuilder.Replace("%0A", "\n");
				stringBuilder = stringBuilder.Replace("%0a", "\n");
				stringBuilder = stringBuilder.Replace("%0D", "\r");
				stringBuilder = stringBuilder.Replace("%0d", "\r");
				stringBuilder = stringBuilder.Replace("%7C", new string(new char[] { '|' }));
				stringBuilder = stringBuilder.Replace("%7c", new string(new char[] { '|' }));
				stringBuilder = stringBuilder.Replace("%25", "%");
				return stringBuilder.ToString();
			}

			// Token: 0x060113D7 RID: 70615 RVA: 0x006B0518 File Offset: 0x006AE718
			public static string EncodeForFormsClaimsSafety(string input)
			{
				if (input == null)
				{
					throw new ArgumentNullException("input");
				}
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					StringBuilder stringBuilder = new StringBuilder(input);
					stringBuilder = stringBuilder.Replace("%", "%25");
					stringBuilder = stringBuilder.Replace(",", "%2C");
					stringBuilder = stringBuilder.Replace(":", "%3A");
					stringBuilder = stringBuilder.Replace(";", "%3B");
					stringBuilder = stringBuilder.Replace("\n", "%0A");
					stringBuilder = stringBuilder.Replace("\r", "%0D");
					stringBuilder = stringBuilder.Replace(new string(new char[] { '|' }), "%7C");
					return stringBuilder.ToString();
				}
				string text = input.Replace("%", "%25");
				text = text.Replace(",", "%2C");
				text = text.Replace(":", "%3A");
				text = text.Replace(";", "%3B");
				text = text.Replace("\n", "%0A");
				text = text.Replace("\r", "%0D");
				return text.Replace(new string(new char[] { '|' }), "%7C");
			}

			// Token: 0x060113D8 RID: 70616 RVA: 0x006B0668 File Offset: 0x006AE868
			public virtual bool Initialize()
			{
				bool flag;
				if (!this.m_Initialized)
				{
					this.m_Initialized = true;
					flag = true;
				}
				else
				{
					flag = false;
				}
				return flag;
			}

			// Token: 0x060113D9 RID: 70617
			public abstract bool Refresh(SPClaimProviderManager manager);

			// Token: 0x060113DA RID: 70618 RVA: 0x006B0690 File Offset: 0x006AE890
			public virtual int EncodeValue(string value)
			{
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					int num;
					if (!this.m_ReverseEncodingScheme.TryGetValue(value, out num))
					{
						num = -1;
					}
					return num;
				}
				int num2 = -1;
				if (this.m_ReverseEncodingScheme.ContainsKey(value))
				{
					num2 = this.m_ReverseEncodingScheme[value];
				}
				return num2;
			}

			// Token: 0x060113DB RID: 70619 RVA: 0x006B06E8 File Offset: 0x006AE8E8
			public virtual string DecodeValue(int encodedValue)
			{
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					string text;
					if (!this.m_ShadowEncodingScheme.TryGetValue(encodedValue, out text))
					{
						throw new ArgumentException(null, "encodedValue");
					}
					return text;
				}
				else
				{
					if (!this.m_EncodingScheme.ContainsKey(encodedValue))
					{
						throw new ArgumentException(null, "encodedValue");
					}
					return (string)this.m_EncodingScheme[encodedValue];
				}
			}

			// Token: 0x060113DC RID: 70620 RVA: 0x006B0A68 File Offset: 0x006AEC68
			public IEnumerable<KeyValuePair<char, string>> GetEncodings()
			{
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.Encoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					foreach (KeyValuePair<int, string> entry in this.m_ShadowEncodingScheme)
					{
						KeyValuePair<int, string> keyValuePair = entry;
						char charValue = (char)keyValuePair.Key;
						char c = charValue;
						KeyValuePair<int, string> keyValuePair2 = entry;
						KeyValuePair<char, string> result = new KeyValuePair<char, string>(c, keyValuePair2.Value);
						yield return result;
					}
				}
				else
				{
					foreach (object obj in this.m_EncodingScheme)
					{
						DictionaryEntry entry2 = (DictionaryEntry)obj;
						DictionaryEntry dictionaryEntry = entry2;
						int intValue = (int)dictionaryEntry.Key;
						char charValue = (char)intValue;
						char c2 = charValue;
						DictionaryEntry dictionaryEntry2 = entry2;
						KeyValuePair<char, string> result = new KeyValuePair<char, string>(c2, (string)dictionaryEntry2.Value);
						yield return result;
					}
				}
				yield break;
			}

			// Token: 0x0400B6DE RID: 46814
			private const int StartIndex = 500;

			// Token: 0x0400B6DF RID: 46815
			[Persisted]
			private int m_NextIndex;

			// Token: 0x0400B6E0 RID: 46816
			private static readonly Guid ClaimEncodingManagerPerfKillSwitch = new Guid("B024AFE6-F07D-4231-A6EA-E43C1F3547AE");

			// Token: 0x0400B6E1 RID: 46817
			[Persisted]
			protected Hashtable m_EncodingScheme;

			// Token: 0x0400B6E2 RID: 46818
			[Persisted]
			protected Dictionary<int, string> m_ShadowEncodingScheme;

			// Token: 0x0400B6E3 RID: 46819
			protected Dictionary<string, int> m_ReverseEncodingScheme;

			// Token: 0x0400B6E4 RID: 46820
			[Persisted]
			protected bool m_Initialized;
		}

		// Token: 0x02001B13 RID: 6931
		internal sealed class ClaimsTypeEncoding : SPClaimEncodingManager.Encoding
		{
			// Token: 0x060113DE RID: 70622 RVA: 0x006B0A96 File Offset: 0x006AEC96
			public ClaimsTypeEncoding()
			{
			}

			// Token: 0x060113DF RID: 70623 RVA: 0x006B0A9E File Offset: 0x006AEC9E
			internal ClaimsTypeEncoding(bool initialize)
				: base(initialize)
			{
			}

			// Token: 0x17005451 RID: 21585
			// (get) Token: 0x060113E0 RID: 70624 RVA: 0x006B0AA8 File Offset: 0x006AECA8
			public static Dictionary<char, string> BasicClaimTypes
			{
				get
				{
					return new Dictionary<char, string>
					{
						{
							'!',
							SPClaimTypes.IdentityProvider
						},
						{
							'"',
							SPClaimTypes.UserIdentifier
						},
						{
							'#',
							SPClaimTypes.UserLogonName
						},
						{
							'$',
							SPClaimTypes.DistributionListClaimType
						},
						{
							'%',
							SPClaimTypes.FarmId
						},
						{ '&', "http://schemas.microsoft.com/sharepoint/2009/08/claims/processidentitysid" },
						{ '\'', "http://schemas.microsoft.com/sharepoint/2009/08/claims/processidentitylogonname" },
						{
							'(',
							SPClaimTypes.IsAuthenticated
						},
						{
							')',
							SPClaimTypes.PrimarySid
						},
						{
							'*',
							SPClaimTypes.PrimaryGroupSid
						},
						{
							'+',
							SPClaimTypes.GroupSid
						},
						{
							'-',
							SPClaimTypes.Role
						},
						{
							'.',
							ClaimTypes.Anonymous
						},
						{
							'/',
							ClaimTypes.Authentication
						},
						{
							'0',
							ClaimTypes.AuthorizationDecision
						},
						{
							'1',
							ClaimTypes.Country
						},
						{
							'2',
							ClaimTypes.DateOfBirth
						},
						{
							'3',
							ClaimTypes.DenyOnlySid
						},
						{
							'4',
							ClaimTypes.Dns
						},
						{
							'5',
							ClaimTypes.Email
						},
						{
							'6',
							ClaimTypes.Gender
						},
						{
							'7',
							ClaimTypes.GivenName
						},
						{
							'8',
							ClaimTypes.Hash
						},
						{
							'9',
							ClaimTypes.HomePhone
						},
						{
							'<',
							ClaimTypes.Locality
						},
						{
							'=',
							ClaimTypes.MobilePhone
						},
						{
							'>',
							ClaimTypes.Name
						},
						{
							'?',
							ClaimTypes.NameIdentifier
						},
						{
							'@',
							ClaimTypes.OtherPhone
						},
						{
							'[',
							ClaimTypes.PostalCode
						},
						{
							'\\',
							ClaimTypes.PPID
						},
						{
							']',
							ClaimTypes.Rsa
						},
						{
							'^',
							ClaimTypes.Sid
						},
						{
							'_',
							ClaimTypes.Spn
						},
						{
							'`',
							ClaimTypes.StateOrProvince
						},
						{
							'a',
							ClaimTypes.StreetAddress
						},
						{
							'b',
							ClaimTypes.Surname
						},
						{
							'c',
							ClaimTypes.System
						},
						{
							'd',
							ClaimTypes.Thumbprint
						},
						{
							'e',
							ClaimTypes.Upn
						},
						{
							'f',
							ClaimTypes.Uri
						},
						{
							'g',
							ClaimTypes.Webpage
						},
						{
							'h',
							SPClaimTypes.ProviderUserKey
						},
						{
							'i',
							SPClaimTypes.NameId
						},
						{
							'j',
							SPClaimTypes.UserPrincipalName
						},
						{
							'k',
							SPClaimTypes.NameIdIssuer
						},
						{
							'l',
							SPClaimTypes.SMTP
						},
						{
							'm',
							SPClaimTypes.SIP
						},
						{
							'n',
							SPClaimTypes.ClaimProviderContext
						},
						{
							'o',
							SPClaimTypes.ModernGroupClaimType
						},
						{
							'p',
							SPClaimTypes.FederatedDirectoryUserId
						},
						{
							'q',
							SPClaimTypes.AlternativeNameId
						},
						{
							'r',
							SPClaimTypes.AlternativeNameIdIssuer
						},
						{
							's',
							SPClaimTypes.ReleaseProgram
						},
						{
							't',
							SPClaimTypes.GroupObjectId
						},
						{
							'u',
							SPClaimTypes.Sharing
						},
						{
							'v',
							SPClaimTypes.UserObjectId
						},
						{
							'w',
							SPClaimTypes.SPUserPolicyAttributes
						}
					};
				}
			}

			// Token: 0x060113E1 RID: 70625 RVA: 0x006B0DB0 File Offset: 0x006AEFB0
			private bool RefreshTrustedClaimTypeByShadowEncodingScheme(SPClaimProviderManager manager, bool result)
			{
				foreach (SPTrustedClaimProvider sptrustedClaimProvider in manager.TrustedClaimProviders)
				{
					foreach (string text in sptrustedClaimProvider.ClaimTypes())
					{
						if (!this.m_ShadowEncodingScheme.ContainsValue(text) && base.AddValueToScheme(text))
						{
							result = true;
						}
					}
				}
				return result;
			}

			// Token: 0x060113E2 RID: 70626 RVA: 0x006B0E30 File Offset: 0x006AF030
			private bool RefreshClaimTypeByShadowEncodingScheme(SPClaimProviderManager manager, bool result)
			{
				foreach (SPClaimProviderDefinition spclaimProviderDefinition in manager.ClaimProviders)
				{
					if (spclaimProviderDefinition.IsEnabled)
					{
						foreach (string text in spclaimProviderDefinition.ClaimProvider.ClaimTypes())
						{
							if (!this.m_ShadowEncodingScheme.ContainsValue(text) && base.AddValueToScheme(text))
							{
								result = true;
							}
						}
					}
				}
				return result;
			}

			// Token: 0x060113E3 RID: 70627 RVA: 0x006B0EBC File Offset: 0x006AF0BC
			public override bool Initialize()
			{
				bool flag = false;
				foreach (KeyValuePair<char, string> keyValuePair in SPClaimEncodingManager.ClaimsTypeEncoding.BasicClaimTypes)
				{
					if (base.AddValueToScheme((int)keyValuePair.Key, keyValuePair.Value))
					{
						flag = true;
					}
				}
				flag = flag || base.Initialize();
				return flag;
			}

			// Token: 0x060113E4 RID: 70628 RVA: 0x006B0F30 File Offset: 0x006AF130
			public override bool Refresh(SPClaimProviderManager manager)
			{
				bool flag = false;
				if (!this.m_Initialized)
				{
					flag = flag || this.Initialize();
				}
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.ClaimsTypeEncoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					flag = this.RefreshClaimTypeByShadowEncodingScheme(manager, flag);
					flag = this.RefreshTrustedClaimTypeByShadowEncodingScheme(manager, flag);
				}
				else
				{
					foreach (SPClaimProviderDefinition spclaimProviderDefinition in manager.ClaimProviders)
					{
						if (spclaimProviderDefinition.IsEnabled)
						{
							foreach (string text in spclaimProviderDefinition.ClaimProvider.ClaimTypes())
							{
								if (!this.m_EncodingScheme.ContainsValue(text) && base.AddValueToScheme(text))
								{
									flag = true;
								}
							}
						}
					}
					foreach (SPTrustedClaimProvider sptrustedClaimProvider in manager.TrustedClaimProviders)
					{
						foreach (string text2 in sptrustedClaimProvider.ClaimTypes())
						{
							if (!this.m_EncodingScheme.ContainsValue(text2) && base.AddValueToScheme(text2))
							{
								flag = true;
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x060113E5 RID: 70629 RVA: 0x006B1080 File Offset: 0x006AF280
			public bool IsClaimTypeRegistered(string claimType)
			{
				if (claimType == null)
				{
					throw new ArgumentNullException("claimType");
				}
				if (string.IsNullOrEmpty(claimType))
				{
					throw new ArgumentException(null, "claimType");
				}
				return base.IsValueInScheme(claimType);
			}

			// Token: 0x060113E6 RID: 70630 RVA: 0x006B10B8 File Offset: 0x006AF2B8
			public bool IsEncodingCharacterAssigned(char encodingCharacter)
			{
				return base.IsKeyInScheme((int)encodingCharacter);
			}

			// Token: 0x060113E7 RID: 70631 RVA: 0x006B10D0 File Offset: 0x006AF2D0
			public bool IsEncodingCharacterValid(char encodingCharacter)
			{
				return base.IsValidKey((int)encodingCharacter);
			}

			// Token: 0x060113E8 RID: 70632 RVA: 0x006B10E8 File Offset: 0x006AF2E8
			public void AddEncodingForClaimType(char encodingCharacter, string claimType)
			{
				if (claimType == null)
				{
					throw new ArgumentNullException("claimType");
				}
				if (string.IsNullOrEmpty(claimType))
				{
					throw new ArgumentException(null, "claimType");
				}
				if (this.IsEncodingCharacterAssigned(encodingCharacter))
				{
					throw new ArgumentException(null, "encodingCharacter");
				}
				if (!this.IsEncodingCharacterValid(encodingCharacter))
				{
					throw new ArgumentException(null, "encodingCharacter");
				}
				base.AddValueToScheme((int)encodingCharacter, claimType);
			}

			// Token: 0x0400B6E5 RID: 46821
			private static readonly Guid ClaimEncodingManagerPerfKillSwitch = new Guid("B024AFE6-F07D-4231-A6EA-E43C1F3547AE");
		}

		// Token: 0x02001B14 RID: 6932
		internal sealed class ClaimsValueTypeEncoding : SPClaimEncodingManager.Encoding
		{
			// Token: 0x060113EA RID: 70634 RVA: 0x006B115B File Offset: 0x006AF35B
			public ClaimsValueTypeEncoding()
			{
			}

			// Token: 0x060113EB RID: 70635 RVA: 0x006B1163 File Offset: 0x006AF363
			internal ClaimsValueTypeEncoding(bool initialize)
				: base(initialize)
			{
			}

			// Token: 0x17005452 RID: 21586
			// (get) Token: 0x060113EC RID: 70636 RVA: 0x006B116C File Offset: 0x006AF36C
			public static Dictionary<char, string> BasicClaimValueTypes
			{
				get
				{
					return new Dictionary<char, string>
					{
						{
							'!',
							SPClaimValueTypes.Base64Binary
						},
						{
							'"',
							SPClaimValueTypes.Boolean
						},
						{
							'#',
							SPClaimValueTypes.Date
						},
						{
							'$',
							SPClaimValueTypes.Datetime
						},
						{
							'%',
							SPClaimValueTypes.DaytimeDuration
						},
						{
							'&',
							SPClaimValueTypes.Double
						},
						{
							'\'',
							SPClaimValueTypes.DsaKeyValue
						},
						{
							'(',
							SPClaimValueTypes.HexBinary
						},
						{
							')',
							SPClaimValueTypes.Integer
						},
						{
							'*',
							SPClaimValueTypes.KeyInfo
						},
						{
							'+',
							SPClaimValueTypes.Rfc822Name
						},
						{
							'-',
							SPClaimValueTypes.RsaKeyValue
						},
						{
							'.',
							SPClaimValueTypes.String
						},
						{
							'/',
							SPClaimValueTypes.Time
						},
						{
							'0',
							SPClaimValueTypes.X500Name
						},
						{
							'1',
							SPClaimValueTypes.YearMonthDuration
						}
					};
				}
			}

			// Token: 0x060113ED RID: 70637 RVA: 0x006B1250 File Offset: 0x006AF450
			private bool RefreshTrustedClaimValueTypesByShadowEncodingScheme(SPClaimProviderManager manager)
			{
				bool flag = false;
				foreach (SPTrustedClaimProvider sptrustedClaimProvider in manager.TrustedClaimProviders)
				{
					foreach (string text in sptrustedClaimProvider.ClaimValueTypes())
					{
						if (!this.m_ShadowEncodingScheme.ContainsValue(text) && base.AddValueToScheme(text))
						{
							flag = true;
						}
					}
				}
				return flag;
			}

			// Token: 0x060113EE RID: 70638 RVA: 0x006B12D4 File Offset: 0x006AF4D4
			private bool RefreshClaimValueTypesByShadowEncodingScheme(SPClaimProviderManager manager)
			{
				bool flag = false;
				foreach (SPClaimProviderDefinition spclaimProviderDefinition in manager.ClaimProviders)
				{
					if (spclaimProviderDefinition.IsEnabled)
					{
						foreach (string text in spclaimProviderDefinition.ClaimProvider.ClaimValueTypes())
						{
							if (!this.m_ShadowEncodingScheme.ContainsValue(text) && base.AddValueToScheme(text))
							{
								flag = true;
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x060113EF RID: 70639 RVA: 0x006B1364 File Offset: 0x006AF564
			public override bool Initialize()
			{
				bool flag = false;
				foreach (KeyValuePair<char, string> keyValuePair in SPClaimEncodingManager.ClaimsValueTypeEncoding.BasicClaimValueTypes)
				{
					if (base.AddValueToScheme((int)keyValuePair.Key, keyValuePair.Value))
					{
						flag = true;
					}
				}
				flag = flag || base.Initialize();
				return flag;
			}

			// Token: 0x060113F0 RID: 70640 RVA: 0x006B13D8 File Offset: 0x006AF5D8
			public override bool Refresh(SPClaimProviderManager manager)
			{
				bool flag = false;
				if (!this.m_Initialized)
				{
					flag = flag || this.Initialize();
				}
				if (!SPKillSwitch.IsActivated(SPClaimEncodingManager.ClaimsValueTypeEncoding.ClaimEncodingManagerPerfKillSwitch, "11/08/2017", "SPPOP_AuthClaimEncodingManagerPerfKillSwitch"))
				{
					flag = flag || this.RefreshClaimValueTypesByShadowEncodingScheme(manager);
					flag = flag || this.RefreshTrustedClaimValueTypesByShadowEncodingScheme(manager);
				}
				else
				{
					foreach (SPClaimProviderDefinition spclaimProviderDefinition in manager.ClaimProviders)
					{
						if (spclaimProviderDefinition.IsEnabled)
						{
							foreach (string text in spclaimProviderDefinition.ClaimProvider.ClaimValueTypes())
							{
								if (!this.m_EncodingScheme.ContainsValue(text) && base.AddValueToScheme(text))
								{
									flag = true;
								}
							}
						}
					}
					foreach (SPTrustedClaimProvider sptrustedClaimProvider in manager.TrustedClaimProviders)
					{
						foreach (string text2 in sptrustedClaimProvider.ClaimValueTypes())
						{
							if (!this.m_EncodingScheme.ContainsValue(text2) && base.AddValueToScheme(text2))
							{
								flag = true;
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x0400B6E6 RID: 46822
			private static readonly Guid ClaimEncodingManagerPerfKillSwitch = new Guid("B024AFE6-F07D-4231-A6EA-E43C1F3547AE");
		}
	}
}
