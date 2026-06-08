using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C8 RID: 9416
	[SubsetCallableType]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.UnsupportedExternalType, ExcludeInterface = typeof(ISerializable))]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPWorkflowActivationProperties : SPAutoSerializingObject, ISerializable, IDisposable
	{
		// Token: 0x06017046 RID: 94278 RVA: 0x008C82C3 File Offset: 0x008C64C3
		public SPWorkflowActivationProperties()
		{
		}

		// Token: 0x06017047 RID: 94279 RVA: 0x008C82D2 File Offset: 0x008C64D2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		protected SPWorkflowActivationProperties(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.m_workflow = SPGlobal.WorkflowManager.FetchRunningInstance(this.m_workflowId);
		}

		// Token: 0x06017048 RID: 94280 RVA: 0x008C82F9 File Offset: 0x008C64F9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x06017049 RID: 94281 RVA: 0x008C8304 File Offset: 0x008C6504
		internal SPWorkflowActivationProperties(SPWorkflow workflow, string initiationData, object context)
		{
			this.m_workflow = workflow;
			if (!this.SuperUserWorkflow)
			{
				throw new ArgumentException();
			}
			this.m_associationData = workflow.ParentAssociation.AssociationData;
			this.m_initiationData = initiationData;
			this.m_context = context;
			this.m_workflowId = this.Workflow.InstanceId;
			this.m_itemId = this.m_workflow.ItemId;
			this.m_listId = this.m_workflow.ListId;
			this.m_taskListId = this.Workflow.TaskListId;
			this.m_histListId = this.Workflow.HistoryListId;
			this.m_templateName = this.Workflow.ParentAssociation.Name;
			this.m_itemGuid = this.m_workflow.ItemGuid;
			this.m_webId = this.Web.ID;
			this.m_siteId = this.Site.ID;
			this.m_originator = this.OriginatorUser.LoginName;
			this.m_originatorEmail = this.OriginatorUser.Email;
			this.m_siteUrl = this.Site.Url;
			this.m_webUrl = this.Web.Url;
			this.m_itemUrl = ((this.Item == null) ? null : this.Item.Url);
			this.m_listUrl = ((this.List == null) ? null : this.List.RootFolderUrl);
			this.m_histListUrl = ((this.HistoryList == null) ? null : this.HistoryList.RootFolderUrl);
			this.m_taskListUrl = ((this.TaskList == null) ? null : this.TaskList.RootFolderUrl);
		}

		// Token: 0x17006E36 RID: 28214
		// (get) Token: 0x0601704A RID: 94282 RVA: 0x008C84A4 File Offset: 0x008C66A4
		private bool SuperUserWorkflow
		{
			get
			{
				return this.m_workflow != null && (this.m_workflow.ParentWeb.Site.AdministratorOperationMode || (this.m_workflow.ParentWeb.CurrentUser != null && this.m_workflow.ParentWeb.CurrentUser.ID == 1073741823));
			}
		}

		// Token: 0x17006E37 RID: 28215
		// (get) Token: 0x0601704B RID: 94283 RVA: 0x008C8504 File Offset: 0x008C6704
		public string TemplateName
		{
			get
			{
				return this.m_templateName;
			}
		}

		// Token: 0x17006E38 RID: 28216
		// (get) Token: 0x0601704C RID: 94284 RVA: 0x008C850C File Offset: 0x008C670C
		// (set) Token: 0x0601704D RID: 94285 RVA: 0x008C8514 File Offset: 0x008C6714
		public string AssociationData
		{
			get
			{
				return this.m_associationData;
			}
			internal set
			{
				this.m_associationData = value;
			}
		}

		// Token: 0x17006E39 RID: 28217
		// (get) Token: 0x0601704E RID: 94286 RVA: 0x008C851D File Offset: 0x008C671D
		// (set) Token: 0x0601704F RID: 94287 RVA: 0x008C8525 File Offset: 0x008C6725
		public string InitiationData
		{
			get
			{
				return this.m_initiationData;
			}
			internal set
			{
				this.m_initiationData = value;
			}
		}

		// Token: 0x17006E3A RID: 28218
		// (get) Token: 0x06017050 RID: 94288 RVA: 0x008C852E File Offset: 0x008C672E
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x17006E3B RID: 28219
		// (get) Token: 0x06017051 RID: 94289 RVA: 0x008C8536 File Offset: 0x008C6736
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x17006E3C RID: 28220
		// (get) Token: 0x06017052 RID: 94290 RVA: 0x008C853E File Offset: 0x008C673E
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x17006E3D RID: 28221
		// (get) Token: 0x06017053 RID: 94291 RVA: 0x008C8546 File Offset: 0x008C6746
		public Guid TaskListId
		{
			get
			{
				return this.m_taskListId;
			}
		}

		// Token: 0x17006E3E RID: 28222
		// (get) Token: 0x06017054 RID: 94292 RVA: 0x008C854E File Offset: 0x008C674E
		public string Originator
		{
			get
			{
				return this.m_originator;
			}
		}

		// Token: 0x17006E3F RID: 28223
		// (get) Token: 0x06017055 RID: 94293 RVA: 0x008C8556 File Offset: 0x008C6756
		public string OriginatorEmail
		{
			get
			{
				return this.m_originatorEmail;
			}
		}

		// Token: 0x17006E40 RID: 28224
		// (get) Token: 0x06017056 RID: 94294 RVA: 0x008C855E File Offset: 0x008C675E
		public int ItemId
		{
			get
			{
				return this.m_itemId;
			}
		}

		// Token: 0x17006E41 RID: 28225
		// (get) Token: 0x06017057 RID: 94295 RVA: 0x008C8566 File Offset: 0x008C6766
		public Guid WorkflowId
		{
			get
			{
				return this.m_workflowId;
			}
		}

		// Token: 0x17006E42 RID: 28226
		// (get) Token: 0x06017058 RID: 94296 RVA: 0x008C856E File Offset: 0x008C676E
		public string ItemUrl
		{
			get
			{
				return this.m_itemUrl;
			}
		}

		// Token: 0x17006E43 RID: 28227
		// (get) Token: 0x06017059 RID: 94297 RVA: 0x008C8576 File Offset: 0x008C6776
		public SPResourcePath ItemPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.ItemUrl);
			}
		}

		// Token: 0x17006E44 RID: 28228
		// (get) Token: 0x0601705A RID: 94298 RVA: 0x008C8583 File Offset: 0x008C6783
		public string ListUrl
		{
			get
			{
				return this.m_listUrl;
			}
		}

		// Token: 0x17006E45 RID: 28229
		// (get) Token: 0x0601705B RID: 94299 RVA: 0x008C858B File Offset: 0x008C678B
		public string SiteUrl
		{
			get
			{
				return this.m_siteUrl;
			}
		}

		// Token: 0x17006E46 RID: 28230
		// (get) Token: 0x0601705C RID: 94300 RVA: 0x008C8593 File Offset: 0x008C6793
		public string WebUrl
		{
			get
			{
				return this.m_webUrl;
			}
		}

		// Token: 0x17006E47 RID: 28231
		// (get) Token: 0x0601705D RID: 94301 RVA: 0x008C859B File Offset: 0x008C679B
		public Guid HistoryListId
		{
			get
			{
				return this.m_histListId;
			}
		}

		// Token: 0x17006E48 RID: 28232
		// (get) Token: 0x0601705E RID: 94302 RVA: 0x008C85A3 File Offset: 0x008C67A3
		public string HistoryListUrl
		{
			get
			{
				return this.m_histListUrl;
			}
		}

		// Token: 0x17006E49 RID: 28233
		// (get) Token: 0x0601705F RID: 94303 RVA: 0x008C85AB File Offset: 0x008C67AB
		public string TaskListUrl
		{
			get
			{
				return this.m_taskListUrl;
			}
		}

		// Token: 0x06017060 RID: 94304 RVA: 0x008C85B4 File Offset: 0x008C67B4
		public void Dispose()
		{
			if (this.m_createdWeb && this.m_web != null)
			{
				this.m_web.Dispose();
			}
			this.m_web = null;
			if (this.m_createdSite && this.m_site != null)
			{
				this.m_site.Dispose();
			}
			this.m_site = null;
			GC.SuppressFinalize(this);
		}

		// Token: 0x17006E4A RID: 28234
		// (get) Token: 0x06017061 RID: 94305 RVA: 0x008C8620 File Offset: 0x008C6820
		public SPSite Site
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_site == null)
				{
					if (this.SuperUserWorkflow)
					{
						this.m_site = this.Workflow.ParentWeb.Site;
					}
					else
					{
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							this.m_site = new SPSite(this.WebUrl);
						});
						this.m_createdSite = true;
					}
				}
				return this.m_site;
			}
		}

		// Token: 0x17006E4B RID: 28235
		// (get) Token: 0x06017062 RID: 94306 RVA: 0x008C867C File Offset: 0x008C687C
		public SPWeb Web
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_web == null)
				{
					if (this.SuperUserWorkflow)
					{
						this.m_web = this.Workflow.ParentWeb;
					}
					else
					{
						this.m_web = this.Site.OpenWeb();
						this.m_createdWeb = true;
					}
				}
				return this.m_web;
			}
		}

		// Token: 0x17006E4C RID: 28236
		// (get) Token: 0x06017063 RID: 94307 RVA: 0x008C86CC File Offset: 0x008C68CC
		public SPList List
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_list == null && this.ListId != Guid.Empty)
				{
					if (this.SuperUserWorkflow)
					{
						this.m_list = this.Workflow.ParentList;
					}
					else
					{
						try
						{
							this.m_list = this.Web.Lists[this.ListId];
						}
						catch (Exception ex)
						{
							if (!SPKillSwitch.IsActivated(SPWorkflowActivationProperties.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
							{
								ULS.SendExceptionTag(23454016U, ULSCat.msoulscat_WSS_Workflow, ex);
							}
							this.m_list = this.Web.GetList(this.ListUrl);
							this.m_listId = this.m_list.ID;
						}
					}
				}
				return this.m_list;
			}
		}

		// Token: 0x17006E4D RID: 28237
		// (get) Token: 0x06017064 RID: 94308 RVA: 0x008C879C File Offset: 0x008C699C
		public SPListItem Item
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_item == null && this.ItemId != -1)
				{
					if (this.SuperUserWorkflow)
					{
						this.m_item = this.Workflow.ParentItem;
					}
					else
					{
						try
						{
							this.m_item = this.List.GetItemById(this.ItemId);
						}
						catch (Exception ex)
						{
							if (!SPKillSwitch.IsActivated(SPWorkflowActivationProperties.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
							{
								ULS.SendExceptionTag(23454017U, ULSCat.msoulscat_WSS_Workflow, ex);
							}
							if (SPWinOEWSSService.UsePath)
							{
								this.m_item = this.Web.GetListItem(this.Web.GetServerRelativeUrlFromUrl(this.ItemPath, true, false));
							}
							else
							{
								this.m_item = this.Web.GetListItem(this.Web.GetServerRelativeUrlFromUrl(this.ItemUrl));
							}
							this.m_itemId = this.m_item.ID;
						}
					}
				}
				return this.m_item;
			}
		}

		// Token: 0x17006E4E RID: 28238
		// (get) Token: 0x06017065 RID: 94309 RVA: 0x008C889C File Offset: 0x008C6A9C
		public SPList HistoryList
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_histList == null && this.HistoryListId != Guid.Empty)
				{
					if (this.SuperUserWorkflow)
					{
						this.m_histList = this.Workflow.HistoryList;
					}
					else
					{
						try
						{
							this.m_histList = this.Web.Lists[this.HistoryListId];
						}
						catch (Exception ex)
						{
							if (!SPKillSwitch.IsActivated(SPWorkflowActivationProperties.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
							{
								ULS.SendExceptionTag(23454018U, ULSCat.msoulscat_WSS_Workflow, ex);
							}
							if (this.HistoryListUrl != null)
							{
								this.m_histList = this.Web.GetList(this.HistoryListUrl);
								this.m_histListId = this.m_histList.ID;
							}
						}
					}
				}
				return this.m_histList;
			}
		}

		// Token: 0x17006E4F RID: 28239
		// (get) Token: 0x06017066 RID: 94310 RVA: 0x008C8974 File Offset: 0x008C6B74
		public SPList TaskList
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_taskList == null && this.TaskListId != Guid.Empty)
				{
					if (this.SuperUserWorkflow)
					{
						this.m_taskList = this.Workflow.TaskList;
					}
					else
					{
						try
						{
							this.m_taskList = this.Web.Lists[this.TaskListId];
						}
						catch (Exception ex)
						{
							if (!SPKillSwitch.IsActivated(SPWorkflowActivationProperties.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
							{
								ULS.SendExceptionTag(23454019U, ULSCat.msoulscat_WSS_Workflow, ex);
							}
							if (this.TaskListUrl != null)
							{
								this.m_taskList = this.Web.GetList(this.TaskListUrl);
								this.m_taskListId = this.m_taskList.ID;
							}
						}
					}
				}
				return this.m_taskList;
			}
		}

		// Token: 0x17006E50 RID: 28240
		// (get) Token: 0x06017067 RID: 94311 RVA: 0x008C8A4C File Offset: 0x008C6C4C
		public SPWorkflow Workflow
		{
			[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
			get
			{
				if (this.m_workflow == null)
				{
					this.m_workflow = new SPWorkflow(this.Web, this.WorkflowId);
				}
				return this.m_workflow;
			}
		}

		// Token: 0x17006E51 RID: 28241
		// (get) Token: 0x06017068 RID: 94312 RVA: 0x008C8A74 File Offset: 0x008C6C74
		public SPUser OriginatorUser
		{
			get
			{
				if (this.m_originatorUser == null)
				{
					if (this.m_workflow != null)
					{
						this.m_originatorUser = this.m_workflow.AuthorUser;
					}
					else
					{
						this.m_originatorUser = this.Web.SiteUsers.GetByLoginNoThrow(this.Originator);
					}
				}
				return this.m_originatorUser;
			}
		}

		// Token: 0x17006E52 RID: 28242
		// (get) Token: 0x06017069 RID: 94313 RVA: 0x008C8AC6 File Offset: 0x008C6CC6
		public object Context
		{
			get
			{
				if (this.m_context != null)
				{
					return this.m_context;
				}
				if (this.m_workflow != null)
				{
					this.m_context = this.m_workflow.Context;
				}
				return this.m_context;
			}
		}

		// Token: 0x0400EF32 RID: 61234
		[Persisted]
		private string m_associationData;

		// Token: 0x0400EF33 RID: 61235
		[Persisted]
		private string m_initiationData;

		// Token: 0x0400EF34 RID: 61236
		[Persisted]
		private Guid m_webId;

		// Token: 0x0400EF35 RID: 61237
		[Persisted]
		private Guid m_siteId;

		// Token: 0x0400EF36 RID: 61238
		[Persisted]
		private string m_originator;

		// Token: 0x0400EF37 RID: 61239
		[Persisted]
		private string m_originatorEmail;

		// Token: 0x0400EF38 RID: 61240
		[Persisted]
		private int m_itemId = -1;

		// Token: 0x0400EF39 RID: 61241
		[Persisted]
		private Guid m_listId;

		// Token: 0x0400EF3A RID: 61242
		[Persisted]
		private Guid m_itemGuid;

		// Token: 0x0400EF3B RID: 61243
		[Persisted]
		private Guid m_taskListId;

		// Token: 0x0400EF3C RID: 61244
		[Persisted]
		private string m_templateName;

		// Token: 0x0400EF3D RID: 61245
		[Persisted]
		private Guid m_workflowId;

		// Token: 0x0400EF3E RID: 61246
		[Persisted]
		private string m_siteUrl;

		// Token: 0x0400EF3F RID: 61247
		[Persisted]
		private string m_webUrl;

		// Token: 0x0400EF40 RID: 61248
		[Persisted]
		private string m_listUrl;

		// Token: 0x0400EF41 RID: 61249
		[Persisted]
		private string m_itemUrl;

		// Token: 0x0400EF42 RID: 61250
		[Persisted]
		private Guid m_histListId;

		// Token: 0x0400EF43 RID: 61251
		[Persisted]
		private string m_histListUrl;

		// Token: 0x0400EF44 RID: 61252
		[Persisted]
		private string m_taskListUrl;

		// Token: 0x0400EF45 RID: 61253
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x0400EF46 RID: 61254
		[NonSerialized]
		private SPSite m_site;

		// Token: 0x0400EF47 RID: 61255
		[NonSerialized]
		private bool m_createdSite;

		// Token: 0x0400EF48 RID: 61256
		[NonSerialized]
		private SPWeb m_web;

		// Token: 0x0400EF49 RID: 61257
		private bool m_createdWeb;

		// Token: 0x0400EF4A RID: 61258
		[NonSerialized]
		private SPList m_list;

		// Token: 0x0400EF4B RID: 61259
		[NonSerialized]
		private SPListItem m_item;

		// Token: 0x0400EF4C RID: 61260
		[NonSerialized]
		private SPList m_histList;

		// Token: 0x0400EF4D RID: 61261
		[NonSerialized]
		private SPList m_taskList;

		// Token: 0x0400EF4E RID: 61262
		[NonSerialized]
		private SPWorkflow m_workflow;

		// Token: 0x0400EF4F RID: 61263
		[NonSerialized]
		private SPUser m_originatorUser;

		// Token: 0x0400EF50 RID: 61264
		[NonSerialized]
		private object m_context;
	}
}
