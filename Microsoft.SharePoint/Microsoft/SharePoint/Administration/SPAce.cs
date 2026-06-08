using System;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000708 RID: 1800
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAce<T>
	{
		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x0600460F RID: 17935 RVA: 0x0022B579 File Offset: 0x00229779
		// (set) Token: 0x06004610 RID: 17936 RVA: 0x0022B581 File Offset: 0x00229781
		public T DenyRightsMask
		{
			get
			{
				return this.m_DenyRightsMask;
			}
			set
			{
				this.m_DenyRightsMask = value;
			}
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06004611 RID: 17937 RVA: 0x0022B58A File Offset: 0x0022978A
		// (set) Token: 0x06004612 RID: 17938 RVA: 0x0022B592 File Offset: 0x00229792
		public T GrantRightsMask
		{
			get
			{
				return this.m_GrantRightsMask;
			}
			set
			{
				this.m_GrantRightsMask = value;
			}
		}

		// Token: 0x1700132D RID: 4909
		// (get) Token: 0x06004613 RID: 17939 RVA: 0x0022B59C File Offset: 0x0022979C
		// (set) Token: 0x06004614 RID: 17940 RVA: 0x0022B7E8 File Offset: 0x002299E8
		public string DisplayName
		{
			get
			{
				if (this.IsWindowsAuthenticationMode)
				{
					string text = null;
					try
					{
						bool flag;
						text = SPUtility.GetFullNameFromLoginEx(this.PrincipalName, out flag);
					}
					catch
					{
					}
					if (!string.IsNullOrEmpty(text) && !SPUtility.StsCompareStrings(this.m_DisplayName, text))
					{
						ULS.SendTraceTag(1630615140U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce DisplayName found {0} display name renamed to {1}. Using new display name.", new object[] { this.m_DisplayName, text });
						this.m_DisplayName = text;
					}
				}
				else if (SPClaimEncodingManager.IsEncodedClaim(this.m_PrincipalName))
				{
					string text2 = null;
					SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(this.m_PrincipalName);
					if (spclaim != null)
					{
						if (SPActiveDirectoryClaimProvider.IsUserClaim(spclaim))
						{
							try
							{
								bool flag2;
								text2 = SPUtility.GetFullNameFromLoginEx(spclaim.Value, out flag2);
								goto IL_01FB;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1718448182U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce encoded user claim {0} cannot be resolved. {1}", new object[]
								{
									this.m_PrincipalName,
									ex.ToString()
								});
								text2 = spclaim.Value;
								goto IL_01FB;
							}
						}
						if (SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(spclaim))
						{
							NTAccount ntaccount = null;
							try
							{
								SecurityIdentifier securityIdentifier = new SecurityIdentifier(spclaim.Value);
								ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
								bool flag3;
								text2 = SPUtility.GetFullNameFromLoginEx(ntaccount.ToString(), out flag3);
								goto IL_01FB;
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(1718448183U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce encoded security group claim {0} cannot be resolved. {1}", new object[]
								{
									this.m_PrincipalName,
									ex2.ToString()
								});
								if (null != ntaccount)
								{
									text2 = ntaccount.ToString();
								}
								goto IL_01FB;
							}
						}
						if (SPSystemClaimProvider.IsFarmClaim(spclaim))
						{
							text2 = SPSystemClaimProvider.GetFarmClaimDisplayValue(spclaim);
						}
						else if (object.Equals(spclaim, SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true)))
						{
							text2 = SPResource.GetString("AllUsersAuthenticatedClaimValue", new object[0]);
						}
						else if (SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.IdentityProvider))
						{
							text2 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { spclaim.Value });
						}
					}
					IL_01FB:
					if (string.IsNullOrEmpty(text2))
					{
						text2 = this.m_PrincipalName;
					}
					this.m_DisplayName = text2;
				}
				return this.m_DisplayName;
			}
			set
			{
				if (value != null && value.Length > SPAce<T>.MaximumDisplayNameLength)
				{
					throw new ArgumentException();
				}
				this.m_DisplayName = value;
			}
		}

		// Token: 0x1700132E RID: 4910
		// (get) Token: 0x06004615 RID: 17941 RVA: 0x0022B807 File Offset: 0x00229A07
		internal string Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x1700132F RID: 4911
		// (get) Token: 0x06004616 RID: 17942 RVA: 0x0022B80F File Offset: 0x00229A0F
		public bool IsWindowsAuthenticationMode
		{
			get
			{
				return SPIdentifierType.SecurityIdentifier == this.m_BinaryIdType;
			}
		}

		// Token: 0x17001330 RID: 4912
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x0022B81C File Offset: 0x00229A1C
		public string PrincipalName
		{
			get
			{
				if (this.IsWindowsAuthenticationMode)
				{
					string text = null;
					try
					{
						SecurityIdentifier securityIdentifier = new SecurityIdentifier(this.RawSid, 0);
						NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
						text = ntaccount.ToString();
					}
					catch (IdentityNotMappedException ex)
					{
						ULS.SendTraceTag(1647539555U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce PrincipalName {0} cannot be resolved. This ACE will not be effective. {1}", new object[]
						{
							this.m_PrincipalName,
							ex.ToString()
						});
					}
					if (text != null && !SPUtility.StsCompareStrings(this.m_PrincipalName, text))
					{
						ULS.SendTraceTag(1630615141U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce PrincipalName found {0} account renamed to {1}. Using new name.", new object[] { this.m_PrincipalName, text });
						this.m_PrincipalName = text;
					}
				}
				return this.m_PrincipalName;
			}
		}

		// Token: 0x17001331 RID: 4913
		// (get) Token: 0x06004618 RID: 17944 RVA: 0x0022B8F8 File Offset: 0x00229AF8
		public byte[] RawSid
		{
			get
			{
				byte[] array = null;
				if (this.IsWindowsAuthenticationMode)
				{
					array = this.m_BinaryId;
				}
				return array;
			}
		}

		// Token: 0x17001332 RID: 4914
		// (get) Token: 0x06004619 RID: 17945 RVA: 0x0022B918 File Offset: 0x00229B18
		internal string StringSid
		{
			get
			{
				string text = null;
				if (this.RawSid != null)
				{
					text = SPGlobal.ConvertSidToStringSid(this.RawSid);
				}
				return text;
			}
		}

		// Token: 0x17001333 RID: 4915
		// (get) Token: 0x0600461A RID: 17946 RVA: 0x0022B93C File Offset: 0x00229B3C
		public byte[] BinaryId
		{
			get
			{
				return this.m_BinaryId;
			}
		}

		// Token: 0x17001334 RID: 4916
		// (get) Token: 0x0600461B RID: 17947 RVA: 0x0022B944 File Offset: 0x00229B44
		public SPIdentifierType BinaryIdType
		{
			get
			{
				return this.m_BinaryIdType;
			}
		}

		// Token: 0x0600461C RID: 17948 RVA: 0x0022B94C File Offset: 0x00229B4C
		internal SPAce(string principalName, string displayName, SPIdentifierType identifierType, byte[] identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (identifierType != SPIdentifierType.SecurityIdentifier && SPIdentifierType.UserKey != identifierType)
			{
				throw new ArgumentException(null, "identifierType");
			}
			this.m_PrincipalName = principalName.ToLowerInvariant();
			this.m_DisplayName = displayName;
			this.m_BinaryIdType = identifierType;
			this.m_BinaryId = identifier;
			StringBuilder stringBuilder = new StringBuilder(this.m_BinaryId.Length * 2);
			for (int i = 0; i < this.m_BinaryId.Length; i++)
			{
				stringBuilder.AppendFormat("{0:X2}", this.m_BinaryId[i]);
			}
			this.m_Id = stringBuilder.ToString();
		}

		// Token: 0x04002C74 RID: 11380
		private static readonly int MaximumDisplayNameLength = 512;

		// Token: 0x04002C75 RID: 11381
		internal string m_DisplayName;

		// Token: 0x04002C76 RID: 11382
		private string m_PrincipalName;

		// Token: 0x04002C77 RID: 11383
		private T m_GrantRightsMask;

		// Token: 0x04002C78 RID: 11384
		private T m_DenyRightsMask;

		// Token: 0x04002C79 RID: 11385
		private byte[] m_BinaryId;

		// Token: 0x04002C7A RID: 11386
		private SPIdentifierType m_BinaryIdType;

		// Token: 0x04002C7B RID: 11387
		private string m_Id;
	}
}
