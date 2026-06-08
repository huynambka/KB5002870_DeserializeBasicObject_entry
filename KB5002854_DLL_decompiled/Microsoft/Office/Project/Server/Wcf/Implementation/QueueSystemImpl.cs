using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "QueueSystem")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/QueueSystem/", Name = "QueueSystem", Description = "Contains the QueueSystem web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class QueueSystemImpl : BusinessObjectWrapperBase, IQueueSystem
{
	internal QueueSystemImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "QueueSystem", errorConversionDelegate)
	{
	}

	internal QueueSystemImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "QueueSystem", errorConversionDelegate)
	{
	}

	[Obsolete("The CancelJob method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationBehavior]
	[WebMethod]
	public void CancelJob(Guid jobUID, bool cancelCorrelationJobs, bool cancelSendIncompleteJobs)
	{
		base.Invoker.InvokeBusinessObjectMethod("CancelJob", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.CancelJob(jobUID, cancelCorrelationJobs, cancelSendIncompleteJobs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CancelJobSimple(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("CancelJobSimple", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.CancelJobSimple(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs)
	{
		base.Invoker.InvokeBusinessObjectMethod("CancelCorrelation", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.CancelCorrelation(correlationUID, cancelSendIncompleteJobs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public QueueConstants.JobState GetJobCompletionState(Guid jobUID, out string errorString)
	{
		QueueConstants.JobState retval = QueueConstants.JobState.Unknown;
		string errorString_ = null;
		base.Invoker.InvokeBusinessObjectMethod("GetJobCompletionState", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetJobCompletionState(jobUID, out errorString_);
			}
		});
		errorString = errorString_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UnblockCorrelation(Guid correlationGUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("UnblockCorrelation", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.UnblockCorrelation(correlationGUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RetryJob(Guid JobGUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("RetryJob", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.RetryJob(JobGUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RetryCorrelation(Guid correlationGUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("RetryCorrelation", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.RetryCorrelation(correlationGUID);
			}
		});
	}

	[Obsolete("The QueuePurgeArchivedJobs method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationBehavior]
	[WebMethod]
	public void QueuePurgeArchivedJobs(Guid jobUid, QueueConstants.QueueID queueId, Guid? correlationUID, QueueConstants.QueueMsgType? messageType, int? hoursHistory)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueuePurgeArchivedJobs", new Action[4]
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
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.QueuePurgeArchivedJobs(jobUid, queueId, correlationUID, messageType, hoursHistory);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int GetProposedJobWaitTime(Guid correlationUID, QueueConstants.QueueMsgType messageType)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetProposedJobWaitTime", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetProposedJobWaitTime(correlationUID, messageType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetJobGroupWaitTime(Guid trackingID, QueueConstants.QueueMsgType messageType)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetJobGroupWaitTime", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetJobGroupWaitTime(trackingID, messageType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetJobGroupWaitTimeSimple(Guid trackingID)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetJobGroupWaitTimeSimple", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetJobGroupWaitTimeSimple(trackingID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetJobWaitTime(Guid jobID)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetJobWaitTime", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetJobWaitTime(jobID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadAllJobStatusSimple(DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAllJobStatusSimple", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadAllJobStatusSimple(fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadAllJobStatus(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAllJobStatus", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadAllJobStatus(jobStates, messageTypes, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadProjectJobStatus(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectJobStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadProjectJobStatus(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadMyJobStatus(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMyJobStatus", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadMyJobStatus(messageTypes, JobCompletionState, fromDate, toDate, maxRows, includeWaitTime, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetMyJobCount(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetMyJobCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetMyJobCount(messageTypes, JobCompletionState, fromDate, toDate, maxRows);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadJobStatus(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadJobStatus", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadJobStatus(qsrDS, includeWaitTime, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet ReadJobStatusSimple(Guid[] jobUIDs, bool includeWaitTime)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadJobStatusSimple", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadJobStatusSimple(jobUIDs, includeWaitTime);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetJobCount(Guid[] CorrelationGUIDs, QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetJobCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.GetJobCount(CorrelationGUIDs, jobStates, messageTypes);
			}
		});
		return retval;
	}

	[Obsolete("The ReadQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationBehavior]
	[WebMethod]
	public string ReadQueueConfiguration(QueueConstants.QueueID queueId)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadQueueConfiguration", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadQueueConfiguration(queueId);
			}
		});
		return retval;
	}

	[Obsolete("The SetQueueConfiguration method has been deprecated. See the Microsoft Office Project 15 SDK for more information")]
	[OperationBehavior]
	[WebMethod]
	public void SetQueueConfiguration(QueueConstants.QueueID queueId, string name, string value)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetQueueConfiguration", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.SetQueueConfiguration(queueId, name, value);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void PurgeQueueStatistics(QueueConstants.QueueMsgType[] messageTypes)
	{
		base.Invoker.InvokeBusinessObjectMethod("PurgeQueueStatistics", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.PurgeQueueStatistics(messageTypes);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CancelJobAndCorrelation(Guid jobUID, bool cancelSendIncompleteJobs)
	{
		base.Invoker.InvokeBusinessObjectMethod("CancelJobAndCorrelation", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.CancelJobAndCorrelation(jobUID, cancelSendIncompleteJobs);
			}
		});
	}
}
