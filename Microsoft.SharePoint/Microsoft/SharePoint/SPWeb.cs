using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x02001709 RID: 5897
	[Upgradable]
	[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
	[ClientCallableType(Name = "Web", ServerTypeId = "{A489ADD2-5D3A-4de8-9445-49259462DCEB}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", EntityKeyPropertyNames = "ID", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/web")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWeb : SPSecurableObject, IDisposable
	{
		// Token: 0x170049DA RID: 18906
		// (get) Token: 0x0600F0D0 RID: 61648 RVA: 0x005E3C4B File Offset: 0x005E1E4B
		// (set) Token: 0x0600F0D1 RID: 61649 RVA: 0x005E3C53 File Offset: 0x005E1E53
		internal bool IsGhosted { get; set; }

		// Token: 0x170049DB RID: 18907
		// (get) Token: 0x0600F0D2 RID: 61650 RVA: 0x005E3C5C File Offset: 0x005E1E5C
		// (set) Token: 0x0600F0D3 RID: 61651 RVA: 0x005E3C64 File Offset: 0x005E1E64
		internal SPTemplateFileType FileType { get; set; }

		// Token: 0x170049DC RID: 18908
		// (get) Token: 0x0600F0D4 RID: 61652 RVA: 0x005E3C6D File Offset: 0x005E1E6D
		[Obsolete("DataRetrievalServicesSettings is obsolete.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPDataRetrievalServicesSettings DataRetrievalServicesSettings
		{
			get
			{
				return new SPDataRetrievalServicesSettings(this);
			}
		}

		// Token: 0x0600F0D5 RID: 61653 RVA: 0x005E3C78 File Offset: 0x005E1E78
		internal SPWeb(SPSite site, string url)
		{
			this.SPWebConstructor(site, url, false, null);
		}

		// Token: 0x0600F0D6 RID: 61654 RVA: 0x005E3D04 File Offset: 0x005E1F04
		internal SPWeb(SPSite site, SPResourcePath path)
		{
			this.SPWebConstructor(site, path.DecodedUrl, path, false, null);
		}

		// Token: 0x0600F0D7 RID: 61655 RVA: 0x005E3D98 File Offset: 0x005E1F98
		internal SPWeb(SPSite site, string url, bool bExactWebUrl)
		{
			this.SPWebConstructor(site, url, bExactWebUrl, null);
		}

		// Token: 0x0600F0D8 RID: 61656 RVA: 0x005E3E24 File Offset: 0x005E2024
		internal SPWeb(SPSite site, SPResourcePath path, bool bExactWebUrl)
		{
			this.SPWebConstructor(site, SPHttpUtility.UrlPathEncode(path.DecodedUrl, false), path, bExactWebUrl, null);
		}

		// Token: 0x0600F0D9 RID: 61657 RVA: 0x005E3EBC File Offset: 0x005E20BC
		internal SPWeb(SPSite site, string url, bool bExactWebUrl, bool bInit)
		{
			this.SPWebConstructor(site, url, bExactWebUrl, null);
			if (bInit)
			{
				this.InitWeb();
			}
		}

		// Token: 0x0600F0DA RID: 61658 RVA: 0x005E3F54 File Offset: 0x005E2154
		internal SPWeb(SPSite site, SPResourcePath path, bool bExactWebUrl, bool bInit)
		{
			this.SPWebConstructor(site, SPHttpUtility.UrlPathEncode(path.DecodedUrl, false), path, bExactWebUrl, null);
			if (bInit)
			{
				this.InitWeb();
			}
		}

		// Token: 0x0600F0DB RID: 61659 RVA: 0x005E3FF8 File Offset: 0x005E21F8
		internal SPWeb(SPSite site, string url, bool bExactWebUrl, SPRequest request)
		{
			this.SPWebConstructor(site, url, bExactWebUrl, request);
		}

		// Token: 0x0600F0DC RID: 61660 RVA: 0x005E4084 File Offset: 0x005E2284
		internal SPWeb(SPSite site, SPResourcePath path, bool bExactWebUrl, SPRequest request)
		{
			this.SPWebConstructor(site, path.DecodedUrl, path, bExactWebUrl, request);
		}

		// Token: 0x0600F0DD RID: 61661 RVA: 0x005E4118 File Offset: 0x005E2318
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		private void SPWebConstructor(SPSite site, string url, bool bExactWebUrl, SPRequest request)
		{
			string text = url;
			if (text != null)
			{
				string text2 = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(url, false);
				text = SPHttpUtility.UrlPathDecode(text2, true);
			}
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			this.SPWebConstructor(site, url, spresourcePath, bExactWebUrl, request);
		}

		// Token: 0x0600F0DE RID: 61662 RVA: 0x005E4150 File Offset: 0x005E2350
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		private void SPWebConstructor(SPSite site, string url, SPResourcePath path, bool bExactWebUrl, SPRequest request)
		{
			this.m_Site = site;
			this.m_strDefaultUrl = url;
			this.m_strDefaultPath = path;
			this.m_Request = request;
			this.m_bExactWebUrl = bExactWebUrl;
			site.AddToOpenedWebs(this);
			this.m_RequestOwnedByThisWeb = request == null;
			if (this.m_Request != null)
			{
				this.m_RequestId = request.m_AllocationId;
			}
		}

		// Token: 0x0600F0DF RID: 61663 RVA: 0x005E41AC File Offset: 0x005E23AC
		public void Close()
		{
			if (this.m_closed)
			{
				return;
			}
			if (this.m_bFirstUniqueAncestorWebInited && this.m_FirstUniqueAncestorWeb != null && !object.ReferenceEquals(this.m_FirstUniqueAncestorWeb, this))
			{
				this.m_FirstUniqueAncestorWeb.Dispose();
				this.m_bFirstUniqueAncestorWebInited = false;
				this.m_FirstUniqueAncestorWeb = null;
			}
			if (this.m_Site != null && this == this.m_Site.m_rootWeb)
			{
				this.m_Site.ResetRootWebOnDispose();
			}
			if (this.m_ctsAll != null)
			{
				foreach (object obj in this.m_ctsAll)
				{
					SPContentType spcontentType = (SPContentType)obj;
					spcontentType.CloseWebAsNecessary();
				}
			}
			this.Invalidate(SPContentTypeClass.Field);
			this.Invalidate(SPContentTypeClass.Type);
			if (this.m_Site != null)
			{
				this.m_Site.RemoveFromOpenedWebs(this);
			}
			if (this.m_AppTiles != null)
			{
				((IDisposable)this.m_AppTiles).Dispose();
				this.m_AppTiles = null;
			}
			this.Invalidate();
			this.m_closed = true;
		}

		// Token: 0x0600F0E0 RID: 61664 RVA: 0x005E42B8 File Offset: 0x005E24B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x170049DD RID: 18909
		// (get) Token: 0x0600F0E1 RID: 61665 RVA: 0x005E42C0 File Offset: 0x005E24C0
		public SPListCollection Lists
		{
			get
			{
				if (this.m_Lists == null)
				{
					this.m_Lists = new SPListCollection(this);
				}
				return this.m_Lists;
			}
		}

		// Token: 0x170049DE RID: 18910
		// (get) Token: 0x0600F0E2 RID: 61666 RVA: 0x005E42DC File Offset: 0x005E24DC
		[ClientCallable(Name = "Lists")]
		internal SPListCollection Lists_Client
		{
			get
			{
				if (this.m_Lists == null)
				{
					this.m_Lists = new SPListCollection(this);
					this.m_Lists.IncludeRootFolder = true;
				}
				return this.m_Lists;
			}
		}

		// Token: 0x170049DF RID: 18911
		// (get) Token: 0x0600F0E3 RID: 61667 RVA: 0x005E4304 File Offset: 0x005E2504
		[ClientCallableProperty(Name = "AppTiles")]
		internal SPAppTileCollection AppTiles
		{
			get
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TouchAppTeamSiteMode))
				{
					if (this.m_AppTiles == null)
					{
						this.m_AppTiles = new SPAppTileCollection(this);
					}
					return this.m_AppTiles;
				}
				ULS.SendTraceTag(5269151U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The TouchAppTeamSiteMode flight is not enabled - throwing exception accordingly.");
				throw new NotImplementedException();
			}
		}

		// Token: 0x170049E0 RID: 18912
		// (get) Token: 0x0600F0E4 RID: 61668 RVA: 0x005E435A File Offset: 0x005E255A
		[ClientCallable]
		public SPFolder RootFolder
		{
			get
			{
				return new SPFolder(this, SPResourcePath.EmptyPath, false, Guid.Empty);
			}
		}

		// Token: 0x170049E1 RID: 18913
		// (get) Token: 0x0600F0E5 RID: 61669 RVA: 0x005E4370 File Offset: 0x005E2570
		public bool Exists
		{
			get
			{
				bool flag = false;
				try
				{
					this.InitWebPublic();
					flag = true;
				}
				catch (FileNotFoundException)
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x170049E2 RID: 18914
		// (get) Token: 0x0600F0E6 RID: 61670 RVA: 0x005E43A0 File Offset: 0x005E25A0
		public SPFileCollection Files
		{
			get
			{
				return this.RootFolder.Files;
			}
		}

		// Token: 0x170049E3 RID: 18915
		// (get) Token: 0x0600F0E7 RID: 61671 RVA: 0x005E43AD File Offset: 0x005E25AD
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPFolderCollection Folders
		{
			get
			{
				return this.RootFolder.SubFolders;
			}
		}

		// Token: 0x170049E4 RID: 18916
		// (get) Token: 0x0600F0E8 RID: 61672 RVA: 0x005E43BC File Offset: 0x005E25BC
		public SPModuleCollection Modules
		{
			get
			{
				if (this.m_modules != null)
				{
					return this.m_modules;
				}
				SPModuleCollection spmoduleCollection;
				try
				{
					object obj;
					object obj2;
					object obj3;
					this.Request.GetModules(this.Url, out obj, out obj2, out obj3);
					string[] array = (string[])obj;
					string[] array2 = (string[])obj2;
					bool[] array3 = (bool[])obj3;
					int num = array.Length;
					SPModule[] array4 = new SPModule[num];
					for (int i = 0; i < num; i++)
					{
						array4[i] = new SPModule(this, array[i], array2[i], array3[i]);
					}
					spmoduleCollection = (this.m_modules = new SPModuleCollection(this, array4));
				}
				catch (Exception)
				{
					spmoduleCollection = (this.m_modules = new SPModuleCollection(this, null));
				}
				return spmoduleCollection;
			}
		}

		// Token: 0x170049E5 RID: 18917
		// (get) Token: 0x0600F0E9 RID: 61673 RVA: 0x005E4480 File Offset: 0x005E2680
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public SPWebCollection Webs
		{
			get
			{
				if (this.m_Webs == null)
				{
					this.m_Webs = new SPWebCollection(new SPWeb.SPWebCollectionProvider(this), this.m_guidId);
				}
				return this.m_Webs;
			}
		}

		// Token: 0x170049E6 RID: 18918
		// (get) Token: 0x0600F0EA RID: 61674 RVA: 0x005E44A8 File Offset: 0x005E26A8
		[ClientCallable(Name = "WebInfos", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPWebInformationCollection Webs_Client
		{
			get
			{
				if (this.m_webInformations == null)
				{
					SPWebCollection subwebsForCurrentUser = this.GetSubwebsForCurrentUser();
					this.m_webInformations = new SPWebInformationCollection(subwebsForCurrentUser);
					foreach (object obj in subwebsForCurrentUser)
					{
						SPWeb spweb = (SPWeb)obj;
						using (spweb)
						{
							SPWebInformation spwebInformation = new SPWebInformation(spweb.Created, spweb.Description, spweb.ID, spweb.Language, spweb.LastItemModifiedDate, spweb.Title, spweb.WebTemplateId, spweb.ServerRelativeUrl, spweb.WebTemplate, spweb.Configuration, null);
							this.m_webInformations.Add(spwebInformation);
						}
					}
				}
				return this.m_webInformations;
			}
		}

		// Token: 0x170049E7 RID: 18919
		// (get) Token: 0x0600F0EB RID: 61675 RVA: 0x005E4594 File Offset: 0x005E2794
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPFeatureCollection Features
		{
			get
			{
				if (this.m_Features == null)
				{
					SPFeatureCollection spfeatureCollection = new SPFeatureCollection(this);
					this.m_Features = spfeatureCollection;
				}
				return this.m_Features;
			}
		}

		// Token: 0x0600F0EC RID: 61676 RVA: 0x005E45BD File Offset: 0x005E27BD
		internal void ClearFeatures()
		{
			this.ClearFeatureSessionCache(SPFeatureScope.Web);
			this.m_Features = null;
		}

		// Token: 0x0600F0ED RID: 61677 RVA: 0x005E45CD File Offset: 0x005E27CD
		internal void ClearFeatureSessionCache(SPFeatureScope scope)
		{
			this.Request.ClearFeatureSessionCache(this.Url, (int)scope);
		}

		// Token: 0x0600F0EE RID: 61678 RVA: 0x005E45E4 File Offset: 0x005E27E4
		internal SPFeatureQueryResultCollection QueryFeatures(bool needsUpgrade)
		{
			SPFeatureScope spfeatureScope = SPFeatureScope.Web;
			GetFeaturesState getFeaturesState = new GetFeaturesState(spfeatureScope, SPSolutionLevel.Active, needsUpgrade);
			IEnumerator<SPFeature> enumerator = new SPWebFeatureEnumerator(getFeaturesState, this);
			return new SPFeatureQueryResultCollection(enumerator);
		}

		// Token: 0x170049E8 RID: 18920
		// (get) Token: 0x0600F0EF RID: 61679 RVA: 0x005E460A File Offset: 0x005E280A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPFeatureDefinitionCollection FeatureDefinitions
		{
			get
			{
				if (null == this.m_WebFeatureDefinitionProvider)
				{
					this.m_WebFeatureDefinitionProvider = new SPWebFeatureDefinitionProvider(this);
				}
				return this.m_WebFeatureDefinitionProvider.FeatureDefinitions;
			}
		}

		// Token: 0x0600F0F0 RID: 61680 RVA: 0x005E4631 File Offset: 0x005E2831
		internal void FlushFeatureDefinitions()
		{
			this.m_WebFeatureDefinitionProvider = null;
		}

		// Token: 0x170049E9 RID: 18921
		// (get) Token: 0x0600F0F1 RID: 61681 RVA: 0x005E463A File Offset: 0x005E283A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPUserSolutionCollection Solutions
		{
			get
			{
				if (this.m_WebSolutions == null)
				{
					this.m_WebSolutions = new SPUserSolutionCollection(this);
				}
				return this.m_WebSolutions;
			}
		}

		// Token: 0x170049EA RID: 18922
		// (get) Token: 0x0600F0F2 RID: 61682 RVA: 0x005E4656 File Offset: 0x005E2856
		[ClientCallable]
		public SPWorkflowTemplateCollection WorkflowTemplates
		{
			get
			{
				if (this.m_workflowTemplates == null)
				{
					this.m_workflowTemplates = new SPWorkflowTemplateCollection(this);
					SPWorkflowManager.RegisterFeatureTemplates(this.m_workflowTemplates, this);
					SPWorkflowManager.RegisterNoCodeTemplates(this.m_workflowTemplates, this);
				}
				return this.m_workflowTemplates;
			}
		}

		// Token: 0x170049EB RID: 18923
		// (get) Token: 0x0600F0F3 RID: 61683 RVA: 0x005E468A File Offset: 0x005E288A
		[ClientCallable]
		public SPWorkflowAssociationCollection WorkflowAssociations
		{
			get
			{
				if (this.m_workflowAssociations == null)
				{
					this.EnsureWorkflowInformation();
				}
				return this.m_workflowAssociations;
			}
		}

		// Token: 0x170049EC RID: 18924
		// (get) Token: 0x0600F0F4 RID: 61684 RVA: 0x005E46A0 File Offset: 0x005E28A0
		public SPWorkflowCollection Workflows
		{
			get
			{
				if (this.m_workflows == null)
				{
					this.EnsureWorkflowInformation();
				}
				return this.m_workflows;
			}
		}

		// Token: 0x170049ED RID: 18925
		// (get) Token: 0x0600F0F5 RID: 61685 RVA: 0x005E46B6 File Offset: 0x005E28B6
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPClientWebPartWrapperCollection ClientWebParts
		{
			get
			{
				if (this.m_clientWebParts == null)
				{
					this.m_clientWebParts = new SPClientWebPartWrapperCollection(this);
				}
				return this.m_clientWebParts;
			}
		}

		// Token: 0x0600F0F6 RID: 61686 RVA: 0x005E46D2 File Offset: 0x005E28D2
		internal void EnsureWorkflowInformation()
		{
			this.EnsureWorkflowInformation(true, true);
		}

		// Token: 0x0600F0F7 RID: 61687 RVA: 0x005E46DC File Offset: 0x005E28DC
		internal void EnsureWorkflowInformation(bool retrieveAssociations, bool retrieveWorkflows)
		{
			SPListItem.GWFDI gwfdi = SPListItem.GWFDI.None;
			if (retrieveAssociations && (this.m_workflowAssociations == null || this.m_workflowAssociations.IsDirty))
			{
				gwfdi |= SPListItem.GWFDI.WebAssoc;
			}
			if (retrieveWorkflows && (this.m_workflows == null || this.m_workflows.IsDirty))
			{
				gwfdi |= SPListItem.GWFDI.Workflows;
			}
			if (gwfdi != SPListItem.GWFDI.None)
			{
				uint num = 0U;
				uint num2 = 0U;
				object obj = null;
				uint num3 = 0U;
				uint num4 = 0U;
				object obj2 = null;
				this.Request.GetWorkflowDataForSiteAsSafeArrays(this.Url, (int)gwfdi, 4095, 0, out num, out num2, out obj, out num3, out num4, out obj2);
				if ((gwfdi & SPListItem.GWFDI.WebAssoc) != SPListItem.GWFDI.None)
				{
					if (this.m_workflowAssociations == null)
					{
						this.m_workflowAssociations = new SPWebWorkflowAssociationCollection(this);
					}
					this.m_workflowAssociations.InitFromArrData(num, num2, obj);
				}
				if ((gwfdi & SPListItem.GWFDI.Workflows) != SPListItem.GWFDI.None)
				{
					if (this.m_workflows == null)
					{
						this.m_workflows = new SPWorkflowCollection(this);
					}
					this.m_workflows.InitFromArrData(num3, num4, obj2);
				}
			}
		}

		// Token: 0x0600F0F8 RID: 61688 RVA: 0x005E47AD File Offset: 0x005E29AD
		internal void InvalidateWorkflowTemplates()
		{
			this.m_workflowTemplates = null;
		}

		// Token: 0x170049EE RID: 18926
		// (get) Token: 0x0600F0F9 RID: 61689 RVA: 0x005E47B6 File Offset: 0x005E29B6
		[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
		public string PublicFolderRootUrl
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170049EF RID: 18927
		// (get) Token: 0x0600F0FA RID: 61690 RVA: 0x005E47BD File Offset: 0x005E29BD
		[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
		public bool EmailInsertsEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170049F0 RID: 18928
		// (get) Token: 0x0600F0FB RID: 61691 RVA: 0x005E47C0 File Offset: 0x005E29C0
		[Obsolete("Use V3 style events")]
		public bool EventHandlersEnabled
		{
			get
			{
				return this.Site.WebApplication.EventHandlersEnabled;
			}
		}

		// Token: 0x170049F1 RID: 18929
		// (get) Token: 0x0600F0FC RID: 61692 RVA: 0x005E47D2 File Offset: 0x005E29D2
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public SPAlertCollection Alerts
		{
			get
			{
				if (this.m_Alerts == null)
				{
					this.m_Alerts = new SPAlertCollection(this.m_Site, this, null);
				}
				return this.m_Alerts;
			}
		}

		// Token: 0x170049F2 RID: 18930
		// (get) Token: 0x0600F0FD RID: 61693 RVA: 0x005E47F5 File Offset: 0x005E29F5
		internal SPAlertCollection AlertsForCurrentUser
		{
			get
			{
				return new SPAlertCollection(this.Site, this, this.CurrentUser);
			}
		}

		// Token: 0x170049F3 RID: 18931
		// (get) Token: 0x0600F0FE RID: 61694 RVA: 0x005E4809 File Offset: 0x005E2A09
		[ClientCallable]
		public SPListTemplateCollection ListTemplates
		{
			get
			{
				if (this.m_ListTemplates == null)
				{
					this.m_ListTemplates = new SPListTemplateCollection(this);
				}
				return this.m_ListTemplates;
			}
		}

		// Token: 0x0600F0FF RID: 61695 RVA: 0x005E4825 File Offset: 0x005E2A25
		internal void InvalidateListTemplates()
		{
			this.m_ListTemplates = null;
		}

		// Token: 0x170049F4 RID: 18932
		// (get) Token: 0x0600F100 RID: 61696 RVA: 0x005E482E File Offset: 0x005E2A2E
		public SPViewStyleCollection ViewStyles
		{
			get
			{
				this.InitWeb();
				return new SPViewStyleCollection(this);
			}
		}

		// Token: 0x170049F5 RID: 18933
		// (get) Token: 0x0600F101 RID: 61697 RVA: 0x005E483C File Offset: 0x005E2A3C
		public SPDocTemplateCollection DocTemplates
		{
			get
			{
				return new SPDocTemplateCollection(this);
			}
		}

		// Token: 0x170049F6 RID: 18934
		// (get) Token: 0x0600F102 RID: 61698 RVA: 0x005E4844 File Offset: 0x005E2A44
		// (set) Token: 0x0600F103 RID: 61699 RVA: 0x005E4858 File Offset: 0x005E2A58
		public bool IncludeSupportingFolders
		{
			get
			{
				return (this.m_ListDocsFlags & ListDocsFlags.ListDocsFlags_Thickets) != ListDocsFlags.ListDocsFlags_None;
			}
			set
			{
				if (value)
				{
					this.m_ListDocsFlags |= ListDocsFlags.ListDocsFlags_Thickets;
					return;
				}
				this.m_ListDocsFlags &= (ListDocsFlags)(-8193);
			}
		}

		// Token: 0x170049F7 RID: 18935
		// (get) Token: 0x0600F105 RID: 61701 RVA: 0x005E48AC File Offset: 0x005E2AAC
		// (set) Token: 0x0600F104 RID: 61700 RVA: 0x005E4882 File Offset: 0x005E2A82
		internal bool ReadCtResourceFolder
		{
			get
			{
				return (this.m_ListDocsFlags & ListDocsFlags.ListDocsFlags_ReadCtResourceFolder) != ListDocsFlags.ListDocsFlags_None;
			}
			set
			{
				if (value)
				{
					this.m_ListDocsFlags |= ListDocsFlags.ListDocsFlags_ReadCtResourceFolder;
					return;
				}
				this.m_ListDocsFlags &= (ListDocsFlags)(-131073);
			}
		}

		// Token: 0x170049F8 RID: 18936
		// (get) Token: 0x0600F106 RID: 61702 RVA: 0x005E48C0 File Offset: 0x005E2AC0
		// (set) Token: 0x0600F107 RID: 61703 RVA: 0x005E48D4 File Offset: 0x005E2AD4
		public bool IncludeStorageMetrics
		{
			get
			{
				return (this.m_ListDocsFlags & ListDocsFlags.ListDocsFlags_StorageMetrics) != ListDocsFlags.ListDocsFlags_None;
			}
			set
			{
				if (value)
				{
					this.m_ListDocsFlags |= ListDocsFlags.ListDocsFlags_StorageMetrics;
					return;
				}
				this.m_ListDocsFlags &= (ListDocsFlags)(-524289);
			}
		}

		// Token: 0x170049F9 RID: 18937
		// (get) Token: 0x0600F108 RID: 61704 RVA: 0x005E4900 File Offset: 0x005E2B00
		// (set) Token: 0x0600F109 RID: 61705 RVA: 0x005E4940 File Offset: 0x005E2B40
		[ClientCallable]
		public bool NoCrawl
		{
			get
			{
				string text = this.AllProperties[SPWeb.s_NoCrawl] as string;
				return text != null && text.ToLower(CultureInfo.InvariantCulture) == SPWeb.s_true;
			}
			set
			{
				if (value)
				{
					this.AllProperties[SPWeb.s_NoCrawl] = SPWeb.s_true;
					return;
				}
				this.AllProperties[SPWeb.s_NoCrawl] = SPWeb.s_false;
			}
		}

		// Token: 0x170049FA RID: 18938
		// (get) Token: 0x0600F10A RID: 61706 RVA: 0x005E4970 File Offset: 0x005E2B70
		// (set) Token: 0x0600F10B RID: 61707 RVA: 0x005E49B2 File Offset: 0x005E2BB2
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool SaveSiteAsTemplateEnabled
		{
			get
			{
				string text = this.AllProperties[SPWeb.s_SaveSiteAsTemplateEnabled] as string;
				return text == null || text.ToLower(CultureInfo.InvariantCulture) == SPWeb.s_true;
			}
			set
			{
				if (value)
				{
					this.AllProperties[SPWeb.s_SaveSiteAsTemplateEnabled] = SPWeb.s_true;
					return;
				}
				this.AllProperties[SPWeb.s_SaveSiteAsTemplateEnabled] = SPWeb.s_false;
			}
		}

		// Token: 0x170049FB RID: 18939
		// (get) Token: 0x0600F10C RID: 61708 RVA: 0x005E49E4 File Offset: 0x005E2BE4
		// (set) Token: 0x0600F10D RID: 61709 RVA: 0x005E4A18 File Offset: 0x005E2C18
		internal int SearchVersion
		{
			get
			{
				object obj = this.AllProperties["vti_searchversion"];
				return (obj is int) ? ((int)obj) : 0;
			}
			set
			{
				string text = Guid.Empty.ToString();
				if (this.Site != null && this.Site.SiteSubscription != null)
				{
					text = this.Site.SiteSubscription.Id.Id.ToString();
				}
				this.AllProperties["vti_searchversion"] = value;
				ULS.SendTraceTag(8155218U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Re-index of Site {0} requested, TenantId: {1}.", new object[] { this.Url, text });
			}
		}

		// Token: 0x170049FC RID: 18940
		// (get) Token: 0x0600F10E RID: 61710 RVA: 0x005E4AB3 File Offset: 0x005E2CB3
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPUser CurrentUser
		{
			get
			{
				this.InitWebPublic();
				return this.m_CurrentUser;
			}
		}

		// Token: 0x170049FD RID: 18941
		// (get) Token: 0x0600F10F RID: 61711 RVA: 0x005E4AC4 File Offset: 0x005E2CC4
		internal int CurrentSiteAppPrincipalId
		{
			get
			{
				this.InitWebPublic();
				int num;
				if (this.Site.AppPrincipalToken != null && this.Site.AppPrincipalToken.SiteIdAppPrincipalIdDictionary.TryGetValue(this.Site.ID, out num))
				{
					return num;
				}
				return 0;
			}
		}

		// Token: 0x0600F110 RID: 61712 RVA: 0x005E4B0B File Offset: 0x005E2D0B
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPList GetNewsList(bool allowCreate)
		{
			if (this.m_newsList == null)
			{
				this.m_newsList = SPNewsUtility.EnsureList(this, allowCreate);
			}
			return this.m_newsList;
		}

		// Token: 0x170049FE RID: 18942
		// (get) Token: 0x0600F111 RID: 61713 RVA: 0x005E4B28 File Offset: 0x005E2D28
		internal uint WebVersion
		{
			get
			{
				return this.m_webVersion;
			}
		}

		// Token: 0x170049FF RID: 18943
		// (get) Token: 0x0600F112 RID: 61714 RVA: 0x005E4B30 File Offset: 0x005E2D30
		// (set) Token: 0x0600F113 RID: 61715 RVA: 0x005E4B9C File Offset: 0x005E2D9C
		public string Name
		{
			get
			{
				if (this.m_strName != null)
				{
					return this.m_strName;
				}
				this.InitWeb();
				string strPath = this.Request.GetParentWebUrl(SPResourcePath.ToStorePath(this.Path)).strPath;
				if (strPath == null)
				{
					this.m_strName = "";
				}
				else
				{
					this.m_strName = Microsoft.SharePoint.Utilities.SPUtility.ConvertToServiceRelUrl(this.ServerRelativeUrl, strPath);
				}
				return this.m_strName;
			}
			set
			{
				this.InitWeb();
				SPGlobal.ValidateWebName(value, false, true);
				string text;
				if ((text = value.Trim()) == string.Empty)
				{
					throw new SPException(SPResource.GetString("CannotRenameWebToEmpty", new object[0]));
				}
				if (SPUtilityInternal.StsEndsWith(this.ServerRelativeUrl, "/" + text))
				{
					return;
				}
				this.m_strName = text;
				this.m_bNameChanged = true;
			}
		}

		// Token: 0x17004A00 RID: 18944
		// (get) Token: 0x0600F114 RID: 61716 RVA: 0x005E4C0A File Offset: 0x005E2E0A
		// (set) Token: 0x0600F115 RID: 61717 RVA: 0x005E4C12 File Offset: 0x005E2E12
		internal SPWebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
			set
			{
				this._webPartManager = value;
			}
		}

		// Token: 0x17004A01 RID: 18945
		// (get) Token: 0x0600F116 RID: 61718 RVA: 0x005E4C1B File Offset: 0x005E2E1B
		internal bool AllowP2P
		{
			get
			{
				return this.Site.WebApplication.AllowPartToPartCommunication;
			}
		}

		// Token: 0x17004A02 RID: 18946
		// (get) Token: 0x0600F117 RID: 61719 RVA: 0x005E4C2D File Offset: 0x005E2E2D
		[SubsetCallableIncludeInternalMember]
		internal bool AllowContributorsToEditScriptableParts
		{
			get
			{
				return this.Site.WebApplication.AllowContributorsToEditScriptableParts;
			}
		}

		// Token: 0x17004A03 RID: 18947
		// (get) Token: 0x0600F118 RID: 61720 RVA: 0x005E4C3F File Offset: 0x005E2E3F
		internal bool AllowGlobalCatalog
		{
			get
			{
				return this.Site.WebApplication.AllowAccessToWebPartCatalog;
			}
		}

		// Token: 0x17004A04 RID: 18948
		// (get) Token: 0x0600F119 RID: 61721 RVA: 0x005E4C51 File Offset: 0x005E2E51
		internal bool HasRequest
		{
			get
			{
				return this.m_Request != null;
			}
		}

		// Token: 0x17004A05 RID: 18949
		// (get) Token: 0x0600F11A RID: 61722 RVA: 0x005E4C5F File Offset: 0x005E2E5F
		internal SPRequest Request
		{
			get
			{
				this.Site.CheckImpersonationState();
				this.EnsureSPRequest();
				return this.m_Request;
			}
		}

		// Token: 0x17004A06 RID: 18950
		// (get) Token: 0x0600F11B RID: 61723 RVA: 0x005E4C78 File Offset: 0x005E2E78
		// (set) Token: 0x0600F11C RID: 61724 RVA: 0x005E4C80 File Offset: 0x005E2E80
		internal SPContext Context
		{
			get
			{
				return this.m_Context;
			}
			set
			{
				this.m_Context = value;
			}
		}

		// Token: 0x17004A07 RID: 18951
		// (get) Token: 0x0600F11D RID: 61725 RVA: 0x005E4C89 File Offset: 0x005E2E89
		internal bool IsClosed
		{
			get
			{
				return this.m_closed;
			}
		}

		// Token: 0x17004A08 RID: 18952
		// (get) Token: 0x0600F11E RID: 61726 RVA: 0x005E4C91 File Offset: 0x005E2E91
		// (set) Token: 0x0600F11F RID: 61727 RVA: 0x005E4C99 File Offset: 0x005E2E99
		internal bool IsOwnedByWebPartManager { get; set; }

		// Token: 0x17004A09 RID: 18953
		// (get) Token: 0x0600F120 RID: 61728 RVA: 0x005E4CA2 File Offset: 0x005E2EA2
		internal SPLocalizationCollection FieldLocalizations
		{
			get
			{
				if (this.m_locsFlds == null)
				{
					this.m_locsFlds = this.GetFieldLocalizations(this.LanguageCulture);
				}
				return this.m_locsFlds;
			}
		}

		// Token: 0x0600F121 RID: 61729 RVA: 0x005E4CC4 File Offset: 0x005E2EC4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPLocalizationCollection GetFieldLocalizations(CultureInfo cultureInfo)
		{
			if (cultureInfo == null)
			{
				throw new ArgumentNullException("cultureInfo");
			}
			if ((long)cultureInfo.LCID == (long)((ulong)this.Language) && this.m_locsFlds != null)
			{
				return this.m_locsFlds;
			}
			SPLocalizationCollection splocalizationCollection2;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPFile file = this.Site.RootWeb.GetFile(SPResourcePath.FromDecodedUrl("_fields/resources/_fields." + cultureInfo.Name + ".resx"));
					SPLocalizationCollection splocalizationCollection = new SPLocalizationCollection(file);
					if (file.Exists)
					{
						splocalizationCollection.Load(file);
					}
					if (cultureInfo == this.Locale)
					{
						this.m_locsFlds = splocalizationCollection;
					}
					splocalizationCollection2 = splocalizationCollection;
				}
				catch (UnauthorizedAccessException)
				{
					splocalizationCollection2 = null;
				}
			}
			return splocalizationCollection2;
		}

		// Token: 0x17004A0A RID: 18954
		// (get) Token: 0x0600F122 RID: 61730 RVA: 0x005E4D88 File Offset: 0x005E2F88
		[ClientCallable]
		public SPUserResource TitleResource
		{
			get
			{
				if (this.m_TitleResource == null)
				{
					this.InitWeb();
					bool flag = false;
					if (CultureInfo.CurrentUICulture.LCID != this.UICulture.LCID && !this.m_strTitleResourceId.StartsWith("$Resources", StringComparison.Ordinal))
					{
						this.m_TitleResource = this.UserResources["_WebTitle"];
						flag = true;
					}
					if (this.m_TitleResource == null)
					{
						this.m_TitleResource = new SPUserResource("_WebTitle", this.m_strTitle, SPResourceType.SingleLine, this, this.m_strTitleResourceId, this.UICulture, flag);
					}
					this.m_TitleResource.Class = SPResourceCategory.WebTitle;
				}
				return this.m_TitleResource;
			}
		}

		// Token: 0x17004A0B RID: 18955
		// (get) Token: 0x0600F123 RID: 61731 RVA: 0x005E4E2C File Offset: 0x005E302C
		[ClientCallable]
		public SPUserResource DescriptionResource
		{
			get
			{
				if (this.m_DescriptionResource == null)
				{
					this.InitWeb();
					bool flag = false;
					if (CultureInfo.CurrentUICulture.LCID != this.UICulture.LCID && !this.m_strDescriptionResourceId.StartsWith("$Resources", StringComparison.Ordinal))
					{
						this.m_DescriptionResource = this.UserResources["_WebDescription"];
						flag = true;
					}
					if (this.m_DescriptionResource == null)
					{
						this.m_DescriptionResource = new SPUserResource("_WebDescription", this.m_strDescription, SPResourceType.MultiLine, this, this.m_strDescriptionResourceId, this.UICulture, flag);
					}
					this.m_DescriptionResource.Class = SPResourceCategory.WebDescription;
				}
				return this.m_DescriptionResource;
			}
		}

		// Token: 0x17004A0C RID: 18956
		// (get) Token: 0x0600F124 RID: 61732 RVA: 0x005E4ECD File Offset: 0x005E30CD
		public SPUserResourceCollection UserResources
		{
			get
			{
				if (this.m_resources == null)
				{
					this.m_resources = new SPUserResourceCollection(this);
				}
				return this.m_resources;
			}
		}

		// Token: 0x17004A0D RID: 18957
		// (get) Token: 0x0600F125 RID: 61733 RVA: 0x005E4EE9 File Offset: 0x005E30E9
		internal SPUserResourceCollection NavParentUserResources
		{
			get
			{
				if (this.m_navParentResources == null)
				{
					this.m_navParentResources = new SPUserResourceCollection(this.NavParentWebId);
				}
				return this.m_navParentResources;
			}
		}

		// Token: 0x17004A0E RID: 18958
		// (get) Token: 0x0600F126 RID: 61734 RVA: 0x005E4F0A File Offset: 0x005E310A
		// (set) Token: 0x0600F127 RID: 61735 RVA: 0x005E4F18 File Offset: 0x005E3118
		[ClientCallableProperty]
		public bool IsMultilingual
		{
			get
			{
				this.InitWebPublic();
				return this.m_bMUIEnabled;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					if (!string.IsNullOrEmpty(this.m_strCustomizedCssFileList))
					{
						Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1719039543U, ULSCat.msoulscat_WSS_General, "MUIIncompatibleWithCustomCss", new object[0]);
					}
					if (!this.Site.GetWebTemplates(this.Language)[this.WebTemplate].SupportsMultilingualUI)
					{
						Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1714893162U, ULSCat.msoulscat_WSS_General, "WebBasedOnTemplateThatDoesNotSupportMUI", new object[0]);
					}
				}
				this.m_bMUIEnabled = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A0F RID: 18959
		// (get) Token: 0x0600F128 RID: 61736 RVA: 0x005E4FA0 File Offset: 0x005E31A0
		// (set) Token: 0x0600F129 RID: 61737 RVA: 0x005E4FAE File Offset: 0x005E31AE
		[ClientCallableProperty]
		public bool OverwriteTranslationsOnChange
		{
			get
			{
				this.InitWebPublic();
				return this.m_bOverwriteMUICultures;
			}
			set
			{
				this.InitWeb();
				this.m_bOverwriteMUICultures = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x0600F12A RID: 61738 RVA: 0x005E4FC4 File Offset: 0x005E31C4
		private void SetAlternateUICultures(string strAlternateMUICultures, bool fClearLcidMap)
		{
			this.InitWeb();
			this.m_strAlternateMUICultures = strAlternateMUICultures;
			this.m_bIsDirty = true;
			if (fClearLcidMap)
			{
				this.m_lcidCIMap = null;
			}
		}

		// Token: 0x17004A10 RID: 18960
		// (get) Token: 0x0600F12B RID: 61739 RVA: 0x005E4FE4 File Offset: 0x005E31E4
		// (set) Token: 0x0600F12C RID: 61740 RVA: 0x005E4FF2 File Offset: 0x005E31F2
		internal string AlternateUICultures
		{
			get
			{
				this.InitWebPublic();
				return this.m_strAlternateMUICultures;
			}
			set
			{
				this.SetAlternateUICultures(value, true);
			}
		}

		// Token: 0x17004A11 RID: 18961
		// (get) Token: 0x0600F12D RID: 61741 RVA: 0x005E4FFC File Offset: 0x005E31FC
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		internal IEnumerable<int> SupportedUILanguageIds
		{
			get
			{
				this.InitLcidCIMap();
				List<int> list = new List<int>(this.m_lcidCIMap.Count);
				foreach (CultureInfo cultureInfo in this.m_lcidCIMap.Values)
				{
					list.Add(cultureInfo.LCID);
				}
				return list;
			}
		}

		// Token: 0x0600F12E RID: 61742 RVA: 0x005E5074 File Offset: 0x005E3274
		[ClientCallable(Name = "AddSupportedUILanguage")]
		internal void AddSupportedUILanguage_Client(int lcid)
		{
			CultureInfo cultureInfo = new CultureInfo(lcid);
			this.AddSupportedUICulture(cultureInfo);
		}

		// Token: 0x0600F12F RID: 61743 RVA: 0x005E5090 File Offset: 0x005E3290
		[ClientCallable(Name = "RemoveSupportedUILanguage")]
		internal void RemoveSupportedUILanguage_Client(int lcid)
		{
			CultureInfo cultureInfo = new CultureInfo(lcid);
			this.RemoveSupportedUICulture(cultureInfo);
		}

		// Token: 0x17004A12 RID: 18962
		// (get) Token: 0x0600F130 RID: 61744 RVA: 0x005E50AB File Offset: 0x005E32AB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IEnumerable<CultureInfo> SupportedUICultures
		{
			get
			{
				this.InitLcidCIMap();
				return this.m_lcidCIMap.Values;
			}
		}

		// Token: 0x0600F131 RID: 61745 RVA: 0x005E50C0 File Offset: 0x005E32C0
		public void AddSupportedUICulture(CultureInfo cultureInfo)
		{
			this.InitLcidCIMap();
			if (!this.m_lcidCIMap.ContainsKey(cultureInfo.LCID))
			{
				this.m_lcidCIMap.Add(cultureInfo.LCID, cultureInfo);
				this.SetAlternateUICultures(this.IntArrayToMUICulturesString(this.m_lcidCIMap.Keys), false);
			}
		}

		// Token: 0x0600F132 RID: 61746 RVA: 0x005E5110 File Offset: 0x005E3310
		public void RemoveSupportedUICulture(CultureInfo cultureInfo)
		{
			if (cultureInfo.LCID == (int)this.Language)
			{
				return;
			}
			this.InitLcidCIMap();
			if (this.m_lcidCIMap.ContainsKey(cultureInfo.LCID))
			{
				this.m_lcidCIMap.Remove(cultureInfo.LCID);
				this.SetAlternateUICultures(this.IntArrayToMUICulturesString(this.m_lcidCIMap.Keys), false);
			}
		}

		// Token: 0x0600F133 RID: 61747 RVA: 0x005E5170 File Offset: 0x005E3370
		private void InitLcidCIMap()
		{
			if (this.m_lcidCIMap == null)
			{
				this.m_lcidCIMap = new Dictionary<int, CultureInfo>();
				this.m_lcidCIMap.Add((int)this.Language, this.LanguageCulture);
				if (!string.IsNullOrEmpty(this.AlternateUICultures))
				{
					string[] array = this.AlternateUICultures.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
						if (!this.m_lcidCIMap.ContainsKey(num))
						{
							this.m_lcidCIMap.Add(num, new CultureInfo(num, false));
						}
					}
				}
			}
		}

		// Token: 0x0600F134 RID: 61748 RVA: 0x005E5210 File Offset: 0x005E3410
		private string IntArrayToMUICulturesString(IEnumerable<int> array)
		{
			bool flag = true;
			StringBuilder stringBuilder = new StringBuilder(500);
			foreach (int num in array)
			{
				if (num != (int)this.Language)
				{
					if (!flag)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(num.ToString(CultureInfo.InvariantCulture));
					flag = false;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17004A13 RID: 18963
		// (get) Token: 0x0600F135 RID: 61749 RVA: 0x005E5290 File Offset: 0x005E3490
		internal Collection<int> AlternateUILcids
		{
			get
			{
				Collection<int> collection = new Collection<int>();
				if (!string.IsNullOrEmpty(this.AlternateUICultures))
				{
					string[] array = this.AlternateUICultures.Split(new char[] { ';' });
					for (int i = 0; i < array.Length; i++)
					{
						int num = Convert.ToInt32(array[i], CultureInfo.InvariantCulture);
						if (!collection.Contains(num))
						{
							collection.Add(num);
						}
					}
				}
				return collection;
			}
		}

		// Token: 0x0600F136 RID: 61750 RVA: 0x005E52FC File Offset: 0x005E34FC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(UnauthorizedAccessException), Condition = "Access is denied. User does not have permission to send notifications.")]
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal string ProcessExternalNotification(Stream stream)
		{
			if (HttpContext.Current == null)
			{
				ULS.SendTraceTag(1454492U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Verbose, "ExternalSubscription feature is not activated in web ");
				throw new InvalidOperationException(SPResource.GetString("ProcessExternalNotificationContext", new object[0]));
			}
			ULS.SendTraceTag(2111638U, ULSCat.msoulscat_WSS_BusinessData, ULSTraceLevel.Medium, "Inside SPWeb.ProcessExternalNotification");
			ExternalNotification externalNotification = new ExternalNotification(this, SPAlternateUrl.ContextUri, stream);
			return externalNotification.Process();
		}

		// Token: 0x17004A14 RID: 18964
		// (get) Token: 0x0600F137 RID: 61751 RVA: 0x005E5367 File Offset: 0x005E3567
		internal ExternalSubscriptionStore ExternalSubscriptions
		{
			get
			{
				if (this.externalSubscriptions == null)
				{
					this.externalSubscriptions = new ExternalSubscriptionStore(this);
				}
				return this.externalSubscriptions;
			}
		}

		// Token: 0x0600F138 RID: 61752 RVA: 0x005E5383 File Offset: 0x005E3583
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal Stream ExecuteRemoteLOB(Stream inputStream)
		{
			return HybridService.ExecuteRemoteLOB(inputStream);
		}

		// Token: 0x0600F139 RID: 61753 RVA: 0x005E538C File Offset: 0x005E358C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void ExportUserResources(CultureInfo language, bool allResources, Stream outputFile)
		{
			if (language == null)
			{
				throw new ArgumentNullException("language");
			}
			if (outputFile == null)
			{
				throw new ArgumentNullException("outputFile");
			}
			this.ValidateForExportImport(language, true);
			using (SPChunkedStream spchunkedStream = this.ExportUserResources(language.LCID, !allResources))
			{
				byte[] array = new byte[spchunkedStream.ChunkSize];
				int num;
				do
				{
					num = spchunkedStream.Read(array, 0, spchunkedStream.ChunkSize);
					outputFile.Write(array, 0, num);
				}
				while (num > 0);
			}
		}

		// Token: 0x0600F13A RID: 61754 RVA: 0x005E5414 File Offset: 0x005E3614
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public void ImportUserResources(CultureInfo language, Stream inputFile)
		{
			if (language == null)
			{
				throw new ArgumentNullException("language");
			}
			if (inputFile == null)
			{
				throw new ArgumentNullException("inputFile");
			}
			this.ValidateForExportImport(language, false);
			this.ImportUserResources(language.LCID, inputFile);
		}

		// Token: 0x0600F13B RID: 61755 RVA: 0x005E5448 File Offset: 0x005E3648
		private void ValidateForExportImport(CultureInfo language, bool isExport)
		{
			if (!this.IsMultilingual)
			{
				throw new InvalidOperationException(SPResource.GetString("TranslationsNonMultilingual", new object[0]));
			}
			SPRegionalSettings spregionalSettings = this.RegionalSettings;
			if (this.CurrentUser != null && this.CurrentUser.RegionalSettings != null)
			{
				spregionalSettings = this.CurrentUser.RegionalSettings;
			}
			SPLanguageCollection installedLanguages = spregionalSettings.InstalledLanguages;
			if (installedLanguages.Count <= 1)
			{
				throw new InvalidOperationException(SPResource.GetString("TranslationsNonMultilingual", new object[0]));
			}
			bool flag = false;
			foreach (object obj in installedLanguages)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				if (splanguage.LCID == language.LCID)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(SPResource.GetString("TranslationsNonInstalledLanguage", new object[0]));
			}
			bool flag2 = false;
			foreach (int num in this.AlternateUILcids)
			{
				if (language.LCID == num)
				{
					flag2 = true;
					break;
				}
			}
			if (isExport)
			{
				flag = flag2 || (long)language.LCID == (long)((ulong)this.Language);
			}
			else
			{
				flag = flag2;
			}
			if (!flag)
			{
				throw new InvalidOperationException(SPResource.GetString("TranslationsInvalidLanguage", new object[0]));
			}
		}

		// Token: 0x0600F13C RID: 61756 RVA: 0x005E55BC File Offset: 0x005E37BC
		internal SPChunkedStream ExportUserResources(int selectedLcid, bool onlyUntranslated)
		{
			SPChunkedStream spchunkedStream2;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ExportWebUserResources, this))
			{
				SqlSession sqlSession = this.Site.SqlSession;
				XmlTextWriter xmlTextWriter = null;
				SPChunkedStream spchunkedStream = new SPChunkedStream();
				xmlTextWriter = new XmlTextWriter(spchunkedStream, Encoding.UTF8);
				xmlTextWriter.WriteStartDocument();
				xmlTextWriter.WriteStartElement("root");
				xmlTextWriter.WriteRaw("<!--\r\n    Microsoft ResX Schema\r\n\r\n    Version 2.0\r\n\r\n    The primary goals of this format is to allow a simple XML format\r\n    that is mostly human readable. The generation and parsing of the\r\n    various data types are done through the TypeConverter classes\r\n    associated with the data types.\r\n\r\n    Example:\r\n\r\n    ... ado.net/XML headers & schema ...\r\n    <resheader name=\"resmimetype\">text/microsoft-resx</resheader>\r\n    <resheader name=\"version\">2.0</resheader>\r\n    <resheader name=\"reader\">System.Resources.ResXResourceReader, System.Windows.Forms, ...</resheader>\r\n    <resheader name=\"writer\">System.Resources.ResXResourceWriter, System.Windows.Forms, ...</resheader>\r\n    <data name=\"Name1\"><value>this is my long string</value><comment>this is a comment</comment></data>\r\n    <data name=\"Color1\" type=\"System.Drawing.Color, System.Drawing\">Blue</data>\r\n    <data name=\"Bitmap1\" mimetype=\"application/x-microsoft.net.object.binary.base64\">\r\n        <value>[base64 mime encoded serialized .NET Framework object]</value>\r\n    </data>\r\n    <data name=\"Icon1\" type=\"System.Drawing.Icon, System.Drawing\" mimetype=\"application/x-microsoft.net.object.bytearray.base64\">\r\n        <value>[base64 mime encoded string representing a byte array form of the .NET Framework object]</value>\r\n        <comment>This is a comment</comment>\r\n    </data>\r\n\r\n    There are any number of \"resheader\" rows that contain simple\r\n    name/value pairs.\r\n\r\n    Each data row contains a name, and value. The row also contains a\r\n    type or mimetype. Type corresponds to a .NET class that support\r\n    text/value conversion through the TypeConverter architecture.\r\n    Classes that don't support this are serialized and stored with the\r\n    mimetype set.\r\n\r\n    The mimetype is used for serialized objects, and tells the\r\n    ResXResourceReader how to depersist the object. This is currently not\r\n    extensible. For a given mimetype the value must be set accordingly:\r\n\r\n    Note - application/x-microsoft.net.object.binary.base64 is the format\r\n    that the ResXResourceWriter will generate, however the reader can\r\n    read any of the formats listed below.\r\n\r\n    mimetype: application/x-microsoft.net.object.binary.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Binary.BinaryFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.soap.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Soap.SoapFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.bytearray.base64\r\n    value   : The object must be serialized into a byte array\r\n            : using a System.ComponentModel.TypeConverter\r\n            : and then encoded with base64 encoding.\r\n    -->\r\n  <xsd:schema id=\"root\" xmlns=\"\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:msdata=\"urn:schemas-microsoft-com:xml-msdata\">\r\n    <xsd:import namespace=\"http://www.w3.org/XML/1998/namespace\" />\r\n    <xsd:element name=\"root\" msdata:IsDataSet=\"true\">\r\n      <xsd:complexType>\r\n        <xsd:choice maxOccurs=\"unbounded\">\r\n          <xsd:element name=\"metadata\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" use=\"required\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"assembly\">\r\n            <xsd:complexType>\r\n              <xsd:attribute name=\"alias\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"data\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n                <xsd:element name=\"comment\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"2\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" msdata:Ordinal=\"1\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" msdata:Ordinal=\"3\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" msdata:Ordinal=\"4\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"resheader\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n        </xsd:choice>\r\n      </xsd:complexType>\r\n    </xsd:element>\r\n  </xsd:schema>\r\n  <resheader name=\"resmimetype\">\r\n    <value>text/microsoft-resx</value>\r\n  </resheader>\r\n  <resheader name=\"version\">\r\n    <value>2.0</value>\r\n  </resheader>\r\n  <resheader name=\"reader\">\r\n    <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>\r\n  <resheader name=\"writer\">\r\n    <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>");
				SPWeb.WriteDataElement(xmlTextWriter, "ExportedLanguage", selectedLcid.ToString(CultureInfo.InvariantCulture), null);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetResourcesAtScope(new Guid?(this.Site.ID), new Guid?(this.ID), new int?(selectedLcid), new bool?(onlyUntranslated)))
				{
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							string @string = sqlDataReader.GetString(1);
							bool boolean = sqlDataReader.GetBoolean(2);
							string string2 = sqlDataReader.GetString(3);
							string text = guid.ToString("N") + @string;
							string text2 = string2;
							string text3 = (boolean ? "Multiple lines of text" : "Single line of text");
							SPWeb.WriteDataElement(xmlTextWriter, text, text2, text3);
						}
					}
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndDocument();
				xmlTextWriter.Flush();
				spchunkedStream.Position = 0L;
				spchunkedStream2 = spchunkedStream;
			}
			return spchunkedStream2;
		}

		// Token: 0x0600F13D RID: 61757 RVA: 0x005E5768 File Offset: 0x005E3968
		internal void ImportUserResources(int lcid, Stream inputFile)
		{
			if (inputFile == null)
			{
				throw new ArgumentNullException("inputFile");
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.UpdateWebUserResources, this))
			{
				XmlTextReader xmlTextReader = null;
				try
				{
					xmlTextReader = new XmlTextReader(inputFile);
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					TransactionalSqlSession transactionalSqlSession = null;
					try
					{
						transactionalSqlSession = this.Site.CreateTransactionalSession();
						transactionalSqlSession.MinimumCommandTimeout = 30;
						int num = 0;
						int num2 = 50;
						string text = null;
						string text2 = null;
						bool flag = false;
						using (SPSqlCommand spsqlCommand = new SPSqlCommand())
						{
							while (xmlTextReader.Read())
							{
								if (xmlTextReader.LocalName.Equals("data", StringComparison.OrdinalIgnoreCase))
								{
									text = null;
									if (xmlTextReader.MoveToAttribute("name"))
									{
										text = xmlTextReader.Value;
									}
									xmlTextReader.MoveToElement();
								}
								else if (xmlTextReader.LocalName.Equals("value", StringComparison.OrdinalIgnoreCase))
								{
									text2 = xmlTextReader.ReadString();
									if (SPWeb.IsDataLanguage(text))
									{
										SPWeb.ValidateImportLanguage(text2, lcid);
										flag = true;
									}
								}
								else if (xmlTextReader.LocalName.Equals("comment", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text) && !SPWeb.IsDataLanguage(text))
								{
									if (!flag)
									{
										throw new InvalidOperationException(SPResource.GetString("TranslationsMissingLanguage", new object[0]));
									}
									string text3 = xmlTextReader.ReadString();
									Guid guid;
									string text4;
									bool flag2;
									SPWeb.ProcessImportResourceData(text, text3, out guid, out text4, out flag2);
									spsqlCommand.AppendExecCommand("proc_SetSecondaryResourceAtScope", new object[]
									{
										this.Site.ID,
										this.ID,
										guid,
										text4,
										flag2 ? 1 : 0,
										lcid,
										flag2 ? "NULL" : text2,
										flag2 ? text2 : "NULL"
									});
									num++;
									if (num > num2)
									{
										transactionalSqlSession.ExecuteNonQuery(spsqlCommand);
										spsqlCommand.SetQuery(string.Empty);
										num = 0;
									}
									text = null;
									text2 = null;
								}
							}
							if (num > 0)
							{
								transactionalSqlSession.ExecuteNonQuery(spsqlCommand);
							}
						}
						transactionalSqlSession.Commit();
						transactionalSqlSession.Dispose();
						transactionalSqlSession = null;
					}
					finally
					{
						if (transactionalSqlSession != null)
						{
							transactionalSqlSession.Rollback();
							transactionalSqlSession.Dispose();
							transactionalSqlSession = null;
						}
					}
				}
				finally
				{
					if (xmlTextReader != null)
					{
						xmlTextReader.Close();
					}
				}
			}
		}

		// Token: 0x0600F13E RID: 61758 RVA: 0x005E5A1C File Offset: 0x005E3C1C
		private static void WriteDataElement(XmlTextWriter writer, string name, string value, string comment)
		{
			writer.WriteStartElement("data");
			writer.WriteAttributeString("name", name);
			writer.WriteElementString("value", value);
			writer.WriteElementString("comment", comment);
			writer.WriteEndElement();
		}

		// Token: 0x0600F13F RID: 61759 RVA: 0x005E5A53 File Offset: 0x005E3C53
		private static bool IsDataLanguage(string dataName)
		{
			return string.Compare(dataName, "ExportedLanguage", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600F140 RID: 61760 RVA: 0x005E5A64 File Offset: 0x005E3C64
		private static void ValidateImportLanguage(string languageString, int selectedLcid)
		{
			int num = int.Parse(languageString, CultureInfo.InvariantCulture);
			if (num != selectedLcid)
			{
				throw new InvalidOperationException(SPResource.GetString("TranslationsMismatchLanguage", new object[0]));
			}
		}

		// Token: 0x0600F141 RID: 61761 RVA: 0x005E5A98 File Offset: 0x005E3C98
		private static void ProcessImportResourceData(string name, string comment, out Guid listId, out string resourceName, out bool bitType)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentOutOfRangeException("name");
			}
			if (string.IsNullOrEmpty(comment))
			{
				throw new ArgumentOutOfRangeException("comment");
			}
			bool flag = false;
			listId = Guid.Empty;
			resourceName = null;
			bitType = false;
			string text = comment.Trim();
			if (text.Equals("Multiple lines of text", StringComparison.OrdinalIgnoreCase))
			{
				bitType = true;
			}
			else if (text.Equals("Single line of text", StringComparison.OrdinalIgnoreCase))
			{
				bitType = false;
			}
			else
			{
				flag = true;
			}
			if (name.Length <= 32)
			{
				flag = true;
			}
			if (!flag)
			{
				try
				{
					listId = new Guid(name.Substring(0, 32));
				}
				catch (FormatException)
				{
					flag = true;
				}
				catch (ArgumentException)
				{
					flag = true;
				}
				catch (OverflowException)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				resourceName = name.Substring(32);
				if (string.IsNullOrEmpty(resourceName))
				{
					flag = true;
				}
			}
			if (flag)
			{
				throw new InvalidOperationException(SPResource.GetString("TranslationsInvalidFormat", new object[0]));
			}
		}

		// Token: 0x17004A15 RID: 18965
		// (get) Token: 0x0600F142 RID: 61762 RVA: 0x005E5BA0 File Offset: 0x005E3DA0
		internal bool HasLanguageSupport
		{
			get
			{
				bool flag = false;
				try
				{
					string text = this.Request.LocalizeText("$Resources:core,Language", this.Language, null, false);
					flag = text == this.Language.ToString(CultureInfo.InvariantCulture);
				}
				catch
				{
				}
				return flag;
			}
		}

		// Token: 0x0600F143 RID: 61763 RVA: 0x005E5BF8 File Offset: 0x005E3DF8
		private void EnsureSPRequest()
		{
			if (this.m_Request == null)
			{
				if (this.m_closed)
				{
					ULS.SendTraceTag(959473782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", new object[] { ("Detected use of SPRequest for previously closed SPWeb object.  Please close SPWeb objects when you are done with all objects obtained from them, but not before.  SPRequest ID: " + this.m_RequestId == null) ? "(null)" : (this.m_RequestId.ToString() + " Stack trace: " + Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(2)) });
				}
				using (ComponentTracer.Create(ComponentId.InitializeSPRequest, "EnsureSPRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spweb.cs", 3620))
				{
					this.InitializeSPRequest();
				}
			}
		}

		// Token: 0x0600F144 RID: 61764 RVA: 0x005E5CB4 File Offset: 0x005E3EB4
		internal void Invalidate()
		{
			this.ReleasePinnedResource();
			this.InvalidateRequest();
			this.m_bInited = false;
			this.m_bPublicPropertiesInited = false;
			this.m_path = null;
			this.m_appWebPath = null;
			this.m_nonAppHostHeaderPath = null;
		}

		// Token: 0x0600F145 RID: 61765 RVA: 0x005E5CE5 File Offset: 0x005E3EE5
		private void InvalidateRequest()
		{
			if (this.m_Request != null)
			{
				if (this.m_RequestOwnedByThisWeb)
				{
					this.m_Request.Dispose();
				}
				this.m_Request = null;
			}
		}

		// Token: 0x0600F146 RID: 61766 RVA: 0x005E5D0C File Offset: 0x005E3F0C
		public SPUser AddApplicationPrincipal(string logonName, bool allowBrowseUserInfo, bool requireRequestToken)
		{
			if (this.CurrentUser == null || !this.CurrentUser.IsSiteAdmin)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			SPPrincipalInfo spprincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipal(this, logonName, SPPrincipalType.User, SPPrincipalSource.Windows | SPPrincipalSource.MembershipProvider | SPPrincipalSource.RoleProvider, null, false);
			if (spprincipalInfo == null)
			{
				throw new ArgumentOutOfRangeException("logonName");
			}
			SPUser byLoginNoThrow = this.SiteUsers.GetByLoginNoThrow(spprincipalInfo.LoginName);
			if (byLoginNoThrow == null)
			{
				USERINFOFLAGS userinfoflags = USERINFOFLAGS.USERINFOFLAGS_APPUSER;
				if (!allowBrowseUserInfo)
				{
					userinfoflags |= USERINFOFLAGS.USERINFOFLAGS_NOBROWSEUSERINFO;
				}
				if (requireRequestToken)
				{
					userinfoflags |= USERINFOFLAGS.USERINFOFLAGS_REQUIREREQUESTTOKEN;
				}
				byte[] array = null;
				int num;
				this.Request.EnsureUserExists(this.Url, spprincipalInfo.LoginName, spprincipalInfo.Email, spprincipalInfo.DisplayName, string.Empty, spprincipalInfo.Mobile, (int)userinfoflags, false, false, false, ref array, false, out num);
				this.SiteUsers.ClearAllVars();
				return this.SiteUsers[spprincipalInfo.LoginName];
			}
			if (byLoginNoThrow.IsApplicationPrincipal)
			{
				return byLoginNoThrow;
			}
			throw new SPException(SPResource.GetString("ApplicationPrincipalUserExistsWithSameLogOnName", new object[0]));
		}

		// Token: 0x0600F147 RID: 61767 RVA: 0x005E5DF0 File Offset: 0x005E3FF0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPUserToken GetUserToken(string userName)
		{
			this.CheckPermissions(SPBasePermissions.EnumeratePermissions);
			return new SPUserToken(this.Request.GetUserToken(this.Url, userName, false));
		}

		// Token: 0x0600F148 RID: 61768 RVA: 0x005E5E28 File Offset: 0x005E4028
		[ClientCallableMethod(Name = "EnsureUser", CacheReturnValue = false)]
		public SPUser EnsureUser(string logonName)
		{
			try
			{
				SPUser byLoginNoThrow = this.SiteUsers.GetByLoginNoThrow(logonName);
				if (byLoginNoThrow != null)
				{
					return byLoginNoThrow;
				}
			}
			catch
			{
			}
			if (!this.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			SPPrincipalInfo spprincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipalInternal(this, null, null, logonName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, false, true);
			if (spprincipalInfo == null)
			{
				ULS.SendTraceTag(34203200U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not resolve value and therefore could not ensure user exists so throwing. Value: '<name>{0}</name>'.", new object[] { logonName });
				throw new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { logonName }));
			}
			if (spprincipalInfo.PrincipalId < 0)
			{
				SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(spprincipalInfo.LoginName);
				this.SiteUsers.Add(spprincipalInfo.LoginName, spprincipalInfo.Email, spprincipalInfo.DisplayName, string.Empty);
				SPDomainGroupCacheThrottle.ChargeQuota(spprincipalInfo.LoginName);
			}
			return this.SiteUsers[spprincipalInfo.LoginName];
		}

		// Token: 0x0600F149 RID: 61769 RVA: 0x005E5F30 File Offset: 0x005E4130
		private void InitializeSPRequest()
		{
			this.m_Request = SPGlobal.CreateSPRequestAndSetIdentity(this.Site, string.Format(CultureInfo.InvariantCulture, "SPWeb: {0}", new object[] { this.m_strDefaultUrl }), !this.Site.AdministratorOperationMode, this.m_strDefaultUrl, this.Site.AdministratorOperationMode, this.Site.ImpersonatedUserToken, this.Site.AppPrincipalToken, this.Site.UserFullLoginName, this.Site.IgnoreTokenTimeout, this.Site.AsAnonymous);
			this.Site.PreinitializeServer(this.m_Request);
			if (this.m_bExactWebUrl)
			{
				this.m_Request.SetExactWebUrlFlag(this.m_bExactWebUrl);
			}
			this.m_RequestId = this.m_Request.m_AllocationId;
		}

		// Token: 0x17004A16 RID: 18966
		// (get) Token: 0x0600F14A RID: 61770 RVA: 0x005E5FFF File Offset: 0x005E41FF
		public SPSite Site
		{
			get
			{
				return this.m_Site;
			}
		}

		// Token: 0x17004A17 RID: 18967
		// (get) Token: 0x0600F14B RID: 61771 RVA: 0x005E6008 File Offset: 0x005E4208
		[ClientCallableProperty(Name = "ParentWeb", ExcludeFromDefaultRetrieve = true)]
		internal SPWebInformation ParentWeb_Client
		{
			get
			{
				if (this.ParentWeb == null)
				{
					return null;
				}
				return new SPWebInformation(this.ParentWeb.Created, this.ParentWeb.Description, this.ParentWeb.ID, this.ParentWeb.Language, this.ParentWeb.LastItemModifiedDate, this.ParentWeb.Title, this.ParentWeb.WebTemplateId, this.ParentWeb.ServerRelativeUrl, this.ParentWeb.WebTemplate, this.ParentWeb.Configuration, null);
			}
		}

		// Token: 0x17004A18 RID: 18968
		// (get) Token: 0x0600F14C RID: 61772 RVA: 0x005E60A0 File Offset: 0x005E42A0
		public SPWeb ParentWeb
		{
			get
			{
				this.InitWeb();
				if (!this.m_bParentWebInited)
				{
					string strPath = this.Request.GetParentWebUrl(SPResourcePath.ToStorePath(this.Path)).strPath;
					if (strPath == null)
					{
						this.m_ParentWeb = null;
					}
					else
					{
						this.m_ParentWeb = this.Site.OpenWeb(strPath);
					}
					this.m_bParentWebInited = true;
				}
				return this.m_ParentWeb;
			}
		}

		// Token: 0x17004A19 RID: 18969
		// (get) Token: 0x0600F14D RID: 61773 RVA: 0x005E6108 File Offset: 0x005E4308
		internal string ParentWebUrl
		{
			get
			{
				this.InitWeb();
				string strPath = this.Request.GetParentWebUrl(SPResourcePath.ToStorePath(this.Path)).strPath;
				if (strPath != null)
				{
					return this.GetFullUrlFromUrl(strPath).ToString();
				}
				return null;
			}
		}

		// Token: 0x17004A1A RID: 18970
		// (get) Token: 0x0600F14E RID: 61774 RVA: 0x005E614B File Offset: 0x005E434B
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "DepartmentData", RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		[Obsolete("Use HubSiteData instead.")]
		internal string DepartmentData
		{
			get
			{
				return this.HubSiteData(false);
			}
		}

		// Token: 0x0600F14F RID: 61775 RVA: 0x005E6154 File Offset: 0x005E4354
		[ClientCallableMethod(Name = "HubSiteData", ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
		internal string HubSiteData(bool forceRefresh)
		{
			if (SPHubSiteData.IsAPIEnabled(this))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.HubSiteData", TaggingUtilities.ReserveTag(23475339U), TaggingUtilities.ReserveTag(23475340U), TaggingUtilities.ReserveTag(23475341U), SPLogType.Engagement, null))
				{
					this.InitWeb();
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs))
					{
						string text = SPHubSiteData.ToJson(this, forceRefresh);
						spreliabilityMonitor.Success(null);
						return text;
					}
				}
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x0600F150 RID: 61776 RVA: 0x005E61F4 File Offset: 0x005E43F4
		[ClientCallableMethod(Name = "SyncHubSiteTheme", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void SyncHubSiteTheme()
		{
			if (SPHubSiteData.IsAPIEnabled(this))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.SyncHubSiteTheme", TaggingUtilities.ReserveTag(25002769U), TaggingUtilities.ReserveTag(25002770U), TaggingUtilities.ReserveTag(25002771U), SPLogType.Engagement, null))
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs))
					{
						bool flag = false;
						Guid hubSiteId = this.Site.HubSiteId;
						if (hubSiteId == Guid.Empty)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25002772U), "This site is not connected to a HubSite.", null);
						}
						else
						{
							SPHubSiteCollection sphubSiteCollection = new SPHubSiteCollection();
							SPHubSite sphubSite = sphubSiteCollection[hubSiteId];
							if (sphubSite == null)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25002773U), "Hub Site not found.", null);
							}
							else
							{
								using (SPSite spsite = new SPSite(sphubSite.SiteId))
								{
									SPWeb rootWeb = spsite.RootWeb;
									if (rootWeb == null)
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25002774U), "Invalid hubSiteWeb", null);
									}
									else
									{
										SPHubSiteData.SyncHubSiteTheme(rootWeb, this, flag);
										spreliabilityMonitor.Success(null);
									}
								}
							}
						}
					}
					return;
				}
			}
			throw new SPExperimentalFeatureException();
		}

		// Token: 0x17004A1B RID: 18971
		// (get) Token: 0x0600F151 RID: 61777 RVA: 0x005E6344 File Offset: 0x005E4544
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("This property applies to SharePoint 2007 theming and is no longer functional", false)]
		public string Theme
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17004A1C RID: 18972
		// (get) Token: 0x0600F152 RID: 61778 RVA: 0x005E6348 File Offset: 0x005E4548
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "ThemeData", RequiredRight = ResourceRight.None, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal string ThemeData
		{
			get
			{
				string text = null;
				SPBasePermissions spbasePermissions = SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
				{
					SPTheme sptheme = SPTheme.OpenRequestTheme(this, true);
					if (sptheme != null)
					{
						text = sptheme.ToJson(this);
					}
					else
					{
						text = SPThemeInfo.DefaultTheme.ToJson(this);
					}
				}
				return text;
			}
		}

		// Token: 0x0600F153 RID: 61779 RVA: 0x005E63A8 File Offset: 0x005E45A8
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, Name = "GetContextWebThemeData", OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
		internal static string GetContextWebThemeData()
		{
			if (HttpContext.Current == null)
			{
				throw new InvalidOperationException();
			}
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				return null;
			}
			return SPContext.Current.Web.ThemeData;
		}

		// Token: 0x0600F154 RID: 61780 RVA: 0x005E63DB File Offset: 0x005E45DB
		[Obsolete("This method applies to SharePoint 2007 theming and is no longer functional", false)]
		[SubsetCallableIncludeObsoleteMember]
		public void ApplyTheme(string strNewTheme)
		{
		}

		// Token: 0x0600F155 RID: 61781 RVA: 0x005E63E0 File Offset: 0x005E45E0
		[ClientCallableMethod]
		public void ApplyTheme([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)] string colorPaletteUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)] string fontSchemeUrl, [ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)] string backgroundImageUrl, bool shareGenerated)
		{
			if (string.IsNullOrEmpty(colorPaletteUrl))
			{
				throw new ArgumentNullException("colorPaletteUrl");
			}
			SPFile fileFromThisOrRootWeb = this.GetFileFromThisOrRootWeb(SPResourcePath.FromLegacyUrl(colorPaletteUrl));
			if (fileFromThisOrRootWeb == null || !fileFromThisOrRootWeb.Exists)
			{
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "ThemeFileNotFound", new object[] { "colorPaletteUrl" }), colorPaletteUrl);
			}
			SPFile spfile = null;
			if (!string.IsNullOrEmpty(fontSchemeUrl))
			{
				spfile = this.GetFileFromThisOrRootWeb(SPResourcePath.FromLegacyUrl(fontSchemeUrl));
				if (spfile == null || !spfile.Exists)
				{
					throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "ThemeFileNotFound", new object[] { "fontSchemeUrl" }), fontSchemeUrl);
				}
			}
			Uri uri = null;
			if (!string.IsNullOrEmpty(backgroundImageUrl))
			{
				if (backgroundImageUrl.IndexOf('?') != -1)
				{
					backgroundImageUrl = backgroundImageUrl.Split(new char[] { '?' })[0];
					ULS.SendTraceTag(537665997U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Path Traversal detected when saving the theme backgound image url.");
				}
				if (!Uri.TryCreate(backgroundImageUrl, UriKind.RelativeOrAbsolute, out uri))
				{
					throw new UriFormatException("backgroundImageUrl");
				}
			}
			SPTheme sptheme = SPTheme.Open(null, fileFromThisOrRootWeb, spfile, uri);
			sptheme.ApplyTo(this, shareGenerated);
		}

		// Token: 0x17004A1D RID: 18973
		// (get) Token: 0x0600F156 RID: 61782 RVA: 0x005E64FA File Offset: 0x005E46FA
		[Obsolete("This property applies to SharePoint 2007 theming and is no longer functional", false)]
		[SubsetCallableIncludeObsoleteMember]
		public string ThemeCssUrl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17004A1E RID: 18974
		// (get) Token: 0x0600F157 RID: 61783 RVA: 0x005E6500 File Offset: 0x005E4700
		// (set) Token: 0x0600F158 RID: 61784 RVA: 0x005E6558 File Offset: 0x005E4758
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string ThemedCssFolderUrl
		{
			get
			{
				if (this.m_themedCssFolderPath == null)
				{
					this.InitWebPublic();
				}
				if (this.m_triThemedCssFolderUrlAllowed == TriState.NA)
				{
					this.m_triThemedCssFolderUrlAllowed = (this.ThemedFilesAvailableForCurrentLocale(this.m_themedCssFolderPath) ? TriState.True : TriState.False);
				}
				if (this.m_triThemedCssFolderUrlAllowed == TriState.False)
				{
					return null;
				}
				return SPResourcePath.ToDecodedUrl(this.m_themedCssFolderPath);
			}
			set
			{
				this.InitWeb();
				if (!string.IsNullOrEmpty(value))
				{
					SPUtilityInternal.ValidateServerRelativeUrl(value);
				}
				this.m_themedCssFolderPath = SPResourcePath.FromDecodedUrl(value);
				this.m_bIsDirty = true;
				this.m_bThemedCSSFolderUrlChanged = true;
				if (!string.IsNullOrEmpty(value))
				{
					SQM.DpIncrementOne(SQMDP.DATAID_THEMEAPPLIED);
				}
			}
		}

		// Token: 0x0600F159 RID: 61785 RVA: 0x005E65A8 File Offset: 0x005E47A8
		private bool ThemedFilesAvailableForCurrentLocale(SPResourcePath themedStylesFolderUrl)
		{
			bool flag = true;
			if (!SPResourcePath.IsNullOrEmpty(themedStylesFolderUrl) && ThemingUtils.DetectMissingThemedCss(this))
			{
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(SPResourcePath.ToDecodedUrl(themedStylesFolderUrl) + "/" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + ".themedlcid");
				SPBasePermissions spbasePermissions = SPBasePermissions.Open | SPBasePermissions.UseRemoteAPIs;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
				{
					SPFile fileFromThisOrRootWeb = this.GetFileFromThisOrRootWeb(spresourcePath);
					flag = fileFromThisOrRootWeb != null && fileFromThisOrRootWeb.Exists;
				}
			}
			return flag;
		}

		// Token: 0x17004A1F RID: 18975
		// (get) Token: 0x0600F15A RID: 61786 RVA: 0x005E6648 File Offset: 0x005E4848
		internal string ThemeToken
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", new object[]
				{
					this.ServerRelativeUrl,
					this.ThemedCssFolderUrl,
					this.ClientTag,
					Microsoft.SharePoint.Utilities.SPUtility.SideBySideToken
				});
			}
		}

		// Token: 0x17004A20 RID: 18976
		// (get) Token: 0x0600F15B RID: 61787 RVA: 0x005E6694 File Offset: 0x005E4894
		// (set) Token: 0x0600F15C RID: 61788 RVA: 0x005E66CC File Offset: 0x005E48CC
		[ClientCallable]
		public string AlternateCssUrl
		{
			get
			{
				this.InitWebPublic();
				if (string.IsNullOrEmpty(this.m_strAlternateCSSUrl))
				{
					return this.m_strAlternateCSSUrl;
				}
				return Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(this.m_strAlternateCSSUrl, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
			set
			{
				this.InitWeb();
				string text = value;
				if (text != null && string.Empty != text.Trim())
				{
					try
					{
						text = this.GetServerRelativeUrlFromUrl(text, true, true);
					}
					catch
					{
					}
				}
				this.m_strAlternateCSSUrl = text;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A21 RID: 18977
		// (get) Token: 0x0600F15D RID: 61789 RVA: 0x005E6724 File Offset: 0x005E4924
		internal string CustomizedCssFiles
		{
			get
			{
				this.InitWebPublic();
				return this.m_strCustomizedCssFileList;
			}
		}

		// Token: 0x0600F15E RID: 61790 RVA: 0x005E6734 File Offset: 0x005E4934
		internal string BuildCustomizedCssFileListForExport()
		{
			string customizedCssFiles = this.CustomizedCssFiles;
			if (string.IsNullOrEmpty(customizedCssFiles))
			{
				return null;
			}
			string[] array = new string[] { ";#" };
			string[] array2 = customizedCssFiles.Split(array, StringSplitOptions.RemoveEmptyEntries);
			if (array2 == null || array2.Length == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(";#");
			foreach (string text in array2)
			{
				stringBuilder.Append(text);
				if (!text.EndsWith(".css", StringComparison.Ordinal))
				{
					stringBuilder.Append(".css");
				}
				stringBuilder.Append(";#");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17004A22 RID: 18978
		// (get) Token: 0x0600F15F RID: 61791 RVA: 0x005E67E0 File Offset: 0x005E49E0
		// (set) Token: 0x0600F160 RID: 61792 RVA: 0x005E6816 File Offset: 0x005E4A16
		internal string CustomJSUrl
		{
			get
			{
				this.InitWebPublic();
				if (string.IsNullOrEmpty(this.m_strCustomJSUrl))
				{
					return this.m_strCustomJSUrl;
				}
				return Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(this.m_strCustomJSUrl, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
			set
			{
				this.InitWeb();
				this.m_strCustomJSUrl = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A23 RID: 18979
		// (get) Token: 0x0600F161 RID: 61793 RVA: 0x005E682C File Offset: 0x005E4A2C
		// (set) Token: 0x0600F162 RID: 61794 RVA: 0x005E6834 File Offset: 0x005E4A34
		public string CustomJavaScriptFileUrl
		{
			get
			{
				return this.CustomJSUrl;
			}
			set
			{
				this.CustomJSUrl = value;
			}
		}

		// Token: 0x17004A24 RID: 18980
		// (get) Token: 0x0600F163 RID: 61795 RVA: 0x005E683D File Offset: 0x005E4A3D
		// (set) Token: 0x0600F164 RID: 61796 RVA: 0x005E684B File Offset: 0x005E4A4B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string AlternateHeader
		{
			get
			{
				this.InitWebPublic();
				return this.m_strAlternateHeaderUrl;
			}
			set
			{
				this.InitWeb();
				this.m_strAlternateHeaderUrl = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A25 RID: 18981
		// (get) Token: 0x0600F165 RID: 61797 RVA: 0x005E6864 File Offset: 0x005E4A64
		// (set) Token: 0x0600F166 RID: 61798 RVA: 0x005E6914 File Offset: 0x005E4B14
		[ClientCallableProperty]
		public string MasterUrl
		{
			get
			{
				if (this.m_masterPath == null)
				{
					this.InitWebPublic();
				}
				if (!SPKillSwitch.IsActivated(SPWeb.DipMasterPageKillSwitch, "4/12/2017", "OEP_InfoPathDipReplacement") && this.DefaultUrl.IndexOf("/EditForm.aspx", StringComparison.OrdinalIgnoreCase) >= 0 && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized"))
				{
					string text = "/seattle.master";
					SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)this.GetCatalog(SPListTemplateType.MasterPageCatalog);
					SPFile file = this.GetFile(SPResourcePath.Concat(spdocumentLibrary.RootFolder.ServerRelativePath, SPResourcePath.FromDecodedUrl(text)));
					if (file != null && file.Exists)
					{
						return file.ServerRelativeUrl;
					}
				}
				return SPResourcePath.ToDecodedUrl(this.m_masterPath);
			}
			set
			{
				this.InitWeb();
				if (SPFarm.CheckFlag(ServerDebugFlags.EnableAdditionalMasterUrlLogging))
				{
					StackTrace stackTrace = new StackTrace(true);
					string text = stackTrace.ToString();
					ULS.SendTraceTag(6821329U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Callstack of SPWeb.set_MasterUrl: Url:{0} webTemplateStr:{1} webTemplateId:{2} oldvalue:{3} newvalue:{4} callstack:{5}", new object[]
					{
						this.Url,
						(this.m_strWebTemplate == null) ? "null" : this.m_strWebTemplate,
						this.m_nWebTemplateId,
						(this.MasterUrl == null) ? "null" : this.MasterUrl,
						(value == null) ? "null" : value,
						(text == null) ? "null" : text
					});
				}
				ULS.SendTraceTag(1667641459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching the master page of web url '{0}' from '{1}' to '{2}'", new object[] { this.Url, this.MasterUrl, value });
				SPUtilityInternal.ValidateServerRelativeUrl(value);
				this.m_masterPath = SPResourcePath.FromDecodedUrl(value);
				this.m_masterUrlChanged = true;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A26 RID: 18982
		// (get) Token: 0x0600F167 RID: 61799 RVA: 0x005E6A16 File Offset: 0x005E4C16
		// (set) Token: 0x0600F168 RID: 61800 RVA: 0x005E6A38 File Offset: 0x005E4C38
		[ClientCallableProperty]
		public string CustomMasterUrl
		{
			get
			{
				if (this.m_customMasterPath == null)
				{
					this.InitWebPublic();
				}
				return SPResourcePath.ToDecodedUrl(this.m_customMasterPath);
			}
			set
			{
				this.InitWeb();
				if (SPFarm.CheckFlag(ServerDebugFlags.EnableAdditionalMasterUrlLogging))
				{
					StackTrace stackTrace = new StackTrace(true);
					string text = stackTrace.ToString();
					ULS.SendTraceTag(6821330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Callstack of SPWeb.set_CustomMasterUrl: Url:{0} webTemplateStr:{1} webTemplateId:{2} oldvalue:{3} newvalue:{4} callstack:{5}", new object[]
					{
						this.Url,
						(this.m_strWebTemplate == null) ? "null" : this.m_strWebTemplate,
						this.m_nWebTemplateId,
						(this.CustomMasterUrl == null) ? "null" : this.CustomMasterUrl,
						(value == null) ? "null" : value,
						(text == null) ? "null" : text
					});
				}
				ULS.SendTraceTag(1667641460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching the custom master page of web url '{0}' from '{1}' to '{2}'", new object[] { this.Url, this.CustomMasterUrl, value });
				SPUtilityInternal.ValidateServerRelativeUrl(value);
				this.m_customMasterPath = SPResourcePath.FromDecodedUrl(value);
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A27 RID: 18983
		// (get) Token: 0x0600F169 RID: 61801 RVA: 0x005E6B33 File Offset: 0x005E4D33
		// (set) Token: 0x0600F16A RID: 61802 RVA: 0x005E6B44 File Offset: 0x005E4D44
		[ClientCallableProperty(IsBeta = true)]
		public Guid DesignPackageId
		{
			get
			{
				this.InitWebPublic();
				return this.m_designPackageId;
			}
			set
			{
				this.InitWeb();
				ULS.SendTraceTag(21504349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching the design package ID of web with url'{0}' from '{1}' to '{2}'", new object[] { this.Url, this.DesignPackageId, value });
				this.m_designPackageId = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A28 RID: 18984
		// (get) Token: 0x0600F16B RID: 61803 RVA: 0x005E6BA3 File Offset: 0x005E4DA3
		// (set) Token: 0x0600F16C RID: 61804 RVA: 0x005E6BB1 File Offset: 0x005E4DB1
		[ClientCallable]
		public string SiteLogoUrl
		{
			get
			{
				this.InitWebPublic();
				return this.m_strSiteLogoUrl;
			}
			set
			{
				this.InitWeb();
				this.m_strSiteLogoUrl = ((value == null) ? "" : value);
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A29 RID: 18985
		// (get) Token: 0x0600F16D RID: 61805 RVA: 0x005E6BD1 File Offset: 0x005E4DD1
		// (set) Token: 0x0600F16E RID: 61806 RVA: 0x005E6BED File Offset: 0x005E4DED
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string SiteLogoDescription
		{
			get
			{
				this.InitWebPublic();
				if (this.m_strSiteLogoDescription == null)
				{
					return "";
				}
				return this.m_strSiteLogoDescription;
			}
			set
			{
				this.InitWeb();
				this.m_strSiteLogoDescription = ((value == null) ? "" : value);
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A2A RID: 18986
		// (get) Token: 0x0600F16F RID: 61807 RVA: 0x005E6C0D File Offset: 0x005E4E0D
		// (set) Token: 0x0600F170 RID: 61808 RVA: 0x005E6C50 File Offset: 0x005E4E50
		[ClientCallable]
		public string Description
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID != this.UICulture.LCID)
				{
					return this.DescriptionResource.Value;
				}
				if (this.m_strDescription != null)
				{
					return this.m_strDescription;
				}
				this.InitWeb();
				return this.m_strDescription;
			}
			set
			{
				this.InitWeb();
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Description, value))
				{
					this.DescriptionResource.Value = value;
				}
				if (CultureInfo.CurrentUICulture.LCID == this.UICulture.LCID)
				{
					this.m_strDescription = ((value == null) ? "" : value);
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A2B RID: 18987
		// (get) Token: 0x0600F171 RID: 61809 RVA: 0x005E6CAC File Offset: 0x005E4EAC
		internal string DescriptionNoResource
		{
			get
			{
				if (this.m_strDescription != null)
				{
					return this.m_strDescription;
				}
				this.InitWeb();
				return this.m_strDescription;
			}
		}

		// Token: 0x17004A2C RID: 18988
		// (get) Token: 0x0600F172 RID: 61810 RVA: 0x005E6CCC File Offset: 0x005E4ECC
		[ClientCallable]
		internal string WelcomePage
		{
			get
			{
				this.InitWeb();
				string text = SPResourcePath.GetDecodedUrlOrDefault(this.m_welcomePagePath) + this.m_strWelcomePageParameters;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				string welcomePage;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.BrowseDirectories))
				{
					welcomePage = this.RootFolder.WelcomePage;
				}
				return welcomePage;
			}
		}

		// Token: 0x17004A2D RID: 18989
		// (get) Token: 0x0600F173 RID: 61811 RVA: 0x005E6D38 File Offset: 0x005E4F38
		internal string WelcomePageForSPD
		{
			get
			{
				this.InitWeb();
				string text = SPResourcePath.GetDecodedUrlOrDefault(this.m_welcomePagePath) + this.m_strWelcomePageParameters;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				string text3;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.BrowseDirectories))
				{
					string text2 = this.RootFolder.WelcomePage;
					if (string.IsNullOrWhiteSpace(text2) || Array.IndexOf<string>(SPWeb.allowedViewAsWelPageTemplate, this.WebTemplate) > -1 || (this.m_Site != null && this.m_Site.RootWeb != null && Array.IndexOf<string>(SPWeb.allowedViewAsWelPageTemplate, this.m_Site.RootWeb.WebTemplate) > -1))
					{
						foreach (object obj in this.Lists)
						{
							SPList splist = (SPList)obj;
							if (splist.BaseTemplate == SPListTemplateType.DocumentLibrary && !splist.IsSystemList && splist.DefaultView != null && !string.IsNullOrWhiteSpace(splist.DefaultView.Url))
							{
								text2 = splist.DefaultView.Url;
								break;
							}
						}
					}
					text3 = text2;
				}
				return text3;
			}
		}

		// Token: 0x17004A2E RID: 18990
		// (get) Token: 0x0600F174 RID: 61812 RVA: 0x005E6E7C File Offset: 0x005E507C
		internal SPResourcePath WelcomePagePath
		{
			get
			{
				this.InitWeb();
				return this.m_welcomePagePath;
			}
		}

		// Token: 0x17004A2F RID: 18991
		// (get) Token: 0x0600F175 RID: 61813 RVA: 0x005E6E8A File Offset: 0x005E508A
		internal string WelcomePageParameters
		{
			get
			{
				this.InitWeb();
				return this.m_strWelcomePageParameters;
			}
		}

		// Token: 0x0600F176 RID: 61814 RVA: 0x005E6E98 File Offset: 0x005E5098
		internal string GetRequestAccessEmail()
		{
			this.InitWebPublic();
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings))
			{
				if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && this.WebTemplateId == 21 && string.IsNullOrEmpty(this.m_strRequestAccessEmail) && SharingState.On == this.Site.SiteSubscription.SharingSettings.GetODBAccessRequests(this))
				{
					ULS.SendTraceTag(20316558U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPWeb:GetRequestAccessEmail(): ODBAccessRequests from TenantStore is On and no owner email is set.");
					return SPResource.GetString("SomeoneExampleCom", new object[0]);
				}
			}
			else if (string.Equals(this.m_strRequestAccessEmail, SPResource.GetString("SomeoneExampleCom", new object[0]), StringComparison.OrdinalIgnoreCase))
			{
				this.m_strRequestAccessEmail = string.Empty;
				this.m_defaultEmail = true;
			}
			return this.m_strRequestAccessEmail;
		}

		// Token: 0x17004A30 RID: 18992
		// (get) Token: 0x0600F177 RID: 61815 RVA: 0x005E6F7D File Offset: 0x005E517D
		// (set) Token: 0x0600F178 RID: 61816 RVA: 0x005E6F94 File Offset: 0x005E5194
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string RequestAccessEmail
		{
			get
			{
				this.CheckPermissions(SPBasePermissions.EnumeratePermissions);
				return this.GetRequestAccessEmail();
			}
			set
			{
				if (!this.Site.WebApplication.RequestAccessEnabled)
				{
					throw new NotSupportedException(SPResource.GetString("EmailServiceNotConfigured", new object[0]));
				}
				if (SPWebService.ContentService.CreateActiveDirectoryAccounts)
				{
					throw new NotSupportedException(SPResource.GetString("RequestAccessNotAllowedOnVirtualServer", new object[0]));
				}
				if (!this.HasUniqueRoleAssignments)
				{
					throw new SPException(SPResource.GetString("RequestAccessUniqueWebs", new object[0]));
				}
				string requestAccessEmail = this.GetRequestAccessEmail();
				SPGlobal.FilterNullSize(value, 255, "RequestAccessEmail");
				this.Request.SetRequestAccessInfo(this.Url, null, 0U, true, value.Trim());
				if (string.Compare(requestAccessEmail, value.Trim(), StringComparison.OrdinalIgnoreCase) != 0 && SPAuditLog.Enabled)
				{
					this.WriteAuditLog(SharePointAuditOperation.WebRequestAccessModified, new List<ModifiedProperty>
					{
						new ModifiedProperty
						{
							Name = "RequestAccessEnabled",
							OldValue = (!string.IsNullOrWhiteSpace(requestAccessEmail)).ToString(),
							NewValue = (!string.IsNullOrWhiteSpace(value)).ToString()
						},
						new ModifiedProperty
						{
							Name = "RequestAccessEmail",
							OldValue = requestAccessEmail,
							NewValue = value.Trim()
						}
					});
				}
			}
		}

		// Token: 0x17004A31 RID: 18993
		// (get) Token: 0x0600F179 RID: 61817 RVA: 0x005E70D7 File Offset: 0x005E52D7
		// (set) Token: 0x0600F17A RID: 61818 RVA: 0x005E7104 File Offset: 0x005E5304
		internal string OldRequestAccessEmail
		{
			get
			{
				if (this.Properties.ContainsKey("OldRequestAccessEmail"))
				{
					return this.Properties["OldRequestAccessEmail"];
				}
				return string.Empty;
			}
			set
			{
				this.Properties["OldRequestAccessEmail"] = value;
				try
				{
					this.Properties.Update();
					ULS.SendTraceTag(9057695U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated property bag with new value of SPWeb.OldRequestAccessEmail.");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9057696U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update value of OldRequestAccessEmail. Exception: {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x17004A32 RID: 18994
		// (get) Token: 0x0600F17B RID: 61819 RVA: 0x005E717C File Offset: 0x005E537C
		// (set) Token: 0x0600F17C RID: 61820 RVA: 0x005E71A8 File Offset: 0x005E53A8
		internal string AccessRequestSiteDescription
		{
			get
			{
				if (this.Properties.ContainsKey("AccessRequestSiteDescription"))
				{
					return this.Properties["AccessRequestSiteDescription"];
				}
				return string.Empty;
			}
			set
			{
				this.Properties["AccessRequestSiteDescription"] = value;
				try
				{
					this.Properties.Update();
					ULS.SendTraceTag(35456195U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Updated property bag with new value of SPWeb.AccessRequestSiteDescription.");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35456196U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update value of AccessRequestSiteDescription. Exception: {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x17004A33 RID: 18995
		// (get) Token: 0x0600F17D RID: 61821 RVA: 0x005E7220 File Offset: 0x005E5420
		// (set) Token: 0x0600F17E RID: 61822 RVA: 0x005E72E0 File Offset: 0x005E54E0
		internal bool UseAccessRequestDefault
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							this.InitWeb();
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(36229462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UseAccessRequestDefault_get() UnAuthorizedException while performing InitWeb().");
							return false;
						}
					}
				}
				bool flag = 0 != (this.m_lFlags & 1073741824);
				if (string.IsNullOrEmpty(this.GetRequestAccessEmail()) && this.m_defaultEmail)
				{
					flag = true;
				}
				ULS.SendTraceTag(36229463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::UseAccessRequestDefault_get(): Return value for UseAccessRequestDefault was {0}.", new object[] { flag });
				return flag;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 1073741824;
				}
				else
				{
					this.m_lFlags &= -1073741825;
				}
				ULS.SendTraceTag(36229464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::UseAccessRequestDefault_set(): Setting UseAccessRequestDefault value to {0}.", new object[] { value });
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x0600F17F RID: 61823 RVA: 0x005E734D File Offset: 0x005E554D
		internal void SetRequestAccessEmailOnImport(string value)
		{
			SPGlobal.FilterNullSize(value, 255, "RequestAccessEmail");
			this.Request.SetRequestAccessInfo(this.Url, null, 0U, true, value.Trim());
		}

		// Token: 0x17004A34 RID: 18996
		// (get) Token: 0x0600F180 RID: 61824 RVA: 0x005E737C File Offset: 0x005E557C
		public bool RequestAccessEnabled
		{
			get
			{
				if (!SPUtilityInternal.IsUserAuthenticated)
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
				bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
				SharingState sharingState = SharingState.Unspecified;
				if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && 21 == this.WebTemplateId)
				{
					sharingState = this.Site.SiteSubscription.SharingSettings.GetODBAccessRequests(this);
					ULS.SendTraceTag(20316559U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPWeb:RequestAccessEnabled(): ODBAccessRequests from TenantStore is {0}.", new object[] { sharingState.ToString() });
				}
				if (sharingState == SharingState.Off)
				{
					ULS.SendTraceTag(20316560U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPWeb:RequestAccessEnabled: Returning AccessRequests as false for this ODB based on Tenant Admin Setting.");
					return false;
				}
				return !string.IsNullOrEmpty(this.GetRequestAccessEmail()) || (flag && this.UseAccessRequestDefault);
			}
		}

		// Token: 0x0600F181 RID: 61825 RVA: 0x005E745C File Offset: 0x005E565C
		private void EnsureSiteClientTag()
		{
			short? siteClientTag = this.m_siteClientTag;
			int? num = ((siteClientTag != null) ? new int?((int)siteClientTag.GetValueOrDefault()) : null);
			if (num == null)
			{
				this.m_siteClientTag = new short?(this.Request.GetSiteClientTag(this.m_strDefaultUrl));
			}
		}

		// Token: 0x17004A35 RID: 18997
		// (get) Token: 0x0600F182 RID: 61826 RVA: 0x005E74B8 File Offset: 0x005E56B8
		public string SiteClientTag
		{
			get
			{
				this.EnsureSiteClientTag();
				if (string.IsNullOrEmpty(this.m_siteClientTagStr))
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(this.m_siteClientTag);
					stringBuilder.Append("$$");
					stringBuilder.Append(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion);
					this.m_siteClientTagStr = stringBuilder.ToString();
				}
				return this.m_siteClientTagStr;
			}
		}

		// Token: 0x0600F183 RID: 61827 RVA: 0x005E751C File Offset: 0x005E571C
		[ClientCallableMethod(Name = "IncrementSiteClientTag")]
		internal void IncrementSiteClientTag()
		{
			if (this.UserIsSiteAdmin)
			{
				try
				{
					this.EnsureSiteClientTag();
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IncrementSiteClientTag(new Guid?(this.Site.ID)))
					{
						this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					}
					short? siteClientTag = this.m_siteClientTag;
					int? num = ((siteClientTag != null) ? new int?((int)siteClientTag.GetValueOrDefault()) : null);
					if (num != null)
					{
						short? siteClientTag2 = this.m_siteClientTag;
						this.m_siteClientTag = ((siteClientTag2 != null) ? new short?(siteClientTag2.GetValueOrDefault() + 1) : null);
					}
					return;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(7694339U, ULSCat.msoulscat_WSS_General, ex, "IncrementSiteClientTag failed for site: {0} via web: {1}", new object[]
					{
						this.Site.ID,
						this.ID
					});
					throw;
				}
			}
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
		}

		// Token: 0x17004A36 RID: 18998
		// (get) Token: 0x0600F184 RID: 61828 RVA: 0x005E7648 File Offset: 0x005E5848
		// (set) Token: 0x0600F185 RID: 61829 RVA: 0x005E7677 File Offset: 0x005E5877
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(SetProperty = false)]
		public DateTime Created
		{
			get
			{
				if (this.m_TimeCreated == default(DateTime))
				{
					this.InitWebPublic();
				}
				return this.m_TimeCreated;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_TimeCreated = value;
				this.m_bUpdateTimeCreated = true;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A37 RID: 18999
		// (get) Token: 0x0600F186 RID: 61830 RVA: 0x005E768E File Offset: 0x005E588E
		// (set) Token: 0x0600F187 RID: 61831 RVA: 0x005E76A4 File Offset: 0x005E58A4
		[ClientCallableProperty(SetProperty = false)]
		public DateTime LastItemModifiedDate
		{
			get
			{
				if (!this.m_bExtendedProperties)
				{
					this.FetchExtendedProperties();
				}
				return this.m_TimeLastModified;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_TimeLastModified = value;
				this.m_bUpdateTimeLastModified = true;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A38 RID: 19000
		// (get) Token: 0x0600F188 RID: 61832 RVA: 0x005E76BB File Offset: 0x005E58BB
		[ClientCallableProperty(SetProperty = false)]
		public DateTime LastItemUserModifiedDate
		{
			get
			{
				if (!this.m_bExtendedProperties)
				{
					this.FetchExtendedProperties();
				}
				return this.m_TimeLastUserModified;
			}
		}

		// Token: 0x17004A39 RID: 19001
		// (get) Token: 0x0600F189 RID: 61833 RVA: 0x005E76D1 File Offset: 0x005E58D1
		[ClientCallable]
		public bool DocumentLibraryCalloutOfficeWebAppPreviewersDisabled
		{
			get
			{
				return this.Site.WebApplication.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled;
			}
		}

		// Token: 0x17004A3A RID: 19002
		// (get) Token: 0x0600F18A RID: 61834 RVA: 0x005E76E3 File Offset: 0x005E58E3
		[ClientCallable]
		public bool RecycleBinEnabled
		{
			get
			{
				return this.Site.WebApplication.RecycleBinEnabled;
			}
		}

		// Token: 0x17004A3B RID: 19003
		// (get) Token: 0x0600F18B RID: 61835 RVA: 0x005E76F8 File Offset: 0x005E58F8
		public bool RequireDynamicCanary
		{
			get
			{
				if (this.Site != null)
				{
					SPWebApplication webApplication = this.Site.WebApplication;
					if (webApplication != null)
					{
						return webApplication.RequireDynamicCanary(this.Site.Zone);
					}
				}
				return false;
			}
		}

		// Token: 0x17004A3C RID: 19004
		// (get) Token: 0x0600F18C RID: 61836 RVA: 0x005E7738 File Offset: 0x005E5938
		// (set) Token: 0x0600F18D RID: 61837 RVA: 0x005E77BC File Offset: 0x005E59BC
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)]
		public string Title
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID == this.UICulture.LCID)
				{
					if (this.m_strTitle != null)
					{
						return this.m_strTitle;
					}
					this.InitWeb();
					return this.m_strTitle;
				}
				else
				{
					string value = this.TitleResource.Value;
					if (!string.IsNullOrEmpty(this.m_strTitleResourceId) && Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString(this.m_strTitleResourceId, "core", (uint)CultureInfo.CurrentUICulture.LCID) == value)
					{
						return this.m_strTitle;
					}
					return value;
				}
			}
			set
			{
				this.InitWeb();
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.Title, value))
				{
					this.TitleResource.Value = value;
				}
				if (CultureInfo.CurrentUICulture.LCID == this.UICulture.LCID)
				{
					this.m_strTitle = ((value == null) ? "" : value);
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A3D RID: 19005
		// (get) Token: 0x0600F18E RID: 61838 RVA: 0x005E7818 File Offset: 0x005E5A18
		// (set) Token: 0x0600F18F RID: 61839 RVA: 0x005E7835 File Offset: 0x005E5A35
		internal string TitleNoResource
		{
			get
			{
				if (this.m_strTitle != null)
				{
					return this.m_strTitle;
				}
				this.InitWeb();
				return this.m_strTitle;
			}
			set
			{
				this.InitWeb();
				this.m_strTitle = ((value == null) ? "" : value);
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A3E RID: 19006
		// (get) Token: 0x0600F190 RID: 61840 RVA: 0x005E7855 File Offset: 0x005E5A55
		// (set) Token: 0x0600F191 RID: 61841 RVA: 0x005E786E File Offset: 0x005E5A6E
		[ClientCallableProperty(SetProperty = false)]
		public SPUser Author
		{
			get
			{
				this.InitWeb();
				return this.SiteUsers.GetByID((int)this.m_AuthorID);
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.SetAuthor(value);
			}
		}

		// Token: 0x0600F192 RID: 61842 RVA: 0x005E7878 File Offset: 0x005E5A78
		internal void SetAuthor(SPUser author)
		{
			this.InitWeb();
			if (author != null)
			{
				SPUser spuser = this.SiteUsers[author.LoginName];
				if (spuser != null && spuser.Sid == author.Sid)
				{
					this.m_AuthorID = (uint)spuser.ID;
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A3F RID: 19007
		// (get) Token: 0x0600F193 RID: 61843 RVA: 0x005E78C9 File Offset: 0x005E5AC9
		[ClientCallable]
		public string Url
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.Path);
			}
		}

		// Token: 0x17004A40 RID: 19008
		// (get) Token: 0x0600F194 RID: 61844 RVA: 0x005E78D8 File Offset: 0x005E5AD8
		[ClientCallable(Name = "ResourcePath")]
		public SPResourcePath Path
		{
			get
			{
				if (this.IsAppWeb)
				{
					if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(this.m_appWebPath)))
					{
						this.m_appWebPath = this.Site.BuildFullAppWebUrl(this.AppWebDomainId, this.ServerRelativePath);
					}
					return this.m_appWebPath;
				}
				if (this.m_path == null)
				{
					this.m_path = this.Site.MakeFullUrl(this.ServerRelativePath);
				}
				return this.m_path;
			}
		}

		// Token: 0x17004A41 RID: 19009
		// (get) Token: 0x0600F195 RID: 61845 RVA: 0x005E794E File Offset: 0x005E5B4E
		public string NonHostHeaderUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.NonHostHeaderPath);
			}
		}

		// Token: 0x17004A42 RID: 19010
		// (get) Token: 0x0600F196 RID: 61846 RVA: 0x005E795B File Offset: 0x005E5B5B
		internal SPResourcePath NonHostHeaderPath
		{
			get
			{
				if (this.m_nonAppHostHeaderPath == null)
				{
					this.m_nonAppHostHeaderPath = this.Site.MakeNonAppHostHeaderUrl(this.ServerRelativePath);
				}
				return this.m_nonAppHostHeaderPath;
			}
		}

		// Token: 0x17004A43 RID: 19011
		// (get) Token: 0x0600F197 RID: 61847 RVA: 0x005E7988 File Offset: 0x005E5B88
		// (set) Token: 0x0600F198 RID: 61848 RVA: 0x005E7998 File Offset: 0x005E5B98
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain any of the following characters: ([~\"#%&\\*:<>?\\\\{|}\\x7F])|(\\.\\.)|(//)|(^\\.)|(\\.$)|(^_)")]
		[ClientCallableConstraint(FixedId = "urlReserved", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain any of the reserved Urls.")]
		public string ServerRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this.ServerRelativePath);
			}
			set
			{
				this.InitWeb();
				SPGlobal.ValidateWebName(value, true, true);
				string text;
				if ((text = value.Trim()) == string.Empty)
				{
					throw new SPException(SPResource.GetString("CannotRenameWebToEmpty", new object[0]));
				}
				if (SPUtilityInternal.StsCompareStrings(SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl), text))
				{
					return;
				}
				if (!this.Site.IsValidWebUrl(text))
				{
					throw new ArgumentException(SPResource.GetString("InvalidUrl", new object[] { text }));
				}
				this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(text, false);
				this.m_bSvrUrlChanged = true;
			}
		}

		// Token: 0x17004A44 RID: 19012
		// (get) Token: 0x0600F199 RID: 61849 RVA: 0x005E7A31 File Offset: 0x005E5C31
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				if (this.m_strServerRelativeUrl != null)
				{
					return this.m_strServerRelativeUrl;
				}
				this.InitWebPublic();
				return this.m_strServerRelativeUrl;
			}
		}

		// Token: 0x17004A45 RID: 19013
		// (get) Token: 0x0600F19A RID: 61850 RVA: 0x005E7A54 File Offset: 0x005E5C54
		internal string DefaultUrl
		{
			get
			{
				return this.m_strDefaultUrl;
			}
		}

		// Token: 0x17004A46 RID: 19014
		// (get) Token: 0x0600F19B RID: 61851 RVA: 0x005E7A5C File Offset: 0x005E5C5C
		internal SPResourcePath DefaultPath
		{
			get
			{
				return this.m_strDefaultPath;
			}
		}

		// Token: 0x17004A47 RID: 19015
		// (get) Token: 0x0600F19C RID: 61852 RVA: 0x005E7A64 File Offset: 0x005E5C64
		public bool IsRootWeb
		{
			get
			{
				return Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(this.ServerRelativeUrl, this.Site.ServerRelativeUrl);
			}
		}

		// Token: 0x17004A48 RID: 19016
		// (get) Token: 0x0600F19D RID: 61853 RVA: 0x005E7A7C File Offset: 0x005E5C7C
		[ClientCallable(Name = "Id")]
		public Guid ID
		{
			get
			{
				if (this.m_guidId != Guid.Empty)
				{
					return this.m_guidId;
				}
				this.InitWebPublic();
				return this.m_guidId;
			}
		}

		// Token: 0x17004A49 RID: 19017
		// (get) Token: 0x0600F19E RID: 61854 RVA: 0x005E7AA3 File Offset: 0x005E5CA3
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetWebCanonicalId(this);
			}
		}

		// Token: 0x17004A4A RID: 19018
		// (get) Token: 0x0600F19F RID: 61855 RVA: 0x005E7AAB File Offset: 0x005E5CAB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPPropertyBag Properties
		{
			get
			{
				if (this.m_PropertyBag == null)
				{
					this.m_PropertyBag = new SPPropertyBag(new SPPropertyBag.GetProperties(this.GetProperties), new SPPropertyBag.UpdateProperties(this.UpdateProperties));
				}
				return this.m_PropertyBag;
			}
		}

		// Token: 0x17004A4B RID: 19019
		// (get) Token: 0x0600F1A0 RID: 61856 RVA: 0x005E7ADE File Offset: 0x005E5CDE
		public Hashtable AllProperties
		{
			get
			{
				if (this.m_htProperties == null)
				{
					if (this.m_PropertyArray == null)
					{
						this.m_PropertyArray = this.Request.GetWebMetainfo(this.Url);
					}
					this.m_htProperties = Microsoft.SharePoint.Utilities.SPUtility.HashtableFromArray(this.m_PropertyArray);
				}
				return this.m_htProperties;
			}
		}

		// Token: 0x17004A4C RID: 19020
		// (get) Token: 0x0600F1A1 RID: 61857 RVA: 0x005E7B1E File Offset: 0x005E5D1E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public ISet<string> IndexedPropertyKeys
		{
			get
			{
				if (this.m_indexedPropertyKeys == null)
				{
					this.m_indexedPropertyKeys = SPUtilityInternal.GetIndexedPropertyKeys(this.AllProperties);
				}
				return this.m_indexedPropertyKeys;
			}
		}

		// Token: 0x0600F1A2 RID: 61858 RVA: 0x005E7B3F File Offset: 0x005E5D3F
		public void AddProperty(object key, object value)
		{
			this.AllProperties.Add(key, value);
		}

		// Token: 0x0600F1A3 RID: 61859 RVA: 0x005E7B4E File Offset: 0x005E5D4E
		public void DeleteProperty(object key)
		{
			this.AllProperties.Remove(key);
		}

		// Token: 0x0600F1A4 RID: 61860 RVA: 0x005E7B5C File Offset: 0x005E5D5C
		public void SetProperty(object key, object value)
		{
			this.AllProperties[key] = value;
		}

		// Token: 0x0600F1A5 RID: 61861 RVA: 0x005E7B6B File Offset: 0x005E5D6B
		public object GetProperty(object key)
		{
			return this.AllProperties[key];
		}

		// Token: 0x17004A4D RID: 19021
		// (get) Token: 0x0600F1A6 RID: 61862 RVA: 0x005E7B79 File Offset: 0x005E5D79
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(Name = "AllProperties")]
		internal SPPropertyValues AllProperties_Client
		{
			get
			{
				if (this.m_allProps == null)
				{
					this.m_allProps = new SPWebPropertyValues(this);
				}
				return this.m_allProps;
			}
		}

		// Token: 0x17004A4E RID: 19022
		// (get) Token: 0x0600F1A7 RID: 61863 RVA: 0x005E7B95 File Offset: 0x005E5D95
		[ClientCallableProperty]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid AppInstanceId
		{
			get
			{
				if (this.m_appInstanceId == null)
				{
					this.InitWebPublic();
				}
				return this.m_appInstanceId.Value;
			}
		}

		// Token: 0x17004A4F RID: 19023
		// (get) Token: 0x0600F1A8 RID: 61864 RVA: 0x005E7BB5 File Offset: 0x005E5DB5
		internal Uri RemoteAppUrl
		{
			get
			{
				this.InitWebPublic();
				if (null == this.m_remoteAppUrl && !string.IsNullOrEmpty(this.m_remoteAppUrlString))
				{
					this.m_remoteAppUrl = new Uri(this.m_remoteAppUrlString);
				}
				return this.m_remoteAppUrl;
			}
		}

		// Token: 0x17004A50 RID: 19024
		// (get) Token: 0x0600F1A9 RID: 61865 RVA: 0x005E7BEF File Offset: 0x005E5DEF
		internal string OAuthAppId
		{
			get
			{
				this.InitWebPublic();
				return this.m_oauthAppId;
			}
		}

		// Token: 0x17004A51 RID: 19025
		// (get) Token: 0x0600F1AA RID: 61866 RVA: 0x005E7BFD File Offset: 0x005E5DFD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string AppDatabaseName
		{
			get
			{
				this.InitWebPublic();
				return this.m_appDatabaseName;
			}
		}

		// Token: 0x17004A52 RID: 19026
		// (get) Token: 0x0600F1AB RID: 61867 RVA: 0x005E7C0B File Offset: 0x005E5E0B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid AppDatabaseServerReferenceId
		{
			get
			{
				this.InitWebPublic();
				return this.m_appDatabaseServerReferenceId;
			}
		}

		// Token: 0x17004A53 RID: 19027
		// (get) Token: 0x0600F1AC RID: 61868 RVA: 0x005E7C19 File Offset: 0x005E5E19
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public string AppDatabaseTargetApplicationId
		{
			get
			{
				this.InitWebPublic();
				return this.m_appDatabaseTargetApplicationId;
			}
		}

		// Token: 0x17004A54 RID: 19028
		// (get) Token: 0x0600F1AD RID: 61869 RVA: 0x005E7C28 File Offset: 0x005E5E28
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public DateTime? AppDatabaseLastAccessedDate
		{
			get
			{
				this.InitWebPublic();
				if (!string.IsNullOrEmpty(this.m_appDatabaseLastAccessedDate))
				{
					return new DateTime?(DateTime.Parse(this.m_appDatabaseLastAccessedDate, DateTimeFormatInfo.InvariantInfo));
				}
				return null;
			}
		}

		// Token: 0x17004A55 RID: 19029
		// (get) Token: 0x0600F1AE RID: 61870 RVA: 0x005E7C67 File Offset: 0x005E5E67
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAppDatabaseStorageState AppDatabaseStorageState
		{
			get
			{
				this.InitWebPublic();
				return this.m_appDatabaseStorageState;
			}
		}

		// Token: 0x0600F1AF RID: 61871 RVA: 0x005E7C78 File Offset: 0x005E5E78
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool TrySetAppDatabaseStorageState(SPAppDatabaseStorageState expectedState, SPAppDatabaseStorageState newState)
		{
			ULS.SendTraceTag(4257614U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseStorageState: Setting StorageState(expected:'{0}', new:'{1}') for app (id:'{2}', db:'{3}').", new object[] { expectedState, newState, this.AppInstanceId, this.AppDatabaseName });
			this.EnsureValidDatabaseApp();
			bool flag = this.Request.CheckSetAppDatabaseStorageState(this.Url, (int)expectedState, (int)newState);
			ULS.SendTraceTag(4257615U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseStorageState: isSuccess = '{0}'.", new object[] { flag });
			if (flag)
			{
				this.m_appDatabaseStorageState = newState;
			}
			return flag;
		}

		// Token: 0x0600F1B0 RID: 61872 RVA: 0x005E7D18 File Offset: 0x005E5F18
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool TrySetAppDatabaseAsAccessed()
		{
			string text = DateTime.UtcNow.ToString("d", DateTimeFormatInfo.InvariantInfo);
			ULS.SendTraceTag(4257616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseAsAccessed: Setting LastAccessedDate = '{0}' for app (id:'{1}', db:'{2}').", new object[] { text, this.AppInstanceId, this.AppDatabaseName });
			this.EnsureValidDatabaseApp();
			bool flag = this.Request.SetAppDatabaseLastAccessedDate(this.Url, text);
			ULS.SendTraceTag(4257617U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.TrySetAppDatabaseAsAccessed: isSuccess = '{0}'.", new object[] { flag });
			if (flag)
			{
				this.m_appDatabaseLastAccessedDate = text;
			}
			return flag;
		}

		// Token: 0x0600F1B1 RID: 61873 RVA: 0x005E7DC4 File Offset: 0x005E5FC4
		private void EnsureValidDatabaseApp()
		{
			if (string.IsNullOrWhiteSpace(this.AppInstanceId.ToString()) || string.IsNullOrWhiteSpace(this.AppDatabaseName))
			{
				throw new NotSupportedException(SPResource.GetString("UpdatesToThisFieldNotAllowed", new object[0]));
			}
		}

		// Token: 0x0600F1B2 RID: 61874 RVA: 0x005E7E0F File Offset: 0x005E600F
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPAppInstance GetAppInstanceById(Guid appInstanceId)
		{
			return SPAppCatalog.GetAppInstance(this, appInstanceId);
		}

		// Token: 0x0600F1B3 RID: 61875 RVA: 0x005E7E18 File Offset: 0x005E6018
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public IList<SPAppInstance> GetAppInstancesByProductId(Guid productId)
		{
			return SPAppCatalog.GetAppInstancesByProductId(this, productId);
		}

		// Token: 0x0600F1B4 RID: 61876 RVA: 0x005E7E21 File Offset: 0x005E6021
		[ClientCallable]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(ReturnObjectIdentity = true)]
		public SPAppInstance LoadAndInstallAppInSpecifiedLocale(Stream appPackageStream, int installationLocaleLCID)
		{
			if (appPackageStream == null)
			{
				throw new ArgumentNullException("appPackageStream");
			}
			return this.LoadApp(appPackageStream, true, installationLocaleLCID);
		}

		// Token: 0x0600F1B5 RID: 61877 RVA: 0x005E7E3C File Offset: 0x005E603C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(ReturnObjectIdentity = true)]
		public SPAppInstance LoadApp(Stream appPackageStream, int installationLocaleLCID)
		{
			if (appPackageStream == null)
			{
				throw new ArgumentNullException("appPackageStream");
			}
			SPAppInstance spappInstance = this.LoadApp(appPackageStream, false, installationLocaleLCID);
			spappInstance.EnsureOAuthAppId(this);
			return spappInstance;
		}

		// Token: 0x0600F1B6 RID: 61878 RVA: 0x005E7E6C File Offset: 0x005E606C
		private SPAppInstance LoadApp(Stream appPackageStream, bool doInstall, int installationLocaleLCID)
		{
			CultureInfo cultureInfo;
			try
			{
				cultureInfo = new CultureInfo(installationLocaleLCID);
			}
			catch (CultureNotFoundException ex)
			{
				throw new ArgumentException(ex.Message, "installationLocaleLCID");
			}
			SPApp spapp = SPApp.LoadAppWithRemoteChecks(this, appPackageStream);
			Guid guid = spapp.CreateAppInstance(this, cultureInfo);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(this, guid);
			if (doInstall)
			{
				appInstance.Install();
			}
			return appInstance;
		}

		// Token: 0x0600F1B7 RID: 61879 RVA: 0x005E7ECC File Offset: 0x005E60CC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		[ClientCallableMethod(ReturnObjectIdentity = true)]
		public SPAppInstance LoadAndInstallApp(Stream appPackageStream)
		{
			return this.LoadAndInstallAppInSpecifiedLocale(appPackageStream, CultureInfo.InvariantCulture.LCID);
		}

		// Token: 0x17004A56 RID: 19030
		// (get) Token: 0x0600F1B8 RID: 61880 RVA: 0x005E7EDF File Offset: 0x005E60DF
		[Obsolete("this property always returns System.Web.Configuration.AuthenticationMode.Windows")]
		public AuthenticationMode AuthenticationMode
		{
			get
			{
				return AuthenticationMode.Windows;
			}
		}

		// Token: 0x17004A57 RID: 19031
		// (get) Token: 0x0600F1B9 RID: 61881 RVA: 0x005E7EE4 File Offset: 0x005E60E4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsADAccountCreationMode
		{
			get
			{
				bool flag = this.Site.WebApplication is SPAdministrationWebApplication;
				return !flag && this.Site.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts;
			}
		}

		// Token: 0x17004A58 RID: 19032
		// (get) Token: 0x0600F1BA RID: 61882 RVA: 0x005E7F29 File Offset: 0x005E6129
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public bool IsADEmailEnabled
		{
			get
			{
				return this.Site.WebApplication.SendLoginCredentialsByEmail;
			}
		}

		// Token: 0x17004A59 RID: 19033
		// (get) Token: 0x0600F1BB RID: 61883 RVA: 0x005E7F3B File Offset: 0x005E613B
		public bool MasterPageReferenceEnabled
		{
			get
			{
				return this.Site.WebApplication.MasterPageReferenceEnabled;
			}
		}

		// Token: 0x17004A5A RID: 19034
		// (get) Token: 0x0600F1BC RID: 61884 RVA: 0x005E7F4D File Offset: 0x005E614D
		// (set) Token: 0x0600F1BD RID: 61885 RVA: 0x005E7F69 File Offset: 0x005E6169
		public bool PresenceEnabled
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 1) == 1;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 1;
				}
				else
				{
					this.m_lFlags &= -2;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A5B RID: 19035
		// (get) Token: 0x0600F1BE RID: 61886 RVA: 0x005E7F9C File Offset: 0x005E619C
		internal bool EffectiveExcludeFromOfflineClient
		{
			get
			{
				bool excludeOfflineClient = this.SiteSubscriptionSettingsCache.ExcludeOfflineClient;
				return excludeOfflineClient || this.ExcludeFromOfflineClient;
			}
		}

		// Token: 0x17004A5C RID: 19036
		// (get) Token: 0x0600F1BF RID: 61887 RVA: 0x005E7FC0 File Offset: 0x005E61C0
		// (set) Token: 0x0600F1C0 RID: 61888 RVA: 0x005E7FE3 File Offset: 0x005E61E3
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ExcludeFromOfflineClient
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 524288) != 0;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 524288;
				}
				else
				{
					this.m_lFlags &= -524289;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A5D RID: 19037
		// (get) Token: 0x0600F1C1 RID: 61889 RVA: 0x005E801B File Offset: 0x005E621B
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ThirdPartyMdmEnabled
		{
			get
			{
				return this.SiteSubscriptionSettingsCache.ThirdPartyMdmEnabled;
			}
		}

		// Token: 0x17004A5E RID: 19038
		// (get) Token: 0x0600F1C2 RID: 61890 RVA: 0x005E8028 File Offset: 0x005E6228
		internal bool TenantHoldEnabled
		{
			get
			{
				return this.SiteSubscriptionSettingsCache.TenantHoldEnabled;
			}
		}

		// Token: 0x17004A5F RID: 19039
		// (get) Token: 0x0600F1C3 RID: 61891 RVA: 0x005E8035 File Offset: 0x005E6235
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		internal bool TenantTagPolicyEnabled
		{
			get
			{
				return this.SiteSubscriptionSettingsCache.TenantTagPolicyEnabled;
			}
		}

		// Token: 0x17004A60 RID: 19040
		// (get) Token: 0x0600F1C4 RID: 61892 RVA: 0x005E8044 File Offset: 0x005E6244
		// (set) Token: 0x0600F1C5 RID: 61893 RVA: 0x005E8140 File Offset: 0x005E6340
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ContainsConfidentialInfo
		{
			get
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(5566789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::ContainsConfidentialInfo_get() Tried to access this property in 14 mode. Returning false.");
					return false;
				}
				if (this.m_lFlags == -1)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							this.InitWeb();
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(5566790U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::ContainsConfidentialInfo_get() UnAuthorizedException while performing InitWeb().");
							return false;
						}
					}
				}
				bool flag = 0 != (this.m_lFlags & 67108864);
				if (flag)
				{
					bool flag2 = false;
					flag = flag && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, this) && SPSelfServiceCreateHelper.GetAllowSiteConfidentialityFromTenant(this.Site.SiteSubscription, out flag2) && flag2;
				}
				ULS.SendTraceTag(5566791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::ContainsConfidentialInfo_get(): Return value for ContainsConfidentialInfo was {0}.", new object[] { flag });
				return flag;
			}
			set
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(5566792U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::ContainsConfidentialInfo_set() Tried to set this property in 14 mode. Throwing invalid operation exception.");
					throw new InvalidOperationException();
				}
				bool flag = false;
				if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, this) || !SPSelfServiceCreateHelper.GetAllowSiteConfidentialityFromTenant(this.Site.SiteSubscription, out flag) || !flag)
				{
					ULS.SendTraceTag(5566793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::ContainsConfidentialInfo_set(): Since the DLPLite flight is off, or tenant setting does not allow changing this property, this value will not be set for ContainsConfidentialInfo to {0}.", new object[] { value });
					return;
				}
				this.InitWeb();
				if (value)
				{
					SPReliabilityMonitorBase.WriteStartTag(5566794U, "DLPLite: [SPWeb::ContainsConfidentialInfo_set()] Site is being marked as having confidential information.", null, default(Guid), SPLogType.Engagement, null, null);
					this.m_lFlags |= 67108864;
				}
				else
				{
					this.m_lFlags &= -67108865;
				}
				ULS.SendTraceTag(5566795U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::ContainsConfidentialInfo_set(): Setting value for ContainsConfidentialInfo to {0}.", new object[] { value });
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A61 RID: 19041
		// (get) Token: 0x0600F1C6 RID: 61894 RVA: 0x005E8244 File Offset: 0x005E6444
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPDataLeakagePreventionStatusInfo DataLeakagePreventionStatusInfo
		{
			get
			{
				SPReliabilityMonitorBase.WriteStartTag(8271113U, "DataLeakagePreventionStatusInfo invoked", null, default(Guid), SPLogType.Engagement, null, null);
				SPDataLeakagePreventionStatusInfo spdataLeakagePreventionStatusInfo = new SPDataLeakagePreventionStatusInfo();
				spdataLeakagePreventionStatusInfo.ExternalSharingTipsEnabled = this.Site.ExternalSharingTipsEnabled;
				spdataLeakagePreventionStatusInfo.ContainsConfidentialInfo = this.ContainsConfidentialInfo;
				if (spdataLeakagePreventionStatusInfo.ExternalSharingTipsEnabled)
				{
					SPReliabilityMonitorBase.WriteStartTag(8271114U, "DataLeakagePreventionStatusInfo ExternalSharingTipsEnabled is true.", null, default(Guid), SPLogType.Engagement, null, null);
				}
				if (spdataLeakagePreventionStatusInfo.ContainsConfidentialInfo)
				{
					SPReliabilityMonitorBase.WriteStartTag(8271115U, "DataLeakagePreventionStatusInfo ContainsConfidentialInfo is true.", null, default(Guid), SPLogType.Engagement, null, null);
				}
				spdataLeakagePreventionStatusInfo.ExternalSharingTipsLearnMoreUrl = (spdataLeakagePreventionStatusInfo.ExternalSharingTipsEnabled ? SPCollaborationTypesHelper.GetExternalSharingHelpLinkUrlWithDefault(this.Site.SiteSubscription) : string.Empty);
				spdataLeakagePreventionStatusInfo.ContainsConfidentialInfoLearnMoreUrl = (spdataLeakagePreventionStatusInfo.ContainsConfidentialInfo ? SPSelfServiceCreateHelper.GetAllowSiteConfidentialityHelpLinkUrlWithDefault(this.Site.SiteSubscription) : string.Empty);
				return spdataLeakagePreventionStatusInfo;
			}
		}

		// Token: 0x17004A62 RID: 19042
		// (get) Token: 0x0600F1C7 RID: 61895 RVA: 0x005E8324 File Offset: 0x005E6524
		// (set) Token: 0x0600F1C8 RID: 61896 RVA: 0x005E84EC File Offset: 0x005E66EC
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool MembersCanShare
		{
			get
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(3237023U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::MembersCanShare_get() Tried to access this property in 14 mode. Returning false.");
					return false;
				}
				if (!this.HasUniqueRoleAssignments)
				{
					ULS.SendTraceTag(3237024U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get() Returning MembersCanShare value from parent web since current web doesn't have UniqueRoleAssignments.");
					return this.FirstUniqueAncestorWeb.MembersCanShare;
				}
				if (this.m_lFlags == -1)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							this.InitWeb();
						}
						catch (UnauthorizedAccessException)
						{
							ULS.SendTraceTag(3237025U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::MembersCanShare_get() UnAuthorizedException while performing InitWeb().");
							return false;
						}
					}
				}
				SharingState sharingState = SharingState.Unspecified;
				if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && this.WebTemplateId == 21)
				{
					sharingState = this.Site.SiteSubscription.SharingSettings.GetODBMembersCanShare(this);
					ULS.SendTraceTag(20050639U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): MCSODBPolicy from TenantStore is {0}.", new object[] { sharingState.ToString() });
				}
				switch (sharingState)
				{
				case SharingState.Unspecified:
					ULS.SendTraceTag(20050642U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): Tenant Admin has not specified ODB MCS policy.");
					break;
				case SharingState.On:
					ULS.SendTraceTag(20050641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): Returning MCS as true for this ODB based on Tenant Admin Setting.");
					return true;
				case SharingState.Off:
					ULS.SendTraceTag(20050640U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_get(): Returning MCS as false for this ODB based on Tenant Admin Setting.");
					return false;
				}
				bool flag = 0 != (this.m_lFlags & 16777216);
				ULS.SendTraceTag(3237026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::MembersCanShare_get(): Return value for MembersCanShare was {0}.", new object[] { flag });
				return flag;
			}
			set
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(3237027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::MembersCanShare_set() Tried to set this property in 14 mode. Throwing invalid operation exception.");
					throw new InvalidOperationException();
				}
				if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && this.WebTemplateId == 21)
				{
					SharingState odbmembersCanShare = this.Site.SiteSubscription.SharingSettings.GetODBMembersCanShare(this);
					ULS.SendTraceTag(20050643U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_set(): MCSODBPolicy from TenantStore is {0}.", new object[] { odbmembersCanShare.ToString() });
					if (odbmembersCanShare != SharingState.Unspecified)
					{
						ULS.SendTraceTag(20050644U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Aclinv::MembersCanShare_set(): TenantAdmin does not allow MembersCanShare for ODB to be set.");
						throw new SPException(SPResource.GetString("OrganizationManagingSettingsMessage", new object[0]));
					}
				}
				this.InitWeb();
				if (this.membersCanShareOldValue == null)
				{
					this.membersCanShareOldValue = new bool?((this.m_lFlags & 16777216) != 0);
				}
				if (value)
				{
					this.m_lFlags |= 16777216;
				}
				else
				{
					this.m_lFlags &= -16777217;
				}
				ULS.SendTraceTag(3237056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::MembersCanShare_set(): Setting value for MembersCanShare to {0}.", new object[] { value });
				this.m_bIsDirty = true;
				this.membersCanShareChanged = this.membersCanShareOldValue.Value != value;
			}
		}

		// Token: 0x17004A63 RID: 19043
		// (get) Token: 0x0600F1C9 RID: 61897 RVA: 0x005E8664 File Offset: 0x005E6864
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public bool PreviewFeaturesEnabled
		{
			get
			{
				return this.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled;
			}
		}

		// Token: 0x17004A64 RID: 19044
		// (get) Token: 0x0600F1CA RID: 61898 RVA: 0x005E8680 File Offset: 0x005E6880
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool NotificationsInOneDriveForBusinessEnabled
		{
			get
			{
				bool flag = true;
				SPSiteSubscription siteSubscription = this.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					bool flag2;
					if (settings != null && settings.TryGetProperty("SendNotificationsODB", out flag2))
					{
						flag = flag2;
					}
				}
				return flag;
			}
		}

		// Token: 0x17004A65 RID: 19045
		// (get) Token: 0x0600F1CB RID: 61899 RVA: 0x005E86BC File Offset: 0x005E68BC
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool NotificationsInSharePointEnabled
		{
			get
			{
				bool flag = true;
				SPSiteSubscription siteSubscription = this.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					bool flag2;
					if (settings != null && settings.TryGetProperty("SendNotificationsSharepoint", out flag2))
					{
						flag = flag2;
					}
				}
				return flag;
			}
		}

		// Token: 0x17004A66 RID: 19046
		// (get) Token: 0x0600F1CC RID: 61900 RVA: 0x005E86F8 File Offset: 0x005E68F8
		internal bool EnableCompanyWideSharingLinks
		{
			get
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(17081025U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Aclinv::EnableCompanyWideSharingLinks_get() Tried to access this property in 14 mode. Returning false.");
					return false;
				}
				bool disableCompanyWideSharingLinks = this.Site.DisableCompanyWideSharingLinks;
				bool flag;
				if (SPKillSwitch.IsActivated(SPWeb.RemoveMCSFromEnableCompanyWideSharingLinksChecksKillswitchId, "2/27/2018", "Sharing_RemoveMCSFromEnableCompanyWideSharingLinksChecks"))
				{
					flag = !disableCompanyWideSharingLinks && (this.WebTemplateId == 21 || this.MembersCanShare);
				}
				else
				{
					flag = !disableCompanyWideSharingLinks;
				}
				ULS.SendTraceTag(17081026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::EnableCompanyWideSharingLinks_get(): Return value for EnableCompanyWideSharingLinks was {0}.", new object[] { flag });
				return flag;
			}
		}

		// Token: 0x17004A67 RID: 19047
		// (get) Token: 0x0600F1CD RID: 61901 RVA: 0x005E879C File Offset: 0x005E699C
		// (set) Token: 0x0600F1CE RID: 61902 RVA: 0x005E882C File Offset: 0x005E6A2C
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool DisableAppViews
		{
			get
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(19771481U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::DisableAppViews_get() Tried to access this property in 14 mode. Returning false.");
					return false;
				}
				bool flag;
				if (this.Site.DisableAppViews)
				{
					flag = true;
				}
				else
				{
					if (this.m_lFlags == -1)
					{
						this.InitWeb();
					}
					flag = 0 != (this.m_lFlags & 134217728);
				}
				ULS.SendTraceTag(19771482U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableAppViews_get(): Return value for DisableAppViews was {0}.", new object[] { flag });
				return flag;
			}
			set
			{
				this.InitWeb();
				ULS.SendTraceTag(19771483U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableAppViews_set(): Setting DisableAppViews value to {0}.", new object[] { value });
				if (value)
				{
					this.m_lFlags |= 134217728;
				}
				else
				{
					this.m_lFlags &= -134217729;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A68 RID: 19048
		// (get) Token: 0x0600F1CF RID: 61903 RVA: 0x005E889C File Offset: 0x005E6A9C
		internal bool InternalDisableAppViews
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				bool flag = 0 != (this.m_lFlags & 134217728);
				ULS.SendTraceTag(19771484U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::InternalDisableAppViews_get(): Return value for InternalDisableAppViews was {0}.", new object[] { flag });
				return flag;
			}
		}

		// Token: 0x17004A69 RID: 19049
		// (get) Token: 0x0600F1D0 RID: 61904 RVA: 0x005E88F8 File Offset: 0x005E6AF8
		// (set) Token: 0x0600F1D1 RID: 61905 RVA: 0x005E8988 File Offset: 0x005E6B88
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool DisableFlows
		{
			get
			{
				if (this.UIVersion < 15)
				{
					ULS.SendTraceTag(19771485U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPWeb::DisableFlows_get() Tried to access this property in 14 mode. Returning false.");
					return false;
				}
				bool flag;
				if (this.Site.DisableFlows)
				{
					flag = true;
				}
				else
				{
					if (this.m_lFlags == -1)
					{
						this.InitWeb();
					}
					flag = 0 != (this.m_lFlags & 268435456);
				}
				ULS.SendTraceTag(19771486U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableFlows_get(): Return value for DisableFlows was {0}.", new object[] { flag });
				return flag;
			}
			set
			{
				this.InitWeb();
				ULS.SendTraceTag(19771487U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::DisableFlows_set(): Setting DisableFlows value to {0}.", new object[] { value });
				if (value)
				{
					this.m_lFlags |= 268435456;
				}
				else
				{
					this.m_lFlags &= -268435457;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A6A RID: 19050
		// (get) Token: 0x0600F1D2 RID: 61906 RVA: 0x005E89F8 File Offset: 0x005E6BF8
		internal bool InternalDisableFlows
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				bool flag = 0 != (this.m_lFlags & 268435456);
				ULS.SendTraceTag(19771488U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPWeb::InternalDisableFlows_get(): Return value for InternalDisableFlows was {0}.", new object[] { flag });
				return flag;
			}
		}

		// Token: 0x17004A6B RID: 19051
		// (get) Token: 0x0600F1D3 RID: 61907 RVA: 0x005E8A54 File Offset: 0x005E6C54
		// (set) Token: 0x0600F1D4 RID: 61908 RVA: 0x005E8ABC File Offset: 0x005E6CBC
		[ClientCallable]
		public bool EnableMinimalDownload
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							this.InitWeb();
						}
						catch (UnauthorizedAccessException)
						{
							return false;
						}
					}
				}
				return 0 != (this.m_lFlags & 1048576);
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					if (this.UIVersion < 15)
					{
						throw new InvalidOperationException();
					}
					this.m_lFlags |= 1048576;
				}
				else
				{
					this.m_lFlags &= -1048577;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A6C RID: 19052
		// (get) Token: 0x0600F1D5 RID: 61909 RVA: 0x005E8B0F File Offset: 0x005E6D0F
		// (set) Token: 0x0600F1D6 RID: 61910 RVA: 0x005E8B32 File Offset: 0x005E6D32
		internal bool HasListScopedUserCustomActions
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return 0 != (this.m_lFlags & 131072);
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 131072;
				}
				else
				{
					this.m_lFlags &= -131073;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x0600F1D7 RID: 61911 RVA: 0x005E8B6C File Offset: 0x005E6D6C
		internal bool HasListsWithUniquePermissions()
		{
			SPListCollection splistCollection = new SPListCollection(this, true);
			foreach (object obj in splistCollection)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate != SPListTemplateType.WebTemplateCatalog && splist.BaseTemplate != SPListTemplateType.WebPartCatalog && splist.BaseTemplate != SPListTemplateType.ListTemplateCatalog && splist.BaseTemplate != SPListTemplateType.SolutionCatalog && splist.BaseTemplate != SPListTemplateType.UserInformation && splist.BaseTemplate != SPListTemplateType.MasterPageCatalog && !splist.Hidden && (splist.HasUniqueRoleAssignments || splist.HasUniqueScopes))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17004A6D RID: 19053
		// (get) Token: 0x0600F1D8 RID: 61912 RVA: 0x005E8C20 File Offset: 0x005E6E20
		// (set) Token: 0x0600F1D9 RID: 61913 RVA: 0x005E8C43 File Offset: 0x005E6E43
		internal bool HasWebScopedUserCustomActions
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return 0 != (this.m_lFlags & 65536);
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 65536;
				}
				else
				{
					this.m_lFlags &= -65537;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A6E RID: 19054
		// (get) Token: 0x0600F1DA RID: 61914 RVA: 0x005E8C7B File Offset: 0x005E6E7B
		public bool EffectivePresenceEnabled
		{
			get
			{
				return this.PresenceEnabled && this.Site.WebApplication.PresenceEnabled;
			}
		}

		// Token: 0x17004A6F RID: 19055
		// (get) Token: 0x0600F1DB RID: 61915 RVA: 0x005E8C97 File Offset: 0x005E6E97
		// (set) Token: 0x0600F1DC RID: 61916 RVA: 0x005E8CB3 File Offset: 0x005E6EB3
		[ClientCallable]
		public bool SyndicationEnabled
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 8) == 0;
			}
			set
			{
				this.InitWeb();
				if (!value)
				{
					this.m_lFlags |= 8;
				}
				else
				{
					this.m_lFlags &= -9;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A70 RID: 19056
		// (get) Token: 0x0600F1DD RID: 61917 RVA: 0x005E8CE4 File Offset: 0x005E6EE4
		[ClientCallable]
		public bool AllowRssFeeds
		{
			get
			{
				return this.Site.AllowRssFeeds && this.SyndicationEnabled;
			}
		}

		// Token: 0x17004A71 RID: 19057
		// (get) Token: 0x0600F1DE RID: 61918 RVA: 0x005E8CFB File Offset: 0x005E6EFB
		// (set) Token: 0x0600F1DF RID: 61919 RVA: 0x005E8D1B File Offset: 0x005E6F1B
		[ClientCallable]
		public bool QuickLaunchEnabled
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 32) != 0;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 32;
				}
				else
				{
					this.m_lFlags &= -33;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A72 RID: 19058
		// (get) Token: 0x0600F1E0 RID: 61920 RVA: 0x005E8D4D File Offset: 0x005E6F4D
		// (set) Token: 0x0600F1E1 RID: 61921 RVA: 0x005E8D8C File Offset: 0x005E6F8C
		[ClientCallable]
		public bool HorizontalQuickLaunch
		{
			get
			{
				if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					return (this.m_lFlags2 & 1L) != 0L;
				}
				return false;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					if (value)
					{
						this.m_lFlags2 |= 1L;
					}
					else
					{
						this.m_lFlags2 &= -2L;
					}
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A73 RID: 19059
		// (get) Token: 0x0600F1E2 RID: 61922 RVA: 0x005E8DEF File Offset: 0x005E6FEF
		// (set) Token: 0x0600F1E3 RID: 61923 RVA: 0x005E8E2C File Offset: 0x005E702C
		internal bool HasPendingWebTemplateExtension
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					return (this.m_lFlags2 & 8L) != 0L;
				}
				return false;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					if (value)
					{
						this.m_lFlags2 |= 8L;
					}
					else
					{
						this.m_lFlags2 &= -9L;
					}
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A74 RID: 19060
		// (get) Token: 0x0600F1E4 RID: 61924 RVA: 0x005E8E8A File Offset: 0x005E708A
		// (set) Token: 0x0600F1E5 RID: 61925 RVA: 0x005E8EC8 File Offset: 0x005E70C8
		public bool HasAutogeneratedWebLogo
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPWeb.HasAutogenerateWebLogoKillSwitchId, "1/12/2018", "HasAutogeneratedWebLogo"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					return (this.m_lFlags2 & 15L) != 0L;
				}
				return false;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWeb.HasAutogenerateWebLogoKillSwitchId, "1/12/2018", "HasAutogeneratedWebLogo"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					if (value)
					{
						this.m_lFlags2 |= 15L;
					}
					else
					{
						this.m_lFlags2 &= -16L;
					}
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A75 RID: 19061
		// (get) Token: 0x0600F1E6 RID: 61926 RVA: 0x005E8F28 File Offset: 0x005E7128
		// (set) Token: 0x0600F1E7 RID: 61927 RVA: 0x005E8FA0 File Offset: 0x005E71A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable(IsBeta = true)]
		public SPVariantThemeType HeaderEmphasis
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPWeb.HeaderEmphasisFlagKillSwitchId, "3/27/2018", "HeaderEmphasisFlag"))
				{
					return SPVariantThemeType.None;
				}
				if (this.m_lFlags2 == -1L)
				{
					this.InitWeb();
				}
				int num = 0;
				if ((this.m_lFlags2 & 16L) == 16L)
				{
					num++;
				}
				if ((this.m_lFlags2 & 32L) == 32L)
				{
					num += 2;
				}
				switch (num)
				{
				case 2:
					return SPVariantThemeType.Soft;
				case 3:
					return SPVariantThemeType.Strong;
				default:
					return SPVariantThemeType.None;
				}
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPWeb.HeaderEmphasisFlagKillSwitchId, "3/27/2018", "HeaderEmphasisFlag"))
				{
					if (this.m_lFlags2 == -1L)
					{
						this.InitWeb();
					}
					if ((SPVariantThemeType.Soft & value) == SPVariantThemeType.Soft)
					{
						this.m_lFlags2 |= 32L;
					}
					else
					{
						this.m_lFlags2 &= -33L;
					}
					if (((SPVariantThemeType)1 & value) == (SPVariantThemeType)1)
					{
						this.m_lFlags2 |= 16L;
					}
					else
					{
						this.m_lFlags2 &= -17L;
					}
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A76 RID: 19062
		// (get) Token: 0x0600F1E8 RID: 61928 RVA: 0x005E902C File Offset: 0x005E722C
		// (set) Token: 0x0600F1E9 RID: 61929 RVA: 0x005E904F File Offset: 0x005E724F
		public bool HideSiteContentsLink
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 4194304) != 0;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 4194304;
				}
				else
				{
					this.m_lFlags &= -4194305;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A77 RID: 19063
		// (get) Token: 0x0600F1EA RID: 61930 RVA: 0x005E9087 File Offset: 0x005E7287
		// (set) Token: 0x0600F1EB RID: 61931 RVA: 0x005E90A8 File Offset: 0x005E72A8
		[ClientCallable]
		public bool TreeViewEnabled
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 64) != 0;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 64;
					SPReliabilityMonitorBase.WriteStartTag(5251466U, "Navigation_TreeViewEnabled", null, default(Guid), SPLogType.Engagement, null, null);
				}
				else
				{
					this.m_lFlags &= -65;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A78 RID: 19064
		// (get) Token: 0x0600F1EC RID: 61932 RVA: 0x005E9101 File Offset: 0x005E7301
		// (set) Token: 0x0600F1ED RID: 61933 RVA: 0x005E9121 File Offset: 0x005E7321
		public bool ParserEnabled
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 128) == 0;
			}
			set
			{
				this.InitWeb();
				if (!value)
				{
					this.m_lFlags |= 128;
				}
				else
				{
					this.m_lFlags &= -129;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A79 RID: 19065
		// (get) Token: 0x0600F1EE RID: 61934 RVA: 0x005E9159 File Offset: 0x005E7359
		// (set) Token: 0x0600F1EF RID: 61935 RVA: 0x005E917C File Offset: 0x005E737C
		public bool CacheAllSchema
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 512) != 0;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 512;
				}
				else
				{
					this.m_lFlags &= -513;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A7A RID: 19066
		// (get) Token: 0x0600F1F0 RID: 61936 RVA: 0x005E91B4 File Offset: 0x005E73B4
		// (set) Token: 0x0600F1F1 RID: 61937 RVA: 0x005E91D7 File Offset: 0x005E73D7
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public bool CommentsOnSitePagesDisabled
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return 0 != (this.m_lFlags & 536870912);
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 536870912;
				}
				else
				{
					this.m_lFlags &= -536870913;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A7B RID: 19067
		// (get) Token: 0x0600F1F2 RID: 61938 RVA: 0x005E920F File Offset: 0x005E740F
		internal bool EffectiveCommentsOnSitePagesDisabled
		{
			get
			{
				return this.CommentsOnSitePagesDisabled || this.Site.EffectiveCommentsOnSitePagesDisabled;
			}
		}

		// Token: 0x17004A7C RID: 19068
		// (get) Token: 0x0600F1F3 RID: 61939 RVA: 0x005E9228 File Offset: 0x005E7428
		internal SPCommentsDisabledScope CommentsOnSitePagesDisabledScope
		{
			get
			{
				SPCommentsDisabledScope spcommentsDisabledScope = this.Site.CommentsOnSitePagesDisabledScope;
				if (spcommentsDisabledScope == SPCommentsDisabledScope.None && this.CommentsOnSitePagesDisabled)
				{
					spcommentsDisabledScope = SPCommentsDisabledScope.Web;
				}
				return spcommentsDisabledScope;
			}
		}

		// Token: 0x17004A7D RID: 19069
		// (get) Token: 0x0600F1F4 RID: 61940 RVA: 0x005E924F File Offset: 0x005E744F
		public bool PortalMember
		{
			get
			{
				this.InitWeb();
				return this.m_bPortalMember;
			}
		}

		// Token: 0x17004A7E RID: 19070
		// (get) Token: 0x0600F1F5 RID: 61941 RVA: 0x005E9260 File Offset: 0x005E7460
		[Obsolete("External Security Provider is obsolete.")]
		public bool HasExternalSecurityProvider
		{
			get
			{
				if (this.m_tHasExternalSecurityProvider == TriState.NA)
				{
					bool flag;
					this.Request.GetExternalSecurityProviderConfiguration(this.Url, out flag, out this.m_strExternalSecurityProviderSetting);
					this.m_tHasExternalSecurityProvider = (flag ? TriState.True : TriState.False);
				}
				return this.m_tHasExternalSecurityProvider == TriState.True;
			}
		}

		// Token: 0x17004A7F RID: 19071
		// (get) Token: 0x0600F1F6 RID: 61942 RVA: 0x005E92A5 File Offset: 0x005E74A5
		[Obsolete("External Security Provider is obsolete.")]
		public string ExternalSecurityProviderSetting
		{
			get
			{
				if (this.HasExternalSecurityProvider)
				{
					return this.m_strExternalSecurityProviderSetting;
				}
				return null;
			}
		}

		// Token: 0x0600F1F7 RID: 61943 RVA: 0x005E92B7 File Offset: 0x005E74B7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[Obsolete("External Security Provider is obsolete.")]
		public void RemoveExternalSecurityProvider()
		{
			if (this.HasExternalSecurityProvider)
			{
				this.m_tHasExternalSecurityProvider = TriState.False;
				this.m_strExternalSecurityProviderSetting = null;
				this.Request.RemoveExternalSecurityProvider(this.Url);
				this.m_webVersion += 1U;
			}
		}

		// Token: 0x17004A80 RID: 19072
		// (get) Token: 0x0600F1F8 RID: 61944 RVA: 0x005E92EE File Offset: 0x005E74EE
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint Language
		{
			get
			{
				if (this.m_nLanguage == 0U)
				{
					this.InitWebPublic();
				}
				return this.m_nLanguage;
			}
		}

		// Token: 0x17004A81 RID: 19073
		// (get) Token: 0x0600F1F9 RID: 61945 RVA: 0x005E9304 File Offset: 0x005E7504
		public CultureInfo UICulture
		{
			get
			{
				return this.LanguageCulture;
			}
		}

		// Token: 0x17004A82 RID: 19074
		// (get) Token: 0x0600F1FA RID: 61946 RVA: 0x005E930C File Offset: 0x005E750C
		internal CultureInfo LanguageCulture
		{
			get
			{
				if (this.m_LanguageCulture == null)
				{
					int language = (int)this.Language;
					try
					{
						this.m_LanguageCulture = new CultureInfo(language, false);
					}
					catch (Exception)
					{
					}
				}
				return this.m_LanguageCulture;
			}
		}

		// Token: 0x0600F1FB RID: 61947 RVA: 0x005E9350 File Offset: 0x005E7550
		private void InitLocaleAndLanguageCulture()
		{
			if (!this.m_bInited)
			{
				if (!this.m_bPublicPropertiesInited)
				{
					return;
				}
			}
			try
			{
				if (this.m_LanguageCulture == null)
				{
					this.m_LanguageCulture = new CultureInfo((int)this.m_nLanguage, false);
				}
				if (this.m_Locale == null)
				{
					this.m_Locale = new CultureInfo(this.m_lcid, false);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x17004A83 RID: 19075
		// (get) Token: 0x0600F1FC RID: 61948 RVA: 0x005E93B8 File Offset: 0x005E75B8
		[ClientCallable]
		public string WebTemplate
		{
			get
			{
				if (this.m_strWebTemplate != null)
				{
					return this.m_strWebTemplate;
				}
				this.InitWeb();
				this.m_strWebTemplate = this.Request.WebTemplateName(this.Url);
				return this.m_strWebTemplate;
			}
		}

		// Token: 0x17004A84 RID: 19076
		// (get) Token: 0x0600F1FD RID: 61949 RVA: 0x005E93EC File Offset: 0x005E75EC
		public int WebTemplateId
		{
			get
			{
				if (this.m_nWebTemplateId != -1)
				{
					return this.m_nWebTemplateId;
				}
				this.InitWeb();
				return this.m_nWebTemplateId;
			}
		}

		// Token: 0x17004A85 RID: 19077
		// (get) Token: 0x0600F1FE RID: 61950 RVA: 0x005E940A File Offset: 0x005E760A
		[ClientCallable]
		public short Configuration
		{
			get
			{
				if (this.m_nProvisionConfig != null)
				{
					return this.m_nProvisionConfig.Value;
				}
				this.InitWeb();
				return this.m_nProvisionConfig.Value;
			}
		}

		// Token: 0x17004A86 RID: 19078
		// (get) Token: 0x0600F1FF RID: 61951 RVA: 0x005E9438 File Offset: 0x005E7638
		internal string WebTemplateConfiguration
		{
			get
			{
				return this.WebTemplate + "#" + this.Configuration.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17004A87 RID: 19079
		// (get) Token: 0x0600F200 RID: 61952 RVA: 0x005E9468 File Offset: 0x005E7668
		public bool UserIsSiteAdmin
		{
			get
			{
				this.InitWeb();
				return this.m_UserIsSiteAdmin;
			}
		}

		// Token: 0x17004A88 RID: 19080
		// (get) Token: 0x0600F201 RID: 61953 RVA: 0x005E9476 File Offset: 0x005E7676
		internal bool UserIsSiteAuditor
		{
			get
			{
				this.InitWeb();
				return this.m_UserIsSiteAdmin || this.m_UserIsSiteAuditor;
			}
		}

		// Token: 0x17004A89 RID: 19081
		// (get) Token: 0x0600F202 RID: 61954 RVA: 0x005E948E File Offset: 0x005E768E
		public bool UserIsWebAdmin
		{
			get
			{
				if (this.m_tUserIsWebAdmin != TriState.NA)
				{
					return this.m_tUserIsWebAdmin == TriState.True;
				}
				this.InitWeb();
				this.m_tUserIsWebAdmin = (this.DoesUserHavePermissions(SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.AddAndCustomizePages | SPBasePermissions.ManageSubwebs | SPBasePermissions.ManagePermissions | SPBasePermissions.BrowseDirectories | SPBasePermissions.ManageWeb) ? TriState.True : TriState.False);
				return this.m_tUserIsWebAdmin == TriState.True;
			}
		}

		// Token: 0x0600F203 RID: 61955 RVA: 0x005E94CA File Offset: 0x005E76CA
		internal void SetWebLocaleId(int lcid)
		{
			if (lcid != this.m_lcid)
			{
				this.m_Locale = null;
			}
			this.m_lcid = lcid;
			this.m_bIsDirty = true;
		}

		// Token: 0x17004A8A RID: 19082
		// (get) Token: 0x0600F204 RID: 61956 RVA: 0x005E94EC File Offset: 0x005E76EC
		// (set) Token: 0x0600F205 RID: 61957 RVA: 0x005E953C File Offset: 0x005E773C
		public CultureInfo Locale
		{
			get
			{
				if (this.m_Locale == null)
				{
					this.InitWebPublic();
					try
					{
						this.m_Locale = new CultureInfo(this.m_lcid, false);
					}
					catch (Exception)
					{
						this.m_Locale = null;
					}
				}
				return this.m_Locale;
			}
			set
			{
				this.InitWeb();
				if (value != null)
				{
					this.m_Locale = value;
					if (this.RegionalSettings != null)
					{
						this.RegionalSettings.LocaleId = (uint)this.m_Locale.LCID;
					}
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x17004A8B RID: 19083
		// (get) Token: 0x0600F206 RID: 61958 RVA: 0x005E9573 File Offset: 0x005E7773
		// (set) Token: 0x0600F207 RID: 61959 RVA: 0x005E9581 File Offset: 0x005E7781
		public int CurrencyLocaleID
		{
			get
			{
				this.InitRareProps();
				return this.m_CurrencyLocaleID;
			}
			set
			{
				this.InitRareProps();
				this.m_CurrencyLocaleID = value;
			}
		}

		// Token: 0x17004A8C RID: 19084
		// (get) Token: 0x0600F208 RID: 61960 RVA: 0x005E9590 File Offset: 0x005E7790
		// (set) Token: 0x0600F209 RID: 61961 RVA: 0x005E95D4 File Offset: 0x005E77D4
		public bool Provisioned
		{
			get
			{
				bool flag;
				try
				{
					if (this.m_lFlags == -1)
					{
						this.InitWeb();
					}
					flag = (this.m_lFlags & 256) == 0;
				}
				catch (DirectoryNotFoundException)
				{
					flag = false;
				}
				return flag;
			}
			internal set
			{
				this.InitWeb();
				if (!value)
				{
					this.m_lFlags |= 256;
				}
				else
				{
					this.m_lFlags &= -257;
				}
				this.m_lDontIgnoreFlagsMask |= 256;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x0600F20A RID: 61962 RVA: 0x005E962C File Offset: 0x005E782C
		private string GetLocaleInfoForWeb(ushort LCType)
		{
			if (this.m_LocaleInfoObj == null)
			{
				this.m_LocaleInfoObj = SPRegionalSettings.GetLocaleInfo(this);
			}
			int length = this.m_LocaleInfoObj.GetLength(1);
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				if ((ushort)this.m_LocaleInfoObj[0, i] == LCType)
				{
					num = i;
					break;
				}
			}
			return (string)this.m_LocaleInfoObj[1, num];
		}

		// Token: 0x17004A8D RID: 19085
		// (get) Token: 0x0600F20B RID: 61963 RVA: 0x005E9693 File Offset: 0x005E7893
		// (set) Token: 0x0600F20C RID: 61964 RVA: 0x005E96A1 File Offset: 0x005E78A1
		[ClientCallableProperty(SetProperty = false)]
		public SPRegionalSettings RegionalSettings
		{
			get
			{
				this.InitWeb();
				return this.m_spRegionalSettings;
			}
			set
			{
				this.m_spRegionalSettings = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A8E RID: 19086
		// (get) Token: 0x0600F20D RID: 61965 RVA: 0x005E96B1 File Offset: 0x005E78B1
		internal SPRegionalSettings InternalRegionalSettingsAccess
		{
			get
			{
				return this.m_spRegionalSettings;
			}
		}

		// Token: 0x0600F20E RID: 61966 RVA: 0x005E96BC File Offset: 0x005E78BC
		[ClientCallableMethod(Name = "GetRegionalDateTimeSchema", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal string DateTimeSchema()
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			SPRegionalSettings regionalSettings = this.RegionalSettings;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			SPFieldDateTime.PopulateSchema(regionalSettings, dictionary);
			return javaScriptSerializer.Serialize(dictionary);
		}

		// Token: 0x0600F20F RID: 61967 RVA: 0x005E96EC File Offset: 0x005E78EC
		[ClientCallableMethod(Name = "ParseDateTime", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal string ParseDateTime(string value, int displayFormat, int calendarType)
		{
			if (value == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("value");
			}
			if (!Enum.IsDefined(typeof(SPCalendarType), calendarType))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("calendarType");
			}
			if (!Enum.IsDefined(typeof(SPDateTimeFieldFormatType), displayFormat))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("displayFormat");
			}
			DateOptions dateOptions = this.RegionalSettings.DateOptions;
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			DateTime dateTime = SPFieldDateTime.ParseDateTimeValue(this, value, dateOptions, (SPDateTimeFieldFormatType)displayFormat, (SPCalendarType)calendarType, false, false);
			string text = dateOptions.ShortDatePattern;
			if (displayFormat == 1)
			{
				if (this.RegionalSettings.Time24)
				{
					text = text + " " + dateOptions.TimePattern24Hour;
				}
				else
				{
					text = text + " " + dateOptions.TimePattern12Hour;
				}
			}
			return javaScriptSerializer.Serialize(dateTime.ToString(text));
		}

		// Token: 0x17004A8F RID: 19087
		// (get) Token: 0x0600F210 RID: 61968 RVA: 0x005E97B6 File Offset: 0x005E79B6
		internal short MeetingCount
		{
			get
			{
				if (this.m_nMeetingCount != -2)
				{
					return this.m_nMeetingCount;
				}
				this.InitWeb();
				return this.m_nMeetingCount;
			}
		}

		// Token: 0x17004A90 RID: 19088
		// (get) Token: 0x0600F211 RID: 61969 RVA: 0x005E97D5 File Offset: 0x005E79D5
		internal SPMeeting MeetingInformation
		{
			get
			{
				if (this.m_MeetingInformation == null)
				{
					this.m_MeetingInformation = new SPMeeting(this);
				}
				return this.m_MeetingInformation;
			}
		}

		// Token: 0x17004A91 RID: 19089
		// (get) Token: 0x0600F212 RID: 61970 RVA: 0x005E97F1 File Offset: 0x005E79F1
		// (set) Token: 0x0600F213 RID: 61971 RVA: 0x005E97FE File Offset: 0x005E79FE
		public bool AllowUnsafeUpdates
		{
			get
			{
				return this.Request.GetIgnoreCanary();
			}
			set
			{
				this.SetAllowUnsafeUpdates(value);
			}
		}

		// Token: 0x17004A92 RID: 19090
		// (get) Token: 0x0600F214 RID: 61972 RVA: 0x005E9807 File Offset: 0x005E7A07
		// (set) Token: 0x0600F215 RID: 61973 RVA: 0x005E980F File Offset: 0x005E7A0F
		internal bool IgnoreCheckOutLock
		{
			get
			{
				return this.m_bIgnoreLock;
			}
			set
			{
				this.SetIgnoreCheckOutLock(value);
			}
		}

		// Token: 0x17004A93 RID: 19091
		// (get) Token: 0x0600F216 RID: 61974 RVA: 0x005E9818 File Offset: 0x005E7A18
		[ClientCallable]
		public SPNavigation Navigation
		{
			get
			{
				if (this.m_Navigation == null)
				{
					this.InitWeb();
					this.m_Navigation = new SPNavigation(this);
				}
				return this.m_Navigation;
			}
		}

		// Token: 0x17004A94 RID: 19092
		// (get) Token: 0x0600F217 RID: 61975 RVA: 0x005E983A File Offset: 0x005E7A3A
		internal SPCachedNavigation CachedNavigation
		{
			get
			{
				if (this.m_CachedNavigation == null)
				{
					this.m_CachedNavigation = new SPCachedNavigation(this);
				}
				return this.m_CachedNavigation;
			}
		}

		// Token: 0x17004A95 RID: 19093
		// (get) Token: 0x0600F218 RID: 61976 RVA: 0x005E9856 File Offset: 0x005E7A56
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAudit Audit
		{
			get
			{
				if (this.m_Audit == null)
				{
					this.m_Audit = new SPAudit(this, this.ServerRelativeUrl, SPAuditItemType.Web, this);
				}
				return this.m_Audit;
			}
		}

		// Token: 0x17004A96 RID: 19094
		// (get) Token: 0x0600F219 RID: 61977 RVA: 0x005E987A File Offset: 0x005E7A7A
		internal SPSiteSubscriptionCache SiteSubscriptionSettingsCache
		{
			get
			{
				if (this.m_SubscriptionCache == null)
				{
					this.InitWebPublic();
				}
				return this.m_SubscriptionCache;
			}
		}

		// Token: 0x17004A97 RID: 19095
		// (get) Token: 0x0600F21A RID: 61978 RVA: 0x005E9890 File Offset: 0x005E7A90
		// (set) Token: 0x0600F21B RID: 61979 RVA: 0x005E98B4 File Offset: 0x005E7AB4
		internal bool NeedToRunFirstBrowseUpgradeActions
		{
			get
			{
				if (this.m_lFlags == -1)
				{
					this.InitWeb();
				}
				return (this.m_lFlags & 262144) == 262144;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags |= 262144;
				}
				else
				{
					this.m_lFlags &= -262145;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004A98 RID: 19096
		// (get) Token: 0x0600F21C RID: 61980 RVA: 0x005E98EC File Offset: 0x005E7AEC
		public virtual Dictionary<string, object> ClientFormWebData
		{
			get
			{
				if (this.m_webData == null)
				{
					this.m_webData = new Dictionary<string, object>();
					this.m_webData["WebUrl"] = this.ServerRelativeUrl;
					this.m_webData["EffectivePresenceEnabled"] = this.EffectivePresenceEnabled;
					this.m_webData["AllowScriptableWebParts"] = this.AllowContributorsToEditScriptableParts;
					this.m_webData["PermissionCustomizePages"] = this.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
					this.m_webData["LCID"] = Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture);
					this.m_webData["CurrentUserId"] = ((this.CurrentUser != null) ? this.CurrentUser.ID : (-1));
				}
				return this.m_webData;
			}
		}

		// Token: 0x0600F21D RID: 61981 RVA: 0x005E99D9 File Offset: 0x005E7BD9
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SetAllowUnsafeUpdates(bool allowUnsafeUpdates)
		{
			this.Request.SetIgnoreCanary(allowUnsafeUpdates);
		}

		// Token: 0x0600F21E RID: 61982 RVA: 0x005E99E7 File Offset: 0x005E7BE7
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SetIgnoreCheckOutLock(bool bIgnoreCheckoutLock)
		{
			this.Request.SetIgnoreCheckoutLock(bIgnoreCheckoutLock);
			this.m_bIgnoreLock = bIgnoreCheckoutLock;
		}

		// Token: 0x0600F21F RID: 61983 RVA: 0x005E99FC File Offset: 0x005E7BFC
		private string ValidateAndCanonicalizeCssFileName(string cssFile)
		{
			if (string.IsNullOrEmpty(cssFile))
			{
				throw new SPException(SPResource.GetString("InvalidCssReference", new object[0]));
			}
			string text = cssFile.ToLower(CultureInfo.InvariantCulture);
			int num = text.IndexOf(".css");
			if (num < 0)
			{
				throw new SPException(SPResource.GetString("InvalidCssReference", new object[0]));
			}
			return cssFile.Substring(0, num);
		}

		// Token: 0x0600F220 RID: 61984 RVA: 0x005E9A64 File Offset: 0x005E7C64
		internal bool CustomizedCss(string cssFile)
		{
			this.InitWebPublic();
			if (this.m_strCustomizedCssFileList != null)
			{
				string text = this.ValidateAndCanonicalizeCssFileName(cssFile);
				string text2 = ";#";
				text2 += text;
				text2 += ";#";
				return this.m_strCustomizedCssFileList.IndexOf(text2) >= 0;
			}
			return false;
		}

		// Token: 0x0600F221 RID: 61985 RVA: 0x005E9AB5 File Offset: 0x005E7CB5
		public void CustomizeCss(string cssFile)
		{
			this.AddCustomizedCssFileToList(cssFile, true);
		}

		// Token: 0x0600F222 RID: 61986 RVA: 0x005E9AC0 File Offset: 0x005E7CC0
		internal void AddCustomizedCssFileToList(string cssFile, bool unghostCssFile)
		{
			this.InitWeb();
			if (this.m_bMUIEnabled)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1719039544U, ULSCat.msoulscat_WSS_General, "CustomCssIncompatibleWithMUI", new object[0]);
			}
			string text = this.ValidateAndCanonicalizeCssFileName(cssFile);
			bool flag = this.CustomizedCss(cssFile);
			if (unghostCssFile)
			{
				this.Request.CustomizeCssFile(this.Url, cssFile);
			}
			SQM.DpIncrementOne(SQMDP.DATAID_CSSCUSTOMIZED);
			if (!flag)
			{
				string text2 = this.m_strCustomizedCssFileList;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = ";#";
				}
				text2 += text;
				text2 += ";#";
				this.m_strCustomizedCssFileList = text2;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x0600F223 RID: 61987 RVA: 0x005E9B60 File Offset: 0x005E7D60
		public void RevertCss(string cssFile)
		{
			this.InitWeb();
			if (string.IsNullOrEmpty(this.m_strCustomizedCssFileList))
			{
				return;
			}
			string text = this.ValidateAndCanonicalizeCssFileName(cssFile);
			string text2 = ";#";
			text2 += text;
			string text3 = this.m_strCustomizedCssFileList.Replace(text2, "");
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text3, ";#"))
			{
				text3 = null;
			}
			this.m_strCustomizedCssFileList = text3;
			this.m_bIsDirty = true;
			SQM.DpIncrementOne(SQMDP.DATAID_CSSREVERTED);
		}

		// Token: 0x0600F224 RID: 61988 RVA: 0x005E9BD0 File Offset: 0x005E7DD0
		public bool ValidateFormDigest()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return true;
			}
			if (HttpContext.Current.Items["FormDigestValidated"] != null)
			{
				return true;
			}
			if (this.Request.ValidateFormDigest(this.Url, null))
			{
				httpContext.Items["FormDigestValidated"] = true;
				return true;
			}
			return false;
		}

		// Token: 0x0600F225 RID: 61989 RVA: 0x005E9C30 File Offset: 0x005E7E30
		internal void SetSomeProperties(string strParentServerRelativeUrl, string strName, string strServiceRelUrl, Guid guidWebId, uint nLanguage, string strTitle, string strDescription, string strCreated, string strLastModified, string strLastUserModified, TriState tUserIsWebAdmin, int nWebTemplate, string strWebTemplateName, short nProvisionConfig, short nMeetingCount, Guid guidParentWebId, int nUIVersion, int nFlags, string strMasterUrl, string strCustomMasterUrl, Guid? appInstanceId)
		{
			if (strParentServerRelativeUrl == "/")
			{
				this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe("/" + strServiceRelUrl, false);
			}
			else if (strServiceRelUrl.Length == 0)
			{
				this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(strParentServerRelativeUrl, false);
			}
			else
			{
				this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrlUnsafe(strParentServerRelativeUrl + "/" + strServiceRelUrl, false);
			}
			this.m_strName = strName;
			this.m_guidId = guidWebId;
			this.m_guidParentWebId = guidParentWebId;
			this.m_nLanguage = nLanguage;
			this.m_strTitle = strTitle;
			this.m_strDescription = strDescription;
			if (strCreated != null && strLastModified != null)
			{
				this.m_TimeCreated = DateTime.SpecifyKind(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromSqlString(strCreated), DateTimeKind.Utc);
				this.m_TimeLastModified = DateTime.SpecifyKind(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromSqlString(strLastModified), DateTimeKind.Utc);
				if (strLastUserModified != null)
				{
					this.m_TimeLastUserModified = DateTime.SpecifyKind(Microsoft.SharePoint.Utilities.SPUtility.CreateDateTimeFromSqlString(strLastUserModified), DateTimeKind.Utc);
				}
				else
				{
					this.m_TimeLastUserModified = this.m_TimeLastModified;
				}
				this.m_bExtendedProperties = true;
			}
			this.m_tUserIsWebAdmin = tUserIsWebAdmin;
			this.m_nWebTemplateId = nWebTemplate;
			this.m_strWebTemplate = strWebTemplateName;
			this.m_nProvisionConfig = new short?(nProvisionConfig);
			this.m_nMeetingCount = nMeetingCount;
			this.m_uiVersion = nUIVersion;
			this.m_lFlags = nFlags;
			this.m_masterPath = SPResourcePath.FromDecodedUrl(strMasterUrl);
			this.m_customMasterPath = SPResourcePath.FromDecodedUrl(strCustomMasterUrl);
			this.m_appInstanceId = appInstanceId;
			this.m_bIsDirty = true;
		}

		// Token: 0x0600F226 RID: 61990 RVA: 0x005E9D84 File Offset: 0x005E7F84
		private void FetchExtendedProperties()
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.GetWebExtendedProperties, this))
			{
				SqlSession sqlSession = this.Site.ContentDatabase.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWebExtendedMetaData(new Guid?(this.Site.ID), new Guid?(this.ID)))
				{
					SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection);
					if (sqlDataReader.Read())
					{
						this.m_TimeCreated = (DateTime)sqlDataReader[0];
						this.m_TimeCreated = DateTime.SpecifyKind(this.m_TimeCreated, DateTimeKind.Utc);
						if (!sqlDataReader.IsDBNull(1))
						{
							this.m_TimeLastModified = (DateTime)sqlDataReader[1];
						}
						else
						{
							this.m_TimeLastModified = this.m_TimeCreated;
						}
						if (sqlDataReader.FieldCount > 2 && !sqlDataReader.IsDBNull(2))
						{
							this.m_TimeLastUserModified = (DateTime)sqlDataReader[2];
						}
						else
						{
							this.m_TimeLastUserModified = this.m_TimeLastModified;
						}
						this.m_TimeLastModified = DateTime.SpecifyKind(this.m_TimeLastModified, DateTimeKind.Utc);
						this.m_TimeLastUserModified = DateTime.SpecifyKind(this.m_TimeLastUserModified, DateTimeKind.Utc);
						this.m_bExtendedProperties = true;
					}
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x0600F227 RID: 61991 RVA: 0x005E9EE4 File Offset: 0x005E80E4
		internal void SetMondoProcHint(int hint)
		{
			this.Request.SetMondoProcHint(hint);
		}

		// Token: 0x0600F228 RID: 61992 RVA: 0x005E9EF2 File Offset: 0x005E80F2
		internal void SetRequestLCID(uint lcid)
		{
			this.Request.SetRequestLCID(lcid);
		}

		// Token: 0x17004A99 RID: 19097
		// (get) Token: 0x0600F229 RID: 61993 RVA: 0x005E9F00 File Offset: 0x005E8100
		internal SPRbsCollectionId RbsCollectionId
		{
			get
			{
				return new SPRbsCollectionId(this.Request.GetRbsCollectionId(this.Url));
			}
		}

		// Token: 0x0600F22A RID: 61994 RVA: 0x005E9F18 File Offset: 0x005E8118
		private void InitWeb()
		{
			if (!this.m_bInited)
			{
				uint num = 0U;
				ulong num2 = 0UL;
				ushort num3 = 0;
				bool flag = false;
				short num4 = 0;
				short num5 = 0;
				short num6 = 0;
				uint num7 = 0U;
				short num8 = 0;
				bool flag2 = false;
				short num9 = 0;
				uint num10 = 0U;
				short num11 = 0;
				short num12 = 0;
				short num13 = 0;
				object obj = null;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				bool flag3 = false;
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				DateTime maxValue = DateTime.MaxValue;
				DateTime minValue = DateTime.MinValue;
				Guid empty3 = Guid.Empty;
				long num18 = -1L;
				long num19 = -1L;
				long num20 = -1L;
				ulong num21 = 0UL;
				int num22 = -1;
				int num23 = -1;
				long num24 = -1L;
				StorePath storePath = default(StorePath);
				storePath.strPath = SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl);
				StorePath storePath2 = default(StorePath);
				storePath2.strPath = SPResourcePath.GetDecodedUrlOrDefault(this.m_welcomePagePath);
				StorePath storePath3 = default(StorePath);
				storePath3.strPath = SPResourcePath.ToDecodedUrl(this.m_themedCssFolderPath);
				StorePath storePath4 = default(StorePath);
				storePath4.strPath = SPResourcePath.ToDecodedUrl(this.m_masterPath);
				StorePath storePath5 = default(StorePath);
				storePath5.strPath = SPResourcePath.ToDecodedUrl(this.m_customMasterPath);
				int num25 = -1;
				string text = null;
				bool flag4 = false;
				string text2 = null;
				short num26;
				int num27;
				DateTime dateTime;
				DateTime dateTime2;
				int num28;
				int num29;
				ulong num30;
				uint num31;
				string text3;
				Guid guid;
				string text4;
				Guid guid2;
				Guid guid3;
				try
				{
					this.Request.OpenWeb(this.m_strDefaultUrl, SPResourcePath.ToStorePath(this.m_strDefaultPath), out storePath, out this.m_strTitle, out this.m_strDescription, out this.m_strTitleResourceId, out this.m_strDescriptionResourceId, out this.m_guidId, out this.m_TimeCreated, out this.m_strRequestAccessEmail, out this.m_webVersion, out this.m_guidScopeId, out this.m_AuthorID, out this.m_nLanguage, out num, out num3, out flag, out num6, out num7, out num4, out num5, out num8, out flag2, out num9, out num10, out num11, out num12, out num13, out this.m_nMeetingCount, out this.m_lFlags, out this.m_bPortalMember, out this.m_strPortalUrl, out this.m_strPortalName, out this.m_nWebTemplateId, out num26, out this.m_strTheme, out this.m_strThemeCSSUrl, out storePath3, out this.m_strAlternateCSSUrl, out this.m_strCustomizedCssFileList, out this.m_strCustomJSUrl, out this.m_strAlternateHeaderUrl, out storePath4, out storePath5, out this.m_strSiteLogoUrl, out this.m_strSiteLogoDescription, out obj, out this.m_UserIsSiteAuditor, out num2, out this.m_UserIsSiteAdmin, out this.m_HasUniquePerm, out this.m_guidUserInfoListId, out this.m_guidNavParentWebId, out num27, out dateTime, out dateTime2, out storePath2, out this.m_strWelcomePageParameters, out this.m_bOverwriteMUICultures, out this.m_bMUIEnabled, out this.m_strAlternateMUICultures, out num14, out num15, out num16, out num17, out this.m_uiVersion, out this.m_clientTag, out flag3, out empty, out maxValue, out empty2, out empty3, out this.m_remoteAppUrlString, out this.m_oauthAppId, out this.m_appDatabaseName, out this.m_appDatabaseServerReferenceId, out this.m_appDatabaseTargetApplicationId, out this.m_appDatabaseLastAccessedDate, out num28, out this.m_appWebDomainId, out num29, out minValue, out num30, out num18, out num19, out num20, out num31, out text3, out num21, out num22, out num23, out num24, out num25, out guid, out text4, out guid2, out this.m_designPackageId, out text, out this.m_lFlags2, out guid3, out flag4, out text2);
				}
				finally
				{
					this.m_strServerRelativeUrl = SPResourcePath.FromStorePath(storePath);
					this.m_welcomePagePath = SPResourcePath.FromStorePath(storePath2);
					this.m_themedCssFolderPath = SPResourcePath.FromStorePath(storePath3);
					this.m_masterPath = SPResourcePath.FromStorePath(storePath4);
					this.m_customMasterPath = SPResourcePath.FromStorePath(storePath5);
				}
				this.m_Site.VerifySiteSubscriptionId(guid2, false);
				this.m_appInstanceId = new Guid?(empty3);
				this.m_nProvisionConfig = new short?(num26);
				this.m_appDatabaseStorageState = (SPAppDatabaseStorageState)num28;
				this.InitCurrentUser(obj, this.m_UserIsSiteAuditor);
				if (this.m_Site.ServerRelativeUrl == storePath.strPath && this.m_Site.m_rootWeb == null)
				{
					this.m_Site.m_rootWeb = this;
				}
				this.m_Site.SetLastContentModifiedDate(dateTime);
				this.m_Site.SetLastSecurityModifiedDate(dateTime2);
				this.m_Site.InitSiteUpgradeProperties(num29, flag3, empty, maxValue, empty2, num14, num15, num16, num17, minValue);
				this.m_bPortalSettingsInited = true;
				this.m_Site.InitPortalServerSettings(this.m_strPortalUrl, this.m_strPortalName);
				this.m_lcid = (int)num;
				this.m_spRegionalSettings = new SPRegionalSettings(this, this.m_lcid, num3, flag, num4, num5, num6, num7, num8, flag2, num9, num10, num11, num12, num13, false);
				this.m_AnonymousMask = (SPBasePermissions)num2;
				this.m_bInited = true;
				this.m_closed = false;
				this.m_Site.Flags = (SPSite.BitField)num27;
				this.m_Site.Flags2 = (SPSite.SiteFlags2Field)num24;
				this.m_Site.SetQuota(num18, num20, num19, num21, num23);
				this.m_Site.InitGroupId(guid);
				this.m_Site.InitClassification(text4);
				this.m_Site.InitComplianceAttribute(text);
				this.m_Site.InitDepartmentId(guid3);
				this.m_Site.InitSharingProperties(text2);
				this.m_Site.IsSiteKeyEnabled = flag4;
				if (this.m_bSetThreadCultureAfterInit)
				{
					this.InitLocaleAndLanguageCulture();
					Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
				}
				SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(this.m_Site, this.Request, this.m_strDefaultUrl);
				this.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
				if (this.m_nWebTemplateId == -1)
				{
					ULS.SendTraceTag(5601094U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid WebTemplateId for {0} after initialization.", new object[] { this.m_strDefaultUrl });
				}
				bool flag5 = this.m_nWebTemplateId == 10043;
				this.m_SubscriptionCache = new SPSiteSubscriptionCache(this, num21, num22, flag5);
				this.m_SubscriptionCache.EnsureCache();
				this.ApplyRefreshActions(num23, num25);
				this.m_Site.CacheDenyMask((SPBasePermissions)num30, num31, text3, flag5);
			}
		}

		// Token: 0x17004A9A RID: 19098
		// (get) Token: 0x0600F22B RID: 61995 RVA: 0x005EA468 File Offset: 0x005E8668
		internal bool PublicPropertiesInited
		{
			get
			{
				return this.m_bInited || this.m_bPublicPropertiesInited;
			}
		}

		// Token: 0x17004A9B RID: 19099
		// (get) Token: 0x0600F22C RID: 61996 RVA: 0x005EA47A File Offset: 0x005E867A
		internal bool PropertiesInited
		{
			get
			{
				return this.m_bInited;
			}
		}

		// Token: 0x17004A9C RID: 19100
		// (get) Token: 0x0600F22D RID: 61997 RVA: 0x005EA482 File Offset: 0x005E8682
		internal bool MsFormsCanBeEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600F22E RID: 61998 RVA: 0x005EA488 File Offset: 0x005E8688
		private void InitWebPublic()
		{
			if (!this.m_bInited && !this.m_bPublicPropertiesInited)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				object obj = null;
				bool flag = false;
				Guid empty = Guid.Empty;
				Guid empty2 = Guid.Empty;
				DateTime maxValue = DateTime.MaxValue;
				DateTime minValue = DateTime.MinValue;
				Guid empty3 = Guid.Empty;
				long num5 = -1L;
				long num6 = -1L;
				long num7 = -1L;
				ulong num8 = 0UL;
				int num9 = -1;
				int num10 = -1;
				long num11 = -1L;
				StorePath storePath = default(StorePath);
				storePath.strPath = SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl);
				StorePath storePath2 = default(StorePath);
				storePath2.strPath = SPResourcePath.ToDecodedUrl(this.m_themedCssFolderPath);
				StorePath storePath3 = default(StorePath);
				storePath3.strPath = SPResourcePath.ToDecodedUrl(this.m_masterPath);
				StorePath storePath4 = default(StorePath);
				storePath4.strPath = SPResourcePath.ToDecodedUrl(this.m_customMasterPath);
				int num12 = -1;
				string text = null;
				bool flag2 = false;
				string text2 = null;
				uint num13;
				int num14;
				int num15;
				int num16;
				DateTime dateTime;
				DateTime dateTime2;
				ulong num17;
				uint num18;
				string text3;
				Guid guid;
				string text4;
				Guid guid2;
				Guid guid3;
				try
				{
					using (ComponentTracer.Create(ComponentId.OpenWebInternal, "InitWebPublic", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spweb.cs", 9384))
					{
						this.Request.OpenWebInternal(this.m_strDefaultUrl, SPResourcePath.ToStorePath(this.m_strDefaultPath), out this.m_guidId, out this.m_TimeCreated, out this.m_strRequestAccessEmail, out this.m_webVersion, out storePath, out this.m_nLanguage, out num13, out this.m_strTheme, out this.m_strThemeCSSUrl, out storePath2, out this.m_strAlternateCSSUrl, out this.m_strCustomizedCssFileList, out this.m_strCustomJSUrl, out this.m_strAlternateHeaderUrl, out storePath3, out storePath4, out this.m_strSiteLogoUrl, out this.m_strSiteLogoDescription, out obj, out this.m_UserIsSiteAuditor, out num14, out this.m_bOverwriteMUICultures, out this.m_bMUIEnabled, out this.m_strAlternateMUICultures, out num, out num2, out num3, out num4, out this.m_uiVersion, out this.m_clientTag, out flag, out empty, out maxValue, out empty2, out empty3, out this.m_remoteAppUrlString, out this.m_oauthAppId, out this.m_appDatabaseName, out this.m_appDatabaseServerReferenceId, out this.m_appDatabaseTargetApplicationId, out this.m_appDatabaseLastAccessedDate, out num15, out this.m_appWebDomainId, out num16, out minValue, out dateTime, out dateTime2, out num17, out num5, out num6, out num7, out num18, out text3, out num8, out num9, out this.m_nWebTemplateId, out num10, out num11, out num12, out guid, out text4, out guid2, out this.m_designPackageId, out text, out guid3, out flag2, out text2);
					}
				}
				finally
				{
					this.m_strServerRelativeUrl = SPResourcePath.FromStorePath(storePath);
					this.m_themedCssFolderPath = SPResourcePath.FromStorePath(storePath2);
					this.m_masterPath = SPResourcePath.FromStorePath(storePath3);
					this.m_customMasterPath = SPResourcePath.FromStorePath(storePath4);
				}
				this.m_Site.VerifySiteSubscriptionId(guid2, false);
				this.m_appInstanceId = new Guid?(empty3);
				this.m_appDatabaseStorageState = (SPAppDatabaseStorageState)num15;
				this.InitCurrentUser(obj, this.m_UserIsSiteAuditor);
				if (this.m_Site.ServerRelativeUrl == storePath.strPath && this.m_Site.m_rootWeb == null)
				{
					this.m_Site.m_rootWeb = this;
				}
				this.m_Site.SetLastContentModifiedDate(dateTime);
				this.m_Site.SetLastSecurityModifiedDate(dateTime2);
				this.m_Site.InitSiteUpgradeProperties(num16, flag, empty, maxValue, empty2, num, num2, num3, num4, minValue);
				this.m_Site.Flags = (SPSite.BitField)num14;
				this.m_Site.Flags2 = (SPSite.SiteFlags2Field)num11;
				this.m_Site.SetQuota(num5, num7, num6, num8, num10);
				this.m_Site.InitGroupId(guid);
				this.m_Site.InitClassification(text4);
				this.m_Site.InitComplianceAttribute(text);
				this.m_Site.InitDepartmentId(guid3);
				this.m_Site.InitSharingProperties(text2);
				this.m_Site.IsSiteKeyEnabled = flag2;
				this.m_lcid = (int)num13;
				this.m_bPublicPropertiesInited = true;
				this.m_closed = false;
				if (this.m_bSetThreadCultureAfterInit)
				{
					this.InitLocaleAndLanguageCulture();
					Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
				}
				SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(this.m_Site, this.Request, this.m_strDefaultUrl);
				this.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
				if (this.m_nWebTemplateId == -1)
				{
					ULS.SendTraceTag(5601095U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Invalid WebTemplateId for {0} after initialization.", new object[] { this.m_strDefaultUrl });
				}
				bool flag3 = this.m_nWebTemplateId == 10043;
				this.m_SubscriptionCache = new SPSiteSubscriptionCache(this, num8, num9, flag3);
				this.m_SubscriptionCache.EnsureCache();
				this.ApplyRefreshActions(num10, num12);
				this.m_Site.CacheDenyMask((SPBasePermissions)num17, num18, text3, flag3);
			}
			this.m_bPublicPropertiesInited = true;
		}

		// Token: 0x0600F22F RID: 61999 RVA: 0x005EA8F4 File Offset: 0x005E8AF4
		internal void SetThreadCultureAfterInit()
		{
			this.m_bSetThreadCultureAfterInit = true;
			if (this.m_bInited || this.m_bPublicPropertiesInited)
			{
				this.InitLocaleAndLanguageCulture();
				Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
			}
		}

		// Token: 0x0600F230 RID: 62000 RVA: 0x005EA91C File Offset: 0x005E8B1C
		private void InitCurrentUser(object user, bool isSiteAuditor)
		{
			if (this.m_CurrentUser == null && user != null)
			{
				object[,] array = (object[,])user;
				this.m_CurrentUser = new SPUser(this, this, null, array, 0U, 0, string.Empty, null, SPUserCollectionType.UCT_SiteUsers, SPUserCollectionFlags.UCF_Nil, isSiteAuditor);
				this.Site.UpdateTokenForSystemAccount(this.m_CurrentUser);
			}
		}

		// Token: 0x0600F231 RID: 62001 RVA: 0x005EA966 File Offset: 0x005E8B66
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Title;
		}

		// Token: 0x0600F232 RID: 62002 RVA: 0x005EA970 File Offset: 0x005E8B70
		internal string UpgradeString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} Url={1}", new object[]
			{
				base.GetType().Name,
				this.Url
			});
		}

		// Token: 0x0600F233 RID: 62003 RVA: 0x005EA9AC File Offset: 0x005E8BAC
		public void ApplyWebTemplate(SPWebTemplate webTemplate)
		{
			ICollection<SPFeatureDependencyError> collection;
			this.ApplyWebTemplate(webTemplate, null, SPFeatureDependencyErrorBehavior.ThrowOnFirstError, out collection);
		}

		// Token: 0x0600F234 RID: 62004 RVA: 0x005EA9C4 File Offset: 0x005E8BC4
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		internal void ApplyWebTemplate(SPWebTemplate webTemplate, Page page, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
		{
			if (webTemplate == null)
			{
				throw new ArgumentNullException("webTemplate");
			}
			if (webTemplate.CompatibilityLevel != this.Site.CompatibilityLevel)
			{
				ULS.SendTraceTag(2446336U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UI incompatibility! Template('{0}').CompatibilityLevel='{1}', Web('{2}').Site.CompatibilityLevel='{3}'", new object[]
				{
					webTemplate.Name,
					webTemplate.CompatibilityLevel,
					this.Url,
					this.Site.CompatibilityLevel
				});
				string userFriendlyProductVersion = Microsoft.SharePoint.Utilities.SPUtility.GetUserFriendlyProductVersion(webTemplate.CompatibilityLevel);
				string userFriendlyProductVersion2 = Microsoft.SharePoint.Utilities.SPUtility.GetUserFriendlyProductVersion(this.Site.CompatibilityLevel);
				string @string = SPResource.GetString("WebTemplate_IncompatibleUI", new object[] { userFriendlyProductVersion, userFriendlyProductVersion2 });
				throw new SPException(@string);
			}
			SPFeatureWebTemplate spfeatureWebTemplate = webTemplate as SPFeatureWebTemplate;
			bool flag = spfeatureWebTemplate != null && spfeatureWebTemplate.IsGeneratedBySaveAsTemplate;
			string text;
			if (spfeatureWebTemplate == null)
			{
				text = webTemplate.Name;
			}
			else
			{
				text = spfeatureWebTemplate.WebTemplateName;
			}
			ULS.SendTraceTag(943025463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Actual web template to apply to Url '{0}' is '{1}'", new object[] { this.Url, text });
			if (this.IsMultilingual)
			{
				SPWebTemplate spwebTemplate;
				if (spfeatureWebTemplate == null)
				{
					spwebTemplate = webTemplate;
				}
				else
				{
					spwebTemplate = this.Site.GetWebTemplates(this.Language)[text];
				}
				if (!spwebTemplate.SupportsMultilingualUI)
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(1714893163U, ULSCat.msoulscat_WSS_General, "TemplateDoesNotSupportMUI", new object[0]);
				}
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				this.ProvisionWebTemplate(webTemplate, text, spfeatureWebTemplate, page, featureDependencyErrorBehavior, out featureDependencyErrors);
				this.m_Lists = null;
				this.SyncNewLists(flag);
				SPList sitePagesLibrary = this.SitePagesLibrary;
				bool flag2 = sitePagesLibrary != null && 0 == sitePagesLibrary.ItemCount;
				if (this.Features.Count == 0)
				{
					this.ClearFeatures();
				}
				Guid guid = new Guid("15A572C6-E545-4D32-897A-BAB6F5846E18");
				bool flag3 = this.Features[guid] != null && Microsoft.SharePoint.Utilities.SPUtility.ShouldUpdateHomePageWithSiteFeed(this);
				if (spfeatureWebTemplate == null && !webTemplate.IsCustomTemplate)
				{
					if (flag3)
					{
						SPFile file = this.GetFile(SPResourcePath.FromDecodedUrl("newsfeed.aspx"));
						if (file != null && file.Exists)
						{
							file.Delete();
						}
						this.Features.Add(guid, true);
					}
					else if (sitePagesLibrary != null && this.Features[new Guid("00BFEA71-D8FE-4FEC-8DAD-01C19A6E4053")] != null)
					{
						string localizedString = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;", "core", this.Language);
						string text2 = string.Concat(new object[]
						{
							sitePagesLibrary.RootFolder.ServerRelativeUrl,
							'/',
							localizedString,
							".aspx"
						});
						SPFile file2 = this.GetFile(SPResourcePath.FromDecodedUrl(text2));
						if (file2.Exists)
						{
							Microsoft.SharePoint.Utilities.SPUtility.ProvisionWikiPageHomePage(file2);
						}
					}
				}
				if (flag2)
				{
					Microsoft.SharePoint.Utilities.SPUtility.AddDefaultWikiContent(sitePagesLibrary);
				}
				this.m_strWebTemplate = text;
				if (this.IsRootWeb)
				{
					SPList splist = this.GetCatalog(SPListTemplateType.SolutionCatalog);
					if (splist != null)
					{
						splist.EventReceivers.Add(SPEventReceiverType.ItemDeleting, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
						splist.EventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
					}
					else
					{
						ULS.SendTraceTag(963012458U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "solution gallery does not exist in the root web");
					}
					splist = this.GetCatalog(SPListTemplateType.MasterPageCatalog);
					if (splist != null)
					{
						splist.NeedUpdateSiteClientTag = true;
						splist.Update();
					}
					else
					{
						ULS.SendTraceTag(919184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "master page gallery does not exist in the root web");
					}
				}
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up)
			{
				this.EnableAccessRequestsIfNeeded();
			}
		}

		// Token: 0x0600F235 RID: 62005 RVA: 0x005EADAC File Offset: 0x005E8FAC
		private void EnableAccessRequestsIfNeeded()
		{
			if (string.IsNullOrWhiteSpace(this.RequestAccessEmail) && this.HasUniqueRoleAssignments && this.WebTemplateId != 3 && this.WebTemplateId != 16 && this.WebTemplateId != 17 && this.WebTemplateId != 18 && this.Site.WebApplication.RequestAccessEnabled)
			{
				this.RequestAccessEmail = "someone@example.com";
			}
		}

		// Token: 0x0600F236 RID: 62006 RVA: 0x005EAE14 File Offset: 0x005E9014
		private void ProvisionWebTemplate(SPWebTemplate webTemplate, string webTemplateToUse, SPFeatureWebTemplate featureWebTemplate, Page page, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
		{
			featureDependencyErrors = null;
			if (!string.IsNullOrEmpty(webTemplate.ProvisionAssembly) && !string.IsNullOrEmpty(webTemplate.ProvisionClass))
			{
				using (new SPMonitoredScope("Applying Custom Web Template: " + webTemplateToUse, 30000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter(3)
				}))
				{
					this.EnsureLongOperation(page);
					this.DoProvisioningCallback(webTemplate.ProvisionAssembly, webTemplate.ProvisionClass, webTemplate.ProvisionData);
					return;
				}
			}
			using (new SPMonitoredScope("Applying Named Web Template: " + webTemplateToUse, 30000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter(3)
			}))
			{
				if (featureWebTemplate != null)
				{
					bool flag = false;
					bool flag2 = false;
					string text = this.LoadFeatureWebTemplateContent(featureWebTemplate, featureDependencyErrorBehavior, out featureDependencyErrors);
					if (featureDependencyErrorBehavior != SPFeatureDependencyErrorBehavior.CollectAllErrorsAndWarn || featureDependencyErrors == null)
					{
						this.EnsureLongOperation(page);
						SPWebTemplateElement featureWebTemplateElement = featureWebTemplate.FeatureWebTemplateElement;
						if (featureWebTemplateElement.ContainsDefaultLists != null)
						{
							flag = featureWebTemplateElement.ContainsDefaultLists.Value;
						}
						if (featureWebTemplateElement.Subweb != null)
						{
							flag2 = featureWebTemplateElement.Subweb.Value;
						}
						this.Request.ApplyWebTemplate(this.Url, text, flag2 ? 1 : 0, flag ? 1 : 0, (featureDependencyErrorBehavior == SPFeatureDependencyErrorBehavior.IgnoreAllErrors) ? 1 : 0, ref webTemplateToUse, out this.m_nWebTemplateId);
					}
				}
				else
				{
					this.EnsureLongOperation(page);
					this.Request.ApplyWebTemplate(this.Url, null, 0, 0, 0, ref webTemplateToUse, out this.m_nWebTemplateId);
				}
			}
		}

		// Token: 0x0600F237 RID: 62007 RVA: 0x005EAFD8 File Offset: 0x005E91D8
		private void EnsureLongOperation(Page page)
		{
			if (page != null && SPLongOperation.CurrentLongOperation == null)
			{
				SPLongOperation splongOperation = new SPLongOperation();
				splongOperation.Begin();
			}
		}

		// Token: 0x17004A9D RID: 19101
		// (get) Token: 0x0600F238 RID: 62008 RVA: 0x005EB000 File Offset: 0x005E9200
		[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
		internal SPList SitePagesLibrary
		{
			get
			{
				if (this.m_listWiki == null)
				{
					try
					{
						string text = this.ServerRelativeUrl;
						if (text == "/")
						{
							text = "/SitePages";
						}
						else
						{
							text += "/SitePages";
						}
						this.m_listWiki = this.GetList(text);
					}
					catch
					{
						this.m_listWiki = null;
					}
					if (this.m_listWiki != null && this.m_listWiki.BaseTemplate != SPListTemplateType.WebPageLibrary)
					{
						this.m_listWiki = null;
					}
				}
				return this.m_listWiki;
			}
		}

		// Token: 0x17004A9E RID: 19102
		// (get) Token: 0x0600F239 RID: 62009 RVA: 0x005EB08C File Offset: 0x005E928C
		[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
		internal SPList SiteAssetsLibrary
		{
			get
			{
				SPList splist = null;
				try
				{
					splist = this.GetList(this.SiteAssetsLibraryUrl);
				}
				catch
				{
					splist = null;
				}
				return splist;
			}
		}

		// Token: 0x17004A9F RID: 19103
		// (get) Token: 0x0600F23A RID: 62010 RVA: 0x005EB0C0 File Offset: 0x005E92C0
		internal string SiteAssetsLibraryUrl
		{
			get
			{
				string text = this.ServerRelativeUrl;
				if (text == "/")
				{
					text = "/SiteAssets";
				}
				else
				{
					text += "/SiteAssets";
				}
				return text;
			}
		}

		// Token: 0x0600F23B RID: 62011 RVA: 0x005EB0F8 File Offset: 0x005E92F8
		[ClientCallableMethod(Name = "ApplyWebTemplate")]
		public void ApplyWebTemplate([ClientCallableParameter(Name = "webTemplate")] string strWebTemplate)
		{
			ICollection<SPFeatureDependencyError> collection;
			this.ApplyWebTemplate(strWebTemplate, null, SPFeatureDependencyErrorBehavior.ThrowOnFirstError, out collection);
		}

		// Token: 0x0600F23C RID: 62012 RVA: 0x005EB110 File Offset: 0x005E9310
		internal void ApplyWebTemplate(string strWebTemplate, Page page, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
		{
			if (this.Site.WriteLocked || this.Site.ReadOnly)
			{
				throw new SPException(SPResource.GetString("FailedToApplyWebTemplateSinceSiteWriteLocked", new object[0]));
			}
			SPWebTemplateCollection webTemplates = this.Site.GetWebTemplates(this.Language);
			ULS.SendTraceTag(943025462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Applying web template '{0}' on web url '{1}'", new object[] { strWebTemplate, this.Url });
			SPWebTemplate spwebTemplate = webTemplates[strWebTemplate];
			this.ApplyWebTemplate(spwebTemplate, page, featureDependencyErrorBehavior, out featureDependencyErrors);
		}

		// Token: 0x0600F23D RID: 62013 RVA: 0x005EB1A0 File Offset: 0x005E93A0
		private string LoadFeatureWebTemplateContent(SPFeatureWebTemplate featureWebTemplate, SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior, out ICollection<SPFeatureDependencyError> featureDependencyErrors)
		{
			if (featureWebTemplate == null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(943025464U, ULSCat.msoulscat_WSS_General, "templates", typeof(ArgumentNullException));
			}
			SPWebTemplateElement featureWebTemplateElement = featureWebTemplate.FeatureWebTemplateElement;
			if (featureWebTemplateElement == null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(943025465U, ULSCat.msoulscat_WSS_General, "element", typeof(ArgumentNullException));
			}
			featureWebTemplateElement.VerifyFeaturesInWebTemplate(this, featureDependencyErrorBehavior, out featureDependencyErrors);
			SPFeatureDefinition featureDefinition = featureWebTemplateElement.FeatureDefinition;
			if (null == featureDefinition)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(943025505U, ULSCat.msoulscat_WSS_General, "definition", typeof(ArgumentNullException));
			}
			SPFeatureDefinitionContext spfeatureDefinitionContext = featureDefinition.SPFeatureDefinitionContext;
			string text = featureWebTemplateElement.Name + global::System.IO.Path.DirectorySeparatorChar + "onet.xml";
			XmlDocument xmlDocument = spfeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(featureDefinition, text, this.LanguageCulture);
			string outerXml = xmlDocument.OuterXml;
			if (string.IsNullOrEmpty(outerXml))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowSPExceptionWithTraceTag(943025508U, ULSCat.msoulscat_WSS_General, "CannotFindFeatureWebTemplateXml", new object[]
				{
					text,
					featureDefinition.Id.ToString("B")
				});
			}
			this.UpdateWebWithFeatureWebTemplateProperties(featureWebTemplateElement);
			return outerXml;
		}

		// Token: 0x0600F23E RID: 62014 RVA: 0x005EB2C4 File Offset: 0x005E94C4
		private void UpdateWebWithFeatureWebTemplateProperties(SPWebTemplateElement element)
		{
			if (string.IsNullOrEmpty(this.Title) && !string.IsNullOrEmpty(element.Title))
			{
				this.Title = element.Title;
			}
			if (string.IsNullOrEmpty(this.Description) && !string.IsNullOrEmpty(element.Description))
			{
				this.Description = element.Description;
			}
			if (element.PresenceEnabled != null)
			{
				this.PresenceEnabled = element.PresenceEnabled.Value;
			}
			if (element.SyndicationEnabled != null)
			{
				this.SyndicationEnabled = element.SyndicationEnabled.Value;
			}
			if (element.QuickLaunchEnabled != null)
			{
				this.QuickLaunchEnabled = element.QuickLaunchEnabled.Value;
			}
			if (!SPKillSwitch.IsActivated(new Guid("01C1E5AA-2C99-486F-B0F6-357F64A3894B"), "6/23/2017", "SupportsWebFlags2") && element.HorizontalQuickLaunch != null)
			{
				this.HorizontalQuickLaunch = element.HorizontalQuickLaunch.Value;
			}
			if (!SPKillSwitch.IsActivated(SPWeb.HasPendingWebTemplateExtensionKillSwitchId, "6/28/2017", "HasPendingWebTemplateExtension") && element.HasPendingWebTemplateExtension != null)
			{
				this.HasPendingWebTemplateExtension = element.HasPendingWebTemplateExtension.Value;
			}
			if (!SPKillSwitch.IsActivated(SPWeb.HasAutogenerateWebLogoKillSwitchId, "1/12/2018", "HasAutogeneratedWebLogo") && element.HasAutogeneratedWebLogo != null)
			{
				this.HasPendingWebTemplateExtension = element.HasAutogeneratedWebLogo.Value;
			}
			if (element.HideSiteContentsLink != null)
			{
				this.HideSiteContentsLink = element.HideSiteContentsLink.Value;
			}
			if (element.TreeViewEnabled != null)
			{
				this.TreeViewEnabled = element.TreeViewEnabled.Value;
			}
			if (element.EnableMinimalDownload != null)
			{
				this.EnableMinimalDownload = element.EnableMinimalDownload.Value;
			}
			if (element.DisableAppViews != null)
			{
				this.DisableAppViews = element.DisableAppViews.Value;
			}
			if (element.DisableFlows != null)
			{
				this.DisableFlows = element.DisableFlows.Value;
			}
			if (element.ParserEnabled != null)
			{
				this.ParserEnabled = element.ParserEnabled.Value;
			}
			if (element.ExcludeFromOfflineClient != null)
			{
				this.ExcludeFromOfflineClient = element.ExcludeFromOfflineClient.Value;
			}
			SPRegionalSettings spregionalSettings = new SPRegionalSettings(this);
			if (element.LocaleId != null)
			{
				spregionalSettings.LocaleId = (uint)element.LocaleId.Value;
			}
			if (element.TimeZone != null)
			{
				SPTimeZone timeZone = spregionalSettings.TimeZone;
				timeZone.ID = (ushort)element.TimeZone.Value;
			}
			if (element.CalendarType != null)
			{
				spregionalSettings.CalendarType = (short)element.CalendarType.Value;
			}
			if (element.AdjustHijriDays != null)
			{
				spregionalSettings.AdjustHijriDays = (short)element.AdjustHijriDays.Value;
			}
			if (element.Time24 != null)
			{
				spregionalSettings.Time24 = element.Time24.Value;
			}
			if (element.Collation != null)
			{
				spregionalSettings.Collation = (short)element.Collation.Value;
			}
			if (!string.IsNullOrEmpty(element.AlternateCssUrl))
			{
				this.AlternateCssUrl = Microsoft.SharePoint.Utilities.SPUtility.UrlFromPrefixedUrlCore(element.AlternateCssUrl, this.ServerRelativeUrl, this.Site.ServerRelativeUrl);
			}
			string[] customizedCssFiles = element.CustomizedCssFiles;
			if (customizedCssFiles != null && customizedCssFiles.Length != 0)
			{
				foreach (string text in customizedCssFiles)
				{
					this.AddCustomizedCssFileToList(text, false);
				}
			}
			if (!string.IsNullOrEmpty(element.CustomJSUrl))
			{
				this.CustomJSUrl = Microsoft.SharePoint.Utilities.SPUtility.UrlFromPrefixedUrlCore(element.CustomJSUrl, this.ServerRelativeUrl, this.Site.ServerRelativeUrl);
			}
			if (!string.IsNullOrEmpty(element.AlternateHeader))
			{
				this.AlternateHeader = element.AlternateHeader;
			}
			if (element.DesignPackageId != null)
			{
				this.DesignPackageId = element.DesignPackageId.Value;
			}
			if (element.CommentsOnSitePagesDisabled != null)
			{
				this.CommentsOnSitePagesDisabled = element.CommentsOnSitePagesDisabled.Value;
			}
			if (this.IsRootWeb && !string.IsNullOrEmpty(element.PortalName) && !string.IsNullOrEmpty(element.PortalUrl))
			{
				this.Site.PortalUrl = element.PortalUrl;
				this.Site.PortalName = element.PortalName;
			}
			this.Update();
		}

		// Token: 0x0600F23F RID: 62015 RVA: 0x005EB788 File Offset: 0x005E9988
		private SPWeb CreateWeb(string strWebUrl)
		{
			this.InitWeb();
			return this.CreateWeb(strWebUrl, null, null, this.Language, this.WebTemplate, true, false, Guid.Empty);
		}

		// Token: 0x0600F240 RID: 62016 RVA: 0x005EB7B8 File Offset: 0x005E99B8
		private SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId)
		{
			SPWeb spweb3;
			using (new SPMonitoredScope("Creating SPWeb " + ((strTitle == null) ? "(NULL)" : strTitle), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0)
			}))
			{
				SPGlobal.ValidateWebName(strWebUrl, false, true);
				string text;
				if (this.ServerRelativeUrl.Length == 1)
				{
					text = this.ServerRelativeUrl + strWebUrl;
				}
				else
				{
					text = this.ServerRelativeUrl + '/' + strWebUrl;
				}
				if (this.Site.WebApplication.Prefixes.Contains(text) || this.Site.WebApplication.WebService.HostHeaderPrefixes.Contains(text))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContainsReservedName", new object[] { strWebUrl }));
				}
				string text2 = this.Url + "/" + strWebUrl;
				if (text2.EndsWith("/", StringComparison.Ordinal))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				SPRequest sprequest = SPGlobal.CreateSPRequestAndSetIdentity(this.Site, string.Format(CultureInfo.InvariantCulture, "SPWeb Creation: {0}", new object[] { text2 }), !this.Site.AdministratorOperationMode, null, this.Site.AdministratorOperationMode, this.Site.ImpersonatedUserToken, this.Site.AppPrincipalToken, this.Site.UserFullLoginName, this.Site.IgnoreTokenTimeout, this.Site.AsAnonymous);
				try
				{
					if (this.AllowUnsafeUpdates)
					{
						sprequest.SetIgnoreCanary(this.AllowUnsafeUpdates);
					}
					Guid empty = Guid.Empty;
					Guid empty2 = Guid.Empty;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						sprequest.CreateWeb(text2, strTitle, strDescription, nLCID, bCreateUniqueSubweb, ref appInstanceId, null, bConvertIfThere, ref empty, ref empty2, true);
					}
					if (!string.IsNullOrEmpty(strWebTemplate))
					{
						SPWeb spweb = new SPWeb(this.Site, text2, true, sprequest);
						this.Site.RemoveDuplicateOpenedWebs(spweb);
						try
						{
							spweb.ApplyWebTemplate(strWebTemplate);
						}
						catch (Exception ex)
						{
							SPWeb.HandleWebCreationException(text2, spweb, ex);
							throw;
						}
						finally
						{
							spweb.Close();
						}
					}
				}
				finally
				{
					sprequest.Dispose();
					sprequest = null;
				}
				SPWeb spweb2 = new SPWeb(this.Site, text2, true);
				try
				{
					if (this.AllowUnsafeUpdates)
					{
						spweb2.AllowUnsafeUpdates = this.AllowUnsafeUpdates;
					}
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						SPWeb.CopyPropertiesFromParentWebToWeb(this, spweb2, bCreateUniqueSubweb);
					}
					if (spweb2.Site.CompatibilityLevel < 15)
					{
						SPManager.Instance.NeedsUpgradeFalsePreviousVersion(spweb2);
					}
					else
					{
						SPManager.Instance.NeedsUpgradeFalse(spweb2);
					}
				}
				catch (Exception ex2)
				{
					SPWeb.HandleWebCreationException(text2, spweb2, ex2);
					throw;
				}
				finally
				{
					this.Site.RemoveDuplicateOpenedWebs(spweb2);
				}
				spweb3 = spweb2;
			}
			return spweb3;
		}

		// Token: 0x0600F241 RID: 62017 RVA: 0x005EBB44 File Offset: 0x005E9D44
		internal static void HandleWebCreationException(string strFullUrl, SPWeb webForApply, Exception e)
		{
			ULS.SendTraceTag(1664694073U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception attempting to ApplyWebTemplate to SPWeb {0}:\n{1}\nAttempting to delete the site.", new object[]
			{
				strFullUrl,
				e.ToString()
			});
			try
			{
				webForApply.Delete();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1664694113U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception attempting to delete SPWeb {0} after ApplyWebTemplate failure:\n{1}\n", new object[]
				{
					strFullUrl,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600F242 RID: 62018 RVA: 0x005EBBC4 File Offset: 0x005E9DC4
		private static void MergeWebProperty(SPWeb webFrom, SPWeb webTo, string key)
		{
			string text = webFrom.AllProperties[key] as string;
			string text2 = webTo.AllProperties[key] as string;
			if (!string.IsNullOrEmpty(text))
			{
				if (!string.IsNullOrEmpty(text2) && string.Compare(key, "vti_associategroups", StringComparison.Ordinal) == 0)
				{
					List<int> list = new List<int>();
					foreach (string text3 in text.Split(new char[] { ';' }))
					{
						int num;
						if (int.TryParse(text3, out num) && num > 0 && !list.Contains(num))
						{
							list.Add(num);
						}
					}
					foreach (string text4 in text2.Split(new char[] { ';' }))
					{
						int num2;
						if (int.TryParse(text4, out num2) && num2 > 0 && !list.Contains(num2))
						{
							list.Add(num2);
						}
					}
					StringBuilder stringBuilder = new StringBuilder();
					foreach (int num3 in list)
					{
						stringBuilder.Append(num3.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append(";");
					}
					webTo.AllProperties[key] = stringBuilder.ToString();
					return;
				}
				webTo.AllProperties[key] = text;
			}
		}

		// Token: 0x0600F243 RID: 62019 RVA: 0x005EBD50 File Offset: 0x005E9F50
		internal static void CopyPropertiesFromParentWebToWeb(SPWeb parentWeb, SPWeb web, bool bCreateUniqueSubweb)
		{
			if (!bCreateUniqueSubweb)
			{
				for (int i = 0; i < SPWeb.StringPropertyCopyToInheritWeb.Length; i++)
				{
					SPWeb.MergeWebProperty(parentWeb, web, SPWeb.StringPropertyCopyToInheritWeb[i]);
				}
			}
			web.Update();
		}

		// Token: 0x17004AA0 RID: 19104
		// (get) Token: 0x0600F244 RID: 62020 RVA: 0x005EBD86 File Offset: 0x005E9F86
		internal string AppWebDomainId
		{
			get
			{
				this.InitWebPublic();
				return this.m_appWebDomainId;
			}
		}

		// Token: 0x0600F245 RID: 62021 RVA: 0x005EBD94 File Offset: 0x005E9F94
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			this.Delete(false, true);
		}

		// Token: 0x0600F246 RID: 62022 RVA: 0x005EBD9E File Offset: 0x005E9F9E
		internal void Delete(bool forceAppWeb)
		{
			this.Delete(forceAppWeb, true);
		}

		// Token: 0x0600F247 RID: 62023 RVA: 0x005EBDA8 File Offset: 0x005E9FA8
		internal void Delete(bool forceAppWeb, bool checkComplianceFlags)
		{
			if (this.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("CannotDeleteRootweb", new object[] { this.Url }));
			}
			if (this.IsAppWeb)
			{
				if (!forceAppWeb)
				{
					throw new SPException(SPResource.GetString("CannotDeleteAppWeb", new object[] { this.Url }));
				}
				ULS.SendTraceTag(2155972U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Forcing the deletion of the app web at {0} .", new object[] { this.Url });
			}
			if (!checkComplianceFlags)
			{
				ULS.SendTraceTag(18643026U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Deleting of the app web at {0} without check compliance settings .", new object[] { this.Url });
			}
			ULS.SendTraceTag(946155876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Deleting the web at {0} .", new object[] { this.Url });
			this.Request.DeleteWeb(this.Url, false, checkComplianceFlags);
			this.Close();
		}

		// Token: 0x0600F248 RID: 62024 RVA: 0x005EBE9E File Offset: 0x005EA09E
		public void Recycle()
		{
			this.Recycle(false, true);
		}

		// Token: 0x0600F249 RID: 62025 RVA: 0x005EBEA8 File Offset: 0x005EA0A8
		internal void Recycle(bool forceAppWeb)
		{
			this.Recycle(forceAppWeb, true);
		}

		// Token: 0x0600F24A RID: 62026 RVA: 0x005EBEB4 File Offset: 0x005EA0B4
		internal void Recycle(bool forceAppWeb, bool checkComplianceFlags)
		{
			if (this.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("CannotRecycleRootweb", new object[] { this.Url }));
			}
			if (this.IsAppWeb)
			{
				if (!forceAppWeb)
				{
					throw new SPException(SPResource.GetString("CannotRecycleAppWeb", new object[] { this.Url }));
				}
				ULS.SendTraceTag(5018337U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Forcing the recycling of the app web at {0} .", new object[] { this.Url });
			}
			if (!checkComplianceFlags)
			{
				ULS.SendTraceTag(18643027U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Recycling of the app web at {0} without check compliance settings .", new object[] { this.Url });
			}
			if (!this.Site.ContentDatabase.IsSiteRestoreCapable || !this.RecycleBinEnabled)
			{
				throw new NotSupportedException();
			}
			ULS.SendTraceTag(1832347767U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Recycling the web at {0} .", new object[] { this.Url });
			this.Request.DeleteWeb(this.Url, true, checkComplianceFlags);
			this.Close();
		}

		// Token: 0x0600F24B RID: 62027 RVA: 0x005EBFCA File Offset: 0x005EA1CA
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void SaveAsTemplate(string strTemplateName, string strTemplateTitle, string strTemplateDescription, bool fSaveData)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsEndsWith(strTemplateName, ".wsp"))
			{
				strTemplateName += ".wsp";
			}
			this.InitWeb();
			SPSolutionExporter.ExportWebToGallery(this, strTemplateName, strTemplateTitle, strTemplateDescription, SPSolutionExporter.ExportMode.FullReuse, fSaveData);
		}

		// Token: 0x0600F24C RID: 62028 RVA: 0x005EBFFC File Offset: 0x005EA1FC
		private SPWeb OpenWeb(string strWebUrl)
		{
			SPGlobal.ValidateWebName(strWebUrl, false, false);
			string text = this.Url + "/" + strWebUrl;
			return new SPWeb(this.Site, text, true);
		}

		// Token: 0x0600F24D RID: 62029 RVA: 0x005EC030 File Offset: 0x005EA230
		private void TraceWebOperation(string operation, bool recordStack)
		{
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			ULSCat msoulscat_WSS_Database = ULSCat.msoulscat_WSS_Database;
			if (ULS.ShouldTrace(msoulscat_WSS_Database, ulstraceLevel))
			{
				string text = string.Empty;
				if (recordStack)
				{
					text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1);
				}
				ULS.SendTraceTag(926246520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Executing operation ({0}) on web url {1}, version@{2} :\n{3}", new object[] { operation, this.Url, this.m_webVersion, text });
			}
		}

		// Token: 0x0600F24E RID: 62030 RVA: 0x005EC09C File Offset: 0x005EA29C
		[ClientCallable]
		public void Update()
		{
			this.Update(new SPWebUpdateParameters());
		}

		// Token: 0x0600F24F RID: 62031 RVA: 0x005EC0AC File Offset: 0x005EA2AC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void Update(SPWebUpdateParameters parameters)
		{
			if (parameters == null)
			{
				parameters = new SPWebUpdateParameters();
			}
			bool flag = this.m_bIsDirty || (this.m_spRegionalSettings != null && this.m_spRegionalSettings.IsDirty);
			if (this.m_bNameChanged || this.m_bSvrUrlChanged)
			{
				string text;
				if (this.m_bNameChanged)
				{
					text = this.m_strName;
				}
				else
				{
					text = SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl);
				}
				if (this.Site.WebApplication.Prefixes.Contains(text) || this.Site.WebApplication.WebService.HostHeaderPrefixes.Contains(text))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ContainsReservedName", new object[] { text }));
				}
			}
			if (this.m_htProperties != null)
			{
				if (flag || this.m_bNameChanged || this.m_bSvrUrlChanged)
				{
					this.CheckPermissions(SPBasePermissions.ManageWeb);
				}
				if (this.m_indexedPropertyKeys != null)
				{
					SPUtilityInternal.SetIndexedPropertyKeys(this.m_htProperties, this.m_indexedPropertyKeys);
				}
				this.SetAssociatedGroupsToPropertyBag();
				Microsoft.SharePoint.Utilities.SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
				this.Request.SetWebMetainfo(this.Url, (WebPropertyBagUpdateFlags)parameters.PropertyBagUpdateFlags, this.m_PropertyArray);
			}
			if (flag)
			{
				this.InitWeb();
				uint lcid = (uint)this.m_lcid;
				this.TraceWebOperation("Update", true);
				if (this.m_masterUrlChanged)
				{
					this.ClientTag += 1;
				}
				uint num;
				this.Request.SetWebProps(this.Url, this.m_strTitle, this.m_strDescription, lcid, this.m_spRegionalSettings.TimeZone.ID, this.m_spRegionalSettings.Time24, this.m_spRegionalSettings.CalendarType, this.m_spRegionalSettings.AdjustHijriDays, this.m_spRegionalSettings.AlternateCalendarType, this.m_spRegionalSettings.ShowWeeks, this.m_spRegionalSettings.FirstWeekOfYear, (short)this.m_spRegionalSettings.FirstDayOfWeek, this.m_spRegionalSettings.WorkDays, this.m_spRegionalSettings.WorkDayStartHour, this.m_spRegionalSettings.WorkDayEndHour, this.m_lFlags, this.m_lDontIgnoreFlagsMask, this.m_spRegionalSettings.Collation, this.m_AuthorID, SPResourcePath.ToStorePath(this.m_themedCssFolderPath), this.m_strCustomizedCssFileList, this.m_strAlternateCSSUrl, this.m_strAlternateHeaderUrl, SPResourcePath.ToStorePath(this.m_masterPath), SPResourcePath.ToStorePath(this.m_customMasterPath), this.m_strCustomJSUrl, this.m_strSiteLogoUrl, this.m_strSiteLogoDescription, this.m_bUpdateTimeCreated, this.m_TimeCreated, this.m_bUpdateTimeLastModified, this.m_TimeLastModified, this.m_bOverwriteMUICultures, this.m_bMUIEnabled, this.m_strAlternateMUICultures, this.m_uiVersion, this.m_clientTag, this.m_designPackageId, this.m_lFlags2, out num);
				this.m_webVersion += 1U;
				this.RegionalSettings.SetCollationLCID(num);
				this.RegionalSettings.IsDirty = false;
				this.m_bIsDirty = false;
				if (this.m_bThemedCSSFolderUrlChanged)
				{
					this.PushDownThemedCSSFolderUrlToAppWebs();
					this.m_bThemedCSSFolderUrlChanged = false;
				}
				if (this.m_masterUrlChanged)
				{
					this.m_masterUrlChanged = false;
					this.ClearMasterCssUrlCache();
					this.ClearMasterCssCaches();
				}
				this.WriteAuditLogsForUpdate();
				this.membersCanShareChanged = false;
				this.membersCanShareOldValue = null;
			}
			if (this.m_bNameChanged || this.m_bSvrUrlChanged)
			{
				StorePath storePath = SPResourcePath.ToStorePath(this.m_strServerRelativeUrl);
				try
				{
					if (this.m_bNameChanged)
					{
						storePath = this.Request.RenameWeb(SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(SPResourcePath.FromDecodedUrlUnsafe(this.m_strName, false)));
					}
					else
					{
						storePath = this.Request.RenameWeb(SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(this.m_strServerRelativeUrl));
					}
				}
				finally
				{
					this.m_strServerRelativeUrl = SPResourcePath.FromDecodedUrl(storePath.strPath);
				}
				this.m_strDefaultUrl = string.Concat(new object[]
				{
					this.Site.Protocol,
					"//",
					this.Site.HostName,
					":",
					this.Site.Port,
					SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl)
				});
				this.m_bNameChanged = false;
				this.m_bSvrUrlChanged = false;
				this.Invalidate();
			}
			if (this.m_TitleResource != null)
			{
				this.m_TitleResource.UpdateInternal();
			}
			if (this.m_DescriptionResource != null)
			{
				this.m_DescriptionResource.UpdateInternal();
			}
		}

		// Token: 0x0600F250 RID: 62032 RVA: 0x005EC510 File Offset: 0x005EA710
		private void WriteAuditLogsForUpdate()
		{
			if (this.membersCanShareChanged && SPAuditLog.Enabled)
			{
				this.WriteAuditLog(SharePointAuditOperation.WebMembersCanShareModified, new List<ModifiedProperty>
				{
					new ModifiedProperty
					{
						Name = "MembersCanShare",
						OldValue = this.membersCanShareOldValue.Value.ToString(),
						NewValue = (!this.membersCanShareOldValue.Value).ToString()
					}
				});
			}
		}

		// Token: 0x0600F251 RID: 62033 RVA: 0x005EC588 File Offset: 0x005EA788
		private void WriteAuditLog(SharePointAuditOperation auditOperation, List<ModifiedProperty> modifiedProperties)
		{
			SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
			sharePointAuditRecord.Operation = auditOperation.ToString();
			sharePointAuditRecord.ItemType = ItemType.Web.ToString();
			sharePointAuditRecord.ObjectId = this.Url.ToString();
			if (this.Site != null)
			{
				sharePointAuditRecord.Site = new Guid?(this.Site.SiteId);
			}
			sharePointAuditRecord.SetUserProperties(this, false);
			sharePointAuditRecord.ModifiedProperties = modifiedProperties;
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			if (this.Site != null)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, this.Site.ContentDatabaseId.ToString()));
			}
			SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
		}

		// Token: 0x0600F252 RID: 62034 RVA: 0x005EC63C File Offset: 0x005EA83C
		internal void UpdatePropertiesOnImport()
		{
			if (this.m_htProperties != null)
			{
				Microsoft.SharePoint.Utilities.SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
				this.Request.SetWebMetainfo(this.Url, WebPropertyBagUpdateFlags.fwpbuNone, this.m_PropertyArray);
			}
		}

		// Token: 0x0600F253 RID: 62035 RVA: 0x005EC670 File Offset: 0x005EA870
		private StringDictionary GetProperties()
		{
			StringDictionary stringDictionary = new StringDictionary();
			if (this.m_PropertyArray == null)
			{
				this.m_PropertyArray = this.Request.GetWebMetainfo(this.Url);
			}
			object[,] array = (object[,])this.m_PropertyArray;
			int upperBound = array.GetUpperBound(1);
			for (int i = 0; i <= upperBound; i++)
			{
				string text = (string)array[0, i];
				object obj = array[1, i];
				int num = (int)array[2, i];
				if ((num == 1 || (num == 0 && obj != null && obj.GetType() == typeof(string))) && text.ToLower(CultureInfo.InvariantCulture) == text)
				{
					stringDictionary.Add(text, (string)obj);
				}
			}
			return stringDictionary;
		}

		// Token: 0x0600F254 RID: 62036 RVA: 0x005EC734 File Offset: 0x005EA934
		private void UpdateProperties(StringDictionary data)
		{
			object[,] array = new object[3, data.Count];
			int num = 0;
			IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)data.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				array[0, num] = dictionaryEnumerator.Key;
				array[1, num] = dictionaryEnumerator.Value;
				array[2, num] = 1;
				num++;
			}
			this.Request.SetWebMetainfo(this.Url, WebPropertyBagUpdateFlags.fwpbuNone, array);
			this.m_PropertyArray = null;
			this.m_htProperties = null;
		}

		// Token: 0x0600F255 RID: 62037 RVA: 0x005EC7B8 File Offset: 0x005EA9B8
		public string GetFileAsString(string url)
		{
			string text = null;
			string serverRelativeUrlFromUrl = this.GetServerRelativeUrlFromUrl(url);
			DateTime dateTime;
			byte b;
			this.Request.GetFile(serverRelativeUrlFromUrl, out text, out dateTime, out b);
			return text;
		}

		// Token: 0x0600F256 RID: 62038 RVA: 0x005EC7E2 File Offset: 0x005EA9E2
		internal void GetFileAndModifiedDateLevelAsString(string url, out string strFile, out DateTime modifiedTime, out byte level)
		{
			this.Request.GetFile(url, out strFile, out modifiedTime, out level);
		}

		// Token: 0x0600F257 RID: 62039 RVA: 0x005EC7F4 File Offset: 0x005EA9F4
		internal void GetFileAndFpMetaInfoAsString(string webRelativeUrl, out string strFile, out string strMetaInfo)
		{
			strFile = null;
			strMetaInfo = null;
			try
			{
				this.Request.GetFileAndFpMetaInfo(this.Url, webRelativeUrl, out strFile, out strMetaInfo);
			}
			catch (FileNotFoundException ex)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FileUnavailable"), ex);
			}
		}

		// Token: 0x0600F258 RID: 62040 RVA: 0x005EC840 File Offset: 0x005EAA40
		internal Uri GetFullUrlFromUrl(string fullOrRelativeUrl)
		{
			return this.GetFullUrlFromUrl(fullOrRelativeUrl, true, true);
		}

		// Token: 0x0600F259 RID: 62041 RVA: 0x005EC84C File Offset: 0x005EAA4C
		internal Uri GetFullUrlFromUrl(string fullOrRelativeUrl, bool includeQueryString, bool canonicalizeUrl)
		{
			string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString, canonicalizeUrl);
			StringBuilder stringBuilder = new StringBuilder(this.Url, 200);
			if (webRelativeUrlFromUrl.Length > 0)
			{
				stringBuilder.Append("/");
				stringBuilder.Append(webRelativeUrlFromUrl);
			}
			return new Uri(stringBuilder.ToString());
		}

		// Token: 0x0600F25A RID: 62042 RVA: 0x005EC89C File Offset: 0x005EAA9C
		internal Uri GetFullUrlFromUrl(SPResourcePath fullOrRelativeUrl, bool includeQueryString, bool canonicalize)
		{
			SPResourcePath webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString, canonicalize);
			StringBuilder stringBuilder = new StringBuilder(this.Url, 200);
			if (webRelativeUrlFromUrl.DecodedUrl.Length > 0)
			{
				stringBuilder.Append("/");
				stringBuilder.Append(webRelativeUrlFromUrl.DecodedUrl);
			}
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(stringBuilder.ToString());
			return SPResourcePath.ToUri(spresourcePath);
		}

		// Token: 0x0600F25B RID: 62043 RVA: 0x005EC8FD File Offset: 0x005EAAFD
		public string GetServerRelativeUrlFromUrl(string fullOrRelativeUrl)
		{
			return this.GetServerRelativeUrlFromUrl(fullOrRelativeUrl, true, true);
		}

		// Token: 0x0600F25C RID: 62044 RVA: 0x005EC908 File Offset: 0x005EAB08
		internal string GetServerRelativeUrlFromUrl(Uri fullUrl, bool includeQueryString)
		{
			if (null == fullUrl)
			{
				throw new ArgumentNullException("fullUrl");
			}
			if (!includeQueryString)
			{
				fullUrl = Microsoft.SharePoint.WebPartPages.Utility.StripQueryString(fullUrl);
			}
			return this.GetServerRelativeUrlFromUrl(fullUrl.ToString(), true, false);
		}

		// Token: 0x0600F25D RID: 62045 RVA: 0x005EC937 File Offset: 0x005EAB37
		internal SPResourcePath GetServerRelativeUrlFromUrl(SPResourcePath fullOrRelativePath)
		{
			return this.GetServerRelativeUrlFromUrl(fullOrRelativePath, true, true);
		}

		// Token: 0x0600F25E RID: 62046 RVA: 0x005EC942 File Offset: 0x005EAB42
		public SPResourcePath GetServerRelativePathFromPath(SPResourcePath fullOrRelativePath)
		{
			return this.GetServerRelativeUrlFromUrl(fullOrRelativePath, true, false);
		}

		// Token: 0x0600F25F RID: 62047 RVA: 0x005EC94D File Offset: 0x005EAB4D
		internal SPResourcePath GetServerRelativeUrlFromUrl(SPResourcePath fullOrRelativePath, bool includeQueryString, bool canonicalizeUrl)
		{
			if (null == fullOrRelativePath)
			{
				throw new ArgumentNullException("fullOrRelativePath");
			}
			this.CheckResourcePathCanonicalizationSettings(includeQueryString, canonicalizeUrl);
			return SPResourcePath.FromDecodedUrl(this.GetServerRelativeUrlFromUrl(fullOrRelativePath.DecodedUrl, includeQueryString, canonicalizeUrl));
		}

		// Token: 0x0600F260 RID: 62048 RVA: 0x005EC980 File Offset: 0x005EAB80
		[SubsetCallableIncludeInternalMember]
		internal string GetServerRelativeUrlFromUrl(string fullOrRelativeUrl, bool includeQueryString, bool canonicalizeUrl)
		{
			ULS.SendTraceTag(1731424613U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Concat(new object[] { "GetServerRelativeUrlFromUrl(", fullOrRelativeUrl, ",", includeQueryString, ",", canonicalizeUrl, ")" }));
			if (fullOrRelativeUrl == null)
			{
				throw new ArgumentNullException();
			}
			if (canonicalizeUrl || !includeQueryString)
			{
				fullOrRelativeUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(fullOrRelativeUrl, includeQueryString);
				canonicalizeUrl = false;
				includeQueryString = true;
			}
			if (fullOrRelativeUrl.StartsWith("/") && this.ServerRelativeUrl.Length > 0)
			{
				return fullOrRelativeUrl;
			}
			SPWeb.UriScheme uriScheme = SPWeb.GetUriScheme(fullOrRelativeUrl);
			if (uriScheme != SPWeb.UriScheme.Http && uriScheme != SPWeb.UriScheme.Https)
			{
				string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(fullOrRelativeUrl, includeQueryString, canonicalizeUrl);
				string serverRelativeUrl = this.ServerRelativeUrl;
				StringBuilder stringBuilder = new StringBuilder(serverRelativeUrl, 200);
				if (webRelativeUrlFromUrl.Length > 0)
				{
					if (!serverRelativeUrl.EndsWith("/"))
					{
						stringBuilder.Append("/");
					}
					stringBuilder.Append(webRelativeUrlFromUrl);
				}
				ULS.SendTraceTag(1731424619U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "RelativeUrl = " + stringBuilder.ToString());
				return stringBuilder.ToString();
			}
			ULS.SendTraceTag(1731424614U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Url starts with http or https");
			if (uriScheme == SPWeb.UriScheme.Http && fullOrRelativeUrl.Contains(":80/"))
			{
				fullOrRelativeUrl = fullOrRelativeUrl.Remove(fullOrRelativeUrl.IndexOf(":80/"), ":80/".Length - 1);
			}
			else if (uriScheme == SPWeb.UriScheme.Https && fullOrRelativeUrl.Contains(":443/"))
			{
				fullOrRelativeUrl = fullOrRelativeUrl.Remove(fullOrRelativeUrl.IndexOf(":443/"), ":443/".Length - 1);
			}
			ULS.SendTraceTag(1731424615U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "fullOrRelativeUrl = " + fullOrRelativeUrl);
			ULS.SendTraceTag(1731424616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Site.Url = {0}. SPWeb.Url = {1}", new object[]
			{
				this.Site.Url,
				this.Url
			});
			bool flag;
			if (!Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(fullOrRelativeUrl, this.Site.Url) || (fullOrRelativeUrl.Length > this.Site.Url.Length && '/' != fullOrRelativeUrl[this.Site.Url.Length]))
			{
				ULS.SendTraceTag(19162697U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Checking for alternate urls for normalization");
				using (SPSite spsite = new SPSite(fullOrRelativeUrl))
				{
					if (spsite.ID != this.Site.ID)
					{
						throw new ArgumentException();
					}
					fullOrRelativeUrl = new UriBuilder(new Uri(fullOrRelativeUrl))
					{
						Scheme = spsite.Protocol.TrimEnd(new char[] { ':' }),
						Host = spsite.HostName,
						Port = spsite.Port
					}.Uri.ToString();
				}
				flag = Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(fullOrRelativeUrl, this.Site.Url);
			}
			else
			{
				ULS.SendTraceTag(1731424618U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "url is in site");
				flag = true;
			}
			if (!flag && this.IsAppWeb && Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(fullOrRelativeUrl, this.Url))
			{
				ULS.SendTraceTag(1713178U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "This SPWeb is an app web and the fullOrRelativeUrl and SPWeb.Url have equivalency");
				flag = true;
			}
			if (flag)
			{
				return SPUtilityInternal.GetServerRelUrlFromFullUrl(fullOrRelativeUrl);
			}
			throw new ArgumentException();
		}

		// Token: 0x0600F261 RID: 62049 RVA: 0x005ECCE0 File Offset: 0x005EAEE0
		internal string GetWebRelativeUrlFromUrl(string strUrl)
		{
			return this.GetWebRelativeUrlFromUrl(strUrl, true, true);
		}

		// Token: 0x0600F262 RID: 62050 RVA: 0x005ECCEC File Offset: 0x005EAEEC
		private static SPWeb.UriScheme GetUriScheme(string strUrl)
		{
			ULS.SendTraceTag(1731424620U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetUriScheme(" + strUrl + ")");
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, "/"))
			{
				return SPWeb.UriScheme.ServerRelative;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, "http:"))
			{
				return SPWeb.UriScheme.Http;
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, "https:"))
			{
				return SPWeb.UriScheme.Https;
			}
			return SPWeb.UriScheme.Unknown;
		}

		// Token: 0x0600F263 RID: 62051 RVA: 0x005ECD48 File Offset: 0x005EAF48
		internal SPResourcePath GetWebRelativeUrlFromUrl(SPResourcePath url, bool includeQueryString, bool canonicalizeUrl)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			this.CheckResourcePathCanonicalizationSettings(includeQueryString, canonicalizeUrl);
			string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(url.DecodedUrl, includeQueryString, canonicalizeUrl);
			return SPResourcePath.FromDecodedUrl(webRelativeUrlFromUrl);
		}

		// Token: 0x0600F264 RID: 62052 RVA: 0x005ECD88 File Offset: 0x005EAF88
		internal string GetWebRelativeUrlFromUrl(string strUrl, bool includeQueryString, bool canonicalizeUrl)
		{
			bool flag = false;
			if (strUrl == null)
			{
				throw new ArgumentNullException("strUrl");
			}
			if (strUrl.Length == 0)
			{
				return strUrl;
			}
			if (canonicalizeUrl || !includeQueryString)
			{
				strUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString, out flag);
				canonicalizeUrl = false;
				includeQueryString = true;
			}
			SPWeb.UriScheme uriScheme = SPWeb.GetUriScheme(strUrl);
			string text;
			if (uriScheme == SPWeb.UriScheme.ServerRelative)
			{
				string serverRelativeUrl = this.ServerRelativeUrl;
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, serverRelativeUrl))
				{
					throw new ArgumentException("Server relative urls must start with SPWeb.ServerRelativeUrl");
				}
				text = strUrl.Substring(serverRelativeUrl.Length);
				if (text.Length > 0 && text[0] == '/')
				{
					text = text.Substring(1);
				}
			}
			else if (uriScheme == SPWeb.UriScheme.Http || uriScheme == SPWeb.UriScheme.Https)
			{
				if (uriScheme == SPWeb.UriScheme.Http && strUrl.Contains(":80/"))
				{
					strUrl = strUrl.Remove(strUrl.IndexOf(":80/"), ":80/".Length - 1);
				}
				else if (uriScheme == SPWeb.UriScheme.Https && strUrl.Contains(":443/"))
				{
					strUrl = strUrl.Remove(strUrl.IndexOf(":443/"), ":443/".Length - 1);
				}
				bool flag2;
				if (!Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, this.Url))
				{
					using (SPSite spsite = new SPSite(strUrl))
					{
						if (spsite.ID != this.Site.ID)
						{
							throw new ArgumentException("SiteId mismatch");
						}
						strUrl = new UriBuilder(new Uri(strUrl))
						{
							Scheme = spsite.Protocol.TrimEnd(new char[] { ':' }),
							Host = spsite.HostName,
							Port = spsite.Port
						}.Uri.ToString();
					}
					flag2 = Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, this.Url);
				}
				else
				{
					flag2 = true;
				}
				if (!flag2)
				{
					throw new ArgumentException("URL is not for this web");
				}
				text = strUrl.Substring(this.Url.Length);
				if (text.Length > 0 && text[0] == '/')
				{
					text = text.Substring(1);
				}
			}
			else
			{
				if (!strUrl.StartsWith("_"))
				{
					bool flag3 = true;
					try
					{
						if (flag || (-1 != strUrl.IndexOf(':') && null != new Uri(strUrl)))
						{
							flag3 = false;
						}
					}
					catch
					{
					}
					if (!flag3)
					{
						throw new ArgumentException("URL is not web relative");
					}
				}
				text = strUrl;
			}
			return text;
		}

		// Token: 0x0600F265 RID: 62053 RVA: 0x005ECFEC File Offset: 0x005EB1EC
		[PoundPercentUnsafe(ID = "e98e120e-ae73-409c-a83a-c47fb88f273a", AlternateNotImplemented = false)]
		internal string GetWebRelativeUrl(string strUrl, SPFolder folder, bool includeQueryString, bool canonicalizeUrl)
		{
			if (strUrl == null)
			{
				throw new ArgumentException();
			}
			if (strUrl.Length == 0)
			{
				return strUrl;
			}
			int num = strUrl.IndexOf('/');
			string text;
			if (num >= 0)
			{
				text = this.GetWebRelativeUrlFromUrl(strUrl, includeQueryString, canonicalizeUrl);
			}
			else
			{
				if (canonicalizeUrl || !includeQueryString)
				{
					strUrl = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, includeQueryString);
				}
				if (folder.Url != "")
				{
					StringBuilder stringBuilder = new StringBuilder(folder.Url);
					stringBuilder.Append("/");
					stringBuilder.Append(strUrl);
					text = stringBuilder.ToString();
				}
				else
				{
					text = strUrl;
				}
			}
			return text;
		}

		// Token: 0x0600F266 RID: 62054 RVA: 0x005ED074 File Offset: 0x005EB274
		[SuppressPoundPercentUnsafeRef(new string[] { "e98e120e-ae73-409c-a83a-c47fb88f273a" })]
		internal SPResourcePath GetWebRelativeUrl(SPResourcePath path, SPFolder folder, bool includeQueryString, bool canonicalizeUrl)
		{
			this.CheckResourcePathCanonicalizationSettings(includeQueryString, canonicalizeUrl);
			return SPResourcePath.FromDecodedUrl(this.GetWebRelativeUrl(SPResourcePath.GetDecodedUrlOrDefault(path), folder, includeQueryString, canonicalizeUrl));
		}

		// Token: 0x0600F267 RID: 62055 RVA: 0x005ED094 File Offset: 0x005EB294
		private void CheckResourcePathCanonicalizationSettings(bool includeQueryString, bool canonicalizeUrl)
		{
			if ((!includeQueryString || canonicalizeUrl) && SPFarm.CheckFlag(ServerDebugFlags.LogPoundPercentInPath))
			{
				ULS.SendTraceTag(19666201U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Incorrect canonicalization of SPResourcePath [CallStack:{0}]", new object[] { Environment.StackTrace });
			}
		}

		// Token: 0x0600F268 RID: 62056 RVA: 0x005ED0DC File Offset: 0x005EB2DC
		[PoundPercentUnsafe(Message = "Use GetViewFromPath(SPResourcePath) instead", ID = "59f531af-e4e2-42eb-88c3-7abb7da53f8d")]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPView GetViewFromUrl(string listUrl)
		{
			SPResourcePath spresourcePath = SPResourcePath.FromLegacyUrl(listUrl);
			return this.GetViewFromPath(spresourcePath);
		}

		// Token: 0x0600F269 RID: 62057 RVA: 0x005ED0F8 File Offset: 0x005EB2F8
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		public SPView GetViewFromPath([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath listPath)
		{
			SPResourcePath serverRelativeUrlFromUrl = this.GetServerRelativeUrlFromUrl(listPath, true, false);
			Guid guid;
			Guid guid2;
			this.Request.MapUrlToListAndView(SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(serverRelativeUrlFromUrl), out guid, out guid2);
			SPList splist = this.Lists[guid];
			return splist.GetView(guid2);
		}

		// Token: 0x0600F26A RID: 62058 RVA: 0x005ED147 File Offset: 0x005EB347
		[PoundPercentUnsafe(Message = "Use GetListFromWebPartPagePath(SPResourcePath) instead", AlternateNotImplemented = true, ID = "dcea1e5e-09b1-4a73-9abe-c1872042a1cf")]
		public SPList GetListFromUrl(string pageUrl)
		{
			return this.GetListFromWebPartPageUrl(pageUrl);
		}

		// Token: 0x0600F26B RID: 62059 RVA: 0x005ED150 File Offset: 0x005EB350
		[PoundPercentUnsafe(Message = "Use GetListFromWebPartPagePath(SPResourcePath) instead", AlternateNotImplemented = true, ID = "1f1dff2c-93e3-4a1d-b4fa-085fb0fbc3cb")]
		public SPList GetListFromWebPartPageUrl(string pageUrl)
		{
			SPResourcePath spresourcePath = SPResourcePath.FromLegacyUrl(pageUrl);
			return this.GetListFromWebPartPagePath(spresourcePath);
		}

		// Token: 0x0600F26C RID: 62060 RVA: 0x005ED16C File Offset: 0x005EB36C
		public SPList GetListFromWebPartPagePath(SPResourcePath pagePath)
		{
			SPResourcePath serverRelativeUrlFromUrl = this.GetServerRelativeUrlFromUrl(pagePath, true, false);
			Guid guid;
			Guid guid2;
			this.Request.MapUrlToListAndView(SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(serverRelativeUrlFromUrl), out guid, out guid2);
			return this.Lists[guid];
		}

		// Token: 0x0600F26D RID: 62061 RVA: 0x005ED1B4 File Offset: 0x005EB3B4
		[ClientCallableMethod(Name = "GetFileByServerRelativeUrl", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read, ReturnObjectIdentity = true)]
		[PoundPercentUnsafe(Message = "Use GetFileByServerRelativePath(SPResourcePath path) instead", ID = "ee14edf0-feaf-4f22-b2ad-b9648e61a08c")]
		internal SPFile GetFileByServerRelativeUrl_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serverRelativeUrl)
		{
			if (serverRelativeUrl == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("serverRelativeUrl");
			}
			if (!serverRelativeUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("serverRelativeUrl");
			}
			SPFile file = this.GetFile(serverRelativeUrl);
			if (RESTfulOperationContext.Current != null && file != null && !file.Exists)
			{
				throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", new object[] { serverRelativeUrl }), -2130575338);
			}
			return file;
		}

		// Token: 0x0600F26E RID: 62062 RVA: 0x005ED224 File Offset: 0x005EB424
		[ClientCallableMethod(Name = "GetFileByServerRelativePath", IsBeta = true, OperationType = OperationType.Read)]
		internal SPFile GetFileByServerRelativePath_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath serverRelativePath)
		{
			if (serverRelativePath == null)
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("serverRelativePath");
			}
			if (serverRelativePath.DecodedUrl == null || !serverRelativePath.DecodedUrl.StartsWith("/", StringComparison.Ordinal))
			{
				throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("serverRelativePath");
			}
			SPFile file = this.GetFile(serverRelativePath);
			if (RESTfulOperationContext.Current != null && file != null && !file.Exists)
			{
				throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", new object[] { serverRelativePath.DecodedUrl }), -2130575338);
			}
			return file;
		}

		// Token: 0x0600F26F RID: 62063 RVA: 0x005ED2AC File Offset: 0x005EB4AC
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FileNotFoundException), Condition = "Web cannot be found in the given URL", ErrorCode = 0)]
		internal static List<SPDocumentLibraryInformation> GetDocumentLibraries([ClientCallableConstraint(FixedId = "protocoltype", Type = ClientCallableConstraintType.Custom, Value = "It MUST start with \"http://\" or \"https://\"")] [ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)] string webFullUrl)
		{
			return SPWeb.GetDocumentLibraries(webFullUrl, false, false);
		}

		// Token: 0x0600F270 RID: 62064 RVA: 0x005ED2C3 File Offset: 0x005EB4C3
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FileNotFoundException), Condition = "Web cannot be found in the given URL", ErrorCode = 0)]
		internal static List<SPDocumentLibraryInformation> GetDocumentAndMediaLibraries([ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)] [ClientCallableConstraint(FixedId = "protocoltype", Type = ClientCallableConstraintType.Custom, Value = "It MUST start with \"http://\" or \"https://\"")] string webFullUrl, bool includePageLibraries)
		{
			return SPWeb.GetDocumentLibraries(webFullUrl, true, includePageLibraries);
		}

		// Token: 0x0600F271 RID: 62065 RVA: 0x005ED2D0 File Offset: 0x005EB4D0
		private static List<SPDocumentLibraryInformation> GetDocumentLibraries(string webFullUrl, bool includeMediaLibraries, bool includePageLibraries)
		{
			if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
			{
				ULS.SendTraceTag(4257367U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There is no context site");
				throw new InvalidOperationException();
			}
			List<SPDocumentLibraryInformation> list = new List<SPDocumentLibraryInformation>();
			using (SPSite spsite = new SPSite(new Uri(webFullUrl, UriKind.Absolute).OriginalString))
			{
				if ((SPContext.Current.Site.SiteSubscription != null || spsite.SiteSubscription != null) && !SPAppContextSite.InSameSubscription(SPContext.Current.Site, spsite))
				{
					ULS.SendTraceTag(4257368U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The site for \"{0}\" is not in same subscription as context site", new object[] { webFullUrl });
					throw new UnauthorizedAccessException();
				}
				using (SPWeb spweb = spsite.OpenWeb(SPUtilityInternal.GetServerRelUrlFromFullUrl(webFullUrl)))
				{
					string text = spweb.ServerRelativeUrl;
					if (!text.EndsWith("/"))
					{
						text += "/";
					}
					foreach (object obj in new SPListCollection(spweb, SPBaseType.DocumentLibrary)
					{
						IncludeRootFolder = true
					})
					{
						SPList splist = (SPList)obj;
						bool flag = splist is SPDocumentLibrary && SPWeb.ShouldIncludeListInGetDocumentLibrariesByTemplate(splist, text, includeMediaLibraries, includePageLibraries) && !splist.IsPrivate && !splist.IsCatalog_Client && !splist.RootFolderUrl.Equals(text + "FormServerTemplates", StringComparison.OrdinalIgnoreCase);
						if (flag)
						{
							string fullUrl = Microsoft.SharePoint.Utilities.SPUtility.GetFullUrl(spsite, splist.RootFolderUrl);
							SPDocumentLibraryInformation spdocumentLibraryInformation = new SPDocumentLibraryInformation(splist.Title, fullUrl, splist.RootFolderUrl, splist.InternalName, splist.LastItemModifiedDate, SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(spweb, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(splist.LastItemModifiedDate), true));
							list.Add(spdocumentLibraryInformation);
						}
					}
				}
			}
			ULS.SendTraceTag(4257369U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPWeb.GetDocumentLibraries returned {0} libraries.", new object[] { list.Count });
			return list;
		}

		// Token: 0x0600F272 RID: 62066 RVA: 0x005ED548 File Offset: 0x005EB748
		private static bool ShouldIncludeListInGetDocumentLibrariesByTemplate(SPList list, string strWebSvrRelUrl, bool includeMediaLibraries, bool includePageLibraries)
		{
			if (!includeMediaLibraries && !includePageLibraries)
			{
				return list.BaseTemplate == SPListTemplateType.DocumentLibrary && !(list is SPPictureLibrary) && !SPWeb.IsSiteAssetsLibrary(strWebSvrRelUrl, list) && !list.IsApplicationList;
			}
			HashSet<SPListTemplateType> hashSet;
			if (includeMediaLibraries && includePageLibraries)
			{
				hashSet = SPWeb.s_mediaAndPageLibraryTemplates;
			}
			else if (includeMediaLibraries)
			{
				hashSet = SPWeb.s_mediaLibraryTemplates;
			}
			else
			{
				hashSet = SPWeb.s_pageLibraryTemplates;
			}
			return hashSet.Contains(list.BaseTemplate);
		}

		// Token: 0x0600F273 RID: 62067 RVA: 0x005ED5AF File Offset: 0x005EB7AF
		private static bool IsSiteAssetsLibrary(string strWebSvrRelUrl, SPList list)
		{
			return list.RootFolderUrl.Equals(strWebSvrRelUrl + "SiteAssets", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600F274 RID: 62068 RVA: 0x005ED5C8 File Offset: 0x005EB7C8
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal static SPDocumentLibraryInformation DefaultDocumentLibraryUrl(string webUrl)
		{
			if (SPKillSwitch.IsActivated(SPWeb.DefaultDocumenLibraryAPIKillSwitch, "11/26/2017", "Default Document Library Url API"))
			{
				return null;
			}
			DateTime utcNow = DateTime.UtcNow;
			SPDocumentLibraryInformation spdocumentLibraryInformation;
			try
			{
				ULS.SendTraceTag(25778249U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.DefaultDocumentLibraryUrl: Getting default doclib Url for: {0}", new object[] { webUrl });
				if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
				{
					ULS.SendTraceTag(25778250U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "There is no context site");
					throw new InvalidOperationException();
				}
				string text = SPRemoteWeb.GenerateCacheKey(webUrl);
				SPWeb spweb = SPContext.Current.GetCachedWeb(text);
				if (spweb == null)
				{
					SPSite spsite = new SPSite(webUrl);
					if (SPContext.Current.Site != null)
					{
						SPSiteSubscription.AreSubscriptionsCompatible(SPContext.Current.Site, spsite, true);
					}
					spweb = spsite.OpenWeb();
					SPContext.Current.CacheWeb(text, spweb);
					SPContext.Current.RegisterForDisposal(spsite);
				}
				SPList splist = spweb.DefaultDocumentLibrary();
				if (splist != null)
				{
					spdocumentLibraryInformation = new SPDocumentLibraryInformation(splist.Title, null, splist.RootFolder.ServerRelativeUrl, null, splist.LastItemModifiedDate, null);
				}
				else
				{
					spdocumentLibraryInformation = null;
				}
			}
			catch (Exception ex)
			{
				string text2 = string.Format("SPWeb.DefaultDocumentLibraryUrl: Unhandled exception: {0}", ex);
				ULS.SendTraceTag(25778251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text2);
				throw;
			}
			return spdocumentLibraryInformation;
		}

		// Token: 0x0600F275 RID: 62069 RVA: 0x005ED718 File Offset: 0x005EB918
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPList DefaultDocumentLibrary()
		{
			if (this.WebTemplateId == 21)
			{
				SPListCollection listsOfType = this.GetListsOfType(SPBaseType.DocumentLibrary);
				foreach (object obj in listsOfType)
				{
					SPList splist = (SPList)obj;
					if (splist.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
					{
						return splist;
					}
				}
				ULS.SendTraceTag(7741855U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Default document library for MySite {0} is not found.", new object[] { this.Name });
				throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", new object[] { -2130575340 }));
			}
			return this.TryGetDefaultDocumentLibrary();
		}

		// Token: 0x0600F276 RID: 62070 RVA: 0x005ED7E8 File Offset: 0x005EB9E8
		private SPList TryGetDefaultDocumentLibrary()
		{
			SPList splist;
			try
			{
				splist = SPWeb.GetDefaultDocumentLibraryByUrl(this, "shareddocuments_Folder");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7741856U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Default Document Library, {0}, not found, fall back to {1}.; Exception: {2}", new object[]
				{
					"shareddocuments_Folder",
					"documents_Folder",
					ex.ToString()
				});
				try
				{
					splist = SPWeb.GetDefaultDocumentLibraryByUrl(this, "documents_Folder");
				}
				catch (Exception ex2)
				{
					bool flag;
					if (SPKillSwitch.IsActivated(SPWeb.UseTemplateCheckKillSwitchId, "01/05/2018", "Use template check instead of group id"))
					{
						flag = this.WebTemplateId == 64 || this.WebTemplateId == 68;
					}
					else
					{
						flag = this.Site.GroupId != Guid.Empty;
					}
					if (!flag)
					{
						ULS.SendTraceTag(7935819U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No default Document Library found. Exception : {0}", new object[] { ex2.ToString() });
						throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", new object[0]))
						{
							Data = { { "SPResourceString", "FileNotFound" } }
						};
					}
					ULS.SendTraceTag(7741857U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No default Document Library found, falling back to federated directory; exception: {0}", new object[] { ex2.ToString() });
					splist = this.GetGroupsDefaultLibraryFromFederatedDirectory();
				}
			}
			return splist;
		}

		// Token: 0x0600F277 RID: 62071 RVA: 0x005ED964 File Offset: 0x005EBB64
		private SPList GetGroupsDefaultLibraryFromFederatedDirectory()
		{
			try
			{
				Guid groupId = this.Site.GroupId;
				if (groupId != Guid.Empty)
				{
					DirectorySession directorySession = new DirectorySession();
					Microsoft.Office.Server.Directory.Group group = directorySession.GetGroup(groupId, new GroupRequestSchema
					{
						Resources = { Microsoft.Office.Server.Directory.Group.BuiltInSchema.Resources.DocumentsUrl }
					});
					return this.GetList(group.DocumentsUrl);
				}
				ULS.SendTraceTag(7935818U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GroupId property is null");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8226327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Federated directory call to get group documents failed; exception: {0}", new object[] { ex.ToString() });
			}
			throw new SPException(SPResource.GetString("FileNotFoundExceptionMessage", new object[0]));
		}

		// Token: 0x0600F278 RID: 62072 RVA: 0x005EDA38 File Offset: 0x005EBC38
		[PoundPercentUnsafe(ID = "241c7c75-a8f6-4047-8e58-3a3ec502a599", AlternateNotImplemented = true)]
		[SuppressPoundPercentUnsafeRef(new string[] { "9ce3745c-a049-4e2f-86ca-14ed4cfedc03" })]
		private static SPList GetDefaultDocumentLibraryByUrl(SPWeb web, string urlResId)
		{
			string localizedString = Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:core," + urlResId, "core", web.Language);
			SPList list = web.GetList(SPWeb.GetServerRelativeUrlForDefaultDocumentLibrary(web, localizedString));
			if (list.BaseType != SPBaseType.DocumentLibrary)
			{
				ULS.SendTraceTag(7741858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Default Document Library with url={0} should be a document library, but it is not: {1}.", new object[] { localizedString, list });
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]), localizedString);
			}
			return list;
		}

		// Token: 0x0600F279 RID: 62073 RVA: 0x005EDABB File Offset: 0x005EBCBB
		private static string GetServerRelativeUrlForDefaultDocumentLibrary(SPWeb web, string docLibUrl)
		{
			if (web.ServerRelativeUrl == "/")
			{
				return "/" + docLibUrl;
			}
			return SPUrlUtility.CombineUrl(web.ServerRelativeUrl, docLibUrl);
		}

		// Token: 0x0600F27A RID: 62074 RVA: 0x005EDAE8 File Offset: 0x005EBCE8
		[PoundPercentUnsafe("Use GetFile(SPResourcePath path) instead", "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", ID = "7d5fd35b-7c0d-4121-9d09-2cd1edf40089")]
		public SPFile GetFile(string strUrl)
		{
			string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(strUrl);
			if (strUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			return new SPFile(this, webRelativeUrlFromUrl);
		}

		// Token: 0x0600F27B RID: 62075 RVA: 0x005EDB14 File Offset: 0x005EBD14
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPFile GetFile(SPResourcePath path)
		{
			SPResourcePath webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(path, true, false);
			if (webRelativeUrlFromUrl.DecodedUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			return new SPFile(this, webRelativeUrlFromUrl);
		}

		// Token: 0x0600F27C RID: 62076 RVA: 0x005EDB48 File Offset: 0x005EBD48
		private SPFile GetFileFromThisOrRootWeb(SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				return null;
			}
			SPFile spfile = null;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(SPResourcePath.ToDecodedUrl(path), this.ServerRelativeUrl))
			{
				try
				{
					return this.GetFile(path);
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(SPResourcePath.ToDecodedUrl(path), this.Site.ServerRelativeUrl))
			{
				try
				{
					spfile = this.Site.RootWeb.GetFile(path);
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			return spfile;
		}

		// Token: 0x0600F27D RID: 62077 RVA: 0x005EDBD4 File Offset: 0x005EBDD4
		[PoundPercentUnsafe(ID = "e8274c37-3af1-417d-b58b-6361ee6652e9", Message = "Use GetFileFromWeb(SPResourcePath) instead")]
		internal SPFile GetFileFromWeb(string strUrl)
		{
			if (string.IsNullOrEmpty(strUrl))
			{
				return null;
			}
			SPFile spfile = null;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(strUrl, this.ServerRelativeUrl))
			{
				try
				{
					return this.GetFile(strUrl);
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			try
			{
				SPWeb spweb = this.Site.OpenWeb(strUrl, false);
				if (spweb.Exists)
				{
					spfile = spweb.GetFile(strUrl);
				}
			}
			catch (ArgumentException)
			{
				return null;
			}
			return spfile;
		}

		// Token: 0x0600F27E RID: 62078 RVA: 0x005EDC50 File Offset: 0x005EBE50
		internal SPFile GetFileFromWeb(SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				return null;
			}
			SPFile spfile = null;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(path.DecodedUrl, this.ServerRelativePath.DecodedUrl))
			{
				try
				{
					return this.GetFile(path);
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			try
			{
				SPWeb spweb = this.Site.OpenWeb(path, false);
				if (spweb.Exists)
				{
					spfile = spweb.GetFile(path);
				}
			}
			catch (ArgumentException)
			{
				return null;
			}
			return spfile;
		}

		// Token: 0x0600F27F RID: 62079 RVA: 0x005EDCD4 File Offset: 0x005EBED4
		[PoundPercentUnsafe(Message = "Use GetFile(SPResourcePath strUrl, byte iLevel) instead", ID = "ae63933e-4d98-4537-848c-0a143392dcf6")]
		internal SPFile GetFile(string strUrl, byte iLevel)
		{
			string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(strUrl);
			if (webRelativeUrlFromUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			return new SPFile(this, webRelativeUrlFromUrl, iLevel);
		}

		// Token: 0x0600F280 RID: 62080 RVA: 0x005EDD00 File Offset: 0x005EBF00
		internal SPFile GetFile(SPResourcePath strUrl, byte iLevel)
		{
			SPResourcePath webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(strUrl, true, false);
			if (webRelativeUrlFromUrl == null || webRelativeUrlFromUrl.DecodedUrl.Length == 0)
			{
				throw new ArgumentException();
			}
			return new SPFile(this, webRelativeUrlFromUrl, iLevel);
		}

		// Token: 0x0600F281 RID: 62081 RVA: 0x005EDD3B File Offset: 0x005EBF3B
		[ClientCallableMethod(Name = "GetFileById", OperationType = OperationType.Read)]
		public SPFile GetFile([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid uniqueId)
		{
			return new SPFile(this, uniqueId);
		}

		// Token: 0x0600F282 RID: 62082 RVA: 0x005EDD44 File Offset: 0x005EBF44
		[ClientCallableMethod(Name = "GetFolderById", OperationType = OperationType.Read)]
		public SPFolder GetFolder([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] Guid uniqueId)
		{
			return new SPFolder(this, uniqueId);
		}

		// Token: 0x0600F283 RID: 62083 RVA: 0x005EDD50 File Offset: 0x005EBF50
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPFile GetFileByLinkingUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string linkingUrl)
		{
			if (linkingUrl == null)
			{
				throw new ArgumentNullException("linkingUrl");
			}
			Guid uniqueIdFromLinkingUrl = Microsoft.SharePoint.Utilities.SPUtility.GetUniqueIdFromLinkingUrl(linkingUrl);
			if (uniqueIdFromLinkingUrl == Guid.Empty)
			{
				throw new FormatException();
			}
			return this.GetFile(uniqueIdFromLinkingUrl);
		}

		// Token: 0x0600F284 RID: 62084 RVA: 0x005EDD8C File Offset: 0x005EBF8C
		[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
		public SPFile GetFileByGuestUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl)
		{
			return this.GetFileByGuestUrl(guestUrl, false);
		}

		// Token: 0x0600F285 RID: 62085 RVA: 0x005EDD98 File Offset: 0x005EBF98
		[ClientCallableMethod(Name = "GetFileByGuestUrlEnsureAccess", IsBeta = true, OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
		public SPFile GetFileByGuestUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, bool ensureAccess)
		{
			SharingLinkAccessRequest sharingLinkAccessRequest = new SharingLinkAccessRequest
			{
				EnsureAccess = ensureAccess,
				Password = null
			};
			return this.GetFileByGuestUrlExtended(guestUrl, sharingLinkAccessRequest);
		}

		// Token: 0x0600F286 RID: 62086 RVA: 0x005EDDC4 File Offset: 0x005EBFC4
		[ClientCallableMethod(Name = "GetFileByGuestUrlExtended", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
		internal SPFile GetFileByGuestUrlExtended([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, SharingLinkAccessRequest requestSettings)
		{
			if (guestUrl == null)
			{
				throw new ArgumentNullException("guestUrl");
			}
			bool flag = requestSettings != null && requestSettings.EnsureAccess;
			string text = ((requestSettings != null) ? requestSettings.Password : null);
			ULS.SendTraceTag(20820125U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetFileByGuestUrl: Looking up file for Url: {0}", new object[] { guestUrl });
			Uri uri = new Uri(SPHttpUtility.UrlPathEncode(guestUrl, false));
			Uri uri2 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri);
			guestUrl = SPHttpUtility.UrlPathDecode(uri2.AbsoluteUri, true);
			Guid guid = Guid.Empty;
			using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(new Uri(guestUrl), this))
			{
				if (!spsharingLinkHandler.IsShareByLinkRequest)
				{
					throw new FormatException(SPResource.GetString("ShareByLink_WrongLinkType", new object[0]));
				}
				guid = spsharingLinkHandler.LinkTargetParam.UniqueId;
				if (guid == Guid.Empty)
				{
					throw new FormatException(SPResource.GetString("ShareByLink_ParseError", new object[0]));
				}
				if (SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobABTestFlightEnabled())
				{
					try
					{
						SPSharingRemindEmailHelper.ProcessRemindSharingEmailIfNecessary(new Uri(guestUrl), spsharingLinkHandler.ShareId);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36234388U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Exeception happened in ProcessRemindSharingEmailIfNecessary. Exception: {0}", new object[] { ex.ToString() });
					}
				}
				if (flag)
				{
					SPShareByLinkHandlerExtendedParameters spshareByLinkHandlerExtendedParameters = new SPShareByLinkHandlerExtendedParameters
					{
						Password = text
					};
					if (!spsharingLinkHandler.ValidateForRedirect(spshareByLinkHandlerExtendedParameters))
					{
						if (SPKillSwitch.IsActivated(SPWeb.ImproveSharingLinkHandlerErrorHandlingKillswitchId, "2/2/2018", "Sharing_ImproveSharingLinkHandlerErrorHandling"))
						{
							if (spsharingLinkHandler.Error == SPSharingLinkHandler.ErrorReason.InvalidPassword)
							{
								ULS.SendTraceTag(23634272U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFileByGuestUrl: Invalid password supplied for guest access.");
								throw new SPException(SPResource.GetString("ShareByLink_InvalidPassword", new object[0]), -2130575130);
							}
							ULS.SendTraceTag(17408856U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFileByGuestUrl: Invalid URL for guest access, file doesn't exist or it was unshared.");
							throw new FormatException(SPResource.GetString("ShareByLink_InvalidToken", new object[0]));
						}
						else
						{
							this.HandleSharingLinkHandlerErrorCodes(spsharingLinkHandler);
						}
					}
					if (spsharingLinkHandler.LinkTargetParam.IsFolder)
					{
						ULS.SendTraceTag(17408857U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFileByGuestUrl: URL is for a folder.");
						throw new FormatException(SPResource.GetString("ShareByLink_WrongObjectType", new object[0]));
					}
					bool flag2;
					if (!spsharingLinkHandler.EnsureCurrentUserAccessToItem(out flag2))
					{
						ULS.SendTraceTag(17408858U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPWeb.GetFileByGuestUrl: Cannot give permissions to current user.");
					}
					else if (flag2)
					{
						this.Invalidate();
					}
				}
			}
			return this.GetFile(guid);
		}

		// Token: 0x0600F287 RID: 62087 RVA: 0x005EE050 File Offset: 0x005EC250
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPFile GetFileByWOPIFrameUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string wopiFrameUrl)
		{
			if (wopiFrameUrl == null)
			{
				throw new ArgumentNullException("wopiFrameUrl");
			}
			NameValueCollection paramsFromUrlString = Microsoft.SharePoint.Utilities.SPUtility.GetParamsFromUrlString(wopiFrameUrl);
			if (paramsFromUrlString == null)
			{
				throw new FormatException();
			}
			string text = paramsFromUrlString["sourcedoc"];
			if (string.IsNullOrEmpty(text))
			{
				throw new FormatException();
			}
			SPResourcePath spresourcePath = SPWOPIHost.ProcessItemUrl(this, text, SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SupportPoundHash));
			return this.GetFile(spresourcePath);
		}

		// Token: 0x0600F288 RID: 62088 RVA: 0x005EE0BC File Offset: 0x005EC2BC
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089" })]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPFile GetFileByUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string fileUrl)
		{
			if (fileUrl == null)
			{
				throw new ArgumentNullException("fileUrl");
			}
			Uri uri;
			if (Uri.TryCreate(fileUrl, UriKind.Absolute, out uri))
			{
				Uri uri2 = new Uri(SPHttpUtility.UrlPathEncode(fileUrl, false));
				Uri uri3 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri2);
				if (SPKillSwitch.IsActivated(SPWeb.RemoveQueryParameterCheckInCanonicalUrlKillswitch, "01/02/2017", "Do not check query paramter count in canonical url."))
				{
					uri3 = Microsoft.SharePoint.Utilities.SPUtility.RemoveQueryParameter(uri3, "csf");
				}
				fileUrl = SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true);
			}
			SPFileUrlType fileUrlType = SPFile.GetFileUrlType(fileUrl);
			if (fileUrlType == SPFileUrlType.Linking2)
			{
				SPFile fileByLinkingUrl = this.GetFileByLinkingUrl(fileUrl);
				if (fileByLinkingUrl != null && !fileByLinkingUrl.Exists)
				{
					int num = fileUrl.IndexOf('?');
					fileUrl = fileUrl.Substring(0, num);
					return this.GetFileByUrl(fileUrl);
				}
				return fileByLinkingUrl;
			}
			else
			{
				if (fileUrlType == SPFileUrlType.Guest)
				{
					return this.GetFileByGuestUrl(fileUrl);
				}
				if (fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.UnifiedApp)
				{
					return this.GetFileByWOPIFrameUrl(fileUrl);
				}
				if (fileUrlType == SPFileUrlType.Canonical || fileUrlType == SPFileUrlType.Linking)
				{
					int num2 = fileUrl.IndexOf("?Web=1", StringComparison.OrdinalIgnoreCase);
					if (num2 != -1)
					{
						fileUrl = fileUrl.Substring(0, num2);
					}
					if (string.IsNullOrEmpty(fileUrl))
					{
						ULS.SendTraceTag(17131615U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetFileByUrl: Processed URL is null or empty.");
						throw new FormatException();
					}
					if (SPKillSwitch.IsActivated(SPWeb.RemoveQueryParameterCheckInCanonicalUrlKillswitch, "01/02/2017", "Do not check query paramter count in canonical url."))
					{
						NameValueCollection paramsFromUrlString = Microsoft.SharePoint.Utilities.SPUtility.GetParamsFromUrlString(fileUrl);
						if (paramsFromUrlString != null && paramsFromUrlString.Count != 0)
						{
							ULS.SendTraceTag(17131616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetFileByUrl: Processed URL is of unknown type.");
							throw new FormatException();
						}
					}
					try
					{
						SPFile file = this.GetFile(SPResourcePath.FromNonCanonicalUrl(fileUrl));
						if (file != null && file.InDocumentLibrary && file.ListItemAllFields == null)
						{
							throw new ArgumentException("URL is not for this web");
						}
						return file;
					}
					catch (Exception ex)
					{
						if (ex is ArgumentException || ex is SPException)
						{
							using (SPSite spsite = new SPSite(fileUrl))
							{
								using (SPWeb spweb = spsite.OpenWeb())
								{
									return spweb.GetFile(fileUrl);
								}
							}
						}
						throw ex;
					}
				}
				if (fileUrlType != SPFileUrlType.Download)
				{
					throw new FormatException();
				}
				NameValueCollection paramsFromUrlString2 = Microsoft.SharePoint.Utilities.SPUtility.GetParamsFromUrlString(fileUrl);
				if (paramsFromUrlString2 == null || string.IsNullOrWhiteSpace(paramsFromUrlString2["UniqueId"]))
				{
					ULS.SendTraceTag(18957770U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetFileByUrl: File.DownloadUrl doesn't have the UniqueId parameter.");
					throw new FormatException();
				}
				Guid guid = new Guid(paramsFromUrlString2["UniqueId"]);
				return this.GetFile(guid);
			}
		}

		// Token: 0x0600F289 RID: 62089 RVA: 0x005EE330 File Offset: 0x005EC530
		[PoundPercentUnsafe(Message = "Use SPResourcePath GetServerRelativePathFromUniqueId(Guid) instead", ID = "397e7b4f-7fb7-498e-8724-b1786f69b254")]
		internal string GetServerRelativeUrlFromUniqueId(Guid uniqueId)
		{
			return SPResourcePath.GetDecodedUrlOrDefault(this.GetServerRelativePathFromUniqueId(uniqueId));
		}

		// Token: 0x0600F28A RID: 62090 RVA: 0x005EE340 File Offset: 0x005EC540
		internal SPResourcePath GetServerRelativePathFromUniqueId(Guid uniqueId)
		{
			Guid guid;
			int num;
			return this.GetServerRelativePathFromUniqueIdCore(uniqueId, out guid, out num);
		}

		// Token: 0x0600F28B RID: 62091 RVA: 0x005EE358 File Offset: 0x005EC558
		internal SPResourcePath GetServerRelativePathFromUniqueId(Guid uniqueId, out Guid listId, out int itemId)
		{
			return this.GetServerRelativePathFromUniqueIdCore(uniqueId, out listId, out itemId);
		}

		// Token: 0x0600F28C RID: 62092 RVA: 0x005EE364 File Offset: 0x005EC564
		private SPResourcePath GetServerRelativePathFromUniqueIdCore(Guid uniqueId, out Guid listId, out int itemId)
		{
			string text = null;
			listId = Guid.Empty;
			itemId = 0;
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableSecureDocIdFix) && this.Site.ContentDatabase.SupportsGetSecureUrlForDocId)
			{
				try
				{
					StorePath pathByUniqueId = this.Request.GetPathByUniqueId(SPResourcePath.ToStorePath(this.Path), ref uniqueId, out listId, out itemId);
					if (pathByUniqueId.strPath != null)
					{
						text = "/" + pathByUniqueId.strPath;
					}
					goto IL_0170;
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Ignoring FileNotFoundException.");
					goto IL_0170;
				}
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, this))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetUrlDocId(new Guid?(this.Site.ID), new Guid?(this.ID), new Guid?(uniqueId)))
				{
					using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							string string2 = sqlDataReader.GetString(1);
							if (sqlDataReader.FieldCount >= 4)
							{
								listId = (sqlDataReader.IsDBNull(2) ? Guid.Empty : sqlDataReader.GetGuid(2));
								itemId = (sqlDataReader.IsDBNull(3) ? 0 : sqlDataReader.GetInt32(3));
							}
							if (@string.Length == 0)
							{
								text = "/" + string2;
							}
							else
							{
								text = "/" + @string + "/" + string2;
							}
						}
					}
				}
			}
			IL_0170:
			return SPResourcePath.FromDecodedUrl(text);
		}

		// Token: 0x0600F28D RID: 62093 RVA: 0x005EE51C File Offset: 0x005EC71C
		[PoundPercentUnsafe(Message = "Use GetFolderByServerRelativePath(SPResourcePath path) instead", ID = "9838dd2c-a871-4bc6-be63-3c51e988465e")]
		[ClientCallableExceptionConstraint(FixedId = "ServerRelativeUrlDoesntCorrespondToFolder", Condition = "serverRelativeUrl doesn't correspond to a folder", ErrorType = typeof(FileNotFoundException), ErrorCode = -2147024894)]
		[ClientCallableMethod(Name = "GetFolderByServerRelativeUrl", CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read, ReturnObjectIdentity = true)]
		internal SPFolder GetFolderByServerRelativeUrl_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string serverRelativeUrl)
		{
			return this.GetFolder(serverRelativeUrl);
		}

		// Token: 0x0600F28E RID: 62094 RVA: 0x005EE525 File Offset: 0x005EC725
		[ClientCallableExceptionConstraint(FixedId = "ServerRelativePathDoesntCorrespondToFolder", Condition = "serverRelativePath doesn't correspond to a folder", ErrorType = typeof(FileNotFoundException), ErrorCode = -2147024894)]
		[ClientCallableMethod(Name = "GetFolderByServerRelativePath", IsBeta = true, OperationType = OperationType.Read)]
		internal SPFolder GetFolderByServerRelativePath_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath serverRelativePath)
		{
			return this.GetFolder(serverRelativePath);
		}

		// Token: 0x0600F28F RID: 62095 RVA: 0x005EE530 File Offset: 0x005EC730
		[PoundPercentUnsafe(Message = "Use GetFolder(SPResourcePath path) instead", ID = "1cb8dc53-eb83-4633-9407-6403ec8b74a7")]
		public SPFolder GetFolder(string strUrl)
		{
			string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(strUrl);
			return new SPFolder(this, webRelativeUrlFromUrl);
		}

		// Token: 0x0600F290 RID: 62096 RVA: 0x005EE54C File Offset: 0x005EC74C
		public SPFolder GetFolder(SPResourcePath path)
		{
			SPResourcePath webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(path, true, false);
			return new SPFolder(this, webRelativeUrlFromUrl, false, Guid.Empty);
		}

		// Token: 0x0600F291 RID: 62097 RVA: 0x005EE570 File Offset: 0x005EC770
		[ClientCallableMethod(Name = "GetFolderByGuestUrl", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
		internal SPFolder GetFolderByGuestUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, bool ensureAccess)
		{
			SharingLinkAccessRequest sharingLinkAccessRequest = new SharingLinkAccessRequest
			{
				EnsureAccess = ensureAccess,
				Password = null
			};
			return this.GetFolderByGuestUrlExtended(guestUrl, sharingLinkAccessRequest);
		}

		// Token: 0x0600F292 RID: 62098 RVA: 0x005EE59C File Offset: 0x005EC79C
		[ClientCallableMethod(Name = "GetFolderByGuestUrlExtended", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
		internal SPFolder GetFolderByGuestUrlExtended([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string guestUrl, SharingLinkAccessRequest requestSettings)
		{
			if (guestUrl == null)
			{
				throw new ArgumentNullException("guestUrl");
			}
			bool flag = requestSettings != null && requestSettings.EnsureAccess;
			string text = ((requestSettings != null) ? requestSettings.Password : null);
			ULS.SendTraceTag(20820126U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetFolderByGuestUrl: Looking up folder for Url: {0}", new object[] { guestUrl });
			Uri uri = new Uri(SPHttpUtility.UrlPathEncode(guestUrl, false));
			Uri uri2 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri);
			guestUrl = SPHttpUtility.UrlPathDecode(uri2.AbsoluteUri, true);
			Guid guid = Guid.Empty;
			using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(new Uri(guestUrl), this))
			{
				if (!spsharingLinkHandler.IsShareByLinkRequest)
				{
					throw new FormatException(SPResource.GetString("ShareByLink_WrongLinkType", new object[0]));
				}
				guid = spsharingLinkHandler.LinkTargetParam.UniqueId;
				if (guid == Guid.Empty)
				{
					throw new FormatException(SPResource.GetString("ShareByLink_ParseError", new object[0]));
				}
				if (SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobABTestFlightEnabled())
				{
					try
					{
						SPSharingRemindEmailHelper.ProcessRemindSharingEmailIfNecessary(new Uri(guestUrl), spsharingLinkHandler.ShareId);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36234389U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Exeception happened in ProcessRemindSharingEmailIfNecessary. Exception: {0}", new object[] { ex.ToString() });
					}
				}
				if (flag)
				{
					SPShareByLinkHandlerExtendedParameters spshareByLinkHandlerExtendedParameters = new SPShareByLinkHandlerExtendedParameters
					{
						Password = text
					};
					if (!spsharingLinkHandler.ValidateForRedirect(spshareByLinkHandlerExtendedParameters))
					{
						if (SPKillSwitch.IsActivated(SPWeb.ImproveSharingLinkHandlerErrorHandlingKillswitchId, "2/2/2018", "Sharing_ImproveSharingLinkHandlerErrorHandling"))
						{
							if (spsharingLinkHandler.Error == SPSharingLinkHandler.ErrorReason.InvalidPassword)
							{
								ULS.SendTraceTag(23634273U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Invalid password supplied for guest access.");
								throw new SPException(SPResource.GetString("ShareByLink_InvalidPassword", new object[0]), -2130575130);
							}
							ULS.SendTraceTag(20820127U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: Invalid URL for guest access, folder doesn't exist or it was unshared.");
							throw new FormatException(SPResource.GetString("ShareByLink_InvalidToken", new object[0]));
						}
						else
						{
							this.HandleSharingLinkHandlerErrorCodes(spsharingLinkHandler);
						}
					}
					if (!spsharingLinkHandler.LinkTargetParam.IsFolder)
					{
						ULS.SendTraceTag(20820128U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPWeb.GetFolderByGuestUrl: URL is not for a folder.");
						throw new FormatException(SPResource.GetString("ShareByLink_WrongObjectType", new object[0]));
					}
					bool flag2;
					if (!spsharingLinkHandler.EnsureCurrentUserAccessToItem(out flag2))
					{
						ULS.SendTraceTag(20820129U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPWeb.GetFolderByGuestUrl: Cannot give permissions to current user.");
					}
					else if (flag2)
					{
						this.Invalidate();
					}
				}
			}
			return this.GetFolder(guid);
		}

		// Token: 0x0600F293 RID: 62099 RVA: 0x005EE828 File Offset: 0x005ECA28
		private void HandleSharingLinkHandlerErrorCodes(SPSharingLinkHandler shareByLinkHandler)
		{
			Exception errorException = shareByLinkHandler.ErrorException;
			if (errorException != null)
			{
				ULS.SendTraceTag(35688907U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception thrown for handler error code {0}: {1}", new object[] { shareByLinkHandler.Error, errorException });
				throw errorException;
			}
		}

		// Token: 0x0600F294 RID: 62100 RVA: 0x005EE874 File Offset: 0x005ECA74
		internal string GenerateHash(byte[] data, Guid type)
		{
			return this.GenerateHash(data, type, null);
		}

		// Token: 0x0600F295 RID: 62101 RVA: 0x005EE894 File Offset: 0x005ECA94
		internal string GenerateHash(byte[] data, Guid type, DateTime expirationUtc)
		{
			byte[] hashKey = this.GetHashKey();
			long num = expirationUtc.ToBinary();
			int num2 = data.Length + type.ToByteArray().Length + 8;
			byte[] array = new byte[num2];
			int num3 = 0;
			Array.Copy(data, 0, array, num3, data.Length);
			num3 += data.Length;
			Array.Copy(type.ToByteArray(), 0, array, num3, type.ToByteArray().Length);
			num3 += type.ToByteArray().Length;
			Array.Copy(BitConverter.GetBytes(num), 0, array, num3, 8);
			num3 += 8;
			byte[] array2;
			using (HMACSHA256 hmacsha = new HMACSHA256(hashKey))
			{
				array2 = hmacsha.ComputeHash(array);
			}
			return Convert.ToBase64String(array2);
		}

		// Token: 0x0600F296 RID: 62102 RVA: 0x005EE954 File Offset: 0x005ECB54
		internal byte[] GenerateHashByteArray(byte[] data, Guid type, DateTime? expiryDateTimeUtc)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GenerateHashByteArray(this.GetHashKey(), data, type, expiryDateTimeUtc, null);
		}

		// Token: 0x0600F297 RID: 62103 RVA: 0x005EE97C File Offset: 0x005ECB7C
		private byte[] GetHashKey()
		{
			return (byte[])this.Request.GetHashKey(this.Url);
		}

		// Token: 0x0600F298 RID: 62104 RVA: 0x005EE9A4 File Offset: 0x005ECBA4
		private string GenerateHash(byte[] data, Guid type, DateTime? expiryDateTimeUtc)
		{
			byte[] hashKey = this.GetHashKey();
			int num = data.Length + type.ToByteArray().Length;
			if (expiryDateTimeUtc != null)
			{
				num += 8;
			}
			byte[] array = new byte[num];
			int num2 = 0;
			Array.Copy(data, 0, array, num2, data.Length);
			num2 += data.Length;
			Array.Copy(type.ToByteArray(), 0, array, num2, type.ToByteArray().Length);
			num2 += type.ToByteArray().Length;
			long num3 = (expiryDateTimeUtc ?? DateTime.UtcNow).ToBinary();
			if (expiryDateTimeUtc != null)
			{
				Array.Copy(BitConverter.GetBytes(num3), 0, array, num2, 8);
				num2 += 8;
			}
			byte[] array2;
			using (HMACSHA256 hmacsha = new HMACSHA256(hashKey))
			{
				array2 = hmacsha.ComputeHash(array);
			}
			return SPHttpUtility.Base64UrlEncode(Convert.ToBase64String(array2));
		}

		// Token: 0x0600F299 RID: 62105 RVA: 0x005EEA90 File Offset: 0x005ECC90
		internal bool ValidateHash(string hash, byte[] data, Guid type)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.CryptSafeEquals(hash, this.GenerateHash(data, type));
		}

		// Token: 0x0600F29A RID: 62106 RVA: 0x005EEAA5 File Offset: 0x005ECCA5
		internal bool ValidateHash(string hash, byte[] data, Guid type, DateTime expirationUtc)
		{
			if (DateTime.UtcNow > expirationUtc)
			{
				ULS.SendTraceTag(7738827U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "Validation fail because hash is expired.");
				return false;
			}
			return Microsoft.SharePoint.Utilities.SPUtility.CryptSafeEquals(hash, this.GenerateHash(data, type, expirationUtc));
		}

		// Token: 0x0600F29B RID: 62107 RVA: 0x005EEAE4 File Offset: 0x005ECCE4
		public void RevertAllDocumentContentStreams()
		{
			string text = null;
			Guid empty = Guid.Empty;
			SQM.DpIncrementOne(SQMDP.DATAID_REGHOSTWEB);
			for (;;)
			{
				uint num = 0U;
				uint num2 = 0U;
				object obj = null;
				this.Request.GetCustomizedDocumentsInWeb(this.Url, empty, out num, out num2, out obj);
				if (num2 == 0U)
				{
					break;
				}
				object[,] array = (object[,])obj;
				int num3 = 0;
				while ((long)num3 < (long)((ulong)num2))
				{
					empty = new Guid((byte[])array[0, num3]);
					SPFile spfile = new SPFile(this, empty);
					try
					{
						spfile.RevertContentStreamInternal();
					}
					catch (Exception ex)
					{
						text = ex.Message;
					}
					num3++;
				}
			}
			if (text != null)
			{
				throw new SPException(SPResource.GetString("WebRevertCustomizedPagesError", new object[] { text }));
			}
		}

		// Token: 0x0600F29C RID: 62108 RVA: 0x005EEBA8 File Offset: 0x005ECDA8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ShimmedTypeOutParam)]
		public void GetFilePersonalizationInformation(string url, out bool hasPersonalizedWebParts, out SPFileLevel fileLevel)
		{
			hasPersonalizedWebParts = false;
			fileLevel = SPFileLevel.Published;
			byte b = 1;
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(url, true);
			this.Request.MiniSproc(text, out hasPersonalizedWebParts, out b);
			fileLevel = (SPFileLevel)b;
			this.InitWeb();
		}

		// Token: 0x0600F29D RID: 62109 RVA: 0x005EEBDD File Offset: 0x005ECDDD
		[PoundPercentUnsafe(Message = "Use GetObjectForUrl(SPResourcePath, bool, out Guid) instead", ID = "3d1b7105-e250-46f3-92e5-4f6ccb374e44", AlternateNotImplemented = false)]
		internal object GetObjectForUrl(string strUrl, out Guid listId)
		{
			return this.GetObjectForUrl(strUrl, false, out listId);
		}

		// Token: 0x0600F29E RID: 62110 RVA: 0x005EEBE8 File Offset: 0x005ECDE8
		[PoundPercentUnsafe(Message = "Use GetObjectForUrl(SPResourcePath, bool, out Guid) instead", ID = "625e4c1e-5914-4c57-b55e-09422a39aa0f")]
		internal object GetObjectForUrl(string strUrl, bool bExpandQuery, out Guid listId)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException("strUrl");
			}
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(strUrl);
			return this.GetObjectForUrl(strUrl, spresourcePath, bExpandQuery, out listId);
		}

		// Token: 0x0600F29F RID: 62111 RVA: 0x005EEC16 File Offset: 0x005ECE16
		internal object GetObjectForUrl(SPResourcePath path, bool bExpandQuery, out Guid listId)
		{
			if (path == null || path == SPResourcePath.EmptyPath)
			{
				throw new ArgumentNullException("path");
			}
			return this.GetObjectForUrl(null, path, bExpandQuery, out listId);
		}

		// Token: 0x0600F2A0 RID: 62112 RVA: 0x005EEC44 File Offset: 0x005ECE44
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
		private object GetObjectForUrl(string strUrl, SPResourcePath path, bool bExpandQuery, out Guid listId)
		{
			int num = 0;
			int num2 = -1;
			listId = Guid.Empty;
			string text = ((strUrl != null) ? Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, true) : null);
			int num3 = 59;
			object obj;
			this.GetMetadataForUrl(text, path, num3, out listId, out num, out num2, out obj);
			if (num != 0)
			{
				SPList splist = this.Lists[listId];
				return splist.GetItemById(num);
			}
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			object[,] array = (object[,])obj;
			if (array[2, 0] != null)
			{
				spbasePermissions = (SPBasePermissions)array[2, 0];
			}
			if (num2 == 0)
			{
				SPFile file = this.GetFile(path);
				file.InitializeProperties(array[1, 0], spbasePermissions);
				return file;
			}
			SPFolder folder = this.GetFolder(path);
			folder.InitializeProperties(array[1, 0], spbasePermissions);
			return folder;
		}

		// Token: 0x0600F2A1 RID: 62113 RVA: 0x005EED10 File Offset: 0x005ECF10
		[PoundPercentUnsafe(Message = "Use GetObject(SPResourcePath) instead", ID = "71818ac8-7627-49ab-acc1-2bc7b0e02f0f")]
		public object GetObject(string strUrl)
		{
			Guid guid;
			return this.GetObjectForUrl(strUrl, out guid);
		}

		// Token: 0x0600F2A2 RID: 62114 RVA: 0x005EED28 File Offset: 0x005ECF28
		public object GetObject(SPResourcePath path)
		{
			Guid guid;
			return this.GetObjectForUrl(path, false, out guid);
		}

		// Token: 0x0600F2A3 RID: 62115 RVA: 0x005EED40 File Offset: 0x005ECF40
		[PoundPercentUnsafe(Message = "Use GetFileOrFolderObject(SPResourcePath) instead", ID = "ad119401-ea09-425d-91ce-aa07a593098b")]
		public object GetFileOrFolderObject(string strUrl)
		{
			Guid empty = Guid.Empty;
			int num = 0;
			return this.GetFileOrFolderObjectEx(strUrl, out empty, out num);
		}

		// Token: 0x0600F2A4 RID: 62116 RVA: 0x005EED60 File Offset: 0x005ECF60
		public object GetFileOrFolderObject(SPResourcePath path)
		{
			Guid empty = Guid.Empty;
			int num = 0;
			return this.GetFileOrFolderObjectEx(path, out empty, out num);
		}

		// Token: 0x0600F2A5 RID: 62117 RVA: 0x005EED80 File Offset: 0x005ECF80
		[PoundPercentUnsafe(Message = "Use GetFileOrFolderObjectEx(SPResourcePath, out Guid, out int) instead", ID = "7d72d570-f89e-4319-bfab-5935be8ba871")]
		internal object GetFileOrFolderObjectEx(string strUrl, out Guid listId, out int itemId)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException("strUrl");
			}
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(strUrl);
			return this.GetFileOrFolderObjectEx(strUrl, spresourcePath, out listId, out itemId);
		}

		// Token: 0x0600F2A6 RID: 62118 RVA: 0x005EEDAE File Offset: 0x005ECFAE
		internal object GetFileOrFolderObjectEx(SPResourcePath path, out Guid listId, out int itemId)
		{
			if (path == null || path == SPResourcePath.EmptyPath)
			{
				throw new ArgumentNullException("path");
			}
			return this.GetFileOrFolderObjectEx(null, path, out listId, out itemId);
		}

		// Token: 0x17004AA1 RID: 19105
		// (get) Token: 0x0600F2A7 RID: 62119 RVA: 0x005EEDDB File Offset: 0x005ECFDB
		// (set) Token: 0x0600F2A8 RID: 62120 RVA: 0x005EEDE3 File Offset: 0x005ECFE3
		internal bool IsWOPIFrameRequest { get; set; }

		// Token: 0x0600F2A9 RID: 62121 RVA: 0x005EEDEC File Offset: 0x005ECFEC
		[SuppressPoundPercentUnsafeRef(new string[] { "7d5fd35b-7c0d-4121-9d09-2cd1edf40089", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
		private object GetFileOrFolderObjectEx(string strUrl, SPResourcePath path, out Guid listId, out int itemId)
		{
			int num = -1;
			string text = ((strUrl != null) ? Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, true) : null);
			int num2 = 14392;
			if (!SPKillSwitch.IsActivated(SPWeb.gWOPIFrameRequestKillSwitch, "03/17/2017", "IsWOPIFrameRequest") && this.IsWOPIFrameRequest)
			{
				num2 |= 512;
				num2 &= -2049;
			}
			object obj;
			this.GetMetadataForUrl(text, path, num2, out listId, out itemId, out num, out obj);
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			object[,] array = (object[,])obj;
			if (array[2, 0] != null)
			{
				spbasePermissions = (SPBasePermissions)array[2, 0];
			}
			if (num == 0)
			{
				SPFile file = this.GetFile(path);
				file.InitializeProperties(array[1, 0], spbasePermissions);
				return file;
			}
			SPFolder folder = this.GetFolder(path);
			folder.InitializeProperties(array[1, 0], spbasePermissions);
			return folder;
		}

		// Token: 0x0600F2AA RID: 62122 RVA: 0x005EEEB4 File Offset: 0x005ED0B4
		[PoundPercentUnsafe(Message = "Use GetList(SPResourcePath) instead", ID = "9ce3745c-a049-4e2f-86ca-14ed4cfedc03")]
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read)]
		public SPList GetList(string strUrl)
		{
			if (HttpContext.Current != null)
			{
				SPList splist = HttpContext.Current.Items["CSOMMondoSprocList"] as SPList;
				if (splist != null && string.Compare(splist.RootFolderUrl, strUrl, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return splist;
				}
			}
			if (string.IsNullOrEmpty(strUrl))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1714971444U, ULSCat.msoulscat_WSS_General, "strUrl", typeof(ArgumentNullException));
			}
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(strUrl);
			return this.GetList(text, spresourcePath);
		}

		// Token: 0x0600F2AB RID: 62123 RVA: 0x005EEF34 File Offset: 0x005ED134
		[ClientCallableMethod(Name = "GetListUsingPath", OperationType = OperationType.Read, IsBeta = true)]
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		public SPList GetList([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath path)
		{
			if (SPResourcePath.IsNullOrEmpty(path))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(20244373U, ULSCat.msoulscat_WSS_General, "path", typeof(ArgumentNullException));
			}
			if (HttpContext.Current != null)
			{
				SPList splist = HttpContext.Current.Items["CSOMMondoSprocList"] as SPList;
				if (splist != null && string.Compare(splist.RootFolderUrl, path.DecodedUrl, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return splist;
				}
			}
			return this.GetList(null, path);
		}

		// Token: 0x0600F2AC RID: 62124 RVA: 0x005EEFAC File Offset: 0x005ED1AC
		private SPList GetList(string relUrl, SPResourcePath path)
		{
			Guid empty = Guid.Empty;
			int num = 0;
			int num2 = -1;
			int num3 = 59;
			object obj;
			this.GetMetadataForUrl(relUrl, path, num3, out empty, out num, out num2, out obj);
			if (empty != Guid.Empty)
			{
				return this.Lists[empty];
			}
			return null;
		}

		// Token: 0x0600F2AD RID: 62125 RVA: 0x005EEFF4 File Offset: 0x005ED1F4
		[PoundPercentUnsafe(Message = "Use TryGetListByPath(SPResourcePath) instead", ID = "ea36bc90-a098-4982-b7c2-aec58ec30e1a")]
		internal SPList TryGetListByUrl(string url)
		{
			SPList splist = null;
			try
			{
				splist = this.GetList(url);
			}
			catch (ArgumentException)
			{
				return null;
			}
			catch (SPException)
			{
				return null;
			}
			catch (FileNotFoundException)
			{
				return null;
			}
			return splist;
		}

		// Token: 0x0600F2AE RID: 62126 RVA: 0x005EF048 File Offset: 0x005ED248
		internal SPList TryGetListByPath(SPResourcePath path)
		{
			SPList splist = null;
			try
			{
				splist = this.GetList(path);
			}
			catch (ArgumentException)
			{
				return null;
			}
			catch (SPException)
			{
				return null;
			}
			catch (FileNotFoundException)
			{
				return null;
			}
			return splist;
		}

		// Token: 0x0600F2AF RID: 62127 RVA: 0x005EF09C File Offset: 0x005ED29C
		[PoundPercentUnsafe(Message = "Use GetListItem(SPResourcePath) instead", ID = "7f123b55-8d4a-4710-a343-cddca8102b1c")]
		[ClientCallableMethod(Name = "GetListItem", OperationType = OperationType.Read)]
		public SPListItem GetListItem(string strUrl)
		{
			return this.GetListItem(strUrl, false, new string[0]);
		}

		// Token: 0x0600F2B0 RID: 62128 RVA: 0x005EF0AC File Offset: 0x005ED2AC
		[ClientCallableMethod(Name = "GetListItemUsingPath", OperationType = OperationType.Read, IsBeta = true)]
		public SPListItem GetListItem([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath path)
		{
			return this.GetListItem(path, false, new string[0]);
		}

		// Token: 0x0600F2B1 RID: 62129 RVA: 0x005EF0BC File Offset: 0x005ED2BC
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPListItem GetListItemByResourceId(string resourceId)
		{
			Guid guid;
			try
			{
				guid = SyncUtils.UniqueIdFromResourceId(resourceId);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(22640400U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetListItemByResourceId : ResourceId {0} caused a format exception.", new object[] { resourceId });
				throw;
			}
			Guid empty = Guid.Empty;
			int num = 0;
			SPResourcePath serverRelativePathFromUniqueId = this.GetServerRelativePathFromUniqueId(guid, out empty, out num);
			if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
			{
				ULS.SendTraceTag(22640401U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetListItemByResourceId : ResourceId {0} cannot be located in the site collection {1}.", new object[]
				{
					resourceId,
					this.Site.ID
				});
				throw new FileNotFoundException();
			}
			if (empty != Guid.Empty && num != 0)
			{
				this.GetListItem(empty, num, false, new string[0]);
			}
			return this.GetListItem(serverRelativePathFromUniqueId, false, new string[0]);
		}

		// Token: 0x0600F2B2 RID: 62130 RVA: 0x005EF194 File Offset: 0x005ED394
		[PoundPercentUnsafe(Message = "Use TryGetListItemByPath(SPResourcePath) instead", ID = "c164f27e-e025-4827-bf39-0de7db4f2b55")]
		internal SPListItem TryGetListItemByUrl(string url)
		{
			SPListItem splistItem = null;
			try
			{
				splistItem = this.GetListItem(url);
			}
			catch (ArgumentException)
			{
				return null;
			}
			catch (SPException)
			{
				return null;
			}
			catch (FileNotFoundException)
			{
				return null;
			}
			return splistItem;
		}

		// Token: 0x0600F2B3 RID: 62131 RVA: 0x005EF1E8 File Offset: 0x005ED3E8
		internal SPListItem TryGetListItemByPath(SPResourcePath path)
		{
			SPListItem splistItem = null;
			try
			{
				splistItem = this.GetListItem(path);
			}
			catch (ArgumentException)
			{
				return null;
			}
			catch (SPException)
			{
				return null;
			}
			catch (FileNotFoundException)
			{
				return null;
			}
			return splistItem;
		}

		// Token: 0x0600F2B4 RID: 62132 RVA: 0x005EF23C File Offset: 0x005ED43C
		[PoundPercentUnsafe(Message = "Use GetListItemFields(SPResourcePath path, params string[] fields) instead", ID = "95cb3927-1158-4015-8de6-c4ffd1ee26db")]
		public SPListItem GetListItemFields(string strUrl, params string[] fields)
		{
			if (fields == null)
			{
				throw new ArgumentNullException("fields");
			}
			return this.GetListItem(strUrl, true, fields);
		}

		// Token: 0x0600F2B5 RID: 62133 RVA: 0x005EF255 File Offset: 0x005ED455
		public SPListItem GetListItemFields(SPResourcePath path, params string[] fields)
		{
			if (fields == null)
			{
				throw new ArgumentNullException("fields");
			}
			return this.GetListItem(path, true, fields);
		}

		// Token: 0x0600F2B6 RID: 62134 RVA: 0x005EF270 File Offset: 0x005ED470
		[PoundPercentUnsafe(Message = "Use GetListItemIds(SPResourcePath path, out Guid listId, out int itemId) instead", ID = "7638dffa-2c7e-4a7b-b8f7-b6ded4df6247")]
		internal void GetListItemIds(string strUrl, out Guid listId, out int itemId)
		{
			int num = -1;
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(strUrl);
			int num2 = 59;
			object obj;
			this.GetMetadataForUrl(text, spresourcePath, num2, out listId, out itemId, out num, out obj);
		}

		// Token: 0x0600F2B7 RID: 62135 RVA: 0x005EF2A4 File Offset: 0x005ED4A4
		internal void GetListItemIds(SPResourcePath path, out Guid listId, out int itemId)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			int num = -1;
			int num2 = 59;
			object obj;
			this.GetMetadataForUrl(null, path, num2, out listId, out itemId, out num, out obj);
		}

		// Token: 0x0600F2B8 RID: 62136 RVA: 0x005EF2DC File Offset: 0x005ED4DC
		[PoundPercentUnsafe(Message = "Use GetListItem(SPResourcePath path, bool bFields, params string[] fields) instead", ID = "cdac9908-aaa8-4d8f-982c-1360ba6413f3")]
		private SPListItem GetListItem(string strUrl, bool bFields, params string[] fields)
		{
			Guid empty = Guid.Empty;
			int num = 0;
			this.GetListItemIds(strUrl, out empty, out num);
			return this.GetListItem(empty, num, bFields, fields);
		}

		// Token: 0x0600F2B9 RID: 62137 RVA: 0x005EF308 File Offset: 0x005ED508
		private SPListItem GetListItem(SPResourcePath path, bool bFields, params string[] fields)
		{
			Guid empty = Guid.Empty;
			int num = 0;
			this.GetListItemIds(path, out empty, out num);
			return this.GetListItem(empty, num, bFields, fields);
		}

		// Token: 0x0600F2BA RID: 62138 RVA: 0x005EF334 File Offset: 0x005ED534
		private SPListItem GetListItem(Guid listId, int itemId, bool bFields, params string[] fields)
		{
			if (itemId != 0)
			{
				SPList splist = this.Lists[listId];
				SPListItem splistItem;
				if (bFields)
				{
					splistItem = splist.GetItemByIdSelectedFields(itemId, fields);
				}
				else
				{
					splistItem = splist.GetItemById(itemId);
				}
				return splistItem;
			}
			return null;
		}

		// Token: 0x0600F2BB RID: 62139 RVA: 0x005EF36C File Offset: 0x005ED56C
		[PoundPercentUnsafe(Message = "Use GetItem(SPResourcePath strUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields) instead", ID = "048e464b-691f-4f51-9b05-809ce40d6a7f")]
		internal SPListItem GetItem(string strUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields)
		{
			string webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(strUrl);
			return this.GetItemCore(SPResourcePath.FromDecodedUrlUnsafe(webRelativeUrlFromUrl, false), bFile, cacheRowsetAndId, bDatesInUtc, fields);
		}

		// Token: 0x0600F2BC RID: 62140 RVA: 0x005EF394 File Offset: 0x005ED594
		internal SPListItem GetItem(SPResourcePath strUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields)
		{
			SPResourcePath webRelativeUrlFromUrl = this.GetWebRelativeUrlFromUrl(strUrl, true, false);
			return this.GetItemCore(webRelativeUrlFromUrl, bFile, cacheRowsetAndId, bDatesInUtc, fields);
		}

		// Token: 0x0600F2BD RID: 62141 RVA: 0x005EF3B8 File Offset: 0x005ED5B8
		internal SPListItem GetItemCore(SPResourcePath strWebRelativeUrl, bool bFile, bool cacheRowsetAndId, bool bDatesInUtc, params string[] fields)
		{
			string text = null;
			string containingList = this.Request.GetContainingList(this.Url, SPResourcePath.ToStorePath(strWebRelativeUrl), bFile, false);
			if (string.IsNullOrEmpty(containingList))
			{
				throw new SPException(SPResource.GetString("NotInList", new object[0]));
			}
			Guid guid = new Guid(containingList);
			SPList splist = this.Lists[guid];
			if (splist.HasExternalDataSource)
			{
				return null;
			}
			if (fields != null && fields.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text2 in fields)
				{
					if (text2 != null)
					{
						stringBuilder.Append("<FieldRef Name=\"" + text2 + "\"/>");
					}
				}
				foreach (object obj in splist.Fields)
				{
					SPField spfield = (SPField)obj;
					bool flag = false;
					foreach (string text3 in fields)
					{
						if (text3 == spfield.InternalName)
						{
							flag = true;
							break;
						}
					}
					if (!flag && spfield.MustFetchByDefault)
					{
						stringBuilder.Append("<FieldRef Name=\"");
						stringBuilder.Append(spfield.InternalName);
						stringBuilder.Append("\"/>");
					}
				}
				text = stringBuilder.ToString();
			}
			SPResourcePath spresourcePath;
			SPResourcePath spresourcePath2;
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(this.GetServerRelativeUrlFromUrl(strWebRelativeUrl, true, false), out spresourcePath, out spresourcePath2);
			string text4 = HttpUtility.HtmlEncode(SPResourcePath.GetDecodedUrlOrDefault(spresourcePath));
			string text5 = HttpUtility.HtmlEncode(SPResourcePath.GetDecodedUrlOrDefault(spresourcePath2));
			SPListItemCollection items = splist.GetItems(new SPQuery
			{
				Query = string.Concat(new string[] { "<Where><And><Eq><FieldRef Name=\"FileLeafRef\"/><Value Type=\"Text\">", text5, "</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">", text4, "</Value></Eq></And></Where>" }),
				ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"",
				MeetingInstanceId = -2,
				CacheRowsetAndId = cacheRowsetAndId,
				QueryOpt = (SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.FileRef),
				RowLimit = 1U,
				ViewFields = text,
				DatesInUtc = bDatesInUtc
			});
			if (items.Count == 0)
			{
				return null;
			}
			return items[0];
		}

		// Token: 0x0600F2BE RID: 62142 RVA: 0x005EF608 File Offset: 0x005ED808
		internal void GetFileAndFolderProperties(SPResourcePath startUrl, ref object[,] files, ref object[,] folders, ref uint dwNumberOfFiles, ref uint dwNumberOfFolders)
		{
			object obj = null;
			object obj2 = null;
			int num = 0;
			this.Request.GetFileAndFolderProperties(SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(startUrl), this.m_ListDocsFlags, false, out num, out obj, out obj2, out dwNumberOfFiles, out dwNumberOfFolders);
			files = (object[,])obj;
			folders = (object[,])obj2;
		}

		// Token: 0x0600F2BF RID: 62143 RVA: 0x005EF658 File Offset: 0x005ED858
		internal object GetFileOrFolderProperties(SPResourcePath path, ListDocsFlags listDocsFlags, bool throwException, out SPBasePermissions permMask)
		{
			int num;
			object obj;
			object obj2;
			uint num2;
			uint num3;
			this.Request.GetFileAndFolderProperties(SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(path), listDocsFlags | this.m_ListDocsFlags | ListDocsFlags.ListDocsFlags_Single, throwException, out num, out obj, out obj2, out num2, out num3);
			if (!throwException && num < 0)
			{
				permMask = SPBasePermissions.EmptyMask;
				return null;
			}
			object obj3 = ((num3 == 0U) ? obj : obj2);
			object[,] array = (object[,])obj3;
			if (array[2, 0] != null)
			{
				permMask = (SPBasePermissions)array[2, 0];
			}
			else
			{
				permMask = SPBasePermissions.EmptyMask;
			}
			return array[1, 0];
		}

		// Token: 0x0600F2C0 RID: 62144 RVA: 0x005EF6E8 File Offset: 0x005ED8E8
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null")]
		[ClientCallableMethod(Name = "GetEntity")]
		[ClientCallableExceptionConstraint(FixedId = "metadataobjectnotfound", ErrorType = typeof(MetadataObjectNotFoundException), Condition = "Entity with the given parameters cannot be found")]
		internal Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Entity GetEntity_Client(string @namespace, string name)
		{
			IEntity entity = null;
			try
			{
				IMetadataCatalog metadataCatalog = BdcClientUtil.GetMetadataCatalog(this.Site);
				if (metadataCatalog == null)
				{
					ULS.SendTraceTag(83461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrieve the metadata catalog for the site collection at Url \"{0}\"", new object[] { this.Site.Url });
					throw new InvalidOperationException(SPResource.GetString("NoBdc", new object[0]));
				}
				entity = BdcClientUtil.GetEntity(metadataCatalog, @namespace, name);
			}
			catch (Exception ex)
			{
				BdcClientUtil.LogBcsErrorToUsageProvider(this, ex.Message);
				throw;
			}
			return new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Entity(entity);
		}

		// Token: 0x0600F2C1 RID: 62145 RVA: 0x005EF77C File Offset: 0x005ED97C
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "invalidoperationexception", ErrorType = typeof(InvalidOperationException), Condition = "App with given id is not installed on the web or the app does not have an app web.")]
		internal SPAppBdcCatalog GetAppBdcCatalogForAppInstance([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] Guid appInstanceId)
		{
			if (appInstanceId == Guid.Empty)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1581888U, ULSCat.msoulscat_WSS_General, "appInstanceId", typeof(ArgumentException));
			}
			return new SPAppBdcCatalog(this, appInstanceId);
		}

		// Token: 0x0600F2C2 RID: 62146 RVA: 0x005EF7C0 File Offset: 0x005ED9C0
		[ClientCallableMethod]
		internal SPAppBdcCatalog GetAppBdcCatalog()
		{
			return new SPAppBdcCatalog(this);
		}

		// Token: 0x0600F2C3 RID: 62147 RVA: 0x005EF7D8 File Offset: 0x005ED9D8
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		internal SPWebCollection GetSubwebsForCurrentUser(SPSubwebQuery query)
		{
			int num = -1;
			short num2 = -1;
			if (query != null)
			{
				num = query.WebTemplateFilter;
				num2 = (short)query.ConfigurationFilter;
			}
			return this.GetSubwebsForCurrentUser(num, num2);
		}

		// Token: 0x0600F2C4 RID: 62148 RVA: 0x005EF803 File Offset: 0x005EDA03
		public SPWebCollection GetSubwebsForCurrentUser()
		{
			return this.GetSubwebsForCurrentUser(-1, -1);
		}

		// Token: 0x0600F2C5 RID: 62149 RVA: 0x005EF80D File Offset: 0x005EDA0D
		public SPWebCollection GetSubwebsForCurrentUser(int nWebTemplateFilter)
		{
			return this.GetSubwebsForCurrentUser(nWebTemplateFilter, -1);
		}

		// Token: 0x0600F2C6 RID: 62150 RVA: 0x005EF817 File Offset: 0x005EDA17
		public SPWebCollection GetSubwebsForCurrentUser(int nWebTemplateFilter, short nConfigurationFilter)
		{
			return this.GetSubwebsFiltered(SPBasePermissions.ViewPages, SPBasePermissions.ViewPages, nWebTemplateFilter, nConfigurationFilter, SPMeeting.MeetingCountFilter.None);
		}

		// Token: 0x0600F2C7 RID: 62151 RVA: 0x005EF830 File Offset: 0x005EDA30
		[ClientCallableMethod(Name = "GetSubwebsFilteredForCurrentUser", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPWebInformationCollection GetSubwebsForCurrentUser_Rest(int nWebTemplateFilter, short nConfigurationFilter)
		{
			SPWebCollection subwebsForCurrentUser = this.GetSubwebsForCurrentUser(nWebTemplateFilter, nConfigurationFilter);
			SPWebInformationCollection spwebInformationCollection = new SPWebInformationCollection(subwebsForCurrentUser);
			foreach (object obj in subwebsForCurrentUser)
			{
				SPWeb spweb = (SPWeb)obj;
				using (spweb)
				{
					DateTime? dateTime = null;
					if (!SPKillSwitch.IsActivated(SPWeb.WebInformationLastUserModifiedDateKillSwitchId, "5/11/2017", "Include last item user modified date with GetSubwebsFilteredForCurrentUser"))
					{
						dateTime = new DateTime?(spweb.LastItemUserModifiedDate);
					}
					SPWebInformation spwebInformation = new SPWebInformation(spweb.Created, spweb.Description, spweb.ID, spweb.Language, spweb.LastItemModifiedDate, spweb.Title, spweb.WebTemplateId, spweb.ServerRelativeUrl, spweb.WebTemplate, spweb.Configuration, dateTime);
					spwebInformationCollection.Add(spwebInformation);
				}
			}
			return spwebInformationCollection;
		}

		// Token: 0x0600F2C8 RID: 62152 RVA: 0x005EF930 File Offset: 0x005EDB30
		internal SPWebCollection GetSubwebsFiltered(SPBasePermissions permissionMaskFilterForUnique, SPBasePermissions permissionMaskFilterForInherited, int nWebTemplateFilter, short nConfigurationFilter, SPMeeting.MeetingCountFilter meetingCountFilter)
		{
			return new SPWebCollection(new SPWeb.SPWebCollectionProvider(this, permissionMaskFilterForUnique, permissionMaskFilterForInherited, nWebTemplateFilter, nConfigurationFilter, meetingCountFilter), this.ID);
		}

		// Token: 0x0600F2C9 RID: 62153 RVA: 0x005EF94A File Offset: 0x005EDB4A
		[ClientCallable]
		internal Stream GetOnePageContextAsStream()
		{
			return Microsoft.SharePoint.WebControls.ModuleLink.GetOnePageContextAsStream();
		}

		// Token: 0x0600F2CA RID: 62154 RVA: 0x005EF954 File Offset: 0x005EDB54
		internal SPWebPartCollectionInitialState GetWebPartManagerInternalInitialState(Uri pageUrl, int pageVersion, PageView requestedView, bool forRender, bool includeHidden, out long bytes)
		{
			bytes = 0L;
			SPWebPartCollectionInitialState spwebPartCollectionInitialState = null;
			SPResourcePath spresourcePath = null;
			string text = null;
			byte b = 1;
			bool flag;
			SPResourcePath spresourcePath2;
			Guid guid;
			Guid guid2;
			uint num;
			string text2;
			object obj;
			uint num2;
			object obj2;
			object obj3;
			bool flag2;
			Guid guid3;
			bool flag3;
			string webPartPageContent = this.GetWebPartPageContent(pageUrl, pageVersion, requestedView, null, forRender, includeHidden, false, false, out flag, out spresourcePath2, out guid, out bytes, out guid2, out num, out text2, out b, out obj, out num2, out obj2, out spwebPartCollectionInitialState, out obj3, out spresourcePath, out text, out flag2, out guid3, out flag3, false);
			if (webPartPageContent != null && spwebPartCollectionInitialState != null)
			{
				if (obj3 != null)
				{
					string text3 = null;
					if (flag2)
					{
						text3 = guid3.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					}
					this.MeetingInformation.SetMultipleMeetingDoclibRootFolders((object[,])obj3, text3);
				}
				this.m_Site.ServerRelativeUrlInternal = spresourcePath2;
				this.m_Site.SiteId = guid;
				if (HttpContext.Current != null)
				{
					Microsoft.SharePoint.WebPartPages.Utility.SetThreadCulture(this);
				}
			}
			else
			{
				spwebPartCollectionInitialState = null;
			}
			return spwebPartCollectionInitialState;
		}

		// Token: 0x0600F2CB RID: 62155 RVA: 0x005EFA14 File Offset: 0x005EDC14
		internal SPWebPartManager GetWebPartManagerInternal(Uri pageUrl, int pageVersion, PageView requestedView, bool forRender, bool includeHidden, out long bytes)
		{
			SPWebPartManager spwebPartManager = null;
			SPWebPartCollectionInitialState webPartManagerInternalInitialState = this.GetWebPartManagerInternalInitialState(pageUrl, pageVersion, requestedView, forRender, includeHidden, out bytes);
			if (webPartManagerInternalInitialState != null)
			{
				spwebPartManager = new SPWebPartManager(webPartManagerInternalInitialState);
			}
			if (spwebPartManager == null)
			{
				string @string = SPResource.GetString("FileNotFoundExceptionMessage", new object[] { pageUrl.ToString() });
				throw new FileNotFoundException(@string);
			}
			return spwebPartManager;
		}

		// Token: 0x0600F2CC RID: 62156 RVA: 0x005EFA64 File Offset: 0x005EDC64
		private string GetCurrentFolderUrlFromContext(HttpContext context)
		{
			string text = null;
			if (context != null)
			{
				text = SPContext.GetRootFolderUrlFromContext(context);
				if (text != null && text.StartsWith("/"))
				{
					text = SPHttpUtility.UrlPathDecode(text.Substring(1), false);
				}
				else
				{
					text = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x0600F2CD RID: 62157 RVA: 0x005EFAA4 File Offset: 0x005EDCA4
		internal void ExecuteVisualUpgrade()
		{
			bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
			this.AllowUnsafeUpdates = true;
			this.SetUIVersion(15, true);
			this.Update();
			this.AllowUnsafeUpdates = allowUnsafeUpdates;
		}

		// Token: 0x0600F2CE RID: 62158 RVA: 0x005EFAD8 File Offset: 0x005EDCD8
		internal string GetWebPartPageContent(Uri pageUrl, int pageVersion, PageView requestedView, HttpContext context, bool forRender, bool includeHidden, bool mainFileRequest, bool fetchDependencyInformation, out bool ghostedPage, out SPResourcePath siteRoot, out Guid siteId, out long bytes, out Guid docId, out uint docVersion, out string timeLastModified, out byte level, out object buildDependencySetData, out uint dependencyCount, out object buildDependencies, out SPWebPartCollectionInitialState initialState, out object oMultipleMeetingDoclibRootFolders, out SPResourcePath redirectPath, out string redirectParams, out bool ObjectIsList, out Guid listId, out bool isSafeForBuildProvider, bool allowCompleteRequest = false)
		{
			string text9;
			using (new SPMonitoredScope("GetWebPartPageContent", 250U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(1)
			}))
			{
				Guid empty = Guid.Empty;
				bool flag = false;
				ghostedPage = false;
				siteRoot = null;
				StorePath storePath = default(StorePath);
				siteId = Guid.Empty;
				bytes = 0L;
				initialState = null;
				docId = Guid.Empty;
				docVersion = 0U;
				timeLastModified = null;
				oMultipleMeetingDoclibRootFolders = null;
				redirectPath = null;
				StorePath storePath2 = default(StorePath);
				redirectParams = null;
				ObjectIsList = false;
				listId = Guid.Empty;
				long num = 0L;
				level = 1;
				buildDependencySetData = null;
				dependencyCount = 0U;
				buildDependencies = null;
				isSafeForBuildProvider = true;
				if (mainFileRequest && pageVersion == 0 && context != null)
				{
					int? value = SPRequestParameterUtility.GetValue<int?>(context.Request, "PageVersion");
					if (value != null)
					{
						pageVersion = value.Value;
					}
				}
				OpenBinaryFlags openBinaryFlags = OpenBinaryFlags.OpenBinaryFlags_None;
				if (context != null && context.Request != null)
				{
					string text = context.Request.Headers["x-minimizeprocessing"];
					if (!string.IsNullOrEmpty(text) && text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
					{
						openBinaryFlags |= OpenBinaryFlags.OpenBinaryFlags_MinimizeProcessing;
					}
				}
				PageView pageView = requestedView;
				if (pageView == PageView.Default)
				{
					pageView = SPWeb.PageViewFromUri(pageUrl, context);
				}
				string text2 = pageUrl.ToString();
				string text3 = text2;
				try
				{
					text3 = pageUrl.LocalPath;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9175053U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Unable to get Uri.LocalPath from \"{0}\". (Exception: {1})", new object[]
					{
						text2,
						ex.ToString()
					});
				}
				string text4 = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text2, false);
				string text5 = SPHttpUtility.UrlPathDecode(text4, true);
				SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text5);
				bool flag2;
				bool flag3;
				bool flag4;
				bool flag5;
				bool flag6;
				string text6;
				uint num2;
				object obj;
				uint num3;
				ulong num4;
				string text7;
				string text8;
				try
				{
					bool flag7;
					using (SPMonitoredScope spmonitoredScope2 = new SPMonitoredScope("GetFileAndMetaInfo", 100U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(1)
					}))
					{
						this.Request.GetFileAndMetaInfo(text2, SPResourcePath.ToStorePath(spresourcePath), (byte)((pageView == PageView.Default) ? PageView.Personal : pageView), 0, fetchDependencyInformation ? 1 : 0, this.GetCurrentFolderUrlFromContext(context), pageVersion, mainFileRequest ? 1 : 0, openBinaryFlags, out flag2, out flag3, out flag4, out ghostedPage, out flag5, out flag6, out storePath, out siteId, out docVersion, out timeLastModified, out text6, out num2, out obj, out oMultipleMeetingDoclibRootFolders, out storePath2, out redirectParams, out ObjectIsList, out listId, out num3, out num, out flag7, out docId, out level, out num4, out buildDependencySetData, out dependencyCount, out buildDependencies, out text7, out text8, out empty, out flag);
						if (mainFileRequest)
						{
							SPFileLevelMonitor monitorRecursive = spmonitoredScope2.GetMonitorRecursive<SPFileLevelMonitor>();
							if (monitorRecursive != null)
							{
								monitorRecursive.Level = (SPFileLevel)level;
							}
						}
					}
					if (flag7)
					{
						if (ObjectIsList)
						{
							SPSecurity.SetListInHttpContext(context, listId.ToString("B").ToUpper(CultureInfo.InvariantCulture));
						}
						SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), allowCompleteRequest);
						return null;
					}
				}
				catch (FileNotFoundException)
				{
					return null;
				}
				finally
				{
					siteRoot = SPResourcePath.FromDecodedUrl(storePath.strPath);
					redirectPath = SPResourcePath.FromDecodedUrl(storePath2.strPath);
				}
				isSafeForBuildProvider = this.IsSafeForBuildProvider(text3, flag);
				if (text7 != null && text7.Length > 0)
				{
					this.m_strCtoFolderUrl = "/" + text7;
					this.m_strContentTypeOrder = text8;
				}
				if (null != redirectPath)
				{
					text9 = null;
				}
				else
				{
					bytes = (long)text6.Length;
					if (context != null)
					{
						if (!this.m_bInited && !this.m_bPublicPropertiesInited && (listId == Guid.Empty || (num & 33554432L) == 0L))
						{
							this.InitWeb();
						}
						if (mainFileRequest)
						{
							SPContext spcontext = SPContext.Current;
							if (spcontext != null)
							{
								SPContextPageInfo spcontextPageInfo = new SPContextPageInfo();
								spcontextPageInfo.ItemId = (int)num3;
								if (num3 > 0U)
								{
									spcontextPageInfo.BasePermissions = new SPBasePermissions?((SPBasePermissions)num4);
								}
								spcontextPageInfo.ListId = listId;
								spcontextPageInfo.IsWebWelcomePage = flag6;
								spcontextPageInfo.GhostedPage = ghostedPage;
								spcontextPageInfo.ListFlags = num;
								spcontextPageInfo.DocScopeId = empty;
								spcontextPageInfo.DocId = docId;
								spcontext.PageItemId = (int)num3;
								spcontext.ContextPageInfo = spcontextPageInfo;
								if ((num & (long)((ulong)(-2147483648))) != 0L)
								{
									spcontext.ForceUpdateViews = true;
								}
								if (this.Site.WebApplication.RenderingFromMetainfoEnabled && this.ParsePageContentForFieldValues(text6))
								{
									SPWeb.AddAdditionalPageItem("FSObjType", "0");
									SPWeb.AddAdditionalPageItem("ID", num3.ToString(CultureInfo.InvariantCulture));
									SPWeb.AddAdditionalPageItem("FileRef", context.Request.Url.LocalPath);
									SPWeb.AddAdditionalPageItem("PermMask", "0x" + num4.ToString("x", CultureInfo.InvariantCulture));
									SPDemotedFieldKey spdemotedFieldKey = new SPDemotedFieldKey("ContentTypeId");
									if (spcontext.ItemFromPage.ContainsKey(spdemotedFieldKey))
									{
										SPWeb.AddAdditionalPageItem("ContentType", spcontext.ContentTypeInternal(((SPContentTypeId)spcontext.ItemFromPage[spdemotedFieldKey]).ToString()).Name);
									}
									try
									{
										string text10;
										string text11;
										Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(context.Request.Url, out text10, out text11);
										SPWeb.AddAdditionalPageItem("FileLeafRef", text11);
									}
									catch
									{
										ULS.SendTraceTag(1702179950U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Error populating FileLeafRef field: pageContent = \"{0}\"", new object[] { text6 });
									}
									try
									{
										string text12;
										if (VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.WexPageTitleCalculationFromDecodedUrl))
										{
											text12 = global::System.IO.Path.GetFileNameWithoutExtension(SPHttpUtility.UrlPathDecode(context.Request.Url.GetLeftPart(UriPartial.Path), true));
										}
										else
										{
											text12 = global::System.IO.Path.GetFileNameWithoutExtension(context.Request.Url.ToString());
										}
										SPWeb.AddAdditionalPageItem("BaseName", text12);
									}
									catch
									{
										ULS.SendTraceTag(1702179951U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Error populating BaseName field: pageContent = \"{0}\"", new object[] { text6 });
									}
								}
							}
						}
						SPAppRequestContext.SetResolvedHostHeaderAppIdentifierIfNecessary(this.m_Site, this.Request, text2);
					}
					DefaultViewOptions defaultViewOptions = (flag5 ? DefaultViewOptions.Personal : DefaultViewOptions.Shared);
					initialState = new SPWebPartCollectionInitialState(this, pageUrl, requestedView, defaultViewOptions, flag2, flag3, flag4, (int)num2, (object[,])obj, includeHidden, forRender, context);
					text9 = text6;
				}
			}
			return text9;
		}

		// Token: 0x0600F2CF RID: 62159 RVA: 0x005F0178 File Offset: 0x005EE378
		internal bool IsSafeForBuildProvider(string pageLocalPath, bool noExecute)
		{
			bool flag = true;
			string extension = global::System.IO.Path.GetExtension(pageLocalPath);
			SPWebApplication webApplication = this.Site.WebApplication;
			SPFileExtensionsCollection internalBlockedAspNetExtensions = webApplication.InternalBlockedAspNetExtensions;
			if (internalBlockedAspNetExtensions.ContainExtension(extension))
			{
				flag = false;
			}
			if (webApplication.InternalWebFileExtensions.ContainExtension(extension))
			{
				if (noExecute)
				{
					ULS.SendTraceTag(17831111U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Identified poisoned web file download. [Extension:{0}]", new object[] { extension });
				}
				flag = flag && !noExecute;
			}
			return flag;
		}

		// Token: 0x0600F2D0 RID: 62160 RVA: 0x005F01F0 File Offset: 0x005EE3F0
		private static void AddAdditionalPageItem(string strKey, object objValue)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return;
			}
			SPDemotedFieldKey spdemotedFieldKey = new SPDemotedFieldKey(strKey);
			SPWeb.AddToItemFromPage(string.Empty, spdemotedFieldKey, objValue, true);
			if (!spcontext.CTFieldRefs.Contains(spdemotedFieldKey))
			{
				spcontext.CTFieldRefs.Add(spdemotedFieldKey);
			}
			ULS.SendTraceTag(1731359350U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "Append Additional field [{0}] with value {1}:", new object[] { strKey, objValue });
		}

		// Token: 0x0600F2D1 RID: 62161 RVA: 0x005F025C File Offset: 0x005EE45C
		private static void AddToItemFromPage(string pageContent, SPDemotedFieldKey key, object objValue)
		{
			SPWeb.AddToItemFromPage(pageContent, key, objValue, false);
		}

		// Token: 0x0600F2D2 RID: 62162 RVA: 0x005F0268 File Offset: 0x005EE468
		private static void AddToItemFromPage(string pageContent, SPDemotedFieldKey decodedKey, object objValue, bool overwrite)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return;
			}
			if (spcontext.ItemFromPage.ContainsKey(decodedKey))
			{
				if (overwrite)
				{
					spcontext.ItemFromPage[decodedKey] = objValue;
					return;
				}
				if (!(objValue is string))
				{
					ULS.SendTraceTag(1702179953U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Duplicate field [{0}]: pageContent = \"{1}\"", new object[]
					{
						decodedKey.ToString(),
						pageContent
					});
					return;
				}
				if (spcontext.ItemFromPage[decodedKey] != objValue)
				{
					ULS.SendTraceTag(1702179952U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Duplicate field [{0}] with different values: old=[{1}], new=[{2}], pageContent = \"{3}\"", new object[]
					{
						decodedKey.ToString(),
						spcontext.ItemFromPage[decodedKey],
						objValue,
						pageContent
					});
					return;
				}
			}
			else
			{
				spcontext.ItemFromPage.Add(decodedKey, objValue);
			}
		}

		// Token: 0x0600F2D3 RID: 62163 RVA: 0x005F0330 File Offset: 0x005EE530
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPLimitedWebPartManager GetLimitedWebPartManager(string fullOrRelativeUrl, PersonalizationScope scope)
		{
			if (string.IsNullOrEmpty(fullOrRelativeUrl))
			{
				if (fullOrRelativeUrl == null)
				{
					throw new ArgumentNullException("fullOrRelativeUrl");
				}
				throw new ArgumentException("fullOrRelativeUrl");
			}
			else
			{
				if (PersonalizationScope.Shared != scope && scope != PersonalizationScope.User)
				{
					throw new ArgumentException("scope");
				}
				Uri fullUrlFromUrl = this.GetFullUrlFromUrl(fullOrRelativeUrl);
				return this.GetLimitedWebPartManagerInternal(fullUrlFromUrl, (scope == PersonalizationScope.User) ? PageView.Personal : PageView.Shared, false, true);
			}
		}

		// Token: 0x0600F2D4 RID: 62164 RVA: 0x005F038C File Offset: 0x005EE58C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPLimitedWebPartManager GetLimitedWebPartManager(SPResourcePath fullOrRelativePath, PersonalizationScope scope)
		{
			if (SPResourcePath.IsNullOrEmpty(fullOrRelativePath))
			{
				if (null == fullOrRelativePath)
				{
					throw new ArgumentNullException("fullOrRelativePath");
				}
				throw new ArgumentException("fullOrRelativePath");
			}
			else
			{
				if (PersonalizationScope.Shared != scope && scope != PersonalizationScope.User)
				{
					throw new ArgumentException("scope");
				}
				Uri fullUrlFromUrl = this.GetFullUrlFromUrl(fullOrRelativePath, true, false);
				return this.GetLimitedWebPartManagerInternal(fullUrlFromUrl, (scope == PersonalizationScope.User) ? PageView.Personal : PageView.Shared, false, true);
			}
		}

		// Token: 0x0600F2D5 RID: 62165 RVA: 0x005F03F0 File Offset: 0x005EE5F0
		internal SPLimitedWebPartManager GetLimitedWebPartManagerInternal(Uri pageUrl, PersonalizationScope scope, object[,] webPartData, object[,] connectionData, IServerDocumentDesigner documentDesigner, IntPtr pWebPartUpdater)
		{
			if (null == pageUrl)
			{
				throw new ArgumentNullException("pageUrl");
			}
			if (!pageUrl.IsAbsoluteUri)
			{
				throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "pageUrl");
			}
			string text = pageUrl.ToString();
			this.EnsureAspx(this.GetWebRelativeUrlFromUrl(text, false, true));
			SPWebPartCollectionInitialState spwebPartCollectionInitialState = new SPWebPartCollectionInitialState(this, pageUrl, (scope == PersonalizationScope.Shared) ? PageView.Shared : PageView.Personal, webPartData, connectionData, documentDesigner, pWebPartUpdater, false, HttpContext.Current);
			SPWebPartManager spwebPartManager = new SPWebPartManager(spwebPartCollectionInitialState);
			return spwebPartManager.LimitedWebPartManager;
		}

		// Token: 0x0600F2D6 RID: 62166 RVA: 0x005F046E File Offset: 0x005EE66E
		internal SPLimitedWebPartManager GetLimitedWebPartManagerInternal(Uri pageUrl, PageView requestedView, bool forRender, bool includeHidden)
		{
			return this.GetLimitedWebPartManagerInternal(pageUrl, 0, requestedView, forRender, includeHidden);
		}

		// Token: 0x0600F2D7 RID: 62167 RVA: 0x005F047C File Offset: 0x005EE67C
		internal SPLimitedWebPartManager GetLimitedWebPartManagerInternal(Uri pageUrl, int pageVersion, PageView requestedView, bool forRender, bool includeHidden)
		{
			if (null == pageUrl)
			{
				throw new ArgumentNullException("pageUrl");
			}
			if (!pageUrl.IsAbsoluteUri)
			{
				throw new ArgumentException(WebPartPageResource.GetString("AbsoluteUriRequired"), "pageUrl");
			}
			this.EnsureAspx(this.GetWebRelativeUrlFromUrl(pageUrl.ToString(), false, true));
			SPWeb spweb = this.Site.OpenWeb();
			spweb.IsOwnedByWebPartManager = true;
			SPWebPartManager spwebPartManager = null;
			try
			{
				if (this.AllowUnsafeUpdates)
				{
					spweb.AllowUnsafeUpdates = this.AllowUnsafeUpdates;
				}
				long num;
				spwebPartManager = spweb.GetWebPartManagerInternal(pageUrl, pageVersion, requestedView, forRender, includeHidden, out num);
			}
			catch
			{
				spweb.Dispose();
				throw;
			}
			if (spwebPartManager != null)
			{
				return spwebPartManager.LimitedWebPartManager;
			}
			return null;
		}

		// Token: 0x0600F2D8 RID: 62168 RVA: 0x005F0530 File Offset: 0x005EE730
		[Obsolete("Use SPWeb.GetLimitedWebPartManager instead.")]
		public SPWebPartCollection GetWebPartCollection(string fullOrRelativeUrl, Storage storage)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(926246709U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Obsolete API SPWeb.GetWebPartCollection is being called by {0}.\nUse of this API should be eliminated over time to ensure a smooth upgrade to future versions of  Microsoft SharePoint Foundation that no longer support this API.", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1) }) });
			}
			SPWebPartCollection spwebPartCollection = null;
			if (Storage.Personal != storage && Storage.Shared != storage)
			{
				throw new ArgumentException(WebPartPageResource.GetString("InvalidStorage"));
			}
			Uri fullUrlFromUrl = this.GetFullUrlFromUrl(fullOrRelativeUrl);
			try
			{
				SPLimitedWebPartManager limitedWebPartManagerInternal = this.GetLimitedWebPartManagerInternal(fullUrlFromUrl, (Storage.Shared == storage) ? PageView.Shared : PageView.Personal, false, true);
				spwebPartCollection = limitedWebPartManagerInternal.WebPartManager.SPWebParts;
			}
			catch (FileNotFoundException)
			{
				spwebPartCollection = null;
			}
			return spwebPartCollection;
		}

		// Token: 0x0600F2D9 RID: 62169 RVA: 0x005F05E8 File Offset: 0x005EE7E8
		internal void EnsureAspx(string relativeUrl)
		{
			this.EnsureAspx(relativeUrl, false);
		}

		// Token: 0x0600F2DA RID: 62170 RVA: 0x005F05F4 File Offset: 0x005EE7F4
		internal void EnsureAspx(string relativeUrl, bool allowMasterPage)
		{
			if (relativeUrl == null)
			{
				throw new ArgumentNullException();
			}
			string text = global::System.IO.Path.GetExtension(relativeUrl);
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(1);
			}
			if (text == null || text.Length == 0 || (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "aspx") && (!allowMasterPage || (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "master") && !Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, "ascx")))))
			{
				throw new SPException(WebPartPageResource.GetString("InvalidUrlArgument"));
			}
		}

		// Token: 0x0600F2DB RID: 62171 RVA: 0x005F0668 File Offset: 0x005EE868
		internal static PageView PageViewFromUri(Uri uri, HttpContext context)
		{
			PageView pageView = PageView.Default;
			if (uri != null)
			{
				string query = uri.Query;
				int num = query.ToUpper(CultureInfo.InvariantCulture).IndexOf("?PAGEVIEW=");
				if (num == -1)
				{
					num = query.ToUpper(CultureInfo.InvariantCulture).IndexOf("&PAGEVIEW=");
				}
				if (num != -1)
				{
					num += 10;
					int num2 = query.IndexOf('&', num);
					string text;
					if (num2 != -1)
					{
						text = query.Substring(num, num2 - num);
					}
					else
					{
						text = query.Substring(num);
					}
					if (text.ToUpper(CultureInfo.InvariantCulture) == "PERSONAL")
					{
						pageView = PageView.Personal;
					}
					else if (text.ToUpper(CultureInfo.InvariantCulture) == "SHARED")
					{
						pageView = PageView.Shared;
					}
				}
				if (pageView == PageView.Default && context != null && SPRequestParameterUtility.HasParameter(context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form))
				{
					if (SPRequestParameterUtility.GetValue<string>(context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form) == "true")
					{
						pageView = PageView.Shared;
					}
					else if (SPRequestParameterUtility.GetValue<string>(context.Request, SPWebPartManager._sharedFieldName, SPRequestParameterSource.Form) == "false")
					{
						pageView = PageView.Personal;
					}
				}
			}
			return pageView;
		}

		// Token: 0x0600F2DC RID: 62172 RVA: 0x005F077C File Offset: 0x005EE97C
		public string ProcessBatchData(string strBatchData)
		{
			string text;
			using (SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer())
			{
				using (SPXmlTextWriter spxmlTextWriter = new SPXmlTextWriter(spchunkedStringBuffer))
				{
					this.ProcessBatchData(spxmlTextWriter, strBatchData);
					spxmlTextWriter.Flush();
				}
				text = spchunkedStringBuffer.ToString();
			}
			return text;
		}

		// Token: 0x0600F2DD RID: 62173 RVA: 0x005F07E0 File Offset: 0x005EE9E0
		internal void ProcessBatchData(XmlTextWriter w, string strBatchData)
		{
			if (SPMeeting.IsMeetingWorkspaceWeb(this))
			{
				this.MeetingInformation.InitInstanceInfo();
			}
			SPXmlStringCallback spxmlStringCallback = new SPXmlStringCallback(w);
			this.Request.ProcessBatchData(this.Url, strBatchData, spxmlStringCallback);
		}

		// Token: 0x0600F2DE RID: 62174 RVA: 0x005F081A File Offset: 0x005EEA1A
		public SPListCollection GetListsOfType(SPBaseType baseType)
		{
			return new SPListCollection(this, baseType);
		}

		// Token: 0x0600F2DF RID: 62175 RVA: 0x005F0823 File Offset: 0x005EEA23
		internal SPListCollection GetListsOfType(SPBaseType baseType, SPBaseType baseTypeAlt, bool bGetRecycleBinCount)
		{
			return new SPListCollection(this, baseType, baseTypeAlt, bGetRecycleBinCount);
		}

		// Token: 0x0600F2E0 RID: 62176 RVA: 0x005F082E File Offset: 0x005EEA2E
		public SPListCollection GetListsOfTemplate(SPListTemplateType templateType)
		{
			return new SPListCollection(this, templateType);
		}

		// Token: 0x0600F2E1 RID: 62177 RVA: 0x005F0838 File Offset: 0x005EEA38
		public SPWebTemplateCollection GetAvailableCrossLanguageWebTemplates()
		{
			ArrayList arrayList = new ArrayList();
			if (!this.AllWebTemplatesAllowed)
			{
				XmlNode availableWebTemplateRootXmlNode = this.GetAvailableWebTemplateRootXmlNode();
				XmlNode lcidXmlNode = SPWeb.GetLcidXmlNode(availableWebTemplateRootXmlNode, "all");
				if (lcidXmlNode != null)
				{
					Hashtable hashtable = new Hashtable();
					uint num = this.Language;
					bool flag = false;
					try
					{
						SPWebTemplateCollection webTemplates = this.Site.GetWebTemplates(num);
						flag = this.FindAvailableWebTemplates(lcidXmlNode, "all", webTemplates, hashtable, arrayList);
					}
					catch (SPException)
					{
					}
					if (!flag)
					{
						SPLanguageCollection installedLanguages = this.RegionalSettings.InstalledLanguages;
						foreach (object obj in installedLanguages)
						{
							SPLanguage splanguage = (SPLanguage)obj;
							num = (uint)splanguage.LCID;
							SPWebTemplateCollection webTemplates2 = this.Site.GetWebTemplates(num);
							if (this.FindAvailableWebTemplates(lcidXmlNode, "all", webTemplates2, hashtable, arrayList))
							{
								break;
							}
						}
					}
				}
			}
			return new SPWebTemplateCollection(arrayList);
		}

		// Token: 0x0600F2E2 RID: 62178 RVA: 0x005F0940 File Offset: 0x005EEB40
		public SPWebTemplateCollection GetAvailableWebTemplates(uint lcid)
		{
			return this.GetAvailableWebTemplates(lcid, true);
		}

		// Token: 0x0600F2E3 RID: 62179 RVA: 0x005F094C File Offset: 0x005EEB4C
		[ClientCallableMethod(Name = "GetAvailableWebTemplates", OperationType = OperationType.Read)]
		public SPWebTemplateCollection GetAvailableWebTemplates(uint lcid, bool doIncludeCrossLanguage)
		{
			SPWebTemplateCollection webTemplates = this.Site.GetWebTemplates(lcid);
			SPWebTemplateCollection spwebTemplateCollection;
			if (this.AllWebTemplatesAllowed)
			{
				spwebTemplateCollection = webTemplates;
			}
			else
			{
				XmlNode availableWebTemplateRootXmlNode = this.GetAvailableWebTemplateRootXmlNode();
				Hashtable hashtable = new Hashtable();
				ArrayList arrayList = new ArrayList();
				XmlNode lcidXmlNode = SPWeb.GetLcidXmlNode(availableWebTemplateRootXmlNode, lcid.ToString(CultureInfo.InvariantCulture));
				if (lcidXmlNode != null)
				{
					this.FindAvailableWebTemplates(lcidXmlNode, lcid.ToString(CultureInfo.InvariantCulture), webTemplates, hashtable, arrayList);
				}
				if (doIncludeCrossLanguage)
				{
					XmlNode lcidXmlNode2 = SPWeb.GetLcidXmlNode(availableWebTemplateRootXmlNode, "all");
					if (lcidXmlNode2 != null)
					{
						this.FindAvailableWebTemplates(lcidXmlNode2, lcid.ToString(CultureInfo.InvariantCulture), webTemplates, hashtable, arrayList);
					}
				}
				spwebTemplateCollection = new SPWebTemplateCollection(arrayList);
			}
			return spwebTemplateCollection;
		}

		// Token: 0x0600F2E4 RID: 62180 RVA: 0x005F09F0 File Offset: 0x005EEBF0
		private bool FindAvailableWebTemplates(XmlNode lcidNode, string lcidDisplayValue, SPWebTemplateCollection allWebTemplates, Hashtable webTemplateUniqueIdHash, ArrayList webTemplatesArray)
		{
			bool flag = true;
			for (XmlNode xmlNode = lcidNode.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				if (string.Compare(xmlNode.LocalName, "webtemplate", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new XmlException();
				}
				string value = xmlNode.Attributes["name"].Value;
				if (!string.IsNullOrEmpty(value) && !webTemplateUniqueIdHash.ContainsKey(value))
				{
					SPWebTemplate spwebTemplate = null;
					try
					{
						spwebTemplate = allWebTemplates[value];
					}
					catch (ArgumentException)
					{
					}
					if (spwebTemplate != null)
					{
						webTemplateUniqueIdHash.Add(value, value);
						webTemplatesArray.Add(spwebTemplate);
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(926246712U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetAvailableWebTemplates(uint) invalid web template ignored: LCID ({0}), WebTemplateId ({1})", new object[] { lcidDisplayValue, value });
					}
				}
			}
			return flag;
		}

		// Token: 0x0600F2E5 RID: 62181 RVA: 0x005F0AC0 File Offset: 0x005EECC0
		private XmlNode GetAvailableWebTemplateRootXmlNode()
		{
			string text = (string)this.AllProperties["__WebTemplates"];
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument.DocumentElement;
		}

		// Token: 0x0600F2E6 RID: 62182 RVA: 0x005F0B28 File Offset: 0x005EED28
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesParameter)]
		public void SetAvailableCrossLanguageWebTemplates(Collection<SPWebTemplate> webTemplates)
		{
			this.SetAvailableWebTemplates(webTemplates, 0U, false);
		}

		// Token: 0x0600F2E7 RID: 62183 RVA: 0x005F0B33 File Offset: 0x005EED33
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesParameter)]
		public void SetAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid)
		{
			this.SetAvailableWebTemplates(webTemplates, lcid, true);
		}

		// Token: 0x0600F2E8 RID: 62184 RVA: 0x005F0B40 File Offset: 0x005EED40
		private void SetAvailableWebTemplates(Collection<SPWebTemplate> webTemplates, uint lcid, bool useLcid)
		{
			if (webTemplates == null)
			{
				throw new ArgumentNullException("webTemplates");
			}
			string text = string.Empty;
			if (useLcid)
			{
				text = lcid.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				text = "all";
			}
			Collection<string> collection = new Collection<string>();
			foreach (SPWebTemplate spwebTemplate in webTemplates)
			{
				string name = spwebTemplate.Name;
				if (!collection.Contains(name))
				{
					collection.Add(name);
				}
			}
			string text2 = (string)this.AllProperties["__WebTemplates"];
			XmlDocument xmlDocument = null;
			XmlNode xmlNode = null;
			XmlNode xmlNode2 = null;
			if (!string.IsNullOrEmpty(text2))
			{
				xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				xmlNode = xmlDocument.DocumentElement;
				xmlNode2 = SPWeb.GetLcidXmlNode(xmlNode, text);
			}
			else
			{
				xmlDocument = new XmlDocument();
				xmlNode = SPGlobal.CreateNodeAndSetInnerXml(xmlDocument, "webtemplates", string.Empty);
				xmlDocument.AppendChild(xmlNode);
			}
			if (xmlNode2 == null)
			{
				xmlNode2 = SPGlobal.CreateNodeAndSetAttrib(xmlDocument, "lcid", "id", text);
				xmlNode.AppendChild(xmlNode2);
			}
			else
			{
				xmlNode2.RemoveAll();
				SPGlobal.SetNamedStringItem(xmlDocument, xmlNode2, "id", text);
			}
			foreach (string text3 in collection)
			{
				XmlNode xmlNode3 = SPGlobal.CreateNodeAndSetAttrib(xmlDocument, "webtemplate", "name", text3);
				xmlNode2.AppendChild(xmlNode3);
			}
			this.AllProperties["__WebTemplates"] = xmlNode.OuterXml;
		}

		// Token: 0x0600F2E9 RID: 62185 RVA: 0x005F0D18 File Offset: 0x005EEF18
		private static XmlNode GetLcidXmlNode(XmlNode parentNode, string lcid)
		{
			XmlNode xmlNode = parentNode.FirstChild;
			XmlNode xmlNode2 = null;
			while (xmlNode != null && xmlNode2 == null)
			{
				if (string.Compare(xmlNode.LocalName, "lcid", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(xmlNode.Attributes["id"].Value, lcid, StringComparison.OrdinalIgnoreCase) == 0)
				{
					xmlNode2 = xmlNode;
				}
				xmlNode = xmlNode.NextSibling;
			}
			return xmlNode2;
		}

		// Token: 0x0600F2EA RID: 62186 RVA: 0x005F0D71 File Offset: 0x005EEF71
		public void AllowAllWebTemplates()
		{
			if (this.AllProperties.ContainsKey("__WebTemplates"))
			{
				this.AllProperties["__WebTemplates"] = "";
			}
		}

		// Token: 0x17004AA2 RID: 19106
		// (get) Token: 0x0600F2EB RID: 62187 RVA: 0x005F0D9C File Offset: 0x005EEF9C
		public bool AllWebTemplatesAllowed
		{
			get
			{
				bool flag = true;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						flag = !this.AllProperties.ContainsKey("__WebTemplates") || string.IsNullOrEmpty(((string)this.AllProperties["__WebTemplates"]).Trim());
					}
					catch (UnauthorizedAccessException)
					{
						flag = true;
					}
				}
				return flag;
			}
		}

		// Token: 0x0600F2EC RID: 62188 RVA: 0x005F0E18 File Offset: 0x005EF018
		internal SPWebTemplateCollection GetWebSolutionSpecifiedWebTemplates(uint lcid)
		{
			return new SPWebTemplateCollection(this, lcid);
		}

		// Token: 0x0600F2ED RID: 62189 RVA: 0x005F0E2E File Offset: 0x005EF02E
		[ClientCallableMethod(Name = "GetCatalog", CacheReturnValue = true, OperationType = OperationType.Read)]
		internal SPList GetCatalog_Client(int typeCatalog)
		{
			return this.GetCatalog((SPListTemplateType)typeCatalog);
		}

		// Token: 0x0600F2EE RID: 62190 RVA: 0x005F0E38 File Offset: 0x005EF038
		public SPList GetCatalog(SPListTemplateType typeCatalog)
		{
			SPList splist = null;
			if (this.m_catalogs == null)
			{
				this.m_catalogs = new SPListCollection(this, SPListPropertyFlags.IsCatalog);
				this.m_catalogs.IncludeRootFolder = this.Lists.IncludeRootFolder;
				this.m_catalogs.ListsForCurrentUser = SPUtilityInternal.IsUserAuthenticated;
			}
			foreach (object obj in this.m_catalogs)
			{
				SPList splist2 = (SPList)obj;
				if (splist2.BaseTemplate == typeCatalog)
				{
					splist = splist2;
					break;
				}
			}
			return splist;
		}

		// Token: 0x0600F2EF RID: 62191 RVA: 0x005F0ED8 File Offset: 0x005EF0D8
		internal void InvalidateCatalogsCache()
		{
			this.m_catalogs = null;
		}

		// Token: 0x0600F2F0 RID: 62192 RVA: 0x005F0EE4 File Offset: 0x005EF0E4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static string OriginalBaseUrl(HttpRequest r)
		{
			string text = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority).ToString() + Microsoft.SharePoint.Utilities.SPUtility.OriginalServerRelativeRequestUrl;
			int num = text.IndexOf("?");
			if (-1 != num)
			{
				return text.Substring(0, num);
			}
			return text;
		}

		// Token: 0x17004AA3 RID: 19107
		// (get) Token: 0x0600F2F1 RID: 62193 RVA: 0x005F0F28 File Offset: 0x005EF128
		public string ExecuteUrl
		{
			get
			{
				return this.Request.GetExecuteUrl(this.Url);
			}
		}

		// Token: 0x0600F2F2 RID: 62194 RVA: 0x005F0F4A File Offset: 0x005EF14A
		public SPSearchResultCollection SearchListItems(string strSearchTerm)
		{
			return this.SearchListItems(strSearchTerm, 0U, null);
		}

		// Token: 0x0600F2F3 RID: 62195 RVA: 0x005F0F55 File Offset: 0x005EF155
		public SPSearchResultCollection SearchListItems(string strSearchTerm, uint nRowLimit, SPSearchResultCollectionPosition pagePos)
		{
			return new SPSearchResultCollection(this, strSearchTerm, SPSiteSearchScope.ListItems, nRowLimit, pagePos);
		}

		// Token: 0x0600F2F4 RID: 62196 RVA: 0x005F0F61 File Offset: 0x005EF161
		public SPSearchResultCollection SearchDocuments(string strSearchTerm)
		{
			return this.SearchDocuments(strSearchTerm, 0U, null);
		}

		// Token: 0x0600F2F5 RID: 62197 RVA: 0x005F0F6C File Offset: 0x005EF16C
		public SPSearchResultCollection SearchDocuments(string strSearchTerm, uint nRowLimit, SPSearchResultCollectionPosition pagePos)
		{
			return new SPSearchResultCollection(this, strSearchTerm, SPSiteSearchScope.Documents, nRowLimit, pagePos);
		}

		// Token: 0x0600F2F6 RID: 62198 RVA: 0x005F0F78 File Offset: 0x005EF178
		public DataTable GetSiteData(SPSiteDataQuery query)
		{
			object obj = null;
			DataTable dataTable = null;
			if (query == null)
			{
				throw new ArgumentNullException();
			}
			using (new SPMonitoredScope("GetSiteData", 1000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(10)
			}))
			{
				SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
				if (query.QueryThrottleMode != SPQueryThrottleOption.Default)
				{
					this.Request.SetVar(this.Url, "ThrottleMode", ((uint)query.QueryThrottleMode).ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					this.Request.SetVar(this.Url, "ThrottleMode", null);
				}
				this.Request.CrossListQuery(this.Url, query.Webs, query.Lists, query.ViewXml, sp2DSafeArrayWriter, out obj);
				object[,] dataArray = sp2DSafeArrayWriter.DataArray;
				uint num = Math.Min((uint)sp2DSafeArrayWriter.RowCount, query.RowLimit);
				uint columnCount = (uint)sp2DSafeArrayWriter.ColumnCount;
				num = Math.Min(num, query.RowLimit);
				dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				if (dataArray != null)
				{
					object[] array = (object[])obj;
					for (uint num2 = 0U; num2 < columnCount; num2 += 1U)
					{
						string text = Convert.ToString(array[(int)((UIntPtr)num2)], CultureInfo.InvariantCulture);
						if (text == "ListProperty.ListId")
						{
							text = "ListId";
						}
						else if (text == "ProjectProperty.WebId")
						{
							text = "WebId";
						}
						if (!dataTable.Columns.Contains(text))
						{
							dataTable.Columns.Add(new DataColumn(text, typeof(string)));
						}
					}
					for (uint num3 = 0U; num3 < num; num3 += 1U)
					{
						DataRow dataRow = dataTable.NewRow();
						for (uint num4 = 0U; num4 < columnCount; num4 += 1U)
						{
							string text2 = Convert.ToString(array[(int)((UIntPtr)num4)], CultureInfo.InvariantCulture);
							if (text2 == "ListProperty.ListId")
							{
								text2 = "ListId";
							}
							else if (text2 == "ProjectProperty.WebId")
							{
								text2 = "WebId";
							}
							dataRow[text2] = Convert.ToString(dataArray[(int)((UIntPtr)num4), (int)((UIntPtr)num3)], CultureInfo.InvariantCulture);
						}
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x0600F2F7 RID: 62199 RVA: 0x005F11D0 File Offset: 0x005EF3D0
		private void InitPortalServerSettings()
		{
			if (!this.m_bPortalSettingsInited)
			{
				this.Request.GetPortalServerSettings(this.m_strDefaultUrl, false, out this.m_strPortalUrl, out this.m_strPortalName);
				this.m_bPortalSettingsInited = true;
			}
		}

		// Token: 0x0600F2F8 RID: 62200 RVA: 0x005F11FF File Offset: 0x005EF3FF
		private void InitRareProps()
		{
			if (this.m_bRarePropsInited)
			{
				return;
			}
			this.Request.GetRarelyUsedWebProps(this.m_strDefaultUrl, out this.m_CurrencyLocaleID);
			this.m_bRarePropsInited = true;
		}

		// Token: 0x17004AA4 RID: 19108
		// (get) Token: 0x0600F2F9 RID: 62201 RVA: 0x005F1228 File Offset: 0x005EF428
		public string PortalUrl
		{
			get
			{
				this.InitPortalServerSettings();
				return this.m_strPortalUrl;
			}
		}

		// Token: 0x17004AA5 RID: 19109
		// (get) Token: 0x0600F2FA RID: 62202 RVA: 0x005F1236 File Offset: 0x005EF436
		public string PortalName
		{
			get
			{
				this.InitPortalServerSettings();
				return this.m_strPortalName;
			}
		}

		// Token: 0x17004AA6 RID: 19110
		// (get) Token: 0x0600F2FB RID: 62203 RVA: 0x005F1244 File Offset: 0x005EF444
		public string PortalSubscriptionUrl
		{
			get
			{
				if (!this.m_bPortalSubInited)
				{
					this.Request.GetPortalSubscriptionUrl(this.Url, out this.m_strPortalSubUrl);
					this.m_bPortalSubInited = true;
				}
				return this.m_strPortalSubUrl;
			}
		}

		// Token: 0x0600F2FC RID: 62204 RVA: 0x005F1274 File Offset: 0x005EF474
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public DataTable GetUsageData(SPUsageReportType itemType, SPUsagePeriodType periodType)
		{
			return this.GetUsageData(itemType, periodType, 0, DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0)));
		}

		// Token: 0x0600F2FD RID: 62205 RVA: 0x005F12A0 File Offset: 0x005EF4A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public DataTable GetUsageData(SPUsageReportType itemType, SPUsagePeriodType periodType, int numColsToDisplay, DateTime lastDayToDisplay)
		{
			SPUsage.UsageDetailsInfo usageDetailsInfo = new SPUsage.UsageDetailsInfo(this, itemType, periodType, numColsToDisplay, lastDayToDisplay);
			return usageDetailsInfo.Dt;
		}

		// Token: 0x0600F2FE RID: 62206 RVA: 0x005F12C0 File Offset: 0x005EF4C0
		internal object GetWebContentIndexingTimestamps()
		{
			object obj;
			this.Request.GetWebsWithTimestamps(this.Url, out obj);
			return obj;
		}

		// Token: 0x17004AA7 RID: 19111
		// (get) Token: 0x0600F2FF RID: 62207 RVA: 0x005F12E4 File Offset: 0x005EF4E4
		private static object InternalSyncObject
		{
			get
			{
				if (SPWeb.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref SPWeb.s_InternalSyncObject, obj, null);
				}
				return SPWeb.s_InternalSyncObject;
			}
		}

		// Token: 0x17004AA8 RID: 19112
		// (get) Token: 0x0600F300 RID: 62208 RVA: 0x005F1310 File Offset: 0x005EF510
		internal WebPartConfiguration VSWPInfo
		{
			get
			{
				if (this.m_vsWPInfo == null)
				{
					this.m_vsWPInfo = WebPartConfiguration.GetWPInfo(this.Site.WebApplication, this.Site.Zone);
				}
				return this.m_vsWPInfo;
			}
		}

		// Token: 0x17004AA9 RID: 19113
		// (get) Token: 0x0600F301 RID: 62209 RVA: 0x005F1341 File Offset: 0x005EF541
		internal SafeControls SafeControls
		{
			get
			{
				return this.VSWPInfo.SafeControls;
			}
		}

		// Token: 0x17004AAA RID: 19114
		// (get) Token: 0x0600F302 RID: 62210 RVA: 0x005F134E File Offset: 0x005EF54E
		internal TypeCache TypeCache
		{
			get
			{
				return this.VSWPInfo.TypeCache;
			}
		}

		// Token: 0x17004AAB RID: 19115
		// (get) Token: 0x0600F303 RID: 62211 RVA: 0x005F135B File Offset: 0x005EF55B
		internal DateTime ServerNow
		{
			get
			{
				return this.Request.GetDbNow(this.Url);
			}
		}

		// Token: 0x17004AAC RID: 19116
		// (get) Token: 0x0600F304 RID: 62212 RVA: 0x005F136E File Offset: 0x005EF56E
		[ClientCallable]
		public SPRecycleBinItemCollection RecycleBin
		{
			get
			{
				return new SPRecycleBinItemCollection(this);
			}
		}

		// Token: 0x0600F305 RID: 62213 RVA: 0x005F1378 File Offset: 0x005EF578
		internal static SPRecycleBinQuery CreateRecycleBinQuery(string pagingInfo, int rowLimit, bool isAscending, SPRecycleBinOrderBy orderBy, SPRecycleBinItemState itemState)
		{
			SPRecycleBinQuery sprecycleBinQuery = new SPRecycleBinQuery();
			if (string.IsNullOrEmpty(pagingInfo))
			{
				sprecycleBinQuery.ItemCollectionPosition = SPRecycleBinItemCollectionPosition.FirstPage;
			}
			else
			{
				sprecycleBinQuery.ItemCollectionPosition = new SPRecycleBinItemCollectionPosition(pagingInfo);
			}
			sprecycleBinQuery.OrderBy = orderBy;
			sprecycleBinQuery.RowLimit = rowLimit;
			sprecycleBinQuery.ItemState = itemState;
			sprecycleBinQuery.IsAscending = isAscending;
			return sprecycleBinQuery;
		}

		// Token: 0x0600F306 RID: 62214 RVA: 0x005F13CC File Offset: 0x005EF5CC
		[ClientCallableMethod(Name = "GetRecycleBinItems", OperationType = OperationType.Read)]
		internal SPRecycleBinItemCollection GetRecycleBinItems_Client(string pagingInfo, int rowLimit, bool isAscending, SPRecycleBinOrderBy orderBy, SPRecycleBinItemState itemState)
		{
			SPRecycleBinQuery sprecycleBinQuery = SPWeb.CreateRecycleBinQuery(pagingInfo, rowLimit, isAscending, orderBy, itemState);
			return this.GetRecycleBinItems(sprecycleBinQuery);
		}

		// Token: 0x0600F307 RID: 62215 RVA: 0x005F13F0 File Offset: 0x005EF5F0
		[ClientCallableMethod(Name = "GetRecycleBinItemsByQueryInfo", OperationType = OperationType.Read)]
		internal SPRecycleBinItemCollection GetRecycleBinItemsByQueryInfo_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPRecycleBinQueryInformation queryInfo)
		{
			SPRecycleBinQuery sprecycleBinQuery = SPRecycleBinQuery.FromRecycleBinQueryInformation(queryInfo);
			return this.GetRecycleBinItems(sprecycleBinQuery);
		}

		// Token: 0x0600F308 RID: 62216 RVA: 0x005F140B File Offset: 0x005EF60B
		public SPRecycleBinItemCollection GetRecycleBinItems(SPRecycleBinQuery query)
		{
			return SPRecycleBinUtility.GetRecycleBinItems(null, this, query);
		}

		// Token: 0x0600F309 RID: 62217 RVA: 0x005F1415 File Offset: 0x005EF615
		internal SPRecycleBinItemCollection GetRecycleBinItems(bool showOnlyMyItems)
		{
			return new SPRecycleBinItemCollection(this, showOnlyMyItems);
		}

		// Token: 0x0600F30A RID: 62218 RVA: 0x005F141E File Offset: 0x005EF61E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public void InsertAlertEvent(Guid key, string eventData, int eventType, SPReusableAcl reusableAcl)
		{
			if (reusableAcl == null)
			{
				throw new ArgumentNullException("reusableAcl");
			}
			this.InsertAlertEvent(key, eventData, eventType, reusableAcl.Buffer);
		}

		// Token: 0x0600F30B RID: 62219 RVA: 0x005F1440 File Offset: 0x005EF640
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void InsertAlertEvent(Guid key, string eventData, int eventType, byte[] acl)
		{
			eventType &= 4095;
			this.Request.InsertAlertEvent(this.Url, eventType, this.Site.ID, this.ID, key, 0U, "itemName", this.CurrentUser.Name, eventData, acl, this.CurrentUser.ID);
		}

		// Token: 0x17004AAD RID: 19117
		// (get) Token: 0x0600F30C RID: 62220 RVA: 0x005F1499 File Offset: 0x005EF699
		[ClientCallable]
		public SPEventReceiverDefinitionCollection EventReceivers
		{
			get
			{
				if (this.m_eventReceivers == null)
				{
					this.m_eventReceivers = new SPEventReceiverDefinitionCollection(this);
				}
				return this.m_eventReceivers;
			}
		}

		// Token: 0x0600F30D RID: 62221 RVA: 0x005F14B8 File Offset: 0x005EF6B8
		private void WriteWebUsersXml(XmlTextWriter w)
		{
			w.WriteStartElement("Users");
			foreach (object obj in this.SiteAdministrators)
			{
				SPUser spuser = (SPUser)obj;
				spuser.GetXml(w, true);
			}
			foreach (object obj2 in this.Users)
			{
				SPUser spuser2 = (SPUser)obj2;
				if (!spuser2.IsSiteAdmin)
				{
					spuser2.GetXml(w, true);
				}
			}
			w.WriteEndElement();
		}

		// Token: 0x0600F30E RID: 62222 RVA: 0x005F157C File Offset: 0x005EF77C
		internal Hashtable GetListRootsFromWeb()
		{
			Hashtable hashtable = new Hashtable();
			try
			{
				SPListCollection lists = this.Lists;
				lists.IncludeRootFolder = true;
				foreach (object obj in lists)
				{
					SPList splist = (SPList)obj;
					if (!hashtable.Contains(splist.RootFolder.Url))
					{
						hashtable.Add(splist.RootFolder.Url, 0);
					}
				}
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception)
			{
			}
			return hashtable;
		}

		// Token: 0x0600F30F RID: 62223 RVA: 0x005F162C File Offset: 0x005EF82C
		internal bool IsFolderExcluded(SPFolder folder)
		{
			return folder.Name.StartsWith("_", StringComparison.CurrentCulture) || folder.Name.StartsWith("images", StringComparison.CurrentCulture) || 0 == string.Compare(folder.Name, "m", StringComparison.CurrentCulture);
		}

		// Token: 0x0600F310 RID: 62224 RVA: 0x005F166C File Offset: 0x005EF86C
		private string GetWebAuthor()
		{
			string text;
			try
			{
				text = this.Author.Name;
			}
			catch
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600F311 RID: 62225 RVA: 0x005F16A4 File Offset: 0x005EF8A4
		internal uint GetCRC()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.NoCrawl.ToString());
			stringBuilder.Append(this.ASPXPageIndexMode.ToString());
			if (this.ASPXPageIndexMode == WebASPXPageIndexMode.Automatic)
			{
				stringBuilder.Append(this.AllowAutomaticASPXPageIndexing.ToString());
			}
			stringBuilder.Append(this.SearchVersion.ToString(CultureInfo.InvariantCulture));
			return (uint)stringBuilder.ToString().GetHashCode();
		}

		// Token: 0x0600F312 RID: 62226 RVA: 0x005F1728 File Offset: 0x005EF928
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetXml(XmlTextWriter w, bool fEnumerate)
		{
			if (SPKillSwitch.IsActivated(SPWeb.ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") || !this.NoCrawl)
			{
				Guid guid = new Guid("17ce30d6-5be7-4b66-8ca8-a2b0b0683cc5");
				DateTime lastItemModifiedDate = this.LastItemModifiedDate;
				w.WriteStartElement("Web");
				w.WriteStartElement("Metadata");
				w.WriteAttributeString("URL", this.NonHostHeaderUrl);
				w.WriteAttributeString("LastModified", lastItemModifiedDate.ToString("u"));
				w.WriteAttributeString("Created", this.Created.ToString("u"));
				w.WriteAttributeString("ID", this.ID.ToString("B"));
				w.WriteAttributeString("Title", this.TitleNoResource);
				if (!SPKillSwitch.IsActivated(guid, "02/05/2018", "CPS - Send title and description with LCID check "))
				{
					w.WriteAttributeString("Description", this.DescriptionNoResource);
				}
				else
				{
					w.WriteAttributeString("Description", this.Description);
				}
				w.WriteAttributeString("LogoURL", this.SiteLogoUrl);
				w.WriteAttributeString("LogoDescription", this.SiteLogoDescription);
				w.WriteAttributeString("Author", this.GetWebAuthor());
				w.WriteAttributeString("Language", this.Language.ToString());
				w.WriteAttributeString("CRC", this.GetCRC().ToString());
				w.WriteAttributeString("NoIndex", this.NoCrawl.ToString());
				string welcomePage = this.RootFolder.WelcomePage;
				w.WriteAttributeString("DefaultHomePage", welcomePage);
				try
				{
					SPFile spfile = new SPFile(this, welcomePage);
					if (spfile != null)
					{
						w.WriteAttributeString("DefaultHomePageScopeId", spfile.ScopeId.ToString("B"));
					}
					SPFile file = this.GetFile(this.Url + "/" + welcomePage);
					Guid documentLibraryId = file.DocumentLibraryId;
					Guid uniqueId = file.UniqueId;
					if (documentLibraryId != Guid.Empty && uniqueId != Guid.Empty)
					{
						w.WriteAttributeString("DefaultHomePageListId", documentLibraryId.ToString("B"));
						w.WriteAttributeString("DefaultHomePageItemId", uniqueId.ToString("B"));
					}
				}
				catch
				{
				}
				w.WriteAttributeString("WebTemplate", this.WebTemplate);
				w.WriteAttributeString("UIVersion", this.UIVersion.ToString(CultureInfo.InvariantCulture));
				bool flag = !(this.Site.WebApplication is SPAdministrationWebApplication) && this.Site.WebApplication.IsAnonymousEnabledOnAnyZone() && SPSecurity.WebConfigAllowsAnonymous;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					bool flag2 = (this.AnonymousPermMask64 & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask;
					w.WriteAttributeString("ExternalSecurity", false.ToString());
					w.WriteAttributeString("ScopeID", this.RoleAssignments.Id.ToString("B"));
					if (flag)
					{
						w.WriteAttributeString("AllowAnonymousAccess", this.AllowAnonymousAccess.ToString(CultureInfo.InvariantCulture));
						w.WriteAttributeString("AnonymousViewListItems", flag2.ToString(CultureInfo.InvariantCulture));
						w.WriteAttributeString("AnonymousPermMask", this.AnonymousPermMask64.ToString("d"));
					}
					else
					{
						w.WriteAttributeString("AllowAnonymousAccess", false.ToString());
						w.WriteAttributeString("AnonymousViewListItems", false.ToString());
						w.WriteAttributeString("AnonymousPermMask", SPBasePermissions.EmptyMask.ToString("d"));
					}
					w.WriteAttributeString("AnonymousPermMaskRaw", this.AnonymousPermMask64.ToString("d"));
				}
				SPGlobal.SearchXMLHelper.WriteIndexedProperties(w, this.IndexedPropertyKeys, this.AllProperties);
				w.WriteEndElement();
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					this.WriteWebUsersXml(w);
					w.WriteStartElement("ACL");
					this.RoleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
					w.WriteEndElement();
				}
				w.WriteStartElement("Webs");
				if (fEnumerate)
				{
					foreach (object obj in this.Webs)
					{
						SPWeb spweb = (SPWeb)obj;
						try
						{
							if (SPKillSwitch.IsActivated(SPWeb.ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") || !spweb.NoCrawl)
							{
								string nonHostHeaderUrl = spweb.NonHostHeaderUrl;
								string text = spweb.ID.ToString("B");
								w.WriteStartElement("Web");
								w.WriteAttributeString("URL", nonHostHeaderUrl);
								w.WriteAttributeString("ID", text);
								w.WriteAttributeString("LastModified", lastItemModifiedDate.ToString("u"));
								w.WriteEndElement();
							}
						}
						catch (OutOfMemoryException)
						{
							throw;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(18216961U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing subweb XML in GetWebXml for Web {0}. {1}", new object[] { this.Url, ex });
						}
						finally
						{
							if (spweb != null)
							{
								spweb.Close();
							}
						}
					}
				}
				w.WriteEndElement();
				w.WriteStartElement("Lists");
				if (fEnumerate)
				{
					foreach (object obj2 in this.Lists)
					{
						SPList splist = (SPList)obj2;
						try
						{
							if (SPKillSwitch.IsActivated(SPWeb.ThrowForNoIndexableContent, "9/25/2017", "CPS - throw for non-indexable content") || !splist.NoCrawl)
							{
								if (!splist.Hidden)
								{
									string text2 = splist.ID.ToString("B");
									string text3 = splist.LastItemModifiedDate.ToString("u");
									string text4 = ((splist.DefaultViewUrl == null) ? splist.RootFolderUrl : splist.DefaultViewUrl);
									w.WriteStartElement("List");
									w.WriteAttributeString("ID", text2);
									w.WriteAttributeString("LastModified", text3);
									w.WriteAttributeString("DefaultViewUrl", text4);
									w.WriteEndElement();
								}
							}
						}
						catch (OutOfMemoryException)
						{
							throw;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(18216962U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception writing list XML in GetWebXml for Web {0}. {1}", new object[] { this.Url, ex2 });
						}
					}
				}
				w.WriteEndElement();
				w.WriteEndElement();
				return;
			}
			ULS.SendTraceTag(24949850U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The web with ID {0} is set with NoCrawl = true. Send empty XML.", new object[] { this.ID.ToString("B") });
			if (!SPKillSwitch.IsActivated(SPWeb.SendDoNotCrawlForNoIndexableContent, "10/19/2017", "CPS - send do not crawl for non-indexable content"))
			{
				w.WriteStartElement("DoNotCrawl");
				w.WriteEndElement();
				return;
			}
			throw new SPException("The web is set with NoCrawl = true, should not be crawled.", -2130575225);
		}

		// Token: 0x0600F313 RID: 62227 RVA: 0x005F1F10 File Offset: 0x005F0110
		internal void UpgradeWebNavigationListTemplateType()
		{
			try
			{
				if (this.Site.ContentDatabase.SupportsNavNodeListTemplateTypeUpgrade)
				{
					SqlParameter sqlParameter;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateListTemplateTypeForNavNodes(new Guid?(this.Site.ID), new Guid?(this.ID), out sqlParameter))
					{
						spsqlCommand.CommandTimeout = 0;
						this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
						if (spsqlCommand.ReturnValue == 0)
						{
							int num = (int)sqlParameter.Value;
							ULS.SendTraceTag(24479625U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "UpgradeWebNavigationListTemplateType is done for web: {0}, updated nav link count: {1}", new object[] { this.ID, num });
						}
						else
						{
							ULS.SendTraceTag(24479626U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "UpgradeWebNavigationListTemplateType encounted error, return value: {0}", new object[] { spsqlCommand.ReturnValue });
						}
						goto IL_00F8;
					}
				}
				ULS.SendTraceTag(24479627U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "ContentDB does not support NavNodeListTemplateTypeUpgrade");
				IL_00F8:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24479628U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "UpgradeWebNavigationListTemplateType, exception: {0}", new object[] { ex });
			}
		}

		// Token: 0x0600F314 RID: 62228 RVA: 0x005F205C File Offset: 0x005F025C
		public SPChangeCollection GetChanges()
		{
			return this.GetChanges(new SPChangeQuery(true, true));
		}

		// Token: 0x0600F315 RID: 62229 RVA: 0x005F206C File Offset: 0x005F026C
		public SPChangeCollection GetChanges(SPChangeToken changeToken)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken
			}, false);
		}

		// Token: 0x0600F316 RID: 62230 RVA: 0x005F2090 File Offset: 0x005F0290
		internal SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd, bool ignoreStartNotFoundError, long fetchLimit)
		{
			return new SPChangeCollection(this, new SPChangeQuery(true, true)
			{
				ChangeTokenStart = changeToken,
				ChangeTokenEnd = changeTokenEnd,
				IgnoreStartTokenNotFoundError = ignoreStartNotFoundError,
				FetchLimit = fetchLimit
			}, false);
		}

		// Token: 0x0600F317 RID: 62231 RVA: 0x005F20CA File Offset: 0x005F02CA
		public SPChangeCollection GetChanges(SPChangeToken changeToken, SPChangeToken changeTokenEnd)
		{
			return this.GetChanges(changeToken, changeTokenEnd, false, 1000L);
		}

		// Token: 0x0600F318 RID: 62232 RVA: 0x005F20DC File Offset: 0x005F02DC
		[ClientCallable]
		public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
		{
			uint num;
			uint num2;
			uint num3;
			if (RESTfulOperationContext.Current != null)
			{
				num = TaggingUtilities.ReserveTag(19232971U);
				num2 = TaggingUtilities.ReserveTag(19232972U);
				num3 = TaggingUtilities.ReserveTag(19232973U);
			}
			else
			{
				num = TaggingUtilities.ReserveTag(19232974U);
				num2 = TaggingUtilities.ReserveTag(19232975U);
				num3 = TaggingUtilities.ReserveTag(19232976U);
			}
			SPChangeCollection spchangeCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebGetChanges", num, num2, num3, SPLogType.Engagement, null))
			{
				try
				{
					SPChangeCollection spchangeCollection = new SPChangeCollection(this, query, false);
					spreliabilityMonitor.Success(null);
					spchangeCollection2 = spchangeCollection;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return spchangeCollection2;
		}

		// Token: 0x17004AAE RID: 19118
		// (get) Token: 0x0600F319 RID: 62233 RVA: 0x005F2190 File Offset: 0x005F0390
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		internal SPActivityEntitySet Activities
		{
			get
			{
				if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetWebActivities))
				{
					return null;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				SPActivityEntitySet spactivityEntitySet2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.Activities", TaggingUtilities.ReserveTag(21780170U), TaggingUtilities.ReserveTag(21780171U), TaggingUtilities.ReserveTag(21780172U), SPLogType.Engagement, dictionary))
				{
					SPActivityEntitySet spactivityEntitySet = null;
					try
					{
						this.CheckPermissions(SPBasePermissions.ViewListItems);
						spactivityEntitySet = new SPActivityEntitySet(this);
						spreliabilityMonitor.Success(dictionary);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780173U), ex, null);
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(21780174U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPWeb.Activities: Exception while getting SPWeb Activities. Exception: [{0}]", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
					spactivityEntitySet2 = spactivityEntitySet;
				}
				return spactivityEntitySet2;
			}
		}

		// Token: 0x17004AAF RID: 19119
		// (get) Token: 0x0600F31A RID: 62234 RVA: 0x005F2284 File Offset: 0x005F0484
		[ClientCallable]
		public SPChangeToken CurrentChangeToken
		{
			get
			{
				return new SPChangeToken(this);
			}
		}

		// Token: 0x17004AB0 RID: 19120
		// (get) Token: 0x0600F31B RID: 62235 RVA: 0x005F228C File Offset: 0x005F048C
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPContentTypeCollection ContentTypes
		{
			get
			{
				if (this.m_cts == null)
				{
					this.m_cts = new SPContentTypeCollection(this, false);
				}
				return this.m_cts;
			}
		}

		// Token: 0x17004AB1 RID: 19121
		// (get) Token: 0x0600F31C RID: 62236 RVA: 0x005F22A9 File Offset: 0x005F04A9
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPContentTypeCollection AvailableContentTypes
		{
			get
			{
				if (this.m_ctsAll == null)
				{
					this.m_ctsAll = new SPContentTypeCollection(this, true);
				}
				return this.m_ctsAll;
			}
		}

		// Token: 0x17004AB2 RID: 19122
		// (get) Token: 0x0600F31D RID: 62237 RVA: 0x005F22C6 File Offset: 0x005F04C6
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPFieldCollection Fields
		{
			get
			{
				if (this.m_flds == null)
				{
					this.m_flds = new SPFieldCollection(this, false);
				}
				return this.m_flds;
			}
		}

		// Token: 0x17004AB3 RID: 19123
		// (get) Token: 0x0600F31E RID: 62238 RVA: 0x005F22E3 File Offset: 0x005F04E3
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPFieldCollection AvailableFields
		{
			get
			{
				if (this.m_fldsAll == null)
				{
					this.m_fldsAll = new SPFieldCollection(this, true);
				}
				return this.m_fldsAll;
			}
		}

		// Token: 0x0600F31F RID: 62239 RVA: 0x005F2300 File Offset: 0x005F0500
		internal void Invalidate(SPContentTypeClass @class)
		{
			if (@class == SPContentTypeClass.Field)
			{
				this.m_flds = null;
				this.m_fldsAll = null;
				return;
			}
			this.m_cts = null;
			this.m_ctsAll = null;
		}

		// Token: 0x0600F320 RID: 62240 RVA: 0x005F2322 File Offset: 0x005F0522
		internal void InvalidateReadonlyPart(SPContentTypeClass @class)
		{
			if (@class == SPContentTypeClass.Field)
			{
				this.m_fldsAll = null;
				return;
			}
			this.m_ctsAll = null;
		}

		// Token: 0x17004AB4 RID: 19124
		// (get) Token: 0x0600F321 RID: 62241 RVA: 0x005F2338 File Offset: 0x005F0538
		internal Dictionary<string, string> MinimalFieldTypeDefinitionCollection
		{
			get
			{
				if (this.m_minFldTypeCollection == null)
				{
					object obj;
					object obj2;
					this.Request.GetMinFieldTypeInfo(this.Url, out obj, out obj2);
					string[] array = (string[])obj;
					string[] array2 = (string[])obj2;
					int num = array.Length;
					this.m_minFldTypeCollection = new Dictionary<string, string>(num);
					for (int i = 0; i < num; i++)
					{
						this.m_minFldTypeCollection.Add(array[i], array2[i]);
					}
				}
				return this.m_minFldTypeCollection;
			}
		}

		// Token: 0x17004AB5 RID: 19125
		// (get) Token: 0x0600F322 RID: 62242 RVA: 0x005F23AC File Offset: 0x005F05AC
		public SPFieldTypeDefinitionCollection FieldTypeDefinitionCollection
		{
			get
			{
				if (this.m_fldTypeCollection == null)
				{
					this.m_fldTypeCollection = new SPFieldTypeDefinitionCollection(this);
				}
				return this.m_fldTypeCollection;
			}
		}

		// Token: 0x17004AB6 RID: 19126
		// (get) Token: 0x0600F323 RID: 62243 RVA: 0x005F23C8 File Offset: 0x005F05C8
		internal SPFieldTypeDefinitionCollection FieldTypeDefinitionCollectionInternal
		{
			get
			{
				if (this.m_fldTypeCollectionInternal == null)
				{
					this.m_fldTypeCollectionInternal = new SPFieldTypeDefinitionCollection(this, true);
				}
				return this.m_fldTypeCollectionInternal;
			}
		}

		// Token: 0x0600F324 RID: 62244 RVA: 0x005F23E5 File Offset: 0x005F05E5
		internal void PinResource(object obj)
		{
			if (this.m_hdPinned == null)
			{
				this.m_hdPinned = new HybridDictionary();
			}
			this.m_hdPinned[obj] = true;
		}

		// Token: 0x0600F325 RID: 62245 RVA: 0x005F240C File Offset: 0x005F060C
		internal void UnpinResource(object obj)
		{
			if (!this.m_bReleasingPinnedResources && this.m_hdPinned != null && this.m_hdPinned.Contains(obj))
			{
				this.m_hdPinned.Remove(obj);
			}
		}

		// Token: 0x0600F326 RID: 62246 RVA: 0x005F2438 File Offset: 0x005F0638
		internal void ReleasePinnedResource()
		{
			if (this.m_hdPinned != null)
			{
				try
				{
					this.m_bReleasingPinnedResources = true;
					foreach (object obj in this.m_hdPinned.Keys)
					{
						IReleaseResource releaseResource = (IReleaseResource)obj;
						releaseResource.Release();
					}
				}
				finally
				{
					this.m_bReleasingPinnedResources = false;
				}
				this.m_hdPinned = null;
			}
			object obj2 = SPThreadContext.Get("TotalCoordinatedStreamBufferDiskAllocs");
			if (obj2 != null)
			{
				long num = (long)obj2;
				ULS.SendTraceTag(2229890U, ULSCat.msoulscat_WSS_Files, (num > 100L) ? ULSTraceLevel.Medium : ULSTraceLevel.VerboseEx, "Disk allocations made for file operations: {0}.", new object[] { num });
			}
		}

		// Token: 0x0600F327 RID: 62247 RVA: 0x005F2510 File Offset: 0x005F0710
		private static SPWebProvisioningProvider GetProvisioningProvider(string sProvisionAssembly, string sProvisionClass)
		{
			SPWebProvisioningProvider spwebProvisioningProvider;
			try
			{
				Assembly assembly = Assembly.Load(sProvisionAssembly);
				Type type = assembly.GetType(sProvisionClass, true, false);
				object obj = Activator.CreateInstance(type);
				spwebProvisioningProvider = (SPWebProvisioningProvider)obj;
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SPResource.GetString("ProvisionFailLoadAssembly", new object[] { sProvisionClass, sProvisionAssembly }) + ": " + ex.Message);
			}
			return spwebProvisioningProvider;
		}

		// Token: 0x0600F328 RID: 62248 RVA: 0x005F258C File Offset: 0x005F078C
		private void DoProvisioningCallback(string sProvisionAssembly, string sProvisionClass, string sProvisionData)
		{
			SPWebProvisioningProvider provisioningProvider = SPWeb.GetProvisioningProvider(sProvisionAssembly, sProvisionClass);
			provisioningProvider.Provision(new SPWebProvisioningProperties
			{
				Web = this,
				Data = sProvisionData
			});
		}

		// Token: 0x0600F329 RID: 62249 RVA: 0x005F25BC File Offset: 0x005F07BC
		private void SyncNewLists(bool bCreateFromSTP)
		{
			IDictionary<Guid, bool> dictionary = this.ListIdsToFixup();
			foreach (object obj in this.Lists)
			{
				SPList splist = (SPList)obj;
				if (!dictionary.ContainsKey(splist.ID))
				{
					dictionary[splist.ID] = false;
				}
			}
			foreach (KeyValuePair<Guid, bool> keyValuePair in dictionary)
			{
				SPList splist2 = this.Lists[keyValuePair.Key];
				if (splist2.Version > 0)
				{
					this.Request.ClearListCache();
				}
				if (keyValuePair.Value)
				{
					splist2.FixFieldsFromColumnTemplate();
					SPContentType.SyncNewList(splist2, bCreateFromSTP);
					this.Lists.FixEventReceivers(splist2.ID);
				}
				else if (splist2.ContentTypes.Count > 0)
				{
					foreach (object obj2 in splist2.ContentTypes)
					{
						SPContentType spcontentType = (SPContentType)obj2;
						SPContentType spcontentType2 = this.AvailableContentTypes[spcontentType.Id.Parent];
						if (spcontentType2 != null)
						{
							spcontentType2.CopyWorkflowAssociationsTo(spcontentType);
						}
					}
				}
			}
		}

		// Token: 0x17004AB7 RID: 19127
		// (get) Token: 0x0600F32A RID: 62250 RVA: 0x005F2744 File Offset: 0x005F0944
		// (set) Token: 0x0600F32B RID: 62251 RVA: 0x005F274C File Offset: 0x005F094C
		internal Guid NavParentWebId
		{
			get
			{
				return this.m_guidNavParentWebId;
			}
			set
			{
				this.m_guidNavParentWebId = value;
			}
		}

		// Token: 0x0600F32C RID: 62252 RVA: 0x005F2755 File Offset: 0x005F0955
		internal void ResetContentTypeOrderCache()
		{
			this.m_strCtoFolderUrl = null;
			this.m_strContentTypeOrder = null;
		}

		// Token: 0x17004AB8 RID: 19128
		// (get) Token: 0x0600F32D RID: 62253 RVA: 0x005F2765 File Offset: 0x005F0965
		internal string ContentTypeOrder
		{
			get
			{
				return this.m_strContentTypeOrder;
			}
		}

		// Token: 0x0600F32E RID: 62254 RVA: 0x005F276D File Offset: 0x005F096D
		internal void SetCtoFolderUrl(string url)
		{
			this.m_strCtoFolderUrl = url;
		}

		// Token: 0x0600F32F RID: 62255 RVA: 0x005F2776 File Offset: 0x005F0976
		internal string GetContentTypeOrder(string serverRelativeUrl)
		{
			if (this.m_strCtoFolderUrl == null || !(serverRelativeUrl == this.m_strCtoFolderUrl))
			{
				return null;
			}
			if (this.m_strContentTypeOrder == null)
			{
				return string.Empty;
			}
			return this.m_strContentTypeOrder;
		}

		// Token: 0x17004AB9 RID: 19129
		// (get) Token: 0x0600F330 RID: 62256 RVA: 0x005F27A4 File Offset: 0x005F09A4
		internal string StoreRelativeUrl
		{
			get
			{
				return this.ServerRelativeUrl.Substring(1);
			}
		}

		// Token: 0x0600F331 RID: 62257 RVA: 0x005F27B4 File Offset: 0x005F09B4
		private IDictionary<Guid, bool> ListIdsToFixup()
		{
			Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetListIdsToSync(new Guid?(this.Site.ID), new Guid?(this.ID)))
			{
				using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						dictionary[(Guid)sqlDataReader[0]] = true;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600F332 RID: 62258 RVA: 0x005F2854 File Offset: 0x005F0A54
		internal Guid GetWebIdOfList(Guid lid)
		{
			SqlSession sqlSession = this.Site.SqlSession;
			Guid guid = Guid.Empty;
			Guid guid2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetWebIdOfListId(new Guid?(this.Site.ID), new Guid?(lid)))
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						if (!sqlDataReader.IsDBNull(0))
						{
							guid = sqlDataReader.GetGuid(0);
							break;
						}
					}
				}
				guid2 = guid;
			}
			return guid2;
		}

		// Token: 0x0600F333 RID: 62259 RVA: 0x005F28F4 File Offset: 0x005F0AF4
		internal SP2DSafeArrayWriter FetchActiveFeaturesFromRequest(SPFeatureScope scope)
		{
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			this.Request.FetchActiveFeaturesFromSessionCache(this.Url, (int)scope, sp2DSafeArrayWriter);
			return sp2DSafeArrayWriter;
		}

		// Token: 0x17004ABA RID: 19130
		// (get) Token: 0x0600F334 RID: 62260 RVA: 0x005F291C File Offset: 0x005F0B1C
		[ClientCallable]
		public SPUserCustomActionCollection UserCustomActions
		{
			get
			{
				if (this.m_UserCustomActions == null)
				{
					SPUserCustomActionCollection spuserCustomActionCollection = new SPUserCustomActionCollection(this);
					this.m_UserCustomActions = spuserCustomActionCollection;
				}
				else
				{
					this.m_UserCustomActions.UnDirty(true);
				}
				return this.m_UserCustomActions;
			}
		}

		// Token: 0x0600F335 RID: 62261 RVA: 0x005F2954 File Offset: 0x005F0B54
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentsById(Guid[] componentIds)
		{
			if (!SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
			IClientSideComponentManifestReader clientSideComponentManifestReader;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				clientSideComponentManifestReader = RacerUtility.Instantiate<IClientSideComponentManifestReader>(SPWeb.ClientSideComponentManifestReaderClassName, "SPWeb.GetClientSideComponentsById");
			}
			else
			{
				clientSideComponentManifestReader = new SPClientSideComponentManifestReader();
			}
			if (!SPKillSwitch.IsActivated(new Guid("{1CE45860-9D47-4F98-822A-BC9D9C5AFCC6}"), "2017/6/28", "Reduce amount of API on the manifest reader"))
			{
				return clientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(componentIds, this, null).Items;
			}
			return clientSideComponentManifestReader.GetClientSideComponentQueryResultCollectionItems(componentIds, this);
		}

		// Token: 0x0600F336 RID: 62262 RVA: 0x005F29D4 File Offset: 0x005F0BD4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		public IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponents(SPClientSideComponentIdentifier[] components)
		{
			if (!SPKillSwitch.IsActivated(SPClientSideComponentManifestReader.GetComponentByVersionKillSwitch, "2017/10/13", "Get component by version"))
			{
				foreach (SPClientSideComponentIdentifier spclientSideComponentIdentifier in components)
				{
					Guid guid;
					if (!Guid.TryParse(spclientSideComponentIdentifier.Id, out guid))
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Component id is not a valid Guid: Id: {0}", new object[] { spclientSideComponentIdentifier.Id }));
					}
					Version version;
					if (!string.IsNullOrEmpty(spclientSideComponentIdentifier.Version) && !Version.TryParse(spclientSideComponentIdentifier.Version, out version))
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Component version is not a valid version: Id: {0}, version: {1}", new object[] { spclientSideComponentIdentifier.Id, spclientSideComponentIdentifier.Version }));
					}
				}
				SPClientSideComponentQueryResultCollection clientSideComponentQueryResultCollection = SPClientSideComponentManifestReader.GetClientSideComponentQueryResultCollection(components, this, null);
				return clientSideComponentQueryResultCollection.Items;
			}
			Guid[] array;
			try
			{
				array = components.Select<SPClientSideComponentIdentifier, Guid>((SPClientSideComponentIdentifier c) => new Guid(c.Id)).ToArray<Guid>();
			}
			catch (Exception ex)
			{
				throw new ArgumentException("Component ids are not GUIDs", "components", ex);
			}
			return this.GetClientSideComponentsById(array);
		}

		// Token: 0x17004ABB RID: 19131
		// (get) Token: 0x0600F337 RID: 62263 RVA: 0x005F2B0C File Offset: 0x005F0D0C
		[ClientCallableProperty(Name = "TenantAppCatalog", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		internal SPTenantCorporateCatalogAccessor TenantAppCatalog
		{
			get
			{
				if (((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatAlmForSolutions)) || VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.SppplatAlmForSolutions, this.Site.SiteSubscription)) && SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(this))
				{
					return new SPTenantCorporateCatalogAccessor(this);
				}
				return null;
			}
		}

		// Token: 0x17004ABC RID: 19132
		// (get) Token: 0x0600F338 RID: 62264 RVA: 0x005F2B58 File Offset: 0x005F0D58
		[ClientCallableProperty(Name = "SiteCollectionAppCatalog", ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		internal SPSiteCollectionCorporateCatalogAccessor SiteCollectionAppCatalog
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPWeb.SiteCollectionAppCatalogALMKillSwitchId, "11/28/2017", "ALM for Site Collection App Catalog") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatAlmForSolutions) && SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(this, false))
				{
					return new SPSiteCollectionCorporateCatalogAccessor(this);
				}
				return null;
			}
		}

		// Token: 0x0600F339 RID: 62265 RVA: 0x005F2B94 File Offset: 0x005F0D94
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public IList<SPClientSideComponentQueryResult> GetClientSideWebParts(bool includeErrors = false)
		{
			if (!SPClientSideFrameworkFlights.IsClientSidePackageDeploymentEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
			IClientSideComponentManifestReader clientSideComponentManifestReader;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				clientSideComponentManifestReader = RacerUtility.Instantiate<IClientSideComponentManifestReader>(SPWeb.ClientSideComponentManifestReaderClassName, "SPWeb.GetClientSideWebParts");
			}
			else
			{
				clientSideComponentManifestReader = new SPClientSideComponentManifestReader();
			}
			return new ReadOnlyCollection<SPClientSideComponentQueryResult>(clientSideComponentManifestReader.GetClientSideWebParts(this, includeErrors, false, true));
		}

		// Token: 0x0600F33A RID: 62266 RVA: 0x005F2BE4 File Offset: 0x005F0DE4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.All, OperationType = OperationType.Read, IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal Microsoft.SharePoint.ClientSideComponent.StorageEntity GetStorageEntity(string key)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage))
			{
				StorageEntityManager storageEntityManager = new StorageEntityManager(this);
				return storageEntityManager.GetStorageEntity(key);
			}
			return null;
		}

		// Token: 0x0600F33B RID: 62267 RVA: 0x005F2C14 File Offset: 0x005F0E14
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void SetStorageEntity(string key, string value, string description, string comments)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage))
			{
				StorageEntityManager storageEntityManager = new StorageEntityManager(this);
				storageEntityManager.SetStorageEntity(key, value, description, comments);
			}
		}

		// Token: 0x0600F33C RID: 62268 RVA: 0x005F2C44 File Offset: 0x005F0E44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.All, IsBeta = true)]
		internal void RemoveStorageEntity(string key)
		{
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatTenantStorage))
			{
				StorageEntityManager storageEntityManager = new StorageEntityManager(this);
				storageEntityManager.RemoveStorageEntity(key);
			}
		}

		// Token: 0x17004ABD RID: 19133
		// (get) Token: 0x0600F33D RID: 62269 RVA: 0x005F2C70 File Offset: 0x005F0E70
		[ClientCallableProperty(Name = "OneDriveSharedItems", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		internal SharedDocInfoSet OneDriveSharedItems
		{
			get
			{
				SharedDocInfoSet sharedDocInfoSet2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.OneDriveSharedItems", TaggingUtilities.ReserveTag(22688586U), TaggingUtilities.ReserveTag(22688587U), TaggingUtilities.ReserveTag(22688588U), SPLogType.Engagement, null))
				{
					SPList splist = null;
					if (this.CurrentUser == null || !this.CurrentUser.IsSiteAdmin)
					{
						ULS.SendTraceTag(22688589U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: only site admin can get access to this API on {0}", new object[] { this.Url });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22688590U), "Only site admins can get access to this API", null);
						throw new UnauthorizedAccessException("Only site admins can get access to this API");
					}
					if (this.WebTemplateId != 21)
					{
						ULS.SendTraceTag(22688591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: This API only supports OneDrive, but {0} is not OneDrive", new object[] { this.Url });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22688592U), "This API only supports OneDrive", null);
						throw new UnauthorizedAccessException("This API only supports OneDrive");
					}
					if (!SPKillSwitch.IsActivated(SPWeb.SharedByMeGetDefaultDocLibKillSwitchId, "03/12/2018", "SharedByMeGetDefaultDocLib"))
					{
						try
						{
							splist = this.DefaultDocumentLibrary();
							goto IL_0188;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(36512657U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: Exception while getting default docment library via DefaultDocumentLibrary() for {0}. Exception: {1}", new object[] { this.Url, ex });
							goto IL_0188;
						}
					}
					SPListCollection listsOfTemplate = this.GetListsOfTemplate(SPListTemplateType.MySiteDocumentLibrary);
					foreach (object obj in listsOfTemplate)
					{
						SPList splist2 = (SPList)obj;
						if (splist2.IncludedInMyFilesScope)
						{
							splist = splist2;
							break;
						}
					}
					IL_0188:
					if (splist == null)
					{
						ULS.SendTraceTag(22688593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.OneDriveSharedItems: There is no default DocLib found for {0}", new object[] { this.Url });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22688594U), "This API only supports MySite default document library", null);
						throw new NotSupportedException("There is no default document library in this OneDrive");
					}
					try
					{
						SharedDocInfoSet sharedDocInfoSet = new SharedDocInfoSet(splist);
						spreliabilityMonitor.Success(null);
						sharedDocInfoSet2 = sharedDocInfoSet;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(22688595U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPWeb.OneDriveSharedItems: Exception while getting OneDrive shared items for {0}. Exception: {1}", new object[] { this.Url, ex2 });
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
				}
				return sharedDocInfoSet2;
			}
		}

		// Token: 0x0600F33E RID: 62270 RVA: 0x005F2F18 File Offset: 0x005F1118
		internal SPUserCustomActionCollection GetUserCustomActionsIfExists()
		{
			if (this.m_UserCustomActions == null && !this.HasWebScopedUserCustomActions)
			{
				return null;
			}
			return this.UserCustomActions;
		}

		// Token: 0x0600F33F RID: 62271 RVA: 0x005F2F34 File Offset: 0x005F1134
		internal SP2DSafeArrayWriter GetUserCustomActionsFromSessionCache(Guid scopeId, SPUserCustomActionScope scope)
		{
			SP2DSafeArrayWriter sp2DSafeArrayWriter = new SP2DSafeArrayWriter();
			this.Request.GetUserCustomActionsFromSessionCache(this.Url, scopeId, (int)scope, sp2DSafeArrayWriter);
			return sp2DSafeArrayWriter;
		}

		// Token: 0x0600F340 RID: 62272 RVA: 0x005F2F5C File Offset: 0x005F115C
		internal void GetMetadataForUrl(string relUrl, SPResourcePath path, int mondoProcHint, out Guid listId, out int itemId, out int typeOfObject, out object fileOrFolder)
		{
			this.Request.GetMetadataForUrl(relUrl, SPResourcePath.ToStorePath(path), mondoProcHint, out listId, out itemId, out typeOfObject, out fileOrFolder);
		}

		// Token: 0x0600F341 RID: 62273 RVA: 0x005F2F7C File Offset: 0x005F117C
		internal void ForceDeleteList(string url)
		{
			string serverRelativeUrlFromUrl = this.GetServerRelativeUrlFromUrl(url);
			this.Request.ForceDeleteList(this.ServerRelativeUrl, serverRelativeUrlFromUrl);
		}

		// Token: 0x17004ABE RID: 19134
		// (get) Token: 0x0600F342 RID: 62274 RVA: 0x005F2FA3 File Offset: 0x005F11A3
		internal bool IsDirty
		{
			get
			{
				return this.m_bIsDirty;
			}
		}

		// Token: 0x17004ABF RID: 19135
		// (get) Token: 0x0600F343 RID: 62275 RVA: 0x005F2FAC File Offset: 0x005F11AC
		// (set) Token: 0x0600F344 RID: 62276 RVA: 0x005F2FFC File Offset: 0x005F11FC
		[ClientCallableConstraint(FixedId = "validvalue", Type = ClientCallableConstraintType.Custom, Value = "The value MUST be a defined SPValidUIVersion value. ")]
		[ClientCallable]
		public int UIVersion
		{
			get
			{
				if (this.m_uiVersion == -1)
				{
					try
					{
						this.InitWebPublic();
					}
					catch
					{
					}
				}
				SPSite site = this.Site;
				int num = ((site == null) ? 15 : site.CompatibilityLevel);
				if (num < 15)
				{
					return 4;
				}
				return num;
			}
			set
			{
			}
		}

		// Token: 0x0600F345 RID: 62277 RVA: 0x005F3000 File Offset: 0x005F1200
		internal void SetUIVersion(int value, bool setMasterPage)
		{
			this.InitWeb();
			if (!Enum.IsDefined(typeof(SPValidUIVersion), value) || value > 255)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (setMasterPage)
			{
				ULS.SendTraceTag(1667641461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting UIVersion '{0}' on web url '{1}'", new object[]
				{
					value.ToString(CultureInfo.InvariantCulture),
					this.Url
				});
				this.m_bIsDirty = true;
				if (setMasterPage)
				{
					if (value == 4)
					{
						if (this.WebTemplateId == 2)
						{
							this.SwitchMasterPages("v15master", "v15customMaster", "v4master", "v4customMaster", "mwsdefaultv4.master");
						}
						else
						{
							this.SwitchMasterPages("v15master", "v15customMaster", "v4master", "v4customMaster", "v4.master");
						}
					}
					else if (this.WebTemplateId == 2)
					{
						this.SwitchMasterPages("v4master", "v4customMaster", "v15master", "v15customMaster", "mwsdefaultv15.master");
					}
					else
					{
						this.SwitchMasterPages("v4master", "v4customMaster", "v15master", "v15customMaster", "seattle.master");
					}
				}
			}
			this.m_uiVersion = value;
		}

		// Token: 0x17004AC0 RID: 19136
		// (get) Token: 0x0600F346 RID: 62278 RVA: 0x005F3125 File Offset: 0x005F1325
		// (set) Token: 0x0600F347 RID: 62279 RVA: 0x005F3128 File Offset: 0x005F1328
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("Deferred site upgrade removes the need for this.")]
		[ClientCallable]
		public bool UIVersionConfigurationEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x0600F348 RID: 62280 RVA: 0x005F312C File Offset: 0x005F132C
		internal void SwitchMasterPages(string strOldMaster, string strOldCustom, string strNewMaster, string strNewCustom, string strDefault)
		{
			this.InitWeb();
			string text;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(this.MasterUrl, this.ServerRelativeUrl))
			{
				try
				{
					text = this.GetWebRelativeUrlFromUrl(this.MasterUrl);
					goto IL_0039;
				}
				catch (ArgumentException)
				{
					text = this.MasterUrl;
					goto IL_0039;
				}
			}
			text = this.MasterUrl;
			IL_0039:
			string text2;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsStartsWith(this.CustomMasterUrl, this.ServerRelativeUrl))
			{
				try
				{
					text2 = this.GetWebRelativeUrlFromUrl(this.CustomMasterUrl);
					goto IL_006C;
				}
				catch (ArgumentException)
				{
					text2 = this.CustomMasterUrl;
					goto IL_006C;
				}
			}
			text2 = this.CustomMasterUrl;
			IL_006C:
			this.AllProperties[strOldMaster] = text;
			this.AllProperties[strOldCustom] = text2;
			if (string.IsNullOrEmpty(this.Properties[strNewMaster]))
			{
				SPList catalog = this.GetCatalog(SPListTemplateType.MasterPageCatalog);
				if (catalog == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					string serverRelativeUrl = this.ServerRelativeUrl;
					stringBuilder.Append(serverRelativeUrl);
					if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
					{
						stringBuilder.Append("/");
					}
					stringBuilder.Append("_catalogs/masterpage");
					throw new SPException(SPResource.GetString("MasterPageGalleryNotFoundError", new object[] { stringBuilder.ToString() }));
				}
				string text3 = catalog.RootFolder.ServerRelativeUrl + "/" + strDefault;
				SPFile file = this.GetFile(text3);
				if (file == null || !file.Exists)
				{
					throw new SPException(SPResource.GetString("DefaultMasterPageNotFoundError", new object[] { text3 }));
				}
				this.MasterUrl = text3;
			}
			else
			{
				this.MasterUrl = this.GetServerRelativeUrlFromUrl(this.AllProperties[strNewMaster] as string);
			}
			if (!string.IsNullOrEmpty(this.AllProperties[strNewCustom] as string))
			{
				this.CustomMasterUrl = this.GetServerRelativeUrlFromUrl(this.AllProperties[strNewCustom] as string);
				return;
			}
			this.CustomMasterUrl = this.MasterUrl;
		}

		// Token: 0x0600F349 RID: 62281 RVA: 0x005F33E0 File Offset: 0x005F15E0
		internal void ClearMasterCssCaches()
		{
			Microsoft.SharePoint.Utilities.SPUtility.ValidateFormDigest();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(this.Site.ID))
				{
					SPWeb spweb = spsite.OpenWeb(this.ID);
					SPWebCollection subwebsForCurrentUser = spweb.GetSubwebsForCurrentUser();
					foreach (object obj in subwebsForCurrentUser)
					{
						SPWeb spweb2 = (SPWeb)obj;
						if (!spweb2.IsAppWeb)
						{
							spweb2.Close();
						}
						else
						{
							SPWeb spweb3 = spweb2;
							spweb3.ClientTag += 1;
							spweb2.Update();
							spweb2.Close();
						}
					}
					spweb.Close();
				}
			});
		}

		// Token: 0x17004AC1 RID: 19137
		// (get) Token: 0x0600F34A RID: 62282 RVA: 0x005F33F9 File Offset: 0x005F15F9
		// (set) Token: 0x0600F34B RID: 62283 RVA: 0x005F3407 File Offset: 0x005F1607
		public short ClientTag
		{
			get
			{
				this.InitWebPublic();
				return this.m_clientTag;
			}
			set
			{
				this.InitWeb();
				this.m_clientTag = value;
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004AC2 RID: 19138
		// (get) Token: 0x0600F34C RID: 62284 RVA: 0x005F341D File Offset: 0x005F161D
		// (set) Token: 0x0600F34D RID: 62285 RVA: 0x005F3451 File Offset: 0x005F1651
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public Guid FileDialogPostProcessorId
		{
			get
			{
				if (this.AllProperties.ContainsKey("vti_filedialogpostprocessorid"))
				{
					return new Guid(this.AllProperties["vti_filedialogpostprocessorid"] as string);
				}
				return Guid.Empty;
			}
			set
			{
				if (value != Guid.Empty)
				{
					this.AllProperties["vti_filedialogpostprocessorid"] = value.ToString("B");
					return;
				}
				this.AllProperties.Remove("vti_filedialogpostprocessorid");
			}
		}

		// Token: 0x17004AC3 RID: 19139
		// (get) Token: 0x0600F34E RID: 62286 RVA: 0x005F348D File Offset: 0x005F168D
		// (set) Token: 0x0600F34F RID: 62287 RVA: 0x005F34BC File Offset: 0x005F16BC
		public string CustomUploadPage
		{
			get
			{
				if (this.AllProperties.ContainsKey("vti_customuploadpage"))
				{
					return this.AllProperties["vti_customuploadpage"] as string;
				}
				return string.Empty;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					this.AllProperties["vti_customuploadpage"] = value;
					return;
				}
				this.AllProperties.Remove("vti_customuploadpage");
			}
		}

		// Token: 0x0600F350 RID: 62288 RVA: 0x005F34E8 File Offset: 0x005F16E8
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareObject", ID = "3291621c-f15c-4a9d-ab1e-179fc1f4b8a6")]
		[ClientCallable]
		internal static SharingResult ShareObject(string url, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles)
		{
			return SPWeb.UnsafeShareObject(url, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody, useSimplifiedRoles, false);
		}

		// Token: 0x0600F351 RID: 62289 RVA: 0x005F350C File Offset: 0x005F170C
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.UnshareObject", ID = "971e0ccb-7370-43fe-a3df-06a84f450d28")]
		internal static SharingResult UnsafeShareObject(string url, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles, bool bypassNoScriptCheck)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "Role", roleValue },
				{ "propagateAcl", propagateAcl },
				{ "sendEmail", sendEmail },
				{ "includeAnonymousLinkInEmail", includeAnonymousLinkInEmail }
			};
			SharingResult sharingResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.ShareObject", TaggingUtilities.ReserveTag(6907906U), TaggingUtilities.ReserveTag(6907907U), TaggingUtilities.ReserveTag(6907908U), SPLogType.Engagement, dictionary))
			{
				SharingResult sharingResult = null;
				try
				{
					try
					{
						ULS.SendTraceTag(16843279U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Calling SPWeb.GetObjectSharingContext with Url = {0} and bypassNoScriptCheck = {1}", new object[] { url, bypassNoScriptCheck });
						ObjectSharingContext objectSharingContext = SPWeb.UnsafeGetObjectSharingContext(url, groupId, useSimplifiedRoles, bypassNoScriptCheck, false);
						SPContext.Current.RegisterForDisposal(objectSharingContext);
						if (!SPSharingUtility.IsLegacySharingUrl(url))
						{
							if (objectSharingContext.IsPersonalSiteDocLib)
							{
								ULS.SendTraceTag(19922977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.UnsafeShareObject: UnsafeShareObject called to share ODB DocLib");
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19922978U), "Sharing ODB DocLib is not allowed.", null);
								throw new NotSupportedException();
							}
							if (objectSharingContext.IsPersonalSiteWeb)
							{
								ULS.SendTraceTag(19922979U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.UnsafeShareObject: UnsafeShareObject called to share ODB web");
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19923008U), "Sharing ODB web is not allowed.", null);
								throw new NotSupportedException();
							}
						}
						sharingResult = SPWeb.ShareObjectInternal(objectSharingContext, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody);
						if (objectSharingContext.IsPersonalSiteDocLib)
						{
							ULS.SendTraceTag(18096129U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.UnsafeShareObject: Personal site doc lib was shared.");
							SPReliabilityMonitorBase.WriteUsageTag(18356312U, "Personal site doc lib shared", null, default(Guid), null, null);
						}
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>
						{
							{ "shareMode", sharingResult.ShareMode },
							{ "objectType", objectSharingContext.UIMode },
							{ "numberOfExternalUsers", sharingResult.NumberOfExternalUsers },
							{ "numberOfGroups", sharingResult.NumberOfGroups },
							{ "numberOfUsers", sharingResult.NumberOfUsers },
							{
								"webTemplate",
								(objectSharingContext.Web != null) ? objectSharingContext.Web.WebTemplateId : (-1)
							},
							{
								"isCrossSiteRequest",
								objectSharingContext.Web != null && objectSharingContext.Web.ID != SPContext.Current.Web.ID
							}
						};
						spreliabilityMonitor.Success(dictionary2);
					}
					catch (SPQueryThrottledException ex)
					{
						sharingResult = new SharingResult(ex.Message, SharingOperationStatusCode.UnknowError);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755107U), ex, null);
					}
					catch (SPException ex2)
					{
						if (sharingResult == null)
						{
							sharingResult = new SharingResult();
						}
						sharingResult.ErrorMessage = ex2.Message;
						int errorCode = ex2.ErrorCode;
						if (errorCode <= -2130575327)
						{
							if (errorCode <= -2147023556)
							{
								if (errorCode == -2147352566)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798664U), ex2, null);
									sharingResult.StatusCode = SharingOperationStatusCode.TooManyChildItemsWithUniqueScopes;
									sharingResult.ErrorMessage = SPSharingUtility.GetResourceString("aclinv_ErrorMsg_TooManySubscopes", new object[0]);
									goto IL_05F4;
								}
								if (errorCode == -2147024684)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992845U), ex2, null);
									sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
									goto IL_05F4;
								}
								if (errorCode != -2147023556)
								{
									goto IL_05B3;
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202646U), ex2, null);
								sharingResult.StatusCode = SharingOperationStatusCode.ListUniqueScopesExceeded;
								goto IL_05F4;
							}
							else if (errorCode != -2147023080)
							{
								if (errorCode == -2146232832)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755136U), ex2, null);
									sharingResult.StatusCode = SharingOperationStatusCode.NestedGroupsNotSupported;
									goto IL_05F4;
								}
								switch (errorCode)
								{
								case -2130575336:
								case -2130575335:
								case -2130575334:
								case -2130575333:
								case -2130575332:
								case -2130575331:
								case -2130575330:
								case -2130575329:
								case -2130575328:
								case -2130575327:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24164578U), ex2, null);
									sharingResult.StatusCode = SharingOperationStatusCode.InvalidValue;
									goto IL_05F4;
								default:
									goto IL_05B3;
								}
							}
						}
						else if (errorCode <= -2130575260)
						{
							if (errorCode != -2130575282)
							{
								if (errorCode == -2130575276)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957709U), "SPWeb.ShareObject: User does not exist", null);
									sharingResult.StatusCode = SharingOperationStatusCode.UserDoesNotExist;
									goto IL_05F4;
								}
								if (errorCode != -2130575260)
								{
									goto IL_05B3;
								}
							}
						}
						else if (errorCode <= -2130575132)
						{
							switch (errorCode)
							{
							case -2130575252:
							case -2130575251:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20205982U), ex2, null);
								sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
								goto IL_05F4;
							default:
								switch (errorCode)
								{
								case -2130575139:
								case -2130575138:
									sharingResult.StatusCode = SharingOperationStatusCode.CrossSiteRequestNotSupported;
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6940751U), "SPWeb.ShareObject: Unable to use SPRemoteWeb.", null);
									goto IL_05F4;
								case -2130575137:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6940752U), "SPWeb.ShareObject: Insufficient permissions.", null);
									sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
									goto IL_05F4;
								case -2130575136:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6940750U), "SPWeb.ShareObject: No resolved users", null);
									sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
									goto IL_05F4;
								case -2130575135:
								case -2130575134:
									goto IL_05B3;
								case -2130575133:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18384913U), "SPWeb.ShareObject: Email body too long.", null);
									sharingResult.StatusCode = SharingOperationStatusCode.EmailBodyTooLong;
									goto IL_05F4;
								case -2130575132:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19277659U), ex2, dictionary);
									sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
									goto IL_05F4;
								default:
									goto IL_05B3;
								}
								break;
							}
						}
						else if (errorCode != -2130245277 && errorCode != -2130239147)
						{
							goto IL_05B3;
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24164577U), ex2, null);
						sharingResult.StatusCode = SharingOperationStatusCode.QuotaExceeded;
						goto IL_05F4;
						IL_05B3:
						ULS.SendTraceTag(20288723U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected SPException while sharing object. Exception: {0}", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6940753U), ex2, null);
						sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
						IL_05F4:;
					}
					catch (NotSupportedException ex3)
					{
						sharingResult = new SharingResult(ex3.Message, SharingOperationStatusCode.ObjectNotSupported);
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755137U), ex3, null);
					}
					catch (InvalidOperationException ex4)
					{
						ShareByLinkFailureReason shareByLinkFailureReason;
						if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex4, out shareByLinkFailureReason))
						{
							switch (shareByLinkFailureReason)
							{
							case ShareByLinkFailureReason.ForceCheckoutEditLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738056U), "ForceCheckoutEditLink", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.Disabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738057U), "ShareByLink Disabled", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.NotSupportedByWOPI:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738058U), "NotSupportedByWOPI", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.ListItemNotFound:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738059U), ex4, null);
								goto IL_09D1;
							case ShareByLinkFailureReason.ParentListIsPrivate:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738061U), "ParentListIsPrivate", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.DocLibIsCatalog:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738062U), "DocLibIsCatalog", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.IRMIsEnabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738063U), "IRMIsEnabled", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.NonClaimsWebapp:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738064U), "NonClaimsWebapp", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.ParentListIsNull:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738065U), ex4, null);
								goto IL_09D1;
							case ShareByLinkFailureReason.RoledefinitionNotFound:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738066U), ex4, null);
								goto IL_09D1;
							case ShareByLinkFailureReason.ListItemNotShareableByLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738060U), ex4, null);
								goto IL_09D1;
							case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738069U), "DocumentIsProtectedByDLP", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738067U), "AnonymousEditLinkNotAllowedByTenant", null);
								goto IL_09D1;
							case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738068U), "UserBlockedByWhoCanShareSettings", null);
								goto IL_09D1;
							}
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738070U), ex4, null);
						}
						else if (ex4.Data != null && ex4.Data.Contains(ObjectSharingContext.ShareFailureKey))
						{
							ObjectSharingContext.ShareFailure valueOrDefault = (ex4.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?).GetValueOrDefault();
							ObjectSharingContext.ShareFailure? shareFailure;
							if (shareFailure != null)
							{
								switch (valueOrDefault)
								{
								case ObjectSharingContext.ShareFailure.InvitationNotSent:
									if (ex4.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex4.Data[ObjectSharingContext.ExpectedShareFailureKey])
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20514013U), ex4, null);
										goto IL_09D1;
									}
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755138U), ex4, null);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780175U), ex4, null);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.SharingAnonymousLink:
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22902609U), ex4, null);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.SharingToBlockedDomain:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508169U), ex4, dictionary);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.SharingToInvalidEmail:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508170U), ex4, dictionary);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508171U), ex4, dictionary);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508172U), ex4, dictionary);
									goto IL_09D1;
								case ObjectSharingContext.ShareFailure.InvalidPermissionLevel:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508173U), ex4, dictionary);
									goto IL_09D1;
								}
							}
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755139U), ex4, null);
						}
						else
						{
							ULS.SendTraceTag(20288724U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected InvalidOperationException while sharing object. Exception: {0}", new object[] { ex4 });
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19755140U), ex4, null);
						}
						IL_09D1:
						sharingResult = new SharingResult(ex4.Message, SharingOperationStatusCode.UnknowError);
					}
					catch (UnauthorizedAccessException ex5)
					{
						sharingResult = new SharingResult(ex5.Message, SharingOperationStatusCode.AccessDenied);
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19755141U), ex5, null);
					}
					catch (Exception ex6)
					{
						if (sharingResult == null)
						{
							sharingResult = new SharingResult();
						}
						sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
						sharingResult.ErrorMessage = ex6.Message;
						spreliabilityMonitor.UnexpectedFailure(ex6, null);
					}
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(20288725U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while sharing object. Exception: {0}", new object[] { ex7 });
				}
				sharingResult2 = sharingResult;
			}
			return sharingResult2;
		}

		// Token: 0x0600F352 RID: 62290 RVA: 0x005F4050 File Offset: 0x005F2250
		[ClientCallable]
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ForwardObjectLink", AlternateNotImplemented = true, ID = "f9c5df38-4ea4-4ac7-b4d9-c91a524799e5")]
		internal static SharingResult ForwardObjectLink(string url, string peoplePickerInput, string emailSubject, string emailBody)
		{
			SharingResult sharingResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.ForwardObjectLink", TaggingUtilities.ReserveTag(7639577U), TaggingUtilities.ReserveTag(7639578U), TaggingUtilities.ReserveTag(7639579U), SPLogType.Engagement, null))
			{
				SharingResult sharingResult = null;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				try
				{
					ObjectSharingContext objectSharingContext = SPWeb.GetObjectSharingContext(url, 0, false, false);
					SPContext.Current.RegisterForDisposal(objectSharingContext);
					dictionary.Add("WebId", objectSharingContext.Web.ID);
					dictionary.Add("SiteId", objectSharingContext.Web.Site.ID);
					sharingResult = SPWeb.ForwardObjectLinkInternal(objectSharingContext, peoplePickerInput, emailSubject, emailBody);
					spreliabilityMonitor.Success(dictionary);
				}
				catch (SPException ex)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.ErrorMessage = ex.Message;
					switch (ex.ErrorCode)
					{
					case -2130575139:
					case -2130575138:
						sharingResult.StatusCode = SharingOperationStatusCode.CrossSiteRequestNotSupported;
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7639581U), "SPWeb.ForwardObjectLink: Unable to use SPRemoteWeb.", dictionary);
						break;
					case -2130575137:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7639582U), "SPWeb.ForwardObjectLink: Insufficient permissions.", dictionary);
						sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
						break;
					case -2130575136:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7639580U), "SPWeb.ForwardObjectLink: No resolved users", dictionary);
						sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
						break;
					default:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7639583U), ex, dictionary);
						sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
						break;
					}
				}
				catch (InvalidOperationException ex2)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex2.Message;
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16814356U), "SPWeb.ForwardObjectLink: Invalid operation exception.", dictionary);
				}
				catch (Exception ex3)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex3.Message;
					spreliabilityMonitor.UnexpectedFailure(ex3, dictionary);
				}
				sharingResult2 = sharingResult;
			}
			return sharingResult2;
		}

		// Token: 0x0600F353 RID: 62291 RVA: 0x005F428C File Offset: 0x005F248C
		internal static SharingResult ShareObjectInternal(ObjectSharingContext context, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody)
		{
			ArrayList pickerEntities = SPSharingUtility.GetPickerEntities(context.PickerSettings, peoplePickerInput);
			if (pickerEntities.Count == 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPWeb.ShareObjectInternal: no resolved users. ShareByEmailEnabled: {0}, CanPickerAcceptAnyEmail: {1} PickerInput: {2}", new object[]
				{
					context.Settings.ShareByEmailEnabled,
					context.PickerSettings.AcceptAnyEmailAddresses,
					peoplePickerInput
				});
				ULS.SendTraceTag(6890643U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
				SPReliabilityMonitorBase.WriteFailureTag(6890644U, text, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				throw new SPException(text, -2130575136);
			}
			return context.Share(pickerEntities, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody, roleValue, propagateAcl);
		}

		// Token: 0x0600F354 RID: 62292 RVA: 0x005F433C File Offset: 0x005F253C
		[ClientCallable]
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.UnshareObject", ID = "a83b36f4-237a-4362-9443-3d3a576b430c")]
		internal static SharingResult UnshareObject(string url)
		{
			SharingResult sharingResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.UnshareObject", TaggingUtilities.ReserveTag(7443343U), TaggingUtilities.ReserveTag(7443344U), TaggingUtilities.ReserveTag(7443345U), SPLogType.Engagement, null))
			{
				SharingResult sharingResult = null;
				Exception ex = null;
				try
				{
					ObjectSharingContext objectSharingContext = SPWeb.GetObjectSharingContext(url, 0, false, false);
					SPContext.Current.RegisterForDisposal(objectSharingContext);
					sharingResult = objectSharingContext.Unshare();
				}
				catch (Exception ex2)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex2.Message;
					ex = ex2;
				}
				switch (sharingResult.StatusCode)
				{
				case SharingOperationStatusCode.AccessDenied:
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7443346U), "SPWeb.UnshareObject: Insufficient permissions.", null);
					goto IL_00BB;
				case SharingOperationStatusCode.CompletedSuccessfully:
					spreliabilityMonitor.Success(null);
					goto IL_00BB;
				}
				spreliabilityMonitor.UnexpectedFailure(ex, null);
				IL_00BB:
				sharingResult2 = sharingResult;
			}
			return sharingResult2;
		}

		// Token: 0x0600F355 RID: 62293 RVA: 0x005F4434 File Offset: 0x005F2634
		internal static SharingResult ForwardObjectLinkInternal(ObjectSharingContext context, string peoplePickerInput, string emailSubject, string emailBody)
		{
			ArrayList pickerEntities = SPSharingUtility.GetPickerEntities(context.PickerSettings, peoplePickerInput);
			if (pickerEntities.Count == 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPWeb.ForwardObjectLinkInternal: no resolved users. ShareByEmailEnabled: {0}, CanPickerAcceptAnyEmail: {1} PickerInput: {2}", new object[]
				{
					context.Settings.ShareByEmailEnabled,
					context.PickerSettings.AcceptAnyEmailAddresses,
					peoplePickerInput
				});
				ULS.SendTraceTag(7639584U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
				SPReliabilityMonitorBase.WriteFailureTag(7639585U, text, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				throw new SPException(text, -2130575136);
			}
			return context.ShareNoAcl(pickerEntities, emailSubject, emailBody);
		}

		// Token: 0x0600F356 RID: 62294 RVA: 0x005F44DA File Offset: 0x005F26DA
		[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "948c346c-d1e3-406a-b87e-ea1a2ba2e8ad")]
		internal static ObjectSharingContext GetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles)
		{
			return SPWeb.GetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles, true);
		}

		// Token: 0x0600F357 RID: 62295 RVA: 0x005F44E5 File Offset: 0x005F26E5
		[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "fa4ed20d-05a4-4436-a167-341aa0eec39d")]
		internal static ObjectSharingContext GetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles, bool retrieveSharingInformation)
		{
			return SPWeb.UnsafeGetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles, false, retrieveSharingInformation);
		}

		// Token: 0x0600F358 RID: 62296 RVA: 0x005F44F1 File Offset: 0x005F26F1
		[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "340a3bb9-3bc8-42ee-917c-475878d5f169")]
		internal static ObjectSharingContext UnsafeGetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles, bool bypassNoScriptCheck)
		{
			return SPWeb.UnsafeGetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles, false, true);
		}

		// Token: 0x0600F359 RID: 62297 RVA: 0x005F4500 File Offset: 0x005F2700
		[PoundPercentUnsafe(Message = "Create SharingInput and use GetObjectSharingContextInternal instead", ID = "7447d023-530f-43d1-89ed-d650c5d9b33d")]
		internal static ObjectSharingContext UnsafeGetObjectSharingContext(string objectUrl, int groupId, bool useSimplifiedRoles, bool bypassNoScriptCheck, bool retrieveSharingInformation)
		{
			objectUrl = SPHttpUtility.UrlPathDecode(objectUrl, true);
			SharingInput sharingInput = SharingInput.CreateSharingInputFromPath(SPContext.Current.HttpRequestContext, objectUrl, groupId, useSimplifiedRoles);
			if (SPSharingUtility.IsCrossSiteRequest(sharingInput.Web, SPContext.Current.Web))
			{
				SPReliabilityMonitorBase.WriteUsageTag(6890645U, string.Format(CultureInfo.InvariantCulture, "SPWeb.GetObjectSharingContext: Attempting to retrieve contex cross-site for url: {0}", new object[] { objectUrl }), null, default(Guid), null, null);
				string text = SPRemoteWeb.GenerateCacheKey(objectUrl);
				if (SPContext.Current.GetCachedWeb(text) == null)
				{
					SPContext.Current.CacheWeb(text, sharingInput.Web);
				}
				try
				{
					bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowUnSafeRemoteWebs);
					if (bypassNoScriptCheck && !flag)
					{
						throw new NotImplementedException("AllowUnSafeRemoteWebs flight is disabled and bypassNoScriptCheck is set to true");
					}
					if (flag)
					{
						SPRemoteWeb spremoteWeb = (bypassNoScriptCheck ? SPRemoteWeb.CreateUnsafeRemoteWeb(objectUrl) : new SPRemoteWeb(objectUrl));
						return spremoteWeb.GetObjectSharingContext(sharingInput, retrieveSharingInformation);
					}
					SPRemoteWeb spremoteWeb2 = new SPRemoteWeb(objectUrl);
					return spremoteWeb2.GetObjectSharingContext(sharingInput, retrieveSharingInformation);
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(6670481U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPWeb.GetObjectSharingContext: Failed to create SPRemoteWeb at {0} Exception: {1}", new object[] { objectUrl, ex });
					SPReliabilityMonitorBase.WriteFailureTag(6670482U, string.Format(CultureInfo.InvariantCulture, "SPWeb.GetObjectSharingContext: Failed to create SPRemoteWeb at {0} Exception: {1}", new object[] { objectUrl, ex }), null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					throw;
				}
			}
			SPReliabilityMonitorBase.WriteUsageTag(6890646U, string.Format(CultureInfo.InvariantCulture, "SPWeb.GetObjectSharingContext: Fetching site contex for url: {0}", new object[] { objectUrl }), null, default(Guid), null, null);
			return SPWeb.GetObjectSharingContextInternal(sharingInput, retrieveSharingInformation);
		}

		// Token: 0x0600F35A RID: 62298 RVA: 0x005F46BC File Offset: 0x005F28BC
		internal static ObjectSharingContext GetObjectSharingContextInternal(SharingInput input, bool retrieveSharingInformation)
		{
			ObjectSharingContext objectSharingContext = new ObjectSharingContext(input, retrieveSharingInformation);
			objectSharingContext.ProcessOnLoad();
			objectSharingContext.Initialize();
			return objectSharingContext;
		}

		// Token: 0x0600F35B RID: 62299 RVA: 0x005F46E0 File Offset: 0x005F28E0
		internal static bool IsOfficeClient2016Request()
		{
			bool flag = HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(HttpContext.Current.Request.UserAgent) && HttpContext.Current.Request.UserAgent.IndexOf("Microsoft Office/16.", StringComparison.OrdinalIgnoreCase) > -1;
			if (SPKillSwitch.IsActivated(SPWeb.FilterOutlookFromOfficeClient2016KillSwitchID, "01/10/2018", "FilterOutlookFromOfficeClient2016"))
			{
				return flag;
			}
			return flag && HttpContext.Current.Request.UserAgent.IndexOf("Microsoft Outlook", StringComparison.OrdinalIgnoreCase) == -1 && HttpContext.Current.Request.UserAgent.IndexOf("MAPI", StringComparison.OrdinalIgnoreCase) == -1;
		}

		// Token: 0x0600F35C RID: 62300 RVA: 0x005F4790 File Offset: 0x005F2990
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.GetObjectSharingSettings instead", ID = "4bcbe76a-35bb-4faa-b586-f2e518db2349")]
		[ClientCallable]
		internal static ObjectSharingSettings GetObjectSharingSettings(string objectUrl, int groupId, bool useSimplifiedRoles)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "objectUrl", objectUrl },
				{ "groupId", groupId },
				{ "useSimplifiedRoles", useSimplifiedRoles }
			};
			ObjectSharingSettings settings;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWeb.GetObjectSharingSettings", TaggingUtilities.ReserveTag(7133184U), TaggingUtilities.ReserveTag(7133185U), TaggingUtilities.ReserveTag(7133186U), SPLogType.Engagement, dictionary))
			{
				try
				{
					try
					{
						ObjectSharingContext objectSharingContext = SPWeb.GetObjectSharingContext(objectUrl, groupId, useSimplifiedRoles);
						SPContext.Current.RegisterForDisposal(objectSharingContext);
						if (objectSharingContext.IsPersonalSiteDocLib)
						{
							ULS.SendTraceTag(18096132U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetObjectSharingSettings: Retrieved object sharing settings for personal site DocLib.");
							SPReliabilityMonitorBase.WriteUsageTag(18356313U, "Retrieved object sharing settings for personal site DocLib.", null, default(Guid), null, null);
						}
						if (SPWeb.IsOfficeClient2016Request())
						{
							SharingLinkKind defaultShareLinkType = objectSharingContext.Settings.DefaultShareLinkType;
							if (defaultShareLinkType == SharingLinkKind.Direct)
							{
								objectSharingContext.Settings.CanCurrentUserManageReadonlyLink = false;
								objectSharingContext.Settings.CanCurrentUserManageReadWriteLink = false;
								objectSharingContext.Settings.CanCurrentUserRetrieveReadonlyLink = false;
								objectSharingContext.Settings.CanCurrentUserRetrieveReadWriteLink = false;
								objectSharingContext.Settings.CanCurrentUserManageOrganizationReadonlyLink = false;
								objectSharingContext.Settings.CanCurrentUserManageOrganizationReadWriteLink = false;
								objectSharingContext.Settings.CanCurrentUserRetrieveOrganizationReadonlyLink = false;
								objectSharingContext.Settings.CanCurrentUserRetrieveOrganizationReadWriteLink = false;
							}
							else if (defaultShareLinkType == SharingLinkKind.OrganizationEdit || defaultShareLinkType == SharingLinkKind.OrganizationView)
							{
								objectSharingContext.Settings.CanCurrentUserManageReadonlyLink = false;
								objectSharingContext.Settings.CanCurrentUserManageReadWriteLink = false;
								objectSharingContext.Settings.CanCurrentUserRetrieveReadonlyLink = false;
								objectSharingContext.Settings.CanCurrentUserRetrieveReadWriteLink = false;
							}
							ULS.SendTraceTag(25215640U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetObjectSharingSettings: Change ObjectSharingSettings to apply DefaultLinkType tenant policy {0} in request via Office 2016 client for document {1}.", new object[]
							{
								defaultShareLinkType.ToString(),
								objectUrl
							});
						}
						spreliabilityMonitor.Success(null);
						settings = objectSharingContext.Settings;
					}
					catch (UnauthorizedAccessException ex)
					{
						ULS.SendTraceTag(20288726U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected UnauthorizedAccessException while getting ObjectSharingSettings. Exception: {0}", new object[] { ex });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20022337U), ex, null);
						throw;
					}
					catch (SPException ex2)
					{
						switch (ex2.ErrorCode)
						{
						case -2130575139:
						case -2130575138:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20022338U), ex2, null);
							break;
						default:
							ULS.SendTraceTag(20288727U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Unexpected SPException while getting ObjectSharingSettings. Exception: {0}", new object[] { ex2 });
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20022339U), ex2, null);
							break;
						}
						throw;
					}
					catch (Exception ex3)
					{
						spreliabilityMonitor.UnexpectedFailure(ex3, null);
						throw;
					}
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(20288728U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while getting ObjectSharingSettings. Exception: {0}", new object[] { ex4 });
					throw;
				}
			}
			return settings;
		}

		// Token: 0x0600F35D RID: 62301 RVA: 0x005F4ABC File Offset: 0x005F2CBC
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "9e679bb2-f32c-4039-96ee-1e9cfe457c2b")]
		[ClientCallable]
		internal static string CreateAnonymousLink(string url, bool isEditLink)
		{
			return SPWeb.CreateAnonymousLink(url, isEditLink, null);
		}

		// Token: 0x0600F35E RID: 62302 RVA: 0x005F4AC6 File Offset: 0x005F2CC6
		[ClientCallable(Name = "CreateAnonymousLinkWithExpiration")]
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "ed870ebd-ab7e-4e49-a972-febaed13fd88")]
		internal static string CreateAnonymousLink(string url, bool isEditLink, string expirationString)
		{
			return SPWeb.UnsafeCreateAnonymousLink(url, isEditLink, expirationString, false);
		}

		// Token: 0x0600F35F RID: 62303 RVA: 0x005F4AD4 File Offset: 0x005F2CD4
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "d6c74391-b633-4636-97fc-11087d421bf2")]
		internal static string UnsafeCreateAnonymousLink(string url, bool isEditLink, string expirationString, bool bypassNoScriptCheck)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Creating anonymous link", TaggingUtilities.ReserveTag(6907909U), TaggingUtilities.ReserveTag(6907910U), TaggingUtilities.ReserveTag(6907911U), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } }))
			{
				DateTime? dateTime = null;
				if (expirationString != null)
				{
					string[] array = new string[] { "yyyy-MM-ddTHH:mm:ssK", "yyyyMMddTHHmmssK" };
					try
					{
						dateTime = new DateTime?(DateTime.ParseExact(expirationString, array, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToUniversalTime());
					}
					catch (FormatException ex)
					{
						ULS.SendTraceTag(7451851U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception while parsing date/time string for link expiration. An incorrect format was provided in the string: {0} Exception: {1}", new object[] { expirationString, ex.Message });
						throw new FormatException(ex.Message);
					}
				}
				try
				{
					try
					{
						using (ObjectSharingContext objectSharingContext = SPWeb.UnsafeGetObjectSharingContext(url, 0, true, bypassNoScriptCheck, false))
						{
							SPWeb web = objectSharingContext.Web;
							if (web.Site.CompatibilityLevel < 15)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7616155U), "Create link called in 14 mode", null);
								throw new NotImplementedException();
							}
							string text = objectSharingContext.CreateOrDestroyLink(true, isEditLink, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, dateTime);
							spreliabilityMonitor.Success(null);
							text2 = text;
						}
					}
					catch (InvalidOperationException ex2)
					{
						ULS.SendTraceTag(20763465U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Invalid Operation Exception - url: {0}", new object[] { url });
						ShareByLinkFailureReason shareByLinkFailureReason;
						if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex2, out shareByLinkFailureReason))
						{
							switch (shareByLinkFailureReason)
							{
							case ShareByLinkFailureReason.ForceCheckoutEditLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709965U), "ForceCheckoutEditLink", null);
								goto IL_0349;
							case ShareByLinkFailureReason.Disabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709966U), "ShareByLink Disabled", null);
								goto IL_0349;
							case ShareByLinkFailureReason.NotSupportedByWOPI:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709967U), "NotSupportedByWOPI", null);
								goto IL_0349;
							case ShareByLinkFailureReason.ListItemNotFound:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709968U), ex2, null);
								goto IL_0349;
							case ShareByLinkFailureReason.ParentListIsPrivate:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709969U), "ParentListIsPrivate", null);
								goto IL_0349;
							case ShareByLinkFailureReason.DocLibIsCatalog:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709970U), "DocLibIsCatalog", null);
								goto IL_0349;
							case ShareByLinkFailureReason.IRMIsEnabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709971U), "IRMIsEnabled", null);
								goto IL_0349;
							case ShareByLinkFailureReason.NonClaimsWebapp:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709972U), "NonClaimsWebapp", null);
								goto IL_0349;
							case ShareByLinkFailureReason.ParentListIsNull:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709973U), ex2, null);
								goto IL_0349;
							case ShareByLinkFailureReason.RoledefinitionNotFound:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709974U), ex2, null);
								goto IL_0349;
							case ShareByLinkFailureReason.ListItemNotShareableByLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931870U), ex2, null);
								goto IL_0349;
							case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19972827U), "DocumentIsProtectedByDLP", null);
								goto IL_0349;
							case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19961364U), "AnonymousEditLinkNotAllowedByTenant", null);
								goto IL_0349;
							case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19961365U), "UserBlockedByWhoCanShareSettings", null);
								goto IL_0349;
							}
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709975U), ex2, null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709976U), ex2, null);
						}
						IL_0349:
						throw;
					}
					catch (FileNotFoundException ex3)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18739657U), ex3, null);
						throw;
					}
					catch (DirectoryNotFoundException ex4)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273167U), ex4, null);
						throw;
					}
					catch (UnauthorizedAccessException ex5)
					{
						ShareByLinkFailureReason shareByLinkFailureReason2;
						if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex5, out shareByLinkFailureReason2))
						{
							switch (shareByLinkFailureReason2)
							{
							case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931871U), "Access Denied : User is Anonymous Guest", null);
								break;
							case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931872U), "Access Denied : User does not have enough permissions", null);
								break;
							default:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931873U), ex5, null);
								break;
							}
						}
						else
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273168U), ex5, null);
						}
						throw;
					}
					catch (SPException ex6)
					{
						int errorCode = ex6.ErrorCode;
						if (errorCode <= -2130575306)
						{
							if (errorCode != -2147023080)
							{
								if (errorCode == -2146232060)
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20763466U), ex6, null);
									goto IL_04E8;
								}
								if (errorCode != -2130575306)
								{
									goto IL_04D5;
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273171U), ex6, null);
								goto IL_04E8;
							}
						}
						else if (errorCode <= -2130575131)
						{
							if (errorCode != -2130575282)
							{
								switch (errorCode)
								{
								case -2130575132:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273169U), ex6, null);
									goto IL_04E8;
								case -2130575131:
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20013511U), ex6, null);
									goto IL_04E8;
								default:
									goto IL_04D5;
								}
							}
						}
						else if (errorCode != -2130245277 && errorCode != -2130239147)
						{
							goto IL_04D5;
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19273170U), ex6, null);
						goto IL_04E8;
						IL_04D5:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18739658U), ex6, null);
						IL_04E8:
						throw;
					}
					catch (NotImplementedException ex7)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067095U), ex7, null);
						throw;
					}
					catch (Exception ex8)
					{
						spreliabilityMonitor.UnexpectedFailure(ex8, null);
						throw;
					}
				}
				catch (Exception ex9)
				{
					ULS.SendTraceTag(20288729U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while creating anonymous link. Exception: {0}", new object[] { ex9 });
					throw;
				}
			}
			return text2;
		}

		// Token: 0x0600F360 RID: 62304 RVA: 0x005F5134 File Offset: 0x005F3334
		[ClientCallable]
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "0a11f1fa-f3c7-4504-b4bc-e1927b50cdf9")]
		internal static void DeleteAllAnonymousLinksForObject(string url)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Deleting anonymous links", TaggingUtilities.ReserveTag(7616156U), TaggingUtilities.ReserveTag(7616157U), TaggingUtilities.ReserveTag(7616158U), SPLogType.Engagement, null))
			{
				using (ObjectSharingContext objectSharingContext = SPWeb.GetObjectSharingContext(url, 0, true, false))
				{
					SPWeb web = objectSharingContext.Web;
					if (web.Site.CompatibilityLevel < 15)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7616159U), "Delete all links called in 14 mode", null);
						throw new NotImplementedException();
					}
					objectSharingContext.RemoveAllGuestLinksIfExists();
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x0600F361 RID: 62305 RVA: 0x005F51EC File Offset: 0x005F33EC
		[ClientCallable]
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "fedc7b4f-1326-4815-bf49-79dc272665e2")]
		internal static void DeleteAnonymousLinkForObject(string url, bool isEditLink, bool removeAssociatedSharingLinkGroup)
		{
			SPWeb.UnsafeDeleteAnonymousLinkForObject(url, isEditLink, false, removeAssociatedSharingLinkGroup);
		}

		// Token: 0x0600F362 RID: 62306 RVA: 0x005F51F7 File Offset: 0x005F33F7
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink", AlternateNotImplemented = true, ID = "382d4ca7-0eff-4673-908f-aa9bcc9b0444")]
		internal static void UnsafeDeleteAnonymousLinkForObject(string url, bool isEditLink, bool bypassNoScriptCheck)
		{
			SPWeb.UnsafeDeleteAnonymousLinkForObject(url, isEditLink, bypassNoScriptCheck, true);
		}

		// Token: 0x0600F363 RID: 62307 RVA: 0x005F5204 File Offset: 0x005F3404
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "c176d238-ee88-4899-b690-36a7e78dc204")]
		internal static void UnsafeDeleteAnonymousLinkForObject(string url, bool isEditLink, bool bypassNoScriptCheck, bool removeAssociatedSharingLinkGroup)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Deleting anonymous link", TaggingUtilities.ReserveTag(6907912U), TaggingUtilities.ReserveTag(6907913U), TaggingUtilities.ReserveTag(6907914U), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } }))
			{
				try
				{
					using (ObjectSharingContext objectSharingContext = SPWeb.UnsafeGetObjectSharingContext(url, 0, true, bypassNoScriptCheck, false))
					{
						SPWeb web = objectSharingContext.Web;
						if (web.Site.CompatibilityLevel < 15)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(7616160U), "Destroy link called in 14 mode", null);
							throw new NotImplementedException();
						}
						if (removeAssociatedSharingLinkGroup)
						{
							objectSharingContext.CreateOrDestroyLink(false, isEditLink, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
						}
						else
						{
							objectSharingContext.CreateOrDestroyLink(false, isEditLink);
						}
						spreliabilityMonitor.Success(null);
					}
				}
				catch (InvalidOperationException ex)
				{
					ShareByLinkFailureReason shareByLinkFailureReason;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out shareByLinkFailureReason))
					{
						switch (shareByLinkFailureReason)
						{
						case ShareByLinkFailureReason.ForceCheckoutEditLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709977U), "ForceCheckoutEditLink", null);
							break;
						case ShareByLinkFailureReason.Disabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709978U), "ShareByLink Disabled", null);
							break;
						case ShareByLinkFailureReason.NotSupportedByWOPI:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709979U), "NotSupportedByWOPI", null);
							break;
						case ShareByLinkFailureReason.ListItemNotFound:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709980U), ex, null);
							break;
						case ShareByLinkFailureReason.ParentListIsPrivate:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709981U), "ParentListIsPrivate", null);
							break;
						case ShareByLinkFailureReason.DocLibIsCatalog:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709982U), "DocLibIsCatalog", null);
							break;
						case ShareByLinkFailureReason.IRMIsEnabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709983U), "IRMIsEnabled", null);
							break;
						case ShareByLinkFailureReason.NonClaimsWebapp:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19709984U), "NonClaimsWebapp", null);
							break;
						case ShareByLinkFailureReason.ParentListIsNull:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709985U), ex, null);
							break;
						case ShareByLinkFailureReason.RoledefinitionNotFound:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709986U), ex, null);
							break;
						case ShareByLinkFailureReason.ListItemNotShareableByLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931874U), ex, null);
							break;
						default:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19709987U), ex, null);
							break;
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19710016U), ex, null);
					}
					throw;
				}
				catch (FileNotFoundException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19710017U), ex2, null);
					throw;
				}
				catch (UnauthorizedAccessException ex3)
				{
					ShareByLinkFailureReason shareByLinkFailureReason2;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex3, out shareByLinkFailureReason2))
					{
						switch (shareByLinkFailureReason2)
						{
						case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931875U), "Access Denied : User is Anonymous Guest", null);
							break;
						case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931904U), "Access Denied : User does not have enough permissions", null);
							break;
						default:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931905U), ex3, null);
							break;
						}
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19931906U), ex3, null);
					}
					throw;
				}
			}
		}

		// Token: 0x0600F364 RID: 62308 RVA: 0x005F556C File Offset: 0x005F376C
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "8a5870e1-3ffc-4b3b-bbfe-5b926d3a4509")]
		[ClientCallable]
		internal static string CreateOrganizationSharingLink(string url, bool isEditLink)
		{
			return SPWeb.UnsafeCreateOrganizationSharingLink(url, isEditLink, false);
		}

		// Token: 0x0600F365 RID: 62309 RVA: 0x005F5578 File Offset: 0x005F3778
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "951cedce-b42f-4ee3-96bf-6df4c79438b3")]
		internal static string UnsafeCreateOrganizationSharingLink(string url, bool isEditLink, bool bypassNoScriptCheck)
		{
			string text;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Creating organization sharing link", TaggingUtilities.ReserveTag(8201733U), TaggingUtilities.ReserveTag(8201734U), TaggingUtilities.ReserveTag(8201735U), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } }))
			{
				try
				{
					try
					{
						using (ObjectSharingContext objectSharingContext = SPWeb.UnsafeGetObjectSharingContext(url, 0, true, bypassNoScriptCheck, false))
						{
							SPWeb web = objectSharingContext.Web;
							if (!web.EnableCompanyWideSharingLinks)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20288730U), "EnableCompanyWideSharingLinks is false for the web", null);
								text = null;
							}
							else
							{
								if (web.Site.CompatibilityLevel < 15)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8201736U), "CreateOrganizationSharingLink called in 14 mode", null);
									throw new NotImplementedException();
								}
								string text2 = objectSharingContext.CreateOrDestroyLink(true, isEditLink, SPShareByLinkHelper.SharingType.Organization, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
								spreliabilityMonitor.Success(null);
								text = text2;
							}
						}
					}
					catch (InvalidOperationException ex)
					{
						ULS.SendTraceTag(20763467U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Invalid Operation Exception - url: {0}", new object[] { url });
						ShareByLinkFailureReason shareByLinkFailureReason;
						if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out shareByLinkFailureReason))
						{
							switch (shareByLinkFailureReason)
							{
							case ShareByLinkFailureReason.ForceCheckoutEditLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067096U), "ForceCheckoutEditLink", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.Disabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067097U), "ShareByLink Disabled", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.NotSupportedByWOPI:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067098U), "NotSupportedByWOPI", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.ListItemNotFound:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067099U), ex, null);
								goto IL_02B1;
							case ShareByLinkFailureReason.ParentListIsPrivate:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067101U), "ParentListIsPrivate", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.DocLibIsCatalog:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067102U), "DocLibIsCatalog", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.IRMIsEnabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067103U), "IRMIsEnabled", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.ParentListIsNull:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067104U), ex, null);
								goto IL_02B1;
							case ShareByLinkFailureReason.RoledefinitionNotFound:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067105U), ex, null);
								goto IL_02B1;
							case ShareByLinkFailureReason.ListItemNotShareableByLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067100U), ex, null);
								goto IL_02B1;
							case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067107U), "DocumentIsProtectedByDLP", null);
								goto IL_02B1;
							case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067106U), "UserBlockedByWhoCanShareSettings", null);
								goto IL_02B1;
							}
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067136U), ex, null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067137U), ex, null);
						}
						IL_02B1:
						throw;
					}
					catch (FileNotFoundException ex2)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067138U), ex2, null);
						throw;
					}
					catch (DirectoryNotFoundException ex3)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067139U), ex3, null);
						throw;
					}
					catch (UnauthorizedAccessException ex4)
					{
						ShareByLinkFailureReason shareByLinkFailureReason2;
						if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex4, out shareByLinkFailureReason2))
						{
							switch (shareByLinkFailureReason2)
							{
							case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067140U), "Access Denied : User is Anonymous Guest", null);
								break;
							case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067141U), "Access Denied : User does not have enough permissions", null);
								break;
							default:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067142U), ex4, null);
								break;
							}
						}
						else
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067143U), ex4, null);
						}
						throw;
					}
					catch (SPException ex5)
					{
						int errorCode = ex5.ErrorCode;
						if (errorCode <= -2130575282)
						{
							if (errorCode != -2147023080)
							{
								if (errorCode == -2130575306)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067146U), ex5, null);
									goto IL_0421;
								}
								if (errorCode != -2130575282)
								{
									goto IL_040E;
								}
							}
						}
						else
						{
							switch (errorCode)
							{
							case -2130575132:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067144U), ex5, null);
								goto IL_0421;
							case -2130575131:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067147U), ex5, null);
								goto IL_0421;
							default:
								if (errorCode != -2130245277 && errorCode != -2130239147)
								{
									goto IL_040E;
								}
								break;
							}
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067145U), ex5, null);
						goto IL_0421;
						IL_040E:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067148U), ex5, null);
						IL_0421:
						throw;
					}
					catch (NotImplementedException ex6)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067149U), ex6, null);
						throw;
					}
					catch (Exception ex7)
					{
						spreliabilityMonitor.UnexpectedFailure(ex7, null);
						throw;
					}
				}
				catch (Exception ex8)
				{
					ULS.SendTraceTag(20288731U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Exception occurred while creating organization sharing link. Exception: {0}", new object[] { ex8 });
					throw;
				}
			}
			return text;
		}

		// Token: 0x0600F366 RID: 62310 RVA: 0x005F5AF8 File Offset: 0x005F3CF8
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "a90af5a8-8319-4f15-9670-c8c8537f00b2")]
		[ClientCallable]
		internal static void DestroyOrganizationSharingLink(string url, bool isEditLink, bool removeAssociatedSharingLinkGroup)
		{
			SPWeb.UnsafeDestroyOrganizationSharingLink(url, isEditLink, false, removeAssociatedSharingLinkGroup);
		}

		// Token: 0x0600F367 RID: 62311 RVA: 0x005F5B03 File Offset: 0x005F3D03
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "53041a25-8a89-4f71-b491-3f51870991bc")]
		internal static void UnsafeDestroyOrganizationSharingLink(string url, bool isEditLink, bool bypassNoScriptCheck)
		{
			SPWeb.UnsafeDestroyOrganizationSharingLink(url, isEditLink, bypassNoScriptCheck, true);
		}

		// Token: 0x0600F368 RID: 62312 RVA: 0x005F5B10 File Offset: 0x005F3D10
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.DeleteShareLink instead", AlternateNotImplemented = true, ID = "4adf8470-26b4-4ab0-b8ed-42a1ba938d35")]
		internal static void UnsafeDestroyOrganizationSharingLink(string url, bool isEditLink, bool bypassNoScriptCheck, bool removeAssociatedSharingLinkGroup)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("Destroying organization sharing link", TaggingUtilities.ReserveTag(8201737U), TaggingUtilities.ReserveTag(8201738U), TaggingUtilities.ReserveTag(8201739U), SPLogType.Engagement, new Dictionary<string, object> { { "isEditLink", isEditLink } }))
			{
				try
				{
					using (ObjectSharingContext objectSharingContext = SPWeb.UnsafeGetObjectSharingContext(url, 0, true, bypassNoScriptCheck, false))
					{
						SPWeb web = objectSharingContext.Web;
						if (web.Site.CompatibilityLevel < 15)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8201740U), "DestroyOrganizationSharingLink called in 14 mode", null);
							throw new NotImplementedException();
						}
						if (removeAssociatedSharingLinkGroup)
						{
							objectSharingContext.CreateOrDestroyLink(false, isEditLink, SPShareByLinkHelper.SharingType.Organization, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup, null);
						}
						else
						{
							objectSharingContext.CreateOrDestroyLink(false, isEditLink, SPShareByLinkHelper.SharingType.Organization);
						}
						spreliabilityMonitor.Success(null);
					}
				}
				catch (InvalidOperationException ex)
				{
					ShareByLinkFailureReason shareByLinkFailureReason;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out shareByLinkFailureReason))
					{
						switch (shareByLinkFailureReason)
						{
						case ShareByLinkFailureReason.ForceCheckoutEditLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067150U), "ForceCheckoutEditLink", null);
							break;
						case ShareByLinkFailureReason.Disabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067151U), "ShareByLink Disabled", null);
							break;
						case ShareByLinkFailureReason.NotSupportedByWOPI:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067152U), "NotSupportedByWOPI", null);
							break;
						case ShareByLinkFailureReason.ListItemNotFound:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067153U), ex, null);
							break;
						case ShareByLinkFailureReason.ParentListIsPrivate:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067155U), "ParentListIsPrivate", null);
							break;
						case ShareByLinkFailureReason.DocLibIsCatalog:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067156U), "DocLibIsCatalog", null);
							break;
						case ShareByLinkFailureReason.IRMIsEnabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067157U), "IRMIsEnabled", null);
							break;
						case ShareByLinkFailureReason.NonClaimsWebapp:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067158U), "NonClaimsWebapp", null);
							break;
						case ShareByLinkFailureReason.ParentListIsNull:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067159U), ex, null);
							break;
						case ShareByLinkFailureReason.RoledefinitionNotFound:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067160U), ex, null);
							break;
						case ShareByLinkFailureReason.ListItemNotShareableByLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067154U), ex, null);
							break;
						default:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067161U), ex, null);
							break;
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20067162U), ex, null);
					}
					throw;
				}
				catch (FileNotFoundException ex2)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067163U), ex2, null);
					throw;
				}
				catch (UnauthorizedAccessException ex3)
				{
					ShareByLinkFailureReason shareByLinkFailureReason2;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex3, out shareByLinkFailureReason2))
					{
						switch (shareByLinkFailureReason2)
						{
						case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067164U), "Access Denied : User is Anonymous Guest", null);
							break;
						case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067165U), "Access Denied : User does not have enough permissions", null);
							break;
						default:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067166U), ex3, null);
							break;
						}
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20067167U), ex3, null);
					}
					throw;
				}
			}
		}

		// Token: 0x0600F369 RID: 62313 RVA: 0x005F5E7C File Offset: 0x005F407C
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal static SharingLinkKind GetSharingLinkKind([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string fileUrl)
		{
			if (string.IsNullOrWhiteSpace(fileUrl))
			{
				throw new ArgumentNullException(fileUrl);
			}
			ULS.SendTraceTag(20820130U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetSharingLinkKind: Looking up data for Url: {0}", new object[] { fileUrl });
			Uri uri;
			if (Uri.TryCreate(fileUrl, UriKind.Absolute, out uri))
			{
				Uri uri2 = new Uri(SPHttpUtility.UrlPathEncode(fileUrl, false));
				Uri uri3 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri2);
				fileUrl = SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true);
			}
			SPFileUrlType fileUrlType = SPFile.GetFileUrlType(fileUrl);
			if (fileUrlType == SPFileUrlType.Canonical || fileUrlType == SPFileUrlType.Linking || fileUrlType == SPFileUrlType.Linking2 || fileUrlType == SPFileUrlType.Download)
			{
				return SharingLinkKind.Direct;
			}
			if (fileUrlType == SPFileUrlType.Guest || fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.UnifiedApp)
			{
				using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(new Uri(fileUrl), null))
				{
					if (spsharingLinkHandler.IsShareByLinkRequest)
					{
						return SPShareByLinkHelper.DetermineLinkKind(spsharingLinkHandler.NotValidatedSharingType, spsharingLinkHandler.IsReadWriteRequest);
					}
					if (fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.UnifiedApp)
					{
						return SharingLinkKind.Direct;
					}
				}
			}
			throw new FormatException();
		}

		// Token: 0x0600F36A RID: 62314 RVA: 0x005F5F70 File Offset: 0x005F4170
		[ClientCallableMethod(OperationType = OperationType.Read, IsBeta = true)]
		internal SharingLinkData GetSharingLinkData([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string linkUrl)
		{
			if (string.IsNullOrWhiteSpace(linkUrl))
			{
				throw new ArgumentNullException(linkUrl);
			}
			ULS.SendTraceTag(20820131U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPWeb.GetSharingLinkData: Looking up data for Url: {0}", new object[] { linkUrl });
			Uri uri;
			if (Uri.TryCreate(linkUrl, UriKind.Absolute, out uri))
			{
				Uri uri2 = new Uri(SPHttpUtility.UrlPathEncode(linkUrl, false));
				Uri uri3 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri2);
				linkUrl = SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true);
			}
			bool flag = false;
			SharingLinkData sharingLinkData = null;
			Guid guid = Guid.Empty;
			SPSharedObjectType spsharedObjectType = SPSharedObjectType.Unknown;
			SPFileUrlType fileUrlType = SPFile.GetFileUrlType(linkUrl);
			if (fileUrlType != SPFileUrlType.Canonical && fileUrlType != SPFileUrlType.Linking && fileUrlType != SPFileUrlType.Linking2)
			{
				if (fileUrlType == SPFileUrlType.Guest || fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.Download || fileUrlType == SPFileUrlType.UnifiedApp)
				{
					Uri uri4 = new Uri(linkUrl);
					using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(uri4, this))
					{
						if (spsharingLinkHandler.IsShareByLinkRequest)
						{
							sharingLinkData = new SharingLinkData(spsharingLinkHandler.SharedObjectParam.UniqueId, spsharingLinkHandler.SharedObjectParam.Type, spsharingLinkHandler.LinkKind)
							{
								ExpirationDateTime = new DateTime?(spsharingLinkHandler.Expiration),
								IsAnonymous = spsharingLinkHandler.IsAnonymousLink,
								IsFormsLink = spsharingLinkHandler.IsFormsEnabledLink,
								IsWritable = spsharingLinkHandler.IsReadWriteRequest,
								IsReviewLink = spsharingLinkHandler.IsReviewLink,
								IsSharingLink = spsharingLinkHandler.IsShareByLinkRequest,
								RequiresPassword = spsharingLinkHandler.RequiresPassword,
								RestrictedShareMembership = spsharingLinkHandler.RestrictShareMembership,
								HasExternalGuestInvitees = spsharingLinkHandler.HasExternalGuestInvitees,
								ShareId = spsharingLinkHandler.ShareId,
								IsOriginatedFromSharingFlow = spsharingLinkHandler.IsShareByLinkRequest
							};
						}
						else if (fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.Download || fileUrlType == SPFileUrlType.UnifiedApp)
						{
							SPFile spfile = null;
							NameValueCollection nameValueCollection;
							if (string.IsNullOrEmpty(uri4.Query))
							{
								nameValueCollection = new NameValueCollection();
							}
							else
							{
								nameValueCollection = HttpUtility.ParseQueryString(uri4.Query);
							}
							string text = nameValueCollection["sourcedoc"];
							string text2 = nameValueCollection["sourceurl"];
							string text3 = nameValueCollection["uniqueid"];
							string text4 = nameValueCollection["resourcelcid"];
							if ((fileUrlType == SPFileUrlType.WOPIFrame || fileUrlType == SPFileUrlType.UnifiedApp) && !string.IsNullOrWhiteSpace(text))
							{
								if (!Guid.TryParse(text, out guid))
								{
									guid = Guid.Empty;
								}
							}
							else if (fileUrlType == SPFileUrlType.Download)
							{
								if (!string.IsNullOrWhiteSpace(text2))
								{
									spfile = this.GetFile(text2);
								}
								else if (!string.IsNullOrWhiteSpace(text3))
								{
									if (!Guid.TryParse(text3, out guid))
									{
										guid = Guid.Empty;
									}
								}
								else
								{
									string.IsNullOrWhiteSpace(text4);
								}
							}
							if (spfile == null)
							{
								spfile = ((guid != Guid.Empty) ? this.GetFile(guid) : null);
							}
							else
							{
								guid = spfile.UniqueId;
							}
							if (spfile != null)
							{
								spsharedObjectType = SPSharedObjectType.File;
							}
							else
							{
								SPFolder spfolder = ((guid != Guid.Empty) ? this.GetFolder(guid) : null);
								if (spfolder != null)
								{
									spsharedObjectType = SPSharedObjectType.Folder;
								}
							}
							sharingLinkData = new SharingLinkData(guid, spsharedObjectType, SharingLinkKind.Direct)
							{
								ExpirationDateTime = null,
								IsAnonymous = false,
								IsFormsLink = false,
								IsWritable = false,
								IsReviewLink = false,
								IsSharingLink = false,
								RequiresPassword = false,
								RestrictedShareMembership = true,
								HasExternalGuestInvitees = false
							};
						}
						return sharingLinkData;
					}
				}
				throw new FormatException(SPResource.GetString("ShareByLink_UnknownLinkType", new object[0]));
			}
			if (fileUrlType == SPFileUrlType.Linking2)
			{
				SPFile fileByLinkingUrl = this.GetFileByLinkingUrl(linkUrl);
				if (fileByLinkingUrl != null)
				{
					if (fileByLinkingUrl.Item != null && SPSharingEmailHelper.IsOneNoteFile(fileByLinkingUrl.Item))
					{
						spsharedObjectType = SPSharedObjectType.Folder;
					}
					else
					{
						spsharedObjectType = SPSharedObjectType.File;
					}
					guid = fileByLinkingUrl.UniqueId;
				}
			}
			else
			{
				SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(linkUrl);
				object @object = this.GetObject(spresourcePath);
				if (@object != null)
				{
					SPFile spfile2 = @object as SPFile;
					SPFolder spfolder2 = @object as SPFolder;
					if (spfile2 != null)
					{
						if (spfile2.InDocumentLibrary)
						{
							SPListItem listItem = this.GetListItem(spresourcePath);
							if (listItem != null)
							{
								spsharedObjectType = SPSharedObjectType.Item;
								guid = listItem.UniqueId;
							}
							else
							{
								spsharedObjectType = SPSharedObjectType.File;
								guid = spfile2.UniqueId;
							}
						}
						else
						{
							spsharedObjectType = SPSharedObjectType.File;
							guid = spfile2.UniqueId;
						}
					}
					else if (spfolder2 != null)
					{
						if (spfolder2.ParentWeb.RootFolder.UniqueId == spfolder2.UniqueId)
						{
							spsharedObjectType = SPSharedObjectType.Web;
							guid = spfolder2.ParentWeb.ID;
						}
						else
						{
							SPList parentListNoThrow = spfolder2.ParentListNoThrow;
							if (parentListNoThrow != null && parentListNoThrow.RootFolderUniqueId == spfolder2.UniqueId)
							{
								spsharedObjectType = SPSharedObjectType.List;
								guid = parentListNoThrow.ID;
							}
							else
							{
								spsharedObjectType = SPSharedObjectType.Folder;
								guid = spfolder2.UniqueId;
							}
						}
					}
					else
					{
						SPListItem splistItem = @object as SPListItem;
						if (splistItem != null)
						{
							if (splistItem.FileSystemObjectType == SPFileSystemObjectType.File)
							{
								spsharedObjectType = SPSharedObjectType.File;
							}
							else if (splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
							{
								spsharedObjectType = SPSharedObjectType.Folder;
							}
							else
							{
								spsharedObjectType = SPSharedObjectType.Item;
							}
							guid = splistItem.UniqueId;
						}
					}
				}
			}
			if (string.Equals("1", Microsoft.SharePoint.Utilities.SPUtility.GetQueryParamValueIfExist(linkUrl, "csf"), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			sharingLinkData = new SharingLinkData(guid, spsharedObjectType, SharingLinkKind.Direct)
			{
				ExpirationDateTime = null,
				IsAnonymous = false,
				IsFormsLink = false,
				IsWritable = false,
				IsReviewLink = false,
				IsSharingLink = false,
				RequiresPassword = false,
				RestrictedShareMembership = true,
				HasExternalGuestInvitees = false,
				IsOriginatedFromSharingFlow = flag
			};
			return sharingLinkData;
		}

		// Token: 0x0600F36B RID: 62315 RVA: 0x005F64C8 File Offset: 0x005F46C8
		[ClientCallableMethod(Name = "MapToIcon", OperationType = OperationType.Read)]
		internal string MapToIcon(string fileName, string progId, IconSize size)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.MapToIcon(this, fileName, progId, size);
		}

		// Token: 0x0600F36C RID: 62316 RVA: 0x005F64D3 File Offset: 0x005F46D3
		[ClientCallableMethod(Name = "GetCustomListTemplates", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPListTemplateCollection GetCustomListTemplates()
		{
			return this.Site.GetCustomListTemplates(this);
		}

		// Token: 0x0600F36D RID: 62317 RVA: 0x005F64E4 File Offset: 0x005F46E4
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.RESTful, OperationType = OperationType.Read)]
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(FileNotFoundException), Condition = "Web cannot be found in the given URL", ErrorCode = 0)]
		internal static string GetWebUrlFromPageUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.AbsoluteUrl)] [ClientCallableConstraint(FixedId = "protocoltype", Type = ClientCallableConstraintType.Custom, Value = "It MUST start with \"http://\" or \"https://\"")] string pageFullUrl)
		{
			string text;
			using (SPSite spsite = new SPSite(new Uri(pageFullUrl).ToString()))
			{
				using (SPWeb spweb = spsite.OpenWeb())
				{
					string fullUrl = Microsoft.SharePoint.Utilities.SPUtility.GetFullUrl(spsite, spweb.ServerRelativeUrl);
					text = fullUrl;
				}
			}
			return text;
		}

		// Token: 0x0600F36E RID: 62318 RVA: 0x005F6550 File Offset: 0x005F4750
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.None)]
		internal static SPContextWebInformation GetContextWebInformation()
		{
			if (HttpContext.Current == null)
			{
				throw new InvalidOperationException();
			}
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				return null;
			}
			SPStringCallback spstringCallback = new SPStringCallback();
			SPContext.Current.Web.Request.RenderFormDigest(SPContext.Current.Web.Url, spstringCallback);
			string stringResult = spstringCallback.StringResult;
			int num = (int)SPContext.Current.Site.WebApplication.FormDigestSettings.Timeout.TotalSeconds;
			SPContextWebInformation spcontextWebInformation = new SPContextWebInformation();
			spcontextWebInformation.WebFullUrl = SPContext.Current.Web.Url;
			spcontextWebInformation.SiteFullUrl = SPContext.Current.Site.Url;
			spcontextWebInformation.FormDigestValue = stringResult;
			spcontextWebInformation.FormDigestTimeoutSeconds = num;
			spcontextWebInformation.LibraryVersion = SPVersion.FullBuildVersion;
			spcontextWebInformation.SupportedSchemaVersions = new string[SchemaVersions.SupportedRequestSchemaVersions.Count];
			for (int i = 0; i < SchemaVersions.SupportedRequestSchemaVersions.Count; i++)
			{
				spcontextWebInformation.SupportedSchemaVersions[i] = SchemaVersions.SupportedRequestSchemaVersions[i].ToString();
			}
			return spcontextWebInformation;
		}

		// Token: 0x0600F36F RID: 62319 RVA: 0x005F6668 File Offset: 0x005F4868
		private bool ParsePageContentForFieldValues(string pageContent)
		{
			if (HttpContext.Current != null)
			{
				string httpMethod = HttpContext.Current.Request.HttpMethod;
				if (string.Compare(httpMethod, "GET", StringComparison.Ordinal) != 0)
				{
					return false;
				}
			}
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return false;
			}
			try
			{
				int num = pageContent.IndexOf("<mso:ClientSideApplicationId", StringComparison.Ordinal);
				if (num >= 0)
				{
					return false;
				}
				num = pageContent.IndexOf("<SharePoint:CTFieldRefs", StringComparison.Ordinal);
				if (num < 0)
				{
					return false;
				}
				int num2 = pageContent.IndexOf("</SharePoint:CTFieldRefs>", StringComparison.Ordinal) + 25;
				int num3 = pageContent.IndexOf("FieldList=\"", num, StringComparison.Ordinal) + 11;
				if (num3 <= 0 || num3 >= num2)
				{
					return false;
				}
				int num4 = pageContent.IndexOf('"', num3 + 1);
				string text = pageContent.Substring(num3, num4 - num3);
				foreach (string text2 in text.Split(new char[] { ',' }))
				{
					spcontext.CTFieldRefs.Add(new SPDemotedFieldKey(text2));
				}
				int num5 = pageContent.IndexOf("Prefix=\"", num, StringComparison.Ordinal) + 8;
				if (num5 <= 0 || num5 >= num2)
				{
					return false;
				}
				int num6 = pageContent.IndexOf('"', num5 + 1);
				string text3 = pageContent.Substring(num5, num6 - num5).TrimEnd(new char[] { ':' });
				num = pageContent.IndexOf("<title>", StringComparison.Ordinal);
				if (num >= 0)
				{
					num2 = pageContent.IndexOf("</title>", num, StringComparison.Ordinal);
					if (num2 >= 0)
					{
						string text4 = pageContent.Substring(num + 7, num2 - num - 7);
						SPWeb.AddAdditionalPageItem("Title", SPHttpUtility.HtmlDecode(text4));
					}
				}
				num = pageContent.IndexOf("<html", StringComparison.Ordinal);
				if (num < 0)
				{
					return false;
				}
				num2 = pageContent.IndexOf(">", num, StringComparison.Ordinal);
				if (num2 < 0)
				{
					return false;
				}
				string text5 = "<xml" + pageContent.Substring(num + 5, num2 - num - 4);
				num = pageContent.IndexOf("<xml>", StringComparison.Ordinal);
				num2 = pageContent.IndexOf("</xml>", StringComparison.Ordinal);
				if (num < 0)
				{
					return false;
				}
				string text6 = text5 + pageContent.Substring(num + 5, num2 - num + 1);
				SPWeb.ProcessPageContentXml(pageContent, spcontext, text6, text3);
				SPContext.RenderingFromCurrentMetainfo = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1651799856U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Unable to parse page for field values: {0}, pageContent = \"{1}\"", new object[] { ex.Message, pageContent });
				spcontext.ItemFromPage.Clear();
				spcontext.CTFieldRefs = null;
			}
			return SPContext.RenderingFromCurrentMetainfo;
		}

		// Token: 0x0600F370 RID: 62320 RVA: 0x005F691C File Offset: 0x005F4B1C
		private static void ProcessPageContentXml(string pageContent, SPContext spctx, string xmlBlob, string prefix)
		{
			using (StringReader stringReader = new StringReader(xmlBlob))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					StringBuilder stringBuilder = new StringBuilder(1024);
					StringBuilder stringBuilder2 = new StringBuilder(128);
					while (xmlTextReader.Read())
					{
						if (xmlTextReader.IsStartElement())
						{
							string text = xmlTextReader.Name.Substring(xmlTextReader.Name.StartsWith(prefix, StringComparison.Ordinal) ? (prefix.Length + 1) : 0);
							if (text.Length != 0)
							{
								SPDemotedFieldKey spdemotedFieldKey = new SPDemotedFieldKey(text);
								if (spctx.CTFieldRefs.Contains(spdemotedFieldKey))
								{
									stringBuilder.Length = 0;
									xmlTextReader.Read();
									while (xmlTextReader.NodeType == XmlNodeType.Text || xmlTextReader.NodeType == XmlNodeType.EntityReference || xmlTextReader.NodeType == XmlNodeType.Whitespace)
									{
										XmlNodeType nodeType = xmlTextReader.NodeType;
										switch (nodeType)
										{
										case XmlNodeType.Text:
											goto IL_00BC;
										case XmlNodeType.CDATA:
											break;
										case XmlNodeType.EntityReference:
											stringBuilder2.Length = 0;
											stringBuilder2.AppendFormat("&{0};", xmlTextReader.Name);
											stringBuilder.Append(SPHttpUtility.HtmlDecode(stringBuilder2.ToString()));
											break;
										default:
											if (nodeType == XmlNodeType.Whitespace)
											{
												goto IL_00BC;
											}
											break;
										}
										IL_00F6:
										xmlTextReader.Read();
										continue;
										IL_00BC:
										stringBuilder.Append(xmlTextReader.Value);
										goto IL_00F6;
									}
									string text2 = stringBuilder.ToString();
									if (text == "PublishingPageLayout" && !Microsoft.SharePoint.Utilities.SPUtility.IsAbsoluteUrl(text2))
									{
										Uri uri = new Uri(spctx.Site.Url);
										Uri uri2 = new Uri(uri, text2);
										text2 = uri2.ToString();
									}
									string text3;
									if ((text3 = text) != null && text3 == "ContentTypeId")
									{
										SPWeb.AddToItemFromPage(pageContent, spdemotedFieldKey, new SPContentTypeId(text2));
									}
									else
									{
										SPWeb.AddToItemFromPage(pageContent, spdemotedFieldKey, text2);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600F371 RID: 62321 RVA: 0x005F6B14 File Offset: 0x005F4D14
		private void PushDownThemedCSSFolderUrlToAppWebs()
		{
			SPWebCollection webs = this.Webs;
			for (int i = 0; i < webs.Count; i++)
			{
				using (SPWeb spweb = webs[i])
				{
					if (spweb.IsAppWeb)
					{
						spweb.ThemedCssFolderUrl = SPResourcePath.ToDecodedUrl(this.m_themedCssFolderPath);
						spweb.Update();
					}
				}
			}
		}

		// Token: 0x17004AC4 RID: 19140
		// (get) Token: 0x0600F372 RID: 62322 RVA: 0x005F6BD0 File Offset: 0x005F4DD0
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowDesignerForCurrentUser
		{
			get
			{
				bool bSiteAllowsDesigner = true;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					bool flag = false;
					try
					{
						SPWeb rootWeb = this.Site.RootWeb;
						if (rootWeb.DoesUserHavePermissions(SPBasePermissions.Open))
						{
							bSiteAllowsDesigner = this.Site.AllowDesigner;
						}
						else
						{
							flag = true;
						}
					}
					catch (UnauthorizedAccessException)
					{
						flag = true;
					}
					if (flag)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(this.Site.ID))
							{
								bSiteAllowsDesigner = spsite.AllowDesigner;
							}
						});
					}
				}
				return this.Site.WebApplication.AllowDesigner && (bSiteAllowsDesigner || (this.CurrentUser != null && this.CurrentUser.IsSiteAdmin && this.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages)));
			}
		}

		// Token: 0x17004AC5 RID: 19141
		// (get) Token: 0x0600F373 RID: 62323 RVA: 0x005F6D10 File Offset: 0x005F4F10
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowRevertFromTemplateForCurrentUser
		{
			get
			{
				bool bSiteAllowsRevertFromTemplateForCurrentUser = true;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						bSiteAllowsRevertFromTemplateForCurrentUser = this.Site.AllowRevertFromTemplate;
					}
					catch (UnauthorizedAccessException)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(this.Site.ID))
							{
								bSiteAllowsRevertFromTemplateForCurrentUser = spsite.AllowRevertFromTemplate;
							}
						});
					}
				}
				return this.Site.WebApplication.AllowRevertFromTemplate && (bSiteAllowsRevertFromTemplateForCurrentUser || (this.CurrentUser != null && this.CurrentUser.IsSiteAdmin));
			}
		}

		// Token: 0x17004AC6 RID: 19142
		// (get) Token: 0x0600F374 RID: 62324 RVA: 0x005F6E14 File Offset: 0x005F5014
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowMasterPageEditingForCurrentUser
		{
			get
			{
				bool bSiteAllowsMasterPageEditingForCurrentUser = true;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						bSiteAllowsMasterPageEditingForCurrentUser = this.Site.AllowMasterPageEditing;
					}
					catch (UnauthorizedAccessException)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(this.Site.ID))
							{
								bSiteAllowsMasterPageEditingForCurrentUser = spsite.AllowMasterPageEditing;
							}
						});
					}
				}
				return this.Site.WebApplication.AllowMasterPageEditing && (bSiteAllowsMasterPageEditingForCurrentUser || (this.CurrentUser != null && this.CurrentUser.IsSiteAdmin && this.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages)));
			}
		}

		// Token: 0x17004AC7 RID: 19143
		// (get) Token: 0x0600F375 RID: 62325 RVA: 0x005F6F28 File Offset: 0x005F5128
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool ShowUrlStructureForCurrentUser
		{
			get
			{
				bool bSiteShowsUrlStructureForCurrentUser = true;
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						bSiteShowsUrlStructureForCurrentUser = this.Site.ShowURLStructure;
					}
					catch (UnauthorizedAccessException)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(this.Site.ID))
							{
								bSiteShowsUrlStructureForCurrentUser = spsite.ShowURLStructure;
							}
						});
					}
				}
				return this.Site.WebApplication.ShowURLStructure && (bSiteShowsUrlStructureForCurrentUser || (this.CurrentUser != null && this.CurrentUser.IsSiteAdmin));
			}
		}

		// Token: 0x17004AC8 RID: 19144
		// (get) Token: 0x0600F376 RID: 62326 RVA: 0x005F7040 File Offset: 0x005F5240
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public string DesignerDownloadUrlForCurrentUser
		{
			get
			{
				string designerDownloadUrlForCurrentUser = string.Empty;
				string language = string.Format(CultureInfo.InvariantCulture, "0x{0:x}", new object[] { this.Language });
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						designerDownloadUrlForCurrentUser = this.Site.WebApplication.DesignerDownloadUrl + "&clcid=" + language;
					}
					catch (UnauthorizedAccessException)
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							using (SPSite spsite = new SPSite(this.Site.ID))
							{
								designerDownloadUrlForCurrentUser = spsite.WebApplication.DesignerDownloadUrl + "&clcid=" + language;
							}
						});
					}
				}
				return designerDownloadUrlForCurrentUser;
			}
		}

		// Token: 0x0600F377 RID: 62327 RVA: 0x005F7138 File Offset: 0x005F5338
		private bool CheckDesignerSettingFromSite(Func<SPSite, bool> sink)
		{
			bool enabled = true;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					enabled = sink(this.Site);
				}
				catch (UnauthorizedAccessException)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						enabled = sink(new SPSite(this.Site.ID));
					});
				}
			}
			return enabled;
		}

		// Token: 0x17004AC9 RID: 19145
		// (get) Token: 0x0600F378 RID: 62328 RVA: 0x005F71D0 File Offset: 0x005F53D0
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowCreateDeclarativeWorkflowForCurrentUser
		{
			get
			{
				if (!this.Site.WebApplication.AllowCreateDeclarativeWorkflow)
				{
					return false;
				}
				return this.CheckDesignerSettingFromSite((SPSite x) => x.AllowCreateDeclarativeWorkflow);
			}
		}

		// Token: 0x17004ACA RID: 19146
		// (get) Token: 0x0600F379 RID: 62329 RVA: 0x005F7211 File Offset: 0x005F5411
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowSavePublishDeclarativeWorkflowForCurrentUser
		{
			get
			{
				if (!this.Site.WebApplication.AllowSavePublishDeclarativeWorkflow)
				{
					return false;
				}
				return this.CheckDesignerSettingFromSite((SPSite x) => x.AllowSavePublishDeclarativeWorkflow);
			}
		}

		// Token: 0x17004ACB RID: 19147
		// (get) Token: 0x0600F37A RID: 62330 RVA: 0x005F7252 File Offset: 0x005F5452
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser
		{
			get
			{
				if (!this.Site.WebApplication.AllowSaveDeclarativeWorkflowAsTemplate)
				{
					return false;
				}
				return this.CheckDesignerSettingFromSite((SPSite x) => x.AllowSaveDeclarativeWorkflowAsTemplate);
			}
		}

		// Token: 0x0600F37B RID: 62331 RVA: 0x005F728C File Offset: 0x005F548C
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the site.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPPushNotificationSubscriber RegisterPushNotificationSubscriber(Guid deviceAppInstanceId, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string serviceToken)
		{
			if (deviceAppInstanceId == Guid.Empty)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800419U, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
			}
			if (string.IsNullOrEmpty(serviceToken))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800448U, ULSCat.msoulscat_WSS_General, "serviceToken", typeof(ArgumentNullException));
			}
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			sppushNotificationSubscriberProvider.CreateSubscriber(deviceAppInstanceId, serviceToken, this.CurrentUser);
			SQM.DpIncrementOne(SQMDP.DATAID_NOTIFICATIONREGISTERCOUNT);
			return sppushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, this.CurrentUser);
		}

		// Token: 0x0600F37C RID: 62332 RVA: 0x005F7318 File Offset: 0x005F5518
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
		[ClientCallableMethod]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the site.")]
		public void UnregisterPushNotificationSubscriber(Guid deviceAppInstanceId)
		{
			if (deviceAppInstanceId == Guid.Empty)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800450U, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
			}
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			sppushNotificationSubscriberProvider.DeleteSubscriber(deviceAppInstanceId, this.CurrentUser);
		}

		// Token: 0x0600F37D RID: 62333 RVA: 0x005F7364 File Offset: 0x005F5564
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByArgs(string customArgs)
		{
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			return sppushNotificationSubscriberProvider.QuerySubscribers(null, false, customArgs);
		}

		// Token: 0x0600F37E RID: 62334 RVA: 0x005F7384 File Offset: 0x005F5584
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
		public SPPushNotificationSubscriberCollection GetPushNotificationSubscribersByUser([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(1345302U, ULSCat.msoulscat_WSS_General, "userName", typeof(ArgumentNullException));
			}
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			return sppushNotificationSubscriberProvider.QuerySubscribers(userName, true, null);
		}

		// Token: 0x0600F37F RID: 62335 RVA: 0x005F73C8 File Offset: 0x005F55C8
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
		public bool DoesPushNotificationSubscriberExist(Guid deviceAppInstanceId)
		{
			if (deviceAppInstanceId == Guid.Empty)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800455U, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
			}
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			return sppushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, this.CurrentUser, false) != null;
		}

		// Token: 0x0600F380 RID: 62336 RVA: 0x005F741C File Offset: 0x005F561C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableExceptionConstraint(FixedId = "2", ErrorType = typeof(UnauthorizedAccessException), Condition = "Caller does not have permissions over the web.")]
		[ClientCallableMethod(OperationType = OperationType.Read)]
		[ClientCallableExceptionConstraint(FixedId = "1", ErrorType = typeof(ArgumentNullException), Condition = "Null value passed for any of the required arguments.")]
		public SPPushNotificationSubscriber GetPushNotificationSubscriber(Guid deviceAppInstanceId)
		{
			if (deviceAppInstanceId == Guid.Empty)
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(800457U, ULSCat.msoulscat_WSS_General, "deviceAppInstanceId", typeof(ArgumentNullException));
			}
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
			return sppushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, this.CurrentUser);
		}

		// Token: 0x17004ACC RID: 19148
		// (get) Token: 0x0600F381 RID: 62337 RVA: 0x005F7468 File Offset: 0x005F5668
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty]
		public SPPushNotificationSubscriberCollection PushNotificationSubscribers
		{
			get
			{
				SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(this);
				return sppushNotificationSubscriberProvider.QuerySubscribers(null, true, null);
			}
		}

		// Token: 0x17004ACD RID: 19149
		// (get) Token: 0x0600F382 RID: 62338 RVA: 0x005F7488 File Offset: 0x005F5688
		internal bool IsPoundPercentLegalInStorePath
		{
			get
			{
				if (this.Site.SiteSubscription == null)
				{
					return this.Site.WebApplication.AllowSpecialCharactersInFileFolderNames;
				}
				SPSiteSubscriptionCache siteSubscriptionSettingsCache;
				return (siteSubscriptionSettingsCache = this.SiteSubscriptionSettingsCache) != null && siteSubscriptionSettingsCache.PoundPercentEnabled;
			}
		}

		// Token: 0x17004ACE RID: 19150
		// (get) Token: 0x0600F383 RID: 62339 RVA: 0x005F74C7 File Offset: 0x005F56C7
		internal string MasterCssUrl
		{
			get
			{
				return this.ConstructCorrectCssFileLink(this.MasterDefaultCss, false);
			}
		}

		// Token: 0x0600F384 RID: 62340 RVA: 0x005F74D6 File Offset: 0x005F56D6
		internal string GetMasterCssUrl(bool clientThemed)
		{
			return this.ConstructCorrectCssFileLink(this.MasterDefaultCss, clientThemed);
		}

		// Token: 0x17004ACF RID: 19151
		// (get) Token: 0x0600F385 RID: 62341 RVA: 0x005F74E8 File Offset: 0x005F56E8
		// (set) Token: 0x0600F386 RID: 62342 RVA: 0x005F75D0 File Offset: 0x005F57D0
		internal string MasterDefaultCss
		{
			get
			{
				if (!this.m_masterCssUrlInited)
				{
					SPPropertyBag properties = this.Properties;
					string text = "corev15app.css";
					string text2 = properties["vti_mastercssfilecache"];
					if (text2 != null)
					{
						text = text2;
					}
					else
					{
						string masterUrl = this.MasterUrl;
						if (!string.IsNullOrEmpty(masterUrl))
						{
							SPWeb spweb = this;
							SPSite spsite = null;
							if (masterUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
							{
								spsite = new SPSite(this.m_Site.MakeFullUrl(masterUrl));
								spweb = spsite.OpenWeb();
							}
							SPFile file = spweb.GetFile(masterUrl);
							if (file.Exists)
							{
								string text3 = (string)file.Item["DefaultCssFile"];
								if (!string.IsNullOrEmpty(text3))
								{
									text = text3;
								}
							}
							if (spweb != this)
							{
								spweb.Close();
							}
							if (spsite != null)
							{
								spsite.Close();
							}
							this.MasterDefaultCss = text;
						}
					}
					this.m_masterCssFile = text;
					this.m_masterCssUrlInited = true;
				}
				return this.m_masterCssFile;
			}
			private set
			{
				SPPropertyBag properties = this.Properties;
				bool allowUnsafeUpdates = this.AllowUnsafeUpdates;
				this.AllowUnsafeUpdates = true;
				properties["vti_mastercssfilecache"] = value;
				properties.Update();
				this.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x0600F387 RID: 62343 RVA: 0x005F760C File Offset: 0x005F580C
		private string ConstructCorrectCssFileLink(string fileName, bool clientThemed = false)
		{
			string text = CssLink.MakeCssUrl(this, fileName, false);
			bool flag = !clientThemed || !ThemingUtils.UseClientSideTheming(this);
			bool flag2 = flag && !ThemingUtils.UseClientSideThemingWithoutProcessingFiles(this);
			return ThmxTheme.GetThemedCssReference(text, new bool?(flag2));
		}

		// Token: 0x0600F388 RID: 62344 RVA: 0x005F764E File Offset: 0x005F584E
		internal void ClearMasterCssUrlCache()
		{
			this.Properties["vti_mastercssfilecache"] = null;
			this.Properties.Update();
		}

		// Token: 0x0600F389 RID: 62345 RVA: 0x005F766C File Offset: 0x005F586C
		internal bool NeedsFeatureUpgradeByType(SPSiteUpgradeType upgradeType)
		{
			return this.Features.NeedsFeatureUpgradeByType(upgradeType, this.Site.UpgradeManager, this.Site.CompatibilityLevel);
		}

		// Token: 0x17004AD0 RID: 19152
		// (get) Token: 0x0600F38A RID: 62346 RVA: 0x005F7690 File Offset: 0x005F5890
		public bool IsAppWeb
		{
			get
			{
				return this.AppInstanceId != Guid.Empty;
			}
		}

		// Token: 0x17004AD1 RID: 19153
		// (get) Token: 0x0600F38B RID: 62347 RVA: 0x005F76A2 File Offset: 0x005F58A2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[ClientCallable]
		public SPThemeInfo ThemeInfo
		{
			get
			{
				if (this.m_ThemeInfo == null)
				{
					this.m_ThemeInfo = new SPThemeInfo(this);
				}
				return this.m_ThemeInfo;
			}
		}

		// Token: 0x17004AD2 RID: 19154
		// (get) Token: 0x0600F38C RID: 62348 RVA: 0x005F76BE File Offset: 0x005F58BE
		internal bool UseEditRole
		{
			get
			{
				return Microsoft.SharePoint.Utilities.SPUtility.IsCompatibilityLevel15Up && (this.WebTemplateId == 64 || this.WebTemplateId == 68 || (this.WebTemplateId == 1 && (this.Configuration == 0 || this.Configuration == 3)));
			}
		}

		// Token: 0x0600F38D RID: 62349 RVA: 0x005F76F8 File Offset: 0x005F58F8
		private void ReloadAppSiteDomainPrefixFromLookupSiteInfo()
		{
			if (!this.m_bInited && !this.m_bPublicPropertiesInited)
			{
				ULS.SendTraceTag(1713179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "The SPWeb has not been initialized yet so cannot attempt to reload the web's SPSite app site domain prefix.");
				throw new InvalidOperationException();
			}
			if (!string.IsNullOrEmpty(this.m_appWebDomainId) && string.IsNullOrEmpty(this.Site.AppSiteDomainPrefix))
			{
				this.Site.ReloadAppSiteDomainPrefixFromLookupSiteInfo();
			}
		}

		// Token: 0x0600F38E RID: 62350 RVA: 0x005F775B File Offset: 0x005F595B
		internal void RenderNavigation(int nodeId, int maxLevel, TextWriter writer)
		{
			this.RenderNavigationUsingSerializer(nodeId, maxLevel, writer);
		}

		// Token: 0x0600F38F RID: 62351 RVA: 0x005F7768 File Offset: 0x005F5968
		internal SPWeb.SerializableNavigationNode GetSerializableNavigationNodeStructure(int nodeId, int maxLevel = -1)
		{
			SPWeb.SerializableNavigationNode serializableNavigationNode = null;
			if (this.DoesUserHavePermissions(SPBasePermissions.ViewPages))
			{
				SPSiteMapProvider spsiteMapProvider = new SPSiteMapProvider();
				SPSiteMapNode node = this.CachedNavigation.GetNode(spsiteMapProvider, nodeId);
				if (node != null)
				{
					serializableNavigationNode = SPWeb.IterateSerializableNavigationNodeStructure(node, spsiteMapProvider, this.CachedNavigation, maxLevel);
				}
			}
			return serializableNavigationNode;
		}

		// Token: 0x0600F390 RID: 62352 RVA: 0x005F77AC File Offset: 0x005F59AC
		private static SPWeb.SerializableNavigationNode IterateSerializableNavigationNodeStructure(SPSiteMapNode siteMapNode, SPSiteMapProvider provider, SPCachedNavigation navigation, int levelToExpand)
		{
			if (siteMapNode == null || provider == null || navigation == null)
			{
				return null;
			}
			SPWeb.SerializableNavigationNode serializableNavigationNode = new SPWeb.SerializableNavigationNode(siteMapNode);
			if (levelToExpand != 0)
			{
				for (int i = 0; i < siteMapNode.NumberOfChildren; i++)
				{
					SPSiteMapNode spsiteMapNode = null;
					try
					{
						spsiteMapNode = navigation.GetChildNode(provider, siteMapNode.Id, i);
					}
					catch (SPException)
					{
						break;
					}
					if (spsiteMapNode != null)
					{
						SPWeb.SerializableNavigationNode serializableNavigationNode2 = SPWeb.IterateSerializableNavigationNodeStructure(spsiteMapNode, provider, navigation, levelToExpand - 1);
						if (!SPNavigationProvider.IsNewsNode(spsiteMapNode.Url) || SPNavigationProvider.ShouldNewsNodeBeAdded())
						{
							serializableNavigationNode.Children.Add(serializableNavigationNode2);
						}
					}
				}
			}
			return serializableNavigationNode;
		}

		// Token: 0x0600F391 RID: 62353 RVA: 0x005F7838 File Offset: 0x005F5A38
		private void RenderNavigationUsingSerializer(int nodeId, int maxLevel, TextWriter writer)
		{
			writer.Write("{\"Nodes\": ");
			SPWeb.SerializableNavigationNode serializableNavigationNodeStructure = this.GetSerializableNavigationNodeStructure(nodeId, maxLevel);
			if (serializableNavigationNodeStructure != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string text = javaScriptSerializer.Serialize(serializableNavigationNodeStructure.Children);
				writer.Write(text);
			}
			else
			{
				writer.Write("[]");
			}
			writer.Write("}");
		}

		// Token: 0x0600F392 RID: 62354 RVA: 0x005F7890 File Offset: 0x005F5A90
		private void ApplyRefreshActions(int webTemplateId, int minutesSinceLastUpdate)
		{
			if (webTemplateId == 21 && (double)minutesSinceLastUpdate > this.Site.WebApplication.WebService.PersonalSiteQuotaRefreshInterval.TotalMinutes && HttpContext.Current != null && !Microsoft.SharePoint.Utilities.SPUtility.IsSearchRequest(HttpContext.Current.Request))
			{
				bool flag = this.Site.SiteSubscription != null;
				bool flag2 = (this.Site.Flags & SPSite.BitField.readOnlyLock) != ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled);
				if (flag && !flag2 && !this.Site.SiteSubscription.Id.Id.Equals(SPSiteMaster.SiteMasterSubscriptionId))
				{
					try
					{
						Guid guid = Guid.NewGuid();
						Guid guid2 = new Guid("3830b4c6-6e7a-481b-917d-b43128e88d0c");
						bool flag3 = false;
						bool flag4 = SPKillSwitch.IsActivated(SPWeb.ApplyRefreshActions_QuotaCheckKillSwitchID, "9/28/2017", "ApplyRefreshActions_QuotaCheckKillSwitch");
						int num = -1;
						if (!flag4)
						{
							try
							{
								if (this.CurrentUser != null)
								{
									num = this.CurrentUser.ID;
								}
								else
								{
									num = 0;
								}
								flag3 = SPWorkItemCollection.DoesUserHaveWorkItems(num, this.Site.ID, this.Site.ContentDatabase, new Guid[] { guid2 });
							}
							catch (Exception ex)
							{
								ULS.SendExceptionTag(24967389U, ULSCat.msoulscat_WSS_General, ex, "EnsureODBQuotaIsCurrent - existing work items check failed for site: {0} via web: {1} for userId: {2}, reverting to default behavior", new object[]
								{
									this.Site.ID,
									this.ID,
									num
								});
								flag3 = false;
								num = 0;
							}
						}
						if (!flag3)
						{
							this.Site.AddWorkItem(guid, DateTime.UtcNow, guid2, Guid.Empty, new Guid?(Guid.Empty), this.Site.ID, -1, false, new Guid?(Guid.Empty), new Guid?(Guid.Empty), num, null, null, new Guid?(Guid.Empty), false, true);
							using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateRefreshActionTime(new Guid?(this.Site.ID)))
							{
								this.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(18658313U, ULSCat.msoulscat_WSS_General, ex2, "EnsureODBQuotaIsCurrent failed for site: {0} via web: {1}", new object[]
						{
							this.Site.ID,
							this.ID
						});
					}
				}
			}
		}

		// Token: 0x17004AD3 RID: 19155
		// (get) Token: 0x0600F393 RID: 62355 RVA: 0x005F7B54 File Offset: 0x005F5D54
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal SPBingMapsInformation BingMapsInformation
		{
			get
			{
				return new SPBingMapsInformation
				{
					IsBlockedInCurrentRegion = SPFieldGeolocation.IsBingMapBlockedInCurrentRegion(),
					Key = SPFieldGeolocation.GetBingMapsKey(this)
				};
			}
		}

		// Token: 0x17004AD4 RID: 19156
		// (get) Token: 0x0600F394 RID: 62356 RVA: 0x005F7B7F File Offset: 0x005F5D7F
		[ClientCallable(Name = "ActivityLogger", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal SPActivityLogger ActivityLogger
		{
			get
			{
				if (this.m_activityLogger == null)
				{
					this.m_activityLogger = new SPActivityLogger();
				}
				return this.m_activityLogger;
			}
		}

		// Token: 0x17004AD5 RID: 19157
		// (get) Token: 0x0600F395 RID: 62357 RVA: 0x005F7B9C File Offset: 0x005F5D9C
		public Guid ParentWebId
		{
			get
			{
				if (this.m_guidParentWebId == Guid.Empty)
				{
					this.EnsureWebAncestry();
					if (this.m_rgAncestors != null)
					{
						int length = this.m_rgAncestors.GetLength(1);
						if (length > 0)
						{
							object obj = this.m_rgAncestors[0, length - 1];
							if (obj != null)
							{
								this.m_guidParentWebId = new Guid(obj.ToString());
							}
						}
					}
				}
				return this.m_guidParentWebId;
			}
		}

		// Token: 0x0600F396 RID: 62358 RVA: 0x005F7C04 File Offset: 0x005F5E04
		internal SPSiteMapNode GetWebAncestorParent(SiteMapProvider provider, SiteMapNode node, ref bool bInContextWeb)
		{
			SPSiteMapNode spsiteMapNode = null;
			bInContextWeb = false;
			this.EnsureWebAncestry();
			if (this.m_strWebId == null)
			{
				this.m_strWebId = this.ID.ToString();
			}
			string key = node.Key;
			bool flag = key == this.m_strWebId;
			int num;
			if (flag)
			{
				if (this.m_rgAncestors != null)
				{
					num = this.m_rgAncestors.GetLength(1);
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				num = this.GetWebAncestorIndex(key, SPWeb.AncestorColumn.Id);
			}
			SPSiteMapNodeType type = ((SPSiteMapNode)node).Type;
			bool flag2 = type != SPSiteMapNodeType.WebAncestor;
			if (num > 0)
			{
				if (!flag2 || (flag ? (this.NavParentWebId != Guid.Empty) : (!this.IsUniqueNavAncestor(num))))
				{
					spsiteMapNode = this.CreateWebAncestorNode(provider, this.NextParent(num, !flag2), type);
				}
			}
			else if (!flag2 && num == 0)
			{
				spsiteMapNode = this.CreatePortalNode(provider, node.Url);
			}
			if (num >= 0 || num == -2)
			{
				bInContextWeb = true;
			}
			return spsiteMapNode;
		}

		// Token: 0x0600F397 RID: 62359 RVA: 0x005F7CF4 File Offset: 0x005F5EF4
		internal SiteMapNode GetFirstUniqueNavWebNode(SPSiteMapProvider provider)
		{
			SiteMapNode siteMapNode = null;
			if (this.NavParentWebId != Guid.Empty)
			{
				this.EnsureWebAncestry();
				int num = ((this.m_rgAncestors == null) ? 0 : this.m_rgAncestors.GetLength(1));
				num = this.NextParent(num, true);
				if (num >= 0)
				{
					siteMapNode = this.CreateWebAncestorNode(provider, num, SPSiteMapNodeType.WebAncestor);
				}
			}
			if (siteMapNode == null)
			{
				siteMapNode = SPContentMapProvider.CreateWebNode(provider, this, SPSiteMapNodeType.WebAncestor);
			}
			return siteMapNode;
		}

		// Token: 0x0600F398 RID: 62360 RVA: 0x005F7D58 File Offset: 0x005F5F58
		internal SPSiteMapNode GetWebAncestorById(SiteMapProvider provider, string strId)
		{
			return this.GetWebAncestorCore(provider, strId, SPWeb.AncestorColumn.Id);
		}

		// Token: 0x0600F399 RID: 62361 RVA: 0x005F7D70 File Offset: 0x005F5F70
		internal SPSiteMapNode GetWebAncestorByUrl(SiteMapProvider provider, string url)
		{
			return this.GetWebAncestorCore(provider, url, SPWeb.AncestorColumn.Url);
		}

		// Token: 0x0600F39A RID: 62362 RVA: 0x005F7D88 File Offset: 0x005F5F88
		private SPSiteMapNode GetWebAncestorCore(SiteMapProvider provider, string strProp, SPWeb.AncestorColumn byColumn)
		{
			this.EnsureWebAncestry();
			if (this.m_rgAncestors == null)
			{
				return null;
			}
			SPSiteMapNode spsiteMapNode = null;
			int webAncestorIndex = this.GetWebAncestorIndex(strProp, byColumn);
			if (webAncestorIndex >= 0)
			{
				spsiteMapNode = this.CreateWebAncestorNode(provider, webAncestorIndex, SPSiteMapNodeType.WebAncestor);
			}
			return spsiteMapNode;
		}

		// Token: 0x0600F39B RID: 62363 RVA: 0x005F7DC0 File Offset: 0x005F5FC0
		private int GetWebAncestorIndex(string strProperty, SPWeb.AncestorColumn byColumn)
		{
			int num = -1;
			if (byColumn == SPWeb.AncestorColumn.Id && strProperty == this.m_strCachedAncestorId)
			{
				num = this.m_ixCachedAncestor;
			}
			else if (this.m_rgAncestors != null)
			{
				num = this.m_rgAncestors.GetLength(1);
				while (num-- > 0)
				{
					string text = Convert.ToString(this.m_rgAncestors[(int)byColumn, num], CultureInfo.InvariantCulture);
					if (strProperty == text)
					{
						break;
					}
				}
				if (num < 0)
				{
					this.ClearAncestorCache();
				}
			}
			return num;
		}

		// Token: 0x0600F39C RID: 62364 RVA: 0x005F7E34 File Offset: 0x005F6034
		private SPSiteMapNode CreateWebAncestorNode(SiteMapProvider provider, int ixAncestor, SPSiteMapNodeType type)
		{
			string text = Convert.ToString(this.m_rgAncestors[0, ixAncestor], CultureInfo.InvariantCulture);
			string text2 = Convert.ToString(this.m_rgAncestors[2, ixAncestor], CultureInfo.InvariantCulture);
			string text3 = Convert.ToString(this.m_rgAncestors[3, ixAncestor], CultureInfo.InvariantCulture);
			this.CacheAncestor(ixAncestor, text);
			return SPContentMapProvider.CreateSPNodeCore(provider, text, text2, text3, type);
		}

		// Token: 0x0600F39D RID: 62365 RVA: 0x005F7EA0 File Offset: 0x005F60A0
		private SPSiteMapNode CreatePortalNode(SiteMapProvider provider, string urlNode)
		{
			SPSiteMapNode spsiteMapNode = null;
			if (this.PortalMember && !string.IsNullOrEmpty(this.PortalName) && !string.IsNullOrEmpty(this.PortalUrl) && this.PortalUrl != urlNode && !this.PortalUrl.StartsWith(urlNode + "/"))
			{
				this.CacheAncestor(-2, "Portal");
				spsiteMapNode = SPContentMapProvider.CreateSPNodeCore(provider, "Portal", this.PortalUrl, this.PortalName, SPSiteMapNodeType.WebAncestor);
			}
			return spsiteMapNode;
		}

		// Token: 0x0600F39E RID: 62366 RVA: 0x005F7F20 File Offset: 0x005F6120
		private int NextParent(int ixAncestor, bool bUniqueNav)
		{
			if (!bUniqueNav)
			{
				return ixAncestor - 1;
			}
			int num = ixAncestor;
			while (--num > 0 && !this.IsUniqueNavAncestor(num))
			{
			}
			return num;
		}

		// Token: 0x0600F39F RID: 62367 RVA: 0x005F7F4A File Offset: 0x005F614A
		private bool IsUniqueNavAncestor(int ixAncestor)
		{
			return Convert.ToBoolean(this.m_rgAncestors[1, ixAncestor], CultureInfo.InvariantCulture);
		}

		// Token: 0x0600F3A0 RID: 62368 RVA: 0x005F7F63 File Offset: 0x005F6163
		private void CacheAncestor(int ix, string strId)
		{
			this.m_ixCachedAncestor = ix;
			this.m_strCachedAncestorId = strId;
		}

		// Token: 0x0600F3A1 RID: 62369 RVA: 0x005F7F73 File Offset: 0x005F6173
		private void ClearAncestorCache()
		{
			this.CacheAncestor(-1, null);
		}

		// Token: 0x0600F3A2 RID: 62370 RVA: 0x005F7F7D File Offset: 0x005F617D
		private void EnsureWebAncestry()
		{
			if (!this.m_bAncestorsInit)
			{
				this.m_rgAncestors = (object[,])this.Request.GetWebAncestry(this.Url);
				this.m_bAncestorsInit = true;
			}
		}

		// Token: 0x17004AD6 RID: 19158
		// (get) Token: 0x0600F3A3 RID: 62371 RVA: 0x005F7FAA File Offset: 0x005F61AA
		internal override SPSecurableObjectImpl SecurableObjectImpl
		{
			get
			{
				if (this.m_SecurableObjectImpl == null)
				{
					this.InitWeb();
					this.m_SecurableObjectImpl = new SPSecurableObjectImpl(this, this, this.m_guidScopeId, null, this.m_HasUniquePerm, SPObjectType.Web, null);
				}
				return this.m_SecurableObjectImpl;
			}
		}

		// Token: 0x0600F3A4 RID: 62372 RVA: 0x005F7FDC File Offset: 0x005F61DC
		internal void InvalidatePermsCollections()
		{
			this.m_SiteUsers = null;
			this.m_SiteGroups = null;
			this.m_SiteAdmins = null;
			this.m_RoleDefs = null;
		}

		// Token: 0x0600F3A5 RID: 62373 RVA: 0x005F7FFA File Offset: 0x005F61FA
		internal void BreakRoleDefinitionsInheritance(bool CopyRoleDefinitions, bool KeepRoleAssignments)
		{
			this.SecurableObjectImpl.BreakRoleDefinitionsInheritance(CopyRoleDefinitions, KeepRoleAssignments);
			this.m_RoleDefs = null;
		}

		// Token: 0x17004AD7 RID: 19159
		// (get) Token: 0x0600F3A6 RID: 62374 RVA: 0x005F8010 File Offset: 0x005F6210
		public SPUserCollection Users
		{
			get
			{
				return this.RoleAssignments.Users;
			}
		}

		// Token: 0x17004AD8 RID: 19160
		// (get) Token: 0x0600F3A7 RID: 62375 RVA: 0x005F801D File Offset: 0x005F621D
		public SPUserCollection AllUsers
		{
			get
			{
				if (this.m_AllUsers == null)
				{
					this.m_AllUsers = new SPUserCollection(this, null, this, null, SPUserCollectionType.UCT_WebUsers);
				}
				return this.m_AllUsers;
			}
		}

		// Token: 0x17004AD9 RID: 19161
		// (get) Token: 0x0600F3A8 RID: 62376 RVA: 0x005F803D File Offset: 0x005F623D
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPUserCollection SiteUsers
		{
			get
			{
				if (this.m_SiteUsers == null)
				{
					this.m_SiteUsers = new SPUserCollection(this, null, null, null, SPUserCollectionType.UCT_SiteUsers);
				}
				return this.m_SiteUsers;
			}
		}

		// Token: 0x0600F3A9 RID: 62377 RVA: 0x005F805D File Offset: 0x005F625D
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read, RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.SPException$-2146232832", ErrorType = typeof(SPException), Condition = "User cannot be found.", ErrorCode = -2146232832)]
		[ClientCallableExceptionConstraint(FixedId = "System.UnauthorizedAccessException$-2147024891", ErrorType = typeof(UnauthorizedAccessException), Condition = "Access is denied.")]
		internal SPUser GetUserById(int userId)
		{
			return this.SiteUsers.GetByID(userId);
		}

		// Token: 0x17004ADA RID: 19162
		// (get) Token: 0x0600F3AA RID: 62378 RVA: 0x005F806C File Offset: 0x005F626C
		public SPUserCollection SiteAdministrators
		{
			get
			{
				if (!this.UserIsSiteAuditor)
				{
					ULS.SendTraceTag(20739793U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The user is not a site auditor so they cannot look at the site admin user collection. Setting access denied.");
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
				if (this.m_SiteAdmins == null)
				{
					this.m_SiteAdmins = new SPUserCollection(this, null, null, null, SPUserCollectionType.UCT_SiteAdmins);
				}
				return this.m_SiteAdmins;
			}
		}

		// Token: 0x17004ADB RID: 19163
		// (get) Token: 0x0600F3AB RID: 62379 RVA: 0x005F80C0 File Offset: 0x005F62C0
		internal Guid UserInfoListId
		{
			get
			{
				this.InitWeb();
				return this.m_guidUserInfoListId;
			}
		}

		// Token: 0x17004ADC RID: 19164
		// (get) Token: 0x0600F3AC RID: 62380 RVA: 0x005F80CE File Offset: 0x005F62CE
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPList SiteUserInfoList
		{
			get
			{
				if (this.m_userInfoLists == null)
				{
					this.m_userInfoLists = new SPListCollection(this);
				}
				return this.m_userInfoLists.GetList(this.UserInfoListId, true);
			}
		}

		// Token: 0x17004ADD RID: 19165
		// (get) Token: 0x0600F3AD RID: 62381 RVA: 0x005F80F6 File Offset: 0x005F62F6
		public SPGroupCollection Groups
		{
			get
			{
				return this.RoleAssignments.Groups;
			}
		}

		// Token: 0x17004ADE RID: 19166
		// (get) Token: 0x0600F3AE RID: 62382 RVA: 0x005F8103 File Offset: 0x005F6303
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPGroupCollection SiteGroups
		{
			get
			{
				if (this.m_SiteGroups == null)
				{
					this.m_SiteGroups = new SPGroupCollection(this, null, null, null, false, SPGroupCollectionType.GRCT_SiteWeb);
				}
				return this.m_SiteGroups;
			}
		}

		// Token: 0x0600F3AF RID: 62383 RVA: 0x005F8124 File Offset: 0x005F6324
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public IEnumerable<SPSiteAppPrincipalInfo> GetSiteAppPrincipals()
		{
			this.CheckPermissions(SPBasePermissions.BrowseUserInfo);
			List<SPSiteAppPrincipalInfo> list = new List<SPSiteAppPrincipalInfo>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetAppPrincipals(new Guid?(this.Site.ID)))
			{
				using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						int num = 0;
						int @int = sqlDataReader.GetInt32(num++);
						string @string = sqlDataReader.GetString(num++);
						string string2 = sqlDataReader.GetString(num++);
						list.Add(new SPSiteAppPrincipalInfo(@int, @string, string2));
					}
				}
			}
			return list;
		}

		// Token: 0x17004ADF RID: 19167
		// (get) Token: 0x0600F3B0 RID: 62384 RVA: 0x005F81EC File Offset: 0x005F63EC
		internal string SiteUserAccountDirectoryPath
		{
			get
			{
				if (this.m_siteUserAccountDirectoryPath == null && (this.Site.Flags & SPSite.BitField.userAccountRestriction) != ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled))
				{
					this.m_siteUserAccountDirectoryPath = this.Request.GetUserAccountDirectoryPath(this.Url, false);
				}
				return this.m_siteUserAccountDirectoryPath;
			}
		}

		// Token: 0x0600F3B1 RID: 62385 RVA: 0x005F8228 File Offset: 0x005F6428
		internal string GetSiteUserAccountDirectoryPath()
		{
			string text = null;
			if (this.Site.SiteSubscription != null)
			{
				SPServiceContext context = SPServiceContext.GetContext(this.Site);
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
				settings.TryGetAdminProperty("UserAccountDirectoryPath", out text);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = this.SiteUserAccountDirectoryPath;
			}
			return text;
		}

		// Token: 0x17004AE0 RID: 19168
		// (get) Token: 0x0600F3B2 RID: 62386 RVA: 0x005F8275 File Offset: 0x005F6475
		public bool AllowAnonymousAccess
		{
			get
			{
				return this.AnonymousState == SPWeb.WebAnonymousState.On;
			}
		}

		// Token: 0x17004AE1 RID: 19169
		// (get) Token: 0x0600F3B3 RID: 62387 RVA: 0x005F8280 File Offset: 0x005F6480
		// (set) Token: 0x0600F3B4 RID: 62388 RVA: 0x005F82A8 File Offset: 0x005F64A8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPWeb.WebAnonymousState AnonymousState
		{
			get
			{
				SPBasePermissions anonymousPermMask = this.AnonymousPermMask64;
				if (SPBasePermissions.EmptyMask == anonymousPermMask)
				{
					return SPWeb.WebAnonymousState.Disabled;
				}
				if (SPBasePermissions.Open == anonymousPermMask)
				{
					return SPWeb.WebAnonymousState.Enabled;
				}
				return SPWeb.WebAnonymousState.On;
			}
			set
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				if (SPWeb.WebAnonymousState.Enabled == value)
				{
					spbasePermissions = SPBasePermissions.Open;
				}
				else if (SPWeb.WebAnonymousState.On == value)
				{
					spbasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.ViewVersions | SPBasePermissions.Open | SPBasePermissions.ViewPages | (~(SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseRemoteAPIs) & this.RoleDefinitions.GetByType(SPRoleType.Guest).BasePermissions);
				}
				this.AnonymousPermMask64 = spbasePermissions;
			}
		}

		// Token: 0x17004AE2 RID: 19170
		// (get) Token: 0x0600F3B5 RID: 62389 RVA: 0x005F82F3 File Offset: 0x005F64F3
		public bool HasUniqueRoleDefinitions
		{
			get
			{
				return this.RoleDefinitions.WebId == this.ID;
			}
		}

		// Token: 0x17004AE3 RID: 19171
		// (get) Token: 0x0600F3B6 RID: 62390 RVA: 0x005F830B File Offset: 0x005F650B
		public SPWeb FirstUniqueRoleDefinitionWeb
		{
			get
			{
				return this.GetFirstUniqueRoleDefinitionWeb(false);
			}
		}

		// Token: 0x0600F3B7 RID: 62391 RVA: 0x005F8314 File Offset: 0x005F6514
		internal SPWeb GetFirstUniqueRoleDefinitionWeb(bool bFetchMetaInfo)
		{
			string webUrl = this.Request.GetWebUrl(this.Site.ID, this.RoleDefinitions.WebId, this.Site.DefaultPageUrl);
			if (webUrl == this.ServerRelativeUrl)
			{
				return this;
			}
			return this.Site.OpenWeb(webUrl, bFetchMetaInfo ? 256 : 0);
		}

		// Token: 0x17004AE4 RID: 19172
		// (get) Token: 0x0600F3B8 RID: 62392 RVA: 0x005F8375 File Offset: 0x005F6575
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPRoleDefinitionCollection RoleDefinitions
		{
			get
			{
				if (this.m_RoleDefs == null)
				{
					this.m_RoleDefs = new SPRoleDefinitionCollection(this);
				}
				return this.m_RoleDefs;
			}
		}

		// Token: 0x17004AE5 RID: 19173
		// (get) Token: 0x0600F3B9 RID: 62393 RVA: 0x005F8391 File Offset: 0x005F6591
		public SPWeb FirstUniqueAncestorWeb
		{
			get
			{
				return (SPWeb)this.FirstUniqueAncestorSecurableObject;
			}
		}

		// Token: 0x0600F3BA RID: 62394 RVA: 0x005F839E File Offset: 0x005F659E
		internal SPWeb GetFirstUniqueAncestorWeb(bool bFetchMetaInfo)
		{
			return (SPWeb)this.GetFirstUniqueAncestorWebSecurableObject(bFetchMetaInfo);
		}

		// Token: 0x17004AE6 RID: 19174
		// (get) Token: 0x0600F3BB RID: 62395 RVA: 0x005F83AC File Offset: 0x005F65AC
		public override SPBasePermissions EffectiveBasePermissions
		{
			get
			{
				if (!this.m_bFetchedEffectivePermMask)
				{
					this.m_EffectivePermMask = (SPBasePermissions)this.Request.GetWebListPermMask(this.Url, null);
					this.m_bFetchedEffectivePermMask = true;
				}
				return this.m_EffectivePermMask | SPSecurity.PermissionsAdded.Permissions;
			}
		}

		// Token: 0x17004AE7 RID: 19175
		// (get) Token: 0x0600F3BC RID: 62396 RVA: 0x005F83E6 File Offset: 0x005F65E6
		internal SPBasePermissions PermissionsRemovedBySiteDenyMask
		{
			get
			{
				return (SPBasePermissions)this.Request.GetPermsRemovedByDenyPerm(this.Url);
			}
		}

		// Token: 0x17004AE8 RID: 19176
		// (get) Token: 0x0600F3BD RID: 62397 RVA: 0x005F83F9 File Offset: 0x005F65F9
		internal bool IsLockedForAppUpgrade
		{
			get
			{
				this.InitWeb();
				return (this.m_lFlags & 33554432) == 33554432;
			}
		}

		// Token: 0x17004AE9 RID: 19177
		// (get) Token: 0x0600F3BE RID: 62398 RVA: 0x005F8414 File Offset: 0x005F6614
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(Name = "EffectiveBasePermissions", ExcludeFromDefaultRetrieve = true)]
		internal SPBasePermissions_Client EffectiveBasePermissions_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.EffectiveBasePermissions);
			}
		}

		// Token: 0x0600F3BF RID: 62399 RVA: 0x005F8424 File Offset: 0x005F6624
		internal int[] GetAllGroupIdsForCurrentUser()
		{
			object obj = null;
			uint num = 0U;
			this.Request.GetAllGroupsForCurrentUser(this.Url, out num, out obj);
			return (int[])obj;
		}

		// Token: 0x0600F3C0 RID: 62400 RVA: 0x005F8454 File Offset: 0x005F6654
		internal SPRoleDefinitionBindingCollection GetAllRolesForCurrentUserAtScope(Guid scopeId)
		{
			object obj = null;
			uint num = 0U;
			this.Request.GetAllRolesForCurrentUser(this.Url, scopeId, out num, out obj);
			object[,] array = (object[,])obj;
			SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
			SPRoleDefinitionCollection roleDefinitions = this.RoleDefinitions;
			int num2 = 0;
			while ((long)num2 < (long)((ulong)num))
			{
				sproleDefinitionBindingCollection.AddInternal(roleDefinitions.GetById((int)array[0, num2]));
				num2++;
			}
			return sproleDefinitionBindingCollection;
		}

		// Token: 0x17004AEA RID: 19178
		// (get) Token: 0x0600F3C1 RID: 62401 RVA: 0x005F84C0 File Offset: 0x005F66C0
		// (set) Token: 0x0600F3C2 RID: 62402 RVA: 0x005F84CE File Offset: 0x005F66CE
		public SPBasePermissions AnonymousPermMask64
		{
			get
			{
				this.InitWeb();
				return this.m_AnonymousMask;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.InitWeb();
				if (!this.HasUniqueRoleAssignments)
				{
					throw new SPException(SPResource.GetString("InheritedWeb", new object[0]));
				}
				this.Request.SetAnonymousAccessMask(this.Url, null, (ulong)value);
				this.m_AnonymousMask = value;
			}
		}

		// Token: 0x17004AEB RID: 19179
		// (get) Token: 0x0600F3C3 RID: 62403 RVA: 0x005F850E File Offset: 0x005F670E
		public override SPSecurableObject FirstUniqueAncestorSecurableObject
		{
			get
			{
				return this.GetFirstUniqueAncestorWebSecurableObject(false);
			}
		}

		// Token: 0x0600F3C4 RID: 62404 RVA: 0x005F8518 File Offset: 0x005F6718
		internal SPSecurableObject GetFirstUniqueAncestorWebSecurableObject(bool bFetchMetaInfo)
		{
			this.InitWebPublic();
			if (!this.m_bFirstUniqueAncestorWebInited)
			{
				StorePath firstUniqueAncestorWebUrl = this.Request.GetFirstUniqueAncestorWebUrl(SPResourcePath.ToStorePath(this.Path));
				if (firstUniqueAncestorWebUrl.strPath == null)
				{
					this.m_FirstUniqueAncestorWeb = null;
				}
				else if (firstUniqueAncestorWebUrl.strPath == SPResourcePath.GetDecodedUrlOrDefault(this.m_strServerRelativeUrl))
				{
					this.m_FirstUniqueAncestorWeb = this;
				}
				else
				{
					this.m_FirstUniqueAncestorWeb = this.Site.OpenWeb(firstUniqueAncestorWebUrl.strPath, bFetchMetaInfo ? 256 : 0);
				}
				this.m_bFirstUniqueAncestorWebInited = true;
			}
			return this.m_FirstUniqueAncestorWeb;
		}

		// Token: 0x17004AEC RID: 19180
		// (get) Token: 0x0600F3C5 RID: 62405 RVA: 0x005F85AE File Offset: 0x005F67AE
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override SPReusableAcl ReusableAcl
		{
			get
			{
				return this.GetReusableAcl(true, false);
			}
		}

		// Token: 0x0600F3C6 RID: 62406 RVA: 0x005F85B8 File Offset: 0x005F67B8
		internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
		{
			if (useCache && !requirePermissionCheck)
			{
				if (this.m_acl == null)
				{
					this.m_acl = new SPReusableAcl(this, requirePermissionCheck);
				}
				return this.m_acl;
			}
			return new SPReusableAcl(this, requirePermissionCheck);
		}

		// Token: 0x17004AED RID: 19181
		// (get) Token: 0x0600F3C7 RID: 62407 RVA: 0x005F85E3 File Offset: 0x005F67E3
		// (set) Token: 0x0600F3C8 RID: 62408 RVA: 0x005F85FA File Offset: 0x005F67FA
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true)]
		public bool AllowAutomaticASPXPageIndexing
		{
			get
			{
				this.InitWeb();
				return (this.m_lFlags & 1024) == 0;
			}
			set
			{
				this.InitWeb();
				if (value)
				{
					this.m_lFlags &= -1025;
				}
				else
				{
					this.m_lFlags |= 1024;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004AEE RID: 19182
		// (get) Token: 0x0600F3C9 RID: 62409 RVA: 0x005F8632 File Offset: 0x005F6832
		// (set) Token: 0x0600F3CA RID: 62410 RVA: 0x005F865C File Offset: 0x005F685C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public WebASPXPageIndexMode ASPXPageIndexMode
		{
			get
			{
				this.InitWeb();
				if ((this.m_lFlags & 2048) != 0)
				{
					return WebASPXPageIndexMode.Always;
				}
				if ((this.m_lFlags & 4096) != 0)
				{
					return WebASPXPageIndexMode.Never;
				}
				return WebASPXPageIndexMode.Automatic;
			}
			set
			{
				this.InitWeb();
				if (value == WebASPXPageIndexMode.Always)
				{
					this.m_lFlags |= 2048;
					this.m_lFlags &= -4097;
				}
				else if (value == WebASPXPageIndexMode.Never)
				{
					this.m_lFlags |= 4096;
					this.m_lFlags &= -2049;
				}
				else
				{
					this.m_lFlags &= -4097;
					this.m_lFlags &= -2049;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004AEF RID: 19183
		// (get) Token: 0x0600F3CB RID: 62411 RVA: 0x005F86F0 File Offset: 0x005F68F0
		public bool ASPXPageIndexed
		{
			get
			{
				bool flag;
				if (this.ASPXPageIndexMode == WebASPXPageIndexMode.Automatic)
				{
					flag = this.AllowAutomaticASPXPageIndexing;
				}
				else
				{
					flag = this.ASPXPageIndexMode == WebASPXPageIndexMode.Always;
				}
				return flag;
			}
		}

		// Token: 0x0600F3CC RID: 62412 RVA: 0x005F8719 File Offset: 0x005F6919
		public void RecalculateWebFineGrainedPermissions()
		{
			this.Request.ReCalculateWebFGP(this.Url);
		}

		// Token: 0x0600F3CD RID: 62413 RVA: 0x005F872C File Offset: 0x005F692C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public void BypassUseRemoteApis()
		{
			this.Request.BypassUseRemoteApis(true);
		}

		// Token: 0x0600F3CE RID: 62414 RVA: 0x005F873A File Offset: 0x005F693A
		public bool IsCurrentUserMemberOfGroup(int groupId)
		{
			return this.Request.IsCurrentUserMemberOfGroup(groupId);
		}

		// Token: 0x0600F3CF RID: 62415 RVA: 0x005F8748 File Offset: 0x005F6948
		[ClientCallableMethod(Name = "DoesUserHavePermissions", OperationType = OperationType.Read)]
		internal bool DoesUserHavePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPBasePermissions_Client permissionMask)
		{
			if (permissionMask == null)
			{
				throw new ArgumentNullException("permissionMask");
			}
			return this.DoesUserHavePermissions(permissionMask.BasePermissions);
		}

		// Token: 0x0600F3D0 RID: 62416 RVA: 0x005F8764 File Offset: 0x005F6964
		internal void CheckAccessContentTypesPermission(bool update)
		{
			if (update)
			{
				this.CheckPermissions(SPBasePermissions.ManageLists);
				return;
			}
			this.CheckPermissions(SPBasePermissions.Open);
		}

		// Token: 0x0600F3D1 RID: 62417 RVA: 0x005F8782 File Offset: 0x005F6982
		public override SPBasePermissions GetUserEffectivePermissions(string userName)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetPermissions(userName, this, this, false);
		}

		// Token: 0x0600F3D2 RID: 62418 RVA: 0x005F878D File Offset: 0x005F698D
		[ClientCallableMethod(Name = "GetUserEffectivePermissions", OperationType = OperationType.Read)]
		internal SPBasePermissions_Client GetUserEffectivePermissions_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string userName)
		{
			if (string.IsNullOrEmpty(userName))
			{
				throw new ArgumentNullException("userName");
			}
			return new SPBasePermissions_Client(this.GetUserEffectivePermissions(userName));
		}

		// Token: 0x0600F3D3 RID: 62419 RVA: 0x005F87AE File Offset: 0x005F69AE
		internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionsOptimized(user, this, this);
		}

		// Token: 0x0600F3D4 RID: 62420 RVA: 0x005F87B8 File Offset: 0x005F69B8
		public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.GetPermissionInfo(userName, this, this);
		}

		// Token: 0x0600F3D5 RID: 62421 RVA: 0x005F87C4 File Offset: 0x005F69C4
		public bool DoesUserHavePermissions(string login, SPBasePermissions permissionMask)
		{
			SPBasePermissions userEffectivePermissions = this.GetUserEffectivePermissions(login);
			return (userEffectivePermissions & permissionMask) == permissionMask;
		}

		// Token: 0x0600F3D6 RID: 62422 RVA: 0x005F87E0 File Offset: 0x005F69E0
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(InvalidOperationException), Condition = "There are uncommitted changes on the site", ErrorCode = -1)]
		[ClientCallable]
		public override void ResetRoleInheritance()
		{
			if (this.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", new object[] { this.Url }));
			}
			base.ResetRoleInheritance();
			this.m_RoleDefs = null;
		}

		// Token: 0x0600F3D7 RID: 62423 RVA: 0x005F8824 File Offset: 0x005F6A24
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(InvalidOperationException), Condition = "There are uncommitted changes on the site", ErrorCode = -1)]
		public override void BreakRoleInheritance(bool copyRoleAssignments, bool clearSubscopes)
		{
			if (this.IsRootWeb)
			{
				throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", new object[] { this.Url }));
			}
			base.BreakRoleInheritance(copyRoleAssignments, clearSubscopes);
		}

		// Token: 0x0600F3D8 RID: 62424 RVA: 0x005F8864 File Offset: 0x005F6A64
		internal void CheckCurrentUserIsSiteAdmin()
		{
			if (this.CurrentUser == null)
			{
				ULS.SendTraceTag(20739794U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "There is no current user so they cannot check the site admin status. Setting access denied.");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				return;
			}
			if (!this.CurrentUser.IsSiteAdmin)
			{
				ULS.SendTraceTag(20739795U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.High, "The current user is not a site admin. Setting access denied.");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}

		// Token: 0x0600F3D9 RID: 62425 RVA: 0x005F88C9 File Offset: 0x005F6AC9
		internal void CheckCurrentUserIsSiteAuditor()
		{
			if (this.CurrentUser == null || !this.CurrentUser.IsSiteAuditor)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}

		// Token: 0x0600F3DA RID: 62426 RVA: 0x005F88EB File Offset: 0x005F6AEB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
		public Collection<SPWebListInfo> GetWebsAndListsWithUniquePermissions()
		{
			return this.GetWebsAndListsWithUniquePermissions(false);
		}

		// Token: 0x0600F3DB RID: 62427 RVA: 0x005F88F4 File Offset: 0x005F6AF4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
		public Collection<SPWebListInfo> GetWebsAndListsWithUniquePermissions(bool excludeUnbrokenWebs)
		{
			if (!SPKillSwitch.IsActivated(SPWeb.KillSwitch_RequireSiteAuditorPermissionsInGetWebsAndListsWithUniquePermissions, "11/11/2016", "ICM25813021_CannotCheckSiteAdminInReadOnlyDRFarms"))
			{
				this.CheckCurrentUserIsSiteAuditor();
			}
			else
			{
				this.CheckCurrentUserIsSiteAdmin();
			}
			Collection<Guid> collection = new Collection<Guid>();
			Collection<SPWebListInfo> collection2 = new Collection<SPWebListInfo>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetWebsAndListsWithUniquePermissions(new Guid?(this.Site.ID), new Guid?(this.ID), this.StoreRelativeUrl))
			{
				using (SqlDataReader sqlDataReader = this.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							this.ProcessWebListInfo(sqlDataReader, collection2, collection, false, false);
						}
					}
					bool flag = sqlDataReader.NextResult();
					if (flag && sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							this.ProcessWebListInfo(sqlDataReader, collection2, collection, false, false);
						}
					}
					flag = sqlDataReader.NextResult();
					if (flag && sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							this.ProcessWebListInfo(sqlDataReader, collection2, collection, true, excludeUnbrokenWebs);
						}
					}
					flag = sqlDataReader.NextResult();
					if (flag && sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read())
						{
							this.ProcessWebListInfo(sqlDataReader, collection2, collection, true, excludeUnbrokenWebs);
						}
					}
				}
			}
			return collection2;
		}

		// Token: 0x0600F3DC RID: 62428 RVA: 0x005F8A3C File Offset: 0x005F6C3C
		private void ProcessWebListInfo(SqlDataReader dr, Collection<SPWebListInfo> webListInfos, Collection<Guid> webIds, bool includeListInfo, bool excludeWebInfo)
		{
			string @string = dr.GetString(0);
			Guid guid = dr.GetGuid(1);
			string string2 = dr.GetString(2);
			if (!excludeWebInfo && !webIds.Contains(guid))
			{
				webIds.Add(guid);
				SPWebListInfo spwebListInfo = new SPWebListInfo(@string, guid, string2, SPObjectType.Web, Guid.Empty, !includeListInfo);
				webListInfos.Add(spwebListInfo);
			}
			if (includeListInfo)
			{
				string string3 = dr.GetString(3);
				Guid guid2 = dr.GetGuid(4);
				string string4 = dr.GetString(5);
				bool boolean = dr.GetBoolean(6);
				SPWebListInfo spwebListInfo2 = new SPWebListInfo(string3, guid, string4, SPObjectType.List, guid2, boolean);
				webListInfos.Add(spwebListInfo2);
			}
		}

		// Token: 0x0600F3DD RID: 62429 RVA: 0x005F8AD4 File Offset: 0x005F6CD4
		private void EnsureAssociatedGroupInited()
		{
			if (this.m_associatedGroupInited)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			List<int> list = new List<int>();
			string text = this.AllProperties["vti_associateownergroup"] as string;
			int num4;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num4) && num4 > 0)
			{
				num = num4;
				list.Add(num4);
			}
			text = this.AllProperties["vti_associatemembergroup"] as string;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num4) && num4 > 0)
			{
				num2 = num4;
				list.Add(num4);
			}
			text = this.AllProperties["vti_associatevisitorgroup"] as string;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num4) && num4 > 0)
			{
				num3 = num4;
				list.Add(num4);
			}
			List<int> list2 = new List<int>();
			text = this.AllProperties["vti_associategroups"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				foreach (string text2 in text.Split(new char[] { ';' }))
				{
					if (int.TryParse(text2, out num4) && num4 > 0)
					{
						list.Add(num4);
						list2.Add(num4);
					}
				}
			}
			SPGroupCollection collection = this.SiteGroups.GetCollection(list.ToArray());
			Dictionary<int, SPGroup> dictionary = new Dictionary<int, SPGroup>();
			foreach (object obj in collection)
			{
				SPGroup spgroup = (SPGroup)obj;
				dictionary[spgroup.ID] = spgroup;
			}
			SPGroup spgroup2 = null;
			if (dictionary.TryGetValue(num, out spgroup2))
			{
				this.m_ownerGroup = spgroup2;
			}
			if (dictionary.TryGetValue(num2, out spgroup2))
			{
				this.m_memberGroup = spgroup2;
			}
			if (dictionary.TryGetValue(num3, out spgroup2))
			{
				this.m_visitorGroup = spgroup2;
			}
			this.m_associatedGroupList = new List<SPGroup>();
			foreach (int num5 in list2)
			{
				if (dictionary.TryGetValue(num5, out spgroup2) && spgroup2 != null)
				{
					this.m_associatedGroupList.Add(spgroup2);
				}
			}
			this.m_associatedGroupInited = true;
		}

		// Token: 0x0600F3DE RID: 62430 RVA: 0x005F8D40 File Offset: 0x005F6F40
		private void SetAssociatedGroupsToPropertyBag()
		{
			if (!this.m_associatedGroupInited)
			{
				return;
			}
			if (this.m_ownerGroup == null)
			{
				this.AllProperties.Remove("vti_associateownergroup");
			}
			else
			{
				this.AllProperties["vti_associateownergroup"] = this.m_ownerGroup.ID.ToString(CultureInfo.InvariantCulture);
			}
			if (this.m_memberGroup == null)
			{
				this.AllProperties.Remove("vti_associatemembergroup");
			}
			else
			{
				this.AllProperties["vti_associatemembergroup"] = this.m_memberGroup.ID.ToString(CultureInfo.InvariantCulture);
			}
			if (this.m_visitorGroup == null)
			{
				this.AllProperties.Remove("vti_associatevisitorgroup");
			}
			else
			{
				this.AllProperties["vti_associatevisitorgroup"] = this.m_visitorGroup.ID.ToString(CultureInfo.InvariantCulture);
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPGroup spgroup in this.m_associatedGroupList)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(spgroup.ID.ToString(CultureInfo.InvariantCulture));
			}
			this.AllProperties["vti_associategroups"] = stringBuilder.ToString();
		}

		// Token: 0x0600F3DF RID: 62431 RVA: 0x005F8EA8 File Offset: 0x005F70A8
		private void AddToAssociatedGroupList(SPGroup group, bool addAtBegin)
		{
			if (this.m_associatedGroupList == null || group == null)
			{
				return;
			}
			for (int i = 0; i < this.m_associatedGroupList.Count; i++)
			{
				if (this.m_associatedGroupList[i].ID == group.ID)
				{
					if (addAtBegin)
					{
						this.m_associatedGroupList.RemoveAt(i);
						this.m_associatedGroupList.Insert(0, group);
					}
					return;
				}
			}
			if (addAtBegin)
			{
				this.m_associatedGroupList.Insert(0, group);
				return;
			}
			this.m_associatedGroupList.Add(group);
		}

		// Token: 0x17004AF0 RID: 19184
		// (get) Token: 0x0600F3E0 RID: 62432 RVA: 0x005F8F2A File Offset: 0x005F712A
		// (set) Token: 0x0600F3E1 RID: 62433 RVA: 0x005F8F4C File Offset: 0x005F714C
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPGroup AssociatedOwnerGroup
		{
			get
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					return this.m_ownerGroup;
				}
				return this.FirstUniqueAncestorWeb.AssociatedOwnerGroup;
			}
			set
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					this.m_ownerGroup = value;
					this.AddToAssociatedGroupList(this.m_ownerGroup, false);
					return;
				}
				throw new InvalidOperationException(SPResource.GetString("AssociatedGroupsSetterNoUniquePerms", new object[0]));
			}
		}

		// Token: 0x17004AF1 RID: 19185
		// (get) Token: 0x0600F3E2 RID: 62434 RVA: 0x005F8F86 File Offset: 0x005F7186
		// (set) Token: 0x0600F3E3 RID: 62435 RVA: 0x005F8FA8 File Offset: 0x005F71A8
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPGroup AssociatedMemberGroup
		{
			get
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					return this.m_memberGroup;
				}
				return this.FirstUniqueAncestorWeb.AssociatedMemberGroup;
			}
			set
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					this.m_memberGroup = value;
					this.AddToAssociatedGroupList(this.m_memberGroup, true);
					return;
				}
				throw new InvalidOperationException(SPResource.GetString("AssociatedGroupsSetterNoUniquePerms", new object[0]));
			}
		}

		// Token: 0x17004AF2 RID: 19186
		// (get) Token: 0x0600F3E4 RID: 62436 RVA: 0x005F8FE2 File Offset: 0x005F71E2
		// (set) Token: 0x0600F3E5 RID: 62437 RVA: 0x005F9004 File Offset: 0x005F7204
		[ClientCallable(RequiredRight = ResourceRight.DefaultExceptAnonymous)]
		public SPGroup AssociatedVisitorGroup
		{
			get
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					return this.m_visitorGroup;
				}
				return this.FirstUniqueAncestorWeb.AssociatedVisitorGroup;
			}
			set
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					this.m_visitorGroup = value;
					this.AddToAssociatedGroupList(this.m_visitorGroup, false);
					return;
				}
				throw new InvalidOperationException(SPResource.GetString("AssociatedGroupsSetterNoUniquePerms", new object[0]));
			}
		}

		// Token: 0x17004AF3 RID: 19187
		// (get) Token: 0x0600F3E6 RID: 62438 RVA: 0x005F903E File Offset: 0x005F723E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IList<SPGroup> AssociatedGroups
		{
			get
			{
				if (this.HasUniqueRoleAssignments)
				{
					this.EnsureAssociatedGroupInited();
					return this.m_associatedGroupList;
				}
				return this.FirstUniqueAncestorWeb.AssociatedGroups;
			}
		}

		// Token: 0x0600F3E7 RID: 62439 RVA: 0x005F9060 File Offset: 0x005F7260
		[ClientCallableMethod]
		public void CreateDefaultAssociatedGroups(string userLogin, string userLogin2, string groupNameSeed)
		{
			SPUtilityInternal.CreateDefaultSharePointGroups(this, userLogin, userLogin2, groupNameSeed, true);
		}

		// Token: 0x0600F3E8 RID: 62440 RVA: 0x005F906C File Offset: 0x005F726C
		internal void CreateDefaultAssociatedGroups(string userLogin, string userLogin2, string groupNameSeed, bool currentUserIsBackupOwner)
		{
			SPUtilityInternal.CreateDefaultSharePointGroups(this, userLogin, userLogin2, groupNameSeed, currentUserIsBackupOwner);
		}

		// Token: 0x0600F3E9 RID: 62441 RVA: 0x005F9079 File Offset: 0x005F7279
		public void RenameDefaultAssociatedGroups(string groupNameSeed)
		{
			SPUtilityInternal.RenameDefaultSharePointGroups(this, groupNameSeed);
		}

		// Token: 0x17004AF4 RID: 19188
		// (get) Token: 0x0600F3EA RID: 62442 RVA: 0x005F9082 File Offset: 0x005F7282
		// (set) Token: 0x0600F3EB RID: 62443 RVA: 0x005F908A File Offset: 0x005F728A
		[Obsolete("Use the HasUniqueRoleAssignments property or BreakRoleInheritance() and ResetRoleInheritance() methods instead")]
		public bool HasUniquePerm
		{
			get
			{
				return this.HasUniqueRoleAssignments;
			}
			set
			{
				if (value)
				{
					this.SecurableObjectImpl.BreakRoleInheritance(true, false, false);
					return;
				}
				this.SecurableObjectImpl.ResetRoleInheritance();
			}
		}

		// Token: 0x17004AF5 RID: 19189
		// (get) Token: 0x0600F3EC RID: 62444 RVA: 0x005F90A9 File Offset: 0x005F72A9
		[Obsolete("Use the RoleDefinitions property instead")]
		public SPRoleCollection Roles
		{
			get
			{
				return new SPRoleCollection(this);
			}
		}

		// Token: 0x17004AF6 RID: 19190
		// (get) Token: 0x0600F3ED RID: 62445 RVA: 0x005F90B1 File Offset: 0x005F72B1
		[Obsolete("Use the RoleAssignments property instead")]
		public SPPermissionCollection Permissions
		{
			get
			{
				return new SPPermissionCollection(this, this);
			}
		}

		// Token: 0x04009684 RID: 38532
		internal const string CustomizedCssFilesSeparator = ";#";

		// Token: 0x04009685 RID: 38533
		internal const string DefaultRequestAccessEmail = "someone@example.com";

		// Token: 0x04009686 RID: 38534
		private const int GuidByteCount = 32;

		// Token: 0x04009687 RID: 38535
		private const string ExportedLanguageResourceName = "ExportedLanguage";

		// Token: 0x04009688 RID: 38536
		private const string ElementData = "data";

		// Token: 0x04009689 RID: 38537
		private const string AttributeName = "name";

		// Token: 0x0400968A RID: 38538
		private const string ElementValue = "value";

		// Token: 0x0400968B RID: 38539
		private const string ElementComment = "comment";

		// Token: 0x0400968C RID: 38540
		private const string CommentSingleLineOfText = "Single line of text";

		// Token: 0x0400968D RID: 38541
		private const string CommentMultipleLinesOfText = "Multiple lines of text";

		// Token: 0x0400968E RID: 38542
		private const string ResourceFileHeader = "<!--\r\n    Microsoft ResX Schema\r\n\r\n    Version 2.0\r\n\r\n    The primary goals of this format is to allow a simple XML format\r\n    that is mostly human readable. The generation and parsing of the\r\n    various data types are done through the TypeConverter classes\r\n    associated with the data types.\r\n\r\n    Example:\r\n\r\n    ... ado.net/XML headers & schema ...\r\n    <resheader name=\"resmimetype\">text/microsoft-resx</resheader>\r\n    <resheader name=\"version\">2.0</resheader>\r\n    <resheader name=\"reader\">System.Resources.ResXResourceReader, System.Windows.Forms, ...</resheader>\r\n    <resheader name=\"writer\">System.Resources.ResXResourceWriter, System.Windows.Forms, ...</resheader>\r\n    <data name=\"Name1\"><value>this is my long string</value><comment>this is a comment</comment></data>\r\n    <data name=\"Color1\" type=\"System.Drawing.Color, System.Drawing\">Blue</data>\r\n    <data name=\"Bitmap1\" mimetype=\"application/x-microsoft.net.object.binary.base64\">\r\n        <value>[base64 mime encoded serialized .NET Framework object]</value>\r\n    </data>\r\n    <data name=\"Icon1\" type=\"System.Drawing.Icon, System.Drawing\" mimetype=\"application/x-microsoft.net.object.bytearray.base64\">\r\n        <value>[base64 mime encoded string representing a byte array form of the .NET Framework object]</value>\r\n        <comment>This is a comment</comment>\r\n    </data>\r\n\r\n    There are any number of \"resheader\" rows that contain simple\r\n    name/value pairs.\r\n\r\n    Each data row contains a name, and value. The row also contains a\r\n    type or mimetype. Type corresponds to a .NET class that support\r\n    text/value conversion through the TypeConverter architecture.\r\n    Classes that don't support this are serialized and stored with the\r\n    mimetype set.\r\n\r\n    The mimetype is used for serialized objects, and tells the\r\n    ResXResourceReader how to depersist the object. This is currently not\r\n    extensible. For a given mimetype the value must be set accordingly:\r\n\r\n    Note - application/x-microsoft.net.object.binary.base64 is the format\r\n    that the ResXResourceWriter will generate, however the reader can\r\n    read any of the formats listed below.\r\n\r\n    mimetype: application/x-microsoft.net.object.binary.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Binary.BinaryFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.soap.base64\r\n    value   : The object must be serialized with\r\n            : System.Runtime.Serialization.Formatters.Soap.SoapFormatter\r\n            : and then encoded with base64 encoding.\r\n\r\n    mimetype: application/x-microsoft.net.object.bytearray.base64\r\n    value   : The object must be serialized into a byte array\r\n            : using a System.ComponentModel.TypeConverter\r\n            : and then encoded with base64 encoding.\r\n    -->\r\n  <xsd:schema id=\"root\" xmlns=\"\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:msdata=\"urn:schemas-microsoft-com:xml-msdata\">\r\n    <xsd:import namespace=\"http://www.w3.org/XML/1998/namespace\" />\r\n    <xsd:element name=\"root\" msdata:IsDataSet=\"true\">\r\n      <xsd:complexType>\r\n        <xsd:choice maxOccurs=\"unbounded\">\r\n          <xsd:element name=\"metadata\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" use=\"required\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"assembly\">\r\n            <xsd:complexType>\r\n              <xsd:attribute name=\"alias\" type=\"xsd:string\" />\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"data\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n                <xsd:element name=\"comment\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"2\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" msdata:Ordinal=\"1\" />\r\n              <xsd:attribute name=\"type\" type=\"xsd:string\" msdata:Ordinal=\"3\" />\r\n              <xsd:attribute name=\"mimetype\" type=\"xsd:string\" msdata:Ordinal=\"4\" />\r\n              <xsd:attribute ref=\"xml:space\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n          <xsd:element name=\"resheader\">\r\n            <xsd:complexType>\r\n              <xsd:sequence>\r\n                <xsd:element name=\"value\" type=\"xsd:string\" minOccurs=\"0\" msdata:Ordinal=\"1\" />\r\n              </xsd:sequence>\r\n              <xsd:attribute name=\"name\" type=\"xsd:string\" use=\"required\" />\r\n            </xsd:complexType>\r\n          </xsd:element>\r\n        </xsd:choice>\r\n      </xsd:complexType>\r\n    </xsd:element>\r\n  </xsd:schema>\r\n  <resheader name=\"resmimetype\">\r\n    <value>text/microsoft-resx</value>\r\n  </resheader>\r\n  <resheader name=\"version\">\r\n    <value>2.0</value>\r\n  </resheader>\r\n  <resheader name=\"reader\">\r\n    <value>System.Resources.ResXResourceReader, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>\r\n  <resheader name=\"writer\">\r\n    <value>System.Resources.ResXResourceWriter, System.Windows.Forms, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089</value>\r\n  </resheader>";

		// Token: 0x0400968F RID: 38543
		private const string OldRequestAccessEmailKey = "OldRequestAccessEmail";

		// Token: 0x04009690 RID: 38544
		private const string AccessRequestSiteDescriptionKey = "AccessRequestSiteDescription";

		// Token: 0x04009691 RID: 38545
		private const string NotificationsODBPropertyName = "SendNotificationsODB";

		// Token: 0x04009692 RID: 38546
		private const string NotificationsSharePointPropertyName = "SendNotificationsSharepoint";

		// Token: 0x04009693 RID: 38547
		private const string propertyKeyAvailableWebTemplates = "__WebTemplates";

		// Token: 0x04009694 RID: 38548
		private const string rootWebTemplatesNodeName = "webtemplates";

		// Token: 0x04009695 RID: 38549
		private const string lcidNodeName = "lcid";

		// Token: 0x04009696 RID: 38550
		private const string lcidNodeIdAttribute = "id";

		// Token: 0x04009697 RID: 38551
		private const string webTemplateNodeName = "webtemplate";

		// Token: 0x04009698 RID: 38552
		private const string webTemplateNodeNameAttribute = "name";

		// Token: 0x04009699 RID: 38553
		private const string crossLanguageLcidNodeId = "all";

		// Token: 0x0400969A RID: 38554
		private const string OfficeClientUserAgentSubstring = "Microsoft Office/16.";

		// Token: 0x0400969B RID: 38555
		private const string OfficeOutlookUserAgentSubstring = "Microsoft Outlook";

		// Token: 0x0400969C RID: 38556
		private const string OfficeOutlookMAPIUserAgentSubstring = "MAPI";

		// Token: 0x0400969D RID: 38557
		private const string cssFileCacheKey = "vti_mastercssfilecache";

		// Token: 0x0400969E RID: 38558
		private const int PortalAncestorIndex = -2;

		// Token: 0x0400969F RID: 38559
		private const string PortalNodeId = "Portal";

		// Token: 0x040096A0 RID: 38560
		private bool m_bRarePropsInited;

		// Token: 0x040096A1 RID: 38561
		private SPSite m_Site;

		// Token: 0x040096A2 RID: 38562
		private SPWeb m_ParentWeb;

		// Token: 0x040096A3 RID: 38563
		private bool m_bParentWebInited;

		// Token: 0x040096A4 RID: 38564
		private SPListCollection m_Lists;

		// Token: 0x040096A5 RID: 38565
		private SPAppTileCollection m_AppTiles;

		// Token: 0x040096A6 RID: 38566
		private string m_strTitle;

		// Token: 0x040096A7 RID: 38567
		private string m_strDescription;

		// Token: 0x040096A8 RID: 38568
		private string m_strTitleResourceId;

		// Token: 0x040096A9 RID: 38569
		private string m_strDescriptionResourceId;

		// Token: 0x040096AA RID: 38570
		private string m_strRequestAccessEmail;

		// Token: 0x040096AB RID: 38571
		private bool m_defaultEmail;

		// Token: 0x040096AC RID: 38572
		private Guid m_guidId;

		// Token: 0x040096AD RID: 38573
		private uint m_AuthorID;

		// Token: 0x040096AE RID: 38574
		private string m_strTheme;

		// Token: 0x040096AF RID: 38575
		private string m_strThemeCSSUrl;

		// Token: 0x040096B0 RID: 38576
		private SPResourcePath m_themedCssFolderPath;

		// Token: 0x040096B1 RID: 38577
		private string m_strAlternateCSSUrl;

		// Token: 0x040096B2 RID: 38578
		private string m_strCustomizedCssFileList;

		// Token: 0x040096B3 RID: 38579
		private string m_strCustomJSUrl;

		// Token: 0x040096B4 RID: 38580
		private string m_strAlternateHeaderUrl;

		// Token: 0x040096B5 RID: 38581
		private SPResourcePath m_masterPath;

		// Token: 0x040096B6 RID: 38582
		private bool m_masterUrlChanged;

		// Token: 0x040096B7 RID: 38583
		private SPResourcePath m_customMasterPath;

		// Token: 0x040096B8 RID: 38584
		private string m_strSiteLogoUrl;

		// Token: 0x040096B9 RID: 38585
		private string m_strSiteLogoDescription;

		// Token: 0x040096BA RID: 38586
		private SPResourcePath m_welcomePagePath;

		// Token: 0x040096BB RID: 38587
		private string m_strWelcomePageParameters;

		// Token: 0x040096BC RID: 38588
		private int m_uiVersion = -1;

		// Token: 0x040096BD RID: 38589
		private short m_clientTag;

		// Token: 0x040096BE RID: 38590
		private uint m_nLanguage;

		// Token: 0x040096BF RID: 38591
		private CultureInfo m_LanguageCulture;

		// Token: 0x040096C0 RID: 38592
		private CultureInfo m_Locale;

		// Token: 0x040096C1 RID: 38593
		private int m_lcid;

		// Token: 0x040096C2 RID: 38594
		private int m_CurrencyLocaleID;

		// Token: 0x040096C3 RID: 38595
		private SPRegionalSettings m_spRegionalSettings;

		// Token: 0x040096C4 RID: 38596
		private short m_nMeetingCount = -2;

		// Token: 0x040096C5 RID: 38597
		private SPMeeting m_MeetingInformation;

		// Token: 0x040096C6 RID: 38598
		private int m_lFlags = -1;

		// Token: 0x040096C7 RID: 38599
		private long m_lFlags2 = -1L;

		// Token: 0x040096C8 RID: 38600
		private int m_lDontIgnoreFlagsMask;

		// Token: 0x040096C9 RID: 38601
		private bool m_bPortalMember;

		// Token: 0x040096CA RID: 38602
		private TriState m_tHasExternalSecurityProvider = TriState.NA;

		// Token: 0x040096CB RID: 38603
		private string m_strExternalSecurityProviderSetting;

		// Token: 0x040096CC RID: 38604
		private string m_strWebTemplate;

		// Token: 0x040096CD RID: 38605
		private int m_nWebTemplateId = -1;

		// Token: 0x040096CE RID: 38606
		private short? m_nProvisionConfig;

		// Token: 0x040096CF RID: 38607
		private short? m_siteClientTag;

		// Token: 0x040096D0 RID: 38608
		private string m_siteClientTagStr;

		// Token: 0x040096D1 RID: 38609
		private bool m_HasUniquePerm;

		// Token: 0x040096D2 RID: 38610
		private bool m_UserIsSiteAdmin;

		// Token: 0x040096D3 RID: 38611
		private bool m_UserIsSiteAuditor;

		// Token: 0x040096D4 RID: 38612
		private TriState m_tUserIsWebAdmin = TriState.NA;

		// Token: 0x040096D5 RID: 38613
		private string m_strDefaultUrl;

		// Token: 0x040096D6 RID: 38614
		private SPResourcePath m_strDefaultPath;

		// Token: 0x040096D7 RID: 38615
		private bool m_bExactWebUrl;

		// Token: 0x040096D8 RID: 38616
		private SPResourcePath m_path;

		// Token: 0x040096D9 RID: 38617
		private SPResourcePath m_appWebPath;

		// Token: 0x040096DA RID: 38618
		private SPResourcePath m_nonAppHostHeaderPath;

		// Token: 0x040096DB RID: 38619
		private SPResourcePath m_strServerRelativeUrl;

		// Token: 0x040096DC RID: 38620
		private bool m_bSvrUrlChanged;

		// Token: 0x040096DD RID: 38621
		private string m_strName;

		// Token: 0x040096DE RID: 38622
		private bool m_bNameChanged;

		// Token: 0x040096DF RID: 38623
		private bool m_bInited;

		// Token: 0x040096E0 RID: 38624
		private bool m_bPublicPropertiesInited;

		// Token: 0x040096E1 RID: 38625
		private bool m_bSetThreadCultureAfterInit;

		// Token: 0x040096E2 RID: 38626
		private SPRequest m_Request;

		// Token: 0x040096E3 RID: 38627
		private bool m_RequestOwnedByThisWeb;

		// Token: 0x040096E4 RID: 38628
		private SPContext m_Context;

		// Token: 0x040096E5 RID: 38629
		private bool m_closed;

		// Token: 0x040096E6 RID: 38630
		private Guid m_RequestId;

		// Token: 0x040096E7 RID: 38631
		private object m_PropertyArray;

		// Token: 0x040096E8 RID: 38632
		private Hashtable m_htProperties;

		// Token: 0x040096E9 RID: 38633
		private ISet<string> m_indexedPropertyKeys;

		// Token: 0x040096EA RID: 38634
		private SPPropertyBag m_PropertyBag;

		// Token: 0x040096EB RID: 38635
		private SPModuleCollection m_modules;

		// Token: 0x040096EC RID: 38636
		private object[,] m_LocaleInfoObj;

		// Token: 0x040096ED RID: 38637
		private Guid m_guidScopeId = Guid.Empty;

		// Token: 0x040096EE RID: 38638
		private SPAlertCollection m_Alerts;

		// Token: 0x040096EF RID: 38639
		private SPListTemplateCollection m_ListTemplates;

		// Token: 0x040096F0 RID: 38640
		private SPUser m_CurrentUser;

		// Token: 0x040096F1 RID: 38641
		private uint m_webVersion;

		// Token: 0x040096F2 RID: 38642
		private SPWebPartManager _webPartManager;

		// Token: 0x040096F3 RID: 38643
		private bool m_bPortalSettingsInited;

		// Token: 0x040096F4 RID: 38644
		private string m_strPortalUrl;

		// Token: 0x040096F5 RID: 38645
		private string m_strPortalName;

		// Token: 0x040096F6 RID: 38646
		private bool m_bPortalSubInited;

		// Token: 0x040096F7 RID: 38647
		private string m_strPortalSubUrl;

		// Token: 0x040096F8 RID: 38648
		private SPWebCollection m_Webs;

		// Token: 0x040096F9 RID: 38649
		private SPWebInformationCollection m_webInformations;

		// Token: 0x040096FA RID: 38650
		private SPFeatureCollection m_Features;

		// Token: 0x040096FB RID: 38651
		private SPUserCustomActionCollection m_UserCustomActions;

		// Token: 0x040096FC RID: 38652
		private SPWorkflowTemplateCollection m_workflowTemplates;

		// Token: 0x040096FD RID: 38653
		private SPWorkflowAssociationCollection m_workflowAssociations;

		// Token: 0x040096FE RID: 38654
		private SPWorkflowCollection m_workflows;

		// Token: 0x040096FF RID: 38655
		private SPClientWebPartWrapperCollection m_clientWebParts;

		// Token: 0x04009700 RID: 38656
		private bool m_bIgnoreLock;

		// Token: 0x04009701 RID: 38657
		private WebPartConfiguration m_vsWPInfo;

		// Token: 0x04009702 RID: 38658
		private static object s_InternalSyncObject;

		// Token: 0x04009703 RID: 38659
		private ListDocsFlags m_ListDocsFlags;

		// Token: 0x04009704 RID: 38660
		private SPNavigation m_Navigation;

		// Token: 0x04009705 RID: 38661
		private SPCachedNavigation m_CachedNavigation;

		// Token: 0x04009706 RID: 38662
		private Guid m_guidUserInfoListId;

		// Token: 0x04009707 RID: 38663
		private SPFieldCollection m_flds;

		// Token: 0x04009708 RID: 38664
		private SPFieldCollection m_fldsAll;

		// Token: 0x04009709 RID: 38665
		private SPFieldTypeDefinitionCollection m_fldTypeCollection;

		// Token: 0x0400970A RID: 38666
		private SPFieldTypeDefinitionCollection m_fldTypeCollectionInternal;

		// Token: 0x0400970B RID: 38667
		private Dictionary<string, string> m_minFldTypeCollection;

		// Token: 0x0400970C RID: 38668
		private bool m_bExtendedProperties;

		// Token: 0x0400970D RID: 38669
		private DateTime m_TimeCreated;

		// Token: 0x0400970E RID: 38670
		private DateTime m_TimeLastModified;

		// Token: 0x0400970F RID: 38671
		private DateTime m_TimeLastUserModified;

		// Token: 0x04009710 RID: 38672
		private SPListCollection m_catalogs;

		// Token: 0x04009711 RID: 38673
		private bool m_bUpdateTimeCreated;

		// Token: 0x04009712 RID: 38674
		private bool m_bUpdateTimeLastModified;

		// Token: 0x04009713 RID: 38675
		private Guid m_guidParentWebId = Guid.Empty;

		// Token: 0x04009714 RID: 38676
		private Guid m_guidNavParentWebId = Guid.Empty;

		// Token: 0x04009715 RID: 38677
		private HybridDictionary m_hdPinned;

		// Token: 0x04009716 RID: 38678
		private SPAudit m_Audit;

		// Token: 0x04009717 RID: 38679
		private SPLocalizationCollection m_locsFlds;

		// Token: 0x04009718 RID: 38680
		private string m_strCtoFolderUrl;

		// Token: 0x04009719 RID: 38681
		private string m_strContentTypeOrder;

		// Token: 0x0400971A RID: 38682
		private SPList m_listWiki;

		// Token: 0x0400971B RID: 38683
		private static string s_true = "true";

		// Token: 0x0400971C RID: 38684
		private static string s_false = "false";

		// Token: 0x0400971D RID: 38685
		private static string s_NoCrawl = "NoCrawl";

		// Token: 0x0400971E RID: 38686
		private static string s_SaveSiteAsTemplateEnabled = "SaveSiteAsTemplateEnabled";

		// Token: 0x0400971F RID: 38687
		private SPUserResourceCollection m_resources;

		// Token: 0x04009720 RID: 38688
		private SPUserResourceCollection m_navParentResources;

		// Token: 0x04009721 RID: 38689
		private SPUserResource m_TitleResource;

		// Token: 0x04009722 RID: 38690
		private SPUserResource m_DescriptionResource;

		// Token: 0x04009723 RID: 38691
		private bool m_bIsDirty;

		// Token: 0x04009724 RID: 38692
		private bool m_bThemedCSSFolderUrlChanged;

		// Token: 0x04009725 RID: 38693
		private bool m_bOverwriteMUICultures;

		// Token: 0x04009726 RID: 38694
		private bool m_bMUIEnabled;

		// Token: 0x04009727 RID: 38695
		private string m_strAlternateMUICultures;

		// Token: 0x04009728 RID: 38696
		private Guid? m_appInstanceId;

		// Token: 0x04009729 RID: 38697
		private Uri m_remoteAppUrl;

		// Token: 0x0400972A RID: 38698
		private string m_remoteAppUrlString;

		// Token: 0x0400972B RID: 38699
		private string m_oauthAppId;

		// Token: 0x0400972C RID: 38700
		private string m_appDatabaseName;

		// Token: 0x0400972D RID: 38701
		private Guid m_appDatabaseServerReferenceId;

		// Token: 0x0400972E RID: 38702
		private string m_appDatabaseTargetApplicationId;

		// Token: 0x0400972F RID: 38703
		private string m_appDatabaseLastAccessedDate;

		// Token: 0x04009730 RID: 38704
		private SPAppDatabaseStorageState m_appDatabaseStorageState;

		// Token: 0x04009731 RID: 38705
		private string m_appWebDomainId;

		// Token: 0x04009732 RID: 38706
		private SPSiteSubscriptionCache m_SubscriptionCache;

		// Token: 0x04009733 RID: 38707
		private Dictionary<int, CultureInfo> m_lcidCIMap;

		// Token: 0x04009734 RID: 38708
		private SPWebFeatureDefinitionProvider m_WebFeatureDefinitionProvider;

		// Token: 0x04009735 RID: 38709
		private SPUserSolutionCollection m_WebSolutions;

		// Token: 0x04009736 RID: 38710
		private Guid m_designPackageId;

		// Token: 0x04009737 RID: 38711
		private SPActivityLogger m_activityLogger;

		// Token: 0x04009738 RID: 38712
		private static readonly Guid FilterOutlookFromOfficeClient2016KillSwitchID = new Guid("3D3DDF64-D83B-41F5-BB7C-2E87E0888467");

		// Token: 0x04009739 RID: 38713
		private static readonly Guid DipMasterPageKillSwitch = new Guid("7a020445-6054-4c35-aa0f-1c79ad9aa02e");

		// Token: 0x0400973A RID: 38714
		private static readonly Guid WebInformationLastUserModifiedDateKillSwitchId = new Guid("DCFC0E1F-C0FC-4341-8503-62B0A17C8D41");

		// Token: 0x0400973B RID: 38715
		private static readonly Guid GroupMsFormsCanBeEnabledKillSwitch = new Guid("5BD24631-A528-4119-B7FA-C3A3730B0BFA");

		// Token: 0x0400973C RID: 38716
		private static readonly Guid ThrowForNoIndexableContent = new Guid("a9f299fc-36a0-4e63-b279-d2c0a65ec85f");

		// Token: 0x0400973D RID: 38717
		private static readonly Guid ApplyRefreshActions_QuotaCheckKillSwitchID = new Guid("6c0452a6-7263-4894-9c78-fd662534c563");

		// Token: 0x0400973E RID: 38718
		private static readonly Guid SendDoNotCrawlForNoIndexableContent = new Guid("6a4a68f2-7c72-4bbc-90f9-49d601bdbc3a");

		// Token: 0x0400973F RID: 38719
		private static readonly Guid DefaultDocumenLibraryAPIKillSwitch = new Guid("11185A7D-29C2-4F2A-873E-676BFEBBAE83");

		// Token: 0x04009740 RID: 38720
		private static readonly Guid SiteCollectionAppCatalogALMKillSwitchId = new Guid("68198AEA-8BC0-40B5-BA7A-7414E834A161");

		// Token: 0x04009741 RID: 38721
		private static readonly Guid UseTemplateCheckKillSwitchId = new Guid("0CC6DA8C-AEAC-4DD4-B05C-1E487E40DA61");

		// Token: 0x04009742 RID: 38722
		private bool m_bReleasingPinnedResources;

		// Token: 0x04009743 RID: 38723
		private SPList m_newsList;

		// Token: 0x04009744 RID: 38724
		private ExternalSubscriptionStore externalSubscriptions;

		// Token: 0x04009745 RID: 38725
		private TriState m_triThemedCssFolderUrlAllowed = TriState.NA;

		// Token: 0x04009746 RID: 38726
		private static readonly Guid ReturnWelcomepagefromRootFoldersKillswitchId = new Guid("1EDBC5CC-CBA7-4BE7-A312-242F611B4314");

		// Token: 0x04009747 RID: 38727
		private static string[] allowedViewAsWelPageTemplate = new string[] { "BLANKINTERNET", "CMSPUBLISHING" };

		// Token: 0x04009748 RID: 38728
		private SPPropertyValues m_allProps;

		// Token: 0x04009749 RID: 38729
		private bool membersCanShareChanged;

		// Token: 0x0400974A RID: 38730
		private bool? membersCanShareOldValue = null;

		// Token: 0x0400974B RID: 38731
		private static readonly Guid RemoveMCSFromEnableCompanyWideSharingLinksChecksKillswitchId = new Guid("62FE43DC-055B-481E-B648-D042D5DE2D0C");

		// Token: 0x0400974C RID: 38732
		internal static readonly Guid HasPendingWebTemplateExtensionKillSwitchId = new Guid("b02286e1-f1d2-43d9-bba4-89348a3f1f9e");

		// Token: 0x0400974D RID: 38733
		internal static readonly Guid HasAutogenerateWebLogoKillSwitchId = new Guid("7384889e-1969-49eb-a369-c3712f4afcbe");

		// Token: 0x0400974E RID: 38734
		internal static readonly Guid HeaderEmphasisFlagKillSwitchId = new Guid("46766447-7cb3-4363-8bfe-aaa867de2b21");

		// Token: 0x0400974F RID: 38735
		private Dictionary<string, object> m_webData;

		// Token: 0x04009750 RID: 38736
		internal static string[] StringPropertyCopyToInheritWeb = new string[] { "vti_associategroups", "vti_associatemembergroup", "vti_associateownergroup", "vti_associatevisitorgroup" };

		// Token: 0x04009751 RID: 38737
		private static readonly HashSet<SPListTemplateType> s_mediaLibraryTemplates = new HashSet<SPListTemplateType>
		{
			SPListTemplateType.DocumentLibrary,
			SPListTemplateType.PictureLibrary,
			(SPListTemplateType)851
		};

		// Token: 0x04009752 RID: 38738
		private static readonly HashSet<SPListTemplateType> s_pageLibraryTemplates = new HashSet<SPListTemplateType>
		{
			SPListTemplateType.WebPageLibrary,
			(SPListTemplateType)850
		};

		// Token: 0x04009753 RID: 38739
		private static readonly HashSet<SPListTemplateType> s_mediaAndPageLibraryTemplates = new HashSet<SPListTemplateType>
		{
			SPListTemplateType.DocumentLibrary,
			SPListTemplateType.PictureLibrary,
			(SPListTemplateType)851,
			SPListTemplateType.WebPageLibrary,
			(SPListTemplateType)850
		};

		// Token: 0x04009754 RID: 38740
		private static readonly Guid ImproveSharingLinkHandlerErrorHandlingKillswitchId = new Guid("FE43453C-5E3E-4D33-808F-CCBFA731A855");

		// Token: 0x04009755 RID: 38741
		private static Guid RemoveQueryParameterCheckInCanonicalUrlKillswitch = new Guid("67AAC687-169D-47D4-9248-ED612985BC75");

		// Token: 0x04009756 RID: 38742
		private static Guid gWOPIFrameRequestKillSwitch = new Guid("BB0C0AEF-E14C-4DED-88F1-AD0394CFA673");

		// Token: 0x04009757 RID: 38743
		private SPEventReceiverDefinitionCollection m_eventReceivers;

		// Token: 0x04009758 RID: 38744
		private SPContentTypeCollection m_cts;

		// Token: 0x04009759 RID: 38745
		private SPContentTypeCollection m_ctsAll;

		// Token: 0x0400975A RID: 38746
		private static readonly string ClientSideComponentManifestReaderClassName = "SPClientSideComponentManifestReader";

		// Token: 0x0400975B RID: 38747
		private static readonly Guid SharedByMeGetDefaultDocLibKillSwitchId = new Guid("44E3CAE3-9308-4476-B2FD-56537C33DE75");

		// Token: 0x0400975C RID: 38748
		private string m_masterCssFile;

		// Token: 0x0400975D RID: 38749
		private bool m_masterCssUrlInited;

		// Token: 0x0400975E RID: 38750
		private SPThemeInfo m_ThemeInfo;

		// Token: 0x0400975F RID: 38751
		private static readonly Guid SecurityTrimOnQuickLaunch = new Guid("F2F16F3F-20CA-42F8-B27B-B7CC62871348");

		// Token: 0x04009760 RID: 38752
		private object[,] m_rgAncestors;

		// Token: 0x04009761 RID: 38753
		private bool m_bAncestorsInit;

		// Token: 0x04009762 RID: 38754
		private int m_ixCachedAncestor = -1;

		// Token: 0x04009763 RID: 38755
		private string m_strCachedAncestorId;

		// Token: 0x04009764 RID: 38756
		private string m_strWebId;

		// Token: 0x04009765 RID: 38757
		private static readonly Guid KillSwitch_RequireSiteAuditorPermissionsInGetWebsAndListsWithUniquePermissions = new Guid("1C35B9DA-3C8D-434E-8B4C-0BAFAFC27657");

		// Token: 0x04009766 RID: 38758
		private SPUserCollection m_AllUsers;

		// Token: 0x04009767 RID: 38759
		private SPUserCollection m_SiteUsers;

		// Token: 0x04009768 RID: 38760
		private SPGroupCollection m_SiteGroups;

		// Token: 0x04009769 RID: 38761
		private SPUserCollection m_SiteAdmins;

		// Token: 0x0400976A RID: 38762
		private SPRoleDefinitionCollection m_RoleDefs;

		// Token: 0x0400976B RID: 38763
		private SPSecurableObjectImpl m_SecurableObjectImpl;

		// Token: 0x0400976C RID: 38764
		private SPBasePermissions m_AnonymousMask;

		// Token: 0x0400976D RID: 38765
		private SPWeb m_FirstUniqueAncestorWeb;

		// Token: 0x0400976E RID: 38766
		private bool m_bFirstUniqueAncestorWebInited;

		// Token: 0x0400976F RID: 38767
		private SPReusableAcl m_acl;

		// Token: 0x04009770 RID: 38768
		internal static int UserInfoListLargeLimit = 1000;

		// Token: 0x04009771 RID: 38769
		private SPListCollection m_userInfoLists;

		// Token: 0x04009772 RID: 38770
		private string m_siteUserAccountDirectoryPath;

		// Token: 0x04009773 RID: 38771
		private bool m_bFetchedEffectivePermMask;

		// Token: 0x04009774 RID: 38772
		private SPBasePermissions m_EffectivePermMask;

		// Token: 0x04009775 RID: 38773
		private List<SPGroup> m_associatedGroupList;

		// Token: 0x04009776 RID: 38774
		private SPGroup m_ownerGroup;

		// Token: 0x04009777 RID: 38775
		private SPGroup m_memberGroup;

		// Token: 0x04009778 RID: 38776
		private SPGroup m_visitorGroup;

		// Token: 0x04009779 RID: 38777
		private bool m_associatedGroupInited;

		// Token: 0x0200170A RID: 5898
		private class SPWebCollectionProvider : SPWebCollection.ISPWebCollectionProvider
		{
			// Token: 0x0600F3F4 RID: 62452 RVA: 0x005F931A File Offset: 0x005F751A
			internal SPWebCollectionProvider(SPWeb web)
			{
				this.m_Web = web;
			}

			// Token: 0x17004AF7 RID: 19191
			// (get) Token: 0x0600F3F5 RID: 62453 RVA: 0x005F933E File Offset: 0x005F753E
			public Guid SiteId
			{
				get
				{
					return this.m_Web.Site.ID;
				}
			}

			// Token: 0x0600F3F6 RID: 62454 RVA: 0x005F9350 File Offset: 0x005F7550
			internal SPWebCollectionProvider(SPWeb web, SPBasePermissions permissionMaskFilterForUnique, SPBasePermissions permissionMaskFilterForInherited, int nWebTemplateFilter, short nConfigurationFilter, SPMeeting.MeetingCountFilter meetingCountFilter)
			{
				this.m_Web = web;
				this.m_permissionMaskFilterForUnique = permissionMaskFilterForUnique;
				this.m_permissionMaskFilterForInherited = permissionMaskFilterForInherited;
				this.m_nWebTemplateFilter = nWebTemplateFilter;
				this.m_nProvisionConfigFilter = nConfigurationFilter;
				this.m_meetingCountFilter = meetingCountFilter;
				this.m_bFilteredExtendedList = true;
			}

			// Token: 0x17004AF8 RID: 19192
			// (get) Token: 0x0600F3F7 RID: 62455 RVA: 0x005F93AC File Offset: 0x005F75AC
			public uint DefaultLanguage
			{
				get
				{
					return this.m_Web.Language;
				}
			}

			// Token: 0x17004AF9 RID: 19193
			// (get) Token: 0x0600F3F8 RID: 62456 RVA: 0x005F93B9 File Offset: 0x005F75B9
			public string DefaultWebTemplate
			{
				get
				{
					return this.m_Web.WebTemplate;
				}
			}

			// Token: 0x0600F3F9 RID: 62457 RVA: 0x005F93C8 File Offset: 0x005F75C8
			public void GetWebsData(out string[] strNames, out string[] strServiceRelUrls, out Guid[] guidWebIds, out int[] nLanguages, out string[] strTitles, out string[] strDescriptions, out string[] strCreationTimes, out string[] strModifiedTimes, out string[] strUserModifiedTimes, out bool[] bUserIsWebAdmins, out int[] nWebTemplates, out short[] nProvisionConfigs, out short[] nMeetingCounts, out int[] nUIVersions, out int[] nFlags, out string[] strMasterUrls, out string[] strCustomMasterUrls, out Guid[] appInstanceIds)
			{
				nUIVersions = null;
				nFlags = null;
				strMasterUrls = null;
				strCustomMasterUrls = null;
				object obj;
				object obj2;
				object obj3;
				object obj4;
				object obj13;
				if (this.m_bFilteredExtendedList)
				{
					object obj5;
					object obj6;
					object obj7;
					object obj8;
					object obj9;
					object obj10;
					object obj11;
					object obj12;
					this.m_Web.Request.GetSubwebsFiltered(this.m_Web.Url, (ulong)((uint)this.m_permissionMaskFilterForUnique), (ulong)((uint)this.m_permissionMaskFilterForInherited), this.m_nWebTemplateFilter, this.m_nProvisionConfigFilter, (int)this.m_meetingCountFilter, out obj, out obj2, out obj3, out obj4, out obj5, out obj6, out obj7, out obj8, out obj9, out obj10, out obj11, out obj12, out obj13);
					strNames = (string[])obj;
					strServiceRelUrls = (string[])obj;
					guidWebIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj2);
					nLanguages = (int[])obj3;
					strTitles = (string[])obj4;
					strDescriptions = (string[])obj5;
					strCreationTimes = (string[])obj6;
					strModifiedTimes = (string[])obj7;
					strUserModifiedTimes = (string[])obj8;
					bUserIsWebAdmins = (bool[])obj9;
					appInstanceIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj13);
					nWebTemplates = ((obj10 == null) ? null : ((int[])obj10));
					nProvisionConfigs = ((obj11 == null) ? null : ((short[])obj11));
					nMeetingCounts = ((obj12 == null) ? null : ((short[])obj12));
					return;
				}
				this.m_Web.Request.GetSubwebs(this.m_Web.Url, out obj, out obj2, out obj3, out obj4, out obj13);
				strNames = (string[])obj;
				strServiceRelUrls = (string[])obj;
				guidWebIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj2);
				nLanguages = (int[])obj3;
				strTitles = (string[])obj4;
				appInstanceIds = Microsoft.SharePoint.Utilities.SPUtility.ConvertByteArrayToGuidArray(obj13);
				strDescriptions = null;
				strCreationTimes = null;
				strModifiedTimes = null;
				strUserModifiedTimes = null;
				bUserIsWebAdmins = null;
				nWebTemplates = null;
				nProvisionConfigs = null;
				nMeetingCounts = null;
			}

			// Token: 0x0600F3FA RID: 62458 RVA: 0x005F955C File Offset: 0x005F775C
			public string GetSubWebTemplateName(int templateID, uint language)
			{
				string text = null;
				if (!string.IsNullOrWhiteSpace(this.m_Web.Url))
				{
					text = this.m_Web.Request.WebTemplateNameFromWebTemplateID(this.m_Web.Url, templateID, language);
				}
				return text;
			}

			// Token: 0x17004AFA RID: 19194
			// (get) Token: 0x0600F3FB RID: 62459 RVA: 0x005F959C File Offset: 0x005F779C
			public string ParentServerRelativeUrl
			{
				get
				{
					return this.m_Web.ServerRelativeUrl;
				}
			}

			// Token: 0x0600F3FC RID: 62460 RVA: 0x005F95A9 File Offset: 0x005F77A9
			public SPWeb OpenWeb(string name)
			{
				return this.m_Web.OpenWeb(name);
			}

			// Token: 0x0600F3FD RID: 62461 RVA: 0x005F95B8 File Offset: 0x005F77B8
			public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere)
			{
				return this.m_Web.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, Guid.Empty);
			}

			// Token: 0x0600F3FE RID: 62462 RVA: 0x005F95E0 File Offset: 0x005F77E0
			public SPWeb CreateWeb(string strWebUrl)
			{
				return this.m_Web.CreateWeb(strWebUrl);
			}

			// Token: 0x0600F3FF RID: 62463 RVA: 0x005F95F0 File Offset: 0x005F77F0
			public SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId)
			{
				return this.m_Web.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, bCreateUniqueSubweb, bConvertIfThere, appInstanceId);
			}

			// Token: 0x04009782 RID: 38786
			private SPWeb m_Web;

			// Token: 0x04009783 RID: 38787
			private SPBasePermissions m_permissionMaskFilterForUnique;

			// Token: 0x04009784 RID: 38788
			private SPBasePermissions m_permissionMaskFilterForInherited;

			// Token: 0x04009785 RID: 38789
			private int m_nWebTemplateFilter = -1;

			// Token: 0x04009786 RID: 38790
			private short m_nProvisionConfigFilter = -1;

			// Token: 0x04009787 RID: 38791
			private SPMeeting.MeetingCountFilter m_meetingCountFilter = SPMeeting.MeetingCountFilter.None;

			// Token: 0x04009788 RID: 38792
			private bool m_bFilteredExtendedList;
		}

		// Token: 0x0200170B RID: 5899
		private enum UriScheme
		{
			// Token: 0x0400978A RID: 38794
			Unknown,
			// Token: 0x0400978B RID: 38795
			ServerRelative,
			// Token: 0x0400978C RID: 38796
			Http,
			// Token: 0x0400978D RID: 38797
			Https
		}

		// Token: 0x0200170C RID: 5900
		public class SerializableNavigationNode
		{
			// Token: 0x0600F400 RID: 62464 RVA: 0x005F9615 File Offset: 0x005F7815
			internal SerializableNavigationNode(SPSiteMapNode siteMapNode)
			{
				this.m_siteMapNode = siteMapNode;
				this.Children = new List<SPWeb.SerializableNavigationNode>();
			}

			// Token: 0x17004AFB RID: 19195
			// (get) Token: 0x0600F401 RID: 62465 RVA: 0x005F962F File Offset: 0x005F782F
			public int Id
			{
				get
				{
					return this.m_siteMapNode.Id;
				}
			}

			// Token: 0x17004AFC RID: 19196
			// (get) Token: 0x0600F402 RID: 62466 RVA: 0x005F963C File Offset: 0x005F783C
			public string Title
			{
				get
				{
					return this.m_siteMapNode.Title;
				}
			}

			// Token: 0x17004AFD RID: 19197
			// (get) Token: 0x0600F403 RID: 62467 RVA: 0x005F9649 File Offset: 0x005F7849
			public string Url
			{
				get
				{
					return this.m_siteMapNode.Url;
				}
			}

			// Token: 0x17004AFE RID: 19198
			// (get) Token: 0x0600F404 RID: 62468 RVA: 0x005F9656 File Offset: 0x005F7856
			public bool IsDocLib
			{
				get
				{
					return this.m_siteMapNode.IsDocLib;
				}
			}

			// Token: 0x17004AFF RID: 19199
			// (get) Token: 0x0600F405 RID: 62469 RVA: 0x005F9663 File Offset: 0x005F7863
			public bool IsExternal
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17004B00 RID: 19200
			// (get) Token: 0x0600F406 RID: 62470 RVA: 0x005F9666 File Offset: 0x005F7866
			public int ParentId
			{
				get
				{
					return this.m_siteMapNode.ParentId;
				}
			}

			// Token: 0x17004B01 RID: 19201
			// (get) Token: 0x0600F407 RID: 62471 RVA: 0x005F9673 File Offset: 0x005F7873
			public SPListTemplateType ListTemplateType
			{
				get
				{
					return this.m_siteMapNode.ListTemplateType;
				}
			}

			// Token: 0x17004B02 RID: 19202
			// (get) Token: 0x0600F408 RID: 62472 RVA: 0x005F9680 File Offset: 0x005F7880
			// (set) Token: 0x0600F409 RID: 62473 RVA: 0x005F9688 File Offset: 0x005F7888
			public List<SPWeb.SerializableNavigationNode> Children { get; private set; }

			// Token: 0x0400978E RID: 38798
			private SPSiteMapNode m_siteMapNode;
		}

		// Token: 0x0200170D RID: 5901
		internal enum AncestorColumn
		{
			// Token: 0x04009791 RID: 38801
			Id,
			// Token: 0x04009792 RID: 38802
			Nav,
			// Token: 0x04009793 RID: 38803
			Url,
			// Token: 0x04009794 RID: 38804
			Title
		}

		// Token: 0x0200170E RID: 5902
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public enum WebAnonymousState
		{
			// Token: 0x04009796 RID: 38806
			Disabled,
			// Token: 0x04009797 RID: 38807
			Enabled,
			// Token: 0x04009798 RID: 38808
			On
		}
	}
}
