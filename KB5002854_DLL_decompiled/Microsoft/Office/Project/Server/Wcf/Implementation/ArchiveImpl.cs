using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Archive")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Archive/", Name = "Archive", Description = "Contains the Archive web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class ArchiveImpl : BusinessObjectWrapperBase, IArchive
{
	internal ArchiveImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Archive", errorConversionDelegate)
	{
	}

	internal ArchiveImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Archive", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveProjects()
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveProjects", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveProjects();
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid QueueArchiveProject(Guid jobUID, Guid projectUID, Guid archivedProjectUID, string versionDescription, int retentionPolicy, bool permanentArchive)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.QueueArchiveProject(jobUID, projectUID, archivedProjectUID, versionDescription, retentionPolicy, permanentArchive);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreProject(Guid jobUID, Guid projectUID, Guid versionUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreProject(jobUID, projectUID, versionUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteArchivedProject(Guid jobUID, Guid projectUID, Guid archiveUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteArchivedProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueDeleteArchivedProject(jobUID, projectUID, archiveUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ArchivedProjectsDataSet ReadArchivedProjectsList()
	{
		ArchivedProjectsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadArchivedProjectsList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadArchivedProjectsList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectArchiveRetentionDataSet ReadProjectArchiveRetentionSetting()
	{
		ProjectArchiveRetentionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectArchiveRetentionSetting", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadProjectArchiveRetentionSetting();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ArchiveScheduleDataSet ReadArchiveSchedule()
	{
		ArchiveScheduleDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadArchiveSchedule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadArchiveSchedule();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateArchiveSchedule(ArchiveScheduleDataSet scheduleDataSet)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateArchiveSchedule", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateArchiveSchedule(scheduleDataSet);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveResources(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveResources(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreResources(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreResources(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveCustomFields(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveCustomFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveCustomFields(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreCustomFields(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreCustomFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreCustomFields(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveSystemSettings(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveSystemSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveSystemSettings(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreSystemSettings(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreSystemSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreSystemSettings(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveCategories(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveCategories", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveCategories(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreCategories(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreCategories", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreCategories(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveViews(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveViews", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveViews(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreViews(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreViews", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreViews(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueArchiveGlobalProject(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueArchiveGlobalProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueArchiveGlobalProject(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRestoreGlobalProject(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRestoreGlobalProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueRestoreGlobalProject(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueScheduleArchives(Microsoft.Office.Project.Server.Library.Admin.ArchiveOpcode opCode)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueScheduleArchives", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueScheduleArchives(opCode);
			}
		});
	}
}
