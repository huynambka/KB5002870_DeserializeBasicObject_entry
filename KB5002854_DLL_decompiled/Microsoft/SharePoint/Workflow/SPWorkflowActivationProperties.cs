using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.UnsupportedExternalType, ExcludeInterface = typeof(ISerializable))]
[SubsetCallableType]
public class SPWorkflowActivationProperties : SPAutoSerializingObject, ISerializable, IDisposable
{
	[Persisted]
	private string m_associationData;

	[Persisted]
	private string m_initiationData;

	[Persisted]
	private Guid m_webId;

	[Persisted]
	private Guid m_siteId;

	[Persisted]
	private string m_originator;

	[Persisted]
	private string m_originatorEmail;

	[Persisted]
	private int m_itemId = -1;

	[Persisted]
	private Guid m_listId;

	[Persisted]
	private Guid m_itemGuid;

	[Persisted]
	private Guid m_taskListId;

	[Persisted]
	private string m_templateName;

	[Persisted]
	private Guid m_workflowId;

	[Persisted]
	private string m_siteUrl;

	[Persisted]
	private string m_webUrl;

	[Persisted]
	private string m_listUrl;

	[Persisted]
	private string m_itemUrl;

	[Persisted]
	private Guid m_histListId;

	[Persisted]
	private string m_histListUrl;

	[Persisted]
	private string m_taskListUrl;

	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	[NonSerialized]
	private SPSite m_site;

	[NonSerialized]
	private bool m_createdSite;

	[NonSerialized]
	private SPWeb m_web;

	private bool m_createdWeb;

	[NonSerialized]
	private SPList m_list;

	[NonSerialized]
	private SPListItem m_item;

	[NonSerialized]
	private SPList m_histList;

	[NonSerialized]
	private SPList m_taskList;

	[NonSerialized]
	private SPWorkflow m_workflow;

	[NonSerialized]
	private SPUser m_originatorUser;

	[NonSerialized]
	private object m_context;

	private bool SuperUserWorkflow
	{
		get
		{
			if (m_workflow != null)
			{
				if (!m_workflow.ParentWeb.Site.AdministratorOperationMode)
				{
					if (m_workflow.ParentWeb.CurrentUser != null)
					{
						return m_workflow.ParentWeb.CurrentUser.ID == 1073741823;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public string TemplateName => m_templateName;

	public string AssociationData
	{
		get
		{
			return m_associationData;
		}
		internal set
		{
			m_associationData = value;
		}
	}

	public string InitiationData
	{
		get
		{
			return m_initiationData;
		}
		internal set
		{
			m_initiationData = value;
		}
	}

	public Guid WebId => m_webId;

	public Guid SiteId => m_siteId;

	public Guid ListId => m_listId;

	public Guid TaskListId => m_taskListId;

	public string Originator => m_originator;

	public string OriginatorEmail => m_originatorEmail;

	public int ItemId => m_itemId;

	public Guid WorkflowId => m_workflowId;

	public string ItemUrl => m_itemUrl;

	public SPResourcePath ItemPath => SPResourcePath.FromDecodedUrl(ItemUrl);

	public string ListUrl => m_listUrl;

	public string SiteUrl => m_siteUrl;

	public string WebUrl => m_webUrl;

	public Guid HistoryListId => m_histListId;

	public string HistoryListUrl => m_histListUrl;

	public string TaskListUrl => m_taskListUrl;

	public SPSite Site
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_site == null)
			{
				if (SuperUserWorkflow)
				{
					m_site = Workflow.ParentWeb.Site;
				}
				else
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						m_site = new SPSite(WebUrl);
					});
					m_createdSite = true;
				}
			}
			return m_site;
		}
	}

	public SPWeb Web
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_web == null)
			{
				if (SuperUserWorkflow)
				{
					m_web = Workflow.ParentWeb;
				}
				else
				{
					m_web = Site.OpenWeb();
					m_createdWeb = true;
				}
			}
			return m_web;
		}
	}

	public SPList List
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_list == null && ListId != Guid.Empty)
			{
				if (SuperUserWorkflow)
				{
					m_list = Workflow.ParentList;
				}
				else
				{
					try
					{
						m_list = Web.Lists[ListId];
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454016u, ULSCat.msoulscat_WSS_Workflow, ex);
						}
						m_list = Web.GetList(ListUrl);
						m_listId = m_list.ID;
					}
				}
			}
			return m_list;
		}
	}

	public SPListItem Item
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_item == null && ItemId != -1)
			{
				if (SuperUserWorkflow)
				{
					m_item = Workflow.ParentItem;
				}
				else
				{
					try
					{
						m_item = List.GetItemById(ItemId);
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454017u, ULSCat.msoulscat_WSS_Workflow, ex);
						}
						if (SPWinOEWSSService.UsePath)
						{
							m_item = Web.GetListItem(Web.GetServerRelativeUrlFromUrl(ItemPath, includeQueryString: true, canonicalizeUrl: false));
						}
						else
						{
							m_item = Web.GetListItem(Web.GetServerRelativeUrlFromUrl(ItemUrl));
						}
						m_itemId = m_item.ID;
					}
				}
			}
			return m_item;
		}
	}

	public SPList HistoryList
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_histList == null && HistoryListId != Guid.Empty)
			{
				if (SuperUserWorkflow)
				{
					m_histList = Workflow.HistoryList;
				}
				else
				{
					try
					{
						m_histList = Web.Lists[HistoryListId];
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454018u, ULSCat.msoulscat_WSS_Workflow, ex);
						}
						if (HistoryListUrl != null)
						{
							m_histList = Web.GetList(HistoryListUrl);
							m_histListId = m_histList.ID;
						}
					}
				}
			}
			return m_histList;
		}
	}

	public SPList TaskList
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_taskList == null && TaskListId != Guid.Empty)
			{
				if (SuperUserWorkflow)
				{
					m_taskList = Workflow.TaskList;
				}
				else
				{
					try
					{
						m_taskList = Web.Lists[TaskListId];
					}
					catch (Exception ex)
					{
						if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
						{
							ULS.SendExceptionTag(23454019u, ULSCat.msoulscat_WSS_Workflow, ex);
						}
						if (TaskListUrl != null)
						{
							m_taskList = Web.GetList(TaskListUrl);
							m_taskListId = m_taskList.ID;
						}
					}
				}
			}
			return m_taskList;
		}
	}

	public SPWorkflow Workflow
	{
		[SharePointPermission(SecurityAction.Demand, Impersonate = true)]
		get
		{
			if (m_workflow == null)
			{
				m_workflow = new SPWorkflow(Web, WorkflowId);
			}
			return m_workflow;
		}
	}

	public SPUser OriginatorUser
	{
		get
		{
			if (m_originatorUser == null)
			{
				if (m_workflow != null)
				{
					m_originatorUser = m_workflow.AuthorUser;
				}
				else
				{
					m_originatorUser = Web.SiteUsers.GetByLoginNoThrow(Originator);
				}
			}
			return m_originatorUser;
		}
	}

	public object Context
	{
		get
		{
			if (m_context != null)
			{
				return m_context;
			}
			if (m_workflow != null)
			{
				m_context = m_workflow.Context;
			}
			return m_context;
		}
	}

	public SPWorkflowActivationProperties()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	protected SPWorkflowActivationProperties(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_workflow = SPGlobal.WorkflowManager.FetchRunningInstance(m_workflowId);
	}

	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}

	internal SPWorkflowActivationProperties(SPWorkflow workflow, string initiationData, object context)
	{
		m_workflow = workflow;
		if (!SuperUserWorkflow)
		{
			throw new ArgumentException();
		}
		m_associationData = workflow.ParentAssociation.AssociationData;
		m_initiationData = initiationData;
		m_context = context;
		m_workflowId = Workflow.InstanceId;
		m_itemId = m_workflow.ItemId;
		m_listId = m_workflow.ListId;
		m_taskListId = Workflow.TaskListId;
		m_histListId = Workflow.HistoryListId;
		m_templateName = Workflow.ParentAssociation.Name;
		m_itemGuid = m_workflow.ItemGuid;
		m_webId = Web.ID;
		m_siteId = Site.ID;
		m_originator = OriginatorUser.LoginName;
		m_originatorEmail = OriginatorUser.Email;
		m_siteUrl = Site.Url;
		m_webUrl = Web.Url;
		m_itemUrl = ((Item == null) ? null : Item.Url);
		m_listUrl = ((List == null) ? null : List.RootFolderUrl);
		m_histListUrl = ((HistoryList == null) ? null : HistoryList.RootFolderUrl);
		m_taskListUrl = ((TaskList == null) ? null : TaskList.RootFolderUrl);
	}

	public void Dispose()
	{
		if (m_createdWeb && m_web != null)
		{
			m_web.Dispose();
		}
		m_web = null;
		if (m_createdSite && m_site != null)
		{
			m_site.Dispose();
		}
		m_site = null;
		GC.SuppressFinalize(this);
	}
}
