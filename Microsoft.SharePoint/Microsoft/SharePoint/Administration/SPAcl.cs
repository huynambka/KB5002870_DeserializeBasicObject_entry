using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000709 RID: 1801
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPAcl<T> : IEnumerable<SPAce<T>>, IEnumerable
	{
		// Token: 0x17001335 RID: 4917
		// (get) Token: 0x0600461E RID: 17950 RVA: 0x0022B9F7 File Offset: 0x00229BF7
		public int Count
		{
			get
			{
				return this.m_Aces.Count;
			}
		}

		// Token: 0x17001336 RID: 4918
		public SPAce<T> this[int index]
		{
			get
			{
				return this.m_Aces[index];
			}
		}

		// Token: 0x17001337 RID: 4919
		public SPAce<T> this[string principalName]
		{
			get
			{
				int num;
				if (principalName != null && this.m_AcePrincipalNameLookup.TryGetValue(principalName.ToLowerInvariant(), out num))
				{
					return this.m_Aces[num];
				}
				return null;
			}
		}

		// Token: 0x17001338 RID: 4920
		// (get) Token: 0x06004621 RID: 17953 RVA: 0x0022BA47 File Offset: 0x00229C47
		// (set) Token: 0x06004622 RID: 17954 RVA: 0x0022BA4F File Offset: 0x00229C4F
		public T AnonymousPermissionMask
		{
			get
			{
				return this.m_AnonymousPermissionMask;
			}
			set
			{
				this.m_AnonymousPermissionMask = value;
			}
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x0022BA58 File Offset: 0x00229C58
		public SPAcl()
		{
			this.Init();
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x0022BA68 File Offset: 0x00229C68
		public SPAcl(SPAcl<T> acl)
		{
			this.Init();
			if (acl == null)
			{
				throw new ArgumentNullException("acl");
			}
			foreach (SPAce<T> space in acl)
			{
				this.Add(space.PrincipalName, space.m_DisplayName, space.BinaryIdType, space.BinaryId, space.GrantRightsMask, space.DenyRightsMask);
			}
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x0022BAF0 File Offset: 0x00229CF0
		internal SPAcl(string persistedAcl)
		{
			this.Init();
			if (string.IsNullOrEmpty(persistedAcl))
			{
				return;
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(persistedAcl));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && !(xmlTextReader.Name != "ace"))
				{
					string attribute = xmlTextReader.GetAttribute("identityName");
					ulong num = Convert.ToUInt64(xmlTextReader.GetAttribute("allowRights"), CultureInfo.InvariantCulture);
					ulong num2 = Convert.ToUInt64(xmlTextReader.GetAttribute("denyRights"), CultureInfo.InvariantCulture);
					string attribute2 = xmlTextReader.GetAttribute("displayName");
					string attribute3 = xmlTextReader.GetAttribute("sid");
					string attribute4 = xmlTextReader.GetAttribute("binaryIdType");
					string attribute5 = xmlTextReader.GetAttribute("binaryId");
					if (string.IsNullOrEmpty(attribute2) && string.IsNullOrEmpty(attribute3))
					{
						this.Add(attribute, (T)((object)num), (T)((object)num2));
					}
					else if (!string.IsNullOrEmpty(attribute4) && !string.IsNullOrEmpty(attribute5))
					{
						SPIdentifierType spidentifierType = (SPIdentifierType)Convert.ToInt32(attribute4, CultureInfo.InvariantCulture);
						byte[] array = Convert.FromBase64String(attribute5);
						this.Add(attribute, attribute2, spidentifierType, array, (T)((object)num), (T)((object)num2));
					}
					else
					{
						SPIdentifierType spidentifierType2 = SPIdentifierType.SecurityIdentifier;
						byte[] array2 = null;
						if (!string.IsNullOrEmpty(attribute3))
						{
							spidentifierType2 = SPIdentifierType.SecurityIdentifier;
							array2 = Convert.FromBase64String(attribute3);
						}
						else if (SPClaimEncodingManager.IsEncodedClaim(attribute))
						{
							spidentifierType2 = SPIdentifierType.UserKey;
							if (!SPClaimEncodingManager.IsEncodedClaimUser(attribute))
							{
								array2 = SPUtility.GetBinaryUserId(attribute);
							}
							else
							{
								try
								{
									array2 = SPUtility.GetBinaryUserId(attribute);
								}
								catch
								{
									ULS.SendTraceTag(898080U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce {0} is not properly resolved. This policy will not be effective.", new object[] { attribute });
									continue;
								}
							}
						}
						this.Add(attribute, attribute2, spidentifierType2, array2, (T)((object)num), (T)((object)num2));
					}
				}
			}
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x0022BCEC File Offset: 0x00229EEC
		static SPAcl()
		{
			bool flag = false;
			try
			{
				flag = Enum.GetUnderlyingType(typeof(T)) == Enum.GetUnderlyingType(typeof(SPBasePermissions));
			}
			catch (ArgumentException)
			{
			}
			if (!flag)
			{
				throw new SPException("The generic type must be an enumeration of unsigned long values.");
			}
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x0022BD44 File Offset: 0x00229F44
		internal string Serialize()
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("acl");
			foreach (SPAce<T> space in this)
			{
				xmlTextWriter.WriteStartElement("ace");
				xmlTextWriter.WriteAttributeString("identityName", space.PrincipalName);
				xmlTextWriter.WriteAttributeString("displayName", space.m_DisplayName);
				xmlTextWriter.WriteAttributeString("sid", (space.RawSid == null) ? string.Empty : Convert.ToBase64String(space.RawSid));
				xmlTextWriter.WriteAttributeString("binaryIdType", Convert.ToString((int)space.BinaryIdType, CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("binaryId", Convert.ToBase64String(space.BinaryId, Base64FormattingOptions.None));
				xmlTextWriter.WriteAttributeString("allowRights", ((ulong)((object)space.GrantRightsMask)).ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteAttributeString("denyRights", ((ulong)((object)space.DenyRightsMask)).ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
			return stringBuilder.ToString();
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x0022BE9C File Offset: 0x0022A09C
		public bool MigrateUserAccount(string oldPrincipalName, string newPrincipalName)
		{
			return this.MigrateUserAccount(oldPrincipalName, newPrincipalName, null);
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x0022BEA8 File Offset: 0x0022A0A8
		public bool MigrateUserAccount(string oldPrincipalName, string newPrincipalName, IEnumerable<byte[]> allowedOldBinaryIds)
		{
			SPAce<T> space = this[oldPrincipalName];
			SPAce<T> space2 = this[newPrincipalName];
			if (space == null)
			{
				return false;
			}
			if (space.BinaryId != null && allowedOldBinaryIds != null && space.BinaryId.Length > 0 && !allowedOldBinaryIds.Contains(space.BinaryId, ByteArrayComparer.Comparer))
			{
				return false;
			}
			if (space2 != null)
			{
				this.Remove(space2);
			}
			SPAce<T> space3 = this.CreateAce(newPrincipalName, space.GrantRightsMask, space.DenyRightsMask);
			this.m_Aces[this.m_AcePrincipalNameLookup[space.PrincipalName]] = space3;
			this.UpdateDictionaries();
			return true;
		}

		// Token: 0x0600462A RID: 17962 RVA: 0x0022BF37 File Offset: 0x0022A137
		public SPAce<T> Add(SPAce<T> ace)
		{
			return this.Add(ace.PrincipalName, ace.m_DisplayName, ace.BinaryIdType, ace.BinaryId, ace.GrantRightsMask, ace.DenyRightsMask);
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x0022BF64 File Offset: 0x0022A164
		public SPAce<T> Add(string principalName, T grantRightsMask, T denyRightsMask)
		{
			SPAce<T> space = this.CreateAce(principalName, grantRightsMask, denyRightsMask);
			return this.Add(space);
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x0022BF84 File Offset: 0x0022A184
		public SPAce<T> Add(string principalName, T grantRightsMask, T denyRightsMask, SPSite scopeSite)
		{
			SPAce<T> space = null;
			if (scopeSite != null)
			{
				ULS.SendTraceTag(6636121U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Verbose, "Resolving ACE using site-scoped AD lookup");
				try
				{
					SPClaimsOperationContext spclaimsOperationContext = SPClaimsOperationContext.Create(scopeSite);
					using (new SPClaimsOperationContextScope(spclaimsOperationContext))
					{
						space = this.Add(principalName, grantRightsMask, denyRightsMask);
					}
					return space;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6636122U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Unable to resolve ACE using site-scoped AD lookup: <name>{0}</name>. Exception: {1}", new object[] { principalName, ex });
					return space;
				}
			}
			ULS.SendTraceTag(6636123U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Medium, "Resolving ACE using network-wide lookup");
			space = this.Add(principalName, grantRightsMask, denyRightsMask);
			return space;
		}

		// Token: 0x0600462D RID: 17965 RVA: 0x0022C040 File Offset: 0x0022A240
		public SPAce<T> Add(string principalName, string displayName, byte[] securityIdentifier, T grantRightsMask, T denyRightsMask)
		{
			SPIdentifierType spidentifierType;
			byte[] array;
			if (securityIdentifier != null)
			{
				spidentifierType = SPIdentifierType.SecurityIdentifier;
				array = securityIdentifier;
			}
			else
			{
				spidentifierType = SPIdentifierType.UserKey;
				array = SPUtility.GetBinaryUserId(principalName);
				ULS.SendTraceTag(898081U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.Verbose, "SPAce PrincipalName {0} user key lookup has been successful.", new object[] { principalName });
			}
			SPAce<T> space = this.CreateAce(principalName, displayName, spidentifierType, array, grantRightsMask, denyRightsMask);
			return this.Add(space);
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x0022C09C File Offset: 0x0022A29C
		public SPAce<T> Add(string principalName, string displayName, SPIdentifierType identifierType, byte[] identifier, T grantRightsMask, T denyRightsMask)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			SPAce<T> space = this.CreateAce(principalName, displayName, identifierType, identifier, grantRightsMask, denyRightsMask);
			int num;
			if (!this.m_AceLookup.TryGetValue(space.Id, out num))
			{
				this.m_Aces.Add(space);
				int num2 = this.m_Aces.Count - 1;
				this.m_AceLookup[space.Id] = num2;
				this.m_AcePrincipalNameLookup[space.PrincipalName] = num2;
			}
			else
			{
				space = this[num];
				space.GrantRightsMask = grantRightsMask;
				space.DenyRightsMask = denyRightsMask;
			}
			this.m_RightsList = null;
			this.OnAdd(space);
			return space;
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x0022C144 File Offset: 0x0022A344
		public void Clear()
		{
			this.m_Aces.Clear();
			this.UpdateDictionaries();
		}

		// Token: 0x06004630 RID: 17968 RVA: 0x0022C158 File Offset: 0x0022A358
		public bool DoesUserHavePermissions(T permissions)
		{
			ulong num = Convert.ToUInt64(permissions, CultureInfo.InvariantCulture);
			return (num & this.CalculatePermissions()) == num;
		}

		// Token: 0x06004631 RID: 17969 RVA: 0x0022C184 File Offset: 0x0022A384
		public T EffectivePermissions()
		{
			ulong num = this.CalculatePermissions();
			return (T)((object)Enum.ToObject(typeof(T), num));
		}

		// Token: 0x06004632 RID: 17970 RVA: 0x0022C1AD File Offset: 0x0022A3AD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_Aces.GetEnumerator();
		}

		// Token: 0x06004633 RID: 17971 RVA: 0x0022C1BF File Offset: 0x0022A3BF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPAce<T>> GetEnumerator()
		{
			return this.m_Aces.GetEnumerator();
		}

		// Token: 0x06004634 RID: 17972 RVA: 0x0022C1D4 File Offset: 0x0022A3D4
		public void Remove(string principalName)
		{
			if (principalName == null)
			{
				throw new ArgumentNullException("principalName");
			}
			try
			{
				int num = this.m_AcePrincipalNameLookup[principalName.ToLowerInvariant()];
				this.m_Aces.RemoveAt(num);
				this.UpdateDictionaries();
			}
			catch (KeyNotFoundException)
			{
				throw new SPException(SPResource.GetString("PolicyUserNotFound", new object[0]));
			}
		}

		// Token: 0x06004635 RID: 17973 RVA: 0x0022C23C File Offset: 0x0022A43C
		public void Remove(SPAce<T> ace)
		{
			if (ace == null)
			{
				throw new ArgumentNullException("ace");
			}
			this.Remove(ace.PrincipalName);
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x0022C258 File Offset: 0x0022A458
		internal bool TryMigratePrincipal(string oldPrincipalName, string newDisplayName, string newPrincipalName, byte[] newUserKey)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20828937U), ULSCat.msoulscat_WSS_Migrate, "oldPrincipalName", oldPrincipalName);
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(20828938U), ULSCat.msoulscat_WSS_Migrate, "newPrincipalName", newPrincipalName);
			SPArgumentHelper.LogAndThrowOnNullOrEmpty<byte>(TaggingUtilities.ReserveTag(20828939U), ULSCat.msoulscat_WSS_Migrate, "newUserKey", newUserKey);
			this.LogAndThrowIfUserKeyIsSid(newUserKey);
			bool flag = true;
			try
			{
				SPAce<T> space = this[oldPrincipalName];
				if (space == null)
				{
					ULS.SendTraceTag(20828940U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "SPAcl does not contain ACE with principal name. Not migrating. Principal name: '{0}'.", new object[] { oldPrincipalName });
				}
				else
				{
					SPAce<T> space2 = this[newPrincipalName];
					if (space2 != null)
					{
						ULS.SendTraceTag(20828941U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "SPAcl already contains ACE with destination principal name. Removing. Principal name: '{0}'.", new object[] { newPrincipalName });
						this.Remove(space2);
					}
					ULS.SendTraceTag(20828942U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Attempting to migrate SPAce. Source name: '{0}', Target name: '{1}'.", new object[] { oldPrincipalName, newPrincipalName });
					if (string.IsNullOrWhiteSpace(newDisplayName))
					{
						ULS.SendTraceTag(20828943U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "Supplied display name is null or contains only white space. Using old display name. Name: '{0}'.", new object[] { space.DisplayName });
						newDisplayName = space.DisplayName;
					}
					SPAce<T> space3 = this.CreateAce(newPrincipalName, newDisplayName, SPIdentifierType.UserKey, newUserKey, space.GrantRightsMask, space.DenyRightsMask);
					this.m_Aces[this.m_AcePrincipalNameLookup[space.PrincipalName]] = space3;
					this.UpdateDictionaries();
					ULS.SendTraceTag(20828944U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "TryMigratePrincipal succeeds. Source name: '{0}', Target name: '{1}'.", new object[] { oldPrincipalName, newPrincipalName });
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20828945U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.High, "TryMigratePrincipal fails. Source name: '{0}', Target name: '{1}', Exception: '{2}'.", new object[] { oldPrincipalName, newPrincipalName, ex });
			}
			return flag;
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x0022C44C File Offset: 0x0022A64C
		protected virtual void OnAdd(SPAce<T> ace)
		{
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x0022C44E File Offset: 0x0022A64E
		[Obsolete("Use a constructor to initialize SPAcl in a derived class.")]
		protected void Init()
		{
			this.m_AceLookup = new Dictionary<string, int>();
			this.m_AcePrincipalNameLookup = new Dictionary<string, int>();
			this.m_Aces = new List<SPAce<T>>();
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x0022C474 File Offset: 0x0022A674
		private void LogAndThrowIfUserKeyIsSid(byte[] userKey)
		{
			bool flag = false;
			try
			{
				if (userKey == null)
				{
					ULS.SendTraceTag(20828946U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "LogAndThrowIfUserKeyIsSid receives a null userKey. Not a SID, but also should not happen.");
				}
				else
				{
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(userKey, 0);
					ULS.SendTraceTag(20828947U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Unexpected, "User key contains a bare SID. This API is not expected to be called with that kind of user key. SID: '{0}'.", new object[] { securityIdentifier.Value });
					flag = true;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(20828948U, ULSCat.msoulscat_WSS_Migrate, ULSTraceLevel.Medium, "Success! User key is not a SID. Expected exception: '{0}'.", new object[] { ex });
			}
			if (flag)
			{
				throw new ArgumentException("userKey contains a bare SID value.", "userKey");
			}
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x0022C520 File Offset: 0x0022A720
		protected virtual ulong CalculatePermissions()
		{
			ulong num = 0UL;
			ulong num2 = 0UL;
			object obj = this.ConstructRightsList();
			if (SPUtilityInternal.CurrentUserIdentity.IsAuthenticated)
			{
				using (SPRequestAny requestAuthAny = SPFarm.RequestAuthAny)
				{
					bool flag;
					bool flag2;
					requestAuthAny.Request.CalculatePermissionsForCurrentThread(ref obj, true, out num, out num2, out flag, out flag2);
				}
				return num & ~num2;
			}
			if (this.AnonymousPermissionMask != null)
			{
				return Convert.ToUInt64(this.AnonymousPermissionMask, CultureInfo.InvariantCulture);
			}
			return 0UL;
		}

		// Token: 0x0600463B RID: 17979 RVA: 0x0022C5B0 File Offset: 0x0022A7B0
		private object[] ConstructRightsList()
		{
			if (this.m_RightsList != null)
			{
				return this.m_RightsList;
			}
			int num = this.Count * SPPolicyCollection.PolicyCacheFieldsPerPrincipal;
			List<object> list = new List<object>(num);
			foreach (SPAce<T> space in this.m_Aces)
			{
				list.Add(space.BinaryId);
				list.Add(0);
				list.Add(space.GrantRightsMask);
				list.Add(space.DenyRightsMask);
				this.ConstructAceForClaimsOrWindows(list, space);
			}
			this.m_RightsList = list.ToArray();
			return this.m_RightsList;
		}

		// Token: 0x0600463C RID: 17980 RVA: 0x0022C674 File Offset: 0x0022A874
		private void ConstructAceForClaimsOrWindows(List<object> retval, SPAce<T> ace)
		{
			try
			{
				byte[] array = null;
				if (ace.IsWindowsAuthenticationMode)
				{
					bool flag = PeopleEditor.SidIsGroup(ace.BinaryId);
					if (flag)
					{
						SPClaimProviderConvertUserToClaim spclaimProviderConvertUserToClaim = new SPClaimProviderConvertUserToClaim();
						SPClaim spclaim = spclaimProviderConvertUserToClaim.ConvertWindowsSidToClaim(SPClaimProviderManager.Local, ace.RawSid, flag);
						if (spclaim != null && SPClaimEncodingManager.IsClaimEncodable(spclaim))
						{
							string text = SPClaimEncodingManager.EncodeClaim(spclaim);
							array = SPUtility.GetBinaryUserId(text);
						}
					}
					else
					{
						string fullUserKeyFromUserSid = SPActiveDirectoryClaimProvider.GetFullUserKeyFromUserSid(ace.StringSid);
						array = SPUtility.ByteArrayFromString(fullUserKeyFromUserSid);
					}
				}
				else
				{
					array = null;
					if (SPIdentifierType.UserKey == ace.BinaryIdType && ace.BinaryId != null)
					{
						string text2 = SPUtility.StringFromByteArray(ace.BinaryId);
						array = SPClaimProviderConvertUserFromClaim.ConvertWindowsClaimToBinarySid(text2);
					}
					else if (SPClaimEncodingManager.IsEncodedClaim(ace.PrincipalName))
					{
						if (!SPClaimEncodingManager.IsEncodedClaimUser(ace.PrincipalName))
						{
							array = SPClaimProviderConvertUserFromClaim.ConvertWindowsClaimToBinarySid(ace.PrincipalName);
						}
						else
						{
							try
							{
								array = SPUtility.GetBinaryUserId(ace.PrincipalName);
							}
							catch
							{
								ULS.SendTraceTag(898082U, ULSCat.msoulscat_WSS_Configuration, ULSTraceLevel.High, "SPAce {0} is not properly resolved. This policy will not be effective.", new object[] { ace.PrincipalName });
							}
						}
					}
					if (array == null)
					{
						string text3 = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true).ToEncodedString();
						if (string.Equals(ace.PrincipalName, text3, StringComparison.OrdinalIgnoreCase))
						{
							SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
							array = new byte[securityIdentifier.BinaryLength];
							securityIdentifier.GetBinaryForm(array, 0);
						}
					}
				}
				if (array != null)
				{
					retval.Add(array);
					retval.Add(0);
					retval.Add(ace.GrantRightsMask);
					retval.Add(ace.DenyRightsMask);
				}
			}
			catch (Exception ex)
			{
				string text4 = null;
				try
				{
					text4 = ace.PrincipalName;
				}
				catch
				{
				}
				ULS.SendTraceTag(1680879980U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPAcl.ConstructRightsList() encountered an invalid principal, skipped: {0}, Exception: {1}.", new object[] { text4, ex });
			}
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x0022C88C File Offset: 0x0022AA8C
		private void UpdateDictionaries()
		{
			this.m_AceLookup.Clear();
			this.m_AcePrincipalNameLookup.Clear();
			this.m_RightsList = null;
			for (int i = 0; i < this.m_Aces.Count; i++)
			{
				SPAce<T> space = this.m_Aces[i];
				this.m_AceLookup[space.Id] = i;
				this.m_AcePrincipalNameLookup[space.PrincipalName] = i;
			}
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x0022C900 File Offset: 0x0022AB00
		private SPAce<T> CreateAce(string principalName, T grantRightsMask, T denyRightsMask)
		{
			string empty = string.Empty;
			SPIdentifierType spidentifierType = SPIdentifierType.SecurityIdentifier;
			byte[] array = null;
			principalName = SPSecurity.ResolveUser(principalName, ref empty, ref array);
			if (array == null)
			{
				spidentifierType = SPIdentifierType.UserKey;
				array = SPUtility.GetBinaryUserId(principalName);
				if (array == null)
				{
					throw new SPException(SPResource.GetString("PolicyUserNotFound", new object[0]));
				}
			}
			return this.CreateAce(principalName, empty, spidentifierType, array, grantRightsMask, denyRightsMask);
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x0022C954 File Offset: 0x0022AB54
		private SPAce<T> CreateAce(string principalName, string displayName, SPIdentifierType identifierType, byte[] identifier, T grantRightsMask, T denyRightsMask)
		{
			return new SPAce<T>(principalName, displayName, identifierType, identifier)
			{
				GrantRightsMask = grantRightsMask,
				DenyRightsMask = denyRightsMask
			};
		}

		// Token: 0x04002C7C RID: 11388
		private const string ElementNameAcl = "acl";

		// Token: 0x04002C7D RID: 11389
		private const string ElementNameAce = "ace";

		// Token: 0x04002C7E RID: 11390
		private const string ColNameUserOrGroup = "identityName";

		// Token: 0x04002C7F RID: 11391
		private const string ColNameDisplayName = "displayName";

		// Token: 0x04002C80 RID: 11392
		private const string ColNameSID = "sid";

		// Token: 0x04002C81 RID: 11393
		private const string ColNameBinaryId = "binaryId";

		// Token: 0x04002C82 RID: 11394
		private const string ColNameBinaryIdType = "binaryIdType";

		// Token: 0x04002C83 RID: 11395
		private const string ColNameAllowRights = "allowRights";

		// Token: 0x04002C84 RID: 11396
		private const string ColNameDenyRights = "denyRights";

		// Token: 0x04002C85 RID: 11397
		private Dictionary<string, int> m_AceLookup;

		// Token: 0x04002C86 RID: 11398
		private Dictionary<string, int> m_AcePrincipalNameLookup;

		// Token: 0x04002C87 RID: 11399
		private List<SPAce<T>> m_Aces;

		// Token: 0x04002C88 RID: 11400
		private T m_AnonymousPermissionMask;

		// Token: 0x04002C89 RID: 11401
		private object[] m_RightsList;
	}
}
