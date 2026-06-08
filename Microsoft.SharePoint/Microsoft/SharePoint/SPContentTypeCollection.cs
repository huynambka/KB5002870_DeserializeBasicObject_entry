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

namespace Microsoft.SharePoint
{
	// Token: 0x0200130A RID: 4874
	[SubsetCallableType]
	[ClientCallableType(Name = "ContentTypeCollection", ServerTypeId = "{653e9412-6245-4a3f-829b-cfdbf7fd86a5}", CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", CollectionChildItemType = typeof(SPContentType), SampleUrl = "{apiroot}/web/lists({listid})/contenttypes")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPContentTypeCollection : SPBaseCollection
	{
		// Token: 0x0600C1D3 RID: 49619 RVA: 0x004E5FE8 File Offset: 0x004E41E8
		internal SPContentTypeCollection()
		{
			this.m_rg = new List<SPContentType>();
			this.m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
			this.m_dictId = new Hashtable();
		}

		// Token: 0x0600C1D4 RID: 49620 RVA: 0x004E6048 File Offset: 0x004E4248
		internal SPContentTypeCollection(SPList list)
		{
			this.SPContentTypeCollectionCore(list, null);
		}

		// Token: 0x0600C1D5 RID: 49621 RVA: 0x004E6079 File Offset: 0x004E4279
		internal SPContentTypeCollection(SPList list, IList<Exception> exceptions)
		{
			this.SPContentTypeCollectionCore(list, exceptions);
		}

		// Token: 0x0600C1D6 RID: 49622 RVA: 0x004E60AA File Offset: 0x004E42AA
		private void SPContentTypeCollectionCore(SPList list, IList<Exception> exceptions)
		{
			this.m_list = list;
			this.m_verList = list.Version;
			this.m_web = this.m_list.Lists.Web;
			this.FetchCollection(exceptions);
		}

		// Token: 0x0600C1D7 RID: 49623 RVA: 0x004E60DC File Offset: 0x004E42DC
		internal SPContentTypeCollection(SPWeb web, bool bAll)
		{
			this.m_web = web;
			this.m_bAll = bAll;
			this.FetchCollection();
		}

		// Token: 0x17003A01 RID: 14849
		// (get) Token: 0x0600C1D8 RID: 49624 RVA: 0x004E6119 File Offset: 0x004E4319
		internal bool ReadOnly
		{
			get
			{
				return this.m_bAll || (this.m_list != null && !this.m_list.AllowContentTypes);
			}
		}

		// Token: 0x17003A02 RID: 14850
		// (get) Token: 0x0600C1D9 RID: 49625 RVA: 0x004E613D File Offset: 0x004E433D
		internal override bool IsDirty
		{
			get
			{
				return this.m_bDirty;
			}
		}

		// Token: 0x17003A03 RID: 14851
		// (get) Token: 0x0600C1DA RID: 49626 RVA: 0x004E6145 File Offset: 0x004E4345
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.FetchCollection();
				return this.m_rg.Count;
			}
		}

		// Token: 0x0600C1DB RID: 49627 RVA: 0x004E6158 File Offset: 0x004E4358
		internal override object ItemAtIndex(int iIndex)
		{
			this.FetchCollection();
			return this.m_rg[iIndex];
		}

		// Token: 0x0600C1DC RID: 49628 RVA: 0x004E616C File Offset: 0x004E436C
		internal override void Undirty()
		{
			this.m_bDirty = false;
		}

		// Token: 0x17003A04 RID: 14852
		public SPContentType this[int index]
		{
			get
			{
				this.FetchCollection();
				return this.m_rg[index];
			}
		}

		// Token: 0x17003A05 RID: 14853
		public SPContentType this[string name]
		{
			get
			{
				this.FetchCollection();
				return this.m_htName[name] as SPContentType;
			}
		}

		// Token: 0x17003A06 RID: 14854
		public SPContentType this[SPContentTypeId id]
		{
			get
			{
				this.FetchCollection();
				return this.m_dictId[id] as SPContentType;
			}
		}

		// Token: 0x0600C1E0 RID: 49632 RVA: 0x004E61C0 File Offset: 0x004E43C0
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPContentType GetById([ClientCallableConstraint(FixedId = "regex1", Type = ClientCallableConstraintType.RegularExpression, Value = "0x(([1-9a-fA-F][0-9a-fA-F])|(0[1-9a-fA-F]))*(00([0-9a-fA-F][0-9a-fA-F]){16})*")] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string contentTypeId)
		{
			SPContentTypeId spcontentTypeId = new SPContentTypeId(contentTypeId);
			return this[spcontentTypeId];
		}

		// Token: 0x0600C1E1 RID: 49633 RVA: 0x004E61DC File Offset: 0x004E43DC
		private void DeriveContentType(SPContentType ct, out SPContentType ctNew)
		{
			ct.DeriveContentType(this, out ctNew);
		}

		// Token: 0x0600C1E2 RID: 49634 RVA: 0x004E61E6 File Offset: 0x004E43E6
		internal void AddCore(SPContentType contentType)
		{
			this.AddCore(contentType, null);
		}

		// Token: 0x0600C1E3 RID: 49635 RVA: 0x004E61F0 File Offset: 0x004E43F0
		internal void AddCore(SPContentType contentType, IList<Exception> exceptions)
		{
			int num = -1;
			try
			{
				if (this.m_list != null && this.m_rg.Count > 0 && this.m_rg[0].Id.IsNonDiscussionFolder && (SPKillSwitch.IsActivated(SPContentTypeCollection.s_guidPreserveFolderOrder, "3/14/2018", "SNAP_PreserveFolderOrder") || !contentType.Id.IsNonDiscussionFolder))
				{
					this.m_rg.Insert(0, contentType);
					num = 0;
				}
				else
				{
					this.m_rg.Add(contentType);
					num = this.m_rg.Count - 1;
				}
				this.m_htName[contentType.Name] = contentType;
				this.m_dictId[contentType.Id] = contentType;
				this.m_bEmpty = false;
			}
			catch (Exception ex)
			{
				if (exceptions == null)
				{
					throw;
				}
				exceptions.Add(ex);
				if (num >= 0)
				{
					try
					{
						this.m_rg.RemoveAt(num);
					}
					catch (Exception ex2)
					{
						exceptions.Add(ex2);
					}
				}
			}
		}

		// Token: 0x0600C1E4 RID: 49636 RVA: 0x004E62FC File Offset: 0x004E44FC
		internal void Rename(SPContentType contentType, string old, string @new)
		{
			if (this.m_htName[old] == contentType)
			{
				this.m_htName.Remove(old);
				this.m_htName[@new] = contentType;
			}
		}

		// Token: 0x0600C1E5 RID: 49637 RVA: 0x004E6328 File Offset: 0x004E4528
		private SPContentTypeId AddContentTypeToList(SPContentType contentType)
		{
			SPContentTypeId spcontentTypeId = contentType.Id;
			if (this.Web != null && SPContentTypeManager.ContentTypesAndFieldActivationPending(this.Web.Site))
			{
				SPContentTypeManager.TestParentContentTypeDeployment(spcontentTypeId, this.Web.Site, null);
			}
			if (this.m_list.BaseType == SPBaseType.DocumentLibrary && SPBuiltInContentTypeId.Discussion.IsParentOf(spcontentTypeId))
			{
				throw new SPException(SPResource.GetString("ContentTypeTemplateNotAllowedOnList", new object[0]));
			}
			if (contentType.List == this.m_list || contentType.Web == null)
			{
				if (spcontentTypeId.Parent != SPContentTypeId.Root)
				{
					foreach (object obj in this.m_dictId.Keys)
					{
						SPContentTypeId spcontentTypeId2 = (SPContentTypeId)obj;
						if (spcontentTypeId2.Parent.Length > 1 && spcontentTypeId2.Parent == spcontentTypeId.Parent)
						{
							throw new SPException(SPResource.GetString("ContentTypeTemplateAlreadyInUse", new object[0]));
						}
					}
				}
				this.AddCore(contentType);
				contentType.Collection = this;
				if (contentType.List != this.m_list)
				{
					contentType.List = this.m_list;
				}
				if (contentType.Web != this.m_list.ParentWeb)
				{
					contentType.Web = this.m_list.ParentWeb;
				}
				contentType.ProvisionFieldsOnList();
				contentType.EnsureInheritance();
			}
			else
			{
				foreach (object obj2 in this.m_dictId.Keys)
				{
					if (((SPContentTypeId)obj2).Parent == spcontentTypeId)
					{
						throw new SPException(SPResource.GetString("ContentTypeTemplateAlreadyInUse", new object[0]));
					}
				}
				SPContentType spcontentType = null;
				this.DeriveContentType(contentType, out spcontentType);
				spcontentTypeId = spcontentType.Id;
			}
			StringBuilder stringBuilder = new StringBuilder(512);
			SPWeb parentWeb = this.m_list.ParentWeb;
			SPSite site = parentWeb.Site;
			stringBuilder.AppendFormat("EXEC proc_MapContentTypeToList '{0}', '{1}', '{2}', {3}, {4};", new object[]
			{
				site.ID.ToString("D"),
				parentWeb.ID.ToString("D"),
				this.m_list.ID.ToString("D"),
				spcontentTypeId.ToString(),
				1.ToString(SPCodeReader.FormatProvider)
			});
			this.m_strSqlPrefix = string.Empty;
			this.m_strSqlSuffix = stringBuilder.ToString();
			this.m_strSqlSuffix += contentType.GetEventReceivers().GetSqlToAddEventReceiversToList(this.m_list, spcontentTypeId.ToByteArray(), contentType.SolutionId, SPEventReceiverSource.ContentType);
			SPDocumentLibrary spdocumentLibrary = this.List as SPDocumentLibrary;
			if (spdocumentLibrary != null && !spcontentTypeId.IsFolder && string.IsNullOrEmpty(contentType.DocumentTemplateString) && !string.IsNullOrEmpty(spdocumentLibrary.DocumentTemplateUrl) && !contentType.Sealed)
			{
				SPFile file = spdocumentLibrary.ParentWeb.GetFile(spdocumentLibrary.DocumentTemplateUrl);
				if (file.Exists)
				{
					SPContentType spcontentType2 = this[spcontentTypeId];
					bool readOnly = spcontentType2.ReadOnly;
					file.CopyToFormsDir(spcontentType2.ResourceFolder.ServerRelativeUrl + "/" + file.Name, false);
					spcontentType2.DocumentTemplate = file.Name;
					if (readOnly)
					{
						spcontentType2.ReadOnly = false;
					}
					this.m_verList = this.List.Version;
					spcontentType2.Update();
					if (readOnly)
					{
						this.m_verList = this.List.Version;
						spcontentType2.ReadOnly = true;
						spcontentType2.Update();
					}
				}
			}
			this.WriteProfileChangeAuditEvent(contentType.SchemaXml);
			return spcontentTypeId;
		}

		// Token: 0x0600C1E6 RID: 49638 RVA: 0x004E6734 File Offset: 0x004E4934
		private SPContentTypeId AddContentTypeToWeb(SPContentType contentType, bool setNextChildByte)
		{
			this.m_web.CheckAccessContentTypesPermission(true);
			if (contentType.Web == null || this.Web.ServerRelativeUrl != contentType.Web.ServerRelativeUrl)
			{
				throw new SPException(SPResource.GetString("ContentTypeOutOfScope", new object[0]));
			}
			if (this.Web != null && SPContentTypeManager.ContentTypesAndFieldActivationPending(this.Web.Site))
			{
				SPContentTypeManager.TestParentContentTypeDeployment(contentType.Id, this.Web.Site, null);
			}
			contentType.Collection = this;
			contentType.Web = this.m_web;
			SPContentType parent = contentType.Parent;
			contentType.EnsureInheritance();
			SPSite site = this.m_web.Site;
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure("proc_AddContentTypeToScope");
				spsqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
				spsqlCommand.Parameters.AddWithValue("@Class", 1);
				spsqlCommand.Parameters.AddWithValue("@ContentTypeId", contentType.Id.ToByteArray());
				spsqlCommand.Parameters.AddWithValue("@Scope", this.m_web.StoreRelativeUrl);
				if (Guid.Empty != contentType.FeatureId)
				{
					spsqlCommand.Parameters.AddWithValue("@FeatureId", contentType.FeatureId);
				}
				if (contentType.SolutionId != Guid.Empty)
				{
					spsqlCommand.Parameters.AddWithValue("@SolutionId", contentType.SolutionId);
				}
				if (setNextChildByte && contentType.NextChildByte >= 0)
				{
					spsqlCommand.Parameters.AddWithValue("@NextChildByte", contentType.NextChildByte);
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
				spsqlCommand.Parameters.Add(sqlParameter);
				if (parent != null)
				{
					spsqlCommand.Parameters.AddWithValue("@ParentContentTypeId", parent.Id.ToByteArray());
					spsqlCommand.Parameters.AddWithValue("@ParentScopeIn", parent.Scope.Substring(1));
				}
				spsqlCommand.Parameters.AddWithValue("@ResourceDir", contentType.ResourceFolder.Name);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int num = (int)spsqlCommand.Parameters[0].Value;
				if (num != 0)
				{
					this.m_web.Request.ThrowError(num);
				}
			}
			this.WriteProfileChangeAuditEvent(contentType.SchemaXml);
			using (SPSqlCommand spsqlCommand2 = new SPSqlCommand())
			{
				spsqlCommand2.SetQuery(contentType.FieldLinks.SqlMapFieldsToContentType(contentType));
				spsqlCommand2.CommandTimeout = 0;
				sqlSession.ExecuteNonQuery(spsqlCommand2);
			}
			return contentType.Id;
		}

		// Token: 0x0600C1E7 RID: 49639 RVA: 0x004E6A94 File Offset: 0x004E4C94
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "A ContentType with the same name exists.", ErrorCode = 183)]
		[ClientCallableMethod(ReturnObjectIdentity = true, Name = "AddExistingContentType", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
		public SPContentType Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentType contentType)
		{
			return this.Add(contentType, true);
		}

		// Token: 0x0600C1E8 RID: 49640 RVA: 0x004E6AA0 File Offset: 0x004E4CA0
		[ClientCallableMethod(ReturnObjectIdentity = true, Name = "AddAvailableContentType", ClientLibraryTargets = ClientLibraryTargets.RESTful, AddReturnValueToCollection = true)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "A ContentType with the same name exists.", ErrorCode = 183)]
		internal SPContentType Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string contentTypeId)
		{
			if (string.IsNullOrEmpty(contentTypeId))
			{
				throw new ArgumentNullException("contentTypeId");
			}
			SPContentTypeId spcontentTypeId = new SPContentTypeId(contentTypeId);
			SPContentType spcontentType = null;
			SPContentType spcontentType2 = (SPContentType)this.m_dictId[spcontentTypeId];
			if (spcontentType2 != null && this.Exists(spcontentType2, true, out spcontentType))
			{
				ULS.SendTraceTag(2408524U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type. New content type Name:{0}; ID:{1}; Found content type name:{2}, ID:{3}, ParentID:{4}.", new object[]
				{
					spcontentType2.Name,
					spcontentType2.Id,
					spcontentType.Name,
					spcontentType.Id,
					spcontentType.Id.Parent
				}));
				throw new SPException(SPResource.GetString("DuplicateContentType", new object[] { spcontentType2.Name }), 183);
			}
			spcontentType = this.m_web.AvailableContentTypes[spcontentTypeId];
			if (spcontentType == null)
			{
				throw new SPException(SPResource.GetString("ContentTypeIdNotFound", new object[] { contentTypeId }));
			}
			return this.Add(spcontentType);
		}

		// Token: 0x0600C1E9 RID: 49641 RVA: 0x004E6BC7 File Offset: 0x004E4DC7
		internal SPContentType Add(SPContentType contentType, bool updateResourceFileProperty)
		{
			return this.AddContentType(contentType, updateResourceFileProperty, true, false);
		}

		// Token: 0x0600C1EA RID: 49642 RVA: 0x004E6BD4 File Offset: 0x004E4DD4
		internal SPContentType AddContentType(SPContentType contentType, bool updateResourceFileProperty, bool checkName, bool setNextChildByte)
		{
			SPContentType spcontentType = null;
			if (contentType.Name.Length == 0)
			{
				throw new SPException(SPResource.GetString("ContentTypeNameEmpty", new object[0]));
			}
			if (this.Exists(contentType, checkName, out spcontentType))
			{
				ULS.SendTraceTag(2408525U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type. New content type Name:{0}; ID:{1}; Found content type name:{2}, ID:{3}, ParentID:{4}.", new object[]
				{
					contentType.Name,
					contentType.Id,
					spcontentType.Name,
					spcontentType.Id,
					spcontentType.Id.Parent
				}));
				throw new SPException(SPResource.GetString("DuplicateContentType", new object[] { contentType.Name }), 183);
			}
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			SPContentTypeId spcontentTypeId;
			if (this.m_list != null)
			{
				spcontentTypeId = this.AddContentTypeToList(contentType);
			}
			else
			{
				spcontentTypeId = this.AddContentTypeToWeb(contentType, setNextChildByte);
			}
			this.m_bDirty = true;
			this.Update();
			spcontentType = this[spcontentTypeId];
			if (!contentType.NameResource.ResxBased)
			{
				spcontentType.NameResource.CopyValues(contentType.NameResource);
				spcontentType.NameResource.UpdateInternal();
			}
			if (!contentType.DescriptionResource.ResxBased)
			{
				spcontentType.DescriptionResource.CopyValues(contentType.DescriptionResource);
				spcontentType.DescriptionResource.UpdateInternal();
			}
			if (updateResourceFileProperty && this.m_list != null)
			{
				string documentTemplate = spcontentType.DocumentTemplate;
				if (!string.IsNullOrEmpty(documentTemplate) && documentTemplate.IndexOf('/') < 0)
				{
					string text = spcontentType.ResourceFolder.Url + "/" + documentTemplate;
					SPFile fileByUrlNoThrow = spcontentType.ResourceFolder.Files.GetFileByUrlNoThrow(text);
					if (fileByUrlNoThrow != null)
					{
						string text2 = fileByUrlNoThrow.Properties["ContentTypeId"] as string;
						if (!string.IsNullOrEmpty(text2))
						{
							SPContentTypeId spcontentTypeId2 = new SPContentTypeId(text2);
							if (!spcontentTypeId2.IsChildOf(contentType.Id) || !SPFarm.CheckFlag(ServerDebugFlags.DisableOfficeMain2559096Fix))
							{
								fileByUrlNoThrow.Properties["ContentTypeId"] = spcontentType.Id.ToString();
								fileByUrlNoThrow.Update();
							}
						}
					}
					else
					{
						ULS.SendTraceTag(1664643696U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unable to locate the Template file {0} for this ContentType {1}", new object[] { contentType.Name, text });
					}
				}
			}
			return spcontentType;
		}

		// Token: 0x0600C1EB RID: 49643 RVA: 0x004E6E5C File Offset: 0x004E505C
		[ClientCallableMethod(ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "A ContentType with name parameters.Name exists.", ErrorCode = 183)]
		internal SPContentType Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(FixedId = "scope", Type = ClientCallableConstraintType.Custom, Value = "The scope of its ParentContentType MUST be within the scope of the content type collection.")] SPContentTypeCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (parameters.ParentContentType != null && !string.IsNullOrEmpty(parameters.Id))
			{
				ULS.SendTraceTag(3229011U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to create a new SPContentType while specifying both the ID and the parent content type");
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "ExclusiveArgs", new object[] { "parameters.Id, parameters.ParentContentType" }));
			}
			SPContentType spcontentType;
			if (string.IsNullOrEmpty(parameters.Id))
			{
				spcontentType = new SPContentType(parameters.ParentContentType, this, parameters.Name);
			}
			else
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(parameters.Id);
				spcontentType = new SPContentType(spcontentTypeId, this, parameters.Name);
			}
			if (!string.IsNullOrEmpty(parameters.Group))
			{
				spcontentType.Group = parameters.Group;
			}
			if (!string.IsNullOrEmpty(parameters.Description))
			{
				spcontentType.Description = parameters.Description;
			}
			return this.Add(spcontentType);
		}

		// Token: 0x0600C1EC RID: 49644 RVA: 0x004E6F40 File Offset: 0x004E5140
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal SPContentType Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPContentTypeEntityData parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			SPContentType spcontentType = null;
			if (!string.IsNullOrEmpty(parameters.ParentContentTypeId))
			{
				spcontentType = this.GetById(parameters.ParentContentTypeId);
			}
			SPContentType spcontentType2 = new SPContentType(spcontentType, this, parameters.Name);
			this.Add(spcontentType2);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(spcontentType2);
				spcontentType2.Update();
			}
			return spcontentType2;
		}

		// Token: 0x0600C1ED RID: 49645 RVA: 0x004E6FA8 File Offset: 0x004E51A8
		private void DeleteFromWeb(SPContentTypeId id, string strName)
		{
			this.m_web.CheckAccessContentTypesPermission(true);
			SPSite site = this.m_web.Site;
			SqlSession sqlSession = site.SqlSession;
			if (this.Web != null && SPContentTypeManager.ContentTypesAndFieldActivationPending(this.Web.Site) && SPContentTypeManager.IsOutOfBoxContentType(id, this.Web))
			{
				SPFeatureActivationManager.ProvisionFieldsAndContentTypes(this.Web.Site);
			}
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure("proc_DeleteContentTypeInScope");
				spsqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
				spsqlCommand.Parameters.AddWithValue("@Class", 1);
				spsqlCommand.Parameters.AddWithValue("@Scope", this.m_web.StoreRelativeUrl);
				spsqlCommand.Parameters.AddWithValue("@ContentTypeId", id.ToByteArray());
				spsqlCommand.Parameters.AddWithValue("@ResWebId", this.m_web.ID);
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int num = (int)spsqlCommand.Parameters[0].Value;
				if (num == 4307)
				{
					throw new SPException(SPResource.GetString("ContentTypeInUse", new object[0]));
				}
				if (num == 6009)
				{
					throw new SPException(SPResource.GetString("ContentTypeFromFeature", new object[] { strName }));
				}
			}
		}

		// Token: 0x0600C1EE RID: 49646 RVA: 0x004E712C File Offset: 0x004E532C
		public void Delete(SPContentTypeId id)
		{
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			this.FetchCollection();
			SPContentType spcontentType = this.m_dictId[id] as SPContentType;
			if (spcontentType == null)
			{
				throw new ArgumentOutOfRangeException("id");
			}
			if (this.m_list != null && this.Count <= 1)
			{
				throw new SPException(SPResource.GetString("CannotDeleteLastContentTypeInList", new object[0]));
			}
			if (spcontentType.Sealed && this.List == null)
			{
				throw new SPContentTypeSealedException(SPResource.GetString("ContentTypeSealed", new object[] { spcontentType.NameLocalized, spcontentType.Scope }));
			}
			if (spcontentType.ReadOnly && spcontentType.ReadOnlyOld)
			{
				throw new SPContentTypeReadOnlyException(SPResource.GetString("ContentTypeReadOnly", new object[] { spcontentType.NameLocalized, spcontentType.Scope }));
			}
			this.m_htName.Remove(spcontentType.NameLocalized);
			this.m_dictId.Remove(spcontentType.Id);
			if (this.m_list != null && this.m_rg.Count >= 3 && this.m_rg[0].Id == id && this.m_rg[1].Id.IsFolder)
			{
				bool flag = false;
				for (int i = 2; i < this.m_rg.Count; i++)
				{
					if (!this.m_rg[i].Id.IsFolder)
					{
						flag = true;
						this.m_rg[0] = this.m_rg[i];
						this.m_rg.RemoveAt(i);
						break;
					}
				}
				if (!flag)
				{
					this.m_rg.RemoveAt(0);
				}
			}
			else
			{
				this.m_rg.Remove(spcontentType);
			}
			this.m_bDirty = true;
			if (this.Count == 0)
			{
				this.m_bEmpty = true;
			}
			if (this.m_list == null)
			{
				try
				{
					this.DeleteFromWeb(id, spcontentType.NameLocalized);
					goto IL_0352;
				}
				catch (SPException)
				{
					this.m_htName.Add(spcontentType.NameLocalized, spcontentType);
					this.m_dictId.Add(spcontentType.Id, spcontentType);
					this.m_rg.Add(spcontentType);
					throw;
				}
			}
			StringBuilder stringBuilder = new StringBuilder(512);
			SPSite site = this.m_list.ParentWeb.Site;
			string text = site.ID.ToString("D");
			string text2 = this.m_list.ID.ToString("D");
			string text3 = id.ToString();
			stringBuilder.AppendFormat("IF @iRet = 0 EXEC @iRet = proc_IsContentTypeInUseInList '{0}', '{1}', {2}; ", text, text2, text3);
			stringBuilder.Append("IF @iRet > 0 SET @iRet = 4307; ");
			stringBuilder.AppendFormat("IF @iRet = 0 EXEC proc_UnmapContentTypeFromList '{0}', '{1}', {2};", text, text2, text3);
			this.m_strSqlSuffix = stringBuilder.ToString();
			this.m_strSqlSuffix += spcontentType.GetEventReceivers().GetSqlToDeleteEventReceiversFromList(this.m_list, spcontentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
			this.m_strSqlSuffix += spcontentType.NameResource.GetSqlToDeleteUserResource();
			this.m_strSqlSuffix += spcontentType.DescriptionResource.GetSqlToDeleteUserResource();
			try
			{
				IL_0352:
				this.Update();
			}
			catch (SPException)
			{
				this.m_htName.Add(spcontentType.NameLocalized, spcontentType);
				this.m_dictId.Add(spcontentType.Id, spcontentType);
				this.m_rg.Add(spcontentType);
				throw;
			}
			spcontentType.DeleteFolder();
			this.WriteProfileChangeAuditEvent("<id>" + id.ToString() + "</id>");
		}

		// Token: 0x0600C1EF RID: 49647 RVA: 0x004E7510 File Offset: 0x004E5710
		private bool Exists(SPContentType ct, bool bCheckName, out SPContentType ctFound)
		{
			this.FetchCollection();
			ctFound = this.m_dictId[ct.Id] as SPContentType;
			if (ctFound == null && bCheckName)
			{
				ctFound = this.m_htName[ct.NameLocalized] as SPContentType;
			}
			if (ctFound == null && bCheckName && this.m_list == null)
			{
				ctFound = this.m_web.AvailableContentTypes[ct.NameLocalized];
			}
			return ctFound != null;
		}

		// Token: 0x0600C1F0 RID: 49648 RVA: 0x004E7590 File Offset: 0x004E5790
		private void CheckConsistency()
		{
			if (this.m_bNamesInvalid)
			{
				string text = ((this.m_web != null) ? this.m_web.Url : "N/A");
				ULS.SendTraceTag(5833422U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Ignoring duplicate content type names. Web URL:'{0}'", new object[] { text }));
			}
			this.CheckConsistency(true, !this.m_bNamesInvalid);
		}

		// Token: 0x0600C1F1 RID: 49649 RVA: 0x004E75FC File Offset: 0x004E57FC
		private void CheckConsistency(bool bCheckIds, bool bCheckNames)
		{
			int count = this.m_rg.Count;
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
			foreach (SPContentType spcontentType in this.m_rg)
			{
				if (dictionary != null)
				{
					if (dictionary.ContainsKey(spcontentType.Id))
					{
						throw new SPException(SPResource.GetString("DuplicateContentType", new object[] { spcontentType.Id.ToString() }));
					}
					dictionary.Add(spcontentType.Id, null);
				}
				if (dictionary2 != null)
				{
					string nameLocalized = spcontentType.NameLocalized;
					if (dictionary2.ContainsKey(nameLocalized))
					{
						throw new SPException(SPResource.GetString("DuplicateContentTypeName", new object[] { nameLocalized }));
					}
					dictionary2.Add(nameLocalized, null);
				}
			}
		}

		// Token: 0x0600C1F2 RID: 49650 RVA: 0x004E770C File Offset: 0x004E590C
		internal void Update()
		{
			if (this.m_rg == null)
			{
				return;
			}
			if (this.ReadOnly)
			{
				throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
			}
			this.CheckConsistency();
			if (this.m_list != null)
			{
				this.UpdateOnList();
			}
			else
			{
				this.m_web.Invalidate(SPContentTypeClass.Type);
			}
			this.m_rg = null;
			this.m_htName = null;
			this.m_dictId = null;
			this.m_xdoc = null;
		}

		// Token: 0x0600C1F3 RID: 49651 RVA: 0x004E777E File Offset: 0x004E597E
		internal void Reorder(IList<SPContentType> contentTypes)
		{
			this.Reorder(contentTypes, false, false);
		}

		// Token: 0x0600C1F4 RID: 49652 RVA: 0x004E778C File Offset: 0x004E598C
		internal void Reorder(IList<SPContentType> contentTypes, bool includeFolderTypes, bool forceOrder)
		{
			if (contentTypes == null)
			{
				throw new ArgumentNullException("contentTypes");
			}
			if (this.m_list == null)
			{
				throw new InvalidOperationException();
			}
			this.FetchCollection();
			List<SPContentType> list = new List<SPContentType>();
			if (!forceOrder)
			{
				foreach (SPContentType spcontentType in contentTypes)
				{
					if (!spcontentType.Id.IsFolder)
					{
						SPContentType spcontentType2 = this[spcontentType.Id];
						if (spcontentType2 == null)
						{
							throw new ArgumentOutOfRangeException("contentTypes");
						}
						list.Add(spcontentType2);
					}
				}
				foreach (SPContentType spcontentType3 in this.m_rg)
				{
					if (!spcontentType3.Id.IsFolder && !list.Contains(spcontentType3))
					{
						list.Add(spcontentType3);
					}
				}
				if (includeFolderTypes)
				{
					foreach (SPContentType spcontentType4 in contentTypes)
					{
						if (spcontentType4.Id.IsFolder)
						{
							SPContentType spcontentType5 = this[spcontentType4.Id];
							if (spcontentType5 == null)
							{
								throw new ArgumentOutOfRangeException("contentTypes");
							}
							if (!list.Contains(spcontentType5))
							{
								list.Add(spcontentType5);
							}
						}
					}
				}
				using (List<SPContentType>.Enumerator enumerator4 = this.m_rg.GetEnumerator())
				{
					while (enumerator4.MoveNext())
					{
						SPContentType spcontentType6 = enumerator4.Current;
						if (spcontentType6.Id.IsFolder && !list.Contains(spcontentType6))
						{
							list.Add(spcontentType6);
						}
					}
					goto IL_0217;
				}
			}
			foreach (SPContentType spcontentType7 in contentTypes)
			{
				list.Add(spcontentType7);
			}
			foreach (SPContentType spcontentType8 in this.m_rg)
			{
				if (!list.Contains(spcontentType8))
				{
					list.Add(spcontentType8);
				}
			}
			IL_0217:
			if (this.m_rg.Count != list.Count)
			{
				throw new ArgumentOutOfRangeException("contentTypes");
			}
			this.m_rg = list;
			this.Update();
		}

		// Token: 0x0600C1F5 RID: 49653 RVA: 0x004E7A28 File Offset: 0x004E5C28
		internal static void CheckListForContentTypeSupport(SPList list, bool isMigration)
		{
			if (list != null && !isMigration && list.BaseTemplate == SPListTemplateType.Survey)
			{
				throw new SPException(SPResource.GetString("ListWithoutCtEdit", new object[0]));
			}
		}

		// Token: 0x0600C1F6 RID: 49654 RVA: 0x004E7A50 File Offset: 0x004E5C50
		private void CheckDoclibDocTemplate()
		{
			if (this.m_list is SPDocumentLibrary && (!this.List.AllowContentTypes || !this.List.ContentTypesEnabled))
			{
				SPDocumentLibrary spdocumentLibrary = this.m_list as SPDocumentLibrary;
				SPContentType spcontentType = this[0];
				string documentTemplate = spcontentType.DocumentTemplate;
				if (documentTemplate != null && documentTemplate.Length > 0 && documentTemplate.IndexOf('/') < 0)
				{
					string text = spcontentType.ResourceFolder.Url + '/' + documentTemplate;
					SPFile file = this.Web.GetFile(text);
					if (spdocumentLibrary.DocumentTemplateUrl != text && file.Exists)
					{
						spdocumentLibrary.DocumentTemplateUrl = text;
						spdocumentLibrary.Update();
					}
				}
			}
		}

		// Token: 0x0600C1F7 RID: 49655 RVA: 0x004E7B04 File Offset: 0x004E5D04
		private void UpdateOnList()
		{
			SPContentTypeCollection.CheckListForContentTypeSupport(this.m_list, false);
			SPWeb web = this.m_list.Lists.Web;
			SPRequest request = web.Request;
			string text;
			this.SaveXml(out text);
			this.CheckDoclibDocTemplate();
			this.AppendSqlToUpdateEventReceivers();
			StringBuilder stringBuilder = new StringBuilder(this.m_strSqlPrefix);
			foreach (SPContentType spcontentType in this.m_rg)
			{
				spcontentType.AppendRenameProc(stringBuilder);
			}
			request.SetListContentTypes(web.Url, this.m_list.InternalName, text, stringBuilder.ToString(), this.m_strSqlSuffix);
			this.m_strSqlPrefix = string.Empty;
			this.m_strSqlSuffix = string.Empty;
			this.m_list.DirtyProps();
			this.m_verList = this.m_list.Version;
		}

		// Token: 0x0600C1F8 RID: 49656 RVA: 0x004E7BF4 File Offset: 0x004E5DF4
		private void AppendSqlToUpdateEventReceivers()
		{
			for (int i = 0; i < this.Count; i++)
			{
				SPContentType spcontentType = this[i];
				if (spcontentType.EventReceiversChanged)
				{
					this.m_strSqlSuffix += spcontentType.GetEventReceivers().GetSqlToDeleteEventReceiversFromList(this.m_list, spcontentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
					this.m_strSqlSuffix += spcontentType.GetEventReceivers().GetSqlToAddEventReceiversToList(this.m_list, spcontentType.Id.ToByteArray(), Guid.Empty, SPEventReceiverSource.ContentType);
				}
			}
		}

		// Token: 0x0600C1F9 RID: 49657 RVA: 0x004E7C94 File Offset: 0x004E5E94
		private void UpdateThroughXmlDocument(bool isMigration)
		{
			SPContentTypeCollection.CheckListForContentTypeSupport(this.m_list, isMigration);
			if (!this.ConvertToXmlDocument())
			{
				return;
			}
			SPWeb web = this.m_list.Lists.Web;
			SPRequest request = web.Request;
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			this.m_xdoc.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			this.CheckDoclibDocTemplate();
			request.SetListContentTypes(web.Url, this.m_list.InternalName, stringBuilder.ToString(), this.m_strSqlPrefix, this.m_strSqlSuffix);
			this.m_list.DirtyProps();
			this.m_rg = null;
			this.m_htName = null;
			this.m_dictId = null;
			this.m_xdoc = null;
			this.m_verList = this.m_list.Version;
		}

		// Token: 0x0600C1FA RID: 49658 RVA: 0x004E7D64 File Offset: 0x004E5F64
		private bool ConvertToXmlDocument()
		{
			if (this.m_xdoc == null)
			{
				if (this.m_strXml.Length == 0)
				{
					this.m_strXml = "<ContentTypes/>";
				}
				this.m_xdoc = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_strXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					this.m_xdoc.Load(xmlTextReader);
				}
			}
			return this.m_xdoc != null;
		}

		// Token: 0x0600C1FB RID: 49659 RVA: 0x004E7DE8 File Offset: 0x004E5FE8
		internal void RefreshListVersion()
		{
			if (this.m_list != null)
			{
				this.m_verList = this.m_list.Version;
			}
		}

		// Token: 0x0600C1FC RID: 49660 RVA: 0x004E7E04 File Offset: 0x004E6004
		internal void UpdateContentType(SPContentType ct, bool force)
		{
			if (this.ReadOnly && !force)
			{
				throw new SPException(SPResource.GetString("CannotUpdateContentType", new object[0]));
			}
			if (this.m_list != null && this.m_verList < this.m_list.Version)
			{
				throw new SPException(SPResource.GetString("UpdatedConcurrencyException", new object[0]));
			}
			XmlElement xmlElement = null;
			XmlElement xmlElement2 = null;
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			ct.Save(xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			if (this.ConvertToXmlDocument())
			{
				xmlElement = this.m_xdoc.DocumentElement;
				foreach (object obj in xmlElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement3 = xmlNode as XmlElement;
						if (xmlElement3.LocalName == "ContentType" && xmlElement3.Attributes["ID"].Value == ct.Id.ToString())
						{
							xmlElement2 = xmlElement3;
							break;
						}
					}
				}
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			XmlElement xmlElement4 = this.m_xdoc.ReadNode(xmlTextReader) as XmlElement;
			if (xmlElement2 == null)
			{
				xmlElement.AppendChild(xmlElement4);
			}
			else
			{
				xmlElement.ReplaceChild(xmlElement4, xmlElement2);
			}
			StringBuilder stringBuilder2 = new StringBuilder(512);
			ct.AppendRenameProc(stringBuilder2);
			this.m_strSqlPrefix = stringBuilder2.ToString();
			this.UpdateThroughXmlDocument(force);
		}

		// Token: 0x0600C1FD RID: 49661 RVA: 0x004E7FCC File Offset: 0x004E61CC
		internal void FetchDerivedContentTypes(SPWeb web, SqlDataReader rdr)
		{
			this.m_web = web;
			this.m_bAll = true;
			this.FillCollection(web.Request, rdr, true);
			this.m_bDirty = false;
		}

		// Token: 0x0600C1FE RID: 49662 RVA: 0x004E7FF4 File Offset: 0x004E61F4
		private void FillCollection(SPRequest req, SqlDataReader rdr, bool openWeb)
		{
			SPSite site = this.m_web.Site;
			Dictionary<string, SPWeb> dictionary = new Dictionary<string, SPWeb>();
			while (rdr.Read())
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(rdr[0] as byte[]);
				SPContentType spcontentType = new SPContentType(spcontentTypeId);
				string text = rdr[1] as string;
				string text2 = null;
				if (rdr.IsDBNull(2))
				{
					try
					{
						text2 = req.GetGlobalContentTypeXml(this.m_web.ServerRelativeUrl, 1, 0U, spcontentTypeId.ToByteArray());
						goto IL_00D7;
					}
					catch (SPException ex)
					{
						ULS.SendTraceTag(929456484U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Unable to locate the xml-definition for CType with SPContentTypeId '{0}', exception: {1}", new object[]
						{
							spcontentTypeId.ToString(),
							ex.ToString()
						}) });
						continue;
					}
					goto IL_00C9;
				}
				goto IL_00C9;
				IL_00D7:
				if (text2 != null && text2.Length != 0)
				{
					if (!openWeb || text == Microsoft.SharePoint.Utilities.SPUtility.ServerRelativeUrlForStore(this.m_web.ServerRelativeUrl))
					{
						spcontentType.Web = this.m_web;
					}
					else
					{
						SPWeb spweb = null;
						dictionary.TryGetValue(text, out spweb);
						if (spweb == null)
						{
							spcontentType.Web = site.OpenWeb("/" + text);
							spcontentType.WebNeedClosing = true;
							dictionary[text] = spcontentType.Web;
						}
						else
						{
							spcontentType.Web = spweb;
						}
					}
					spcontentType.Collection = this;
					spcontentType.SchemaXmlWithResourceTokens = text2;
					string text3;
					string text4;
					SPContentType.SplitSchema(text2, out text3, out text4);
					XmlTextReader xmlTextReader = new XmlTextReader(new StringReader((text3 == null) ? text2 : text3));
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					try
					{
						xmlTextReader.MoveToContent();
						spcontentType.LoadWithFieldLinks(xmlTextReader, text4, true);
						spcontentType.NextChildByte = (byte)rdr[3];
						spcontentType.SetVersion(rdr.GetInt32(4));
						if (this.ReadOnly)
						{
							spcontentType.SetScope(SPResourcePath.FromDecodedUrl(text));
						}
						if (!rdr.IsDBNull(5))
						{
							spcontentType.FixFolder(SPResourcePath.FromDecodedUrl(rdr.GetString(5)));
						}
						spcontentType.SolutionId = (rdr.IsDBNull(6) ? Guid.Empty : rdr.GetGuid(6));
						this.m_htName[spcontentType.NameLocalized] = spcontentType;
						this.m_rg.Add(spcontentType);
						this.m_dictId[spcontentType.Id] = spcontentType;
					}
					catch
					{
					}
					continue;
				}
				continue;
				IL_00C9:
				text2 = rdr[2] as string;
				goto IL_00D7;
			}
		}

		// Token: 0x0600C1FF RID: 49663 RVA: 0x004E8278 File Offset: 0x004E6478
		private void FetchCollection()
		{
			this.FetchCollection(null);
		}

		// Token: 0x0600C200 RID: 49664 RVA: 0x004E8284 File Offset: 0x004E6484
		private void FetchCollection(IList<Exception> exceptions)
		{
			if (this.m_rg == null)
			{
				SPWeb spweb = ((this.m_web != null) ? this.m_web : this.m_list.Lists.Web);
				SPRequest request = spweb.Request;
				this.m_rg = new List<SPContentType>();
				this.m_htName = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
				this.m_dictId = new Hashtable();
				if (this.m_list != null)
				{
					SPStringCallback spstringCallback = new SPStringCallback();
					request.GetListContentTypes(spweb.Url, this.m_list.InternalName, spstringCallback);
					string stringResult = spstringCallback.StringResult;
					this.LoadXml(stringResult, spweb, this.m_list, exceptions);
					if (this.m_rg.Count == 0 && !this.m_bEmpty)
					{
						this.m_xdoc = null;
						SPContentType spcontentType = SPContentType.BuildDefaultContentType(spweb, this.m_list, this);
						this.m_rg.Add(spcontentType);
						this.m_htName[spcontentType.NameLocalized] = spcontentType;
						this.m_dictId[spcontentType.Id] = spcontentType;
						return;
					}
				}
				else
				{
					using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, spweb))
					{
						spweb.CheckAccessContentTypesPermission(false);
						SPSite site = spweb.Site;
						SqlSession sqlSession = site.SqlSession;
						using (SPSqlCommand spsqlCommand = new SPSqlCommand())
						{
							if (this.m_bAll)
							{
								spsqlCommand.SetStoredProcedure("proc_ListContentTypesInWebRecursive");
							}
							else
							{
								spsqlCommand.SetStoredProcedure("proc_ListContentTypesInWeb");
							}
							spsqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
							spsqlCommand.Parameters.AddWithValue("@Class", 1);
							spsqlCommand.Parameters.AddWithValue("@Scope", spweb.StoreRelativeUrl);
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
							{
								this.FillCollection(request, sqlDataReader, this.m_bAll);
							}
						}
						this.m_bDirty = false;
						if (SPManager.PeekIsUpgradeRunning())
						{
							try
							{
								this.CheckConsistency(false, true);
							}
							catch
							{
								this.m_bNamesInvalid = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600C201 RID: 49665 RVA: 0x004E84D4 File Offset: 0x004E66D4
		private void LoadXml(string strXml, SPWeb web, SPList list, IList<Exception> exceptions)
		{
			this.m_strXml = strXml;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strXml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			xmlTextReader.Read();
			while (xmlTextReader.LocalName == "ContentType")
			{
				string text = null;
				string text2 = null;
				if (xmlTextReader.LineNumber == 1)
				{
					SPContentType.ExtractFieldLinks(strXml, false, xmlTextReader.LinePosition - 1, out text2, out text);
				}
				if (xmlTextReader.MoveToAttribute("ID"))
				{
					SPContentTypeId spcontentTypeId = new SPContentTypeId(xmlTextReader.Value);
					SPContentType spcontentType = new SPContentType(spcontentTypeId);
					spcontentType.Collection = this;
					xmlTextReader.MoveToElement();
					spcontentType.Web = web;
					spcontentType.List = list;
					spcontentType.LoadWithFieldLinks(xmlTextReader, text, true);
					this.AddCore(spcontentType, exceptions);
				}
				xmlTextReader.Read();
			}
			this.m_bDirty = false;
		}

		// Token: 0x0600C202 RID: 49666 RVA: 0x004E85A4 File Offset: 0x004E67A4
		private void SaveXml(out string strXml)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("ContentTypes");
			if (this.m_rg != null)
			{
				foreach (SPContentType spcontentType in this.m_rg)
				{
					spcontentType.Save(xmlTextWriter);
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			strXml = stringBuilder.ToString();
			this.m_strXml = strXml;
			this.m_bDirty = false;
		}

		// Token: 0x17003A07 RID: 14855
		// (get) Token: 0x0600C203 RID: 49667 RVA: 0x004E864C File Offset: 0x004E684C
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17003A08 RID: 14856
		// (get) Token: 0x0600C204 RID: 49668 RVA: 0x004E8654 File Offset: 0x004E6854
		internal SPList List
		{
			get
			{
				return this.m_list;
			}
		}

		// Token: 0x0600C205 RID: 49669 RVA: 0x004E865C File Offset: 0x004E685C
		public SPContentTypeId BestMatch(SPContentTypeId contentTypeId)
		{
			this.FetchCollection();
			if (this.m_dictId.Contains(contentTypeId))
			{
				return contentTypeId;
			}
			return SPContentTypeId.BestMatch(contentTypeId, this.m_dictId.Keys);
		}

		// Token: 0x0600C206 RID: 49670 RVA: 0x004E868C File Offset: 0x004E688C
		internal bool ContainsDescendantOf(SPContentTypeId contentTypeId)
		{
			this.FetchCollection();
			if (this.m_dictId.Contains(contentTypeId))
			{
				return true;
			}
			foreach (object obj in this.m_dictId.Keys)
			{
				if (((SPContentTypeId)obj).IsChildOf(contentTypeId))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C207 RID: 49671 RVA: 0x004E8710 File Offset: 0x004E6910
		internal bool ContainsImmediateChildOf(SPContentTypeId contentTypeId)
		{
			this.FetchCollection();
			foreach (object obj in this.m_dictId.Keys)
			{
				if (((SPContentTypeId)obj).Parent == contentTypeId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C208 RID: 49672 RVA: 0x004E8784 File Offset: 0x004E6984
		internal void WriteProfileChangeAuditEvent(string strEventData)
		{
			SPAudit spaudit = ((this.m_list != null) ? this.m_list.Audit : this.m_web.Audit);
			SPAuditMaskType effectiveAuditMask = spaudit.EffectiveAuditMask;
			if ((effectiveAuditMask & SPAuditMaskType.ProfileChange) != SPAuditMaskType.None)
			{
				spaudit.WriteAuditEventUnlimitedData(SPAuditEventType.ProfileChange, null, strEventData);
			}
		}

		// Token: 0x04007203 RID: 29187
		private XmlDocument m_xdoc;

		// Token: 0x04007204 RID: 29188
		private List<SPContentType> m_rg;

		// Token: 0x04007205 RID: 29189
		private string m_strXml = string.Empty;

		// Token: 0x04007206 RID: 29190
		private Hashtable m_htName;

		// Token: 0x04007207 RID: 29191
		private Hashtable m_dictId;

		// Token: 0x04007208 RID: 29192
		private bool m_bDirty;

		// Token: 0x04007209 RID: 29193
		private bool m_bEmpty;

		// Token: 0x0400720A RID: 29194
		private SPList m_list;

		// Token: 0x0400720B RID: 29195
		private SPWeb m_web;

		// Token: 0x0400720C RID: 29196
		private bool m_bAll;

		// Token: 0x0400720D RID: 29197
		private string m_strSqlPrefix = string.Empty;

		// Token: 0x0400720E RID: 29198
		private string m_strSqlSuffix = string.Empty;

		// Token: 0x0400720F RID: 29199
		private int m_verList;

		// Token: 0x04007210 RID: 29200
		private bool m_bNamesInvalid;

		// Token: 0x04007211 RID: 29201
		private static readonly Guid s_guidPreserveFolderOrder = new Guid("4562511e-1384-4237-bcd6-befb6e8480ff");
	}
}
