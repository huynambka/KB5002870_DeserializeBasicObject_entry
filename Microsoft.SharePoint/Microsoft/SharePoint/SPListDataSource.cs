using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020014F3 RID: 5363
	[SubsetCallableType]
	[ClientCallableType(Name = "ListDataSource", ServerTypeId = "{06bfe4a5-1516-4b55-a6d7-ecbe3ff7a3c8}", ValueObject = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPListDataSource
	{
		// Token: 0x0600D9B9 RID: 55737 RVA: 0x00554D4C File Offset: 0x00552F4C
		public SPListDataSource()
		{
			this.m_dictprop = new Dictionary<string, string>();
		}

		// Token: 0x0600D9BA RID: 55738 RVA: 0x00554D5F File Offset: 0x00552F5F
		internal SPListDataSource(SPList listParent, string xml)
		{
			this.m_dictprop = new Dictionary<string, string>();
			this.FromXml(xml);
			this.m_listParent = listParent;
		}

		// Token: 0x170042F9 RID: 17145
		// (get) Token: 0x0600D9BB RID: 55739 RVA: 0x00554D80 File Offset: 0x00552F80
		[ClientCallable(Name = "Properties")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(FixedId = "a", Type = ClientCallableConstraintType.Custom, Value = "It MUST have LobSystemInstance, EntityNamespace, Entity and SpecificFinder properties and their values.")]
		internal Dictionary<string, string> Properties_Client
		{
			get
			{
				return this.m_dictprop;
			}
		}

		// Token: 0x170042FA RID: 17146
		// (get) Token: 0x0600D9BC RID: 55740 RVA: 0x00554D88 File Offset: 0x00552F88
		internal static Dictionary<string, bool> PropertyWhiteList
		{
			get
			{
				SPListDataSource.EnsurePropertyWhiteListDict();
				return SPListDataSource.s_dictpropWhiteList;
			}
		}

		// Token: 0x170042FB RID: 17147
		// (get) Token: 0x0600D9BD RID: 55741 RVA: 0x00554D94 File Offset: 0x00552F94
		internal string MetadataCatalogFileName
		{
			get
			{
				if (!this.UsesFileBackedMetadataCatalog)
				{
					return null;
				}
				return this.m_dictprop["MetadataCatalogFileName"];
			}
		}

		// Token: 0x170042FC RID: 17148
		// (get) Token: 0x0600D9BE RID: 55742 RVA: 0x00554DB0 File Offset: 0x00552FB0
		internal bool UsesFileBackedMetadataCatalog
		{
			get
			{
				return this.m_dictprop.ContainsKey("MetadataCatalogFileName");
			}
		}

		// Token: 0x170042FD RID: 17149
		// (get) Token: 0x0600D9BF RID: 55743 RVA: 0x00554DC2 File Offset: 0x00552FC2
		internal string LobSystemInstanceName
		{
			get
			{
				return this.m_dictprop["LobSystemInstance"];
			}
		}

		// Token: 0x170042FE RID: 17150
		// (get) Token: 0x0600D9C0 RID: 55744 RVA: 0x00554DD4 File Offset: 0x00552FD4
		internal string EntityNamespace
		{
			get
			{
				return this.m_dictprop["EntityNamespace"];
			}
		}

		// Token: 0x170042FF RID: 17151
		// (get) Token: 0x0600D9C1 RID: 55745 RVA: 0x00554DE6 File Offset: 0x00552FE6
		internal string EntityName
		{
			get
			{
				return this.m_dictprop["Entity"];
			}
		}

		// Token: 0x17004300 RID: 17152
		// (get) Token: 0x0600D9C2 RID: 55746 RVA: 0x00554DF8 File Offset: 0x00552FF8
		internal string SpecificFinderName
		{
			get
			{
				return this.m_dictprop["SpecificFinder"];
			}
		}

		// Token: 0x17004301 RID: 17153
		// (get) Token: 0x0600D9C3 RID: 55747 RVA: 0x00554E0A File Offset: 0x0055300A
		internal ILobSystem LobSystem
		{
			get
			{
				return this.Entity.GetLobSystem();
			}
		}

		// Token: 0x17004302 RID: 17154
		// (get) Token: 0x0600D9C4 RID: 55748 RVA: 0x00554E18 File Offset: 0x00553018
		internal ILobSystemInstance LobSystemInstance
		{
			get
			{
				INamedLobSystemInstanceDictionary lobSystemInstances = this.LobSystem.GetLobSystemInstances();
				return lobSystemInstances[this.LobSystemInstanceName];
			}
		}

		// Token: 0x17004303 RID: 17155
		// (get) Token: 0x0600D9C5 RID: 55749 RVA: 0x00554E40 File Offset: 0x00553040
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal IEntity Entity
		{
			get
			{
				if (this.m_entity == null)
				{
					if (this.m_fEntityOffline)
					{
						ULS.SendTraceTag(1719154022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "External List: Failed to find external content type '{0}' in entity namespace '{1}' for list at URL '{2}'.", new object[]
						{
							this.EntityName,
							this.EntityNamespace,
							this.ParentList.RootFolderUrl
						});
						string @string = SPResource.GetString("ExternalDataLists_EntityNotAvailable", new object[] { this.EntityNamespace, this.EntityName });
						throw new SPException(@string);
					}
					if (this.ParentList != null)
					{
						this.m_entity = this.GetEntity(this.ParentList.ParentWeb);
					}
				}
				return this.m_entity;
			}
		}

		// Token: 0x17004304 RID: 17156
		// (get) Token: 0x0600D9C6 RID: 55750 RVA: 0x00554EEF File Offset: 0x005530EF
		// (set) Token: 0x0600D9C7 RID: 55751 RVA: 0x00554EF7 File Offset: 0x005530F7
		internal uint EntityId
		{
			get
			{
				return this.m_entid;
			}
			set
			{
				if (this.m_entid != value)
				{
					this.m_entid = value;
					this.m_entity = null;
				}
			}
		}

		// Token: 0x17004305 RID: 17157
		// (get) Token: 0x0600D9C8 RID: 55752 RVA: 0x00554F10 File Offset: 0x00553110
		internal int ItemCount
		{
			get
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				List<string> list;
				Dictionary<string, int> dictionary;
				List<int> list2;
				List<object[]> list3;
				this.GetFilteredEntityInstances(null, false, true, null, 1, false, ref empty, ref empty2, out list, out dictionary, out list2, out list3);
				return list2.Count;
			}
		}

		// Token: 0x17004306 RID: 17158
		// (get) Token: 0x0600D9C9 RID: 55753 RVA: 0x00554F48 File Offset: 0x00553148
		internal bool SupportsCreate
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fSupportsCreate;
			}
		}

		// Token: 0x17004307 RID: 17159
		// (get) Token: 0x0600D9CA RID: 55754 RVA: 0x00554F5E File Offset: 0x0055315E
		internal bool SupportsRead
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fSupportsRead;
			}
		}

		// Token: 0x17004308 RID: 17160
		// (get) Token: 0x0600D9CB RID: 55755 RVA: 0x00554F74 File Offset: 0x00553174
		internal bool SupportsUpdate
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fSupportsUpdate;
			}
		}

		// Token: 0x17004309 RID: 17161
		// (get) Token: 0x0600D9CC RID: 55756 RVA: 0x00554F8A File Offset: 0x0055318A
		internal bool SupportsDelete
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fSupportsDelete;
			}
		}

		// Token: 0x1700430A RID: 17162
		// (get) Token: 0x0600D9CD RID: 55757 RVA: 0x00554FA0 File Offset: 0x005531A0
		internal bool SupportsQuery
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fSupportsQuery;
			}
		}

		// Token: 0x1700430B RID: 17163
		// (get) Token: 0x0600D9CE RID: 55758 RVA: 0x00554FB6 File Offset: 0x005531B6
		internal bool SupportEvents
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fHasSubscriber && this.m_fHasUnsubscriber;
			}
		}

		// Token: 0x1700430C RID: 17164
		// (get) Token: 0x0600D9CF RID: 55759 RVA: 0x00554FD6 File Offset: 0x005531D6
		internal bool HasCreator
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fHasCreator;
			}
		}

		// Token: 0x1700430D RID: 17165
		// (get) Token: 0x0600D9D0 RID: 55760 RVA: 0x00554FEC File Offset: 0x005531EC
		internal bool HasUpdater
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_fHasUpdater;
			}
		}

		// Token: 0x1700430E RID: 17166
		// (get) Token: 0x0600D9D1 RID: 55761 RVA: 0x00555004 File Offset: 0x00553204
		internal int FieldCount
		{
			get
			{
				IFieldCollection fieldCollectionFromEntity = this.GetFieldCollectionFromEntity();
				return fieldCollectionFromEntity.Count + 1;
			}
		}

		// Token: 0x0600D9D2 RID: 55762 RVA: 0x00555020 File Offset: 0x00553220
		internal IEntity GetEntity(SPWeb webContext)
		{
			if (this.m_entity == null)
			{
				if (this.m_entid == 0U || this.UsesFileBackedMetadataCatalog)
				{
					this.InitializeByEntityNameAndNamespace(webContext);
				}
				else
				{
					this.InitializeByEntityId(webContext);
				}
			}
			return this.m_entity;
		}

		// Token: 0x1700430F RID: 17167
		// (get) Token: 0x0600D9D3 RID: 55763 RVA: 0x00555050 File Offset: 0x00553250
		private static string ValidKeys
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				stringBuilder.Append("{ \"");
				stringBuilder.Append("LobSystemInstance");
				stringBuilder.Append("\", \"");
				stringBuilder.Append("EntityNamespace");
				stringBuilder.Append("\", \"");
				stringBuilder.Append("Entity");
				stringBuilder.Append("\", \"");
				stringBuilder.Append("SpecificFinder");
				stringBuilder.Append("\" }");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17004310 RID: 17168
		// (get) Token: 0x0600D9D4 RID: 55764 RVA: 0x005550DA File Offset: 0x005532DA
		// (set) Token: 0x0600D9D5 RID: 55765 RVA: 0x005550E2 File Offset: 0x005532E2
		internal SPList ParentList
		{
			get
			{
				return this.m_listParent;
			}
			set
			{
				this.m_listParent = value;
			}
		}

		// Token: 0x17004311 RID: 17169
		// (get) Token: 0x0600D9D6 RID: 55766 RVA: 0x005550EB File Offset: 0x005532EB
		internal IView CreatorView
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_viewCreator;
			}
		}

		// Token: 0x17004312 RID: 17170
		// (get) Token: 0x0600D9D7 RID: 55767 RVA: 0x00555101 File Offset: 0x00553301
		internal IView UpdaterView
		{
			get
			{
				if (!this.m_fCapabilitiesDetermined)
				{
					this.DetermineViewGroupCapabilities();
				}
				return this.m_viewUpdater;
			}
		}

		// Token: 0x0600D9D8 RID: 55768 RVA: 0x00555117 File Offset: 0x00553317
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public IEntity GetEntity()
		{
			return this.GetEntity(this.ParentList.ParentWeb);
		}

		// Token: 0x0600D9D9 RID: 55769 RVA: 0x0055512C File Offset: 0x0055332C
		public string GetProperty(string key)
		{
			string text = null;
			if (!this.m_dictprop.TryGetValue(key, out text))
			{
				StackTrace stackTrace = new StackTrace(true);
				ULS.SendTraceTag(943140971U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: No '{0}' property in the SPListDataSource, must be one of {1}. Stack trace: {2}", new object[]
				{
					key,
					SPListDataSource.ValidKeys,
					stackTrace.ToString()
				});
			}
			return text;
		}

		// Token: 0x0600D9DA RID: 55770 RVA: 0x00555188 File Offset: 0x00553388
		public void SetProperty(string key, string value)
		{
			if (!SPListDataSource.PropertyWhiteList.ContainsKey(key))
			{
				throw new ArgumentException(SPResource.GetString("SPListDataSource_InvalidProperty", new object[] { key }));
			}
			this.m_dictprop.Add(key, value);
		}

		// Token: 0x0600D9DB RID: 55771 RVA: 0x005551CC File Offset: 0x005533CC
		private IMetadataCatalog GetMetadataCatalog(SPWeb webContext)
		{
			IMetadataCatalog metadataCatalog = null;
			if (webContext == null)
			{
				throw new ArgumentException("webContext");
			}
			if (webContext == null && this.ParentList != null)
			{
				webContext = this.ParentList.ParentWeb;
			}
			try
			{
				if (webContext == null)
				{
					metadataCatalog = BdcClientUtil.MetadataCatalog;
				}
				else if (this.UsesFileBackedMetadataCatalog)
				{
					metadataCatalog = BdcClientUtil.GetFileBackedMetadataCatalog(webContext, SPUrlUtility.CombineUrl("BusinessDataMetadataCatalog", this.MetadataCatalogFileName));
				}
				else
				{
					metadataCatalog = BdcClientUtil.GetMetadataCatalog(webContext.Site);
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(1700949042U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: Failed to determine an appropriate BDC service for the site collection at URL '{0}'. Exception: {1}", new object[]
				{
					(webContext != null) ? webContext.Site.Url : "(unknown)",
					ex.ToString()
				});
				string @string = SPResource.GetString("ExternalDataLists_MetadataCatalogNotAvailable", new object[] { (webContext != null) ? webContext.Site.Url : string.Empty });
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, @string);
				throw new SPException(@string, ex);
			}
			catch (HybridSsoAuthenticationException ex2)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex2.Message);
				if (ex2.CredentialEntryUrl != null)
				{
					throw new NeedHybridSsoCredentialsException(ex2.CredentialEntryUrl.AbsoluteUri);
				}
				throw new SPException(ex2.Message, ex2);
			}
			catch (AuthenticationException ex3)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex3.Message);
				if (ex3.CredentialEntryUrl != null)
				{
					throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex3));
				}
				throw new SPException(ex3.Message, ex3);
			}
			catch (AccessDeniedException ex4)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex4.Message);
				throw new SPException(ex4.Message, ex4);
			}
			catch (RuntimeException ex5)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex5.Message);
				throw new SPException(ex5.Message, ex5);
			}
			catch (CommunicationException ex6)
			{
				string string2 = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, string2);
				throw new SPException(string2, ex6);
			}
			catch (Exception ex7)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex7.Message);
				throw;
			}
			if (metadataCatalog == null)
			{
				string string3 = SPResource.GetString("ExternalDataLists_MetadataCatalogNotAvailable", new object[] { (webContext != null) ? webContext.Site.Url : string.Empty });
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, string3);
				throw new SPException(string3);
			}
			return metadataCatalog;
		}

		// Token: 0x0600D9DC RID: 55772 RVA: 0x00555440 File Offset: 0x00553640
		private void InitializeByEntityNameAndNamespace(SPWeb webContext)
		{
			try
			{
				IMetadataCatalog metadataCatalog = this.GetMetadataCatalog(webContext);
				IEntity entity = metadataCatalog.GetEntity(this.EntityNamespace, this.EntityName);
				this.m_entity = entity;
				this.m_entid = (uint)entity.Id;
				this.m_fEntityOffline = false;
			}
			catch (MetadataObjectNotFoundException ex)
			{
				ULS.SendTraceTag(1651600177U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: Lookup of entity namespace '{0}', name '{1}' failed. Exception: {2}", new object[]
				{
					this.EntityNamespace,
					this.EntityName,
					ex.ToString()
				});
				string @string = SPResource.GetString("ExternalDataLists_EntityNotAvailable", new object[] { this.EntityNamespace, this.EntityName });
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, @string);
				throw new SPException(@string, ex);
			}
			catch (HybridSsoAuthenticationException ex2)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex2.Message);
				if (ex2.CredentialEntryUrl != null)
				{
					throw new NeedHybridSsoCredentialsException(ex2.CredentialEntryUrl.AbsoluteUri);
				}
				throw new SPException(ex2.Message, ex2);
			}
			catch (AuthenticationException ex3)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex3.Message);
				if (ex3.CredentialEntryUrl != null)
				{
					throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex3));
				}
				throw new SPException(ex3.Message, ex3);
			}
			catch (AccessDeniedException ex4)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex4.Message);
				throw new SPException(ex4.Message, ex4);
			}
			catch (RuntimeException ex5)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex5.Message);
				throw new SPException(ex5.Message, ex5);
			}
			catch (CommunicationException ex6)
			{
				string string2 = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, string2);
				throw new SPException(string2, ex6);
			}
		}

		// Token: 0x0600D9DD RID: 55773 RVA: 0x00555628 File Offset: 0x00553828
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		private void InitializeByEntityId(SPWeb webContext)
		{
			if (this.m_fEntityOffline)
			{
				ULS.SendTraceTag(1719154023U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "External List: Failed to find external content type '{0}' in entity namespace '{1}' for list at URL '{2}'.", new object[]
				{
					this.EntityName,
					this.EntityNamespace,
					this.ParentList.RootFolderUrl
				});
				string @string = SPResource.GetString("ExternalDataLists_EntityNotAvailable", new object[] { this.EntityNamespace, this.EntityName });
				throw new SPException(@string);
			}
			DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = this.GetMetadataCatalog(webContext) as DatabaseBackedMetadataCatalog;
			try
			{
				this.m_entity = databaseBackedMetadataCatalog.GetById(this.m_entid, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity)) as IEntity;
				this.m_fEntityOffline = false;
			}
			catch (MetadataObjectNotFoundException ex)
			{
				ULS.SendTraceTag(963929722U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "External List: Lookup of Entity by Id failed for Id '{0}'.  Reverting to lookup by entity name '{1}' and namespace '{2}'.Exception: {3}", new object[]
				{
					this.m_entid,
					this.EntityName,
					this.EntityNamespace,
					ex.ToString()
				});
				uint entid = this.m_entid;
				this.InitializeByEntityNameAndNamespace(webContext);
				ULS.SendTraceTag(963929904U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "External List: Old EntityId was '{0}', new EntityId is '{1}'.", new object[] { entid, this.m_entid });
				if (this.m_listParent != null)
				{
					SPExternalList.UpdateEntityIdForList(this.m_listParent, this.m_entid);
				}
			}
			catch (HybridSsoAuthenticationException ex2)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex2.Message);
				if (ex2.CredentialEntryUrl != null)
				{
					throw new NeedHybridSsoCredentialsException(ex2.CredentialEntryUrl.AbsoluteUri);
				}
				throw new SPException(ex2.Message, ex2);
			}
			catch (AuthenticationException ex3)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex3.Message);
				if (ex3.CredentialEntryUrl != null)
				{
					throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex3));
				}
				throw new SPException(ex3.Message, ex3);
			}
			catch (AccessDeniedException ex4)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex4.Message);
				throw new SPException(ex4.Message, ex4);
			}
			catch (RuntimeException ex5)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, ex5.Message);
				throw new SPException(ex5.Message, ex5);
			}
			catch (CommunicationException ex6)
			{
				string string2 = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				BdcClientUtil.LogBcsErrorToUsageProvider(webContext, string2);
				throw new SPException(string2, ex6);
			}
		}

		// Token: 0x0600D9DE RID: 55774 RVA: 0x005558C4 File Offset: 0x00553AC4
		internal bool SpecifiesExcludeFromOfflineClient()
		{
			bool flag = false;
			IEntity entity = this.Entity;
			object obj = null;
			bool flag2 = entity.GetProperties().TryGetValue("ExcludeFromOfflineClientForList", out obj);
			if (flag2)
			{
				bool flag3 = false;
				if (bool.TryParse(obj.ToString(), out flag3))
				{
					flag = flag3;
				}
			}
			return flag;
		}

		// Token: 0x0600D9DF RID: 55775 RVA: 0x00555908 File Offset: 0x00553B08
		internal bool UsesLegacyWebServiceShim()
		{
			ILobSystem lobSystem = this.LobSystem;
			return lobSystem.SystemType == SystemType.WebService;
		}

		// Token: 0x0600D9E0 RID: 55776 RVA: 0x00555928 File Offset: 0x00553B28
		internal void GetFilteredEntityInstances(XmlDocument xdQueryView, bool fFormatDates, bool fUTCToLocal, string firstRowId, int firstRowIndex, bool fBackwardsPaging, ref string bdcidFirstRow, ref string bdcidNextPageRow, out List<string> lstColumnNames, out Dictionary<string, int> dictColumnsUsed, out List<int> mapRowOrdering, out List<object[]> lstEntityData)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.ViewListItems);
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.GetFilteredEntityInstances: EntityNamespace '{0}' Entity '{1}'.", new object[] { this.EntityNamespace, this.EntityName });
			ULS.SendTraceTag(1651600178U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				this.GetFilteredEntityInstancesInternal(xdQueryView, fFormatDates, fUTCToLocal, firstRowId, firstRowIndex, fBackwardsPaging, ref bdcidFirstRow, ref bdcidNextPageRow, out lstColumnNames, out dictColumnsUsed, out mapRowOrdering, out lstEntityData);
			}
		}

		// Token: 0x0600D9E1 RID: 55777 RVA: 0x005559D8 File Offset: 0x00553BD8
		private void GetFilteredEntityInstancesInternal(XmlDocument xdQueryView, bool fFormatDates, bool fUTCToLocal, string firstRowId, int firstRowIndex, bool fBackwardsPaging, ref string bdcidFirstRow, ref string bdcidNextPageRow, out List<string> lstColumnNames, out Dictionary<string, int> dictColumnsUsed, out List<int> mapRowOrdering, out List<object[]> lstEntityData)
		{
			bdcidFirstRow = string.Empty;
			bdcidNextPageRow = string.Empty;
			lstColumnNames = new List<string>();
			dictColumnsUsed = new Dictionary<string, int>();
			mapRowOrdering = new List<int>();
			Dictionary<string, SPFieldType> dictionary = new Dictionary<string, SPFieldType>();
			lstEntityData = new List<object[]>();
			this.ChangeCAMLFiltersToDataSourceFilters(xdQueryView);
			this.CreateDataSourceSortFilterIfPossible(xdQueryView);
			XmlNode xmlNode = xdQueryView.SelectSingleNode("/View/Method");
			XmlNodeList xmlNodeList = xdQueryView.SelectNodes("//FieldRef/@Name");
			int i = 0;
			try
			{
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					if (!dictColumnsUsed.ContainsKey(xmlNode2.Value) && xmlNode2.Value != "BdcIdentity" && !xmlNode2.Value.StartsWith("bdil", StringComparison.Ordinal))
					{
						lstColumnNames.Add(xmlNode2.Value);
						dictColumnsUsed[xmlNode2.Value] = i;
						dictionary[xmlNode2.Value] = this.ParentList.Fields.GetFieldByInternalName(xmlNode2.Value).Type;
						i++;
					}
				}
			}
			catch (ArgumentException ex)
			{
				throw new SPException(ex.Message);
			}
			lstColumnNames.Add("BdcIdentity");
			dictColumnsUsed["BdcIdentity"] = i;
			CAMLSortFilter.OperatorObject operatorObject = CAMLSortFilter.BuildFilterTree(xdQueryView, this.ParentList);
			XmlNode xmlNode3 = xdQueryView.SelectSingleNode("/View/RowLimit");
			int num = int.MaxValue;
			if (xmlNode3 != null && (!int.TryParse(xmlNode3.InnerText, out num) || num == 0))
			{
				num = int.MaxValue;
			}
			IEntityInstanceEnumerator entityInstanceEnumerator = null;
			int count = lstColumnNames.Count;
			try
			{
				entityInstanceEnumerator = this.GetEntityInstanceEnumerator(xmlNode);
				while (entityInstanceEnumerator.MoveNext())
				{
					IEntityInstance entityInstance = entityInstanceEnumerator.Current;
					object[] array = new object[count];
					i = 0;
					foreach (string text in lstColumnNames)
					{
						if (text == "BdcIdentity")
						{
							array[i] = SPExternalList.GetBdcIdentityFromEntityInstance(entityInstance);
						}
						else
						{
							string text2 = SPExternalList.ComputeBdcFieldNameFromSPFieldName(this.ParentList.ParentWeb, text);
							try
							{
								string text3 = Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(text2);
								object obj2 = entityInstance[text3];
								SPFieldType spfieldType = dictionary[text];
								array[i] = SPListDataSource.ConvertBdcValueToSafeArrayValue(spfieldType, this.ParentList.ParentWeb, false, fUTCToLocal, true, false, obj2);
							}
							catch (InvalidOperationException ex2)
							{
								ULS.SendTraceTag(1700884788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "External List: Attempt to access value of field '{0}' which does not exist, skipping. Exception: {1}", new object[]
								{
									text,
									ex2.ToString()
								});
							}
							catch (HybridSsoAuthenticationException ex3)
							{
								if (ex3.CredentialEntryUrl != null)
								{
									throw new NeedHybridSsoCredentialsException(ex3.CredentialEntryUrl.AbsoluteUri);
								}
								throw new SPException(ex3.Message, ex3);
							}
							catch (AuthenticationException ex4)
							{
								if (ex4.CredentialEntryUrl != null)
								{
									throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex4));
								}
								throw new SPException(ex4.Message, ex4);
							}
							catch (AccessDeniedException ex5)
							{
								throw new SPException(ex5.Message, ex5);
							}
							catch (RuntimeException ex6)
							{
								throw new SPException(ex6.Message, ex6);
							}
							i++;
						}
					}
					if (CAMLSortFilter.EvaluateFilterTree(operatorObject, array, dictColumnsUsed, this.ParentList))
					{
						mapRowOrdering.Add(lstEntityData.Count);
						lstEntityData.Add(array);
					}
				}
			}
			finally
			{
				if (entityInstanceEnumerator != null)
				{
					entityInstanceEnumerator.Close();
				}
			}
			if (mapRowOrdering.Count != 0)
			{
				CAMLSortFilter.EvaluateSortClauses(xdQueryView, lstEntityData, this.ParentList, ref dictColumnsUsed, ref mapRowOrdering);
				int num2 = 0;
				if (!string.IsNullOrEmpty(firstRowId))
				{
					if (fBackwardsPaging)
					{
						for (i = 0; i < mapRowOrdering.Count; i++)
						{
							if (firstRowId.Equals((string)lstEntityData[mapRowOrdering[i]][dictColumnsUsed.Count - 1]))
							{
								bdcidNextPageRow = firstRowId;
								mapRowOrdering.RemoveRange(i, mapRowOrdering.Count - i);
								this.TrimMapRowOrderingItemsAtStart(mapRowOrdering, Math.Max(0, i - num), ref num2);
								break;
							}
						}
					}
					else
					{
						i = 0;
						while (i < mapRowOrdering.Count && !firstRowId.Equals((string)lstEntityData[mapRowOrdering[i]][dictColumnsUsed.Count - 1]))
						{
							i++;
						}
						if (i < mapRowOrdering.Count)
						{
							this.TrimMapRowOrderingItemsAtStart(mapRowOrdering, i, ref num2);
						}
						else if (firstRowIndex <= mapRowOrdering.Count)
						{
							this.TrimMapRowOrderingItemsAtStart(mapRowOrdering, Math.Max(0, firstRowIndex - 1), ref num2);
						}
						else
						{
							this.TrimMapRowOrderingItemsAtStart(mapRowOrdering, mapRowOrdering.Count, ref num2);
						}
					}
				}
				if (mapRowOrdering.Count > num2)
				{
					bdcidFirstRow = (string)lstEntityData[mapRowOrdering[num2]][dictColumnsUsed.Count - 1];
				}
				if (mapRowOrdering.Count > num + num2)
				{
					bdcidNextPageRow = (string)lstEntityData[mapRowOrdering[num + num2]][dictColumnsUsed.Count - 1];
					mapRowOrdering.RemoveRange(num + num2, mapRowOrdering.Count - (num + num2));
				}
				foreach (string text4 in dictionary.Keys)
				{
					if (dictionary[text4] == SPFieldType.DateTime)
					{
						for (int j = 0; j < mapRowOrdering.Count; j++)
						{
							string text5 = (string)lstEntityData[mapRowOrdering[j]][dictColumnsUsed[text4]];
							if (!string.IsNullOrEmpty(text5))
							{
								DateTime dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text5, true);
								lstEntityData[mapRowOrdering[j]][dictColumnsUsed[text4]] = SPListDataSource.ConvertBdcValueToSafeArrayValue(SPFieldType.DateTime, this.ParentList.ParentWeb, fFormatDates, false, true, false, dateTime);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600D9E2 RID: 55778 RVA: 0x005560C4 File Offset: 0x005542C4
		private void TrimMapRowOrderingItemsAtStart(List<int> mapRowOrdering, int count, ref int mapRowOrderingFirstItemIndex)
		{
			int num = 14;
			if (SPContext.Current != null && SPContext.Current.Site != null)
			{
				num = SPContext.Current.Site.CompatibilityLevel;
			}
			if (num >= 15)
			{
				mapRowOrdering.RemoveRange(0, count);
				return;
			}
			mapRowOrderingFirstItemIndex = count;
		}

		// Token: 0x0600D9E3 RID: 55779 RVA: 0x00556108 File Offset: 0x00554308
		private void CreateDataSourceSortFilterIfPossible(XmlDocument xdQueryView)
		{
			string empty = string.Empty;
			XmlNode xmlNode = xdQueryView.SelectSingleNode("/View/Method");
			bool flag = xmlNode != null;
			IMethodInstance methodInstance = this.DetermineFinderByMethodXml(ref xmlNode, true);
			XmlNode xmlNode2 = xdQueryView.SelectSingleNode("View/Query/OrderBy");
			XmlNode xmlNode3 = xdQueryView.SelectSingleNode("View/ViewFields");
			bool flag2 = this.IsSortingFilterAvailable(methodInstance, ref empty);
			if (!flag2 || string.IsNullOrEmpty(empty))
			{
				return;
			}
			ITypeDescriptorCollection returnFieldsTypeDescriptors = SPListDataSource.GetReturnFieldsTypeDescriptors(methodInstance);
			if (xmlNode2 != null && xmlNode2.ChildNodes.Count == 1 && xmlNode3 != null && xmlNode3.ChildNodes.Count == 1)
			{
				XmlAttribute xmlAttribute = xmlNode2.ChildNodes[0].Attributes["Name"];
				XmlAttribute xmlAttribute2 = xmlNode3.ChildNodes[0].Attributes["Name"];
				if (string.Equals(xmlAttribute.Value, xmlAttribute2.Value, StringComparison.OrdinalIgnoreCase))
				{
					XmlNode xmlNode4 = xdQueryView.SelectSingleNode("/View/RowLimit");
					int num = 0;
					if (xmlNode4 != null && int.TryParse(xmlNode4.InnerText, out num) && num != 0)
					{
						string empty2 = string.Empty;
						string text = num.ToString(CultureInfo.InvariantCulture);
						bool flag3 = this.IsLimitFilterAvailable(methodInstance, ref empty2);
						if (flag3 && !string.IsNullOrEmpty(text))
						{
							XmlElement xmlElement = xmlNode.OwnerDocument.CreateElement("Filter");
							xmlElement.SetAttribute("Name", empty2);
							xmlElement.SetAttribute("Value", text);
							xmlNode.AppendChild(xmlElement);
						}
					}
				}
				if (!flag && xmlNode != null)
				{
					XmlNode xmlNode5 = xdQueryView.ImportNode(xmlNode, true);
					xdQueryView.DocumentElement.AppendChild(xmlNode5);
				}
			}
			bool flag4 = false;
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriter xmlWriter = XmlWriter.Create(stringBuilder);
			List<string> list = new List<string>();
			if (xmlNode2 != null)
			{
				for (int i = 0; i < xmlNode2.ChildNodes.Count; i++)
				{
					XmlNode xmlNode6 = xmlNode2.ChildNodes[i];
					if (xmlNode6 == null || xmlNode6.Attributes == null)
					{
						break;
					}
					XmlAttribute xmlAttribute3 = xmlNode6.Attributes["Name"];
					if (xmlAttribute3 == null || !this.IsSortableParameterInEntity(returnFieldsTypeDescriptors, xmlAttribute3.Value) || list.Contains(xmlAttribute3.Value))
					{
						break;
					}
					if (!flag4)
					{
						flag4 = true;
						xmlWriter.WriteStartElement("Sort");
					}
					bool flag5 = xmlNode6.Attributes["Ascending"] == null || !string.Equals(xmlNode6.Attributes["Ascending"].Value, "FALSE", StringComparison.OrdinalIgnoreCase);
					xmlWriter.WriteStartElement("Param");
					xmlWriter.WriteAttributeString("Name", xmlAttribute3.Value);
					xmlWriter.WriteAttributeString("Ascending", flag5.ToString());
					xmlWriter.WriteEndElement();
					list.Add(xmlAttribute3.Value);
				}
			}
			if (flag4)
			{
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
			}
			string text2 = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text2))
			{
				XmlElement xmlElement2 = xmlNode.OwnerDocument.CreateElement("Filter");
				xmlElement2.SetAttribute("Name", empty);
				xmlElement2.SetAttribute("Value", text2);
				xmlNode.AppendChild(xmlElement2);
			}
		}

		// Token: 0x0600D9E4 RID: 55780 RVA: 0x0055643C File Offset: 0x0055463C
		private static ITypeDescriptorCollection GetReturnFieldsTypeDescriptors(IMethodInstance mthdFinder)
		{
			ITypeDescriptorCollection typeDescriptorCollection = null;
			IParameterCollection parameters = mthdFinder.GetMethod().GetParameters();
			foreach (IParameter parameter in parameters)
			{
				if (parameter.Direction == DirectionType.Return)
				{
					typeDescriptorCollection = SPListDataSource.GetChildDescriptors(parameter.GetRootTypeDescriptor());
					break;
				}
			}
			return typeDescriptorCollection;
		}

		// Token: 0x0600D9E5 RID: 55781 RVA: 0x005564A4 File Offset: 0x005546A4
		private static ITypeDescriptorCollection GetChildDescriptors(ITypeDescriptor rootTypeDescr)
		{
			ITypeDescriptorCollection typeDescriptorCollection = null;
			if (rootTypeDescr != null)
			{
				ITypeDescriptor typeDescriptor = rootTypeDescr;
				if (rootTypeDescr.IsCollection)
				{
					ITypeDescriptorCollection childTypeDescriptors = rootTypeDescr.GetChildTypeDescriptors();
					typeDescriptor = childTypeDescriptors[0];
				}
				typeDescriptorCollection = typeDescriptor.GetChildTypeDescriptors();
			}
			return typeDescriptorCollection;
		}

		// Token: 0x0600D9E6 RID: 55782 RVA: 0x005564D8 File Offset: 0x005546D8
		private bool IsLimitFilterAvailable(IMethodInstance mthdinstFinder, ref string limitFilterName)
		{
			bool flag = false;
			IFilterCollection filters = mthdinstFinder.GetFilters();
			if (filters != null && filters.Count > 0)
			{
				foreach (IFilter filter in filters)
				{
					if (filter.FilterDescriptor.Type == FilterType.Limit)
					{
						flag = true;
						limitFilterName = filter.FilterDescriptor.Name;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600D9E7 RID: 55783 RVA: 0x00556550 File Offset: 0x00554750
		private bool IsSortingFilterAvailable(IMethodInstance mthdinstFinder, ref string sortingFilterName)
		{
			bool flag = false;
			IFilterCollection filters = mthdinstFinder.GetFilters();
			if (filters != null && filters.Count > 0)
			{
				foreach (IFilter filter in filters)
				{
					if (filter.FilterDescriptor.Type == FilterType.Sorting)
					{
						flag = true;
						sortingFilterName = filter.FilterDescriptor.Name;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600D9E8 RID: 55784 RVA: 0x005565C8 File Offset: 0x005547C8
		private bool IsSortableParameterInEntity(ITypeDescriptorCollection recordElementTypeDescriptorColl, string fieldName)
		{
			if (recordElementTypeDescriptorColl != null && recordElementTypeDescriptorColl.Count > 0)
			{
				foreach (ITypeDescriptor typeDescriptor in recordElementTypeDescriptorColl)
				{
					if (string.Equals(typeDescriptor.Name, fieldName, StringComparison.OrdinalIgnoreCase))
					{
						INamedPropertyDictionary properties = typeDescriptor.GetProperties();
						if (!properties.ContainsKey("Sortable"))
						{
							return false;
						}
						bool flag = false;
						if (!bool.TryParse(properties["Sortable"].ToString(), out flag))
						{
							return false;
						}
						return flag;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600D9E9 RID: 55785 RVA: 0x00556668 File Offset: 0x00554868
		private void ChangeCAMLFiltersToDataSourceFilters(XmlDocument xdQueryView)
		{
			CAMLSortFilter.OperatorObject operatorObject = null;
			try
			{
				operatorObject = CAMLSortFilter.BuildFilterTree(xdQueryView, this.ParentList);
			}
			catch (SPException)
			{
				throw new SPException(SPResource.GetString("CAMLSortFilter_ErrorMsg_QueryError", new object[0]));
			}
			if (operatorObject == null)
			{
				return;
			}
			if (!CAMLSortFilter.ContainsOnlyAndOperators(operatorObject))
			{
				return;
			}
			IFilterCollection filterCollection = null;
			XmlNode xmlNode = xdQueryView.SelectSingleNode("/View/Method");
			bool flag = xmlNode != null;
			IMethodInstance methodInstance = this.DetermineFinderByMethodXml(ref xmlNode, true);
			filterCollection = methodInstance.GetFilters();
			if (filterCollection != null && filterCollection.Count > 0)
			{
				IParameterCollection parameters = methodInstance.GetMethod().GetParameters();
				string text = string.Empty;
				bool flag2 = false;
				foreach (IParameter parameter in parameters)
				{
					if (parameter.Direction == DirectionType.In || parameter.Direction == DirectionType.InOut)
					{
						ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
						if (rootTypeDescriptor == null)
						{
							return;
						}
						INamedPropertyDictionary properties = rootTypeDescriptor.GetProperties();
						if (rootTypeDescriptor.IsFilterDescriptorSet)
						{
							IFilterDescriptor filterDescriptor = rootTypeDescriptor.GetFilterDescriptor();
							if (filterDescriptor != null && filterDescriptor.Type == FilterType.Comparison)
							{
								if (properties != null && properties.ContainsKey("LogicalOperatorWithPrevious"))
								{
									text = ((string)properties["LogicalOperatorWithPrevious"]).Trim().ToUpper(CultureInfo.InvariantCulture);
									if (string.Equals(text, "OR", StringComparison.OrdinalIgnoreCase))
									{
										return;
									}
								}
								else if (flag2)
								{
									return;
								}
								flag2 = true;
							}
						}
					}
				}
				SPListDataSource.BuildMethodFilterNode(operatorObject, ref xmlNode, filterCollection);
				if (!flag && xmlNode != null)
				{
					XmlNode xmlNode2 = xdQueryView.ImportNode(xmlNode, true);
					xdQueryView.DocumentElement.AppendChild(xmlNode2);
				}
			}
		}

		// Token: 0x0600D9EA RID: 55786 RVA: 0x00556818 File Offset: 0x00554A18
		private static void BuildMethodFilterNode(CAMLSortFilter.OperatorObject filterTree, ref XmlNode methodFilter, IFilterCollection filtCollection)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			SPDataCompOp spdataCompOp = SPDataCompOp.None;
			if (filterTree.opType == CAMLSortFilter.SPDataOperationType.Comparison)
			{
				spdataCompOp = filterTree.opComp;
				if (filterTree.rhs != null && filterTree.rhs.opType == CAMLSortFilter.SPDataOperationType.FieldRef)
				{
					text = filterTree.rhs.value;
					if (filterTree.lhs != null && filterTree.lhs.opType == CAMLSortFilter.SPDataOperationType.Value)
					{
						text2 = filterTree.lhs.value;
					}
				}
				else if (filterTree.lhs != null && filterTree.lhs.opType == CAMLSortFilter.SPDataOperationType.FieldRef)
				{
					text = filterTree.lhs.value;
					if (filterTree.rhs != null && filterTree.rhs.opType == CAMLSortFilter.SPDataOperationType.Value)
					{
						text2 = filterTree.rhs.value;
					}
				}
			}
			else if (filterTree.opType == CAMLSortFilter.SPDataOperationType.Logical && filterTree.lhs != null && filterTree.rhs != null)
			{
				SPListDataSource.BuildMethodFilterNode(filterTree.rhs, ref methodFilter, filtCollection);
				SPListDataSource.BuildMethodFilterNode(filterTree.lhs, ref methodFilter, filtCollection);
			}
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text))
			{
				return;
			}
			foreach (IFilter filter in filtCollection)
			{
				string name = filter.FilterDescriptor.Name;
				string filterField = filter.FilterDescriptor.FilterField;
				if (filter.FilterDescriptor.Type == FilterType.Comparison)
				{
					if (filter.FilterDescriptor.GetProperties().ContainsKey("Comparator"))
					{
						string text3 = filter.FilterDescriptor.GetProperties()["Comparator"].ToString();
						ComparisonFilter.Comparator comparator;
						if (Enum.TryParse<ComparisonFilter.Comparator>(text3, true, out comparator) && string.Equals(filterField, text) && SPListDataSource.IsDataSrcFilterComparatorEqualToCAMLFilterComparator(comparator, spdataCompOp))
						{
							SPListDataSource.AppendMethodFilterNode(methodFilter, name, text2);
						}
					}
				}
				else if (filter.FilterDescriptor.Type == FilterType.Wildcard && spdataCompOp == SPDataCompOp.Contains && string.Equals(filterField, text))
				{
					SPListDataSource.AppendMethodFilterNode(methodFilter, name, text2);
				}
			}
		}

		// Token: 0x0600D9EB RID: 55787 RVA: 0x00556A0C File Offset: 0x00554C0C
		private static void AppendMethodFilterNode(XmlNode methodFilter, string dsFilterName, string filterFieldValue)
		{
			XmlElement xmlElement = methodFilter.OwnerDocument.CreateElement("Filter");
			xmlElement.SetAttribute("Name", dsFilterName);
			xmlElement.SetAttribute("Value", filterFieldValue);
			methodFilter.AppendChild(xmlElement);
		}

		// Token: 0x0600D9EC RID: 55788 RVA: 0x00556A4C File Offset: 0x00554C4C
		private static bool IsDataSrcFilterComparatorEqualToCAMLFilterComparator(ComparisonFilter.Comparator dsFilterComparator, SPDataCompOp filterComparator)
		{
			bool flag = false;
			if (filterComparator <= SPDataCompOp.Geq)
			{
				if (filterComparator != SPDataCompOp.Eq)
				{
					if (filterComparator == SPDataCompOp.Geq)
					{
						if (dsFilterComparator == ComparisonFilter.Comparator.GreaterThanEquals)
						{
							return true;
						}
						return flag;
					}
				}
				else
				{
					if (dsFilterComparator == ComparisonFilter.Comparator.Equals)
					{
						return true;
					}
					return flag;
				}
			}
			else
			{
				switch (filterComparator)
				{
				case SPDataCompOp.Gt:
					if (dsFilterComparator == ComparisonFilter.Comparator.GreaterThan)
					{
						return true;
					}
					return flag;
				case SPDataCompOp.Leq:
					if (dsFilterComparator == ComparisonFilter.Comparator.LessThanEquals)
					{
						return true;
					}
					return flag;
				default:
					if (filterComparator != SPDataCompOp.Lt)
					{
						if (filterComparator == SPDataCompOp.Neq)
						{
							if (dsFilterComparator == ComparisonFilter.Comparator.NotEquals)
							{
								return true;
							}
							return flag;
						}
					}
					else
					{
						if (dsFilterComparator == ComparisonFilter.Comparator.LessThan)
						{
							return true;
						}
						return flag;
					}
					break;
				}
			}
			flag = false;
			return flag;
		}

		// Token: 0x0600D9ED RID: 55789 RVA: 0x00556ABC File Offset: 0x00554CBC
		internal static object ConvertBdcValueToSafeArrayValue(SPFieldType fieldType, SPWeb web, bool bFormatDates, bool bUTCToLocal, bool bConvertDateTimeToString, bool bThrowException, object inputVal)
		{
			object obj = null;
			if (inputVal != DBNull.Value && inputVal != null)
			{
				if (fieldType != SPFieldType.DateTime)
				{
					if (fieldType == SPFieldType.Boolean)
					{
						if (inputVal is bool)
						{
							obj = (((bool)inputVal) ? "1" : "0");
						}
					}
				}
				else if (inputVal is DateTime)
				{
					DateTime dateTime = (DateTime)inputVal;
					if (dateTime >= SPListDataSource.DateMinSuported && dateTime <= SPListDataSource.DateMaxSupported)
					{
						if (bFormatDates)
						{
							obj = SPUtility.FormatDate(web, dateTime, SPDateFormat.DateTime, bUTCToLocal);
						}
						else
						{
							DateTime dateTime2 = dateTime;
							if (bUTCToLocal)
							{
								SPContext context = SPContext.GetContext(web);
								SPTimeZone timeZone = context.RegionalSettings.TimeZone;
								dateTime2 = timeZone.UTCToLocalTime(dateTime2);
							}
							if (bConvertDateTimeToString)
							{
								obj = dateTime2.ToString("yyyy-MM-dd HH:mm:ss:fff", CultureInfo.InvariantCulture);
							}
							else
							{
								obj = dateTime2;
							}
						}
					}
					else
					{
						string @string = SPResource.GetString("ExternalDataLists_DateTimeOutOfRange", new object[] { dateTime.ToString(CultureInfo.InvariantCulture) });
						ULS.SendTraceTag(1664299881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, @string);
						BdcClientUtil.LogBcsErrorToUsageProvider(web, @string);
						if (bThrowException)
						{
							throw new SPException(@string);
						}
						return null;
					}
				}
				if (obj == null)
				{
					obj = Convert.ToString(inputVal, CultureInfo.InvariantCulture);
				}
			}
			return obj;
		}

		// Token: 0x0600D9EE RID: 55790 RVA: 0x00556BF8 File Offset: 0x00554DF8
		internal string ToXml()
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append("<DataSource");
			bool flag = false;
			foreach (string text in this.m_dictprop.Keys)
			{
				string text2 = SPHttpUtility.XmlNameEncode(text);
				string text3 = SPHttpUtility.XmlValueEncode(this.m_dictprop[text]);
				if (!flag)
				{
					stringBuilder.Append(">");
					flag = true;
				}
				stringBuilder.Append("<Property Name=\"");
				stringBuilder.Append(text2);
				stringBuilder.Append("\" Value=\"");
				stringBuilder.Append(text3);
				stringBuilder.Append("\"/>");
			}
			if (flag)
			{
				stringBuilder.Append("</DataSource>");
			}
			else
			{
				stringBuilder.Append("/>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600D9EF RID: 55791 RVA: 0x00556CE8 File Offset: 0x00554EE8
		internal void FromXml(string xml)
		{
			using (StringReader stringReader = new StringReader(xml))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					this.FromXmlReader(xmlReader);
				}
			}
		}

		// Token: 0x0600D9F0 RID: 55792 RVA: 0x00556D40 File Offset: 0x00554F40
		internal void FromXmlReader(XmlReader xmlDataReader)
		{
			this.m_dictprop.Clear();
			while (xmlDataReader.Read())
			{
				if (xmlDataReader.IsStartElement("Property"))
				{
					string attribute = xmlDataReader.GetAttribute("Name");
					string attribute2 = xmlDataReader.GetAttribute("Value");
					if (!string.IsNullOrEmpty(attribute) && SPListDataSource.PropertyWhiteList.ContainsKey(attribute))
					{
						this.m_dictprop.Add(attribute, attribute2);
					}
				}
			}
		}

		// Token: 0x0600D9F1 RID: 55793 RVA: 0x00556DA9 File Offset: 0x00554FA9
		internal void Validate(SPWeb web)
		{
			this.ValidatePropertyPresent("LobSystemInstance");
			this.ValidatePropertyPresent("EntityNamespace");
			this.ValidatePropertyPresent("Entity");
			this.ValidatePropertyPresent("SpecificFinder");
			this.ValidateViewGroup(web);
		}

		// Token: 0x0600D9F2 RID: 55794 RVA: 0x00556DE0 File Offset: 0x00554FE0
		private void ValidatePropertyPresent(string sPropName)
		{
			string text = null;
			bool flag = this.m_dictprop.TryGetValue(sPropName, out text);
			if (!flag || string.IsNullOrEmpty(text))
			{
				string @string = SPResource.GetString("ExternalDataLists_RequiredPropertyNotSpecified", new object[] { sPropName });
				ULS.SendTraceTag(1731295079U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, @string);
				throw new SPException(@string);
			}
		}

		// Token: 0x0600D9F3 RID: 55795 RVA: 0x00556E3C File Offset: 0x0055503C
		private void ValidateViewGroup(SPWeb web)
		{
			this.InitializeByEntityNameAndNamespace(web);
			if (this.Entity == null)
			{
				string @string = SPResource.GetString("ExternalDataLists_EntityNotAvailableCreateFailed", new object[] { this.EntityNamespace, this.EntityName });
				ULS.SendTraceTag(1664299882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, @string);
				throw new SPException(@string);
			}
			if (this.Entity.GetMethodInstances()[this.SpecificFinderName] == null)
			{
				string string2 = SPResource.GetString("ExternalDataLists_SpecificFinderNotFound", new object[] { this.EntityNamespace, this.EntityName, this.SpecificFinderName });
				ULS.SendTraceTag(1664299883U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string2);
				BdcClientUtil.LogBcsErrorToUsageProvider(web, string2);
				throw new SPException(string2);
			}
			bool flag = false;
			IView specificFinderView = this.Entity.GetSpecificFinderView(this.SpecificFinderName);
			foreach (IMethodInstance methodInstance in this.Entity.GetMethodInstances(MethodInstanceType.Finder).Values)
			{
				IView finderView = this.Entity.GetFinderView(methodInstance.Name);
				if (SPExternalList.FinderHasSimpleFilters(methodInstance))
				{
					bool flag2 = SPExternalList.MethodInViewGroup(this.Entity, methodInstance, finderView, specificFinderView);
					if (flag2)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				string string3 = SPResource.GetString("ExternalDataLists_FinderForViewGroupNotFound", new object[] { this.SpecificFinderName, this.EntityNamespace, this.EntityName });
				ULS.SendTraceTag(1664299884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string3);
				BdcClientUtil.LogBcsErrorToUsageProvider(web, string3);
				throw new SPException(string3);
			}
		}

		// Token: 0x0600D9F4 RID: 55796 RVA: 0x00556FF8 File Offset: 0x005551F8
		private void DetermineViewGroupCapabilities()
		{
			this.m_fSupportsCreate = false;
			this.m_fSupportsRead = true;
			this.m_fSupportsUpdate = false;
			this.m_fSupportsDelete = false;
			this.m_fSupportsQuery = false;
			this.m_fHasCreator = false;
			this.m_fHasUpdater = false;
			this.m_fHasSubscriber = false;
			this.m_fHasUnsubscriber = false;
			try
			{
				IView specificFinderView = this.Entity.GetSpecificFinderView(this.SpecificFinderName);
				foreach (IMethodInstance methodInstance in this.Entity.GetMethodInstances().Values)
				{
					if (methodInstance.MethodInstanceType == MethodInstanceType.Creator)
					{
						this.m_fHasCreator = true;
						if (!this.m_fSupportsCreate)
						{
							IView view = this.Entity.GetCreatorView(methodInstance.Name);
							if (SPExternalList.MethodInViewGroup(this.Entity, methodInstance, view, specificFinderView))
							{
								bool flag = SPExternalList.ViewSupportsCreateOrUpdate(view, methodInstance.Name, this.SpecificFinderName);
								if (flag)
								{
									if (this.m_mthdinstCreator == null || view.Fields.Count > this.m_viewCreator.Fields.Count)
									{
										this.m_mthdinstCreator = methodInstance;
										this.m_viewCreator = view;
									}
									this.m_fSupportsCreate = true;
								}
								else
								{
									ULS.SendTraceTag(1715036983U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creator '{0}' skipped because it was determined to not be viable for external list item creation.", new object[] { methodInstance.Name });
								}
							}
							else
							{
								ULS.SendTraceTag(1715036984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creator '{0}' skipped because it could not be determined to be in the ViewGroup induced by SpecificFinder '{1}'.", new object[] { methodInstance.Name, this.SpecificFinderName });
							}
						}
					}
					else if (methodInstance.MethodInstanceType == MethodInstanceType.Updater)
					{
						this.m_fHasUpdater = true;
						if (!this.m_fSupportsUpdate)
						{
							IView view = this.Entity.GetUpdaterView(methodInstance.Name);
							if (SPExternalList.MethodInViewGroup(this.Entity, methodInstance, view, specificFinderView))
							{
								bool flag2 = SPExternalList.ViewSupportsCreateOrUpdate(view, methodInstance.Name, this.SpecificFinderName);
								if (flag2)
								{
									if (this.m_mthdinstUpdater == null || view.Fields.Count > this.m_viewUpdater.Fields.Count)
									{
										this.m_mthdinstUpdater = methodInstance;
										this.m_viewUpdater = view;
									}
									this.m_fSupportsUpdate = true;
								}
								else
								{
									ULS.SendTraceTag(1715036985U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updater '{0}' skipped because it was determined to not be viable for external list item updating.", new object[] { methodInstance.Name });
								}
							}
							else
							{
								ULS.SendTraceTag(1715037025U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updater '{0}' skipped because it could not be determined to be in the ViewGroup induced by SpecificFinder '{1}'.", new object[] { methodInstance.Name, this.SpecificFinderName });
							}
						}
					}
					else if (!this.m_fSupportsDelete && methodInstance.MethodInstanceType == MethodInstanceType.Deleter)
					{
						this.m_fSupportsDelete = true;
					}
					else if (!this.m_fSupportsQuery && methodInstance.MethodInstanceType == MethodInstanceType.Finder)
					{
						IView view = this.Entity.GetFinderView(methodInstance.Name);
						if (SPExternalList.MethodInViewGroup(this.Entity, methodInstance, view, specificFinderView))
						{
							bool flag3 = SPExternalList.ViewHasViableFields(view, methodInstance.Name, this.SpecificFinderName);
							if (flag3)
							{
								this.m_fSupportsQuery = true;
							}
							else
							{
								ULS.SendTraceTag(1715037026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Finder '{0}' skipped because it was determined to not be viable for external lists.", new object[] { methodInstance.Name });
							}
						}
						else
						{
							ULS.SendTraceTag(1715037027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Finder '{0}' skipped because it could not be determined to be in the ViewGroup induced by SpecificFinder '{1}'.", new object[] { methodInstance.Name, this.SpecificFinderName });
						}
					}
					else if (methodInstance.MethodInstanceType == MethodInstanceType.EventSubscriber)
					{
						this.m_fHasSubscriber = true;
					}
					else if (methodInstance.MethodInstanceType == MethodInstanceType.EventUnsubscriber)
					{
						this.m_fHasUnsubscriber = true;
					}
				}
			}
			catch (HybridSsoAuthenticationException ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex.Message);
				if (ex.CredentialEntryUrl != null)
				{
					throw new NeedHybridSsoCredentialsException(ex.CredentialEntryUrl.AbsoluteUri);
				}
				throw new SPException(ex.Message, ex);
			}
			catch (AuthenticationException ex2)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex2.Message);
				if (ex2.CredentialEntryUrl != null)
				{
					throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex2));
				}
				throw new SPException(ex2.Message, ex2);
			}
			catch (AccessDeniedException ex3)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex3.Message);
				throw new SPException(ex3.Message, ex3);
			}
			catch (RuntimeException ex4)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex4.Message);
				throw new SPException(ex4.Message, ex4);
			}
			catch (CommunicationException ex5)
			{
				string @string = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
				throw new SPException(@string, ex5);
			}
			catch (Exception ex6)
			{
				SPException ex7 = ex6 as SPException;
				MetadataObjectNotFoundException ex8 = ex6 as MetadataObjectNotFoundException;
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex6.Message);
				if (ex7 == null && ex8 == null)
				{
					throw;
				}
				ULS.SendTraceTag(1647457658U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: Failed to determine ViewGroup capabilities. Exception: {0}", new object[] { ex6.ToString() });
				this.m_fEntityOffline = true;
				this.m_fSupportsCreate = false;
				this.m_fSupportsRead = false;
				this.m_fSupportsUpdate = false;
				this.m_fSupportsDelete = false;
				this.m_fSupportsQuery = false;
				this.m_fHasCreator = false;
				this.m_fHasUpdater = false;
			}
			if (this.m_mthdinstCreator != null)
			{
				ULS.SendTraceTag(1715037028U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The Creator '{0}' was determined to be the most suitable Creator in the ViewGroup induced by SpecificFinder '{1}'.", new object[]
				{
					this.m_mthdinstCreator.Name,
					this.SpecificFinderName
				});
			}
			if (this.m_mthdinstUpdater != null)
			{
				ULS.SendTraceTag(1715037029U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The Updater '{0}' was determined to be the most suitable Updater in the ViewGroup induced by SpecificFinder '{1}'.", new object[]
				{
					this.m_mthdinstUpdater.Name,
					this.SpecificFinderName
				});
			}
			if (!this.m_fSupportsCreate)
			{
				string text = SPResource.GetString("CreateNotSupportedForList", new object[]
				{
					this.ParentList.Title,
					this.Entity.Name
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, text);
			}
			if (!this.m_fSupportsUpdate)
			{
				string text = SPResource.GetString("UpdateNotSupportedForList", new object[]
				{
					this.ParentList.Title,
					this.Entity.Name
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, text);
			}
			if (!this.m_fSupportsQuery)
			{
				string text = SPResource.GetString("QueryNotSupportedForList", new object[]
				{
					this.ParentList.Title,
					this.Entity.Name
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, text);
			}
			if (!this.m_fSupportsDelete)
			{
				string text = SPResource.GetString("DeleteNotSupportedForList", new object[]
				{
					this.ParentList.Title,
					this.Entity.Name
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, text);
			}
			this.m_fCapabilitiesDetermined = true;
		}

		// Token: 0x0600D9F5 RID: 55797 RVA: 0x005577B8 File Offset: 0x005559B8
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal void ScoutEntityFieldCollectionForViableSPFields(SPFieldCollection fldcollParent, out IFieldCollection fldcoll, out int[] rgifldViableSPFields, out int cfldViableSPFields, out AssociationManager assocmgr)
		{
			try
			{
				IFieldCollection fieldCollectionFromEntity = this.GetFieldCollectionFromEntity();
				int[] array = new int[fieldCollectionFromEntity.Count + 1];
				AssociationManager associationManager = new AssociationManager(fldcollParent);
				array[0] = -1;
				int num = 1;
				for (int i = 0; i < fieldCollectionFromEntity.Count; i++)
				{
					IField field = fieldCollectionFromEntity[i];
					Type type = null;
					string text = null;
					if (SPExternalList.IsFieldViableAsSPField(field, out type, out text))
					{
						array[num] = i;
						num++;
					}
					associationManager.HandleAssociationIfPresent(field);
				}
				fldcoll = fieldCollectionFromEntity;
				rgifldViableSPFields = array;
				cfldViableSPFields = num;
				assocmgr = associationManager;
			}
			catch (MetadataObjectNotFoundException ex)
			{
				ULS.SendTraceTag(1698065018U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: Failed to determine field collection information. Exception: {0}", new object[] { ex.ToString() });
				string @string = SPResource.GetString("ExternalDataLists_ExternalDataSourceNotAvailable", new object[] { this.ParentList.RootFolderUrl });
				throw new SPException(@string, ex);
			}
			catch (HybridSsoAuthenticationException ex2)
			{
				if (ex2.CredentialEntryUrl != null)
				{
					throw new NeedHybridSsoCredentialsException(ex2.CredentialEntryUrl.AbsoluteUri);
				}
				throw new SPException(ex2.Message, ex2);
			}
			catch (AuthenticationException ex3)
			{
				if (ex3.CredentialEntryUrl != null)
				{
					throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex3));
				}
				throw new SPException(ex3.Message, ex3);
			}
			catch (AccessDeniedException ex4)
			{
				throw new SPException(ex4.Message, ex4);
			}
			catch (RuntimeException ex5)
			{
				throw new SPException(ex5.Message, ex5);
			}
			catch (CommunicationException ex6)
			{
				throw new SPException(SPResource.GetString("BDC_ServiceInternalError", new object[0]), ex6);
			}
		}

		// Token: 0x0600D9F6 RID: 55798 RVA: 0x00557980 File Offset: 0x00555B80
		internal IMethodInstance DetermineFinderByMethodXml(XmlNode xnMethodAndFilters)
		{
			return this.DetermineFinderByMethodXml(ref xnMethodAndFilters, false);
		}

		// Token: 0x0600D9F7 RID: 55799 RVA: 0x0055798C File Offset: 0x00555B8C
		private IMethodInstance DetermineFinderByMethodXml(ref XmlNode xnMethodAndFilters, bool setMethodNameIfNull)
		{
			IEntity entity = this.Entity;
			IMethodInstance methodInstance = null;
			if (xnMethodAndFilters == null)
			{
				methodInstance = SPListDataSource.GetDefaultFinderForViewGroup(this.Entity, this.SpecificFinderName);
				if (methodInstance == null)
				{
					throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_NoDefaultFinderForViewGroup", new object[] { this.SpecificFinderName, this.EntityNamespace, this.EntityName }));
				}
				string text = methodInstance.Name;
				if (setMethodNameIfNull)
				{
					XmlDocument xmlDocument = new XmlDocument();
					XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, string.Empty, "Method", string.Empty);
					XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
					xmlAttribute.Value = text;
					xmlNode.Attributes.Append(xmlAttribute);
					xnMethodAndFilters = xmlNode;
				}
			}
			else
			{
				XmlAttribute xmlAttribute2 = xnMethodAndFilters.Attributes["Name"];
				if (xmlAttribute2 == null)
				{
					throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_NoFinderSpecifiedInQuery", new object[] { xnMethodAndFilters.OuterXml }));
				}
				string text = xmlAttribute2.Value;
				INamedMethodInstanceDictionary methodInstances = entity.GetMethodInstances(MethodInstanceType.Finder);
				bool flag = false;
				if (methodInstances.TryGetValue(text, out methodInstance))
				{
					IView finderView = this.Entity.GetFinderView(methodInstance.Name);
					IView specificFinderView = this.Entity.GetSpecificFinderView(this.SpecificFinderName);
					if (SPExternalList.MethodInViewGroup(this.Entity, methodInstance, finderView, specificFinderView))
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_InvalidFinderName", new object[] { text, this.SpecificFinderName, this.EntityNamespace, this.EntityName }));
				}
			}
			return methodInstance;
		}

		// Token: 0x0600D9F8 RID: 55800 RVA: 0x00557B2C File Offset: 0x00555D2C
		private IEntityInstanceEnumerator GetEntityInstanceEnumerator(XmlNode xnMethodAndFilters)
		{
			IEntityInstanceEnumerator entityInstanceEnumerator2;
			try
			{
				IEntity entity = this.Entity;
				IMethodInstance methodInstance = this.DetermineFinderByMethodXml(xnMethodAndFilters);
				string name = methodInstance.Name;
				IFilterCollection filters = methodInstance.GetFilters();
				XmlNodeList xmlNodeList = null;
				if (xnMethodAndFilters != null)
				{
					xmlNodeList = xnMethodAndFilters.SelectNodes("Filter");
				}
				if (xmlNodeList != null && xmlNodeList.Count > 0)
				{
					this.SetFilterValues(name, filters, xmlNodeList);
				}
				else
				{
					StackTrace stackTrace = new StackTrace(true);
					ULS.SendTraceTag(960061748U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External Lists: Using the default Filter settings for Finder '{0}'in Entity '{1}' of EntityNamespace '{2}'. This will likely result in significant performance degradation.  Stack trace {3}", new object[]
					{
						this.SpecificFinderName,
						this.EntityName,
						this.EntityNamespace,
						stackTrace.ToString()
					});
				}
				IEntityInstanceEnumerator entityInstanceEnumerator = entity.FindFiltered(filters, methodInstance.Name, this.LobSystemInstance);
				entityInstanceEnumerator2 = entityInstanceEnumerator;
			}
			catch (HybridSsoAuthenticationException ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex.Message);
				if (ex.CredentialEntryUrl != null)
				{
					throw new NeedHybridSsoCredentialsException(ex.CredentialEntryUrl.AbsoluteUri);
				}
				throw new SPException(ex.Message, ex);
			}
			catch (AuthenticationException ex2)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex2.Message);
				if (ex2.CredentialEntryUrl != null)
				{
					throw new NeedSsoCredentialsException(BdcClientUtil.GetFullCredentialsUrl(ex2));
				}
				throw new SPException(ex2.Message, ex2);
			}
			catch (AccessDeniedException ex3)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex3.Message);
				throw new SPException(ex3.Message, ex3);
			}
			catch (CommunicationException ex4)
			{
				string @string = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
				throw new SPException(@string, ex4);
			}
			catch (RuntimeException ex5)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, ex5.Message);
				throw new SPException(ex5.Message, ex5);
			}
			return entityInstanceEnumerator2;
		}

		// Token: 0x0600D9F9 RID: 55801 RVA: 0x00557D48 File Offset: 0x00555F48
		internal IEntityInstance GetEntityInstance(string bdcid)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.ViewListItems);
			IEntityInstance entityInstance = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.GetEntityInstance: EntityNamespace '{0}' Entity '{1}' BdcIdentity '{2}'.", new object[] { this.EntityNamespace, this.EntityName, bdcid });
			ULS.SendTraceTag(1651600179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				entityInstance = this.GetEntityInstanceInternal(bdcid);
			}
			return entityInstance;
		}

		// Token: 0x0600D9FA RID: 55802 RVA: 0x00557DF0 File Offset: 0x00555FF0
		internal IEntityInstance GetEntityInstanceInternal(string bdcid)
		{
			IEntity entity = this.Entity;
			IEntityInstance entityInstance = null;
			try
			{
				object[] array = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcid);
				Identity identity = new Identity(array);
				entityInstance = entity.FindSpecific(identity, this.SpecificFinderName, this.LobSystemInstance);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(964325176U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "External List: Failed to find the Entity given BdcIdentity value '{0}' using SpecificFinder '{1}' in Entity '{2}' of EntityNamespace '{3}' and LobSystemInstance '{4}'.", new object[] { bdcid, this.SpecificFinderName, this.EntityName, this.EntityNamespace, this.LobSystemInstanceName });
				string @string = SPResource.GetString("FailedToReadEntityInstance", new object[] { bdcid, this.SpecificFinderName, this.EntityName, this.EntityNamespace, this.LobSystemInstanceName, ex.Message });
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
				if (ex is InvalidOperationException)
				{
					throw new SPException(SPResource.GetString("ItemGone", new object[0]), ex)
					{
						ErrorCode = -2130575338
					};
				}
				if (ex is ObjectNotFoundException)
				{
					throw new SPException(SPResource.GetString("ExternalDataLists_ItemGone", new object[0]), ex)
					{
						ErrorCode = -2130575338
					};
				}
				if (ex is RuntimeException)
				{
					throw new SPException(ex.Message, ex);
				}
				if (ex is CommunicationException)
				{
					throw new SPException(SPResource.GetString("BDC_ServiceInternalError", new object[0]), ex);
				}
				throw;
			}
			return entityInstance;
		}

		// Token: 0x0600D9FB RID: 55803 RVA: 0x00557F98 File Offset: 0x00556198
		internal SPListItem GetListItemByBdcIdentity(SPListItemCollection itemcoll, string bdcid)
		{
			SPListItem splistItem = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.GetListItemByBdcIdentity: EntityNamespace '{0}' Entity '{1}', BdcIdentity '{2}'.", new object[] { this.EntityNamespace, this.EntityName, bdcid });
			ULS.SendTraceTag(1651600180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				splistItem = new SPListItem(itemcoll, bdcid, -1);
			}
			return splistItem;
		}

		// Token: 0x0600D9FC RID: 55804 RVA: 0x00558038 File Offset: 0x00556238
		internal SPListItem GetListItemByEntityInstance(SPListItemCollection itemcoll, IEntityInstance entityInstance)
		{
			if (entityInstance.Entity == null)
			{
				throw new InvalidOperationException("EntityInstance not associated with any Entity");
			}
			if (entityInstance.Entity.Name != this.EntityName || entityInstance.Entity.Namespace != this.EntityNamespace)
			{
				throw new InvalidOperationException("entityInstance does not belong to this list");
			}
			SPListItem splistItem = null;
			Identity identity = entityInstance.GetIdentity();
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.GetListItemByBdcIdentity: EntityNamespace '{0}' Entity '{1}', InstanceId '{2}'.", new object[]
			{
				this.EntityNamespace,
				this.EntityName,
				(identity != null) ? identity.Serialize() : "null"
			});
			ULS.SendTraceTag(832976U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				splistItem = new SPListItem(itemcoll, entityInstance, -1);
			}
			return splistItem;
		}

		// Token: 0x0600D9FD RID: 55805 RVA: 0x00558140 File Offset: 0x00556340
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal string InsertItem(SPListItem itemToInsert, IDictionary dictValues)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.AddListItems);
			IEntity entity = this.Entity;
			if (!this.SupportsCreate)
			{
				throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_CreateNotSupported", new object[]
				{
					this.ParentList.RootFolderUrl,
					this.EntityName,
					this.EntityNamespace
				}));
			}
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.InsertItem: EntityNamespace '{0}' Entity '{1}'.", new object[] { this.EntityNamespace, this.EntityName });
			ULS.SendTraceTag(1651600183U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			string text2 = null;
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				IFieldValueDictionary defaultValues = this.m_viewCreator.GetDefaultValues();
				foreach (object obj in dictValues)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text3 = dictionaryEntry.Key as string;
					if (!text3.StartsWith("bdilid_", StringComparison.Ordinal))
					{
						SPWeb parentWeb = this.ParentList.ParentWeb;
						string text4 = SPExternalList.ComputeBdcFieldNameFromSPFieldName(parentWeb, text3);
						SPField field = itemToInsert.Fields.GetField(text3, false);
						if (field == null)
						{
							throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_FieldNotFound", new object[] { text4, this.EntityNamespace, this.EntityName }));
						}
						SPBusinessDataField spbusinessDataField = field as SPBusinessDataField;
						if (spbusinessDataField != null)
						{
							this.FillBusinessDataForeignKeyFields(spbusinessDataField, defaultValues, dictValues, true);
						}
						else
						{
							object value = dictionaryEntry.Value;
							ULS.SendTraceTag(1668231476U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting the field '{0}' to value '{1}'.", new object[]
							{
								text4,
								(value != null) ? value.ToString() : "(null)"
							});
							this.FillOneFieldValue(field, this.m_viewCreator, text4, value, defaultValues);
						}
					}
				}
				try
				{
					Identity identity = entity.Create(defaultValues, this.LobSystemInstance);
					object[] identifierValues = identity.GetIdentifierValues();
					text2 = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
					ULS.SendTraceTag(1718171256U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "New item created for Entity '{0}' with namespace '{1}', ID is '{2}'", new object[] { this.EntityName, this.EntityNamespace, text2 });
				}
				catch (CommunicationException ex)
				{
					string @string = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
					ULS.SendTraceTag(1418520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0} : Exception was: {1}", new object[]
					{
						@string,
						ex.ToString()
					});
					BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
					throw new SPException(@string, ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1668231477U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
					{
						"Failed to create entity instance for the entity with EntityNamespace '",
						this.EntityNamespace,
						"' EntityName '",
						this.EntityName,
						"'.",
						(ex2 == null) ? "" : (" Exception was: " + ex2.ToString())
					}));
					string string2 = SPResource.GetString("ExternalDataLists_FailedCreateWithFields", new object[] { this.EntityName, this.EntityNamespace, ex2.Message });
					BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, string2);
					SPException ex3 = new SPException(string2, ex2);
					throw ex3;
				}
			}
			return text2;
		}

		// Token: 0x0600D9FE RID: 55806 RVA: 0x00558544 File Offset: 0x00556744
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		internal Identity CreateEntityInstance(IDictionary dictFieldValues)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.AddListItems);
			Identity identity = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.CreateEntityInstance: EntityNamespace '{0}' Entity '{1}'.", new object[] { this.EntityNamespace, this.EntityName });
			ULS.SendTraceTag(1651600181U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			if (!this.SupportsCreate)
			{
				throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_CreateNotSupported", new object[]
				{
					this.ParentList.RootFolderUrl,
					this.EntityName,
					this.EntityNamespace
				}));
			}
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				IFieldValueDictionary defaultValues = this.m_viewCreator.GetDefaultValues();
				Hashtable hashtable = new Hashtable(dictFieldValues.Count);
				SPWeb parentWeb = this.ParentList.ParentWeb;
				foreach (object obj in dictFieldValues)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					hashtable[SPExternalList.ComputeBdcFieldNameFromSPFieldName(parentWeb, dictionaryEntry.Key as string)] = dictionaryEntry.Value;
				}
				BdcClientUtil.FillValues(this.m_viewCreator, defaultValues, hashtable);
				try
				{
					identity = this.Entity.Create(defaultValues, this.LobSystemInstance);
					string text2 = identity.Serialize();
					ULS.SendTraceTag(1718892911U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "New item created for Entity '{0}' with namespace '{1}', ID is '{2}'", new object[] { this.EntityName, this.EntityNamespace, text2 });
				}
				catch (CommunicationException ex)
				{
					string @string = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
					ULS.SendTraceTag(1418521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0} : Exception was: {1}", new object[]
					{
						@string,
						ex.ToString()
					});
					BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
					throw new SPException(@string, ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1718052913U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
					{
						"Failed to create entity instance for the entity with EntityNamespace '",
						this.EntityNamespace,
						"' EntityName '",
						this.EntityName,
						"'.",
						(ex2 == null) ? "" : (" Exception was: " + ex2.ToString())
					}));
					string string2 = SPResource.GetString("ExternalDataLists_FailedCreateWithFields", new object[] { this.EntityName, this.EntityNamespace, ex2.Message });
					BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, string2);
					SPException ex3 = new SPException(string2, ex2);
					throw ex3;
				}
			}
			return identity;
		}

		// Token: 0x0600D9FF RID: 55807 RVA: 0x0055888C File Offset: 0x00556A8C
		internal void UpdateEntityInstance(string bdcid, SPListItem itemToUpdate, IDictionary dictFieldValues)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.EditListItems);
			IEntityInstance entityInstance;
			if (itemToUpdate == null || itemToUpdate.EntityInstance == null)
			{
				entityInstance = this.GetEntityInstance(bdcid);
			}
			else
			{
				entityInstance = itemToUpdate.EntityInstance;
			}
			if (entityInstance == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_CannotFindInstanceToUpdate", new object[] { bdcid, this.EntityNamespace, this.EntityName }));
			}
			this.FillEntityInstanceFieldValues(bdcid, itemToUpdate, entityInstance, dictFieldValues);
			try
			{
				entityInstance.Update();
			}
			catch (CommunicationException ex)
			{
				string @string = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				ULS.SendTraceTag(1418522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0} : Exception was: {1}", new object[]
				{
					@string,
					ex.ToString()
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
				throw new SPException(@string, ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1680880237U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
				{
					"Failed to update entity instance with fields for the entity with EntityNamespace '",
					this.EntityNamespace,
					"' EntityName '",
					this.EntityName,
					"'.",
					(ex2 == null) ? "" : (" Exception was: " + ex2.ToString())
				}));
				string string2 = SPResource.GetString("ExternalDataLists_FailedUpdateWithFields", new object[] { this.EntityName, this.EntityNamespace, ex2.Message });
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, string2);
				SPException ex3 = new SPException(string2, ex2);
				throw ex3;
			}
		}

		// Token: 0x0600DA00 RID: 55808 RVA: 0x00558A40 File Offset: 0x00556C40
		internal Identity FindMatchingEntity(string fldnm, object objFieldValue, SPListDataSource.CompareDelegate cmpdel)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.ViewListItems);
			Identity identity = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.FindMatchingEntity: EntityNamespace '{0}' Entity '{1}' Field '{2}' Value '{3}'.", new object[]
			{
				this.EntityNamespace,
				this.EntityName,
				fldnm,
				(objFieldValue != null) ? objFieldValue.ToString() : "<null>"
			});
			ULS.SendTraceTag(1651600184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				identity = this.FindMatchingEntityInternal(fldnm, objFieldValue, cmpdel);
			}
			return identity;
		}

		// Token: 0x0600DA01 RID: 55809 RVA: 0x00558AFC File Offset: 0x00556CFC
		private Identity FindMatchingEntityInternal(string fieldName, object objFieldValue, SPListDataSource.CompareDelegate cmpdel)
		{
			Identity identity = null;
			IEntity entity = this.Entity;
			bool flag = fieldName == "BdcIdentity";
			try
			{
				IFilterCollection defaultFinderFilters = entity.GetDefaultFinderFilters();
				foreach (IFilter filter in defaultFinderFilters)
				{
					if (filter.FilterDescriptor.FilterField == fieldName && filter.FilterDescriptor.Type == FilterType.Comparison)
					{
						ComparisonFilter comparisonFilter = filter as ComparisonFilter;
						if (comparisonFilter != null && comparisonFilter.Operator == ComparisonFilter.Comparator.Equals)
						{
							comparisonFilter.Value = objFieldValue;
						}
					}
				}
				bool flag2 = false;
				using (IEntityInstanceEnumerator entityInstanceEnumerator = entity.FindFiltered(defaultFinderFilters, this.LobSystemInstance))
				{
					try
					{
						string text = SPExternalList.ComputeBdcFieldNameFromSPFieldName(this.ParentList.ParentWeb, fieldName);
						while (entityInstanceEnumerator.MoveNext())
						{
							IEntityInstance entityInstance = entityInstanceEnumerator.Current;
							if (entityInstance != null)
							{
								if (objFieldValue != null && !flag2)
								{
									if (!flag)
									{
										Type typeByDotNotation = FieldValueHelpers.GetTypeByDotNotation(entityInstance.ViewDefinition, text);
										if (objFieldValue.GetType() != typeByDotNotation)
										{
											try
											{
												string text2 = (string)Convert.ChangeType(objFieldValue, typeof(string), CultureInfo.CurrentCulture);
												objFieldValue = BdcClientUtil.ChangeType(text2, typeByDotNotation, CultureInfo.CurrentCulture);
											}
											catch
											{
											}
										}
									}
									flag2 = true;
								}
								object obj;
								if (!flag)
								{
									string text3 = Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(text);
									obj = entityInstance[text3];
								}
								else
								{
									obj = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.EncodeEntityInstanceId(entityInstance.GetIdentity().GetIdentifierValues());
								}
								if (cmpdel("Equal", obj, objFieldValue))
								{
									identity = entityInstance.GetIdentity();
									break;
								}
							}
						}
					}
					finally
					{
						if (entityInstanceEnumerator != null)
						{
							entityInstanceEnumerator.Close();
						}
					}
				}
			}
			catch (CommunicationException ex)
			{
				string @string = SPResource.GetString("BDC_ServiceInternalError", new object[0]);
				ULS.SendTraceTag(1418523U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0} : Exception was: {1}", new object[]
				{
					@string,
					ex.ToString()
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
				throw new SPException(@string, ex);
			}
			catch (Exception)
			{
				string string2 = SPResource.GetString("WorkflowExternalDataFindListItemError", new object[0]);
				ULS.SendTraceTag(1701589624U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { string2 });
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, string2);
				throw;
			}
			if (identity == null)
			{
				string string3 = SPResource.GetString("WorkflowExternalDataFindListItemError", new object[0]);
				ULS.SendTraceTag(1701589625U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", new object[] { string3 });
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, string3);
			}
			return identity;
		}

		// Token: 0x0600DA02 RID: 55810 RVA: 0x00558E2C File Offset: 0x0055702C
		internal object GetFieldValue(Identity idEntityInstance, string fldnm)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.ViewListItems);
			object obj = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.GetFieldValue: EntityNamespace '{0}' Entity '{1}' Identity '{2}' Field '{3}'.", new object[]
			{
				this.EntityNamespace,
				this.EntityName,
				idEntityInstance.Serialize(),
				fldnm
			});
			ULS.SendTraceTag(1651600185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				IEntityInstance entityInstance = this.Entity.FindSpecific(idEntityInstance, this.LobSystemInstance);
				string text2 = SPExternalList.ComputeBdcFieldNameFromSPFieldName(this.ParentList.ParentWeb, fldnm);
				string text3 = Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(text2);
				obj = entityInstance[text3];
			}
			return obj;
		}

		// Token: 0x0600DA03 RID: 55811 RVA: 0x00558F14 File Offset: 0x00557114
		internal Identity GetNewItemValidIdentity(IDictionary dictItemProperties)
		{
			Identity identity = null;
			IEntity entity = this.Entity;
			int identifierCount = entity.GetIdentifierCount();
			if (0 < identifierCount)
			{
				object[] array = new object[identifierCount];
				IIdentifierCollection identifiers = entity.GetIdentifiers();
				bool flag = false;
				for (int i = 0; i < identifierCount; i++)
				{
					if (!dictItemProperties.Contains(identifiers[i].Name))
					{
						flag = true;
						break;
					}
					array[i] = dictItemProperties[identifiers[i].Name];
				}
				if (!flag)
				{
					identity = new Identity(array);
				}
			}
			return identity;
		}

		// Token: 0x0600DA04 RID: 55812 RVA: 0x00558F98 File Offset: 0x00557198
		internal void FillOneFieldValue(SPField fld, IView view, string bdcfldnm, object objRawFieldValue, IFieldValueDictionary dictFields)
		{
			object obj = null;
			string text = Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(bdcfldnm);
			if (objRawFieldValue != null)
			{
				ITypeDescriptor typeDescriptorByDotNotation = FieldValueHelpers.GetTypeDescriptorByDotNotation(view, text);
				INamedPropertyDictionary properties = typeDescriptorByDotNotation.GetProperties();
				Type dotNetType = typeDescriptorByDotNotation.GetParameter().TypeReflector.GetDotNetType(typeDescriptorByDotNotation);
				object obj2 = null;
				string text2 = objRawFieldValue as string;
				if (properties.TryGetValue("SPCustomFieldType", out obj2) && text2 != null)
				{
					if (fld.Type == SPFieldType.Geolocation && dotNetType != null && dotNetType == typeof(string) && text2 != null)
					{
						obj = fld.GetValidatedString(text2);
					}
					else
					{
						obj = fld.GetFieldValue(text2);
					}
				}
				else if (dotNetType != null)
				{
					try
					{
						bool flag = false;
						if (SPListDataSource.IsDateTimeType(dotNetType) && text2 != null)
						{
							DateTime dateTime;
							flag = DateTime.TryParse(text2, out dateTime);
							if (flag)
							{
								dateTime = dateTime.ToUniversalTime();
								obj = dateTime;
							}
						}
						if (!flag)
						{
							obj = BdcClientUtil.ChangeType(objRawFieldValue, dotNetType, CultureInfo.InvariantCulture);
						}
					}
					catch (Exception ex)
					{
						string text3 = ((objRawFieldValue != null) ? objRawFieldValue.ToString() : "(null)");
						this.LogInvalidFieldValue(ex, dotNetType, text3, bdcfldnm);
						if (ex is InvalidCastException || ex is FormatException || ex is OverflowException)
						{
							string @string = SPResource.GetString("ExternalDataLists_FieldValueConversionFailed", new object[] { text3, dotNetType.FullName, bdcfldnm, this.EntityName, this.EntityNamespace, ex.Message });
							SPException ex2 = new SPException(@string, ex);
							throw ex2;
						}
						throw;
					}
				}
			}
			dictFields[text] = obj;
		}

		// Token: 0x0600DA05 RID: 55813 RVA: 0x00559144 File Offset: 0x00557344
		internal void FillEntityInstanceFieldValues(string bdcidItemToUpdate, SPListItem itemToUpdate, IEntityInstance entinstItemToFill, IDictionary dictValues)
		{
			IView viewDefinition = entinstItemToFill.ViewDefinition;
			SPWeb parentWeb = this.ParentList.ParentWeb;
			foreach (object obj in dictValues)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = dictionaryEntry.Key as string;
				string text2 = SPExternalList.ComputeBdcFieldNameFromSPFieldName(parentWeb, text);
				object value = dictionaryEntry.Value;
				SPField spfield = null;
				if (itemToUpdate != null)
				{
					spfield = itemToUpdate.Fields.GetField(text, false);
					if (spfield == null)
					{
						throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_FieldToUpdateNotFoundOnItem", new object[] { text2, bdcidItemToUpdate, this.EntityNamespace, this.EntityName }));
					}
				}
				if (!text.StartsWith("bdilid_", StringComparison.Ordinal))
				{
					SPBusinessDataField spbusinessDataField = spfield as SPBusinessDataField;
					if (spbusinessDataField != null)
					{
						this.FillBusinessDataForeignKeyFields(spbusinessDataField, entinstItemToFill, dictValues, false);
					}
					else
					{
						ULS.SendTraceTag(1664639850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting the field '{0}' to value '{1}'.", new object[]
						{
							text,
							(value != null) ? value.ToString() : "(null)"
						});
						this.FillOneFieldValue(spfield, viewDefinition, text2, value, entinstItemToFill);
					}
				}
			}
		}

		// Token: 0x0600DA06 RID: 55814 RVA: 0x005592A8 File Offset: 0x005574A8
		internal void UpdateItem(SPListItem itemToUpdate, IDictionary dictValues)
		{
			if (!this.SupportsUpdate)
			{
				throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_UpdateNotSupported", new object[] { this.SpecificFinderName, this.EntityNamespace, this.EntityName }));
			}
			string text = (string)itemToUpdate["BdcIdentity"];
			this.UpdateEntityInstance(text, itemToUpdate, dictValues);
		}

		// Token: 0x0600DA07 RID: 55815 RVA: 0x0055930C File Offset: 0x0055750C
		internal void DeleteItem(string bdcid)
		{
			this.CheckUserIsAuthorized(SPBasePermissions.DeleteListItems);
			if (!this.SupportsDelete)
			{
				throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_DeleteNotSupported", new object[] { this.SpecificFinderName, this.EntityNamespace, this.EntityName }));
			}
			string text = string.Format(CultureInfo.InvariantCulture, "SPListDataSource.DeleteItem: EntityNamespace '{0}' Entity '{1}' Identity '{2}'.", new object[] { this.EntityNamespace, this.EntityName, bdcid });
			ULS.SendTraceTag(1651600433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			using (new SPMonitoredScope(text, 60000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(0)
			}))
			{
				IEntityInstance entityInstance = this.GetEntityInstance(bdcid);
				if (entityInstance == null)
				{
					throw new InvalidOperationException(SPResource.GetString("ExternalDataLists_CannotFindInstanceToDelete", new object[] { bdcid, this.EntityNamespace, this.EntityName }));
				}
				entityInstance.Delete();
			}
		}

		// Token: 0x0600DA08 RID: 55816 RVA: 0x0055942C File Offset: 0x0055762C
		internal void CheckUserIsAuthorized(SPBasePermissions perms)
		{
			bool flag = this.ParentList.DoesUserHavePermissions(perms);
			if (flag && !this.ImpersonatingRemoteUser())
			{
				flag = BdcClientUtil.CheckSupportedAuthConfiguration(this.LobSystemInstance);
				if (!flag)
				{
					ULS.SendTraceTag(1731685685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "External List: User passes list permissions check, but an unsupported authentication configuration was identified. Operation disallowed.");
				}
			}
			if (!flag)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}

		// Token: 0x0600DA09 RID: 55817 RVA: 0x00559484 File Offset: 0x00557684
		private static void EnsurePropertyWhiteListDict()
		{
			if (SPListDataSource.s_dictpropWhiteList == null)
			{
				Interlocked.CompareExchange<Dictionary<string, bool>>(ref SPListDataSource.s_dictpropWhiteList, new Dictionary<string, bool>
				{
					{ "MetadataCatalogFileName", true },
					{ "LobSystemInstance", true },
					{ "EntityNamespace", true },
					{ "Entity", true },
					{ "SpecificFinder", true }
				}, null);
			}
		}

		// Token: 0x0600DA0A RID: 55818 RVA: 0x005594E8 File Offset: 0x005576E8
		internal static IMethodInstance GetDefaultFinderForViewGroup(IEntity entity, string sSpecificFinderName)
		{
			IView specificFinderView = entity.GetSpecificFinderView(sSpecificFinderName);
			foreach (IMethodInstance methodInstance in entity.GetMethodInstances(MethodInstanceType.Finder).Values)
			{
				IView finderView = entity.GetFinderView(methodInstance.Name);
				if (methodInstance.IsDefault && SPExternalList.MethodInViewGroup(entity, methodInstance, finderView, specificFinderView))
				{
					return methodInstance;
				}
			}
			return null;
		}

		// Token: 0x0600DA0B RID: 55819 RVA: 0x00559568 File Offset: 0x00557768
		private IFieldCollection GetFieldCollectionFromEntity()
		{
			IEntity entity = this.Entity;
			IMethodInstance methodInstance = entity.GetMethodInstance(this.SpecificFinderName, MethodInstanceType.SpecificFinder);
			IView specificFinderView = entity.GetSpecificFinderView(methodInstance.Name);
			return specificFinderView.Fields;
		}

		// Token: 0x0600DA0C RID: 55820 RVA: 0x005595A0 File Offset: 0x005577A0
		private void SetFilterValues(string sFinderName, IFilterCollection filtcoll, XmlNodeList xnlFilters)
		{
			Dictionary<string, IFilter> dictionary = new Dictionary<string, IFilter>(filtcoll.Count);
			foreach (IFilter filter in filtcoll)
			{
				dictionary.Add(filter.FilterDescriptor.Name, filter);
			}
			foreach (object obj in xnlFilters)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Value");
				if (text2 != null)
				{
					IFilter filter2 = null;
					bool flag = dictionary.TryGetValue(text, out filter2);
					if (flag)
					{
						this.SetFilterValue(sFinderName, text, filter2, text2);
					}
					else
					{
						ULS.SendTraceTag(1664443762U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "External List: Attempt to set Filter '{0}' to value '{1}', but no Filter by that name exists on Method '{2}' in Entity '{3}' of EntityNamespace '{4}'. Skipping its configuration. This will likely result in performance degradation.", new object[] { text, text2, sFinderName, this.EntityName, this.EntityNamespace });
						string @string = SPResource.GetString("FilterNotFoundOnMethod", new object[] { text, text2, sFinderName, this.EntityName, this.EntityNamespace });
						BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
					}
				}
			}
		}

		// Token: 0x0600DA0D RID: 55821 RVA: 0x00559720 File Offset: 0x00557920
		private void SetFilterValue(string sFinderName, string sFilterName, IFilter filt, string sValue)
		{
			IUserInputFilter userInputFilter = filt as IUserInputFilter;
			if (userInputFilter == null)
			{
				ULS.SendTraceTag(1701131619U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: The given filter '{0}' on Method '{1}' in Entity '{2}' of EntityNamespace '{4}' is not a user input filter. Skipping its configuration. This may result in performance degradation.", new object[] { sFilterName, sFinderName, this.EntityName, this.EntityNamespace });
				string @string = SPResource.GetString("FilterIsNotUserInput", new object[] { sFilterName, sFinderName, this.EntityName, this.EntityNamespace });
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
				return;
			}
			if (userInputFilter.ValueCount > 1)
			{
				ULS.SendTraceTag(960061749U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "External List: The Filter '{0}' for Finder '{1}' in Entity '{2}' of EntityNamespace '{3}' takes more than one value ({4}). Skipping its configuration. This may result in performance degradation.", new object[] { sFilterName, sFinderName, this.EntityName, this.EntityNamespace, userInputFilter.ValueCount });
				string string2 = SPResource.GetString("FilterIsMultiValued", new object[] { sFilterName, sFinderName, this.EntityName, this.EntityNamespace, userInputFilter.ValueCount });
				BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, string2);
				return;
			}
			WildcardFilter wildcardFilter = filt as WildcardFilter;
			if (wildcardFilter != null)
			{
				wildcardFilter.SystemIndependentValue = sValue;
				return;
			}
			Type valueType = userInputFilter.GetValueType();
			object obj = null;
			if (SPListDataSource.IsDateTimeType(valueType))
			{
				DateTimeStyles dateTimeStyles = DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.AllowInnerWhite | DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal;
				DateTime dateTime;
				if (DateTime.TryParse(sValue, CultureInfo.InvariantCulture, dateTimeStyles, out dateTime))
				{
					obj = dateTime;
				}
			}
			if (obj == null)
			{
				try
				{
					obj = BdcClientUtil.ChangeType(sValue, valueType, CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException ex)
				{
					this.LogInvalidQueryValue(ex, userInputFilter, valueType, sValue);
				}
				catch (FormatException ex2)
				{
					this.LogInvalidQueryValue(ex2, userInputFilter, valueType, sValue);
				}
				catch (OverflowException ex3)
				{
					this.LogInvalidQueryValue(ex3, userInputFilter, valueType, sValue);
				}
			}
			ComparisonFilter comparisonFilter = userInputFilter as ComparisonFilter;
			if (comparisonFilter != null)
			{
				comparisonFilter.Value = obj;
				return;
			}
			EqualsFilter equalsFilter = userInputFilter as EqualsFilter;
			if (equalsFilter != null)
			{
				equalsFilter.Value = obj;
				return;
			}
			SortingFilter sortingFilter = userInputFilter as SortingFilter;
			if (sortingFilter != null)
			{
				sortingFilter.Value = obj;
				return;
			}
			LimitFilter limitFilter = userInputFilter as LimitFilter;
			if (limitFilter != null)
			{
				uint num = 0U;
				if (uint.TryParse(sValue, out num))
				{
					limitFilter.Value = num;
					return;
				}
			}
			else
			{
				PageNumberFilter pageNumberFilter = userInputFilter as PageNumberFilter;
				if (pageNumberFilter != null)
				{
					uint num2 = 0U;
					if (uint.TryParse(sValue, out num2))
					{
						pageNumberFilter.Value = num2;
					}
				}
			}
		}

		// Token: 0x0600DA0E RID: 55822 RVA: 0x005599AC File Offset: 0x00557BAC
		private void LogInvalidFieldValue(Exception ex, Type typeField, string sFieldValue, string sFieldName)
		{
			ULS.SendTraceTag(1668231478U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
			{
				"Unable to convert field value '",
				sFieldValue,
				"' to type '",
				typeField.FullName,
				"' for the entity with EntityNamespace '",
				this.EntityNamespace,
				"' EntityName '",
				this.EntityName,
				"'.",
				(ex == null) ? "" : (" Exception was: " + ex.ToString())
			}));
			string @string = SPResource.GetString("InvalidFieldValueOrTypeMismatch", new object[]
			{
				sFieldName,
				typeField.FullName,
				this.EntityName,
				this.EntityNamespace,
				(ex != null) ? ex.Message : string.Empty
			});
			BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
		}

		// Token: 0x0600DA0F RID: 55823 RVA: 0x00559A94 File Offset: 0x00557C94
		private void LogInvalidQueryValue(Exception ex, IFilter filter, Type filterValueType, string filterValue)
		{
			ULS.SendTraceTag(960061750U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
			{
				"Unable to convert query value '",
				filterValue,
				"' to type '",
				filterValueType.FullName,
				"' for the '",
				filter.FilterDescriptor.Name,
				"' filter of the entity with EntityNamespace '",
				this.EntityNamespace,
				"' EntityName '",
				this.EntityName,
				"'.",
				(ex == null) ? "" : (" Exception was: " + ex.ToString())
			}));
			string @string = SPResource.GetString("InvalidFilterValue", new object[]
			{
				filter.FilterDescriptor.Name,
				filterValueType.FullName,
				this.EntityName,
				this.EntityNamespace,
				(ex != null) ? ex.Message : string.Empty
			});
			BdcClientUtil.LogBcsErrorToUsageProvider(this.Entity.Catalog, @string);
		}

		// Token: 0x0600DA10 RID: 55824 RVA: 0x00559BA0 File Offset: 0x00557DA0
		private void FillBusinessDataForeignKeyFields(SPBusinessDataField bdil, IFieldValueDictionary dictFields, IDictionary dictValues, bool fForCreate)
		{
			ULS.SendTraceTag(1718760310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting the foreign key fields for a BDIL '{0}'.", new object[] { bdil.InternalName });
			string text = (string)dictValues[bdil.RelatedField];
			object[] array = null;
			IView view = (fForCreate ? this.m_viewCreator : this.m_viewUpdater);
			if (!string.IsNullOrEmpty(text))
			{
				array = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId(text);
			}
			List<AssociationFieldInfo.ForeignKeyFieldInfo> foreignKeyFields = bdil.AssociationInfo.ForeignKeyFields;
			SPWeb parentWeb = bdil.ParentList.ParentWeb;
			foreach (AssociationFieldInfo.ForeignKeyFieldInfo foreignKeyFieldInfo in foreignKeyFields)
			{
				IField localEntityField = foreignKeyFieldInfo.LocalEntityField;
				string text2 = SPExternalList.ComputeBdcFieldNameFromSPFieldName(parentWeb, localEntityField.Name);
				object obj = null;
				if (array != null)
				{
					obj = array[foreignKeyFieldInfo.ForeignEntityIdentifierIndex];
				}
				ULS.SendTraceTag(1718760311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Setting the foreign key field '{0}' to value '{1}'.", new object[]
				{
					localEntityField.Name,
					(obj == null) ? "(null)" : obj.ToString()
				});
				this.FillOneFieldValue(bdil, view, text2, obj, dictFields);
			}
		}

		// Token: 0x0600DA11 RID: 55825 RVA: 0x00559CE0 File Offset: 0x00557EE0
		private static bool IsDateTimeType(Type typeCandidate)
		{
			return typeCandidate == typeof(DateTime) || typeCandidate == typeof(DateTime?);
		}

		// Token: 0x0600DA12 RID: 55826 RVA: 0x00559D08 File Offset: 0x00557F08
		private bool ImpersonatingRemoteUser()
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent(true);
			return current != null && !SPSecurity.ImpersonatingSelf;
		}

		// Token: 0x04008A00 RID: 35328
		private const uint c_cmsMaximumExpectedExecutionTime = 60000U;

		// Token: 0x04008A01 RID: 35329
		private static readonly DateTime DateMinSuported = new DateTime(1900, 1, 1);

		// Token: 0x04008A02 RID: 35330
		private static readonly DateTime DateMaxSupported = new DateTime(8900, 12, 31);

		// Token: 0x04008A03 RID: 35331
		private static Dictionary<string, bool> s_dictpropWhiteList;

		// Token: 0x04008A04 RID: 35332
		private SPList m_listParent;

		// Token: 0x04008A05 RID: 35333
		private Dictionary<string, string> m_dictprop;

		// Token: 0x04008A06 RID: 35334
		private uint m_entid;

		// Token: 0x04008A07 RID: 35335
		private IEntity m_entity;

		// Token: 0x04008A08 RID: 35336
		private bool m_fEntityOffline;

		// Token: 0x04008A09 RID: 35337
		private bool m_fCapabilitiesDetermined;

		// Token: 0x04008A0A RID: 35338
		private bool m_fSupportsCreate;

		// Token: 0x04008A0B RID: 35339
		private bool m_fSupportsRead;

		// Token: 0x04008A0C RID: 35340
		private bool m_fSupportsUpdate;

		// Token: 0x04008A0D RID: 35341
		private bool m_fSupportsDelete;

		// Token: 0x04008A0E RID: 35342
		private bool m_fSupportsQuery;

		// Token: 0x04008A0F RID: 35343
		private bool m_fHasCreator;

		// Token: 0x04008A10 RID: 35344
		private bool m_fHasUpdater;

		// Token: 0x04008A11 RID: 35345
		private bool m_fHasSubscriber;

		// Token: 0x04008A12 RID: 35346
		private bool m_fHasUnsubscriber;

		// Token: 0x04008A13 RID: 35347
		private IMethodInstance m_mthdinstCreator;

		// Token: 0x04008A14 RID: 35348
		private IMethodInstance m_mthdinstUpdater;

		// Token: 0x04008A15 RID: 35349
		private IView m_viewCreator;

		// Token: 0x04008A16 RID: 35350
		private IView m_viewUpdater;

		// Token: 0x020014F4 RID: 5364
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public static class BDCProperties
		{
			// Token: 0x04008A17 RID: 35351
			public const string MetadataCatalogFileName = "MetadataCatalogFileName";

			// Token: 0x04008A18 RID: 35352
			public const string LobSystemInstance = "LobSystemInstance";

			// Token: 0x04008A19 RID: 35353
			public const string EntityNamespace = "EntityNamespace";

			// Token: 0x04008A1A RID: 35354
			public const string Entity = "Entity";

			// Token: 0x04008A1B RID: 35355
			public const string SpecificFinder = "SpecificFinder";
		}

		// Token: 0x020014F5 RID: 5365
		// (Invoke) Token: 0x0600DA15 RID: 55829
		internal delegate bool CompareDelegate(string verb, object lValue, object rvalue);
	}
}
