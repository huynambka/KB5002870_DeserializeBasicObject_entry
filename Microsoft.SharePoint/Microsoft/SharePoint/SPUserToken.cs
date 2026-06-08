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

namespace Microsoft.SharePoint
{
	// Token: 0x020016EE RID: 5870
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserToken
	{
		// Token: 0x0600EF23 RID: 61219 RVA: 0x005DBE9C File Offset: 0x005DA09C
		public SPUserToken(byte[] token)
		{
			if (token != null && token.Length == 0)
			{
				throw new ArgumentNullException();
			}
			this.m_token = token;
		}

		// Token: 0x17004924 RID: 18724
		// (get) Token: 0x0600EF24 RID: 61220 RVA: 0x005DBEC0 File Offset: 0x005DA0C0
		private static byte[] NullSid
		{
			get
			{
				if (SPUserToken.s_nullSid == null)
				{
					SPUserToken.s_nullSid = SPUserToken.GetNullSidByteArray();
				}
				return SPUserToken.s_nullSid;
			}
		}

		// Token: 0x17004925 RID: 18725
		// (get) Token: 0x0600EF25 RID: 61221 RVA: 0x005DBED8 File Offset: 0x005DA0D8
		public byte[] BinaryToken
		{
			get
			{
				return this.m_token;
			}
		}

		// Token: 0x17004926 RID: 18726
		// (get) Token: 0x0600EF26 RID: 61222 RVA: 0x005DBEE0 File Offset: 0x005DA0E0
		private int GroupsOffset
		{
			get
			{
				int num;
				if (this.m_token == null)
				{
					ULS.SendTraceTag(8196610U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Binary token is null.");
					num = -1;
				}
				else if (this.m_token.Length < 24)
				{
					ULS.SendTraceTag(8196611U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Binary token is not large enough to have claims/groups.");
					num = -1;
				}
				else if (this.m_GroupOffset < 0)
				{
					this.m_GroupOffset = (int)(40 + this.m_token[20]) + (int)this.m_token[21] * 256 + (int)this.m_token[22] * 256 * 256 + (int)this.m_token[23] * 256 * 256 * 256;
					num = this.m_GroupOffset;
					ULS.SendTraceTag(8196612U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Binary token offset calculated. BinaryTokenSize: '{0}', GroupOffset: '{1}'.", new object[]
					{
						this.m_token.Length,
						num
					});
				}
				else
				{
					num = this.m_GroupOffset;
					ULS.SendTraceTag(8196613U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.VerboseEx, "Binary token offset got. BinaryTokenSize: '{0}', GroupOffset: '{1}'.", new object[]
					{
						this.m_token.Length,
						num
					});
				}
				return num;
			}
		}

		// Token: 0x0600EF27 RID: 61223 RVA: 0x005DC024 File Offset: 0x005DA224
		public bool CompareUser(SPUserToken userTokenCheck)
		{
			byte[] binaryToken = userTokenCheck.BinaryToken;
			bool flag = binaryToken == this.m_token;
			if (!flag && binaryToken != null && this.m_token != null && this.m_token.Length == binaryToken.Length)
			{
				int num = 40;
				while (num < this.m_token.Length && binaryToken[num] == this.m_token[num])
				{
					num++;
				}
				flag = num == this.m_token.Length;
			}
			return flag;
		}

		// Token: 0x0600EF28 RID: 61224 RVA: 0x005DC08C File Offset: 0x005DA28C
		private bool CompareWithIdentity(WindowsIdentity identity)
		{
			if (identity == null)
			{
				ULS.SendTraceTag(8790344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is null.");
				throw new ArgumentNullException("identity");
			}
			bool flag;
			if (!this.IsWindowsAuthentication)
			{
				ULS.SendTraceTag(8790345U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The SPUserToken is not windows auth but identity is for windows auth.");
				flag = false;
			}
			else if (null == identity.User)
			{
				ULS.SendTraceTag(8790346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The identity's User property is null.");
				flag = false;
			}
			else
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(this.GetSid(), 0);
				if (!identity.User.Equals(securityIdentifier))
				{
					ULS.SendTraceTag(8790347U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's SID does NOT match the token SID. IdentitySid: '{0}', TokenSid: '{1}'.", new object[] { identity.User, securityIdentifier });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(8790348U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's SID matches the token SID. IdentitySid: '{0}', TokenSid: '{1}'.", new object[] { identity.User, securityIdentifier });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600EF29 RID: 61225 RVA: 0x005DC190 File Offset: 0x005DA390
		private bool CompareWithIdentity(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				ULS.SendTraceTag(8790349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is null.");
				throw new ArgumentNullException("identity");
			}
			bool flag;
			if (this.IsWindowsAuthentication)
			{
				ULS.SendTraceTag(8790350U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The SPUserToken is not claims auth but identity is for claims auth.");
				if (!SPKillSwitch.IsActivated(SPUserToken.LoggingWindowsAuthTokenForClaimsIdentity, "03/12/2018", "Log user key from claims identity and token SID from Windows Auth token."))
				{
					try
					{
						string userKeyString = SPClaimUserKeyUtility.GetUserKeyString(identity);
						SecurityIdentifier securityIdentifier = new SecurityIdentifier(this.GetSid(), 0);
						ULS.SendTraceTag(36549531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Claims identity User Key, Claims identity User Name and Windows Auth Token SID are '{0}', '{1}' and '{2}'.", new object[] { userKeyString, identity.Name, securityIdentifier });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36549532U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception logging user key from claims identity and token SID from Windows Auth token. Exception: '{0}'.", new object[] { ex });
					}
				}
				flag = false;
			}
			else
			{
				string claimsUserKey = this.GetClaimsUserKey();
				string userKeyString2 = SPClaimUserKeyUtility.GetUserKeyString(identity);
				if (!string.Equals(claimsUserKey, userKeyString2, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(8790351U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's user key does NOT match the token user key. IdentityUserKey: '{0}', TokenUserKey: '{1}'.", new object[] { userKeyString2, claimsUserKey });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(8790352U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "The idenity's user key matches the token user key. IdentityUserKey: '{0}', TokenUserKey: '{1}'.", new object[] { userKeyString2, claimsUserKey });
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600EF2A RID: 61226 RVA: 0x005DC30C File Offset: 0x005DA50C
		public bool CompareWithIdentity(IIdentity identity)
		{
			if (identity == null)
			{
				ULS.SendTraceTag(8790353U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is null.");
				throw new ArgumentNullException("identity");
			}
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			WindowsIdentity windowsIdentity = identity as WindowsIdentity;
			bool flag;
			if (windowsIdentity != null)
			{
				flag = this.CompareWithIdentity(windowsIdentity);
			}
			else if (claimsIdentity != null)
			{
				flag = this.CompareWithIdentity(claimsIdentity);
			}
			else
			{
				ULS.SendTraceTag(8790354U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The identity is not a handled type. IdentityType: '{0}'.", new object[] { identity.GetType() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600EF2B RID: 61227 RVA: 0x005DC394 File Offset: 0x005DA594
		private static byte[] GetTokenBytes(byte[] userSid, bool claimsAuthenticationMode, int sidsByteSize, List<byte[]> groupSids)
		{
			int num = ((groupSids == null) ? 0 : groupSids.Count);
			byte[] array = new byte[44 + userSid.Length + sidsByteSize + 8 * num];
			int num2 = 0;
			DateTime dateTime = new DateTime(1899, 1, 1, 0, 0, 0, 0, new GregorianCalendar(), DateTimeKind.Utc);
			long num3 = (long)DateTime.UtcNow.Subtract(dateTime).TotalSeconds;
			num2 = SPUserToken.CopyIntegerIntoByteArray(num3, 8, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)array.Length, 4, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)((ulong)(-353636625)), 4, array, num2);
			int num4 = (claimsAuthenticationMode ? 3 : 1);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)num4, 4, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)userSid.Length, 4, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)(4 + sidsByteSize + 8 * num), 4, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)((ulong)(-623124769)), 4, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray(1L, 4, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray(0L, 4, array, num2);
			num2 = SPUserToken.CopyBytesIntoByteArray(userSid, array, num2);
			num2 = SPUserToken.CopyIntegerIntoByteArray((long)num, 4, array, num2);
			if (num > 0)
			{
				int num5 = 4 + 8 * num;
				foreach (byte[] array2 in groupSids)
				{
					num2 = SPUserToken.CopyIntegerIntoByteArray((long)num5, 4, array, num2);
					num5 += array2.Length;
					num2 = SPUserToken.CopyIntegerIntoByteArray((long)array2.Length, 4, array, num2);
				}
				foreach (byte[] array3 in groupSids)
				{
					num2 = SPUserToken.CopyBytesIntoByteArray(array3, array, num2);
				}
			}
			return array;
		}

		// Token: 0x17004927 RID: 18727
		// (get) Token: 0x0600EF2C RID: 61228 RVA: 0x005DC538 File Offset: 0x005DA738
		public static SPUserToken SystemAccount
		{
			get
			{
				byte[] nullSid = SPUserToken.NullSid;
				byte[] tokenBytes = SPUserToken.GetTokenBytes(nullSid, false, 0, null);
				return new SPUserToken(tokenBytes);
			}
		}

		// Token: 0x17004928 RID: 18728
		// (get) Token: 0x0600EF2D RID: 61229 RVA: 0x005DC55C File Offset: 0x005DA75C
		internal bool HasAppPrincipal
		{
			get
			{
				if (this.m_token == null || this.m_token.Length < 40)
				{
					return false;
				}
				int num = BitConverter.ToInt32(this.m_token, 32);
				return num > 1;
			}
		}

		// Token: 0x17004929 RID: 18729
		// (get) Token: 0x0600EF2E RID: 61230 RVA: 0x005DC594 File Offset: 0x005DA794
		internal bool IsWindowsAuthentication
		{
			get
			{
				if (this.m_token == null)
				{
					return false;
				}
				int num = BitConverter.ToInt32(this.m_token, 16);
				return num == 1;
			}
		}

		// Token: 0x1700492A RID: 18730
		// (get) Token: 0x0600EF2F RID: 61231 RVA: 0x005DC5C0 File Offset: 0x005DA7C0
		public bool IsSystemAccount
		{
			get
			{
				if (this.IsAnonymous)
				{
					return false;
				}
				int sidSize = this.GetSidSize();
				if (SPUserToken.NullSid.Length != sidSize)
				{
					return false;
				}
				int i = 40;
				int num = 0;
				while (i < 40 + sidSize)
				{
					if (this.m_token[i] != SPUserToken.NullSid[num])
					{
						return false;
					}
					i++;
					num++;
				}
				return true;
			}
		}

		// Token: 0x1700492B RID: 18731
		// (get) Token: 0x0600EF30 RID: 61232 RVA: 0x005DC614 File Offset: 0x005DA814
		internal bool IsAppAccount
		{
			get
			{
				return !this.IsAnonymous && SPApplicationOnlyIdentity.IsSharePointApplicationIdentity(this);
			}
		}

		// Token: 0x1700492C RID: 18732
		// (get) Token: 0x0600EF31 RID: 61233 RVA: 0x005DC626 File Offset: 0x005DA826
		internal bool IsAnonymous
		{
			get
			{
				return null == this.BinaryToken;
			}
		}

		// Token: 0x0600EF32 RID: 61234 RVA: 0x005DC634 File Offset: 0x005DA834
		private static byte[] GetNullSidByteArray()
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NullSid, null);
			byte[] array = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(array, 0);
			return array;
		}

		// Token: 0x0600EF33 RID: 61235 RVA: 0x005DC660 File Offset: 0x005DA860
		private int GetSidSize()
		{
			return BitConverter.ToInt32(this.m_token, 20);
		}

		// Token: 0x0600EF34 RID: 61236 RVA: 0x005DC67C File Offset: 0x005DA87C
		internal byte[] GetSid()
		{
			int sidSize = this.GetSidSize();
			byte[] array = new byte[sidSize];
			Buffer.BlockCopy(this.m_token, 40, array, 0, sidSize);
			return array;
		}

		// Token: 0x0600EF35 RID: 61237 RVA: 0x005DC6A8 File Offset: 0x005DA8A8
		internal static SPAppPrincipalToken GetAppPrincipalToken(byte[] userToken)
		{
			if (userToken == null)
			{
				return null;
			}
			if (userToken.Length < 40)
			{
				ULS.SendTraceTag(816066U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The user token's length {0} is less than {1}.", new object[] { userToken.Length, 40 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			int num = BitConverter.ToInt32(userToken, 8);
			if (num != userToken.Length)
			{
				ULS.SendTraceTag(816067U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The length of the token {0} does not match the specified size in the token {1}.", new object[] { userToken.Length, num });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			int num2 = BitConverter.ToInt32(userToken, 20);
			int num3 = BitConverter.ToInt32(userToken, 24);
			int num4 = BitConverter.ToInt32(userToken, 36);
			int num5 = BitConverter.ToInt32(userToken, 32);
			if (num != num2 + num3 + num4 + 40)
			{
				ULS.SendTraceTag(816068U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The size of the token {0} does not match the specified sizes in the token. cbSide={1}, cbGroups={2}, cbAppPrincipal={3}", new object[] { num, num2, num3, num4 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			if (num5 == 0 || num5 == 1)
			{
				return null;
			}
			if (num4 == 0)
			{
				ULS.SendTraceTag(816069U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal type is {0} but the size of app principal is zero.", new object[] { num5 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			string @string = Encoding.Unicode.GetString(userToken, num2 + num3 + 40, num4);
			string text = @string;
			string text2 = string.Empty;
			if (string.IsNullOrWhiteSpace(@string))
			{
				ULS.SendTraceTag(4764561U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal type is {0} but the value is null or empty.", new object[] { num5 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			string[] array = @string.Split(SPUserToken.s_AppPrincipalNamePermissionsSeperators, StringSplitOptions.None);
			switch (array.Length)
			{
			case 1:
				text = array[0];
				break;
			case 2:
				if (string.IsNullOrWhiteSpace(array[0]) && string.IsNullOrWhiteSpace(array[1]))
				{
					ULS.SendTraceTag(4764562U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal and perms token '{0}' is invalid.", new object[] { text });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
				}
				text = array[0];
				text2 = array[1];
				ULS.SendTraceTag(4764563U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The app principal perms are {0}.", new object[] { text2 });
				break;
			default:
				ULS.SendTraceTag(4764564U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal and perms token '{0}' is invalid.", new object[] { text });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			ULS.SendTraceTag(4764565U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The app principal name is {0}.", new object[] { text });
			SPAppPrincipalToken spappPrincipalToken;
			if (num5 == 2)
			{
				spappPrincipalToken = SPAppPrincipalToken.FromAppPrincipalName(text, text2);
			}
			else
			{
				if (num5 != 3)
				{
					ULS.SendTraceTag(816070U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The app principal type {0} specified in the token is not valid.", new object[] { num5 });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
				}
				spappPrincipalToken = SPAppPrincipalToken.FromHostHeaderName(text, text2);
			}
			return spappPrincipalToken;
		}

		// Token: 0x0600EF36 RID: 61238 RVA: 0x005DCA60 File Offset: 0x005DAC60
		internal static byte[] AttachAppPrincipalToken(byte[] userToken, SPAppPrincipalToken currentAppPrincipalToken, bool currentAppPrincipalTokenSuppressed)
		{
			if (currentAppPrincipalTokenSuppressed && currentAppPrincipalToken != null)
			{
				ULS.SendTraceTag(1392909U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current app principal token is suppressed, but the current app principal token is not null.");
				throw SPUtility.GetStandardArgumentException("currentAppPrincipalToken");
			}
			if (userToken == null)
			{
				return userToken;
			}
			if (userToken.Length < 40)
			{
				ULS.SendTraceTag(816071U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The user token's length {0} is less than {1}.", new object[] { userToken.Length, 40 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			int num = BitConverter.ToInt32(userToken, 8);
			if (num != userToken.Length)
			{
				ULS.SendTraceTag(816072U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The length of the token {0} does not match the specified size in the token {1}.", new object[] { userToken.Length, num });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			int num2 = BitConverter.ToInt32(userToken, 20);
			int num3 = BitConverter.ToInt32(userToken, 24);
			int num4 = BitConverter.ToInt32(userToken, 36);
			int num5 = BitConverter.ToInt32(userToken, 32);
			if (num != num2 + num3 + num4 + 40)
			{
				ULS.SendTraceTag(816073U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The size of the token {0} does not match the specified sizes in the token. cbSide={1}, cbGroups={2}, cbAppPrincipal={3}", new object[] { num, num2, num3, num4 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUserToken", new object[0]));
			}
			if (currentAppPrincipalToken == null)
			{
				if (num5 == 0 || currentAppPrincipalTokenSuppressed)
				{
					SPUserToken.SetAppPrincipalType(userToken, 1);
				}
				return userToken;
			}
			string text = string.Empty;
			if (!string.IsNullOrWhiteSpace(currentAppPrincipalToken.AppPrincipalPerms))
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
				{
					currentAppPrincipalToken.Name,
					SPUserToken.s_AppPrincipalNamePermissionsSeperators[0],
					currentAppPrincipalToken.AppPrincipalPerms
				});
			}
			else
			{
				text = currentAppPrincipalToken.Name;
			}
			byte[] bytes = Encoding.Unicode.GetBytes(text);
			if (bytes.Length == num4 && num5 == (int)currentAppPrincipalToken.AppPrincipalType && SPUserToken.CompareBinary(userToken, num - num4, bytes, 0, bytes.Length))
			{
				return userToken;
			}
			byte[] array = new byte[userToken.Length - num4 + bytes.Length];
			Buffer.BlockCopy(userToken, 0, array, 0, num - num4);
			Buffer.BlockCopy(bytes, 0, array, num - num4, bytes.Length);
			num5 = (int)currentAppPrincipalToken.AppPrincipalType;
			num = array.Length;
			num4 = bytes.Length;
			SPUserToken.SetAppPrincipalType(array, num5);
			byte[] array2 = BitConverter.GetBytes(num);
			Buffer.BlockCopy(array2, 0, array, 8, 4);
			array2 = BitConverter.GetBytes(num4);
			Buffer.BlockCopy(array2, 0, array, 36, 4);
			return array;
		}

		// Token: 0x0600EF37 RID: 61239 RVA: 0x005DCCFC File Offset: 0x005DAEFC
		private static void SetAppPrincipalType(byte[] token, int appPrincipalType)
		{
			byte[] bytes = BitConverter.GetBytes(appPrincipalType);
			Buffer.BlockCopy(bytes, 0, token, 32, 4);
		}

		// Token: 0x0600EF38 RID: 61240 RVA: 0x005DCD1C File Offset: 0x005DAF1C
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

		// Token: 0x0600EF39 RID: 61241 RVA: 0x005DCD48 File Offset: 0x005DAF48
		public SPUserToken(IIdentity identity, Uri contextUri)
		{
			IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
			if (claimsIdentity == null)
			{
				throw new ArgumentException(SPResource.GetString("SPUserTokenArgumentInvalid", new object[0]));
			}
			if (!claimsIdentity.IsAuthenticated)
			{
				return;
			}
			SPWebApplication spwebApplication = SPWebApplication.Lookup(contextUri);
			if (spwebApplication == null)
			{
				throw new ArgumentException();
			}
			byte[] array = null;
			List<byte[]> list = new List<byte[]>();
			int num = 0;
			if (!spwebApplication.UseClaimsAuthentication)
			{
				if (SPIdentityModelMigration.UseIdfxCodeKillswitch)
				{
					using (IEnumerator<Claim> enumerator = claimsIdentity.Claims.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Claim claim = enumerator.Current;
							string claimType;
							if ((claimType = claim.ClaimType) != null)
							{
								if (!(claimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid"))
								{
									if (!(claimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid") && !(claimType == "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid"))
									{
										continue;
									}
								}
								else
								{
									try
									{
										SecurityIdentifier securityIdentifier = new SecurityIdentifier(claim.Value);
										array = new byte[securityIdentifier.BinaryLength];
										securityIdentifier.GetBinaryForm(array, 0);
										continue;
									}
									catch (IdentityNotMappedException)
									{
										continue;
									}
								}
								try
								{
									SecurityIdentifier securityIdentifier2 = new SecurityIdentifier(claim.Value);
									byte[] array2 = new byte[securityIdentifier2.BinaryLength];
									securityIdentifier2.GetBinaryForm(array2, 0);
									list.Add(array2);
									num += securityIdentifier2.BinaryLength;
								}
								catch (IdentityNotMappedException)
								{
									ULS.SendTraceTag(1680879981U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "ConvertClaimsIdentityToSharePointUserToken encountered an invalid Group SID: {0}.", new object[] { claim.Value });
								}
							}
						}
						goto IL_027C;
					}
				}
				foreach (Claim claim2 in claimsIdentity.Claims)
				{
					if (SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.PrimarySid))
					{
						try
						{
							SecurityIdentifier securityIdentifier3 = new SecurityIdentifier(claim2.Value);
							array = new byte[securityIdentifier3.BinaryLength];
							securityIdentifier3.GetBinaryForm(array, 0);
							continue;
						}
						catch (IdentityNotMappedException)
						{
							continue;
						}
					}
					if (!SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.GroupSid))
					{
						if (!SPClaimTypes.Equals(claim2.ClaimType, SPClaimTypes.PrimaryGroupSid))
						{
							continue;
						}
					}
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
						ULS.SendTraceTag(36320589U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "ConvertClaimsIdentityToSharePointUserToken encountered an invalid Group SID: {0}.", new object[] { claim2.Value });
					}
				}
				IL_027C:
				if (array == null)
				{
					throw new InvalidOperationException();
				}
			}
			else
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				array = SPUtility.GetBinaryUserId(local.GetUserIdentifierEncodedClaim(identity));
				string[] rolesForUser = SPClaimsAuthRoleProvider.GetRolesForUser(claimsIdentity);
				if (rolesForUser != null)
				{
					foreach (string text in rolesForUser)
					{
						byte[] binaryUserId = SPUtility.GetBinaryUserId(SPUtility.FormatAccountName("c", text));
						list.Add(binaryUserId);
						num += binaryUserId.Length;
					}
				}
			}
			this.m_token = SPUserToken.GetTokenBytes(array, spwebApplication.UseClaimsAuthentication, num, list);
		}

		// Token: 0x0600EF3A RID: 61242 RVA: 0x005DD0A0 File Offset: 0x005DB2A0
		private static int CopyIntegerIntoByteArray(long number, int bytesToUse, byte[] bytesTarget, int offset)
		{
			for (int i = 0; i < bytesToUse; i++)
			{
				bytesTarget[offset++] = (byte)(number & 255L);
				number >>= 8;
			}
			return offset;
		}

		// Token: 0x0600EF3B RID: 61243 RVA: 0x005DD0D0 File Offset: 0x005DB2D0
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

		// Token: 0x0600EF3C RID: 61244 RVA: 0x005DD108 File Offset: 0x005DB308
		internal string GetClaimsUserLoginName()
		{
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			string text;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseUnifiedTokenKeyCode))
			{
				if (this.IsWindowsAuthentication)
				{
					ULS.SendTraceTag(7132959U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Token is for a windows account.");
					return null;
				}
				text = this.GetUserKeyFromToken();
				if (!SPClaimProviderManager.IsEncodedClaim(text))
				{
					ULS.SendTraceTag(8196614U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "User key is not an encoded claim. UserKey: '{0}'.", new object[] { text });
					return null;
				}
			}
			else
			{
				bool flag = this.m_token[16] == 1;
				if (flag)
				{
					ULS.SendTraceTag(8447834U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token is for a windows account.");
					return null;
				}
				int num = (int)this.m_token[20] + (int)this.m_token[21] * 256;
				text = Encoding.UTF8.GetString(this.m_token, 40, num);
				if (!SPClaimProviderManager.IsEncodedClaim(text))
				{
					ULS.SendTraceTag(8447835U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetClaimsUserLoginName: Not a claims user.");
					return null;
				}
			}
			SPClaim spclaim = local.DecodeClaim(text);
			ULS.SendTraceTag(8447836U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Decoded claim: ClaimType: '{0}', OriginalIssuer: '{1}', Value: '{2}', ValueType: '{3}'", new object[] { spclaim.ClaimType, spclaim.OriginalIssuer, spclaim.Value, spclaim.ValueType });
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(spclaim.OriginalIssuer);
			SPOriginalIssuerType sporiginalIssuerType = issuerType;
			string text2;
			if (sporiginalIssuerType != SPOriginalIssuerType.Forms)
			{
				if (sporiginalIssuerType != SPOriginalIssuerType.TrustedProvider)
				{
					if (sporiginalIssuerType != SPOriginalIssuerType.Windows)
					{
						ULS.SendTraceTag(1731685687U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Unknown original issuer type. UserKey: '{0}'.", new object[] { text });
						return null;
					}
				}
				else
				{
					SPSecurityTokenServiceManager local2 = SPSecurityTokenServiceManager.Local;
					SPLoginProviderBase loginProviderByName = local2.GetLoginProviderByName(SPOriginalIssuers.GetIssuerIdentifier(spclaim.OriginalIssuer));
					if (loginProviderByName == null)
					{
						ULS.SendTraceTag(1731685686U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Could not find trusted provider to match user. UserKey: '{0}'.", new object[] { text });
						return null;
					}
					text2 = loginProviderByName.IdentityClaimTypeInformation.MappedClaimType;
					goto IL_01EF;
				}
			}
			text2 = SPClaimTypes.UserLogonName;
			IL_01EF:
			ULS.SendTraceTag(8447837U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetClaimsUserLoginName: SPOriginalIssuerType '{0}', claim type '{1}'", new object[]
			{
				issuerType.ToString(),
				text2
			});
			if (!SPClaimEncodingManager.IsEncodedClaimUser(text))
			{
				ULS.SendTraceTag(8196617U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Token for non-user claims entity. Key and name are identical. UserName: '{0}'.", new object[] { text });
				return text;
			}
			ULS.SendTraceTag(8447838U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Determined that the claim indicates a user account, attempting to fetch claim.");
			string text3;
			if (this.TryFindClaimNoClaimsAuthCheck(text2, out text3))
			{
				ULS.SendTraceTag(8196615U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Found user name claim for token. UserName: '{0}'.", new object[] { text3 });
				return text3;
			}
			ULS.SendTraceTag(8196616U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Did not find user name claim for token. ClaimToSearchFor: '{0}'.", new object[] { text2 });
			this.TryLogTokenClaims();
			throw new InvalidOperationException();
		}

		// Token: 0x0600EF3D RID: 61245 RVA: 0x005DD3E8 File Offset: 0x005DB5E8
		private string GetUserKeyFromToken()
		{
			if (this.m_token == null)
			{
				ULS.SendTraceTag(7132960U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "No token available.");
				throw new InvalidOperationException();
			}
			int num = (int)this.m_token[20] + (int)this.m_token[21] * 256;
			return Encoding.UTF8.GetString(this.m_token, 40, num);
		}

		// Token: 0x0600EF3E RID: 61246 RVA: 0x005DD44C File Offset: 0x005DB64C
		internal string GetClaimsUserKey()
		{
			if (this.m_token == null)
			{
				ULS.SendTraceTag(6366721U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "No token available.");
				throw new InvalidOperationException();
			}
			if (this.IsWindowsAuthentication)
			{
				ULS.SendTraceTag(6366722U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Token is for a windows account.");
				throw new InvalidOperationException();
			}
			string userKeyFromToken = this.GetUserKeyFromToken();
			if (string.IsNullOrEmpty(userKeyFromToken))
			{
				ULS.SendTraceTag(6366723U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not decode token user key.");
				throw new InvalidOperationException();
			}
			if (SPClaimEncodingManager.IsEncodedClaimNonUser(userKeyFromToken))
			{
				ULS.SendTraceTag(7132961U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Got user key for non-user token. UserKey: '{0}'.", new object[] { userKeyFromToken });
			}
			else
			{
				if (!SPClaimUserKeyUtility.IsUserKeyString(userKeyFromToken))
				{
					ULS.SendTraceTag(6366724U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "User key value from token is not a user key so throwing. UserKey: '{0}'.", new object[] { userKeyFromToken });
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(6366726U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from token. UserKey: '{0}'.", new object[] { userKeyFromToken });
			}
			return userKeyFromToken;
		}

		// Token: 0x0600EF3F RID: 61247 RVA: 0x005DD54C File Offset: 0x005DB74C
		private bool TryFindClaimNoClaimsAuthCheck(string claimTypeToSearchFor, out string userEncodedClaim)
		{
			bool flag = false;
			userEncodedClaim = null;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseUnifiedTokenClaimCode))
			{
				using (IEnumerator<SPClaim> enumerator = this.EnumerateClaims().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPClaim spclaim = enumerator.Current;
						if (SPClaimTypes.Equals(claimTypeToSearchFor, spclaim.ClaimType))
						{
							userEncodedClaim = spclaim.ToEncodedString();
							flag = true;
							break;
						}
					}
					return flag;
				}
			}
			SPClaimProviderManager local = SPClaimProviderManager.Local;
			int num = (int)(40 + this.m_token[20]) + (int)this.m_token[21] * 256 + (int)this.m_token[22] * 256 * 256 + (int)this.m_token[23] * 256 * 256 * 256;
			if (num < this.m_token.Length)
			{
				int num2 = (int)this.m_token[num] + (int)this.m_token[num + 1] * 256 + (int)this.m_token[num + 2] * 256 * 256 + (int)this.m_token[num + 3] * 256 * 256 * 256;
				for (int i = 0; i < num2; i++)
				{
					int num3 = num + (int)this.m_token[num + 4 + i * 8] + (int)this.m_token[num + 4 + i * 8 + 1] * 256 + (int)this.m_token[num + 4 + i * 8 + 2] * 256 * 256 + (int)this.m_token[num + 4 + i * 8 + 3] * 256 * 256 * 256;
					int num4 = (int)this.m_token[num + 8 + i * 8] + (int)this.m_token[num + 8 + i * 8 + 1] * 256 + (int)this.m_token[num + 8 + i * 8 + 2] * 256 * 256 + (int)this.m_token[num + 8 + i * 8 + 3] * 256 * 256 * 256;
					string @string = Encoding.UTF8.GetString(this.m_token, num3, num4);
					SPClaim spclaim2 = local.DecodeClaim(@string);
					if (SPClaimTypes.Equals(claimTypeToSearchFor, spclaim2.ClaimType))
					{
						userEncodedClaim = spclaim2.ToEncodedString();
						return true;
					}
				}
			}
			userEncodedClaim = null;
			return false;
		}

		// Token: 0x0600EF40 RID: 61248 RVA: 0x005DD7A8 File Offset: 0x005DB9A8
		internal bool TryFindClaim(string claimTypeToSearchFor, out string userEncodedClaim)
		{
			userEncodedClaim = null;
			string text;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseUnifiedTokenKeyCode))
			{
				if (this.IsWindowsAuthentication)
				{
					ULS.SendTraceTag(7132962U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Token is for a windows account.");
					return false;
				}
				text = this.GetUserKeyFromToken();
			}
			else
			{
				bool flag = this.m_token[16] == 1;
				if (flag)
				{
					return false;
				}
				int num = (int)this.m_token[20] + (int)this.m_token[21] * 256;
				text = Encoding.UTF8.GetString(this.m_token, 40, num);
			}
			return SPClaimProviderManager.IsEncodedClaim(text) && this.TryFindClaimNoClaimsAuthCheck(claimTypeToSearchFor, out userEncodedClaim);
		}

		// Token: 0x0600EF41 RID: 61249 RVA: 0x005DDC9C File Offset: 0x005DBE9C
		private IEnumerable<SPClaim> EnumerateClaims()
		{
			if (this.m_token == null)
			{
				ULS.SendTraceTag(8196618U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Token is null.");
				yield return null;
			}
			else if (this.GroupsOffset == -1)
			{
				ULS.SendTraceTag(8196619U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not get claims offset from token.");
				yield return null;
			}
			else if (this.GroupsOffset >= this.m_token.Length)
			{
				ULS.SendTraceTag(8196620U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Offset for claims is greater than token size. Offset: '{0}', TokenSize: '{1}'.", new object[]
				{
					this.GroupsOffset,
					this.m_token.Length
				});
				yield return null;
			}
			else
			{
				SPClaimProviderManager claimMgr = SPClaimProviderManager.Local;
				int groupCount = (int)this.m_token[this.GroupsOffset] + (int)this.m_token[this.GroupsOffset + 1] * 256 + (int)this.m_token[this.GroupsOffset + 2] * 256 * 256 + (int)this.m_token[this.GroupsOffset + 3] * 256 * 256 * 256;
				for (int i = 0; i < groupCount; i++)
				{
					int offset = this.GroupsOffset + (int)this.m_token[this.GroupsOffset + 4 + i * 8] + (int)this.m_token[this.GroupsOffset + 4 + i * 8 + 1] * 256 + (int)this.m_token[this.GroupsOffset + 4 + i * 8 + 2] * 256 * 256 + (int)this.m_token[this.GroupsOffset + 4 + i * 8 + 3] * 256 * 256 * 256;
					int sidSize = (int)this.m_token[this.GroupsOffset + 8 + i * 8] + (int)this.m_token[this.GroupsOffset + 8 + i * 8 + 1] * 256 + (int)this.m_token[this.GroupsOffset + 8 + i * 8 + 2] * 256 * 256 + (int)this.m_token[this.GroupsOffset + 8 + i * 8 + 3] * 256 * 256 * 256;
					string encodedClaim = Encoding.UTF8.GetString(this.m_token, offset, sidSize);
					SPClaim decodedClaim = claimMgr.DecodeClaim(encodedClaim);
					yield return decodedClaim;
				}
			}
			yield break;
		}

		// Token: 0x0600EF42 RID: 61250 RVA: 0x005DDCBC File Offset: 0x005DBEBC
		private void TryLogTokenClaims()
		{
			try
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.LogSPUserTokenClaimsOnFailure))
				{
					foreach (SPClaim spclaim in this.EnumerateClaims())
					{
						ULS.SendTraceTag(8196621U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Claim in token. Claim: '{0}'.", new object[] { spclaim.ToString(true) });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8196622U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception logging claims from the token. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x0600EF43 RID: 61251 RVA: 0x005DDD6C File Offset: 0x005DBF6C
		internal void TryLogAllTokenClaims()
		{
			try
			{
				string text = "";
				foreach (SPClaim spclaim in this.EnumerateClaims())
				{
					text = text + ", " + spclaim.ToString();
				}
				ULS.SendTraceTag(34748570U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Claims in token: '<name>{0}</name>'.", new object[] { text });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34748571U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception logging claims from the token. Exception: '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x040095CB RID: 38347
		private static readonly Guid LoggingWindowsAuthTokenForClaimsIdentity = new Guid("749bdf8c-8f78-4498-b843-0792f63596ce");

		// Token: 0x040095CC RID: 38348
		private byte[] m_token;

		// Token: 0x040095CD RID: 38349
		private int m_GroupOffset = -1;

		// Token: 0x040095CE RID: 38350
		private static byte[] s_nullSid;

		// Token: 0x040095CF RID: 38351
		private static readonly char[] s_AppPrincipalNamePermissionsSeperators = new char[] { ';' };
	}
}
