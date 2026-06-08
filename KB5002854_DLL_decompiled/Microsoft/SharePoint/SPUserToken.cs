using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserToken
{
	private static readonly Guid LoggingWindowsAuthTokenForClaimsIdentity = new Guid("749bdf8c-8f78-4498-b843-0792f63596ce");

	private byte[] m_token;

	private int m_GroupOffset = -1;

	private static byte[] s_nullSid;

	private static readonly char[] s_AppPrincipalNamePermissionsSeperators = new char[1] { ';' };

	private static byte[] NullSid
	{
		get
		{
			if (s_nullSid == null)
			{
				s_nullSid = GetNullSidByteArray();
			}
			return s_nullSid;
		}
	}

	public byte[] BinaryToken => m_token;

	private int GroupsOffset
	{
		get
		{
			int num = -1;
			if (m_token == null)
			{
				ULS.SendTraceTag(8196610u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Binary token is null.");
				num = -1;
			}
			else if (m_token.Length < 24)
			{
				ULS.SendTraceTag(8196611u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Binary token is not large enough to have claims/groups.");
				num = -1;
			}
			else if (m_GroupOffset < 0)
			{
				m_GroupOffset = 40 + m_token[20] + m_token[21] * 256 + m_token[22] * 256 * 256 + m_token[23] * 256 * 256 * 256;
				num = m_GroupOffset;
				ULS.SendTraceTag(8196612u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Binary token offset calculated. BinaryTokenSize: '{0}', GroupOffset: '{1}'.", m_token.Length, num);
			}
			else
			{
				num = m_GroupOffset;
				ULS.SendTraceTag(8196613u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Binary token offset got. BinaryTokenSize: '{0}', GroupOffset: '{1}'.", m_token.Length, num);
			}
			return num;
		}
	}

	public static SPUserToken SystemAccount
	{
		get
		{
			byte[] nullSid = NullSid;
			byte[] tokenBytes = GetTokenBytes(nullSid, claimsAuthenticationMode: false, 0, null);
			return new SPUserToken(tokenBytes);
		}
	}

	internal bool HasAppPrincipal
	{
		get
		{
			if (m_token == null || m_token.Length < 40)
			{
				return false;
			}
			int num = BitConverter.ToInt32(m_token, 32);
			return num > 1;
		}
	}

	internal bool IsWindowsAuthentication
	{
		get
		{
			if (m_token == null)
			{
				return false;
			}
			int num = BitConverter.ToInt32(m_token, 16);
			return num == 1;
		}
	}

	public bool IsSystemAccount
	{
		get
		{
			if (IsAnonymous)
			{
				return false;
			}
			int sidSize = GetSidSize();
			if (NullSid.Length != sidSize)
			{
				return false;
			}
			int num = 40;
			int num2 = 0;
			while (num < 40 + sidSize)
			{
				if (m_token[num] != NullSid[num2])
				{
					return false;
				}
				num++;
				num2++;
			}
			return true;
		}
	}

	internal bool IsAppAccount
	{
		get
		{
			if (IsAnonymous)
			{
				return false;
			}
			return SPApplicationOnlyIdentity.IsSharePointApplicationIdentity(this);
		}
	}

	internal bool IsAnonymous => null == BinaryToken;

	public SPUserToken(byte[] token)
	{
		if (token != null && token.Length == 0)
		{
			throw new ArgumentNullException();
		}
		m_token = token;
	}

	public bool CompareUser(SPUserToken userTokenCheck)
	{
		byte[] binaryToken = userTokenCheck.BinaryToken;
		bool flag = binaryToken == m_token;
		if (!flag && binaryToken != null && m_token != null && m_token.Length == binaryToken.Length)
		{
			int i;
			for (i = 40; i < m_token.Length && binaryToken[i] == m_token[i]; i++)
			{
			}
			flag = i == m_token.Length;
		}
		return flag;
	}

	private bool CompareWithIdentity(WindowsIdentity identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(8790344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		bool flag = false;
		if (!IsWindowsAuthentication)
		{
			ULS.SendTraceTag(8790345u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The SPUserToken is not windows auth but identity is for windows auth.");
			return false;
		}
		if (null == identity.User)
		{
			ULS.SendTraceTag(8790346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The identity's User property is null.");
			return false;
		}
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(GetSid(), 0);
		if (!identity.User.Equals(securityIdentifier))
		{
			ULS.SendTraceTag(8790347u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's SID does NOT match the token SID. IdentitySid: '{0}', TokenSid: '{1}'.", identity.User, securityIdentifier);
			return false;
		}
		ULS.SendTraceTag(8790348u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's SID matches the token SID. IdentitySid: '{0}', TokenSid: '{1}'.", identity.User, securityIdentifier);
		return true;
	}

	private bool CompareWithIdentity(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(8790349u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		bool flag = false;
		if (IsWindowsAuthentication)
		{
			ULS.SendTraceTag(8790350u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The SPUserToken is not claims auth but identity is for claims auth.");
			if (!SPKillSwitch.IsActivated(LoggingWindowsAuthTokenForClaimsIdentity, "03/12/2018", "Log user key from claims identity and token SID from Windows Auth token."))
			{
				try
				{
					string userKeyString = SPClaimUserKeyUtility.GetUserKeyString(identity);
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(GetSid(), 0);
					ULS.SendTraceTag(36549531u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Claims identity User Key, Claims identity User Name and Windows Auth Token SID are '{0}', '{1}' and '{2}'.", userKeyString, ((IIdentity)identity).Name, securityIdentifier);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36549532u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception logging user key from claims identity and token SID from Windows Auth token. Exception: '{0}'.", ex);
				}
			}
			return false;
		}
		string claimsUserKey = GetClaimsUserKey();
		string userKeyString2 = SPClaimUserKeyUtility.GetUserKeyString(identity);
		if (!string.Equals(claimsUserKey, userKeyString2, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(8790351u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's user key does NOT match the token user key. IdentityUserKey: '{0}', TokenUserKey: '{1}'.", userKeyString2, claimsUserKey);
			return false;
		}
		ULS.SendTraceTag(8790352u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's user key matches the token user key. IdentityUserKey: '{0}', TokenUserKey: '{1}'.", userKeyString2, claimsUserKey);
		return true;
	}

	public bool CompareWithIdentity(IIdentity identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(8790353u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		bool flag = false;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (identity is WindowsIdentity identity2)
		{
			return CompareWithIdentity(identity2);
		}
		if (val != null)
		{
			return CompareWithIdentity(val);
		}
		ULS.SendTraceTag(8790354u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is not a handled type. IdentityType: '{0}'.", identity.GetType());
		return false;
	}

	private static byte[] GetTokenBytes(byte[] userSid, bool claimsAuthenticationMode, int sidsByteSize, List<byte[]> groupSids)
	{
		int num = groupSids?.Count ?? 0;
		byte[] array = new byte[44 + userSid.Length + sidsByteSize + 8 * num];
		int offset = 0;
		DateTime value = new DateTime(1899, 1, 1, 0, 0, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);
		long number = (long)DateTime.UtcNow.Subtract(value).TotalSeconds;
		offset = CopyIntegerIntoByteArray(number, 8, array, offset);
		offset = CopyIntegerIntoByteArray(array.Length, 4, array, offset);
		offset = CopyIntegerIntoByteArray(3941330671L, 4, array, offset);
		int num2 = ((!claimsAuthenticationMode) ? 1 : 3);
		offset = CopyIntegerIntoByteArray(num2, 4, array, offset);
		offset = CopyIntegerIntoByteArray(userSid.Length, 4, array, offset);
		offset = CopyIntegerIntoByteArray(4 + sidsByteSize + 8 * num, 4, array, offset);
		offset = CopyIntegerIntoByteArray(3671842527L, 4, array, offset);
		offset = CopyIntegerIntoByteArray(1L, 4, array, offset);
		offset = CopyIntegerIntoByteArray(0L, 4, array, offset);
		offset = CopyBytesIntoByteArray(userSid, array, offset);
		offset = CopyIntegerIntoByteArray(num, 4, array, offset);
		if (num > 0)
		{
			int num3 = 4 + 8 * num;
			foreach (byte[] groupSid in groupSids)
			{
				offset = CopyIntegerIntoByteArray(num3, 4, array, offset);
				num3 += groupSid.Length;
				offset = CopyIntegerIntoByteArray(groupSid.Length, 4, array, offset);
			}
			foreach (byte[] groupSid2 in groupSids)
			{
				offset = CopyBytesIntoByteArray(groupSid2, array, offset);
			}
		}
		return array;
	}

	private static byte[] GetNullSidByteArray()
	{
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);
		byte[] array = new byte[securityIdentifier.BinaryLength];
		securityIdentifier.GetBinaryForm(array, 0);
		return array;
	}

	private int GetSidSize()
	{
		return BitConverter.ToInt32(m_token, 20);
	}

	internal byte[] GetSid()
	{
		int sidSize = GetSidSize();
		byte[] array = new byte[sidSize];
		Buffer.BlockCopy(m_token, 40, array, 0, sidSize);
		return array;
	}

	internal static SPAppPrincipalToken GetAppPrincipalToken(byte[] userToken)
	{
		if (userToken == null)
		{
			return null;
		}
		if (userToken.Length < 40)
		{
			ULS.SendTraceTag(816066u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The user token's length {0} is less than {1}.", userToken.Length, 40);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		int num = BitConverter.ToInt32(userToken, 8);
		if (num != userToken.Length)
		{
			ULS.SendTraceTag(816067u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The length of the token {0} does not match the specified size in the token {1}.", userToken.Length, num);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		int num2 = BitConverter.ToInt32(userToken, 20);
		int num3 = BitConverter.ToInt32(userToken, 24);
		int num4 = BitConverter.ToInt32(userToken, 36);
		int num5 = BitConverter.ToInt32(userToken, 32);
		if (num != num2 + num3 + num4 + 40)
		{
			ULS.SendTraceTag(816068u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The size of the token {0} does not match the specified sizes in the token. cbSide={1}, cbGroups={2}, cbAppPrincipal={3}", num, num2, num3, num4);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		if (num5 == 0 || num5 == 1)
		{
			return null;
		}
		if (num4 == 0)
		{
			ULS.SendTraceTag(816069u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal type is {0} but the size of app principal is zero.", num5);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		string text = Encoding.Unicode.GetString(userToken, num2 + num3 + 40, num4);
		string text2 = text;
		string text3 = string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(4764561u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal type is {0} but the value is null or empty.", num5);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		string[] array = text.Split(s_AppPrincipalNamePermissionsSeperators, StringSplitOptions.None);
		switch (array.Length)
		{
		case 1:
			text2 = array[0];
			break;
		case 2:
			if (string.IsNullOrWhiteSpace(array[0]) && string.IsNullOrWhiteSpace(array[1]))
			{
				ULS.SendTraceTag(4764562u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal and perms token '{0}' is invalid.", text2);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
			}
			text2 = array[0];
			text3 = array[1];
			ULS.SendTraceTag(4764563u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The app principal perms are {0}.", text3);
			break;
		default:
			ULS.SendTraceTag(4764564u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal and perms token '{0}' is invalid.", text2);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		ULS.SendTraceTag(4764565u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The app principal name is {0}.", text2);
		SPAppPrincipalToken sPAppPrincipalToken = null;
		switch (num5)
		{
		case 2:
			return SPAppPrincipalToken.FromAppPrincipalName(text2, text3);
		case 3:
			return SPAppPrincipalToken.FromHostHeaderName(text2, text3);
		default:
			ULS.SendTraceTag(816070u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal type {0} specified in the token is not valid.", num5);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
	}

	internal static byte[] AttachAppPrincipalToken(byte[] userToken, SPAppPrincipalToken currentAppPrincipalToken, bool currentAppPrincipalTokenSuppressed)
	{
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected I4, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Invalid comparison between I4 and Unknown
		if (currentAppPrincipalTokenSuppressed && currentAppPrincipalToken != null)
		{
			ULS.SendTraceTag(1392909u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is suppressed, but the current app principal token is not null.");
			throw SPUtility.GetStandardArgumentException("currentAppPrincipalToken");
		}
		if (userToken == null)
		{
			return userToken;
		}
		if (userToken.Length < 40)
		{
			ULS.SendTraceTag(816071u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The user token's length {0} is less than {1}.", userToken.Length, 40);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		int num = BitConverter.ToInt32(userToken, 8);
		if (num != userToken.Length)
		{
			ULS.SendTraceTag(816072u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The length of the token {0} does not match the specified size in the token {1}.", userToken.Length, num);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		int num2 = BitConverter.ToInt32(userToken, 20);
		int num3 = BitConverter.ToInt32(userToken, 24);
		int num4 = BitConverter.ToInt32(userToken, 36);
		int num5 = BitConverter.ToInt32(userToken, 32);
		if (num != num2 + num3 + num4 + 40)
		{
			ULS.SendTraceTag(816073u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The size of the token {0} does not match the specified sizes in the token. cbSide={1}, cbGroups={2}, cbAppPrincipal={3}", num, num2, num3, num4);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken"));
		}
		if (currentAppPrincipalToken == null)
		{
			if (num5 == 0 || currentAppPrincipalTokenSuppressed)
			{
				SetAppPrincipalType(userToken, 1);
			}
			return userToken;
		}
		string empty = string.Empty;
		empty = (string.IsNullOrWhiteSpace(currentAppPrincipalToken.AppPrincipalPerms) ? currentAppPrincipalToken.Name : string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
		{
			currentAppPrincipalToken.Name,
			s_AppPrincipalNamePermissionsSeperators[0],
			currentAppPrincipalToken.AppPrincipalPerms
		}));
		byte[] bytes = Encoding.Unicode.GetBytes(empty);
		if (bytes.Length == num4 && num5 == (int)currentAppPrincipalToken.AppPrincipalType && CompareBinary(userToken, num - num4, bytes, 0, bytes.Length))
		{
			return userToken;
		}
		byte[] array = new byte[userToken.Length - num4 + bytes.Length];
		Buffer.BlockCopy(userToken, 0, array, 0, num - num4);
		Buffer.BlockCopy(bytes, 0, array, num - num4, bytes.Length);
		num5 = (int)currentAppPrincipalToken.AppPrincipalType;
		num = array.Length;
		num4 = bytes.Length;
		SetAppPrincipalType(array, num5);
		byte[] bytes2 = BitConverter.GetBytes(num);
		Buffer.BlockCopy(bytes2, 0, array, 8, 4);
		bytes2 = BitConverter.GetBytes(num4);
		Buffer.BlockCopy(bytes2, 0, array, 36, 4);
		return array;
	}

	private static void SetAppPrincipalType(byte[] token, int appPrincipalType)
	{
		byte[] bytes = BitConverter.GetBytes(appPrincipalType);
		Buffer.BlockCopy(bytes, 0, token, 32, 4);
	}

	private static bool CompareBinary(byte[] src1, int offset1, byte[] src2, int offset2, int count)
	{
		for (int i = 0; i < count; i++)
		{
			if (src1[offset1 + i] != src2[offset2 + i])
			{
				return false;
			}
		}
		return true;
	}

	public SPUserToken(IIdentity identity, Uri contextUri)
	{
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null)
		{
			throw new ArgumentException(SPResource.GetString("SPUserTokenArgumentInvalid"));
		}
		if (!((IIdentity)val).IsAuthenticated)
		{
			return;
		}
		SPWebApplication sPWebApplication = SPWebApplication.Lookup(contextUri);
		if (sPWebApplication == null)
		{
			throw new ArgumentException();
		}
		byte[] array = null;
		List<byte[]> list = new List<byte[]>();
		int num = 0;
		if (!sPWebApplication.UseClaimsAuthentication)
		{
			if (SPIdentityModelMigration.UseIdfxCodeKillswitch)
			{
				foreach (Claim claim in val.Claims)
				{
					switch (claim.ClaimType)
					{
					case "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid":
						try
						{
							SecurityIdentifier securityIdentifier2 = new SecurityIdentifier(claim.Value);
							array = new byte[securityIdentifier2.BinaryLength];
							securityIdentifier2.GetBinaryForm(array, 0);
						}
						catch (IdentityNotMappedException)
						{
						}
						break;
					case "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid":
					case "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid":
						try
						{
							SecurityIdentifier securityIdentifier = new SecurityIdentifier(claim.Value);
							byte[] array2 = new byte[securityIdentifier.BinaryLength];
							securityIdentifier.GetBinaryForm(array2, 0);
							list.Add(array2);
							num += securityIdentifier.BinaryLength;
						}
						catch (IdentityNotMappedException)
						{
							ULS.SendTraceTag(1680879981u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "ConvertClaimsIdentityToSharePointUserToken encountered an invalid Group SID: {0}.", claim.Value);
						}
						break;
					}
				}
			}
			else
			{
				foreach (Claim claim2 in val.Claims)
				{
					if (SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.PrimarySid))
					{
						try
						{
							SecurityIdentifier securityIdentifier3 = new SecurityIdentifier(claim2.Value);
							array = new byte[securityIdentifier3.BinaryLength];
							securityIdentifier3.GetBinaryForm(array, 0);
						}
						catch (IdentityNotMappedException)
						{
						}
					}
					else if (SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.GroupSid) || SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.PrimaryGroupSid))
					{
						try
						{
							SecurityIdentifier securityIdentifier4 = new SecurityIdentifier(claim2.Value);
							byte[] array3 = new byte[securityIdentifier4.BinaryLength];
							securityIdentifier4.GetBinaryForm(array3, 0);
							list.Add(array3);
							num += securityIdentifier4.BinaryLength;
						}
						catch (IdentityNotMappedException)
						{
							ULS.SendTraceTag(36320589u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "ConvertClaimsIdentityToSharePointUserToken encountered an invalid Group SID: {0}.", claim2.Value);
						}
					}
				}
			}
			if (array == null)
			{
				throw new InvalidOperationException();
			}
		}
		else
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			array = SPUtility.GetBinaryUserId(local.GetUserIdentifierEncodedClaim(identity));
			string[] rolesForUser = SPClaimsAuthRoleProvider.GetRolesForUser(val);
			if (rolesForUser != null)
			{
				string[] array4 = rolesForUser;
				foreach (string user in array4)
				{
					byte[] binaryUserId = SPUtility.GetBinaryUserId(SPUtility.FormatAccountName("c", user));
					list.Add(binaryUserId);
					num += binaryUserId.Length;
				}
			}
		}
		m_token = GetTokenBytes(array, sPWebApplication.UseClaimsAuthentication, num, list);
	}

	private static int CopyIntegerIntoByteArray(long number, int bytesToUse, byte[] bytesTarget, int offset)
	{
		for (int i = 0; i < bytesToUse; i++)
		{
			bytesTarget[offset++] = (byte)(number & 0xFF);
			number >>= 8;
		}
		return offset;
	}

	private static int CopyBytesIntoByteArray(byte[] bytesSource, byte[] bytesTarget, int offset)
	{
		if (bytesTarget.Length < bytesSource.Length + offset)
		{
			throw new InvalidOperationException();
		}
		for (int i = 0; i < bytesSource.Length; i++)
		{
			bytesTarget[offset++] = bytesSource[i];
		}
		return offset;
	}

	internal string GetClaimsUserLoginName()
	{
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		string text = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseUnifiedTokenKeyCode))
		{
			if (IsWindowsAuthentication)
			{
				ULS.SendTraceTag(7132959u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Token is for a windows account.");
				return null;
			}
			text = GetUserKeyFromToken();
			if (!SPClaimProviderManager.IsEncodedClaim(text))
			{
				ULS.SendTraceTag(8196614u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "User key is not an encoded claim. UserKey: '{0}'.", text);
				return null;
			}
		}
		else
		{
			if (m_token[16] == 1)
			{
				ULS.SendTraceTag(8447834u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token is for a windows account.");
				return null;
			}
			int count = m_token[20] + m_token[21] * 256;
			text = Encoding.UTF8.GetString(m_token, 40, count);
			if (!SPClaimProviderManager.IsEncodedClaim(text))
			{
				ULS.SendTraceTag(8447835u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetClaimsUserLoginName: Not a claims user.");
				return null;
			}
		}
		string text2 = null;
		SPClaim sPClaim = local.DecodeClaim(text);
		ULS.SendTraceTag(8447836u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Decoded claim: ClaimType: '{0}', OriginalIssuer: '{1}', Value: '{2}', ValueType: '{3}'", sPClaim.ClaimType, sPClaim.OriginalIssuer, sPClaim.Value, sPClaim.ValueType);
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(sPClaim.OriginalIssuer);
		switch (issuerType)
		{
		case SPOriginalIssuerType.Forms:
		case SPOriginalIssuerType.Windows:
			text2 = SPClaimTypes.UserLogonName;
			break;
		case SPOriginalIssuerType.TrustedProvider:
		{
			SPSecurityTokenServiceManager local2 = SPSecurityTokenServiceManager.Local;
			SPLoginProviderBase loginProviderByName = local2.GetLoginProviderByName(SPOriginalIssuers.GetIssuerIdentifier(sPClaim.OriginalIssuer));
			if (loginProviderByName == null)
			{
				ULS.SendTraceTag(1731685686u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Could not find trusted provider to match user. UserKey: '{0}'.", text);
				return null;
			}
			text2 = loginProviderByName.IdentityClaimTypeInformation.MappedClaimType;
			break;
		}
		default:
			ULS.SendTraceTag(1731685687u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Unknown original issuer type. UserKey: '{0}'.", text);
			return null;
		}
		ULS.SendTraceTag(8447837u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetClaimsUserLoginName: SPOriginalIssuerType '{0}', claim type '{1}'", issuerType.ToString(), text2);
		if (SPClaimEncodingManager.IsEncodedClaimUser(text))
		{
			ULS.SendTraceTag(8447838u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Determined that the claim indicates a user account, attempting to fetch claim.");
			if (TryFindClaimNoClaimsAuthCheck(text2, out var userEncodedClaim))
			{
				ULS.SendTraceTag(8196615u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found user name claim for token. UserName: '{0}'.", userEncodedClaim);
				return userEncodedClaim;
			}
			ULS.SendTraceTag(8196616u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Did not find user name claim for token. ClaimToSearchFor: '{0}'.", text2);
			TryLogTokenClaims();
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(8196617u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token for non-user claims entity. Key and name are identical. UserName: '{0}'.", text);
		return text;
	}

	private string GetUserKeyFromToken()
	{
		if (m_token == null)
		{
			ULS.SendTraceTag(7132960u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "No token available.");
			throw new InvalidOperationException();
		}
		string text = null;
		int count = m_token[20] + m_token[21] * 256;
		return Encoding.UTF8.GetString(m_token, 40, count);
	}

	internal string GetClaimsUserKey()
	{
		if (m_token == null)
		{
			ULS.SendTraceTag(6366721u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "No token available.");
			throw new InvalidOperationException();
		}
		if (IsWindowsAuthentication)
		{
			ULS.SendTraceTag(6366722u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Token is for a windows account.");
			throw new InvalidOperationException();
		}
		string userKeyFromToken = GetUserKeyFromToken();
		if (string.IsNullOrEmpty(userKeyFromToken))
		{
			ULS.SendTraceTag(6366723u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not decode token user key.");
			throw new InvalidOperationException();
		}
		if (SPClaimEncodingManager.IsEncodedClaimNonUser(userKeyFromToken))
		{
			ULS.SendTraceTag(7132961u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Got user key for non-user token. UserKey: '{0}'.", userKeyFromToken);
		}
		else
		{
			if (!SPClaimUserKeyUtility.IsUserKeyString(userKeyFromToken))
			{
				ULS.SendTraceTag(6366724u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "User key value from token is not a user key so throwing. UserKey: '{0}'.", userKeyFromToken);
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(6366726u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from token. UserKey: '{0}'.", userKeyFromToken);
		}
		return userKeyFromToken;
	}

	private bool TryFindClaimNoClaimsAuthCheck(string claimTypeToSearchFor, out string userEncodedClaim)
	{
		bool result = false;
		userEncodedClaim = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseUnifiedTokenClaimCode))
		{
			foreach (SPClaim item in EnumerateClaims())
			{
				if (SPClaimTypes.Equals(claimTypeToSearchFor, item.ClaimType))
				{
					userEncodedClaim = item.ToEncodedString();
					result = true;
					break;
				}
			}
			return result;
		}
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		int num = 40 + m_token[20] + m_token[21] * 256 + m_token[22] * 256 * 256 + m_token[23] * 256 * 256 * 256;
		if (num < m_token.Length)
		{
			int num2 = m_token[num] + m_token[num + 1] * 256 + m_token[num + 2] * 256 * 256 + m_token[num + 3] * 256 * 256 * 256;
			for (int i = 0; i < num2; i++)
			{
				int index = num + m_token[num + 4 + i * 8] + m_token[num + 4 + i * 8 + 1] * 256 + m_token[num + 4 + i * 8 + 2] * 256 * 256 + m_token[num + 4 + i * 8 + 3] * 256 * 256 * 256;
				int count = m_token[num + 8 + i * 8] + m_token[num + 8 + i * 8 + 1] * 256 + m_token[num + 8 + i * 8 + 2] * 256 * 256 + m_token[num + 8 + i * 8 + 3] * 256 * 256 * 256;
				string value = Encoding.UTF8.GetString(m_token, index, count);
				SPClaim sPClaim = local.DecodeClaim(value);
				if (SPClaimTypes.Equals(claimTypeToSearchFor, sPClaim.ClaimType))
				{
					userEncodedClaim = sPClaim.ToEncodedString();
					return true;
				}
			}
		}
		userEncodedClaim = null;
		return false;
	}

	internal bool TryFindClaim(string claimTypeToSearchFor, out string userEncodedClaim)
	{
		string text = null;
		userEncodedClaim = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseUnifiedTokenKeyCode))
		{
			if (IsWindowsAuthentication)
			{
				ULS.SendTraceTag(7132962u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Token is for a windows account.");
				return false;
			}
			text = GetUserKeyFromToken();
		}
		else
		{
			if (m_token[16] == 1)
			{
				return false;
			}
			int count = m_token[20] + m_token[21] * 256;
			text = Encoding.UTF8.GetString(m_token, 40, count);
		}
		if (!SPClaimProviderManager.IsEncodedClaim(text))
		{
			return false;
		}
		return TryFindClaimNoClaimsAuthCheck(claimTypeToSearchFor, out userEncodedClaim);
	}

	private IEnumerable<SPClaim> EnumerateClaims()
	{
		if (m_token == null)
		{
			ULS.SendTraceTag(8196618u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token is null.");
			yield return null;
			yield break;
		}
		if (GroupsOffset == -1)
		{
			ULS.SendTraceTag(8196619u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get claims offset from token.");
			yield return null;
			yield break;
		}
		if (GroupsOffset >= m_token.Length)
		{
			ULS.SendTraceTag(8196620u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Offset for claims is greater than token size. Offset: '{0}', TokenSize: '{1}'.", GroupsOffset, m_token.Length);
			yield return null;
			yield break;
		}
		SPClaimProviderManager claimMgr = SPClaimProviderManager.Local;
		int groupCount = m_token[GroupsOffset] + m_token[GroupsOffset + 1] * 256 + m_token[GroupsOffset + 2] * 256 * 256 + m_token[GroupsOffset + 3] * 256 * 256 * 256;
		for (int i = 0; i < groupCount; i++)
		{
			int offset = GroupsOffset + m_token[GroupsOffset + 4 + i * 8] + m_token[GroupsOffset + 4 + i * 8 + 1] * 256 + m_token[GroupsOffset + 4 + i * 8 + 2] * 256 * 256 + m_token[GroupsOffset + 4 + i * 8 + 3] * 256 * 256 * 256;
			int sidSize = m_token[GroupsOffset + 8 + i * 8] + m_token[GroupsOffset + 8 + i * 8 + 1] * 256 + m_token[GroupsOffset + 8 + i * 8 + 2] * 256 * 256 + m_token[GroupsOffset + 8 + i * 8 + 3] * 256 * 256 * 256;
			string encodedClaim = Encoding.UTF8.GetString(m_token, offset, sidSize);
			yield return claimMgr.DecodeClaim(encodedClaim);
		}
	}

	private void TryLogTokenClaims()
	{
		try
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.LogSPUserTokenClaimsOnFailure))
			{
				return;
			}
			foreach (SPClaim item in EnumerateClaims())
			{
				ULS.SendTraceTag(8196621u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Claim in token. Claim: '{0}'.", item.ToString(full: true));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8196622u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception logging claims from the token. Exception: '{0}'.", ex);
		}
	}

	internal void TryLogAllTokenClaims()
	{
		try
		{
			string text = "";
			foreach (SPClaim item in EnumerateClaims())
			{
				text = text + ", " + item.ToString();
			}
			ULS.SendTraceTag(34748570u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Claims in token: '<name>{0}</name>'.", text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34748571u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception logging claims from the token. Exception: '{0}'.", ex);
		}
	}
}
