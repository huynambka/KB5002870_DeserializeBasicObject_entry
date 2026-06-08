using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ContentTypeCollection", ServerTypeId = "{653e9412-6245-4a3f-829b-cfdbf7fd86a5}", CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", CollectionChildItemType = typeof(SPContentType), SampleUrl = "{apiroot}/web/lists({listid})/contenttypes")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPContentTypeCollection : SPBaseCollection
{
	private XmlDocument m_xdoc;

	private List<SPContentType> m_rg;

	private string m_strXml = string.Empty;

	private Hashtable m_htName;

	private Hashtable m_dictId;

	private bool m_bDirty;

	private bool m_bEmpty;

	private SPList m_list;

	private SPWeb m_web;

	private bool m_bAll;

	private string m_strSqlPrefix = string.Empty;

	private string m_strSqlSuffix = string.Empty;

	private int m_verList;

	private bool m_bNamesInvalid;

	private static readonly Guid s_guidPreserveFolderOrder = new Guid("4562511e-1384-4237-bcd6-befb6e8480ff");

	internal bool ReadOnly
	{
		get
		{
			if (m_bAll)
			{
				return true;
			}
			if (m_list != null)
			{
				return !m_list.AllowContentTypes;
			}
			return false;
		}
	}

	internal override bool IsDirty => m_bDirty;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			FetchCollection();
			return m_rg.Count;
		}
	}

	public SPContentType this[int index]
	{
		get
		{
			FetchCollection();
			return m_rg[index];
		}
	}

	public SPContentType this[string name]
	{
		get
		{
			FetchCollection();
			return m_htName[name] as SPContentType;
		}
	}

	public SPContentType this[SPContentTypeId id]
	{
		get
		{
			FetchCollection();
			return m_dictId[id] as SPContentType;
		}
	}

	internal SPWeb Web => m_web;

	internal SPList List => m_list;

	internal SPContentTypeCollection()
	{
		m_rg = new List<SPContentType>();
		m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		m_dictId = new Hashtable();
	}

	internal SPContentTypeCollection(SPList list)
	{
		SPContentTypeCollectionCore(list, null);
	}

	internal SPContentTypeCollection(SPList list, IList<Exception> exceptions)
	{
		SPContentTypeCollectionCore(list, exceptions);
	}

	private void SPContentTypeCollectionCore(SPList list, IList<Exception> exceptions)
	{
		m_list = list;
		m_verList = list.Version;
		m_web = m_list.Lists.Web;
		FetchCollection(exceptions);
	}

	internal SPContentTypeCollection(SPWeb web, bool bAll)
	{
		m_web = web;
		m_bAll = bAll;
		FetchCollection();
	}

	internal override object ItemAtIndex(int iIndex)
	{
		FetchCollection();
		return m_rg[iIndex];
	}

	internal override void Undirty()
	{
		m_bDirty = false;
	}

	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
	internal SPContentType GetById([ClientCallableConstraint(FixedId = "regex1", Type = ClientCallableConstraintType.RegularExpression, Value = "0x(([1-9a-fA-F][0-9a-fA-F])|(0[1-9a-fA-F]))*(00([0-9a-fA-F][0-9a-fA-F]){16})*")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string contentTypeId)
	{
		SPContentTypeId id = new SPContentTypeId(contentTypeId);
		return this[id];
	}

	private void DeriveContentType(SPContentType ct, out SPContentType ctNew)
	{
		ct.DeriveContentType(this, out ctNew);
	}

	internal void AddCore(SPContentType contentType)
	{
		AddCore(contentType, null);
	}

	internal void AddCore(SPContentType contentType, IList<Exception> exceptions)
	{
		int num = -1;
		try
		{
			if (m_list != null && m_rg.Count > 0 && m_rg[0].Id.IsNonDiscussionFolder && (SPKillSwitch.IsActivated(s_guidPreserveFolderOrder, "3/14/2018", "SNAP_PreserveFolderOrder") || !contentType.Id.IsNonDiscussionFolder))
			{
				m_rg.Insert(0, contentType);
				num = 0;
			}
			else
			{
				m_rg.Add(contentType);
				num = m_rg.Count - 1;
			}
			m_htName[contentType.Name] = contentType;
			m_dictId[contentType.Id] = contentType;
			m_bEmpty = false;
		}
		catch (Exception item)
		{
			if (exceptions == null)
			{
				throw;
			}
			exceptions.Add(item);
			if (num >= 0)
			{
				try
				{
					m_rg.RemoveAt(num);
					return;
				}
				catch (Exception item2)
				{
					exceptions.Add(item2);
					return;
				}
			}
		}
	}

	internal void Rename(SPContentType contentType, string old, string @new)
	{
		if (m_htName[old] == contentType)
		{
			m_htName.Remove(old);
			m_htName[@new] = contentType;
		}
	}

	private SPContentTypeId AddContentTypeToList(SPContentType contentType)
	{
		SPContentTypeId id = contentType.Id;
		if (Web != null && SPContentTypeManager.ContentTypesAndFieldActivationPending(Web.Site))
		{
			SPContentTypeManager.TestParentContentTypeDeployment(id, Web.Site);
		}
		if (m_list.BaseType == SPBaseType.DocumentLibrary && SPBuiltInContentTypeId.Discussion.IsParentOf(id))
		{
			throw new SPException(SPResource.GetString("ContentTypeTemplateNotAllowedOnList"));
		}
		if (contentType.List == m_list || contentType.Web == null)
		{
			if (id.Parent != SPContentTypeId.Root)
			{
				foreach (SPContentTypeId key in m_dictId.Keys)
				{
					if (key.Parent.Length > 1 && key.Parent == id.Parent)
					{
						throw new SPException(SPResource.GetString("ContentTypeTemplateAlreadyInUse"));
					}
				}
			}
			AddCore(contentType);
			contentType.Collection = this;
			if (contentType.List != m_list)
			{
				contentType.List = m_list;
			}
			if (contentType.Web != m_list.ParentWeb)
			{
				contentType.Web = m_list.ParentWeb;
			}
			contentType.ProvisionFieldsOnList();
			contentType.EnsureInheritance();
		}
		else
		{
			foreach (SPContentTypeId key2 in m_dictId.Keys)
			{
				if (key2.Parent == id)
				{
					throw new SPException(SPResource.GetString("ContentTypeTemplateAlreadyInUse"));
				}
			}
			SPContentType ctNew = null;
			DeriveContentType(contentType, out ctNew);
			id = ctNew.Id;
		}
		StringBuilder stringBuilder = new StringBuilder(512);
		SPWeb parentWeb = m_list.ParentWeb;
		SPSite site = parentWeb.Site;
		stringBuilder.AppendFormat("EXEC proc_MapContentTypeToList '{0}', '{1}', '{2}', {3}, {4};", site.ID.ToString("D"), parentWeb.ID.ToString("D"), m_list.ID.ToString("D"), id.ToString(), 1.ToString(SPCodeReader.FormatProvider));
		m_strSqlPrefix = string.Empty;
		m_strSqlSuffix = stringBuilder.ToString();
		m_strSqlSuffix += contentType.GetEventReceivers().GetSqlToAddEventReceiversToList(m_list, id.ToByteArray(), contentType.SolutionId, SPEventReceiverSource.ContentType);
		if (List is SPDocumentLibrary sPDocumentLibrary && !id.IsFolder && string.IsNullOrEmpty(contentType.DocumentTemplateString) && !string.IsNullOrEmpty(sPDocumentLibrary.DocumentTemplateUrl) && !contentType.Sealed)
		{
			SPFile file = sPDocumentLibrary.ParentWeb.GetFile(sPDocumentLibrary.DocumentTemplateUrl);
			if (file.Exists)
			{
				SPContentType sPContentType = this[id];
				bool readOnly = sPContentType.ReadOnly;
				file.CopyToFormsDir(sPContentType.ResourceFolder.ServerRelativeUrl + "/" + file.Name, keepNewerDestination: false);
				sPContentType.DocumentTemplate = file.Name;
				if (readOnly)
				{
					sPContentType.ReadOnly = false;
				}
				m_verList = List.Version;
				sPContentType.Update();
				if (readOnly)
				{
					m_verList = List.Version;
					sPContentType.ReadOnly = true;
					sPContentType.Update();
				}
			}
		}
		WriteProfileChangeAuditEvent(contentType.SchemaXml);
		return id;
	}

	private SPContentTypeId AddContentTypeToWeb(SPContentType contentType, bool setNextChildByte)
	{
		m_web.CheckAccessContentTypesPermission(update: true);
		if (contentType.Web == null || Web.ServerRelativeUrl != contentType.Web.ServerRelativeUrl)
		{
			throw new SPException(SPResource.GetString("ContentTypeOutOfScope"));
		}
		if (Web != null && SPContentTypeManager.ContentTypesAndFieldActivationPending(Web.Site))
		{
			SPContentTypeManager.TestParentContentTypeDeployment(contentType.Id, Web.Site);
		}
		contentType.Collection = this;
		contentType.Web = m_web;
		SPContentType parent = contentType.Parent;
		contentType.EnsureInheritance();
		SPSite site = m_web.Site;
		SqlSession sqlSession = site.SqlSession;
		using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
		{
			sPSqlCommand.SetStoredProcedure("proc_AddContentTypeToScope");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
			sPSqlCommand.Parameters.AddWithValue("@Class", (byte)1);
			sPSqlCommand.Parameters.AddWithValue("@ContentTypeId", contentType.Id.ToByteArray());
			sPSqlCommand.Parameters.AddWithValue("@Scope", m_web.StoreRelativeUrl);
			if (Guid.Empty != contentType.FeatureId)
			{
				sPSqlCommand.Parameters.AddWithValue("@FeatureId", contentType.FeatureId);
			}
			if (contentType.SolutionId != Guid.Empty)
			{
				sPSqlCommand.Parameters.AddWithValue("@SolutionId", contentType.SolutionId);
			}
			if (setNextChildByte && contentType.NextChildByte >= 0)
			{
				sPSqlCommand.Parameters.AddWithValue("@NextChildByte", contentType.NextChildByte);
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			contentType.SaveNotLocalized(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			SqlParameter sqlParameter = new SqlParameter();
			sqlParameter.ParameterName = "@Definition";
			sqlParameter.SqlDbType = SqlDbType.NVarChar;
			sqlParameter.Value = stringBuilder.ToString();
			sqlParameter.Size = stringBuilder.Length;
			sPSqlCommand.Parameters.Add(sqlParameter);
			if (parent != null)
			{
				sPSqlCommand.Parameters.AddWithValue("@ParentContentTypeId", parent.Id.ToByteArray());
				sPSqlCommand.Parameters.AddWithValue("@ParentScopeIn", parent.Scope.Substring(1));
			}
			sPSqlCommand.Parameters.AddWithValue("@ResourceDir", contentType.ResourceFolder.Name);
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			int num = (int)sPSqlCommand.Parameters[0].Value;
			if (num != 0)
			{
				m_web.Request.ThrowError(num);
			}
		}
		WriteProfileChangeAuditEvent(contentType.SchemaXml);
		using (SPSqlCommand sPSqlCommand2 = new SPSqlCommand())
		{
			sPSqlCommand2.SetQuery(contentType.FieldLinks.SqlMapFieldsToContentType(contentType));
			((SqlCommand)sPSqlCommand2).CommandTimeout = 0;
			sqlSession.ExecuteNonQuery(sPSqlCommand2);
		}
		return contentType.Id;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "A ContentType with the same name exists.", ErrorCode = 183)]
	[ClientCallableMethod(ReturnObjectIdentity = true, Name = "AddExistingContentType", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
	public SPContentType Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentType contentType)
	{
		return Add(contentType, updateResourceFileProperty: true);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "A ContentType with the same name exists.", ErrorCode = 183)]
	[ClientCallableMethod(ReturnObjectIdentity = true, Name = "AddAvailableContentType", ClientLibraryTargets = ClientLibraryTargets.RESTful, AddReturnValueToCollection = true)]
	internal SPContentType Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string contentTypeId)
	{
		if (string.IsNullOrEmpty(contentTypeId))
		{
			throw new ArgumentNullException("contentTypeId");
		}
		SPContentTypeId sPContentTypeId = new SPContentTypeId(contentTypeId);
		SPContentType ctFound = null;
		SPContentType sPContentType = (SPContentType)m_dictId[sPContentTypeId];
		if (sPContentType != null && Exists(sPContentType, bCheckName: true, out ctFound))
		{
			ULS.SendTraceTag(2408524u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type. New content type Name:{0}; ID:{1}; Found content type name:{2}, ID:{3}, ParentID:{4}.", sPContentType.Name, sPContentType.Id, ctFound.Name, ctFound.Id, ctFound.Id.Parent));
			throw new SPException(SPResource.GetString("DuplicateContentType", sPContentType.Name), 183);
		}
		ctFound = m_web.AvailableContentTypes[sPContentTypeId];
		if (ctFound == null)
		{
			throw new SPException(SPResource.GetString("ContentTypeIdNotFound", contentTypeId));
		}
		return Add(ctFound);
	}

	internal SPContentType Add(SPContentType contentType, bool updateResourceFileProperty)
	{
		return AddContentType(contentType, updateResourceFileProperty, checkName: true, setNextChildByte: false);
	}

	internal SPContentType AddContentType(SPContentType contentType, bool updateResourceFileProperty, bool checkName, bool setNextChildByte)
	{
		SPContentType ctFound = null;
		if (contentType.Name.Length == 0)
		{
			throw new SPException(SPResource.GetString("ContentTypeNameEmpty"));
		}
		if (Exists(contentType, checkName, out ctFound))
		{
			ULS.SendTraceTag(2408525u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type. New content type Name:{0}; ID:{1}; Found content type name:{2}, ID:{3}, ParentID:{4}.", contentType.Name, contentType.Id, ctFound.Name, ctFound.Id, ctFound.Id.Parent));
			throw new SPException(SPResource.GetString("DuplicateContentType", contentType.Name), 183);
		}
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		SPContentTypeId id = ((m_list == null) ? AddContentTypeToWeb(contentType, setNextChildByte) : AddContentTypeToList(contentType));
		m_bDirty = true;
		Update();
		ctFound = this[id];
		if (!contentType.NameResource.ResxBased)
		{
			ctFound.NameResource.CopyValues(contentType.NameResource);
			ctFound.NameResource.UpdateInternal();
		}
		if (!contentType.DescriptionResource.ResxBased)
		{
			ctFound.DescriptionResource.CopyValues(contentType.DescriptionResource);
			ctFound.DescriptionResource.UpdateInternal();
		}
		if (updateResourceFileProperty && m_list != null)
		{
			string documentTemplate = ctFound.DocumentTemplate;
			if (!string.IsNullOrEmpty(documentTemplate) && documentTemplate.IndexOf('/') < 0)
			{
				string text = ctFound.ResourceFolder.Url + "/" + documentTemplate;
				SPFile fileByUrlNoThrow = ctFound.ResourceFolder.Files.GetFileByUrlNoThrow(text);
				if (fileByUrlNoThrow != null)
				{
					string text2 = fileByUrlNoThrow.Properties["ContentTypeId"] as string;
					if (!string.IsNullOrEmpty(text2) && (!new SPContentTypeId(text2).IsChildOf(contentType.Id) || !SPFarm.CheckFlag((ServerDebugFlags)25053)))
					{
						fileByUrlNoThrow.Properties["ContentTypeId"] = ctFound.Id.ToString();
						fileByUrlNoThrow.Update();
					}
				}
				else
				{
					ULS.SendTraceTag(1664643696u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to locate the Template file {0} for this ContentType {1}", contentType.Name, text);
				}
			}
		}
		return ctFound;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "A ContentType with name parameters.Name exists.", ErrorCode = 183)]
	[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPContentType Add([ClientCallableConstraint(FixedId = "scope", Type = ClientCallableConstraintType.Custom, Value = "The scope of its ParentContentType MUST be within the scope of the content type collection.")][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentTypeCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (parameters.ParentContentType != null && !string.IsNullOrEmpty(parameters.Id))
		{
			ULS.SendTraceTag(3229011u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to create a new SPContentType while specifying both the ID and the parent content type");
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExclusiveArgs", "parameters.Id, parameters.ParentContentType"));
		}
		SPContentType sPContentType;
		if (string.IsNullOrEmpty(parameters.Id))
		{
			sPContentType = new SPContentType(parameters.ParentContentType, this, parameters.Name);
		}
		else
		{
			SPContentTypeId contentTypeId = new SPContentTypeId(parameters.Id);
			sPContentType = new SPContentType(contentTypeId, this, parameters.Name);
		}
		if (!string.IsNullOrEmpty(parameters.Group))
		{
			sPContentType.Group = parameters.Group;
		}
		if (!string.IsNullOrEmpty(parameters.Description))
		{
			sPContentType.Description = parameters.Description;
		}
		return Add(sPContentType);
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPContentType Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentTypeEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPContentType parentContentType = null;
		if (!string.IsNullOrEmpty(parameters.ParentContentTypeId))
		{
			parentContentType = GetById(parameters.ParentContentTypeId);
		}
		SPContentType sPContentType = new SPContentType(parentContentType, this, parameters.Name);
		Add(sPContentType);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(sPContentType);
			sPContentType.Update();
		}
		return sPContentType;
	}

	private void DeleteFromWeb(SPContentTypeId id, string strName)
	{
		m_web.CheckAccessContentTypesPermission(update: true);
		SPSite site = m_web.Site;
		SqlSession sqlSession = site.SqlSession;
		if (Web != null && SPContentTypeManager.ContentTypesAndFieldActivationPending(Web.Site) && SPContentTypeManager.IsOutOfBoxContentType(id, Web))
		{
			SPFeatureActivationManager.ProvisionFieldsAndContentTypes(Web.Site);
		}
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetStoredProcedure("proc_DeleteContentTypeInScope");
		sPSqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
		sPSqlCommand.Parameters.AddWithValue("@Class", (byte)1);
		sPSqlCommand.Parameters.AddWithValue("@Scope", m_web.StoreRelativeUrl);
		sPSqlCommand.Parameters.AddWithValue("@ContentTypeId", id.ToByteArray());
		sPSqlCommand.Parameters.AddWithValue("@ResWebId", m_web.ID);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		switch ((int)sPSqlCommand.Parameters[0].Value)
		{
		case 4307:
			throw new SPException(SPResource.GetString("ContentTypeInUse"));
		case 6009:
			throw new SPException(SPResource.GetString("ContentTypeFromFeature", strName));
		}
	}

	public void Delete(SPContentTypeId id)
	{
		if (ReadOnly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		FetchCollection();
		if (!(m_dictId[id] is SPContentType sPContentType))
		{
			throw new ArgumentOutOfRangeException("id");
		}
		if (m_list != null && Count <= 1)
		{
			throw new SPException(SPResource.GetString("CannotDeleteLastContentTypeInList"));
		}
		if (sPContentType.Sealed && List == null)
		{
			throw new SPContentTypeSealedException(SPResource.GetString("ContentTypeSealed", sPContentType.NameLocalized, sPContentType.Scope));
		}
		if (sPContentType.ReadOnly && sPContentType.ReadOnlyOld)
		{
			throw new SPContentTypeReadOnlyException(SPResource.GetString("ContentTypeReadOnly", sPContentType.NameLocalized, sPContentType.Scope));
		}
		m_htName.Remove(sPContentType.NameLocalized);
		m_dictId.Remove(sPContentType.Id);
		if (m_list != null && m_rg.Count >= 3 && m_rg[0].Id == id && m_rg[1].Id.IsFolder)
		{
			bool flag = false;
			for (int i = 2; i < m_rg.Count; i++)
			{
				if (!m_rg[i].Id.IsFolder)
				{
					flag = true;
					m_rg[0] = m_rg[i];
					m_rg.RemoveAt(i);
					break;
				}
			}
			if (!flag)
			{
				m_rg.RemoveAt(0);
			}
		}
		else
		{
			m_rg.Remove(sPContentType);
		}
		m_bDirty = true;
		if (Count == 0)
		{
			m_bEmpty = true;
		}
		if (m_list == null)
		{
			try
			{
				DeleteFromWeb(id, sPContentType.NameLocalized);
			}
			catch (SPException)
			{
				m_htName.Add(sPContentType.NameLocalized, sPContentType);
				m_dictId.Add(sPContentType.Id, sPContentType);
				m_rg.Add(sPContentType);
				throw;
			}
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			SPSite site = m_list.ParentWeb.Site;
			string arg = site.ID.ToString("D");
			string arg2 = m_list.ID.ToString("D");
			string arg3 = id.ToString();
			stringBuilder.AppendFormat("IF @iRet = 0 EXEC @iRet = proc_IsContentTypeInUseInList '{0}', '{1}', {2}; ", arg, arg2, arg3);
			stringBuilder.Append("IF @iRet > 0 SET @iRet = 4307; ");
			stringBuilder.AppendFormat("IF @iRet = 0 EXEC proc_UnmapContentTypeFromList '{0}', '{1}', {2};", arg, arg2, arg3);
			m_strSqlSuffix = stringBuilder.ToString();
			m_strSqlSuffix += sPContentType.GetEventReceivers().GetSqlToDeleteEventReceiversFromList(m_list, sPContentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
			m_strSqlSuffix += sPContentType.NameResource.GetSqlToDeleteUserResource();
			m_strSqlSuffix += sPContentType.DescriptionResource.GetSqlToDeleteUserResource();
		}
		try
		{
			Update();
		}
		catch (SPException)
		{
			m_htName.Add(sPContentType.NameLocalized, sPContentType);
			m_dictId.Add(sPContentType.Id, sPContentType);
			m_rg.Add(sPContentType);
			throw;
		}
		sPContentType.DeleteFolder();
		WriteProfileChangeAuditEvent("<id>" + id.ToString() + "</id>");
	}

	private bool Exists(SPContentType ct, bool bCheckName, out SPContentType ctFound)
	{
		FetchCollection();
		ctFound = m_dictId[ct.Id] as SPContentType;
		if (ctFound == null && bCheckName)
		{
			ctFound = m_htName[ct.NameLocalized] as SPContentType;
		}
		if (ctFound == null && bCheckName && m_list == null)
		{
			ctFound = m_web.AvailableContentTypes[ct.NameLocalized];
		}
		return ctFound != null;
	}

	private void CheckConsistency()
	{
		if (m_bNamesInvalid)
		{
			string text = ((m_web != null) ? m_web.Url : "N/A");
			ULS.SendTraceTag(5833422u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Ignoring duplicate content type names. Web URL:'{0}'", new object[1] { text }));
		}
		CheckConsistency(bCheckIds: true, !m_bNamesInvalid);
	}

	private void CheckConsistency(bool bCheckIds, bool bCheckNames)
	{
		int count = m_rg.Count;
		Dictionary<SPContentTypeId, string> dictionary = null;
		if (bCheckIds && count > 0)
		{
			dictionary = new Dictionary<SPContentTypeId, string>(count);
		}
		Dictionary<string, string> dictionary2 = null;
		if (bCheckNames && count > 0)
		{
			dictionary2 = new Dictionary<string, string>(count);
		}
		foreach (SPContentType item in m_rg)
		{
			if (dictionary != null)
			{
				if (dictionary.ContainsKey(item.Id))
				{
					throw new SPException(SPResource.GetString("DuplicateContentType", item.Id.ToString()));
				}
				dictionary.Add(item.Id, null);
			}
			if (dictionary2 != null)
			{
				string nameLocalized = item.NameLocalized;
				if (dictionary2.ContainsKey(nameLocalized))
				{
					throw new SPException(SPResource.GetString("DuplicateContentTypeName", nameLocalized));
				}
				dictionary2.Add(nameLocalized, null);
			}
		}
	}

	internal void Update()
	{
		if (m_rg != null)
		{
			if (ReadOnly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection"));
			}
			CheckConsistency();
			if (m_list != null)
			{
				UpdateOnList();
			}
			else
			{
				m_web.Invalidate(SPContentTypeClass.Type);
			}
			m_rg = null;
			m_htName = null;
			m_dictId = null;
			m_xdoc = null;
		}
	}

	internal void Reorder(IList<SPContentType> contentTypes)
	{
		Reorder(contentTypes, includeFolderTypes: false, forceOrder: false);
	}

	internal void Reorder(IList<SPContentType> contentTypes, bool includeFolderTypes, bool forceOrder)
	{
		if (contentTypes == null)
		{
			throw new ArgumentNullException("contentTypes");
		}
		if (m_list == null)
		{
			throw new InvalidOperationException();
		}
		FetchCollection();
		List<SPContentType> list = new List<SPContentType>();
		if (!forceOrder)
		{
			foreach (SPContentType contentType in contentTypes)
			{
				if (!contentType.Id.IsFolder)
				{
					SPContentType sPContentType = this[contentType.Id];
					if (sPContentType == null)
					{
						throw new ArgumentOutOfRangeException("contentTypes");
					}
					list.Add(sPContentType);
				}
			}
			foreach (SPContentType item in m_rg)
			{
				if (!item.Id.IsFolder && !list.Contains(item))
				{
					list.Add(item);
				}
			}
			if (includeFolderTypes)
			{
				foreach (SPContentType contentType2 in contentTypes)
				{
					if (contentType2.Id.IsFolder)
					{
						SPContentType sPContentType2 = this[contentType2.Id];
						if (sPContentType2 == null)
						{
							throw new ArgumentOutOfRangeException("contentTypes");
						}
						if (!list.Contains(sPContentType2))
						{
							list.Add(sPContentType2);
						}
					}
				}
			}
			foreach (SPContentType item2 in m_rg)
			{
				if (item2.Id.IsFolder && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		else
		{
			foreach (SPContentType contentType3 in contentTypes)
			{
				list.Add(contentType3);
			}
			foreach (SPContentType item3 in m_rg)
			{
				if (!list.Contains(item3))
				{
					list.Add(item3);
				}
			}
		}
		if (m_rg.Count != list.Count)
		{
			throw new ArgumentOutOfRangeException("contentTypes");
		}
		m_rg = list;
		Update();
	}

	internal static void CheckListForContentTypeSupport(SPList list, bool isMigration)
	{
		if (list != null && !isMigration && list.BaseTemplate == SPListTemplateType.Survey)
		{
			throw new SPException(SPResource.GetString("ListWithoutCtEdit"));
		}
	}

	private void CheckDoclibDocTemplate()
	{
		if (!(m_list is SPDocumentLibrary) || (List.AllowContentTypes && List.ContentTypesEnabled))
		{
			return;
		}
		SPDocumentLibrary sPDocumentLibrary = m_list as SPDocumentLibrary;
		SPContentType sPContentType = this[0];
		string documentTemplate = sPContentType.DocumentTemplate;
		if (documentTemplate != null && documentTemplate.Length > 0 && documentTemplate.IndexOf('/') < 0)
		{
			string text = sPContentType.ResourceFolder.Url + '/' + documentTemplate;
			SPFile file = Web.GetFile(text);
			if (sPDocumentLibrary.DocumentTemplateUrl != text && file.Exists)
			{
				sPDocumentLibrary.DocumentTemplateUrl = text;
				sPDocumentLibrary.Update();
			}
		}
	}

	private void UpdateOnList()
	{
		CheckListForContentTypeSupport(m_list, isMigration: false);
		SPWeb web = m_list.Lists.Web;
		SPRequest request = web.Request;
		SaveXml(out var strXml);
		CheckDoclibDocTemplate();
		AppendSqlToUpdateEventReceivers();
		StringBuilder stringBuilder = new StringBuilder(m_strSqlPrefix);
		foreach (SPContentType item in m_rg)
		{
			item.AppendRenameProc(stringBuilder);
		}
		request.SetListContentTypes(web.Url, m_list.InternalName, strXml, stringBuilder.ToString(), m_strSqlSuffix);
		m_strSqlPrefix = string.Empty;
		m_strSqlSuffix = string.Empty;
		m_list.DirtyProps();
		m_verList = m_list.Version;
	}

	private void AppendSqlToUpdateEventReceivers()
	{
		for (int i = 0; i < Count; i++)
		{
			SPContentType sPContentType = this[i];
			if (sPContentType.EventReceiversChanged)
			{
				m_strSqlSuffix += sPContentType.GetEventReceivers().GetSqlToDeleteEventReceiversFromList(m_list, sPContentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
				m_strSqlSuffix += sPContentType.GetEventReceivers().GetSqlToAddEventReceiversToList(m_list, sPContentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
			}
		}
	}

	private void UpdateThroughXmlDocument(bool isMigration)
	{
		CheckListForContentTypeSupport(m_list, isMigration);
		if (ConvertToXmlDocument())
		{
			SPWeb web = m_list.Lists.Web;
			SPRequest request = web.Request;
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			m_xdoc.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			CheckDoclibDocTemplate();
			request.SetListContentTypes(web.Url, m_list.InternalName, stringBuilder.ToString(), m_strSqlPrefix, m_strSqlSuffix);
			m_list.DirtyProps();
			m_rg = null;
			m_htName = null;
			m_dictId = null;
			m_xdoc = null;
			m_verList = m_list.Version;
		}
	}

	private bool ConvertToXmlDocument()
	{
		if (m_xdoc == null)
		{
			if (m_strXml.Length == 0)
			{
				m_strXml = "<ContentTypes/>";
			}
			m_xdoc = new XmlDocument();
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_strXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			m_xdoc.Load(xmlTextReader);
		}
		return m_xdoc != null;
	}

	internal void RefreshListVersion()
	{
		if (m_list != null)
		{
			m_verList = m_list.Version;
		}
	}

	internal void UpdateContentType(SPContentType ct, bool force)
	{
		if (ReadOnly && !force)
		{
			throw new SPException(SPResource.GetString("CannotUpdateContentType"));
		}
		if (m_list != null && m_verList < m_list.Version)
		{
			throw new SPException(SPResource.GetString("UpdatedConcurrencyException"));
		}
		XmlElement xmlElement = null;
		XmlElement xmlElement2 = null;
		XmlElement xmlElement3 = null;
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		ct.Save(xmlTextWriter);
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		if (ConvertToXmlDocument())
		{
			xmlElement = m_xdoc.DocumentElement;
			foreach (XmlNode childNode in xmlElement.ChildNodes)
			{
				if (childNode is XmlElement)
				{
					XmlElement xmlElement4 = childNode as XmlElement;
					if (xmlElement4.LocalName == "ContentType" && xmlElement4.Attributes["ID"].Value == ct.Id.ToString())
					{
						xmlElement2 = xmlElement4;
						break;
					}
				}
			}
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		xmlElement3 = m_xdoc.ReadNode(xmlTextReader) as XmlElement;
		if (xmlElement2 == null)
		{
			xmlElement.AppendChild(xmlElement3);
		}
		else
		{
			xmlElement.ReplaceChild(xmlElement3, xmlElement2);
		}
		StringBuilder stringBuilder2 = new StringBuilder(512);
		ct.AppendRenameProc(stringBuilder2);
		m_strSqlPrefix = stringBuilder2.ToString();
		UpdateThroughXmlDocument(force);
	}

	internal void FetchDerivedContentTypes(SPWeb web, SqlDataReader rdr)
	{
		m_web = web;
		m_bAll = true;
		FillCollection(web.Request, rdr, openWeb: true);
		m_bDirty = false;
	}

	private void FillCollection(SPRequest req, SqlDataReader rdr, bool openWeb)
	{
		SPSite site = m_web.Site;
		Dictionary<string, SPWeb> dictionary = new Dictionary<string, SPWeb>();
		while (rdr.Read())
		{
			SPContentTypeId id = new SPContentTypeId(rdr[0] as byte[]);
			SPContentType sPContentType = new SPContentType(id);
			string text = rdr[1] as string;
			string text2 = null;
			if (rdr.IsDBNull(2))
			{
				try
				{
					text2 = req.GetGlobalContentTypeXml(m_web.ServerRelativeUrl, 1, 0u, id.ToByteArray());
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(929456484u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Unable to locate the xml-definition for CType with SPContentTypeId '{0}', exception: {1}", new object[2]
					{
						id.ToString(),
						ex.ToString()
					}));
					continue;
				}
			}
			else
			{
				text2 = rdr[2] as string;
			}
			if (text2 == null || text2.Length == 0)
			{
				continue;
			}
			if (!openWeb || text == Microsoft.SharePoint.Utilities.SPUtility.ServerRelativeUrlForStore(m_web.ServerRelativeUrl))
			{
				sPContentType.Web = m_web;
			}
			else
			{
				SPWeb value = null;
				dictionary.TryGetValue(text, out value);
				if (value == null)
				{
					sPContentType.Web = site.OpenWeb("/" + text);
					sPContentType.WebNeedClosing = true;
					dictionary[text] = sPContentType.Web;
				}
				else
				{
					sPContentType.Web = value;
				}
			}
			sPContentType.Collection = this;
			sPContentType.SchemaXmlWithResourceTokens = text2;
			SPContentType.SplitSchema(text2, out var strXmlCt, out var strXmlFlnks);
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader((strXmlCt == null) ? text2 : strXmlCt));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			try
			{
				xmlTextReader.MoveToContent();
				sPContentType.LoadWithFieldLinks(xmlTextReader, strXmlFlnks, bSyncUpVersion: true);
				sPContentType.NextChildByte = (byte)rdr[3];
				sPContentType.SetVersion(rdr.GetInt32(4));
				if (ReadOnly)
				{
					sPContentType.SetScope(SPResourcePath.FromDecodedUrl(text));
				}
				if (!rdr.IsDBNull(5))
				{
					sPContentType.FixFolder(SPResourcePath.FromDecodedUrl(rdr.GetString(5)));
				}
				sPContentType.SolutionId = (rdr.IsDBNull(6) ? Guid.Empty : rdr.GetGuid(6));
				m_htName[sPContentType.NameLocalized] = sPContentType;
				m_rg.Add(sPContentType);
				m_dictId[sPContentType.Id] = sPContentType;
			}
			catch
			{
			}
		}
	}

	private void FetchCollection()
	{
		FetchCollection(null);
	}

	private void FetchCollection(IList<Exception> exceptions)
	{
		if (m_rg != null)
		{
			return;
		}
		SPWeb sPWeb = ((m_web != null) ? m_web : m_list.Lists.Web);
		SPRequest request = sPWeb.Request;
		m_rg = new List<SPContentType>();
		m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		m_dictId = new Hashtable();
		if (m_list != null)
		{
			SPStringCallback sPStringCallback = new SPStringCallback();
			request.GetListContentTypes(sPWeb.Url, m_list.InternalName, (ISPDataCallback)(object)sPStringCallback);
			string stringResult = sPStringCallback.StringResult;
			LoadXml(stringResult, sPWeb, m_list, exceptions);
			if (m_rg.Count == 0 && !m_bEmpty)
			{
				m_xdoc = null;
				SPContentType sPContentType = SPContentType.BuildDefaultContentType(sPWeb, m_list, this);
				m_rg.Add(sPContentType);
				m_htName[sPContentType.NameLocalized] = sPContentType;
				m_dictId[sPContentType.Id] = sPContentType;
			}
			return;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, sPWeb))
		{
			sPWeb.CheckAccessContentTypesPermission(update: false);
			SPSite site = sPWeb.Site;
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand sPSqlCommand = new SPSqlCommand())
			{
				if (m_bAll)
				{
					sPSqlCommand.SetStoredProcedure("proc_ListContentTypesInWebRecursive");
				}
				else
				{
					sPSqlCommand.SetStoredProcedure("proc_ListContentTypesInWeb");
				}
				sPSqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
				sPSqlCommand.Parameters.AddWithValue("@Class", (byte)1);
				sPSqlCommand.Parameters.AddWithValue("@Scope", sPWeb.StoreRelativeUrl);
				using SqlDataReader rdr = sqlSession.ExecuteReader(sPSqlCommand);
				FillCollection(request, rdr, m_bAll);
			}
			m_bDirty = false;
			if (SPManager.PeekIsUpgradeRunning())
			{
				try
				{
					CheckConsistency(bCheckIds: false, bCheckNames: true);
					return;
				}
				catch
				{
					m_bNamesInvalid = true;
					return;
				}
			}
		}
	}

	private void LoadXml(string strXml, SPWeb web, SPList list, IList<Exception> exceptions)
	{
		m_strXml = strXml;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		xmlTextReader.Read();
		while (xmlTextReader.LocalName == "ContentType")
		{
			string strFlnks = null;
			string strXmlCt = null;
			if (xmlTextReader.LineNumber == 1)
			{
				SPContentType.ExtractFieldLinks(strXml, bNeedXmlCt: false, xmlTextReader.LinePosition - 1, out strXmlCt, out strFlnks);
			}
			if (xmlTextReader.MoveToAttribute("ID"))
			{
				SPContentTypeId id = new SPContentTypeId(xmlTextReader.Value);
				SPContentType sPContentType = new SPContentType(id);
				sPContentType.Collection = this;
				xmlTextReader.MoveToElement();
				sPContentType.Web = web;
				sPContentType.List = list;
				sPContentType.LoadWithFieldLinks(xmlTextReader, strFlnks, bSyncUpVersion: true);
				AddCore(sPContentType, exceptions);
			}
			xmlTextReader.Read();
		}
		m_bDirty = false;
	}

	private void SaveXml(out string strXml)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement("ContentTypes");
		if (m_rg != null)
		{
			foreach (SPContentType item in m_rg)
			{
				item.Save(xmlTextWriter);
			}
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		strXml = stringBuilder.ToString();
		m_strXml = strXml;
		m_bDirty = false;
	}

	public SPContentTypeId BestMatch(SPContentTypeId contentTypeId)
	{
		FetchCollection();
		if (m_dictId.Contains(contentTypeId))
		{
			return contentTypeId;
		}
		return SPContentTypeId.BestMatch(contentTypeId, m_dictId.Keys);
	}

	internal bool ContainsDescendantOf(SPContentTypeId contentTypeId)
	{
		FetchCollection();
		if (m_dictId.Contains(contentTypeId))
		{
			return true;
		}
		foreach (SPContentTypeId key in m_dictId.Keys)
		{
			if (key.IsChildOf(contentTypeId))
			{
				return true;
			}
		}
		return false;
	}

	internal bool ContainsImmediateChildOf(SPContentTypeId contentTypeId)
	{
		FetchCollection();
		foreach (SPContentTypeId key in m_dictId.Keys)
		{
			if (key.Parent == contentTypeId)
			{
				return true;
			}
		}
		return false;
	}

	internal void WriteProfileChangeAuditEvent(string strEventData)
	{
		SPAudit sPAudit = ((m_list != null) ? m_list.Audit : m_web.Audit);
		SPAuditMaskType effectiveAuditMask = sPAudit.EffectiveAuditMask;
		if ((effectiveAuditMask & SPAuditMaskType.ProfileChange) != SPAuditMaskType.None)
		{
			sPAudit.WriteAuditEventUnlimitedData(SPAuditEventType.ProfileChange, null, strEventData);
		}
	}
}
