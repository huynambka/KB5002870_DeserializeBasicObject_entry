using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016EB RID: 5867
	[SubsetCallableType]
	[ClientCallableType(Name = "UserCollection", ServerTypeId = "{e090781e-8899-4672-9b3d-a78f49fad19d}", CollectionChildItemType = typeof(SPUser), CollectionIndexerMethodClientName = "GetByLoginName", CollectionCreateEntityMethodClientName = "Create", SampleUrl = "{apiroot}/web/sitegroups({groupid})/users")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUserCollection : SPMemberCollection
	{
		// Token: 0x0600EEE6 RID: 61158 RVA: 0x005D99D8 File Offset: 0x005D7BD8
		internal SPUserCollection(SPWeb web, SPGroup group, SPSecurableObject scope, SPRoleDefinition role, SPUserCollectionType userCollectionType)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_group = group;
			this.m_SecurableObject = scope;
			this.m_role = role;
			this.m_userCollectionType = userCollectionType;
			if ((this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && this.m_group == null) || (this.m_userCollectionType == SPUserCollectionType.UCT_RoleUsers && this.m_role == null))
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x0600EEE7 RID: 61159 RVA: 0x005D9A41 File Offset: 0x005D7C41
		internal SPUserCollection(SPWeb web, string[] strIdenfifiers, SPUserCollectionFlags ucf)
		{
			if (web == null)
			{
				throw new ArgumentException();
			}
			this.m_web = web;
			this.m_readonly = true;
			this.m_userCollectionType = SPUserCollectionType.UCT_Collection;
			this.m_ucf = ucf;
			this.InitUsersCore(true, strIdenfifiers, ucf);
		}

		// Token: 0x1700491A RID: 18714
		// (get) Token: 0x0600EEE8 RID: 61160 RVA: 0x005D9A77 File Offset: 0x005D7C77
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bUsersDataInitialized;
			}
		}

		// Token: 0x1700491B RID: 18715
		// (get) Token: 0x0600EEE9 RID: 61161 RVA: 0x005D9A82 File Offset: 0x005D7C82
		internal SPUserCollectionType UserCollectionType
		{
			get
			{
				return this.m_userCollectionType;
			}
		}

		// Token: 0x1700491C RID: 18716
		// (get) Token: 0x0600EEEA RID: 61162 RVA: 0x005D9A8A File Offset: 0x005D7C8A
		internal SPGroup WithinGroup
		{
			get
			{
				return this.m_group;
			}
		}

		// Token: 0x0600EEEB RID: 61163 RVA: 0x005D9A94 File Offset: 0x005D7C94
		internal int TryGetIdByLogin(string loginName)
		{
			if (this.m_LoginToToIdMap == null)
			{
				this.m_LoginToToIdMap = new Dictionary<string, int>();
				foreach (object obj in this)
				{
					SPUser spuser = (SPUser)obj;
					this.m_LoginToToIdMap.Add(spuser.LoginName.ToLowerInvariant(), spuser.ID);
				}
			}
			loginName = loginName.ToLowerInvariant();
			int num;
			if (this.m_LoginToToIdMap.TryGetValue(loginName, out num))
			{
				return num;
			}
			return -1;
		}

		// Token: 0x1700491D RID: 18717
		// (get) Token: 0x0600EEEC RID: 61164 RVA: 0x005D9B2C File Offset: 0x005D7D2C
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_bUsersDataInitialized)
				{
					this.InitUsers();
				}
				return (int)this.m_dwCount;
			}
		}

		// Token: 0x1700491E RID: 18718
		public SPUser this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)] string loginName]
		{
			[ClientCallableMethod(Name = "GetByLoginName", OperationType = OperationType.Read, ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true)]
			get
			{
				SPUser byLoginNoThrow = this.GetByLoginNoThrow(loginName);
				if (byLoginNoThrow == null)
				{
					throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
				}
				return byLoginNoThrow;
			}
		}

		// Token: 0x1700491F RID: 18719
		public SPUser this[int index]
		{
			get
			{
				if (!this.m_bUsersDataInitialized)
				{
					this.InitUsers();
				}
				if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
				{
					return new SPUser(this.m_web, this.m_SecurableObject, null, this.m_arrUsersData, (uint)index, 0, null, null, this.m_userCollectionType, this.m_ucf, false);
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600EEEF RID: 61167 RVA: 0x005D9BD5 File Offset: 0x005D7DD5
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600EEF0 RID: 61168 RVA: 0x005D9BDE File Offset: 0x005D7DDE
		internal override void Undirty()
		{
			if (!this.m_bUsersDataInitialized)
			{
				this.InitUsers();
			}
		}

		// Token: 0x0600EEF1 RID: 61169 RVA: 0x005D9BEE File Offset: 0x005D7DEE
		internal void GetXml(XmlTextWriter w)
		{
			this.GetXml(w, false);
		}

		// Token: 0x0600EEF2 RID: 61170 RVA: 0x005D9BF8 File Offset: 0x005D7DF8
		internal void GetXml(XmlTextWriter w, bool writeUserKey)
		{
			this.Undirty();
			w.WriteStartElement("Users");
			int num = 0;
			while ((long)num < (long)((ulong)this.m_dwCount))
			{
				this[num].GetXml(w, writeUserKey);
				num++;
			}
			w.WriteEndElement();
		}

		// Token: 0x17004920 RID: 18720
		// (get) Token: 0x0600EEF3 RID: 61171 RVA: 0x005D9C40 File Offset: 0x005D7E40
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

		// Token: 0x17004921 RID: 18721
		// (get) Token: 0x0600EEF4 RID: 61172 RVA: 0x005D9CA4 File Offset: 0x005D7EA4
		public string XmlEx
		{
			get
			{
				if (!this.m_bUsersDataInitialized)
				{
					this.InitUsers();
				}
				StringBuilder stringBuilder = new StringBuilder("<xml xmlns:s=\"uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882\" xmlns:dt=\"uuid:C2F41010-65B3-11d1-A29F-00AA00C14882\" xmlns:rs=\"urn:schemas-microsoft-com:rowset\" xmlns:z=\"#RowsetSchema\" xmlns=\"\"><rs:data>");
				foreach (object obj in this)
				{
					SPUser spuser = (SPUser)obj;
					stringBuilder.Append("<z:row ");
					stringBuilder.Append("ows_ID=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(spuser.ID.ToString()));
					stringBuilder.Append("\" ");
					stringBuilder.Append("ows_Title=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(spuser.Name));
					stringBuilder.Append("\" ");
					stringBuilder.Append("ows_Name=\"");
					stringBuilder.Append(spuser.LoginName);
					stringBuilder.Append("\" ");
					stringBuilder.Append("ows_Email=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(spuser.Email));
					stringBuilder.Append("\" ");
					stringBuilder.Append("/>");
				}
				stringBuilder.Append("</rs:data></xml>");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17004922 RID: 18722
		// (get) Token: 0x0600EEF5 RID: 61173 RVA: 0x005D9DE8 File Offset: 0x005D7FE8
		public string SchemaXmlEx
		{
			get
			{
				string text = "<List ID=\"{900BA96F-F422-4B35-85BB-0140A015D6F4}\" Title=\"UserInfo\" Name=\"{900BA96F-F422-4B35-85BB-0140A015D6F4}\" Description=\"\"><Fields><Field ColName=\"tp_ID\" DisplayName=\"ID\" Type=\"Counter\" Name=\"ID\" PrimaryKey=\"TRUE\" ReadOnly=\"TRUE\" /><Field ColName=\"tp_Title\" DisplayName=\"Full Name\" Type=\"Text\" Name=\"Title\" Required=\"FALSE\" /><Field ColName=\"tp_Identifier\" DisplayName=\"Login Name\" Type=\"Text\" Name=\"Name\" Required=\"TRUE\" /><Field ColName=\"tp_Email\" DisplayName=\"E-mail Address\" Type=\"Text\" Name=\"Email\" Required=\"FALSE\" /></Fields>";
				object obj = text;
				return string.Concat(new object[]
				{
					obj,
					"<RegionalSettings><Locale>",
					this.m_web.Language,
					"</Locale></RegionalSettings></List>"
				});
			}
		}

		// Token: 0x17004923 RID: 18723
		// (get) Token: 0x0600EEF6 RID: 61174 RVA: 0x005D9E33 File Offset: 0x005D8033
		public string ViewSchemaXmlEx
		{
			get
			{
				return "<View Name=\"userInfo\" DefaultView=\"TRUE\" Type=\"HTML\" DisplayName=\"All Items\" Url=\"\" BaseViewID=\"1\"><Query></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Identifier\" /><FieldRef Name=\"Email\" /></ViewFields></View>";
			}
		}

		// Token: 0x0600EEF7 RID: 61175 RVA: 0x005D9E3A File Offset: 0x005D803A
		public SPUser GetByLoginNoThrow(string loginName)
		{
			return this.GetByLoginNoThrow(loginName, SPUserCollectionFlags.UCF_Nil);
		}

		// Token: 0x0600EEF8 RID: 61176 RVA: 0x005D9E44 File Offset: 0x005D8044
		internal SPUser GetByLoginNoThrow(string loginName, SPUserCollectionFlags ucf)
		{
			ULS.SendTraceTag(1881366U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Entering: GetByLoginNoThrow({0})", new object[] { loginName });
			SPGlobal.FilterBlankSize(loginName, 251, "loginName");
			this.InitUsersIfNeeded();
			if (!this.m_bUsersDataInitialized)
			{
				SPUser spuser = null;
				try
				{
					spuser = new SPUser(this.m_web, this.m_SecurableObject, loginName, null, 0U, 0, null, null, this.m_userCollectionType, ucf, false);
				}
				catch (SPException)
				{
				}
				ULS.SendTraceTag(1881369U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Exiting: GetByLoginNoThrow({0})", new object[] { loginName });
				return spuser;
			}
			ULS.SendTraceTag(1881367U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "GetByLoginNoThrow(): m_bUsersDataInitialized=true");
			uint num;
			if (!this.FindUserNoThrow(SPUserCollection.UserFields.LoginName, loginName, out num))
			{
				return null;
			}
			SPUser spuser2 = new SPUser(this.m_web, this.m_SecurableObject, loginName, this.m_arrUsersData, num, 0, null, null, this.m_userCollectionType, this.m_ucf, false);
			ULS.SendTraceTag(1881368U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Exiting: GetByLoginNoThrow({0})", new object[] { loginName });
			return spuser2;
		}

		// Token: 0x0600EEF9 RID: 61177 RVA: 0x005D9F68 File Offset: 0x005D8168
		internal SPUser GetByIDNoThrow(int id)
		{
			this.InitUsersIfNeeded();
			if (!this.m_bUsersDataInitialized)
			{
				SPUser spuser = null;
				try
				{
					spuser = new SPUser(this.m_web, this.m_SecurableObject, null, null, 0U, id, null, null, this.m_userCollectionType, this.m_ucf, false);
				}
				catch (SPException)
				{
				}
				return spuser;
			}
			uint num;
			if (!this.FindUserNoThrow(SPUserCollection.UserFields.ID, id, out num))
			{
				return null;
			}
			return new SPUser(this.m_web, this.m_SecurableObject, null, this.m_arrUsersData, num, 0, null, null, this.m_userCollectionType, this.m_ucf, false);
		}

		// Token: 0x0600EEFA RID: 61178 RVA: 0x005D9FF8 File Offset: 0x005D81F8
		[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read)]
		public SPUser GetByID(int id)
		{
			SPUser byIDNoThrow = this.GetByIDNoThrow(id);
			if (byIDNoThrow == null)
			{
				throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
			}
			this.SetParentCollection(byIDNoThrow);
			return byIDNoThrow;
		}

		// Token: 0x0600EEFB RID: 61179 RVA: 0x005DA02E File Offset: 0x005D822E
		[ClientCallableMethod(Name = "GetByEmail", ReturnObjectIdentity = true, OperationType = OperationType.Read, CacheReturnValue = true)]
		public SPUser GetByEmail([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string emailAddress)
		{
			return this.GetByEmailCore(emailAddress, false);
		}

		// Token: 0x0600EEFC RID: 61180 RVA: 0x005DA038 File Offset: 0x005D8238
		internal SPUser GetByEmailCore(string emailAddress, bool bNoThrow)
		{
			SPGlobal.FilterBlankSize(emailAddress, 255, "email");
			this.InitUsersIfNeeded();
			SPUser spuser;
			if (this.m_bUsersDataInitialized)
			{
				uint num;
				if (!this.FindUserNoThrow(SPUserCollection.UserFields.Email, emailAddress, out num))
				{
					if (bNoThrow)
					{
						return null;
					}
					throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
				}
				else
				{
					spuser = new SPUser(this.m_web, this.m_SecurableObject, null, this.m_arrUsersData, num, 0, null, null, this.m_userCollectionType, this.m_ucf, false);
				}
			}
			else
			{
				spuser = new SPUser(this.m_web, this.m_SecurableObject, null, null, 0U, 0, null, emailAddress, this.m_userCollectionType, this.m_ucf, false);
			}
			this.SetParentCollection(spuser);
			return spuser;
		}

		// Token: 0x0600EEFD RID: 61181 RVA: 0x005DA0E5 File Offset: 0x005D82E5
		private void SetParentCollection(SPUser user)
		{
			if (user != null)
			{
				user.ParentCollection = this;
			}
		}

		// Token: 0x0600EEFE RID: 61182 RVA: 0x005DA0F1 File Offset: 0x005D82F1
		internal SPUser GetBySID(byte[] byteSid)
		{
			if (byteSid != null && byteSid.Length > 0)
			{
				return this.GetBySID(SPGlobal.ConvertSidToStringSid(byteSid));
			}
			throw new ArgumentException();
		}

		// Token: 0x0600EEFF RID: 61183 RVA: 0x005DA110 File Offset: 0x005D8310
		internal SPUser GetBySID(string strSid)
		{
			if (!this.m_bUsersDataInitialized)
			{
				this.InitUsers();
			}
			uint num = this.FindUserSID(strSid);
			return new SPUser(this.m_web, this.m_SecurableObject, null, this.m_arrUsersData, num, 0, null, null, this.m_userCollectionType, this.m_ucf, false);
		}

		// Token: 0x0600EF00 RID: 61184 RVA: 0x005DA15C File Offset: 0x005D835C
		internal SPUser GetFirstUserByTitle(string title)
		{
			if (!this.m_bUsersDataInitialized)
			{
				this.InitUsers();
			}
			uint num;
			if (!this.FindUserNoThrow(SPUserCollection.UserFields.Name, title, out num))
			{
				return null;
			}
			SPUser spuser = new SPUser(this.m_web, this.m_SecurableObject, null, this.m_arrUsersData, num, 0, null, null, this.m_userCollectionType, this.m_ucf, false);
			ULS.SendTraceTag(9197076U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Exiting: GetFirstUserByTitle({0})", new object[] { title });
			return spuser;
		}

		// Token: 0x0600EF01 RID: 61185 RVA: 0x005DA1D4 File Offset: 0x005D83D4
		[ClientCallableMethod(Name = "RemoveByLoginName")]
		public void Remove(string loginName)
		{
			string[] array = new string[] { loginName };
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(loginName);
			this.RemoveCollection(array);
			SPDomainGroupCacheThrottle.ChargeQuota(loginName);
		}

		// Token: 0x0600EF02 RID: 61186 RVA: 0x005DA200 File Offset: 0x005D8400
		[ClientCallableMethod(Name = "RemoveById")]
		public void RemoveByID(int id)
		{
			if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
			{
				if (this.GetByIDNoThrow(id) == null)
				{
					throw new ArgumentException(SPResource.GetString("UserNotFound", new object[] { id }), new ResourceNotFoundException());
				}
				this.RemoveCollection(null, new int[] { id }, false);
				return;
			}
			else
			{
				SPUser byIDNoThrow = this.GetByIDNoThrow(id);
				if (byIDNoThrow == null)
				{
					throw new ArgumentException(SPResource.GetString("UserNotFound", new object[] { id }), new ResourceNotFoundException());
				}
				int[] array = new int[] { id };
				SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(byIDNoThrow);
				this.RemoveCollection(null, array, false);
				SPDomainGroupCacheThrottle.ChargeQuota(byIDNoThrow);
				return;
			}
		}

		// Token: 0x0600EF03 RID: 61187 RVA: 0x005DA2AC File Offset: 0x005D84AC
		[ClientCallableMethod(RemoveParameterFromCollection = 0, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		internal void Remove([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(user);
			this.RemoveByID(user.ID);
			SPDomainGroupCacheThrottle.ChargeQuota(user);
		}

		// Token: 0x0600EF04 RID: 61188 RVA: 0x005DA2D4 File Offset: 0x005D84D4
		public void Remove(int index)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			if (!this.m_bUsersDataInitialized)
			{
				this.InitUsers();
			}
			if (index >= 0 && (long)index < (long)((ulong)this.m_dwCount) && this.m_dwCount != 0U)
			{
				this.RemoveCollection(null, new int[] { (int)this.m_arrUsersData[(int)((UIntPtr)0), (int)((UIntPtr)index)] }, false);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x0600EF05 RID: 61189 RVA: 0x005DA351 File Offset: 0x005D8551
		public SPUserCollection GetCollection(string[] loginNames)
		{
			return this.GetCollectionCore(loginNames, SPUserCollectionFlags.UCF_Nil);
		}

		// Token: 0x0600EF06 RID: 61190 RVA: 0x005DA35C File Offset: 0x005D855C
		internal SPUserCollection GetCollectionCore(string[] loginNames, SPUserCollectionFlags ucf)
		{
			if (loginNames == null)
			{
				throw new ArgumentException();
			}
			for (int i = 0; i < loginNames.GetUpperBound(0) + 1; i++)
			{
				SPGlobal.FilterBlankSize(loginNames[i], 251, "loginName");
			}
			return new SPUserCollection(this.m_web, loginNames, ucf);
		}

		// Token: 0x0600EF07 RID: 61191 RVA: 0x005DA3A8 File Offset: 0x005D85A8
		private void UpdateMembers(object objUpdateInfo, object objAddIds, object objRemoveLogins, object objRemoveIds, bool fSendEmail)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			if (this.m_SecurableObject != null && !this.m_SecurableObject.HasUniqueRoleAssignments)
			{
				throw new SPException(SPResource.GetString("InheritedWeb", new object[0]));
			}
			int num = -1;
			int num2 = -1;
			if (this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers)
			{
				num = this.m_group.ID;
				num2 = this.m_group.CurrentGroupOwnerId;
			}
			else if (this.m_userCollectionType == SPUserCollectionType.UCT_RoleUsers)
			{
				num = this.m_role.Id;
			}
			Guid guid = ((this.m_SecurableObject == null) ? Guid.Empty : this.m_SecurableObject.RoleAssignments.Id);
			SPObjectType spobjectType = ((this.m_SecurableObject == null) ? SPObjectType.Web : this.m_SecurableObject.SecurableObjectImpl.ObjectType);
			string text = ((this.m_SecurableObject == null) ? string.Empty : this.m_SecurableObject.SecurableObjectImpl.ObjectId);
			try
			{
				this.m_web.Request.UpdateMembers(this.m_web.Url, (uint)spobjectType, text, ref guid, num, num2, ref objUpdateInfo, ref objAddIds, ref objRemoveLogins, ref objRemoveIds, false, fSendEmail);
			}
			finally
			{
				this.ClearAllVars();
			}
			if (this.m_group != null && !string.IsNullOrEmpty(this.m_group.DistributionGroupAlias))
			{
				this.m_group.ResynchronizeDistributionGroup();
			}
		}

		// Token: 0x0600EF08 RID: 61192 RVA: 0x005DA504 File Offset: 0x005D8704
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "The collection is read-only")]
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(SecurityException), Condition = "The collection is the farm administrators group and the specified user is not a machine administrator")]
		internal SPUser Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPUserCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(parameters.LoginName);
			this.Add(parameters.LoginName, parameters.Email, parameters.Title, null);
			SPDomainGroupCacheThrottle.ChargeQuota(parameters.LoginName);
			return this.GetByLoginNoThrow(parameters.LoginName);
		}

		// Token: 0x0600EF09 RID: 61193 RVA: 0x005DA55C File Offset: 0x005D875C
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(SecurityException), Condition = "The collection is the farm administrators group and the specified user is not a machine administrator")]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "The collection is read-only")]
		[ClientCallableMethod(Name = "AddUser", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
		internal SPUser AddUser_Client(SPUser user)
		{
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(user);
			SPUserInfo[] array = new SPUserInfo[0];
			this.AddCollection(array, new SPUser[] { user });
			SPDomainGroupCacheThrottle.ChargeQuota(user);
			return user;
		}

		// Token: 0x0600EF0A RID: 61194 RVA: 0x005DA590 File Offset: 0x005D8790
		[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.SPException$-2130575276", ErrorType = typeof(SPException), Condition = "The user does not exist or is not unique.", ErrorCode = -2130575276)]
		[ClientCallableMethod(Name = "Create", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "The collection is read-only")]
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(SecurityException), Condition = "The collection is the farm administrators group and the specified user is not a machine administrator")]
		internal SPUser CreateUser_Client(SPUserEntityData userEntityData)
		{
			if (userEntityData == null)
			{
				throw new ArgumentNullException("userEntityData");
			}
			SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(userEntityData.LoginName);
			this.Add(userEntityData.LoginName, userEntityData.Email, userEntityData.Name, null);
			SPDomainGroupCacheThrottle.ChargeQuota(userEntityData.LoginName);
			SPUser byLoginNoThrow = this.GetByLoginNoThrow(userEntityData.LoginName);
			if (RESTfulCreateOperationContext.Current != null)
			{
				bool flag = this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers;
				using (flag ? new SPSecurity.SuppressAccessDeniedRedirectInScope() : null)
				{
					try
					{
						RESTfulCreateOperationContext.Current.Update(byLoginNoThrow);
						byLoginNoThrow.Update();
					}
					catch (UnauthorizedAccessException)
					{
						if (!flag)
						{
							throw;
						}
					}
				}
			}
			return byLoginNoThrow;
		}

		// Token: 0x0600EF0B RID: 61195 RVA: 0x005DA648 File Offset: 0x005D8848
		internal void AddUser(SPUser user)
		{
			SPUserInfo[] array = new SPUserInfo[0];
			this.AddCollection(array, new SPUser[] { user });
		}

		// Token: 0x0600EF0C RID: 61196 RVA: 0x005DA670 File Offset: 0x005D8870
		public void Add(string loginName, string email, string name, string notes)
		{
			SPUserInfo[] array = new SPUserInfo[1];
			array[0].LoginName = loginName;
			array[0].Name = name;
			array[0].Email = email;
			array[0].Notes = notes;
			this.AddCollection(array);
		}

		// Token: 0x0600EF0D RID: 61197 RVA: 0x005DA6C0 File Offset: 0x005D88C0
		internal void Add(string loginName, string email, string name, string notes, string otherMail)
		{
			SPUserInfo[] array = new SPUserInfo[1];
			array[0].LoginName = loginName;
			array[0].Name = name;
			array[0].Email = email;
			array[0].Notes = notes;
			array[0].OtherMails = otherMail;
			this.AddCollection(array);
		}

		// Token: 0x0600EF0E RID: 61198 RVA: 0x005DA720 File Offset: 0x005D8920
		internal void EnsureShareByLinkGuestUser(string loginName, string displayName, byte[] sidBytes = null)
		{
			SPUser spuser = this.GetByLoginNoThrow(loginName);
			if (spuser != null)
			{
				ULS.SendTraceTag(23618200U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureShareByLinkGuestUser: User already exists");
				return;
			}
			if (sidBytes == null)
			{
				sidBytes = this.GenerateNewSid();
			}
			USERINFOFLAGS userinfoflags = (USERINFOFLAGS)144;
			int num = -1;
			try
			{
				this.m_web.Request.EnsureUserExists(this.m_web.Url, loginName, "", displayName, "", "", (int)userinfoflags, false, false, false, ref sidBytes, false, out num);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2146232060 || ex.ErrorCode == -2147024816)
				{
					ULS.SendTraceTag(20013508U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "EnsureShareByLinkGuestUser: Begin Retry: '{0}'", new object[] { loginName });
					try
					{
						this.ClearAllVars();
						this.Undirty();
						spuser = this.GetByLoginNoThrow(loginName);
						if (spuser != null)
						{
							ULS.SendTraceTag(20013509U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureShareByLinkGuestUser: Retry successfully found user after re-init");
							return;
						}
						this.m_web.Request.EnsureUserExists(this.m_web.Url, loginName, "", displayName, "", "", (int)userinfoflags, false, false, false, ref sidBytes, false, out num);
						goto IL_016A;
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(20013510U, ULSCat.msoulscat_WSS_DocumentSharing, ex2, "EnsureShareByLinkGuestUser: Retry catastrophic failure: '{0}'", new object[] { loginName });
						throw;
					}
					goto IL_0144;
					IL_016A:
					goto IL_016C;
				}
				IL_0144:
				ULS.SendExceptionTag(23618201U, ULSCat.msoulscat_WSS_DocumentSharing, ex, "EnsureShareByLinkGuestUser: Catastrophic failure, no rety possible : '{0}'", new object[] { loginName });
				throw;
			}
			IL_016C:
			this.ClearAllVars();
		}

		// Token: 0x0600EF0F RID: 61199 RVA: 0x005DA8BC File Offset: 0x005D8ABC
		internal void RemoveShareByLinkGuestUser(string loginName)
		{
			this.RemoveCollection(new string[] { loginName }, null, true);
		}

		// Token: 0x0600EF10 RID: 61200 RVA: 0x005DA8E0 File Offset: 0x005D8AE0
		private byte[] GenerateNewSid()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("S-1-9");
			byte[] array = Guid.NewGuid().ToByteArray();
			for (int i = 0; i < array.Length; i += 4)
			{
				uint num = BitConverter.ToUInt32(array, i);
				stringBuilder.AppendFormat("-{0}", num);
			}
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(stringBuilder.ToString());
			ULS.SendTraceTag(1340255U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "GenerateNewSid: New Sid generated: {0}", new object[] { securityIdentifier.Value });
			byte[] array2 = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(array2, 0);
			return array2;
		}

		// Token: 0x0600EF11 RID: 61201 RVA: 0x005DA98C File Offset: 0x005D8B8C
		private void GrantAdditionalAccess(bool fFarmAdmin, SPUserInfo[] addUsersInfo, IEnumerable<SPUser> addUsers)
		{
			bool flag = false;
			SPConfigurationDatabase configurationDatabase = base.Web.Site.WebApplication.ConfigurationDatabase;
			if (!configurationDatabase.Farm.CurrentUserIsAdministrator() && (fFarmAdmin || !this.m_group.ContainsCurrentUser))
			{
				throw new SecurityException();
			}
			List<string> list = new List<string>();
			foreach (SPUserInfo spuserInfo in addUsersInfo)
			{
				list.Add(spuserInfo.LoginName);
			}
			if (addUsers != null)
			{
				foreach (SPUser spuser in addUsers)
				{
					list.Add(spuser.LoginName);
				}
			}
			foreach (string text in list)
			{
				if (base.Web.Request.IsCurrentUserMachineAdmin() && !SPClaimEncodingManager.IsEncodedClaim(text))
				{
					SPServer.AddMemberToLocalAdministrationWorkerProcessGroup(text);
					flag = true;
				}
			}
			if (flag && configurationDatabase.Farm.TimerService != null && configurationDatabase.Farm.TimerService.Instances.Count > 1)
			{
				SPUpdateWorkerProcessGroup spupdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(configurationDatabase.Farm.TimerService, list.ToArray(), null);
				spupdateWorkerProcessGroup.Update();
			}
			if (fFarmAdmin)
			{
				SPFarm.ClearAdministratorsCache();
			}
		}

		// Token: 0x0600EF12 RID: 61202 RVA: 0x005DAB08 File Offset: 0x005D8D08
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public void AddCollection(SPUserInfo[] addUsersInfo)
		{
			this.AddCollection(addUsersInfo, null);
		}

		// Token: 0x0600EF13 RID: 61203 RVA: 0x005DAB14 File Offset: 0x005D8D14
		internal void AddCollection(SPUserInfo[] addUsersInfo, IEnumerable<SPUser> addUsers)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			string[,] array = this.FilterConvertSPUserInfoArray(addUsersInfo);
			object obj = array;
			bool flag = true;
			bool isAdministrationWebApplication = base.Web.Site.WebApplication.IsAdministrationWebApplication;
			bool flag2 = isAdministrationWebApplication && this.m_group != null && this.m_group.Name == SPConstants.FarmAdministratorsGroupId;
			bool flag3 = isAdministrationWebApplication && this.m_group != null && this.m_group.Name == SPCentralAdministrationAcl.DelegatedAdminsGroupName;
			if (flag2 && !SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDeniedWhenUpdatingFarmAdministratorsGroup", new object[0]));
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Items["ADSendEmail"] != null)
			{
				flag = httpContext.Items["ADSendEmail"].ToString() == "y";
			}
			if (SPUserCollectionType.UCT_AllUsersInRoles == this.m_userCollectionType || SPUserCollectionType.UCT_Collection == this.m_userCollectionType)
			{
				throw new InvalidOperationException();
			}
			if (this.m_userCollectionType == SPUserCollectionType.UCT_RoleUsers && this.m_role.Type == SPRoleType.Guest)
			{
				throw new SPException(SPResource.GetString("CannotAddUserToGuests", new object[0]));
			}
			if (flag2)
			{
				ULS.SendTraceTag(926246516U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", new object[] { "WSS_Administration group updated.  Granting group members additional access." });
				this.GrantAdditionalAccess(true, addUsersInfo, addUsers);
				this.SendEventsForNewDelegatedAdmins(addUsersInfo, addUsers, SPUserCollection.AdminGroupForEvent.FarmAdminAddedEvent);
			}
			else if (flag3)
			{
				ULS.SendTraceTag(1970102888U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", new object[] { "Delegated admin group updated.  Granting group members additional access." });
				this.GrantAdditionalAccess(false, addUsersInfo, addUsers);
				this.SendEventsForNewDelegatedAdmins(addUsersInfo, addUsers, SPUserCollection.AdminGroupForEvent.DelegatedAdminAddedEvent);
			}
			int[] array2 = null;
			if (addUsers != null)
			{
				List<int> list = new List<int>();
				foreach (SPUser spuser in addUsers)
				{
					list.Add(spuser.ID);
				}
				array2 = list.ToArray();
			}
			if (addUsersInfo != null && addUsersInfo.Length != 0)
			{
				foreach (SPUserInfo spuserInfo in addUsersInfo)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"WebUrl",
							base.Web.Url
						},
						{ "Email", spuserInfo.Email },
						{
							"UserCollectionType",
							Convert.ToString(this.m_userCollectionType)
						}
					};
					if (this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && this.WithinGroup != null)
					{
						dictionary.Add("Group", this.WithinGroup.Name);
					}
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Add", spuserInfo.LoginName, dictionary);
				}
			}
			if (addUsers != null)
			{
				foreach (SPUser spuser2 in addUsers)
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>
					{
						{
							"WebUrl",
							base.Web.Url
						},
						{ "Email", spuser2.Email },
						{
							"UserCollectionType",
							Convert.ToString(this.m_userCollectionType)
						}
					};
					if (this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && this.WithinGroup != null)
					{
						dictionary2.Add("Group", this.WithinGroup.Name);
					}
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Add", spuser2.LoginName, dictionary2);
				}
			}
			this.UpdateMembers(obj, array2, null, null, flag);
			this.HandleGroupMembersAddAudit(array, addUsers);
		}

		// Token: 0x0600EF14 RID: 61204 RVA: 0x005DAED8 File Offset: 0x005D90D8
		private void SendEventsForNewDelegatedAdmins(SPUserInfo[] addUsersInfo, IEnumerable<SPUser> addUsers, SPUserCollection.AdminGroupForEvent admingroup)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			if (addUsersInfo != null)
			{
				foreach (SPUserInfo spuserInfo in addUsersInfo)
				{
					dictionary[spuserInfo.LoginName] = 1;
				}
			}
			if (addUsers != null)
			{
				foreach (SPUser spuser in addUsers)
				{
					dictionary[spuser.LoginName] = 1;
				}
			}
			if (dictionary.Count == 0)
			{
				return;
			}
			string text;
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				SecurityIdentifier user = current.User;
				text = SPUserUtility.SidToAccountName(user);
			}
			string text2;
			if (null == SPServer.Local)
			{
				text2 = Environment.MachineName;
			}
			else
			{
				text2 = SPServer.Local.DisplayName;
			}
			foreach (string text3 in dictionary.Keys)
			{
				if (this.GetByLoginNoThrow(text3) == null)
				{
					switch (admingroup)
					{
					case SPUserCollection.AdminGroupForEvent.FarmAdminAddedEvent:
						ULSEvent.eventWSSAddedFarmAdmin.Send(text3, text, text2);
						break;
					case SPUserCollection.AdminGroupForEvent.DelegatedAdminAddedEvent:
						ULSEvent.eventWSSAddedDelegatedAdmin.Send(text3, text, text2);
						break;
					}
				}
			}
		}

		// Token: 0x0600EF15 RID: 61205 RVA: 0x005DB048 File Offset: 0x005D9248
		public void RemoveCollection(string[] removeUsersLoginNames)
		{
			if (removeUsersLoginNames != null)
			{
				for (int i = 0; i < removeUsersLoginNames.GetUpperBound(0) + 1; i++)
				{
					SPGlobal.FilterBlankSize(removeUsersLoginNames[i], 251, "loginName");
				}
			}
			this.RemoveCollection(removeUsersLoginNames, null, false);
		}

		// Token: 0x0600EF16 RID: 61206 RVA: 0x005DB087 File Offset: 0x005D9287
		internal void RemoveCollection(int[] removeUsersIds)
		{
			this.RemoveCollection(null, removeUsersIds, false);
		}

		// Token: 0x0600EF17 RID: 61207 RVA: 0x005DB094 File Offset: 0x005D9294
		private void RemoveAdditionalAccess(bool fFarmAdmin, SPGroup keepTheseUsers, string[] removeUsersLoginNames, int[] removeUsersIds)
		{
			List<string> list = new List<string>();
			SPConfigurationDatabase configurationDatabase = base.Web.Site.WebApplication.ConfigurationDatabase;
			if (!configurationDatabase.Farm.CurrentUserIsAdministrator() && (fFarmAdmin || !this.m_group.ContainsCurrentUser))
			{
				throw new SecurityException();
			}
			string username = configurationDatabase.Farm.TimerService.ProcessIdentity.Username;
			if (removeUsersLoginNames != null)
			{
				foreach (string text in removeUsersLoginNames)
				{
					if ((!fFarmAdmin || !string.Equals(text, username, StringComparison.CurrentCultureIgnoreCase)) && (keepTheseUsers == null || keepTheseUsers.Users.GetByLoginNoThrow(text) == null))
					{
						list.Add(text);
						if (base.Web.Request.IsCurrentUserMachineAdmin())
						{
							SPServer.RemoveMemberFromLocalAdministrationWorkerProcessGroup(text);
						}
					}
				}
			}
			if (removeUsersIds != null)
			{
				foreach (int num in removeUsersIds)
				{
					SPUser byIDNoThrow = this.GetByIDNoThrow(num);
					if (byIDNoThrow != null && (!fFarmAdmin || !string.Equals(byIDNoThrow.LoginName, username, StringComparison.CurrentCultureIgnoreCase)) && (keepTheseUsers == null || keepTheseUsers.Users.GetByLoginNoThrow(byIDNoThrow.LoginName) == null))
					{
						list.Add(byIDNoThrow.LoginName);
						if (base.Web.Request.IsCurrentUserMachineAdmin())
						{
							SPServer.RemoveMemberFromLocalAdministrationWorkerProcessGroup(byIDNoThrow.LoginName);
						}
					}
				}
			}
			if (fFarmAdmin)
			{
				SPFarm.ClearAdministratorsCache();
			}
			if (list.Count > 0 && configurationDatabase.Farm.TimerService.Instances.Count > 1)
			{
				SPUpdateWorkerProcessGroup spupdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(configurationDatabase.Farm.TimerService, null, list.ToArray());
				spupdateWorkerProcessGroup.Update();
			}
		}

		// Token: 0x0600EF18 RID: 61208 RVA: 0x005DB224 File Offset: 0x005D9424
		private void RemoveCollection(string[] removeUsersLoginNames, int[] removeUsersIds, bool bShareByLinkRemoveRequest = false)
		{
			if (this.m_readonly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			if (this.m_userCollectionType == SPUserCollectionType.UCT_Collection)
			{
				throw new InvalidOperationException();
			}
			if (this.m_userCollectionType == SPUserCollectionType.UCT_SiteUsers && (this.m_web.CurrentUser == null || !this.m_web.CurrentUser.IsSiteAdmin) && !bShareByLinkRemoveRequest)
			{
				throw new UnauthorizedAccessException();
			}
			bool isAdministrationWebApplication = base.Web.Site.WebApplication.IsAdministrationWebApplication;
			bool flag = isAdministrationWebApplication && this.m_group != null && this.m_group.Name == SPConstants.FarmAdministratorsGroupId;
			bool flag2 = isAdministrationWebApplication && this.m_group != null && this.m_group.Name == SPCentralAdministrationAcl.DelegatedAdminsGroupName;
			if (flag && !SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				throw new SecurityException(SPResource.GetString("AccessDeniedWhenUpdatingFarmAdministratorsGroup", new object[0]));
			}
			if (flag)
			{
				int num = 0;
				if (removeUsersLoginNames != null)
				{
					num += removeUsersLoginNames.Length;
				}
				if (removeUsersIds != null)
				{
					num += removeUsersIds.Length;
				}
				if (num >= this.Count)
				{
					throw new ArgumentException(SPResource.GetString("CannotRemoveLastFarmAdmin", new object[0]));
				}
				ULS.SendTraceTag(926246517U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", new object[] { "WSS_Administration group updated.  Removing deleted group members additional access." });
				this.RemoveAdditionalAccess(true, SPCentralAdministrationAcl.DelegatedAdmins, removeUsersLoginNames, removeUsersIds);
			}
			else if (flag2)
			{
				ULS.SendTraceTag(1970102889U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", new object[] { "Delegated admin group updated.  Removing deleted group members additional access." });
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				SPSiteCollection sites = local.Sites;
				SPWeb rootWeb = sites[""].RootWeb;
				SPGroupCollection siteGroups = rootWeb.SiteGroups;
				SPGroup spgroup = siteGroups[SPConstants.FarmAdministratorsGroupId];
				this.RemoveAdditionalAccess(false, spgroup, removeUsersLoginNames, removeUsersIds);
			}
			if (removeUsersLoginNames != null)
			{
				foreach (string text in removeUsersLoginNames)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"WebUrl",
							base.Web.Url
						},
						{
							"UserCollectionType",
							Convert.ToString(this.m_userCollectionType)
						}
					};
					if (this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && this.WithinGroup != null)
					{
						dictionary.Add("Group", this.WithinGroup.Name);
					}
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Remove", text, dictionary);
				}
			}
			if (removeUsersIds != null)
			{
				foreach (int num2 in removeUsersIds)
				{
					SPUser byIDNoThrow = this.GetByIDNoThrow(num2);
					if (byIDNoThrow != null)
					{
						Dictionary<string, string> dictionary2 = new Dictionary<string, string>
						{
							{
								"WebUrl",
								base.Web.Url
							},
							{
								"UserCollectionType",
								Convert.ToString(this.m_userCollectionType)
							}
						};
						if (this.m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && this.WithinGroup != null)
						{
							dictionary2.Add("Group", this.WithinGroup.Name);
						}
						SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Remove", byIDNoThrow.Name, dictionary2);
					}
				}
			}
			this.HandleGroupMembersRemoveAudit(removeUsersLoginNames, removeUsersIds);
			this.UpdateMembers(null, null, removeUsersLoginNames, removeUsersIds, false);
		}

		// Token: 0x0600EF19 RID: 61209 RVA: 0x005DB54C File Offset: 0x005D974C
		private void InitUsersIfNeeded()
		{
			if (!this.m_bUsersDataInitialized && this.m_userCollectionType != SPUserCollectionType.UCT_SiteUsers && this.m_userCollectionType != SPUserCollectionType.UCT_WebUsers)
			{
				this.InitUsers();
			}
		}

		// Token: 0x0600EF1A RID: 61210 RVA: 0x005DB56D File Offset: 0x005D976D
		private void InitUsers()
		{
			this.InitUsersCore(false, null, SPUserCollectionFlags.UCF_Nil);
		}

		// Token: 0x0600EF1B RID: 61211 RVA: 0x005DB578 File Offset: 0x005D9778
		private void InitUsersCore(bool fCustomUsers, string[] strIdentifiers, SPUserCollectionFlags ucf)
		{
			uint num = 0U;
			uint num2 = 0U;
			object obj = null;
			string url = this.m_web.Url;
			SPRequest request = this.m_web.Request;
			switch (this.m_userCollectionType)
			{
			case SPUserCollectionType.UCT_SiteUsers:
				request.GetUsersDataAsSafeArray(url, 0U, (uint)ucf, "", 0U, out num, out num2, out obj);
				break;
			case SPUserCollectionType.UCT_WebUsers:
				request.GetUsersDataAsSafeArray(url, 1U, (uint)ucf, "", 0U, out num, out num2, out obj);
				break;
			case SPUserCollectionType.UCT_AllUsersInRoles:
				request.GetUsersDataAsSafeArray(url, 2U, (uint)ucf, this.m_SecurableObject.RoleAssignments.Id.ToString(), 0U, out num, out num2, out obj);
				break;
			case SPUserCollectionType.UCT_Collection:
			{
				if (!fCustomUsers)
				{
					throw new ArgumentException();
				}
				object obj2 = strIdentifiers;
				request.QueryUserInfo(url, ref obj2, (uint)ucf, out num, out num2, out obj);
				break;
			}
			case SPUserCollectionType.UCT_GroupUsers:
				request.GetUsersDataAsSafeArray(url, 3U, (uint)ucf, this.m_group.CurrentGroupOwnerId.ToString(CultureInfo.InvariantCulture), (uint)this.m_group.ID, out num, out num2, out obj);
				break;
			case SPUserCollectionType.UCT_RoleUsers:
				request.GetUsersDataAsSafeArray(url, 4U, (uint)ucf, this.m_SecurableObject.RoleAssignments.Id.ToString(), (uint)this.m_role.Id, out num, out num2, out obj);
				break;
			case SPUserCollectionType.UCT_SiteAdmins:
				request.GetUsersDataAsSafeArray(url, 9U, (uint)ucf, "", 0U, out num, out num2, out obj);
				break;
			case SPUserCollectionType.UCT_AllUsersInScopeExpanded:
				request.GetUsersDataAsSafeArray(url, 10U, (uint)ucf, this.m_SecurableObject.RoleAssignments.Id.ToString(), 0U, out num, out num2, out obj);
				break;
			default:
				throw new ArgumentException();
			}
			this.m_arrUsersData = (object[,])obj;
			this.m_dwCount = num2;
			this.m_bUsersDataInitialized = true;
		}

		// Token: 0x0600EF1C RID: 61212 RVA: 0x005DB748 File Offset: 0x005D9948
		internal override void ClearAllVars()
		{
			base.ClearAllVars();
			this.m_dwCount = 0U;
			this.m_arrUsersData = null;
			this.m_bUsersDataInitialized = false;
			this.m_LoginToToIdMap = null;
		}

		// Token: 0x0600EF1D RID: 61213 RVA: 0x005DB76C File Offset: 0x005D996C
		private bool FindUserNoThrow(SPUserCollection.UserFields field, string strSearchText, out uint pos)
		{
			pos = this.m_dwCount;
			CultureInfo cultureInfo = ((this.m_web != null) ? this.m_web.Locale : CultureInfo.InvariantCulture);
			for (uint num = 0U; num < this.m_dwCount; num += 1U)
			{
				if (string.Compare((string)this.m_arrUsersData[(int)((UIntPtr)field), (int)((UIntPtr)num)], strSearchText, true, cultureInfo) == 0)
				{
					pos = num;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600EF1E RID: 61214 RVA: 0x005DB7D4 File Offset: 0x005D99D4
		private bool FindUserNoThrow(SPUserCollection.UserFields field, int iSearchValue, out uint pos)
		{
			pos = this.m_dwCount;
			for (uint num = 0U; num < this.m_dwCount; num += 1U)
			{
				if ((int)this.m_arrUsersData[(int)((UIntPtr)field), (int)((UIntPtr)num)] == iSearchValue)
				{
					pos = num;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600EF1F RID: 61215 RVA: 0x005DB818 File Offset: 0x005D9A18
		private uint FindUserSID(string strSearchText)
		{
			uint num = 0U;
			foreach (object obj in this)
			{
				SPUser spuser = (SPUser)obj;
				if (string.Compare(spuser.Sid, strSearchText, true, CultureInfo.InvariantCulture) == 0)
				{
					return num;
				}
				num += 1U;
			}
			throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
		}

		// Token: 0x0600EF20 RID: 61216 RVA: 0x005DB8A0 File Offset: 0x005D9AA0
		private string[,] FilterConvertSPUserInfoArray(SPUserInfo[] userInfoArray)
		{
			if (userInfoArray == null)
			{
				return null;
			}
			bool isADAccountCreationMode = this.m_web.IsADAccountCreationMode;
			int num = 8;
			string[,] array = new string[userInfoArray.Length, num];
			for (int i = 0; i < userInfoArray.Length; i++)
			{
				SPGlobal.FilterSize(userInfoArray[i].Name, 255, "name");
				if (isADAccountCreationMode)
				{
					SPGlobal.FilterSize(userInfoArray[i].LoginName, 251, "loginName");
				}
				else
				{
					SPUtility.FilterValidLoginName(userInfoArray[i].LoginName, this.m_web.Site);
				}
				bool flag = SPUtility.IsAccountARole(userInfoArray[i].LoginName, this.m_web.Site);
				bool flag2 = SPClaimProviderOperations.IsDynamicClaim(new Uri(this.m_web.Url), userInfoArray[i].LoginName);
				bool flag3 = flag && SPGuestSharingHelper.IsAnonymousGuestSharingClaim(userInfoArray[i].LoginName);
				SPGlobal.FilterSize(userInfoArray[i].Email, 255, "email");
				SPGlobal.FilterSize(userInfoArray[i].Notes, 1023, "notes");
				array[i, 0] = userInfoArray[i].LoginName;
				array[i, 1] = userInfoArray[i].Email;
				array[i, 2] = userInfoArray[i].Name;
				array[i, 3] = userInfoArray[i].Notes;
				array[i, 4] = (flag ? "1" : "0");
				array[i, 5] = (flag2 ? "1" : "0");
				array[i, 6] = (flag3 ? "1" : "0");
				array[i, 7] = userInfoArray[i].OtherMails;
			}
			return array;
		}

		// Token: 0x0600EF21 RID: 61217 RVA: 0x005DBA98 File Offset: 0x005D9C98
		private void HandleGroupMembersAddAudit(string[,] addUsersInfo, IEnumerable<SPUser> addUsers)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			try
			{
				SharePointAuditOperation? sharePointAuditOperation;
				SPWeb spweb;
				bool flag;
				if (this.m_group != null)
				{
					spauditContext.EventData.Add("Group", this.m_group.Name);
					sharePointAuditOperation = new SharePointAuditOperation?(SharePointAuditOperation.AddedToGroup);
					spweb = this.m_group.ParentWeb;
					flag = true;
				}
				else
				{
					if (this.m_web == null)
					{
						ULS.SendTraceTag(17326242U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.High, "HandleGroupMembersAddAudit: Cannot log as both web and group objects are null.");
						return;
					}
					sharePointAuditOperation = null;
					spweb = this.m_web;
					flag = false;
				}
				if (sharePointAuditOperation == null || SPAuditLog.ShouldSuppressAuditOperation(sharePointAuditOperation.Value))
				{
					ULS.SendTraceTag(19792269U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Medium, "HandleGroupMembersAddAudit: Cannot log since no operation type to add user or the operation type is suppressed. Operation type: '{0}'.", new object[] { sharePointAuditOperation.ToString() });
				}
				else
				{
					IList<AffectedPrincipal> list = new List<AffectedPrincipal>();
					if (addUsersInfo != null && addUsersInfo.Length != 0)
					{
						int length = addUsersInfo.GetLength(0);
						for (int i = 0; i < length; i++)
						{
							string text = addUsersInfo[i, 0];
							if (!string.IsNullOrEmpty(text))
							{
								SPUser byLoginNoThrow = this.GetByLoginNoThrow(text);
								if (byLoginNoThrow != null)
								{
									list.Add(new AffectedPrincipal(byLoginNoThrow));
								}
								else
								{
									list.Add(new AffectedPrincipal(text));
								}
							}
						}
					}
					if (flag && addUsers != null && addUsers.Any<SPUser>())
					{
						foreach (SPUser spuser in addUsers)
						{
							if (spuser != null)
							{
								list.Add(new AffectedPrincipal(spuser));
							}
						}
					}
					if (list.Any<AffectedPrincipal>())
					{
						SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation.Value, spweb, list, spauditContext, true, default(Guid));
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326243U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "HandleGroupMembersAddAudit: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600EF22 RID: 61218 RVA: 0x005DBCB0 File Offset: 0x005D9EB0
		private void HandleGroupMembersRemoveAudit(string[] removeUsersLoginNames, int[] removeUsersIds)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			try
			{
				SharePointAuditOperation? sharePointAuditOperation;
				SPWeb spweb;
				if (this.m_group != null)
				{
					spauditContext.EventData.Add("Group", this.m_group.Name);
					sharePointAuditOperation = new SharePointAuditOperation?(SharePointAuditOperation.RemovedFromGroup);
					spweb = this.m_group.ParentWeb;
				}
				else
				{
					if (this.m_web == null)
					{
						ULS.SendTraceTag(19792270U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.High, "HandleGroupMembersRemoveAudit: Cannot log as both web and group objects are null.");
						return;
					}
					sharePointAuditOperation = new SharePointAuditOperation?(SharePointAuditOperation.RemovedFromSiteCollection);
					spweb = this.m_web;
				}
				if (sharePointAuditOperation == null || SPAuditLog.ShouldSuppressAuditOperation(sharePointAuditOperation.Value))
				{
					ULS.SendTraceTag(19792271U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Medium, "HandleGroupMembersAddAudit: Cannot log since the operation type to remove users is suppressed. Operation type: '{0}'.", new object[] { sharePointAuditOperation.ToString() });
				}
				else
				{
					IList<AffectedPrincipal> list = new List<AffectedPrincipal>();
					if (removeUsersLoginNames != null && removeUsersLoginNames.Any<string>())
					{
						foreach (string text in removeUsersLoginNames)
						{
							if (!string.IsNullOrEmpty(text))
							{
								SPUser byLoginNoThrow = this.GetByLoginNoThrow(text);
								list.Add((byLoginNoThrow != null) ? new AffectedPrincipal(byLoginNoThrow) : new AffectedPrincipal(text));
							}
						}
					}
					if (removeUsersIds != null && removeUsersIds.Any<int>())
					{
						foreach (int num in removeUsersIds)
						{
							SPUser byIDNoThrow = this.GetByIDNoThrow(num);
							list.Add((byIDNoThrow != null) ? new AffectedPrincipal(byIDNoThrow) : new AffectedPrincipal(num));
						}
					}
					if (list.Any<AffectedPrincipal>())
					{
						SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation.Value, spweb, list, spauditContext, true, default(Guid));
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19792272U, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "HandleGroupMembersRemoveAudit: Exception encountered: '{0}'.", new object[] { ex.ToString() });
			}
		}

		// Token: 0x040095AF RID: 38319
		private SPGroup m_group;

		// Token: 0x040095B0 RID: 38320
		private uint m_dwCount;

		// Token: 0x040095B1 RID: 38321
		private object[,] m_arrUsersData;

		// Token: 0x040095B2 RID: 38322
		private bool m_bUsersDataInitialized;

		// Token: 0x040095B3 RID: 38323
		private bool m_readonly;

		// Token: 0x040095B4 RID: 38324
		private SPUserCollectionType m_userCollectionType;

		// Token: 0x040095B5 RID: 38325
		private SPUserCollectionFlags m_ucf;

		// Token: 0x040095B6 RID: 38326
		private Dictionary<string, int> m_LoginToToIdMap;

		// Token: 0x020016EC RID: 5868
		internal enum UserFields
		{
			// Token: 0x040095B8 RID: 38328
			ID,
			// Token: 0x040095B9 RID: 38329
			Sid,
			// Token: 0x040095BA RID: 38330
			Name,
			// Token: 0x040095BB RID: 38331
			LoginName,
			// Token: 0x040095BC RID: 38332
			Email,
			// Token: 0x040095BD RID: 38333
			Notes,
			// Token: 0x040095BE RID: 38334
			IsSiteAdmin,
			// Token: 0x040095BF RID: 38335
			IsDomainGroup,
			// Token: 0x040095C0 RID: 38336
			Flags,
			// Token: 0x040095C1 RID: 38337
			ExternalTokenLastUpdated,
			// Token: 0x040095C2 RID: 38338
			ExtToken,
			// Token: 0x040095C3 RID: 38339
			STSToken,
			// Token: 0x040095C4 RID: 38340
			DynamicClaims,
			// Token: 0x040095C5 RID: 38341
			DynamicClaimsLastUpdated,
			// Token: 0x040095C6 RID: 38342
			ClaimMapVersionAtLastUpdate,
			// Token: 0x040095C7 RID: 38343
			Max
		}

		// Token: 0x020016ED RID: 5869
		private enum AdminGroupForEvent
		{
			// Token: 0x040095C9 RID: 38345
			FarmAdminAddedEvent,
			// Token: 0x040095CA RID: 38346
			DelegatedAdminAddedEvent
		}
	}
}
