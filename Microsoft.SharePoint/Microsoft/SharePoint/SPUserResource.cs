using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015FD RID: 5629
	[SubsetCallableType]
	[ClientCallableType(Name = "UserResource", ServerTypeId = "{2B2AFFEB-3CCD-4996-9864-211C960E647C}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserResource
	{
		// Token: 0x0600E530 RID: 58672 RVA: 0x005A05E4 File Offset: 0x0059E7E4
		public SPUserResource(string name, string value, SPResourceType type)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (!char.IsLetterOrDigit(name[0]))
			{
				throw new ArgumentException("name");
			}
			this.m_Name = name;
			this.m_Type = type;
			this.Value = value;
			this.m_bResxBased = false;
		}

		// Token: 0x0600E531 RID: 58673 RVA: 0x005A064A File Offset: 0x0059E84A
		public SPUserResource(string name, SPResourceType type)
			: this(name, string.Empty, type)
		{
		}

		// Token: 0x0600E532 RID: 58674 RVA: 0x005A065C File Offset: 0x0059E85C
		internal SPUserResource(string name, string value, SPResourceType type, object parent, string resxResource, CultureInfo valueCulture, bool isDataFetched = false)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (parent == null)
			{
				this.m_Web = null;
				this.m_List = null;
				this.m_Scope = SPResourceScope.Web;
				this.m_bReadOnly = true;
			}
			else
			{
				if (!(parent is SPList) && !(parent is SPWeb))
				{
					throw new ArgumentException("Parent has to be instance of either SPWeb or SPList");
				}
				this.Parent = parent;
			}
			this.m_Name = name;
			this.m_Type = type;
			if (!string.IsNullOrEmpty(resxResource) && resxResource[0] == '$')
			{
				this.ResxResourceId = resxResource;
			}
			if (valueCulture != null)
			{
				SPUserResourceValue spuserResourceValue = new SPUserResourceValue(value, false, false);
				this.m_CIValueMap[valueCulture.LCID] = spuserResourceValue;
			}
			this.m_bIsDataFetched = isDataFetched;
		}

		// Token: 0x0600E533 RID: 58675 RVA: 0x005A072C File Offset: 0x0059E92C
		internal SPUserResource(string name, string value, SPResourceType type, object parent)
			: this(name, value, type, parent, null, null, false)
		{
			if (this.m_Web != null)
			{
				SPUserResourceValue spuserResourceValue = new SPUserResourceValue(value, false, false);
				this.m_CIValueMap[this.m_Web.UICulture.LCID] = spuserResourceValue;
			}
		}

		// Token: 0x17004602 RID: 17922
		// (get) Token: 0x0600E534 RID: 58676 RVA: 0x005A0778 File Offset: 0x0059E978
		// (set) Token: 0x0600E535 RID: 58677 RVA: 0x005A07B0 File Offset: 0x0059E9B0
		public object Parent
		{
			get
			{
				switch (this.m_Scope)
				{
				case SPResourceScope.Web:
					return this.m_Web;
				case SPResourceScope.List:
					return this.m_List;
				default:
					throw new NotImplementedException();
				}
			}
			internal set
			{
				SPWeb spweb = value as SPWeb;
				if (spweb != null)
				{
					this.m_Web = spweb;
					this.m_List = null;
					this.m_Scope = SPResourceScope.Web;
					return;
				}
				SPList splist = value as SPList;
				if (splist != null)
				{
					this.m_List = splist;
					this.m_Web = this.m_List.ParentWeb;
					this.m_Scope = SPResourceScope.List;
				}
			}
		}

		// Token: 0x17004603 RID: 17923
		// (get) Token: 0x0600E536 RID: 58678 RVA: 0x005A0806 File Offset: 0x0059EA06
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17004604 RID: 17924
		// (get) Token: 0x0600E537 RID: 58679 RVA: 0x005A080E File Offset: 0x0059EA0E
		// (set) Token: 0x0600E538 RID: 58680 RVA: 0x005A0820 File Offset: 0x0059EA20
		public string Value
		{
			get
			{
				return this.GetValueForUICulture(Thread.CurrentThread.CurrentUICulture);
			}
			set
			{
				this.SetValueForUICulture(Thread.CurrentThread.CurrentUICulture, value);
			}
		}

		// Token: 0x17004605 RID: 17925
		// (get) Token: 0x0600E539 RID: 58681 RVA: 0x005A0833 File Offset: 0x0059EA33
		public SPResourceType Type
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x17004606 RID: 17926
		// (get) Token: 0x0600E53A RID: 58682 RVA: 0x005A083B File Offset: 0x0059EA3B
		public SPResourceScope Scope
		{
			get
			{
				return this.m_Scope;
			}
		}

		// Token: 0x17004607 RID: 17927
		// (get) Token: 0x0600E53B RID: 58683 RVA: 0x005A0843 File Offset: 0x0059EA43
		internal bool ResxBased
		{
			get
			{
				return this.m_bResxBased;
			}
		}

		// Token: 0x17004608 RID: 17928
		// (get) Token: 0x0600E53C RID: 58684 RVA: 0x005A084B File Offset: 0x0059EA4B
		// (set) Token: 0x0600E53D RID: 58685 RVA: 0x005A0853 File Offset: 0x0059EA53
		internal string ResxResourceId
		{
			get
			{
				return this.m_ResxResourceId;
			}
			set
			{
				if (!this.ResxBased)
				{
					this.m_ResxResourceId = value;
					this.m_bResxBased = true;
				}
			}
		}

		// Token: 0x17004609 RID: 17929
		// (get) Token: 0x0600E53E RID: 58686 RVA: 0x005A086C File Offset: 0x0059EA6C
		// (set) Token: 0x0600E53F RID: 58687 RVA: 0x005A08DB File Offset: 0x0059EADB
		internal SPResourceCategory Class
		{
			get
			{
				if (this.Name.StartsWith("_NavNode"))
				{
					return SPResourceCategory.NavigationNodeTitle;
				}
				string name;
				if ((name = this.Name) != null)
				{
					if (name == "_ListTitle")
					{
						return SPResourceCategory.ListTitle;
					}
					if (name == "_ListDescription")
					{
						return SPResourceCategory.ListDescription;
					}
					if (name == "_WebTitle")
					{
						return SPResourceCategory.WebTitle;
					}
					if (name == "_WebDescription")
					{
						return SPResourceCategory.WebDescription;
					}
				}
				return this.m_Class;
			}
			set
			{
				this.m_Class = value;
			}
		}

		// Token: 0x1700460A RID: 17930
		// (get) Token: 0x0600E540 RID: 58688 RVA: 0x005A08E4 File Offset: 0x0059EAE4
		internal Dictionary<int, SPUserResourceValue> ValueDict
		{
			get
			{
				this.EnsureResourceData();
				return this.m_CIValueMap;
			}
		}

		// Token: 0x0600E541 RID: 58689 RVA: 0x005A08F4 File Offset: 0x0059EAF4
		public string GetValueForUICulture(CultureInfo cultureInfo)
		{
			if (cultureInfo == null)
			{
				throw new ArgumentNullException("cultureInfo");
			}
			if (!this.m_CIValueMap.ContainsKey(cultureInfo.LCID))
			{
				this.EnsureResourceData();
			}
			if (this.m_CIValueMap.ContainsKey(cultureInfo.LCID))
			{
				return this.m_CIValueMap[cultureInfo.LCID].Value;
			}
			if (this.m_Web != null && (long)cultureInfo.LCID != (long)((ulong)this.m_Web.Language))
			{
				return this.m_CIValueMap[this.m_Web.UICulture.LCID].Value;
			}
			return string.Empty;
		}

		// Token: 0x0600E542 RID: 58690 RVA: 0x005A0998 File Offset: 0x0059EB98
		[ClientCallableExceptionConstraint(FixedId = "GetValueForUICultureCultureNameParameterInvalid", Condition = "cultureName doesn't correspond to a valid culture", ErrorType = typeof(CultureNotFoundException), ErrorCode = -2147024809)]
		[ClientCallableMethod(Name = "GetValueForUICulture", CacheReturnValue = true, OperationType = OperationType.Read)]
		internal string GetValueForUICulture_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string cultureName)
		{
			CultureInfo cultureInfo = new CultureInfo(cultureName);
			return this.GetValueForUICulture(cultureInfo);
		}

		// Token: 0x0600E543 RID: 58691 RVA: 0x005A09B4 File Offset: 0x0059EBB4
		public void SetValueForUICulture(CultureInfo cultureInfo, string value)
		{
			if (cultureInfo == null)
			{
				throw new ArgumentNullException("cultureInfo");
			}
			if (this.m_bResxBased)
			{
				this.EnsureResourceData();
				SPUserResourceValue spuserResourceValue;
				spuserResourceValue.Value = value;
				spuserResourceValue.Changed = true;
				spuserResourceValue.Dirty = false;
				this.m_CIValueMap[cultureInfo.LCID] = spuserResourceValue;
				this.m_bResxBased = false;
			}
			else
			{
				SPUserResourceValue spuserResourceValue2;
				spuserResourceValue2.Value = value;
				spuserResourceValue2.Changed = true;
				spuserResourceValue2.Dirty = false;
				this.m_CIValueMap[cultureInfo.LCID] = spuserResourceValue2;
			}
			this.m_bIsDirty = true;
		}

		// Token: 0x0600E544 RID: 58692 RVA: 0x005A0A44 File Offset: 0x0059EC44
		[ClientCallableExceptionConstraint(FixedId = "SetValueForUICultureCultureNameParameterInvalid", Condition = "cultureName doesn't correspond to a valid culture", ErrorType = typeof(CultureNotFoundException), ErrorCode = -2147024809)]
		[ClientCallableMethod(Name = "SetValueForUICulture", CacheReturnValue = true, OperationType = OperationType.Default)]
		internal void SetValueForUICulture_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string cultureName, string value)
		{
			CultureInfo cultureInfo = new CultureInfo(cultureName);
			this.SetValueForUICulture(cultureInfo, value);
		}

		// Token: 0x0600E545 RID: 58693 RVA: 0x005A0A60 File Offset: 0x0059EC60
		internal void Add()
		{
			if (this.ResxBased)
			{
				throw new ArgumentException();
			}
			this.AddInternal();
		}

		// Token: 0x0600E546 RID: 58694 RVA: 0x005A0A78 File Offset: 0x0059EC78
		private void EnsureResourceData()
		{
			if (!this.m_bIsDataFetched)
			{
				if (this.ResxBased)
				{
					if (!this.m_CIValueMap.ContainsKey(this.m_Web.UICulture.LCID))
					{
						SPUserResourceValue spuserResourceValue;
						spuserResourceValue.Value = SPUtility.GetLocalizedString(this.ResxResourceId, "core", this.m_Web.Language);
						spuserResourceValue.Changed = false;
						spuserResourceValue.Dirty = false;
						this.m_CIValueMap.Add(this.m_Web.UICulture.LCID, spuserResourceValue);
					}
					using (IEnumerator enumerator = SPLanguageSettings.GetGlobalInstalledLanguages(this.m_Web.Site.CompatibilityLevel).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPLanguage splanguage = (SPLanguage)obj;
							int lcid = splanguage.LCID;
							if (!this.m_CIValueMap.ContainsKey(lcid))
							{
								SPUserResourceValue spuserResourceValue2;
								spuserResourceValue2.Value = SPUtility.GetLocalizedString(this.ResxResourceId, "core", (uint)lcid);
								spuserResourceValue2.Changed = false;
								spuserResourceValue2.Dirty = false;
								this.m_CIValueMap.Add(lcid, spuserResourceValue2);
							}
						}
						goto IL_011C;
					}
				}
				this.FetchValuesFromDatabase();
				IL_011C:
				this.m_bIsDataFetched = true;
			}
		}

		// Token: 0x0600E547 RID: 58695 RVA: 0x005A0BB8 File Offset: 0x0059EDB8
		private void FetchValuesFromDatabase()
		{
			SqlSession sqlSession = this.m_Web.Site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumResourceValuesForAllLangs(new Guid?(this.m_Web.Site.ID), new Guid?(this.m_Web.ID), new Guid?((this.m_List == null) ? Guid.Empty : this.m_List.ID), this.m_Name))
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						int @int = sqlDataReader.GetInt32(1);
						if (!this.m_CIValueMap.ContainsKey(@int))
						{
							SPUserResourceValue spuserResourceValue;
							spuserResourceValue.Value = sqlDataReader[2].ToString();
							spuserResourceValue.Dirty = sqlDataReader.GetBoolean(0);
							spuserResourceValue.Changed = false;
							this.m_CIValueMap.Add(@int, spuserResourceValue);
						}
					}
				}
			}
		}

		// Token: 0x0600E548 RID: 58696 RVA: 0x005A0CC0 File Offset: 0x0059EEC0
		private void AddInternal()
		{
			SqlSession sqlSession = this.m_Web.Site.SqlSession;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.Parameters.AddWithValue("@SiteId", this.m_Web.Site.ID);
				spsqlCommand.Parameters.AddWithValue("@WebId", this.m_Web.ID);
				spsqlCommand.Parameters.AddWithValue("@ListId", (this.m_List == null) ? Guid.Empty : this.m_List.ID);
				spsqlCommand.Parameters.AddWithValue("@ResourceName", this.Name);
				spsqlCommand.Parameters.AddWithValue("@ResourceCategory", (int)this.Class);
				spsqlCommand.Parameters.AddWithValue("@BitType", (int)this.Type);
				foreach (KeyValuePair<int, SPUserResourceValue> keyValuePair in this.m_CIValueMap)
				{
					spsqlCommand.AppendQuery("EXEC proc_AddUserResource @SiteId, @WebId, @ListId, @ResourceName, @ResourceCategory, @BitType, ");
					spsqlCommand.AppendInt(keyValuePair.Key, true);
					if (this.Type == SPResourceType.SingleLine)
					{
						spsqlCommand.AppendLiteral(keyValuePair.Value.Value, true);
						spsqlCommand.AppendNULL();
					}
					else
					{
						spsqlCommand.AppendNULL(true);
						spsqlCommand.AppendLiteral(keyValuePair.Value.Value);
					}
					spsqlCommand.AppendQuery(";");
				}
				try
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(846095207U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Failed to add resource. Exception: " + ex.ToString() });
					throw;
				}
			}
		}

		// Token: 0x0600E549 RID: 58697 RVA: 0x005A0ED8 File Offset: 0x0059F0D8
		public void Update()
		{
			SPSecurity.SPOperationCode spoperationCode;
			SPSecurableObject spsecurableObject;
			switch (this.m_Scope)
			{
			case SPResourceScope.Web:
				spoperationCode = SPSecurity.SPOperationCode.UpdateWebUserResources;
				spsecurableObject = this.m_Web;
				break;
			case SPResourceScope.List:
				spoperationCode = SPSecurity.SPOperationCode.UpdateListUserResources;
				spsecurableObject = this.m_List;
				break;
			default:
				throw new NotImplementedException();
			}
			using (new SPSecurityOnOperationScope(spoperationCode, spsecurableObject))
			{
				this.UpdateInternal();
			}
		}

		// Token: 0x0600E54A RID: 58698 RVA: 0x005A0F48 File Offset: 0x0059F148
		internal void UpdateInternal()
		{
			if (!this.ResxBased && this.m_bIsDirty)
			{
				this.FetchValuesFromDatabase();
				bool flag = this.m_CIValueMap.ContainsKey(this.m_Web.UICulture.LCID) && this.m_CIValueMap[this.m_Web.UICulture.LCID].Changed;
				SqlSession sqlSession = this.m_Web.Site.SqlSession;
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.Parameters.AddWithValue("@SiteId", this.m_Web.Site.ID);
					spsqlCommand.Parameters.AddWithValue("@WebId", this.m_Web.ID);
					spsqlCommand.Parameters.AddWithValue("@ListId", (this.m_List == null) ? Guid.Empty : this.m_List.ID);
					spsqlCommand.Parameters.AddWithValue("@ResourceName", this.Name);
					spsqlCommand.Parameters.AddWithValue("@ResourceCategory", (int)this.Class);
					spsqlCommand.Parameters.AddWithValue("@BitType", (int)this.Type);
					int[] array = new int[this.m_CIValueMap.Count];
					this.m_CIValueMap.Keys.CopyTo(array, 0);
					foreach (int num in array)
					{
						SPUserResourceValue spuserResourceValue = this.m_CIValueMap[num];
						if (num != this.m_Web.UICulture.LCID)
						{
							if (flag && !spuserResourceValue.Changed)
							{
								if (this.m_Web.OverwriteTranslationsOnChange)
								{
									spuserResourceValue.Value = this.m_CIValueMap[this.m_Web.UICulture.LCID].Value;
								}
								spuserResourceValue.Dirty = true;
							}
							if (spuserResourceValue.Changed)
							{
								spuserResourceValue.Dirty = false;
							}
							this.m_CIValueMap[num] = spuserResourceValue;
						}
						spsqlCommand.AppendQuery("EXEC proc_UpdateUserResource @SiteId, @WebId, @ListId, @ResourceName, @ResourceCategory, @BitType, ");
						spsqlCommand.AppendInt(spuserResourceValue.Dirty ? 1 : 0, true);
						spsqlCommand.AppendInt(num, true);
						if (this.Type == SPResourceType.SingleLine)
						{
							spsqlCommand.AppendLiteral(spuserResourceValue.Value, true);
							spsqlCommand.AppendNULL();
						}
						else
						{
							spsqlCommand.AppendNULL(true);
							spsqlCommand.AppendLiteral(spuserResourceValue.Value);
						}
						spsqlCommand.AppendQuery(";");
					}
					try
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(846095208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { "Failed to update resource. Exception: " + ex.ToString() });
						throw;
					}
					this.m_bIsDirty = false;
				}
			}
		}

		// Token: 0x0600E54B RID: 58699 RVA: 0x005A1254 File Offset: 0x0059F454
		internal void CopyValues(SPUserResource resource)
		{
			if (object.Equals(this, resource))
			{
				return;
			}
			foreach (KeyValuePair<int, SPUserResourceValue> keyValuePair in resource.ValueDict)
			{
				int key = keyValuePair.Key;
				SPUserResourceValue spuserResourceValue = new SPUserResourceValue(keyValuePair.Value.Value, keyValuePair.Value.Changed, keyValuePair.Value.Dirty);
				if (!this.m_CIValueMap.ContainsKey(key))
				{
					this.m_CIValueMap.Add(key, spuserResourceValue);
				}
				else
				{
					this.m_CIValueMap[key] = spuserResourceValue;
				}
			}
			this.m_bIsDirty = true;
		}

		// Token: 0x0600E54C RID: 58700 RVA: 0x005A1310 File Offset: 0x0059F510
		internal string GetSqlToDeleteUserResource()
		{
			string commandText;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery(" EXEC proc_DeleteUserResource ");
				spsqlCommand.AppendGuid(this.m_Web.Site.ID, true);
				spsqlCommand.AppendGuid(this.m_Web.ID, true);
				spsqlCommand.AppendGuid((this.m_List == null) ? Guid.Empty : this.m_List.ID, true);
				spsqlCommand.AppendLiteral(this.m_Name);
				spsqlCommand.AppendQuery(";");
				commandText = spsqlCommand.CommandText;
			}
			return commandText;
		}

		// Token: 0x04009047 RID: 36935
		private SPWeb m_Web;

		// Token: 0x04009048 RID: 36936
		private SPList m_List;

		// Token: 0x04009049 RID: 36937
		private SPResourceType m_Type;

		// Token: 0x0400904A RID: 36938
		private SPResourceScope m_Scope;

		// Token: 0x0400904B RID: 36939
		private bool m_bResxBased;

		// Token: 0x0400904C RID: 36940
		private bool m_bReadOnly;

		// Token: 0x0400904D RID: 36941
		private string m_Name;

		// Token: 0x0400904E RID: 36942
		private string m_ResxResourceId;

		// Token: 0x0400904F RID: 36943
		private Dictionary<int, SPUserResourceValue> m_CIValueMap = new Dictionary<int, SPUserResourceValue>();

		// Token: 0x04009050 RID: 36944
		private bool m_bIsDataFetched;

		// Token: 0x04009051 RID: 36945
		private bool m_bIsDirty;

		// Token: 0x04009052 RID: 36946
		private SPResourceCategory m_Class;
	}
}
