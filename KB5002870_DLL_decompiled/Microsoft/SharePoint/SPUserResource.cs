using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserResource", ServerTypeId = "{2B2AFFEB-3CCD-4996-9864-211C960E647C}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPUserResource
{
	private SPWeb m_Web;

	private SPList m_List;

	private SPResourceType m_Type;

	private SPResourceScope m_Scope;

	private bool m_bResxBased;

	private bool m_bReadOnly;

	private string m_Name;

	private string m_ResxResourceId;

	private Dictionary<int, SPUserResourceValue> m_CIValueMap = new Dictionary<int, SPUserResourceValue>();

	private bool m_bIsDataFetched;

	private bool m_bIsDirty;

	private SPResourceCategory m_Class;

	public object Parent
	{
		get
		{
			return m_Scope switch
			{
				SPResourceScope.Web => m_Web, 
				SPResourceScope.List => m_List, 
				_ => throw new NotImplementedException(), 
			};
		}
		internal set
		{
			if (value is SPWeb web)
			{
				m_Web = web;
				m_List = null;
				m_Scope = SPResourceScope.Web;
			}
			else if (value is SPList list)
			{
				m_List = list;
				m_Web = m_List.ParentWeb;
				m_Scope = SPResourceScope.List;
			}
		}
	}

	public string Name => m_Name;

	public string Value
	{
		get
		{
			return GetValueForUICulture(Thread.CurrentThread.CurrentUICulture);
		}
		set
		{
			SetValueForUICulture(Thread.CurrentThread.CurrentUICulture, value);
		}
	}

	public SPResourceType Type => m_Type;

	public SPResourceScope Scope => m_Scope;

	internal bool ResxBased => m_bResxBased;

	internal string ResxResourceId
	{
		get
		{
			return m_ResxResourceId;
		}
		set
		{
			if (!ResxBased)
			{
				m_ResxResourceId = value;
				m_bResxBased = true;
			}
		}
	}

	internal SPResourceCategory Class
	{
		get
		{
			if (Name.StartsWith("_NavNode"))
			{
				return SPResourceCategory.NavigationNodeTitle;
			}
			return Name switch
			{
				"_ListTitle" => SPResourceCategory.ListTitle, 
				"_ListDescription" => SPResourceCategory.ListDescription, 
				"_WebTitle" => SPResourceCategory.WebTitle, 
				"_WebDescription" => SPResourceCategory.WebDescription, 
				_ => m_Class, 
			};
		}
		set
		{
			m_Class = value;
		}
	}

	internal Dictionary<int, SPUserResourceValue> ValueDict
	{
		get
		{
			EnsureResourceData();
			return m_CIValueMap;
		}
	}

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
		m_Name = name;
		m_Type = type;
		Value = value;
		m_bResxBased = false;
	}

	public SPUserResource(string name, SPResourceType type)
		: this(name, string.Empty, type)
	{
	}

	internal SPUserResource(string name, string value, SPResourceType type, object parent, string resxResource, CultureInfo valueCulture, bool isDataFetched = false)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (parent == null)
		{
			m_Web = null;
			m_List = null;
			m_Scope = SPResourceScope.Web;
			m_bReadOnly = true;
		}
		else
		{
			if (!(parent is SPList) && !(parent is SPWeb))
			{
				throw new ArgumentException("Parent has to be instance of either SPWeb or SPList");
			}
			Parent = parent;
		}
		m_Name = name;
		m_Type = type;
		if (!string.IsNullOrEmpty(resxResource) && resxResource[0] == '$')
		{
			ResxResourceId = resxResource;
		}
		if (valueCulture != null)
		{
			SPUserResourceValue value2 = new SPUserResourceValue(value, changed: false, dirty: false);
			m_CIValueMap[valueCulture.LCID] = value2;
		}
		m_bIsDataFetched = isDataFetched;
	}

	internal SPUserResource(string name, string value, SPResourceType type, object parent)
		: this(name, value, type, parent, null, null)
	{
		if (m_Web != null)
		{
			SPUserResourceValue value2 = new SPUserResourceValue(value, changed: false, dirty: false);
			m_CIValueMap[m_Web.UICulture.LCID] = value2;
		}
	}

	public string GetValueForUICulture(CultureInfo cultureInfo)
	{
		if (cultureInfo == null)
		{
			throw new ArgumentNullException("cultureInfo");
		}
		if (!m_CIValueMap.ContainsKey(cultureInfo.LCID))
		{
			EnsureResourceData();
		}
		if (!m_CIValueMap.ContainsKey(cultureInfo.LCID))
		{
			if (m_Web != null && cultureInfo.LCID != m_Web.Language)
			{
				return m_CIValueMap[m_Web.UICulture.LCID].Value;
			}
			return string.Empty;
		}
		return m_CIValueMap[cultureInfo.LCID].Value;
	}

	[ClientCallableExceptionConstraint(FixedId = "GetValueForUICultureCultureNameParameterInvalid", Condition = "cultureName doesn't correspond to a valid culture", ErrorType = typeof(CultureNotFoundException), ErrorCode = -2147024809)]
	[ClientCallableMethod(Name = "GetValueForUICulture", CacheReturnValue = true, OperationType = OperationType.Read)]
	internal string GetValueForUICulture_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string cultureName)
	{
		CultureInfo cultureInfo = new CultureInfo(cultureName);
		return GetValueForUICulture(cultureInfo);
	}

	public void SetValueForUICulture(CultureInfo cultureInfo, string value)
	{
		if (cultureInfo == null)
		{
			throw new ArgumentNullException("cultureInfo");
		}
		if (m_bResxBased)
		{
			EnsureResourceData();
			SPUserResourceValue value2 = default(SPUserResourceValue);
			value2.Value = value;
			value2.Changed = true;
			value2.Dirty = false;
			m_CIValueMap[cultureInfo.LCID] = value2;
			m_bResxBased = false;
		}
		else
		{
			SPUserResourceValue value3 = default(SPUserResourceValue);
			value3.Value = value;
			value3.Changed = true;
			value3.Dirty = false;
			m_CIValueMap[cultureInfo.LCID] = value3;
		}
		m_bIsDirty = true;
	}

	[ClientCallableExceptionConstraint(FixedId = "SetValueForUICultureCultureNameParameterInvalid", Condition = "cultureName doesn't correspond to a valid culture", ErrorType = typeof(CultureNotFoundException), ErrorCode = -2147024809)]
	[ClientCallableMethod(Name = "SetValueForUICulture", CacheReturnValue = true, OperationType = OperationType.Default)]
	internal void SetValueForUICulture_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string cultureName, string value)
	{
		CultureInfo cultureInfo = new CultureInfo(cultureName);
		SetValueForUICulture(cultureInfo, value);
	}

	internal void Add()
	{
		if (ResxBased)
		{
			throw new ArgumentException();
		}
		AddInternal();
	}

	private void EnsureResourceData()
	{
		if (m_bIsDataFetched)
		{
			return;
		}
		if (ResxBased)
		{
			if (!m_CIValueMap.ContainsKey(m_Web.UICulture.LCID))
			{
				SPUserResourceValue value = default(SPUserResourceValue);
				value.Value = SPUtility.GetLocalizedString(ResxResourceId, "core", m_Web.Language);
				value.Changed = false;
				value.Dirty = false;
				m_CIValueMap.Add(m_Web.UICulture.LCID, value);
			}
			SPUserResourceValue value2 = default(SPUserResourceValue);
			foreach (SPLanguage globalInstalledLanguage in SPLanguageSettings.GetGlobalInstalledLanguages(m_Web.Site.CompatibilityLevel))
			{
				int lCID = globalInstalledLanguage.LCID;
				if (!m_CIValueMap.ContainsKey(lCID))
				{
					value2.Value = SPUtility.GetLocalizedString(ResxResourceId, "core", (uint)lCID);
					value2.Changed = false;
					value2.Dirty = false;
					m_CIValueMap.Add(lCID, value2);
				}
			}
		}
		else
		{
			FetchValuesFromDatabase();
		}
		m_bIsDataFetched = true;
	}

	private void FetchValuesFromDatabase()
	{
		SqlSession sqlSession = m_Web.Site.SqlSession;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumResourceValuesForAllLangs(m_Web.Site.ID, m_Web.ID, (m_List == null) ? Guid.Empty : m_List.ID, m_Name);
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
		SPUserResourceValue value = default(SPUserResourceValue);
		while (sqlDataReader.Read())
		{
			int @int = sqlDataReader.GetInt32(1);
			if (!m_CIValueMap.ContainsKey(@int))
			{
				value.Value = sqlDataReader[2].ToString();
				value.Dirty = sqlDataReader.GetBoolean(0);
				value.Changed = false;
				m_CIValueMap.Add(@int, value);
			}
		}
	}

	private void AddInternal()
	{
		SqlSession sqlSession = m_Web.Site.SqlSession;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.Parameters.AddWithValue("@SiteId", m_Web.Site.ID);
		sPSqlCommand.Parameters.AddWithValue("@WebId", m_Web.ID);
		sPSqlCommand.Parameters.AddWithValue("@ListId", (m_List == null) ? Guid.Empty : m_List.ID);
		sPSqlCommand.Parameters.AddWithValue("@ResourceName", Name);
		sPSqlCommand.Parameters.AddWithValue("@ResourceCategory", (int)Class);
		sPSqlCommand.Parameters.AddWithValue("@BitType", (int)Type);
		foreach (KeyValuePair<int, SPUserResourceValue> item in m_CIValueMap)
		{
			sPSqlCommand.AppendQuery("EXEC proc_AddUserResource @SiteId, @WebId, @ListId, @ResourceName, @ResourceCategory, @BitType, ");
			sPSqlCommand.AppendInt(item.Key, bAddComma: true);
			if (Type == SPResourceType.SingleLine)
			{
				sPSqlCommand.AppendLiteral(item.Value.Value, bAddComma: true);
				sPSqlCommand.AppendNULL();
			}
			else
			{
				sPSqlCommand.AppendNULL(bAddComma: true);
				sPSqlCommand.AppendLiteral(item.Value.Value);
			}
			sPSqlCommand.AppendQuery(";");
		}
		try
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846095207u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Failed to add resource. Exception: " + ex.ToString());
			throw;
		}
	}

	public void Update()
	{
		SPSecurableObject sPSecurableObject = null;
		SPSecurity.SPOperationCode code;
		switch (m_Scope)
		{
		case SPResourceScope.Web:
			code = SPSecurity.SPOperationCode.UpdateWebUserResources;
			sPSecurableObject = m_Web;
			break;
		case SPResourceScope.List:
			code = SPSecurity.SPOperationCode.UpdateListUserResources;
			sPSecurableObject = m_List;
			break;
		default:
			throw new NotImplementedException();
		}
		using (new SPSecurityOnOperationScope(code, sPSecurableObject))
		{
			UpdateInternal();
		}
	}

	internal void UpdateInternal()
	{
		if (ResxBased || !m_bIsDirty)
		{
			return;
		}
		FetchValuesFromDatabase();
		bool flag = m_CIValueMap.ContainsKey(m_Web.UICulture.LCID) && m_CIValueMap[m_Web.UICulture.LCID].Changed;
		SqlSession sqlSession = m_Web.Site.SqlSession;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.Parameters.AddWithValue("@SiteId", m_Web.Site.ID);
		sPSqlCommand.Parameters.AddWithValue("@WebId", m_Web.ID);
		sPSqlCommand.Parameters.AddWithValue("@ListId", (m_List == null) ? Guid.Empty : m_List.ID);
		sPSqlCommand.Parameters.AddWithValue("@ResourceName", Name);
		sPSqlCommand.Parameters.AddWithValue("@ResourceCategory", (int)Class);
		sPSqlCommand.Parameters.AddWithValue("@BitType", (int)Type);
		int[] array = new int[m_CIValueMap.Count];
		m_CIValueMap.Keys.CopyTo(array, 0);
		int[] array2 = array;
		foreach (int num in array2)
		{
			SPUserResourceValue value = m_CIValueMap[num];
			if (num != m_Web.UICulture.LCID)
			{
				if (flag && !value.Changed)
				{
					if (m_Web.OverwriteTranslationsOnChange)
					{
						value.Value = m_CIValueMap[m_Web.UICulture.LCID].Value;
					}
					value.Dirty = true;
				}
				if (value.Changed)
				{
					value.Dirty = false;
				}
				m_CIValueMap[num] = value;
			}
			sPSqlCommand.AppendQuery("EXEC proc_UpdateUserResource @SiteId, @WebId, @ListId, @ResourceName, @ResourceCategory, @BitType, ");
			sPSqlCommand.AppendInt(value.Dirty ? 1 : 0, bAddComma: true);
			sPSqlCommand.AppendInt(num, bAddComma: true);
			if (Type == SPResourceType.SingleLine)
			{
				sPSqlCommand.AppendLiteral(value.Value, bAddComma: true);
				sPSqlCommand.AppendNULL();
			}
			else
			{
				sPSqlCommand.AppendNULL(bAddComma: true);
				sPSqlCommand.AppendLiteral(value.Value);
			}
			sPSqlCommand.AppendQuery(";");
		}
		try
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(846095208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", "Failed to update resource. Exception: " + ex.ToString());
			throw;
		}
		m_bIsDirty = false;
	}

	internal void CopyValues(SPUserResource resource)
	{
		if (object.Equals(this, resource))
		{
			return;
		}
		foreach (KeyValuePair<int, SPUserResourceValue> item in resource.ValueDict)
		{
			int key = item.Key;
			SPUserResourceValue value = new SPUserResourceValue(item.Value.Value, item.Value.Changed, item.Value.Dirty);
			if (!m_CIValueMap.ContainsKey(key))
			{
				m_CIValueMap.Add(key, value);
			}
			else
			{
				m_CIValueMap[key] = value;
			}
		}
		m_bIsDirty = true;
	}

	internal string GetSqlToDeleteUserResource()
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery(" EXEC proc_DeleteUserResource ");
		sPSqlCommand.AppendGuid(m_Web.Site.ID, bAddComma: true);
		sPSqlCommand.AppendGuid(m_Web.ID, bAddComma: true);
		sPSqlCommand.AppendGuid((m_List == null) ? Guid.Empty : m_List.ID, bAddComma: true);
		sPSqlCommand.AppendLiteral(m_Name);
		sPSqlCommand.AppendQuery(";");
		return ((SqlCommand)sPSqlCommand).CommandText;
	}
}
