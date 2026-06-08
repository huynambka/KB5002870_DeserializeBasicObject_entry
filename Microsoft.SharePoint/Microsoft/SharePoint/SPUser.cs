using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E2 RID: 5858
	[SubsetCallableType]
	[ClientCallableType(Name = "User", ServerTypeId = "{ae70d2a4-ec46-4ed9-9b1e-9d0245754463}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "LoginName", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", PutUpdateMethodClientName = "Update", SampleUrl = "{apiroot}/web/sitegroups({groupid})/users({loginname})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUser : SPPrincipal
	{
		// Token: 0x0600EE44 RID: 60996 RVA: 0x005D60AC File Offset: 0x005D42AC
		internal SPUser(SPWeb web, SPSecurableObject scope, string strIdentifier, object[,] arrUsersData, uint index, int iByParamId, string strByParamSID, string strByParamEmail, SPUserCollectionType userCollectionType)
			: this(web, scope, strIdentifier, arrUsersData, index, iByParamId, strByParamSID, strByParamEmail, userCollectionType, SPUserCollectionFlags.UCF_Nil, false)
		{
		}

		// Token: 0x0600EE45 RID: 60997 RVA: 0x005D60D8 File Offset: 0x005D42D8
		internal SPUser(SPWeb web, SPSecurableObject scope, string strIdentifier, object[,] arrUsersData, uint index, int iByParamId, string strByParamSID, string strByParamEmail, SPUserCollectionType userCollectionType, SPUserCollectionFlags ucf, bool isSiteAuditor)
			: base(web, scope, arrUsersData, index)
		{
			SPGlobal.FilterSize(strIdentifier, 251, "strIdentifier");
			this.m_strInternalIdentifier = strIdentifier;
			this.m_IdToQuery = (uint)iByParamId;
			if (!string.IsNullOrEmpty(strByParamSID))
			{
				this.m_strSID = strByParamSID;
			}
			else
			{
				this.m_strSID = null;
			}
			if (!string.IsNullOrEmpty(strByParamEmail))
			{
				this.m_strEmail = strByParamEmail;
			}
			else
			{
				this.m_strEmail = null;
			}
			this.m_userCollectionType = userCollectionType;
			this.m_ucf = ucf;
			if (!this.m_bDataInitialized)
			{
				this.InitMember();
			}
			this.m_isWindowsAccount = SPUser.IsWindowsAccount(this.LoginName);
			this.m_isSiteAuditor = isSiteAuditor;
			this.m_isSiteAdminChanged = false;
		}

		// Token: 0x0600EE46 RID: 60998 RVA: 0x005D61AA File Offset: 0x005D43AA
		internal static bool IsWindowsAccount(string loginName)
		{
			return loginName.IndexOf(':') == -1;
		}

		// Token: 0x170048D4 RID: 18644
		// (get) Token: 0x0600EE47 RID: 60999 RVA: 0x005D61B7 File Offset: 0x005D43B7
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x170048D5 RID: 18645
		// (get) Token: 0x0600EE48 RID: 61000 RVA: 0x005D61C4 File Offset: 0x005D43C4
		// (set) Token: 0x0600EE49 RID: 61001 RVA: 0x005D61D2 File Offset: 0x005D43D2
		[ClientCallable(Name = "Title")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public override string Name
		{
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
			get
			{
				return (string)base.GetField(2U);
			}
			[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
			set
			{
				SPGlobal.FilterBlankSize(value, 255, "Name");
				if (this.Name != value)
				{
					base.SetField(2U, value);
					this.Details["Name"] = value;
				}
			}
		}

		// Token: 0x170048D6 RID: 18646
		// (get) Token: 0x0600EE4A RID: 61002 RVA: 0x005D620B File Offset: 0x005D440B
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "1", Type = ClientCallableConstraintType.Custom, Value = "If the user is a domain group this MUST be SPPrincipalType.SecurityGroup. Otherwise it MUST be SPPrincipalType.User.")]
		internal override SPPrincipalType PrincipalType
		{
			get
			{
				if (this.IsDomainGroup)
				{
					return SPPrincipalType.SecurityGroup;
				}
				return SPPrincipalType.User;
			}
		}

		// Token: 0x170048D7 RID: 18647
		// (get) Token: 0x0600EE4B RID: 61003 RVA: 0x005D6218 File Offset: 0x005D4418
		// (set) Token: 0x0600EE4C RID: 61004 RVA: 0x005D6226 File Offset: 0x005D4426
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Value = 255)]
		[ClientCallable]
		public string Email
		{
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
			get
			{
				return (string)base.GetField(4U);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
			set
			{
				SPGlobal.FilterNullSize(value, 255, "Email");
				if (this.Email != value)
				{
					base.SetField(4U, value);
					this.Details["Email"] = value;
				}
			}
		}

		// Token: 0x170048D8 RID: 18648
		// (get) Token: 0x0600EE4D RID: 61005 RVA: 0x005D6260 File Offset: 0x005D4460
		internal string EmailWithFallback
		{
			get
			{
				string text = this.Email;
				if (!SPKillSwitch.IsActivated(SPUser.CleanLogOnEmailWithoutFallBackKillSwitch, "10/11/2017", "Fix misleading log message.") && !string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(25048591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "No need to fall back. Email: '{0}', SiteID: '{1}'.", new object[]
					{
						text,
						(this.m_web != null) ? this.m_web.Site.ID : Guid.Empty
					});
				}
				else
				{
					if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(this.LoginName) && this.m_web != null)
					{
						try
						{
							ULS.SendTraceTag(5792388U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "User {0} with Id = {1} does not have an email address on SiteId = {2}.", new object[]
							{
								this.LoginName,
								this.ID,
								this.m_web.Site.ID
							});
							SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipalInternal(this.m_web, null, null, this.LoginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.Windows | SPPrincipalSource.MembershipProvider | SPPrincipalSource.RoleProvider, null, false, true);
							if (spprincipalInfo != null)
							{
								ULS.SendTraceTag(5792389U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Resolving user {0} found address {1}", new object[]
								{
									this.LoginName,
									(!string.IsNullOrEmpty(spprincipalInfo.Email)) ? spprincipalInfo.Email : "EMPTY"
								});
								if (!string.IsNullOrWhiteSpace(spprincipalInfo.Email))
								{
									text = spprincipalInfo.Email;
								}
								else
								{
									ULS.SendTraceTag(5792390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User's email could not be resolved");
								}
							}
							else
							{
								ULS.SendTraceTag(5792391U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User {0} could not be resolved", new object[] { this.LoginName });
							}
							if (string.IsNullOrEmpty(text) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SharingEmailFallbackToUpn))
							{
								if (this.TryDecodeLoginNameClaim(out text))
								{
									ULS.SendTraceTag(7161810U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.EmailWithFallback: Successfully got email from login name. Login name: '{0}' Email: '{1}'", new object[] { this.LoginName, text });
								}
								else
								{
									ULS.SendTraceTag(7161811U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.EmailWithFallback: Failed to get email from login name. Login name: '{0}'", new object[] { this.LoginName });
								}
							}
							return text;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(5792392U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error in retrieving user information for user {0}, with id = {1}, on siteId = {2}.  Error: {3}", new object[]
							{
								this.LoginName,
								this.ID,
								this.m_web.Site.ID,
								ex.Message
							});
							return text;
						}
					}
					ULS.SendTraceTag(5792393U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Email: {0}, LoginName: {1}, SiteID: {2}", new object[]
					{
						(!string.IsNullOrWhiteSpace(text)) ? text : "null",
						(!string.IsNullOrWhiteSpace(this.LoginName)) ? this.LoginName : "[[No Value]]",
						(this.m_web != null) ? this.m_web.Site.ID : Guid.Empty
					});
				}
				return text;
			}
		}

		// Token: 0x0600EE4E RID: 61006 RVA: 0x005D6594 File Offset: 0x005D4794
		internal bool TryDecodeLoginNameClaim(out string upn)
		{
			bool flag = false;
			upn = null;
			try
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(this.LoginName);
				if (spclaim == null)
				{
					ULS.SendTraceTag(7161812U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryDecodeLoginNameClaim: Decoded claim from login name was null. Login name: '{0}'.", new object[] { this.LoginName });
				}
				else if (!SPClaimTypes.Equals(spclaim.ClaimType, SPClaimTypes.UserLogonName))
				{
					ULS.SendTraceTag(7161813U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryDecodeLoginNameClaim: Decoded claim from login name was not a user logon name claim. Login name: '{0}' Decoded claim: '{1}'.", new object[]
					{
						this.LoginName,
						spclaim.ToString(true)
					});
				}
				else if (!SPUtility.IsValidEmailAddress(spclaim.Value))
				{
					ULS.SendTraceTag(7161814U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryDecodeLoginNameClaim: Decoded claim value from login name was not a valid email. Login name: '{0}' Decoded claim: '{1}'.", new object[]
					{
						this.LoginName,
						spclaim.ToString(true)
					});
				}
				else
				{
					upn = spclaim.Value;
					flag = true;
					ULS.SendTraceTag(7161815U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "TryDecodeLoginNameClaim: Got a valid upn from the login name. Login name: '{0}' upn: '{1}'.", new object[] { this.LoginName, upn });
				}
			}
			catch (Exception ex)
			{
				flag = false;
				upn = null;
				ULS.SendTraceTag(7161816U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryDecodeLoginNameClaim: Failed to get upn from login name due to exception. Login name: '{0}' Exception: '{1}'.", new object[]
				{
					this.LoginName,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x170048D9 RID: 18649
		// (get) Token: 0x0600EE4F RID: 61007 RVA: 0x005D6704 File Offset: 0x005D4904
		internal string SipAddress
		{
			get
			{
				if (this.m_sipAddress == null)
				{
					SPListItem itemByIdSelectedFields = base.ParentWeb.SiteUserInfoList.GetItemByIdSelectedFields(this.ID, new string[] { "SipAddress" });
					if (itemByIdSelectedFields != null)
					{
						this.m_sipAddress = (string)itemByIdSelectedFields["SipAddress"];
					}
				}
				return this.m_sipAddress;
			}
		}

		// Token: 0x170048DA RID: 18650
		// (get) Token: 0x0600EE50 RID: 61008 RVA: 0x005D675F File Offset: 0x005D495F
		// (set) Token: 0x0600EE51 RID: 61009 RVA: 0x005D676D File Offset: 0x005D496D
		public string Notes
		{
			get
			{
				return (string)base.GetField(5U);
			}
			set
			{
				SPGlobal.FilterNullSize(value, 1023, "Notes");
				if (this.Notes != value)
				{
					base.SetField(5U, value);
					this.Details["Notes"] = value;
				}
			}
		}

		// Token: 0x170048DB RID: 18651
		// (get) Token: 0x0600EE52 RID: 61010 RVA: 0x005D67A6 File Offset: 0x005D49A6
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)]
		public override string LoginName
		{
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
			get
			{
				return (string)base.GetField(3U);
			}
		}

		// Token: 0x170048DC RID: 18652
		// (get) Token: 0x0600EE53 RID: 61011 RVA: 0x005D67B4 File Offset: 0x005D49B4
		[ClientCallable]
		public SPGroupCollection Groups
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.InitMember();
				}
				if (this.m_arrMembersData == null)
				{
					throw new ArgumentException();
				}
				return new SPGroupCollection(this.m_web, this, null, null, false, SPGroupCollectionType.GRCT_User);
			}
		}

		// Token: 0x170048DD RID: 18653
		// (get) Token: 0x0600EE54 RID: 61012 RVA: 0x005D67E2 File Offset: 0x005D49E2
		public SPGroupCollection OwnedGroups
		{
			get
			{
				if (!this.m_bDataInitialized)
				{
					this.InitMember();
				}
				if (this.m_arrMembersData == null)
				{
					throw new ArgumentException();
				}
				return new SPGroupCollection(this.m_web, this, null, null, true, SPGroupCollectionType.GRCT_User);
			}
		}

		// Token: 0x170048DE RID: 18654
		// (get) Token: 0x0600EE55 RID: 61013 RVA: 0x005D6810 File Offset: 0x005D4A10
		[ClientCallable(Name = "Id")]
		public override int ID
		{
			[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(SPException), Condition = "User object was not successfully initialized or cannot find user.")]
			get
			{
				return (int)base.GetField(0U);
			}
		}

		// Token: 0x170048DF RID: 18655
		// (get) Token: 0x0600EE56 RID: 61014 RVA: 0x005D681E File Offset: 0x005D4A1E
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetUserCanonicalId(this);
			}
		}

		// Token: 0x170048E0 RID: 18656
		// (get) Token: 0x0600EE57 RID: 61015 RVA: 0x005D6826 File Offset: 0x005D4A26
		// (set) Token: 0x0600EE58 RID: 61016 RVA: 0x005D682E File Offset: 0x005D4A2E
		internal SPUserCollection ParentCollection
		{
			get
			{
				return this.m_parentCollection;
			}
			set
			{
				this.m_parentCollection = value;
			}
		}

		// Token: 0x170048E1 RID: 18657
		// (get) Token: 0x0600EE59 RID: 61017 RVA: 0x005D6838 File Offset: 0x005D4A38
		public string Xml
		{
			get
			{
				string text;
				using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
				{
					using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
					{
						this.GetXml(spxmlTextWriter);
						spxmlTextWriter.Flush();
					}
					text = spchunkedStringBuffer.ToString();
				}
				return text;
			}
		}

		// Token: 0x0600EE5A RID: 61018 RVA: 0x005D689C File Offset: 0x005D4A9C
		internal void GetXml(XmlTextWriter w)
		{
			this.GetXml(w, false);
		}

		// Token: 0x0600EE5B RID: 61019 RVA: 0x005D68A8 File Offset: 0x005D4AA8
		internal void GetXml(XmlTextWriter w, bool writeUserKey)
		{
			if (!this.m_bDataInitialized)
			{
				this.InitMember();
			}
			if (this.m_arrMembersData == null)
			{
				throw new ArgumentException("m_arrMembersData");
			}
			w.WriteStartElement("User");
			for (uint num = 0U; num <= 8U; num += 1U)
			{
				string text = Convert.ToString((SPUserCollection.UserFields)num);
				string text2;
				if (num == 1U)
				{
					text2 = this.Sid;
				}
				else if (num == 6U)
				{
					text2 = Convert.ToString(this.IsSiteAdmin);
				}
				else
				{
					text2 = Convert.ToString(this.m_arrMembersData[(int)((UIntPtr)num), (int)((UIntPtr)this.m_index)]);
				}
				w.WriteAttributeString(text, text2);
			}
			if (SPGlobal.IsSPO)
			{
				bool flag = this.IsShareByLinkGuestUser;
				bool isSharingLinkClaim = this.IsSharingLinkClaim;
				flag = flag || isSharingLinkClaim;
				SPUser.WriteGuestAttributes(w, this.IsShareByEmailGuestUser, flag);
			}
			else
			{
				SPUser.WriteGuestAttributes(w, this.IsShareByEmailGuestUser, this.IsShareByLinkGuestUser);
			}
			if (writeUserKey)
			{
				byte[] array = (byte[])base.GetField(1U);
				SPUser.WriteUserKey(w, this.m_isWindowsAccount, array);
			}
			w.WriteEndElement();
		}

		// Token: 0x0600EE5C RID: 61020 RVA: 0x005D69A8 File Offset: 0x005D4BA8
		internal static void WriteUserXml(XmlTextWriter w, int id, string strSid, byte[] binaryId, string name, string loginName, string email, string notes, bool isSiteAdmin, bool isDomainGroup, int flags)
		{
			w.WriteStartElement("User");
			w.WriteAttributeString("ID", id.ToString(CultureInfo.InvariantCulture));
			w.WriteAttributeString("Sid", strSid);
			w.WriteAttributeString("Name", name);
			w.WriteAttributeString("LoginName", loginName);
			w.WriteAttributeString("Email", email);
			w.WriteAttributeString("Notes", notes);
			w.WriteAttributeString("IsSiteAdmin", isSiteAdmin.ToString());
			w.WriteAttributeString("IsDomainGroup", isDomainGroup.ToString());
			bool flag = (flags & 32) != 0;
			bool flag2 = (flags & 16) != 0;
			if (SPGlobal.IsSPO)
			{
				bool flag3 = isDomainGroup && SPGuestSharingHelper.IsAnonymousGuestSharingClaim(loginName);
				flag2 = flag2 || flag3;
			}
			SPUser.WriteGuestAttributes(w, flag, flag2);
			SPUser.WriteUserKey(w, SPUser.IsWindowsAccount(loginName), binaryId);
			w.WriteEndElement();
		}

		// Token: 0x0600EE5D RID: 61021 RVA: 0x005D6A90 File Offset: 0x005D4C90
		private static void WriteUserKey(XmlTextWriter w, bool isWindowsAccount, byte[] binaryId)
		{
			if (!isWindowsAccount)
			{
				string text = SPUtility.StringFromByteArray(binaryId);
				w.WriteAttributeString("UserKey", text);
			}
		}

		// Token: 0x0600EE5E RID: 61022 RVA: 0x005D6AB3 File Offset: 0x005D4CB3
		private static void WriteGuestAttributes(XmlTextWriter w, bool isShareByEmailGuest, bool isShareByLinkGuest)
		{
			w.WriteAttributeString("IsShareByEmailGuestUser", isShareByEmailGuest.ToString());
			w.WriteAttributeString("IsShareByLinkGuestUser", isShareByLinkGuest.ToString());
		}

		// Token: 0x170048E2 RID: 18658
		// (get) Token: 0x0600EE5F RID: 61023 RVA: 0x005D6AD9 File Offset: 0x005D4CD9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public byte[] RawSid
		{
			get
			{
				if (this.m_isWindowsAccount)
				{
					return this.GetBinaryId();
				}
				return null;
			}
		}

		// Token: 0x170048E3 RID: 18659
		// (get) Token: 0x0600EE60 RID: 61024 RVA: 0x005D6AEB File Offset: 0x005D4CEB
		internal Guid SiteId
		{
			get
			{
				return this.m_web.Site.ID;
			}
		}

		// Token: 0x0600EE61 RID: 61025 RVA: 0x005D6B00 File Offset: 0x005D4D00
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public byte[] GetBinaryId()
		{
			byte[] array = (byte[])base.GetField(1U);
			byte[] array2 = new byte[array.Length];
			array.CopyTo(array2, 0);
			return array2;
		}

		// Token: 0x170048E4 RID: 18660
		// (get) Token: 0x0600EE62 RID: 61026 RVA: 0x005D6B2C File Offset: 0x005D4D2C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string Sid
		{
			get
			{
				string text = string.Empty;
				if (this.m_isWindowsAccount)
				{
					byte[] rawSid = this.RawSid;
					if (rawSid != null && rawSid.Length > 0)
					{
						text = SPGlobal.ConvertSidToStringSid(rawSid);
					}
				}
				return text;
			}
		}

		// Token: 0x170048E5 RID: 18661
		// (get) Token: 0x0600EE63 RID: 61027 RVA: 0x005D6B60 File Offset: 0x005D4D60
		public string SystemUserKey
		{
			get
			{
				if (this.m_isWindowsAccount)
				{
					return SPUser.GetStringSidFromRawSid(this.LoginName, this.RawSid);
				}
				byte[] array = (byte[])base.GetField(1U);
				return SPUtility.StringFromByteArray(array);
			}
		}

		// Token: 0x170048E6 RID: 18662
		// (get) Token: 0x0600EE64 RID: 61028 RVA: 0x005D6B9C File Offset: 0x005D4D9C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public SPUserIdInfo UserId
		{
			get
			{
				if (this.m_userIdInfo == null)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					byte[] array = (byte[])base.GetField(1U);
					if (this.m_isWindowsAccount)
					{
						if (!this.IsShareByEmailGuestUser && !this.IsShareByLinkGuestUser)
						{
							text = SPUser.GetStringSidFromRawSid(this.LoginName, array);
							if (!SPIdentityModelMigration.UseDotNetIdentityCodePath)
							{
								Claim claim = new Claim(SPClaimTypes.IdentityProvider, SPIdentityProviderTypes.Windows, SPClaimValueTypes.String, SPIdentityProviderTypes.Windows, SPIdentityProviderTypes.Windows);
								Claim claim2 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(claim);
								if (claim2 == null)
								{
									ULS.SendTraceTag(2130380U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Identity provider of claim type:'{0}' and claim value:'{1}' doesn't have any matching authentication claim mapping rules. Settting NameIdIssuer to un-mapped identityprovider claim", new object[] { claim.ClaimType, claim.Value });
									claim2 = SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(claim);
								}
								text2 = claim2.Value;
							}
						}
					}
					else if (!this.IsApplicationPrincipal && !this.IsDomainGroup && !this.IsShareByEmailGuestUser && !this.IsShareByLinkGuestUser)
					{
						SPClaim spclaim = null;
						string text3 = null;
						try
						{
							text3 = SPUtility.StringFromByteArray(array);
							spclaim = SPClaimEncodingManager.DecodeClaim(text3);
						}
						catch (Exception ex)
						{
							if (!SPKillSwitch.IsActivated(SPUser.LogExcepitonOnUserIdFailure, "5/8/2017", "Log extra data on user key error."))
							{
								ULS.SendTraceTag(22913670U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Could not decoded user key. Id: '{0}', UserKey: '{1}', Exception: '{2}'.", new object[]
								{
									this.ID,
									text3 ?? string.Empty,
									ex
								});
							}
							throw;
						}
						text = spclaim.Value;
						if (!SPIdentityModelMigration.UseDotNetIdentityCodePath)
						{
							Claim claim3 = new Claim(SPClaimTypes.IdentityProvider, spclaim.OriginalIssuer, SPClaimValueTypes.String, spclaim.OriginalIssuer, spclaim.OriginalIssuer);
							Claim claim4 = SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToExternal(claim3);
							if (claim4 == null)
							{
								ULS.SendTraceTag(2130381U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Identity provider of claim type:'{0}' and claim value:'{1}' doesn't have any matching authentication claim mapping rules. Settting NameIdIssuer to un-mapped identityprovider claim", new object[] { claim3.ClaimType, claim3.Value });
								claim4 = SPAuthenticationPipelineClaimMappingCollection.CreateExternalIdentityProviderClaim(claim3);
							}
							text2 = claim4.Value;
						}
					}
					if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
					{
						text = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(text);
						this.m_userIdInfo = new SPUserIdInfo(text, text2);
					}
				}
				return this.m_userIdInfo;
			}
		}

		// Token: 0x0600EE65 RID: 61029 RVA: 0x005D6DE0 File Offset: 0x005D4FE0
		internal static string GetStringSidFromRawSid(string loginName, byte[] rawSid)
		{
			return SPUser.GetUserKeyFromSystemId(loginName, rawSid, false);
		}

		// Token: 0x0600EE66 RID: 61030 RVA: 0x005D6DEC File Offset: 0x005D4FEC
		internal static string GetUserKeyFromSystemId(string loginName, byte[] systemId, bool convertNonWindowsAccount)
		{
			string text = string.Empty;
			if (systemId != null && systemId.Length > 0)
			{
				if (SPUser.IsWindowsAccount(loginName))
				{
					text = SPGlobal.ConvertSidToStringSid(systemId);
				}
				else if (convertNonWindowsAccount)
				{
					text = SPUtility.StringFromByteArray(systemId);
				}
			}
			return text;
		}

		// Token: 0x0600EE67 RID: 61031 RVA: 0x005D6E24 File Offset: 0x005D5024
		private bool bIsSiteAdmin()
		{
			return (bool)base.GetField(6U);
		}

		// Token: 0x170048E7 RID: 18663
		// (get) Token: 0x0600EE68 RID: 61032 RVA: 0x005D6E32 File Offset: 0x005D5032
		// (set) Token: 0x0600EE69 RID: 61033 RVA: 0x005D6E44 File Offset: 0x005D5044
		[ClientCallable]
		public bool IsSiteAdmin
		{
			get
			{
				return this.CurrentUserIsSiteAuditorOnWeb && this.bIsSiteAdmin();
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				if (this.m_web.UserIsSiteAdmin)
				{
					if (value != this.IsSiteAdmin)
					{
						this.m_isSiteAdminChanged = true;
						this.Details["IsSiteAdmin"] = Convert.ToString(value);
					}
					base.SetField(6U, value);
					return;
				}
				throw new SPException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
			}
		}

		// Token: 0x0600EE6A RID: 61034 RVA: 0x005D6EA7 File Offset: 0x005D50A7
		private bool bIsSiteAuditor()
		{
			return this.m_isSiteAuditor || this.bIsSiteAdmin();
		}

		// Token: 0x170048E8 RID: 18664
		// (get) Token: 0x0600EE6B RID: 61035 RVA: 0x005D6EB9 File Offset: 0x005D50B9
		public bool IsSiteAuditor
		{
			get
			{
				return this.CurrentUserIsSiteAuditorOnWeb && this.bIsSiteAuditor();
			}
		}

		// Token: 0x170048E9 RID: 18665
		// (get) Token: 0x0600EE6C RID: 61036 RVA: 0x005D6ECC File Offset: 0x005D50CC
		private bool CurrentUserIsSiteAuditorOnWeb
		{
			get
			{
				bool flag;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						return this.m_web.UserIsSiteAuditor;
					}
					catch (UnauthorizedAccessException)
					{
					}
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x170048EA RID: 18666
		// (get) Token: 0x0600EE6D RID: 61037 RVA: 0x005D6F1C File Offset: 0x005D511C
		public bool IsDomainGroup
		{
			get
			{
				return (bool)base.GetField(7U);
			}
		}

		// Token: 0x170048EB RID: 18667
		// (get) Token: 0x0600EE6E RID: 61038 RVA: 0x005D6F2A File Offset: 0x005D512A
		public bool IsApplicationPrincipal
		{
			get
			{
				return (this.Flags & 1) != 0;
			}
		}

		// Token: 0x170048EC RID: 18668
		// (get) Token: 0x0600EE6F RID: 61039 RVA: 0x005D6F3A File Offset: 0x005D513A
		internal bool IsConfidential
		{
			get
			{
				return (this.Flags & 64) != 0;
			}
		}

		// Token: 0x170048ED RID: 18669
		// (get) Token: 0x0600EE70 RID: 61040 RVA: 0x005D6F4B File Offset: 0x005D514B
		// (set) Token: 0x0600EE71 RID: 61041 RVA: 0x005D6F5F File Offset: 0x005D515F
		internal bool IsHidden
		{
			get
			{
				return (this.Flags & 128) != 0;
			}
			set
			{
				if (value)
				{
					this.Flags |= 128;
					return;
				}
				this.Flags &= -129;
			}
		}

		// Token: 0x170048EE RID: 18670
		// (get) Token: 0x0600EE72 RID: 61042 RVA: 0x005D6F89 File Offset: 0x005D5189
		// (set) Token: 0x0600EE73 RID: 61043 RVA: 0x005D6F9A File Offset: 0x005D519A
		public bool IsShareByLinkGuestUser
		{
			get
			{
				return (this.Flags & 16) != 0;
			}
			internal set
			{
				if (value)
				{
					this.Flags |= 16;
					return;
				}
				this.Flags &= -17;
			}
		}

		// Token: 0x170048EF RID: 18671
		// (get) Token: 0x0600EE74 RID: 61044 RVA: 0x005D6FBE File Offset: 0x005D51BE
		internal bool IsSharingLinkClaim
		{
			get
			{
				return this.IsDomainGroup && SPGuestSharingHelper.IsAnonymousGuestSharingClaim(this.LoginName);
			}
		}

		// Token: 0x170048F0 RID: 18672
		// (get) Token: 0x0600EE75 RID: 61045 RVA: 0x005D6FD5 File Offset: 0x005D51D5
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public override bool IsHiddenInUI
		{
			get
			{
				return this.IsHidden;
			}
		}

		// Token: 0x170048F1 RID: 18673
		// (get) Token: 0x0600EE76 RID: 61046 RVA: 0x005D6FDD File Offset: 0x005D51DD
		// (set) Token: 0x0600EE77 RID: 61047 RVA: 0x005D6FEE File Offset: 0x005D51EE
		[ClientCallableProperty(SetProperty = false)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsShareByEmailGuestUser
		{
			get
			{
				return (this.Flags & 32) != 0;
			}
			set
			{
				if (value)
				{
					this.Flags |= 32;
					return;
				}
				this.Flags &= -33;
			}
		}

		// Token: 0x170048F2 RID: 18674
		// (get) Token: 0x0600EE78 RID: 61048 RVA: 0x005D7012 File Offset: 0x005D5212
		// (set) Token: 0x0600EE79 RID: 61049 RVA: 0x005D7015 File Offset: 0x005D5215
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableProperty(SetProperty = false)]
		public bool IsEmailAuthenticationGuestUser
		{
			get
			{
				return false;
			}
			internal set
			{
				if (value)
				{
					this.Flags |= 1024;
					return;
				}
				this.Flags &= -1025;
			}
		}

		// Token: 0x170048F3 RID: 18675
		// (get) Token: 0x0600EE7A RID: 61050 RVA: 0x005D703F File Offset: 0x005D523F
		// (set) Token: 0x0600EE7B RID: 61051 RVA: 0x005D704F File Offset: 0x005D524F
		public bool RequireRequestToken
		{
			get
			{
				return (this.Flags & 2) != 0;
			}
			set
			{
				if (value)
				{
					this.Flags |= 2;
					return;
				}
				this.Flags &= -3;
			}
		}

		// Token: 0x170048F4 RID: 18676
		// (get) Token: 0x0600EE7C RID: 61052 RVA: 0x005D7072 File Offset: 0x005D5272
		// (set) Token: 0x0600EE7D RID: 61053 RVA: 0x005D707F File Offset: 0x005D527F
		public bool AllowBrowseUserInfo
		{
			get
			{
				return (this.Flags & 4) == 0;
			}
			set
			{
				if (value)
				{
					this.Flags &= -5;
					return;
				}
				this.Flags |= 4;
			}
		}

		// Token: 0x170048F5 RID: 18677
		// (get) Token: 0x0600EE7E RID: 61054 RVA: 0x005D70A2 File Offset: 0x005D52A2
		// (set) Token: 0x0600EE7F RID: 61055 RVA: 0x005D70B2 File Offset: 0x005D52B2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsUserSettingsSyncedWithProvider
		{
			get
			{
				return (this.Flags & 8) != 0;
			}
			set
			{
				if (value)
				{
					this.Flags |= 8;
					return;
				}
				this.Flags &= -9;
			}
		}

		// Token: 0x170048F6 RID: 18678
		// (get) Token: 0x0600EE80 RID: 61056 RVA: 0x005D70D5 File Offset: 0x005D52D5
		// (set) Token: 0x0600EE81 RID: 61057 RVA: 0x005D70E3 File Offset: 0x005D52E3
		internal int Flags
		{
			get
			{
				return (int)base.GetField(8U);
			}
			set
			{
				base.SetField(8U, value);
			}
		}

		// Token: 0x170048F7 RID: 18679
		// (get) Token: 0x0600EE82 RID: 61058 RVA: 0x005D70F2 File Offset: 0x005D52F2
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public SPAlertCollection Alerts
		{
			get
			{
				if (this.m_Alerts == null)
				{
					this.m_Alerts = new SPAlertCollection(this.m_web.Site, this.m_web, this);
				}
				return this.m_Alerts;
			}
		}

		// Token: 0x170048F8 RID: 18680
		// (get) Token: 0x0600EE83 RID: 61059 RVA: 0x005D711F File Offset: 0x005D531F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPUserToken UserToken
		{
			get
			{
				return this.GetUserToken(false);
			}
		}

		// Token: 0x170048F9 RID: 18681
		// (get) Token: 0x0600EE84 RID: 61060 RVA: 0x005D7128 File Offset: 0x005D5328
		private SPUserToken FreshUserToken
		{
			get
			{
				return this.GetUserToken(true);
			}
		}

		// Token: 0x0600EE85 RID: 61061 RVA: 0x005D7134 File Offset: 0x005D5334
		private SPUserToken GetUserToken(bool refresh)
		{
			string text = null;
			string loginName = this.LoginName;
			if (string.IsNullOrEmpty(loginName))
			{
				text = "The SPUser's loginName is empty or null.";
			}
			else if (this.m_web == null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "SPWeb is missing from request for user '{0}'.", new object[] { loginName });
			}
			else if (this.m_web.CurrentUser == null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "SPWeb is missing it's CurrentUser for user '{0}'.", new object[] { loginName });
			}
			else if (this.m_web.Request == null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "SPWeb is missing it's Request for user '{0}'.", new object[] { loginName });
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(898124U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
			}
			return new SPUserToken(this.m_web.Request.GetUserToken(this.m_web.Url, (this.m_web.CurrentUser != null && this.ID == this.m_web.CurrentUser.ID) ? null : this.LoginName, refresh));
		}

		// Token: 0x170048FA RID: 18682
		// (get) Token: 0x0600EE86 RID: 61062 RVA: 0x005D7240 File Offset: 0x005D5440
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal byte[] ExtToken
		{
			get
			{
				if ((this.m_ucf & SPUserCollectionFlags.UCF_FetchExtToken) != SPUserCollectionFlags.UCF_Nil && base.GetField(10U) != null)
				{
					return (byte[])base.GetField(10U);
				}
				return null;
			}
		}

		// Token: 0x170048FB RID: 18683
		// (get) Token: 0x0600EE87 RID: 61063 RVA: 0x005D7268 File Offset: 0x005D5468
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal DateTime ExtTokenLastUpdated
		{
			get
			{
				if ((this.m_ucf & SPUserCollectionFlags.UCF_FetchExtToken) != SPUserCollectionFlags.UCF_Nil && base.GetField(9U) != null)
				{
					string text = (string)base.GetField(9U);
					if (text.Length == 17)
					{
						try
						{
							int num = int.Parse(text.Substring(0, 4), CultureInfo.InvariantCulture);
							int num2 = int.Parse(text.Substring(4, 2), CultureInfo.InvariantCulture);
							int num3 = int.Parse(text.Substring(6, 2), CultureInfo.InvariantCulture);
							int num4 = int.Parse(text.Substring(9, 2), CultureInfo.InvariantCulture);
							int num5 = int.Parse(text.Substring(12, 2), CultureInfo.InvariantCulture);
							int num6 = int.Parse(text.Substring(15, 2), CultureInfo.InvariantCulture);
							DateTime dateTime = new DateTime(num, num2, num3, num4, num5, num6, DateTimeKind.Utc);
							return dateTime;
						}
						catch (FormatException)
						{
						}
					}
					return (DateTime)base.GetField(9U);
				}
				return DateTime.MinValue;
			}
		}

		// Token: 0x170048FC RID: 18684
		// (get) Token: 0x0600EE88 RID: 61064 RVA: 0x005D7364 File Offset: 0x005D5564
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal byte[] STSToken
		{
			get
			{
				if ((this.m_ucf & SPUserCollectionFlags.UCF_FetchSTSToken) != SPUserCollectionFlags.UCF_Nil && base.GetField(11U) != null)
				{
					return (byte[])base.GetField(11U);
				}
				return null;
			}
		}

		// Token: 0x170048FD RID: 18685
		// (get) Token: 0x0600EE89 RID: 61065 RVA: 0x005D7389 File Offset: 0x005D5589
		internal byte[] DynamicClaims
		{
			get
			{
				if (base.GetField(12U) == null)
				{
					return null;
				}
				return (byte[])base.GetField(12U);
			}
		}

		// Token: 0x170048FE RID: 18686
		// (get) Token: 0x0600EE8A RID: 61066 RVA: 0x005D73A4 File Offset: 0x005D55A4
		internal DateTime DynamicClaimsLastUpdate
		{
			get
			{
				if (base.GetField(13U) == null)
				{
					return DateTime.MinValue;
				}
				string text = (string)base.GetField(13U);
				if (text.Length == 17)
				{
					try
					{
						int num = int.Parse(text.Substring(0, 4), CultureInfo.InvariantCulture);
						int num2 = int.Parse(text.Substring(4, 2), CultureInfo.InvariantCulture);
						int num3 = int.Parse(text.Substring(6, 2), CultureInfo.InvariantCulture);
						int num4 = int.Parse(text.Substring(9, 2), CultureInfo.InvariantCulture);
						int num5 = int.Parse(text.Substring(12, 2), CultureInfo.InvariantCulture);
						int num6 = int.Parse(text.Substring(15, 2), CultureInfo.InvariantCulture);
						DateTime dateTime = new DateTime(num, num2, num3, num4, num5, num6, DateTimeKind.Utc);
						return dateTime;
					}
					catch (FormatException)
					{
					}
				}
				return (DateTime)base.GetField(13U);
			}
		}

		// Token: 0x170048FF RID: 18687
		// (get) Token: 0x0600EE8B RID: 61067 RVA: 0x005D7490 File Offset: 0x005D5690
		internal long ClaimMapVersionAtLastUpdate
		{
			get
			{
				if (base.GetField(14U) == null)
				{
					return -1L;
				}
				return (long)base.GetField(14U);
			}
		}

		// Token: 0x17004900 RID: 18688
		// (get) Token: 0x0600EE8C RID: 61068 RVA: 0x005D74AC File Offset: 0x005D56AC
		// (set) Token: 0x0600EE8D RID: 61069 RVA: 0x005D74BC File Offset: 0x005D56BC
		public SPRegionalSettings RegionalSettings
		{
			get
			{
				this.GetRegionalSettings();
				return this.m_spRegionalSettings;
			}
			set
			{
				if (this.RegionalSettings != value)
				{
					this.m_spRegionalSettings = value;
					this.Details["RegionalSettings"] = Convert.ToString(value);
				}
				if (this.m_spRegionalSettings != null)
				{
					this.m_spRegionalSettings.IsUserRegionalSetting = true;
					this.m_spRegionalSettings.IsDirty = true;
				}
				this.Update();
			}
		}

		// Token: 0x17004901 RID: 18689
		// (get) Token: 0x0600EE8E RID: 61070 RVA: 0x005D7518 File Offset: 0x005D5718
		public SPLanguageSettings LanguageSettings
		{
			get
			{
				if (this.m_spLanguageSettings == null)
				{
					if (!this.TryDetermineLanguageAndRegionSettingsForUser())
					{
						object obj = null;
						this.m_web.Request.GetUserLanguageSettings(this.m_web.Url, out obj);
						this.m_spLanguageSettings = new SPLanguageSettings((string[])obj);
					}
					HttpContext httpContext = HttpContext.Current;
					this.m_spLanguageSettings.ClientLanguagesOverride = SPUtility.GetClientLanguagesOverride(httpContext);
					this.m_spLanguageSettings.ClientLanguages = SPUtility.GetClientLanguages(httpContext);
				}
				return this.m_spLanguageSettings;
			}
		}

		// Token: 0x0600EE8F RID: 61071 RVA: 0x005D7593 File Offset: 0x005D5793
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.LoginName;
		}

		// Token: 0x0600EE90 RID: 61072 RVA: 0x005D759B File Offset: 0x005D579B
		[ClientCallable]
		public void Update()
		{
			this.Update(SPUserUpdateFlags.None);
		}

		// Token: 0x0600EE91 RID: 61073 RVA: 0x005D75A4 File Offset: 0x005D57A4
		public void Update(SPUserUpdateFlags updateFlags)
		{
			if ((this.Flags & 1) != 0 && (this.IsSiteAdmin || this.IsSiteAuditor))
			{
				throw new SPException(SPResource.GetString("ApplicationPrincipalCannotBeSiteAdminOrAuditor", new object[0]));
			}
			if (((this.Flags & 2) != 0 || (this.Flags & 4) != 0) && (this.Flags & 1) == 0)
			{
				throw new SPException(SPResource.GetString("PropertiesCanOnlyBeSetForAppUser", new object[0]));
			}
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(this);
			if (this.Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Update", this.Name, this.Details);
			}
			try
			{
				if (this.m_isSiteAdminChanged)
				{
					if (this.m_web.CurrentUser != null)
					{
						SPUser currentUser = this.m_web.CurrentUser;
						string text = string.Empty;
						SPSiteSubscription siteSubscription = this.m_web.Site.SiteSubscription;
						StringBuilder stringBuilder = new StringBuilder();
						text = currentUser.Name;
						text = text.Replace(";", "%3B");
						stringBuilder.Append("Requestor Login: ");
						stringBuilder.Append(text);
						text = currentUser.LoginName;
						text = text.Replace(";", "%3B");
						stringBuilder.Append("; Requestor ID: ");
						stringBuilder.Append(text);
						text = this.Name;
						text = text.Replace(";", "%3B");
						stringBuilder.Append("; Admin Login: ");
						stringBuilder.Append(text);
						text = this.LoginName;
						text = text.Replace(";", "%3B");
						stringBuilder.Append("; Admin ID: ");
						stringBuilder.Append(text);
						text = this.m_web.Site.Url;
						text = text.Replace(";", "%3B");
						stringBuilder.Append("; Site URL: ");
						stringBuilder.Append(text);
						if (siteSubscription != null)
						{
							stringBuilder.Append("; Tenant ID: ");
							stringBuilder.Append(siteSubscription.Id.Id);
						}
						if (this.IsSiteAdmin)
						{
							ULSEvent.eventWSS_AuditSiteCollectionAdminAdded.Send(stringBuilder.ToString());
						}
						else
						{
							ULSEvent.eventWSS_AuditSiteCollectionAdminRemoved.Send(stringBuilder.ToString());
						}
						this.WriteAuditSiteCollectionAdmin();
					}
					this.m_isSiteAdminChanged = false;
				}
				this.m_web.Request.UpdateUser(this.m_web.Url, this.ID, this.LoginName, this.Email, this.Name, this.Notes, this.IsSiteAdmin, this.Flags);
				SPDomainGroupCacheThrottle.ChargeQuota(this);
			}
			catch (Exception)
			{
				this.m_bDataInitialized = false;
				throw;
			}
			finally
			{
				this.Dirty();
			}
			if (updateFlags != SPUserUpdateFlags.IgnoreRegionalSetting)
			{
				SPList siteUserInfoList = this.m_web.SiteUserInfoList;
				SPListItem itemById = siteUserInfoList.GetItemById(this.ID);
				bool flag = false;
				if (this.m_spRegionalSettings != null && this.m_spRegionalSettings.IsDirty)
				{
					uint num = (uint)(((int)this.m_spRegionalSettings.FirstWeekOfYear << 3) | (int)this.m_spRegionalSettings.FirstDayOfWeek);
					if (this.m_spRegionalSettings.ShowWeeks)
					{
						num |= 32U;
					}
					itemById["Locale"] = this.m_spRegionalSettings.LocaleId;
					itemById["CalendarType"] = this.m_spRegionalSettings.CalendarType;
					itemById["AdjustHijriDays"] = this.m_spRegionalSettings.AdjustHijriDays;
					itemById["TimeZone"] = this.m_spRegionalSettings.TimeZone.ID;
					itemById["Time24"] = this.m_spRegionalSettings.Time24;
					itemById["AltCalendarType"] = this.m_spRegionalSettings.AlternateCalendarType;
					itemById["CalendarViewOptions"] = num;
					itemById["WorkDays"] = this.m_spRegionalSettings.WorkDays;
					itemById["WorkDayStartHour"] = this.m_spRegionalSettings.WorkDayStartHour;
					itemById["WorkDayEndHour"] = this.m_spRegionalSettings.WorkDayEndHour;
					this.m_spRegionalSettings.IsDirty = false;
					flag = true;
				}
				else if (this.m_spRegionalSettings == null)
				{
					itemById["Locale"] = null;
					itemById["CalendarType"] = null;
					itemById["AdjustHijriDays"] = null;
					itemById["TimeZone"] = null;
					itemById["Time24"] = null;
					itemById["AltCalendarType"] = null;
					itemById["CalendarViewOptions"] = null;
					itemById["WorkDays"] = null;
					itemById["WorkDayStartHour"] = null;
					itemById["WorkDayEndHour"] = null;
					flag = true;
				}
				if (this.m_spLanguageSettings != null && this.m_spLanguageSettings.IsDirty)
				{
					itemById["MUILanguages"] = SPUtility.Bcp47StringFromLanguageCollection(this.m_spLanguageSettings.MUILanguages);
					itemById["ContentLanguages"] = SPUtility.Bcp47StringFromLanguageCollection(this.m_spLanguageSettings.ContentLanguages);
					this.m_spLanguageSettings.IsDirty = false;
					flag = true;
				}
				if (flag)
				{
					itemById.Update();
				}
			}
			else
			{
				ULS.SendTraceTag(22598854U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser::UpdateInternal: Skipping regional and language settings upates for user ['{0}', '{1}', '{2}']", new object[] { this.ID, this.LoginName, this.Email });
			}
			this.m_web.InvalidatePermsCollections();
		}

		// Token: 0x0600EE92 RID: 61074 RVA: 0x005D7B38 File Offset: 0x005D5D38
		private void WriteAuditSiteCollectionAdmin()
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			SharePointAuditOperation sharePointAuditOperation = (this.IsSiteAdmin ? SharePointAuditOperation.SiteCollectionAdminAdded : SharePointAuditOperation.SiteCollectionAdminRemoved);
			SPAuditContext spauditContext = new SPAuditContext();
			if (this.IsSiteAdmin)
			{
				spauditContext.ModifiedProperties.Add("SiteAdmin", string.Empty, this.EmailWithFallback, null);
			}
			else
			{
				spauditContext.ModifiedProperties.Add("SiteAdmin", this.EmailWithFallback, string.Empty, null);
			}
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, this.m_web, this, spauditContext);
		}

		// Token: 0x0600EE93 RID: 61075 RVA: 0x005D7BB8 File Offset: 0x005D5DB8
		private void Dirty()
		{
			this.m_sipAddress = null;
		}

		// Token: 0x0600EE94 RID: 61076 RVA: 0x005D7BC4 File Offset: 0x005D5DC4
		public void UpdateUserSettings(SPRegionalSettings regionalSettings, SPLanguageSettings languageSettings)
		{
			bool flag = false;
			if (regionalSettings != null)
			{
				if (!regionalSettings.IsUserRegionalSetting)
				{
					if (this.RegionalSettings != null)
					{
						this.RegionalSettings = null;
					}
				}
				else if (this.RegionalSettings == null)
				{
					this.RegionalSettings = regionalSettings;
				}
				else
				{
					if (this.RegionalSettings.TimeZone.ID != regionalSettings.TimeZone.ID)
					{
						this.RegionalSettings.TimeZone = regionalSettings.TimeZone;
						this.RegionalSettings.TimeZone.ID = regionalSettings.TimeZone.ID;
						flag = true;
					}
					if (this.RegionalSettings.Time24 != regionalSettings.Time24)
					{
						this.RegionalSettings.Time24 = regionalSettings.Time24;
						flag = true;
					}
					if (this.RegionalSettings.LocaleId != regionalSettings.LocaleId)
					{
						this.RegionalSettings.LocaleId = regionalSettings.LocaleId;
						flag = true;
					}
					if (this.RegionalSettings.AdjustHijriDays != regionalSettings.AdjustHijriDays)
					{
						this.RegionalSettings.AdjustHijriDays = regionalSettings.AdjustHijriDays;
						flag = true;
					}
					if (this.RegionalSettings.CalendarType != regionalSettings.CalendarType)
					{
						this.RegionalSettings.CalendarType = regionalSettings.CalendarType;
						flag = true;
					}
					if (this.RegionalSettings.AlternateCalendarType != regionalSettings.AlternateCalendarType)
					{
						this.RegionalSettings.AlternateCalendarType = regionalSettings.AlternateCalendarType;
						flag = true;
					}
					if (this.RegionalSettings.ShowWeeks != regionalSettings.ShowWeeks)
					{
						this.RegionalSettings.ShowWeeks = regionalSettings.ShowWeeks;
						flag = true;
					}
					if (this.RegionalSettings.WorkDays != regionalSettings.WorkDays)
					{
						this.RegionalSettings.WorkDays = regionalSettings.WorkDays;
						flag = true;
					}
					if (this.RegionalSettings.WorkDayStartHour != regionalSettings.WorkDayStartHour)
					{
						this.RegionalSettings.WorkDayStartHour = regionalSettings.WorkDayStartHour;
						flag = true;
					}
					if (this.RegionalSettings.WorkDayEndHour != regionalSettings.WorkDayEndHour)
					{
						this.RegionalSettings.WorkDayEndHour = regionalSettings.WorkDayEndHour;
						flag = true;
					}
					if (this.RegionalSettings.Collation != regionalSettings.Collation)
					{
						this.RegionalSettings.Collation = regionalSettings.Collation;
						flag = true;
					}
					if (this.RegionalSettings.FirstDayOfWeek != regionalSettings.FirstDayOfWeek)
					{
						this.RegionalSettings.FirstDayOfWeek = regionalSettings.FirstDayOfWeek;
						flag = true;
					}
					if (this.RegionalSettings.FirstWeekOfYear != regionalSettings.FirstWeekOfYear)
					{
						this.RegionalSettings.FirstWeekOfYear = regionalSettings.FirstWeekOfYear;
						flag = true;
					}
				}
			}
			else
			{
				this.RegionalSettings = null;
				flag = true;
			}
			if (languageSettings != null)
			{
				if (this.LanguageSettings.MUILanguages != languageSettings.MUILanguages)
				{
					this.LanguageSettings.MUILanguages = languageSettings.MUILanguages;
					flag = true;
				}
				if (this.LanguageSettings.ContentLanguages != languageSettings.ContentLanguages)
				{
					this.LanguageSettings.ContentLanguages = languageSettings.ContentLanguages;
					flag = true;
				}
			}
			if (flag)
			{
				this.Update();
			}
		}

		// Token: 0x0600EE95 RID: 61077 RVA: 0x005D7E82 File Offset: 0x005D6082
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal void Delete_Client()
		{
			if (this.ParentCollection == null)
			{
				throw new SPException(SPResource.GetString("CannotFindUserCollection", new object[0]));
			}
			this.ParentCollection.Remove(this.LoginName);
		}

		// Token: 0x0600EE96 RID: 61078 RVA: 0x005D7EB4 File Offset: 0x005D60B4
		private bool TryDetermineLanguageAndRegionSettingsForUser()
		{
			bool flag = false;
			if (this.m_web.CurrentUser != null && this.UserId != null && this.m_web.CurrentUser.UserId != null && !this.UserId.NameId.Equals(this.m_web.CurrentUser.UserId.NameId))
			{
				try
				{
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.GetUserRegionalSettings, this.m_web))
					{
						SqlSession sqlSession = this.m_web.Site.SqlSession;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetUserLanguageAndRegionSettings(new Guid?(this.m_web.Site.ID), new int?(this.ID)))
						{
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
							{
								if (!sqlDataReader.Read())
								{
									throw new SPException(string.Format(CultureInfo.CurrentUICulture, "CannotFindUserException", new object[]
									{
										this.ID,
										this.m_web.Site.ID
									}));
								}
								this.ParseLanguageAndRegionResults(sqlDataReader, out this.m_spRegionalSettings, out this.m_spLanguageSettings);
							}
						}
					}
					this.m_spRegionalSettingsInitialized = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2472138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, ex.Message);
					this.m_spRegionalSettings = null;
					this.m_spLanguageSettings = new SPLanguageSettings();
				}
				finally
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600EE97 RID: 61079 RVA: 0x005D80B4 File Offset: 0x005D62B4
		private void ParseLanguageAndRegionResults(SqlDataReader dataReader, out SPRegionalSettings regionalSettings, out SPLanguageSettings languageSettings)
		{
			string[] array = new string[2];
			regionalSettings = null;
			array[0] = (dataReader.IsDBNull(0) ? string.Empty : dataReader.GetString(0));
			array[1] = (dataReader.IsDBNull(1) ? string.Empty : dataReader.GetString(1));
			languageSettings = new SPLanguageSettings(array);
			if (dataReader.IsDBNull(2))
			{
				return;
			}
			int @int = dataReader.GetInt32(2);
			short num = (dataReader.IsDBNull(3) ? 0 : dataReader.GetInt16(3));
			short num2 = (short)(dataReader.IsDBNull(4) ? 0 : dataReader.GetByte(4));
			short num3 = (dataReader.IsDBNull(5) ? ((short)this.m_web.RegionalSettings.GetDefaultCalendarType(@int)) : dataReader.GetInt16(5));
			short num4 = (dataReader.IsDBNull(6) ? -1 : ((short)dataReader.GetByte(6)));
			bool flag = (dataReader.IsDBNull(7) ? this.m_web.RegionalSettings.GetDefaultTime24((uint)@int) : dataReader.GetBoolean(7));
			short num5 = (dataReader.IsDBNull(8) ? ((short)this.m_web.RegionalSettings.TimeZone.ID) : dataReader.GetInt16(8));
			short num6 = (dataReader.IsDBNull(9) ? 1020 : dataReader.GetInt16(9));
			short num7 = (dataReader.IsDBNull(10) ? 480 : dataReader.GetInt16(10));
			short num8 = (dataReader.IsDBNull(11) ? 62 : dataReader.GetInt16(11));
			bool flag2;
			uint num9;
			short num10;
			if (num4 >= 0)
			{
				flag2 = Convert.ToBoolean((int)(num4 & 32), CultureInfo.InvariantCulture);
				num9 = (uint)(num4 & 7);
				num10 = (short)((num4 >> 3) & 3);
			}
			else
			{
				CultureInfo cultureInfo = new CultureInfo(@int, false);
				flag2 = false;
				num9 = (uint)cultureInfo.DateTimeFormat.FirstDayOfWeek;
				num10 = (short)cultureInfo.DateTimeFormat.CalendarWeekRule;
			}
			regionalSettings = new SPRegionalSettings(this.m_web, @int, Convert.ToUInt16(num5, CultureInfo.InvariantCulture), flag, num3, num, this.m_web.RegionalSettings.Collation, this.m_web.RegionalSettings.CollationLCID, num2, flag2, num10, num9, num8, num7, num6, true);
		}

		// Token: 0x0600EE98 RID: 61080 RVA: 0x005D82C4 File Offset: 0x005D64C4
		private void GetRegionalSettings()
		{
			if (this.m_spRegionalSettings == null && !this.m_spRegionalSettingsInitialized && !this.TryDetermineLanguageAndRegionSettingsForUser())
			{
				bool flag = false;
				int num = 0;
				short num2 = 0;
				short num3 = 0;
				ushort num4 = 0;
				short num5 = 0;
				bool flag2 = false;
				short num6 = 0;
				bool flag3 = false;
				short num7 = 0;
				uint num8 = 0U;
				short num9 = 0;
				short num10 = 0;
				short num11 = 0;
				uint num12 = 0U;
				this.m_web.Request.GetUserRegionalSettings(this.m_web.Url, out flag, out num, out num2, out num3, out num4, out num5, out flag2, out num6, out flag3, out num7, out num8, out num9, out num10, out num11, out num12);
				if (flag)
				{
					this.m_spRegionalSettings = new SPRegionalSettings(this.m_web, num, num4, flag2, num2, num3, num5, num12, num6, flag3, num7, num8, num9, num10, num11, true);
				}
				this.m_spRegionalSettingsInitialized = true;
			}
		}

		// Token: 0x0600EE99 RID: 61081 RVA: 0x005D838C File Offset: 0x005D658C
		internal bool SyncInfoFromActiveDirectoryToListItem()
		{
			if (!this.m_isWindowsAccount)
			{
				return false;
			}
			string loginName = this.LoginName;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			try
			{
				if (SPUtility.GetUserInfoFromAD(this.m_web.Site.WebApplication, loginName, this.m_web.GetSiteUserAccountDirectoryPath(), out text, out text2, out text3, out text4, out text5, out text6))
				{
					if (string.IsNullOrEmpty(text5))
					{
						text5 = text;
					}
					SPListItem itemByIdSelectedFields = this.m_web.SiteUserInfoList.GetItemByIdSelectedFields(this.ID, new string[0]);
					itemByIdSelectedFields["JobTitle"] = text3;
					itemByIdSelectedFields["SipAddress"] = text5;
					itemByIdSelectedFields["MobilePhone"] = text6;
					itemByIdSelectedFields["Department"] = text4;
					itemByIdSelectedFields.Update();
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946155875U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to sync information for \"{0}\" from active directory to user profile in site {1}. Error message: {2}", new object[]
				{
					loginName,
					this.m_web.Url,
					ex.Message
				});
			}
			return false;
		}

		// Token: 0x0600EE9A RID: 61082 RVA: 0x005D84B0 File Offset: 0x005D66B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected override void InitMember()
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			string url = this.m_web.Url;
			SPRequest request = this.m_web.Request;
			if (this.m_IdToQuery != 0U)
			{
				request.GetUsersDataAsSafeArray(url, 5U, 0U, string.Empty, this.m_IdToQuery, out num, out num2, out obj);
			}
			else if (this.m_strSID != null)
			{
				request.GetUsersDataAsSafeArray(url, 7U, 0U, "", 0U, out num, out num2, out obj);
			}
			else if (this.m_strEmail != null)
			{
				request.GetUsersDataAsSafeArray(url, 8U, 0U, this.m_strEmail, 0U, out num, out num2, out obj);
			}
			else
			{
				request.GetUsersDataAsSafeArray(url, 6U, (uint)this.m_ucf, this.m_strInternalIdentifier, 0U, out num, out num2, out obj);
			}
			this.m_arrMembersData = (object[,])obj;
			this.m_index = 0U;
			this.m_bDataInitialized = true;
			if (this.m_arrMembersData == null)
			{
				this.m_bDataInitialized = false;
				throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
			}
		}

		// Token: 0x0600EE9B RID: 61083 RVA: 0x005D859F File Offset: 0x005D679F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsLicensedForEntity(string licenseEntity, bool disableReadFromCache)
		{
			return SPUser.IsLicensedForEntity(this.LoginName, licenseEntity, disableReadFromCache);
		}

		// Token: 0x0600EE9C RID: 61084 RVA: 0x005D8604 File Offset: 0x005D6804
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static bool IsLicensedForEntity(string accountName, string licenseEntity, bool disableReadFromCache)
		{
			if (string.IsNullOrWhiteSpace(licenseEntity))
			{
				throw new ArgumentException(null, "licenseEntity");
			}
			if (string.IsNullOrWhiteSpace(accountName))
			{
				throw new ArgumentException(null, "accountName");
			}
			bool flag = false;
			try
			{
				DirectorySessionOptions directorySessionOptions = DirectorySessionOptions.None;
				if (disableReadFromCache)
				{
					directorySessionOptions |= DirectorySessionOptions.DisableReadFromCache;
				}
				DirectorySession directorySession = new DirectorySession(directorySessionOptions);
				IEnumerable<Microsoft.Office.Server.Directory.User> enumerable = null;
				UserRequestSchema userRequestSchema = new UserRequestSchema();
				userRequestSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.AssignedPlans);
				if (SPClaimEncodingManager.IsEncodedClaim(accountName))
				{
					accountName = SPClaimEncodingManager.DecodeClaim(accountName).Value;
				}
				using (new SPMonitoredScope("SPUser.IsLicensedForEntity: Getting user", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>
					{
						new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, accountName)
					};
					enumerable = directorySession.GetUsers(list, MatchOption.Exact, userRequestSchema);
				}
				if (enumerable == null)
				{
					ULS.SendTraceTag(6636936U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForEntity: Unable to get user from directory. AccountName: [{0}].", new object[] { accountName });
				}
				else if (enumerable.Count<Microsoft.Office.Server.Directory.User>() != 1)
				{
					ULS.SendTraceTag(6636937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForEntity: Number of users returned [{0}]. AccountName: [{1}].", new object[]
					{
						enumerable.Count<Microsoft.Office.Server.Directory.User>(),
						accountName
					});
				}
				else
				{
					Microsoft.Office.Server.Directory.User user = enumerable.FirstOrDefault<Microsoft.Office.Server.Directory.User>();
					if (user != null && user.AssignedPlans != null)
					{
						List<string> list2 = (from x in user.AssignedPlans
							where x.IsEnabled && x.IsSharePointPlan && x.ServicePlanId != null
							select x.ServicePlanId.ToString()).ToList<string>();
						flag = Licenses.HasLicenseForEntity(list2, licenseEntity);
					}
					else
					{
						ULS.SendTraceTag(6636938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPUser.IsLicensedForEntity: User or AssignedPlans property is null. Federated User Id: [{0}]. AccountName: [{1}].", new object[]
						{
							(user != null) ? user.Id : Guid.Empty,
							accountName
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6636939U, ULSCat.msoulscat_WSS_General, ex, "SPUser.IsLicensedForEntity: Exception while checking for license. AccountName: [{0}]. License Entity: [{1}]. Disable read from cache: [{2}]", new object[] { accountName, licenseEntity, disableReadFromCache });
			}
			return flag;
		}

		// Token: 0x17004902 RID: 18690
		// (get) Token: 0x0600EE9D RID: 61085 RVA: 0x005D8870 File Offset: 0x005D6A70
		internal string ExternalSecurityStateToken
		{
			get
			{
				return this.m_web.Request.GetExternalSecurityStateToken();
			}
		}

		// Token: 0x04009579 RID: 38265
		private static Guid LogExcepitonOnUserIdFailure = new Guid("949D29C1-AB82-4B3C-9462-3C6C750DF081");

		// Token: 0x0400957A RID: 38266
		private static Guid CleanLogOnEmailWithoutFallBackKillSwitch = new Guid("14FA70A6-1498-4705-8680-1191440C6F62");

		// Token: 0x0400957B RID: 38267
		private string m_sipAddress;

		// Token: 0x0400957C RID: 38268
		private string m_strInternalIdentifier;

		// Token: 0x0400957D RID: 38269
		private uint m_IdToQuery;

		// Token: 0x0400957E RID: 38270
		private string m_strSID;

		// Token: 0x0400957F RID: 38271
		private string m_strEmail;

		// Token: 0x04009580 RID: 38272
		private SPUserCollectionType m_userCollectionType;

		// Token: 0x04009581 RID: 38273
		private SPAlertCollection m_Alerts;

		// Token: 0x04009582 RID: 38274
		private SPRegionalSettings m_spRegionalSettings;

		// Token: 0x04009583 RID: 38275
		private SPLanguageSettings m_spLanguageSettings;

		// Token: 0x04009584 RID: 38276
		private bool m_isWindowsAccount;

		// Token: 0x04009585 RID: 38277
		private bool m_spRegionalSettingsInitialized;

		// Token: 0x04009586 RID: 38278
		private bool m_isSiteAuditor;

		// Token: 0x04009587 RID: 38279
		private SPUserIdInfo m_userIdInfo;

		// Token: 0x04009588 RID: 38280
		private SPUserCollection m_parentCollection;

		// Token: 0x04009589 RID: 38281
		private SPUserCollectionFlags m_ucf;

		// Token: 0x0400958A RID: 38282
		private bool m_isSiteAdminChanged;

		// Token: 0x0400958B RID: 38283
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());
	}
}
