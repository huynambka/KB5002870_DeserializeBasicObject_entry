using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal abstract class BaseQueueAccess : IQueueAccess
{
	protected const string tMessageTable = "Message";

	protected const string tGroupTable = "Group";

	protected const string tControlTable = "Control";

	protected const string tSettingsTable = "Settings";

	protected const string tRendezvousTable = "Rendezvous";

	protected const string cGroupUID = "GRP_UID";

	protected const string cCorrelationUID = "CORRELATION_UID";

	protected const string cJobUID = "JOB_UID";

	protected const string cTrackingID = "TRACKING_UID";

	protected const string cResUID = "RES_UID";

	protected const string cJobInfoUID = "JOB_INFO_UID";

	protected const string cJobInfo = "JOB_INFO";

	protected const string cPSContextInfo = "PSCONTEXT_INFO";

	protected const string cQueueLocalStorage = "QUEUE_LOCAL_STORAGE";

	protected const string cMessageType = "GRP_QUEUE_MESSAGE_TYPE";

	protected const string cPriority = "GRP_QUEUE_PRIORITY";

	protected const string cCorrelationPriority = "CORRELATION_PRIORITY";

	protected const string cLastMsgId = "LAST_MSG_ID";

	protected const string cMessageId = "MSG_ID";

	protected const string cBodyType = "MSG_QUEUE_BODY_TYPE";

	protected const string cBody = "MSG_QUEUE_BODY";

	protected const string cGroupQState = "GRP_QUEUE_STATE";

	protected const string cGroupQErrorInfo = "GRP_QUEUE_ERROR_INFO";

	protected const string cControlMsg = "CONTROL_MESSAGE";

	protected const string cControlMsgId = "CONTROL_MESSAGE_ID";

	protected const string cSettings = "SETTINGS";

	protected const string cRendezvousMsgId = "RENDEZVOUS_MSG_ID";

	protected const string cRendezvousUID = "RENDEZVOUS_UID";

	protected const string cCreatedDate = "CREATED_DATE";

	protected const string cWakeupTime = "GRP_QUEUE_WAKEUP";

	protected const string cReadyForProcessingDate = "READY_FOR_PROCESSING_DATE";

	protected const string cProcessingDate = "PROCESSING_DATE";

	private IPlatformContext _context;

	private string _prefix;

	private QueueConstants.QueueID _queueId;

	private IQueuePerfMon _pf;

	private int _sqlRetryLimit;

	private int _sqlRetryInterval;

	private int _queueTimeoutMinutes = QueueSettingDefinition.QueueTimeout.DefaultValue;

	internal string prefix => _prefix;

	internal QueueConstants.QueueID QueueID => _queueId;

	public IQueuePerfMon PerfMon
	{
		get
		{
			return _pf;
		}
		set
		{
			_pf = value;
		}
	}

	public void UpdateSettings(int sqlRetryLimit, int sqlRetryInterval)
	{
		_sqlRetryLimit = sqlRetryLimit;
		_sqlRetryInterval = sqlRetryInterval;
	}

	internal BaseQueueAccess(IPlatformContext context, QueueConstants.QueueID queueId, string prefix, int sqlRetryLimit, int sqlRetryInterval, int queueTimeout)
	{
		_queueId = queueId;
		_context = context;
		_pf = new NullQueuePerfMon();
		_prefix = prefix;
		_sqlRetryLimit = sqlRetryLimit;
		_sqlRetryInterval = sqlRetryInterval;
		_queueTimeoutMinutes = queueTimeout;
	}

	internal BaseQueueAccess(IPlatformContext context, QueueConstants.QueueID queueId, string prefix)
	{
		_queueId = queueId;
		_context = context;
		_pf = new NullQueuePerfMon();
		_prefix = prefix;
		QueueSettings settings = ProjectQueueService.Local.Settings;
		_sqlRetryLimit = settings.SqlRetryLimit;
		_sqlRetryInterval = settings.SqlRetryInterval;
		_queueTimeoutMinutes = settings.QueueTimeout;
	}

	private void ConstructGroupAndJobTicket(DataRow groupRow, out Group msgGroup, out JobTicket jobTicket)
	{
		msgGroup = null;
		jobTicket = null;
		int num = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.CountExtraMessages(prefix, (Guid)groupRow["GRP_UID"], (Guid)groupRow["CORRELATION_UID"], (int)groupRow["GRP_QUEUE_MESSAGE_TYPE"]));
		msgGroup = CreateGroup(groupRow, num > 0, _context.Dal);
		jobTicket = new JobTicket((Guid)groupRow["JOB_UID"], (Guid)groupRow["TRACKING_UID"], (Guid)groupRow["JOB_INFO_UID"]);
	}

	public virtual void GetNextGroup(out Group msgGroup, out JobTicket jobTicket, Guid serverUID)
	{
		msgGroup = null;
		jobTicket = null;
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.LockNextAvailableGroup(prefix, serverUID));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow groupRow = dataTable.Rows[0];
					ConstructGroupAndJobTicket(groupRow, out msgGroup, out jobTicket);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092023u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetNextGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void GetNextBlockingGroup(out Group msgGroup, out JobTicket jobTicket, out QueueConstants.GroupState groupState)
	{
		msgGroup = null;
		jobTicket = null;
		groupState = QueueConstants.GroupState.Unknown;
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetNextBlockingGroup(prefix));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					groupState = (QueueConstants.GroupState)dataRow["GRP_QUEUE_STATE"];
					ConstructGroupAndJobTicket(dataRow, out msgGroup, out jobTicket);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1936812919u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetNextBlockingGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void ReadMessage(Group msgGroup, out Message msg)
	{
		msg = null;
		int num = -1;
		byte[] array = null;
		string text = typeof(byte[]).ToString();
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.ReadMessage(prefix, msgGroup.GroupId));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Message"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					num = (int)dataRow["MSG_ID"];
					text = (string)dataRow["MSG_QUEUE_BODY_TYPE"];
					array = (byte[])dataRow["MSG_QUEUE_BODY"];
					msg = new Message(num, Type.GetType(text), array);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092025u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] ReadMessage failed with exception {0}", ex);
			throw;
		}
	}

	public void ReadMessageById(Group msgGroup, int msgId, out Message msg)
	{
		msg = null;
		int num = -1;
		byte[] array = null;
		string text = typeof(byte[]).ToString();
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.ReadMessageById(prefix, msgGroup.GroupId, msgId));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Message"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					num = (int)dataRow["MSG_ID"];
					text = (string)dataRow["MSG_QUEUE_BODY_TYPE"];
					array = (byte[])dataRow["MSG_QUEUE_BODY"];
					msg = new Message(num, Type.GetType(text), array);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1936812921u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] ReadMessageById failed with exception {0}", ex);
			throw;
		}
	}

	public void PopMessage(Group msgGroup, Message msg)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.PopMessage(prefix, msg.MessageId, msgGroup.GroupId);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "PopMessage failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092066u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] PopMessage failed with exception {0}", ex);
			throw;
		}
	}

	public void BeginMessageGroup(Group msgGroup, Guid serverUID, JobTicket jobTicket, TimeSpan wakeupTime, bool forceSend)
	{
		try
		{
			if (msgGroup.RendezvousId.HasValue)
			{
				Guid value = msgGroup.RendezvousId.Value;
				if (value == Guid.Empty)
				{
					_context.Error.AddGeneralErrorTag(929525301u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidRendezvousUID);
					throw new InvalidUIDException("RendezvousUID cannot be Guid.Empty");
				}
			}
			if (msgGroup.CorrelationId == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(929525302u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidCorrelationUID);
				throw new InvalidUIDException("CorrelationUID cannot be Guid.Empty");
			}
			if (jobTicket.JobUID == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(929525303u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobUID);
				throw new InvalidUIDException("JobUID cannot be Guid.Empty");
			}
			if (jobTicket.TrackingId == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(929525304u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidTrackingUID);
				throw new InvalidUIDException("JobGroupUID cannot be Guid.Empty");
			}
			if (jobTicket.JobInfoUID == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(929525305u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidJobInfoUID);
				throw new InvalidUIDException("JobInfoUID cannot be Guid.Empty");
			}
			int num = ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num2 = dal.Queue.BeginMessageGroup(prefix, msgGroup.GroupId, msgGroup.CorrelationId, msgGroup.ResId, msgGroup.RendezvousId, (int)msgGroup.MessageType, (int)msgGroup.Priority, (int)msgGroup.CorrelationPriority, serverUID, jobTicket.JobUID, jobTicket.TrackingId, jobTicket.JobInfoUID, jobTicket.JobInfoBytes, msgGroup.ContextInfo.UlsCorrelationUid, msgGroup.ContextInfoBytes, (int)wakeupTime.TotalSeconds, forceSend);
				if (num2 != 0 && num2 != -1)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "BeginMessageGroup failed with error {0}", new object[1] { num2 }));
				}
				return num2;
			});
			if (num == -1)
			{
				JobTicket jobTicketForFailedGroup = GetJobTicketForFailedGroup(msgGroup.CorrelationId);
				_context.Error.AddGeneralErrorTag(929525345u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueCorrelationBlocked, msgGroup.CorrelationId, jobTicket.JobUID, msgGroup.MessageType.ToString());
				throw new CorrelationBlockedException(msgGroup.CorrelationId.ToString(string.Empty, CultureInfo.InvariantCulture) + " is blocked by failed job", jobTicketForFailedGroup);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092068u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] BeginMessageGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void SendMessage(Group msgGroup, Message msg)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.SendMessage(prefix, msg.MessageId, msgGroup.GroupId, msg.BodyType.ToString(), msg.MessageBytes);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "SendMessage failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092070u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SendMessage failed with exception {0}", ex);
			throw;
		}
	}

	public void EndMessageGroup(Group msgGroup, bool forceSend)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.EndMessageGroup(prefix, msgGroup.GroupId, msgGroup.CorrelationId, forceSend);
				if (num != 0)
				{
					throw new QueueException("EndMessageGroup failed with error " + num);
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092072u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] EndMessageGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void CompleteGroup(Guid groupId, Guid serverUid, Guid correlationId, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket, out int unlockedGroupCount)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		unlockedGroupCount = 0;
		Group msgGroup = null;
		JobTicket jobTicket = null;
		DataSet ds = null;
		int retUnlockedGroupCount = 0;
		string applicationLockName = GetSiteLevelQueueLockName(_context.SiteId);
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				Action completeGroup = delegate
				{
					int num = dal.Queue.CompleteGroup(prefix, groupId, out retUnlockedGroupCount);
					if (num != 0)
					{
						throw new QueueException(string.Format(CultureInfo.InvariantCulture, "CompleteGroup failed with error {0}", new object[1] { num }));
					}
				};
				try
				{
					TransactWithApplicationLock(dal, applicationLockName, delegate
					{
						if (!skipLockNextAvailableGroupInCorrelation)
						{
							ds = dal.Queue.LockNextAvailableGroupInCorrelation(prefix, serverUid, correlationId);
						}
						completeGroup();
					});
				}
				catch (SqlApplicationLockFailureException ex2)
				{
					_context.Error.SendTraceTag(20231261u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "[QUEUE] CompleteGroup failed to acquire app lock. Skipping LockNextAvailableGroupInCorrelation and running CompleteGroup without app lock. Exception : {0}", ex2);
					dal.Transact(completeGroup);
				}
			});
			unlockedGroupCount = retUnlockedGroupCount;
			if (ds != null)
			{
				DataTable dataTable = ds.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow groupRow = dataTable.Rows[0];
					ConstructGroupAndJobTicket(groupRow, out msgGroup, out jobTicket);
				}
			}
			nextGroupInCorrelation = msgGroup;
			nextGroupJobTicket = jobTicket;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092074u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] CompleteGroup failed with exception {0}", ex);
			throw;
		}
	}

	public int FailGroup(Guid groupId, Guid serverUid, Guid correlationId, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		Group msgGroup = null;
		JobTicket jobTicket = null;
		DataSet ds = null;
		int num = 0;
		string applicationLockName = GetSiteLevelQueueLockName(_context.SiteId);
		try
		{
			num = ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int retUnlockedGroupCount = 0;
				Action failGroup = delegate
				{
					int num2 = dal.Queue.FailGroup(prefix, groupId, out retUnlockedGroupCount);
					if (num2 != 0)
					{
						throw new QueueException(string.Format(CultureInfo.InvariantCulture, "FailGroup failed with error {0}", new object[1] { num2 }));
					}
				};
				try
				{
					TransactWithApplicationLock(dal, applicationLockName, delegate
					{
						if (!skipLockNextAvailableGroupInCorrelation)
						{
							ds = dal.Queue.LockNextAvailableGroupInCorrelation(prefix, serverUid, correlationId);
						}
						failGroup();
					});
				}
				catch (SqlApplicationLockFailureException ex2)
				{
					_context.Error.SendTraceTag(20231262u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "[QUEUE] FailGroup failed to acquire app lock. Skipping LockNextAvailableGroupInCorrelation and running FailGroup without app lock. Exception : {0}", ex2);
					dal.Transact(failGroup);
				}
				return retUnlockedGroupCount;
			});
			if (ds != null)
			{
				DataTable dataTable = ds.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow groupRow = dataTable.Rows[0];
					ConstructGroupAndJobTicket(groupRow, out msgGroup, out jobTicket);
				}
			}
			nextGroupInCorrelation = msgGroup;
			nextGroupJobTicket = jobTicket;
			return num;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092076u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] FailGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void FailBlockGroup(Group msgGroup)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.FailBlockGroup(prefix, msgGroup.GroupId);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "FailBlockGroup failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092078u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] FailBlockGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void SkipGroup(Guid groupId, Guid serverUid, Guid correlationId, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		Group msgGroup = null;
		JobTicket jobTicket = null;
		DataSet ds = null;
		string applicationLockName = GetSiteLevelQueueLockName(_context.SiteId);
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				Action skipGroup = delegate
				{
					int num = dal.Queue.SkipGroup(prefix, groupId);
					if (num != 0)
					{
						throw new QueueException(string.Format(CultureInfo.InvariantCulture, "SkipGroup failed with error {0}", new object[1] { num }));
					}
				};
				try
				{
					TransactWithApplicationLock(dal, applicationLockName, delegate
					{
						if (!skipLockNextAvailableGroupInCorrelation)
						{
							ds = dal.Queue.LockNextAvailableGroupInCorrelation(prefix, serverUid, correlationId);
						}
						skipGroup();
					});
				}
				catch (SqlApplicationLockFailureException ex2)
				{
					_context.Error.SendTraceTag(20231263u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "[QUEUE] SkipGroup failed to acquire app lock. Skipping LockNextAvailableGroupInCorrelation and running SkipGroup without app lock. Exception is: {0}", ex2);
					dal.Transact(skipGroup);
				}
			});
			if (ds != null)
			{
				DataTable dataTable = ds.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow groupRow = dataTable.Rows[0];
					ConstructGroupAndJobTicket(groupRow, out msgGroup, out jobTicket);
				}
			}
			nextGroupInCorrelation = msgGroup;
			nextGroupJobTicket = jobTicket;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092080u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SkipGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void PurgeGroup(Group msgGroup)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.PurgeGroup(prefix, msgGroup.GroupId);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "PurgeGroup failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092082u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] PurgeGroup failed with exception {0}", ex);
			throw;
		}
	}

	public QueueConstants.GroupState CancelGroup(Group msgGroup, out Guid serverId, QueueConstants.AdminAction adminAction, bool cancelSendIncomplete, bool cancelLockedForReceiving, out int unlockedGroupCount)
	{
		serverId = Guid.Empty;
		QueueConstants.GroupState groupState = QueueConstants.GroupState.Unknown;
		unlockedGroupCount = 0;
		try
		{
			int retGroupState = 0;
			Guid retServerId = Guid.Empty;
			int retUnlockedGroupCount = 0;
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.CancelGroup(prefix, msgGroup.GroupId, out retGroupState, out retServerId, (int)adminAction, cancelSendIncomplete, cancelLockedForReceiving, out retUnlockedGroupCount);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "CancelGroup failed with error {0}", new object[1] { num }));
				}
				return num;
			});
			serverId = retServerId;
			groupState = (QueueConstants.GroupState)retGroupState;
			unlockedGroupCount = retUnlockedGroupCount;
			return groupState;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092084u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] CancelGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void CancelGroupAndGetNextGroupInCorrelation(Guid groupId, Guid serverUid, Guid correlationId, QueueConstants.AdminAction adminAction, bool cancelSendIncomplete, bool cancelLockedForReceiving, bool skipLockNextAvailableGroupInCorrelation, out Group nextGroupInCorrelation, out JobTicket nextGroupJobTicket, out int unlockedGroupCount)
	{
		nextGroupInCorrelation = null;
		nextGroupJobTicket = null;
		unlockedGroupCount = 0;
		int retUnlockedGroupCount = 0;
		Group msgGroup = null;
		JobTicket jobTicket = null;
		DataSet ds = null;
		string applicationLockName = GetSiteLevelQueueLockName(_context.SiteId);
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				Action cancelGroup = delegate
				{
					int groupState = 0;
					Guid serverId = Guid.Empty;
					int num = dal.Queue.CancelGroup(prefix, groupId, out groupState, out serverId, (int)adminAction, cancelSendIncomplete, cancelLockedForReceiving, out retUnlockedGroupCount);
					if (num != 0)
					{
						throw new QueueException(string.Format(CultureInfo.InvariantCulture, "CancelGroup failed with error {0}", new object[1] { num }));
					}
				};
				try
				{
					TransactWithApplicationLock(dal, applicationLockName, delegate
					{
						if (!skipLockNextAvailableGroupInCorrelation)
						{
							ds = dal.Queue.LockNextAvailableGroupInCorrelation(prefix, serverUid, correlationId);
						}
						cancelGroup();
					});
				}
				catch (SqlApplicationLockFailureException ex2)
				{
					_context.Error.SendTraceTag(20231264u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "[QUEUE] CancelGroupAndGetNextGroupInCorrelation failed to acquire app lock. Skipping LockNextAvailableGroupInCorrelation and running CancelGroup without app lock. Exception is: {0}", ex2);
					dal.Transact(cancelGroup);
				}
			});
			unlockedGroupCount = retUnlockedGroupCount;
			if (ds != null)
			{
				DataTable dataTable = ds.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow groupRow = dataTable.Rows[0];
					ConstructGroupAndJobTicket(groupRow, out msgGroup, out jobTicket);
				}
			}
			nextGroupInCorrelation = msgGroup;
			nextGroupJobTicket = jobTicket;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(905545u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SkipGroup failed with exception {0}", ex);
			throw;
		}
	}

	public QueueConstants.GroupState CancelCorrelation(Guid? resUID, Guid correlationUID, out Group msgGroup, out Guid serverId, bool cancelSendIncomplete)
	{
		msgGroup = Group.CreateEmptyGroup();
		serverId = Guid.Empty;
		QueueConstants.GroupState groupState = QueueConstants.GroupState.Unknown;
		try
		{
			Guid groupId = Guid.Empty;
			int retGroupState = 0;
			Guid retServerId = Guid.Empty;
			groupState = (QueueConstants.GroupState)ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.CancelCorrelation(prefix, resUID, correlationUID, out groupId, out retGroupState, out retServerId, cancelSendIncomplete);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "CancelCorrelation failed with error {0}", new object[1] { num }));
				}
				return num;
			});
			serverId = retServerId;
			groupState = (QueueConstants.GroupState)retGroupState;
			if (groupId != Guid.Empty)
			{
				QueueConstants.GroupState groupState2 = QueueConstants.GroupState.Unknown;
				PSClientError err = null;
				GetGroupInfoForUID(out msgGroup, out groupState2, out err, null, groupId);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092086u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] CancelCorrelation failed with exception {0}", ex);
			throw;
		}
		return groupState;
	}

	public void UnlockServerGroups(Guid serverUID, out int unlockedGroupCount)
	{
		unlockedGroupCount = 0;
		int localUnlockedGroupCount = 0;
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UnlockServerGroups(prefix, serverUID, out localUnlockedGroupCount);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UnlockServerGroups failed with error {0}", new object[1] { num }));
				}
			});
			unlockedGroupCount = localUnlockedGroupCount;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092088u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] UnlockServerGroups failed with exception {0}", ex);
			throw;
		}
	}

	public int CountDuplicateMessages(Group msgGroup)
	{
		int num = 0;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.CountExtraMessages(prefix, msgGroup.GroupId, msgGroup.CorrelationId, (int)msgGroup.MessageType));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947092090u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] CountDuplicateMessages failed with exception {0}", ex);
			throw;
		}
	}

	public void GetGroupInfoForUID(out Group msgGroup, out QueueConstants.GroupState groupState, out PSClientError err, Guid? jobUID, Guid? groupUID)
	{
		msgGroup = Group.CreateEmptyGroup();
		groupState = QueueConstants.GroupState.Unknown;
		err = null;
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetGroupInfoForUID(prefix, jobUID, groupUID));
			if (dataSet == null)
			{
				return;
			}
			DataTable dataTable = dataSet.Tables["Group"];
			if (dataTable.Rows.Count > 0)
			{
				DataRow dataRow = dataTable.Rows[0];
				msgGroup = CreateGroup(dataRow, duplicatesExist: false, _context.Dal);
				groupState = (QueueConstants.GroupState)dataRow["GRP_QUEUE_STATE"];
				if (dataRow["GRP_QUEUE_ERROR_INFO"] is string xmlString)
				{
					err = new PSClientError(xmlString);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138609u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetGroupInfoForUID failed with exception {0}", ex);
			throw;
		}
	}

	public void SetGroupState(Group msgGroup, QueueConstants.GroupState? state)
	{
		try
		{
			int? iState = null;
			if (state.HasValue)
			{
				ref int? reference = ref iState;
				reference = (int)state.Value;
			}
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.SetGroupState(prefix, msgGroup.GroupId, iState);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "SetGroupState failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138611u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SetGroupState failed with exception {0}", ex);
			throw;
		}
	}

	public void SetGroupAdminAction(Group msgGroup, QueueConstants.AdminAction action)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.SetGroupAdminAction(prefix, msgGroup.GroupId, (int)action);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "SetGroupAdminAction failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138613u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SetGroupAdminAction failed with exception {0}", ex);
			throw;
		}
	}

	public void ArchiveGroup(Group msgGroup)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.ArchiveGroup(prefix, msgGroup.GroupId);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "ArchiveGroup failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138615u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] ArchiveGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void SetGroupErrorInfo(Group msgGroup, PSError err)
	{
		string errorMsg = err.GetAllErrorsXmlString();
		ULS.SendTraceTag(18945283u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "Queue Error Message '{0}' for group {1}, url {2}", errorMsg, msgGroup.GroupId, _context.Site.Url);
		Guid projectUidFromProjectPublishFailure = err.GetProjectUidFromProjectPublishFailure();
		if (!object.Equals(Guid.Empty, projectUidFromProjectPublishFailure))
		{
			Project project = new Project(_context);
			string projectNameFromProjectUid = project.GetProjectNameFromProjectUid(projectUidFromProjectPublishFailure, DataStoreEnum.WorkingStore);
			string projectNameFromProjectUid2 = project.GetProjectNameFromProjectUid(projectUidFromProjectPublishFailure, DataStoreEnum.PublishedStore);
			if (!string.Equals(projectNameFromProjectUid, projectNameFromProjectUid2))
			{
				PSError pSError = new PSError();
				string format = PSResourceManager.PSI.GetString("PROJECT_NAME_CONFLICTING_ERROR_MESSAGE");
				format = string.Format(format, projectNameFromProjectUid);
				pSError.AddGeneralErrorTag(18441049u, ULSCat.msoulscat_PS_ProjectOperations, format, PSErrorID.ProjectPublishFailure);
				errorMsg = pSError.GetAllErrorsXmlString();
				ULS.SendTraceTag(18945284u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "Project Rename Error Message '{0}' for group {1}, url {2}", errorMsg, msgGroup.GroupId, _context.Site.Url);
			}
		}
		try
		{
			if (err == null)
			{
				return;
			}
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.SetGroupErrorInfo(prefix, msgGroup.GroupId, errorMsg);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "SetGroupErrorInfo failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138617u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SetGroupErrorInfo failed with exception {0}", ex);
			throw;
		}
	}

	public JobTicket GetJobTicketForFailedGroup(Guid correlationUID)
	{
		JobTicket result = null;
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetJobTicketForFailedGroup(prefix, correlationUID));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					byte[] jobInfoBytes = dataRow["JOB_INFO"] as byte[];
					result = new JobTicket((Guid)dataRow["JOB_UID"], (Guid)dataRow["TRACKING_UID"], (Guid)dataRow["JOB_INFO_UID"], jobInfoBytes);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138658u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetJobTicketForFailedGroup failed with exception {0}", ex);
			throw;
		}
		return result;
	}

	public void SetGroupSleep(Group msgGroup, TimeSpan wakeupTime)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.SetGroupSleep(prefix, msgGroup.GroupId, (int)wakeupTime.TotalSeconds);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "SetGroupSleep failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138660u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SetGroupSleep failed with exception {0}", ex);
			throw;
		}
	}

	public JobTicket[] GetJobTicketsForTrackingID(Guid TrackingId)
	{
		JobTicket[] array = null;
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetJobTicketsForTrackingID(prefix, TrackingId));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					array = new JobTicket[dataTable.Rows.Count];
					for (int num = 0; num < dataTable.Rows.Count; num++)
					{
						DataRow dataRow = dataTable.Rows[num];
						byte[] jobInfoBytes = dataRow["JOB_INFO"] as byte[];
						array[num] = new JobTicket((Guid)dataRow["JOB_UID"], (Guid)dataRow["TRACKING_UID"], (Guid)dataRow["JOB_INFO_UID"], jobInfoBytes);
					}
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138662u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetJobTicketsForTrackingID failed with exception {0}", ex);
			throw;
		}
		return array;
	}

	public Guid[] GetBlockedCorrelations()
	{
		Guid[] array = null;
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetBlockedCorrelations(prefix));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					array = new Guid[dataTable.Rows.Count];
					for (int num = 0; num < dataTable.Rows.Count; num++)
					{
						DataRow dataRow = dataTable.Rows[num];
						ref Guid reference = ref array[num];
						reference = (Guid)dataRow["CORRELATION_UID"];
					}
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138664u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetBlockedCorrelations failed with exception {0}", ex);
			throw;
		}
		return array;
	}

	public void UnblockCorrelation(Guid CorrelationUID)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UnblockCorrelation(prefix, CorrelationUID);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UnblockCorrelation failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138666u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] UnblockCorrelation failed with exception {0}", ex);
			throw;
		}
	}

	public void RetryCorrelation(Guid CorrelationUID, QueueConstants.AdminAction adminAction)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.RetryCorrelation(prefix, CorrelationUID, (int)adminAction);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "RetryCorrelation failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138668u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] RetryCorrelation failed with exception {0}", ex);
			throw;
		}
	}

	public void PurgeJobs(Guid? CorrelationUID, QueueConstants.QueueMsgType? messageType, int? history, bool purgeAllStates)
	{
		try
		{
			int? intMsgType = null;
			if (messageType.HasValue)
			{
				ref int? reference = ref intMsgType;
				reference = (int)messageType.Value;
			}
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.PurgeJobs(prefix, CorrelationUID, intMsgType, history, purgeAllStates);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "PurgeJobs failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138670u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] PurgeJobs failed with exception {0}", ex);
			throw;
		}
	}

	public void PurgeArchivedJobs(Guid[] CorrelationUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.GroupState[] groupStates, int? history)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.PurgeArchiveJobs(CorrelationUIDs, messageTypes, groupStates, history);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "PurgeArchivedJobs failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138672u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] PurgeArchivedJobs failed with exception {0}", ex);
			throw;
		}
	}

	public object GetJobInfo(Group msgGroup)
	{
		QueueBlobObject queueBlobObject = new QueueBlobObject();
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetJobInfo(prefix, msgGroup.GroupId));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					byte[] queueBlobBytes = dataRow["JOB_INFO"] as byte[];
					queueBlobObject = new QueueBlobObject(queueBlobBytes);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138674u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetJobInfo failed with exception {0}", ex);
			throw;
		}
		return queueBlobObject.QueueBlob;
	}

	public void SetJobInfo(Group msgGroup, object jobInfo)
	{
		QueueBlobObject queueBlobObj = new QueueBlobObject(jobInfo);
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UpdateJobInfo(prefix, msgGroup.GroupId, queueBlobObj.QueueBlobBytes);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UpdateJobInfo failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138676u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SetJobInfo failed with exception {0}", ex);
			throw;
		}
	}

	public object GetQueueLocalStorage(Group msgGroup)
	{
		QueueBlobObject queueBlobObject = new QueueBlobObject();
		try
		{
			DataSet dataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetQueueLocalStorage(prefix, msgGroup.GroupId));
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["Group"];
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					byte[] queueBlobBytes = dataRow["QUEUE_LOCAL_STORAGE"] as byte[];
					queueBlobObject = new QueueBlobObject(queueBlobBytes);
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138678u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetQueueLocalStorage failed with exception {0}", ex);
			throw;
		}
		return queueBlobObject.QueueBlob;
	}

	public void SetQueueLocalStorage(Group msgGroup, object jobInfo)
	{
		QueueBlobObject queueBlobObj = new QueueBlobObject(jobInfo);
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UpdateQueueLocalStorage(prefix, msgGroup.GroupId, queueBlobObj.QueueBlobBytes);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UpdateQueueLocalStorage failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138680u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SetQueueLocalStorage failed with exception {0}", ex);
			throw;
		}
	}

	public void UpdateQueueStats(Group msgGroup, QueueConstants.StatType statType)
	{
		try
		{
			if (statType != QueueConstants.StatType.ProcessingTime)
			{
				return;
			}
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UpdateQueueStatsProcessingTime(prefix, msgGroup.GroupId);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UpdateQueueStatsProcessingTime failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138924u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] UpdateQueueStats failed with exception {0}", ex);
			throw;
		}
	}

	public void PurgeQueueStats(QueueConstants.QueueMsgType[] msgTypeList)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.PurgeQueueStats(msgTypeList);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "PurgeQueueStats failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138926u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] PurgeQueueStats failed with exception {0}", ex);
			throw;
		}
	}

	public void UpdatePercentComplete(Group msgGroup, int percentComplete)
	{
		try
		{
			percentComplete = Math.Max(0, percentComplete);
			percentComplete = Math.Min(100, percentComplete);
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UpdatePercentComplete(prefix, msgGroup.GroupId, percentComplete);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UpdatePercentComplete failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138928u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] UpdatePercentComplete failed with exception {0}", ex);
			throw;
		}
	}

	public int GetExpectedWaitTimeForJob(Guid? jobUID, Guid? trackingID, QueueConstants.QueueMsgType? msgType, bool hypothetical)
	{
		int num = 0;
		try
		{
			int? intMsgType = null;
			if (msgType.HasValue)
			{
				ref int? reference = ref intMsgType;
				reference = (int)msgType.Value;
			}
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetExpectedWaitTimeForJob(prefix, jobUID, trackingID, intMsgType, hypothetical));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138930u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetExpectedWaitTimeForJob failed with exception {0}", ex);
			throw;
		}
	}

	public int GetExpectedWaitTimeForQueuePosition(QueueConstants.QueueMsgType msgType, int queuePosition)
	{
		int num = 0;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetExpectedWaitTimeForQueuePosition(prefix, (int)msgType, queuePosition));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138932u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetExpectedWaitTimeForQueuePosition failed with exception {0}", ex);
			throw;
		}
	}

	public DataSet GetQueueLocalStorageForJobs(Guid[] jobUIDList, Guid[] trackingIDList, Guid[] jobInfoUIDList, Guid[] resUIDList, Guid[] correlationUIDList, QueueConstants.QueueMsgType[] msgTypeList, QueueConstants.GroupState[] groupStateList, bool wantErrorInfo, int? history, DateTime? startDate, DateTime? endDate, int? rowLimit, QueueConstants.SortColumn? sortColumn, QueueConstants.SortOrder? sortOrder)
	{
		DataSet dataSet = null;
		try
		{
			DateTime dateTime = new DateTime(1753, 1, 3);
			DateTime dateTime2 = new DateTime(9999, 12, 29);
			TimeSpan timeSpan = new TimeSpan(0, 0, 1);
			DateTime? utcStartDate = null;
			if (startDate.HasValue)
			{
				DateTime dateTime3 = startDate.Value;
				if (dateTime3 < dateTime)
				{
					dateTime3 = dateTime;
				}
				ref DateTime? reference = ref utcStartDate;
				reference = PlatformContextUtility.LocalTimeToUTC(dateTime3, _context) - timeSpan;
			}
			DateTime? utcEndDate = null;
			if (endDate.HasValue)
			{
				DateTime dateTime4 = endDate.Value;
				if (dateTime4 > dateTime2)
				{
					dateTime4 = dateTime2;
				}
				ref DateTime? reference2 = ref utcEndDate;
				reference2 = PlatformContextUtility.LocalTimeToUTC(dateTime4, _context) + timeSpan;
			}
			int? intSortColumn = null;
			if (sortColumn.HasValue)
			{
				ref int? reference3 = ref intSortColumn;
				reference3 = (int)sortColumn.Value;
			}
			int? intSortOrder = null;
			if (sortOrder.HasValue)
			{
				ref int? reference4 = ref intSortOrder;
				reference4 = (int)sortOrder.Value;
			}
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetStatusOfJobsList(jobInfoUIDList, trackingIDList, jobInfoUIDList, resUIDList, correlationUIDList, msgTypeList, groupStateList, wantErrorInfo, history, utcStartDate, utcEndDate, rowLimit, intSortColumn, intSortOrder, wantJobsQLS: true));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(964194166u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetQueueLocalStorageOfJobsList failed with exception {0}", ex);
			throw;
		}
	}

	public DataSet GetStatusOfJobsList(Guid[] jobUIDList, Guid[] trackingIDList, Guid[] jobInfoUIDList, Guid[] resUIDList, Guid[] correlationUIDList, QueueConstants.QueueMsgType[] msgTypeList, QueueConstants.GroupState[] groupStateList, bool wantErrorInfo, int? history, DateTime? startDate, DateTime? endDate, int? rowLimit, QueueConstants.SortColumn? sortColumn, QueueConstants.SortOrder? sortOrder)
	{
		DataSet dataSet = null;
		try
		{
			DateTime dateTime = new DateTime(1753, 1, 3);
			DateTime dateTime2 = new DateTime(9999, 12, 29);
			TimeSpan timeSpan = new TimeSpan(0, 0, 1);
			DateTime? utcStartDate = null;
			if (startDate.HasValue)
			{
				DateTime dateTime3 = startDate.Value;
				if (dateTime3 < dateTime)
				{
					dateTime3 = dateTime;
				}
				ref DateTime? reference = ref utcStartDate;
				reference = PlatformContextUtility.LocalTimeToUTC(dateTime3, _context) - timeSpan;
			}
			DateTime? utcEndDate = null;
			if (endDate.HasValue)
			{
				DateTime dateTime4 = endDate.Value;
				if (dateTime4 > dateTime2)
				{
					dateTime4 = dateTime2;
				}
				ref DateTime? reference2 = ref utcEndDate;
				reference2 = PlatformContextUtility.LocalTimeToUTC(dateTime4, _context) + timeSpan;
			}
			int? intSortColumn = null;
			if (sortColumn.HasValue)
			{
				ref int? reference3 = ref intSortColumn;
				reference3 = (int)sortColumn.Value;
			}
			int? intSortOrder = null;
			if (sortOrder.HasValue)
			{
				ref int? reference4 = ref intSortOrder;
				reference4 = (int)sortOrder.Value;
			}
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetStatusOfJobsList(jobUIDList, trackingIDList, jobInfoUIDList, resUIDList, correlationUIDList, msgTypeList, groupStateList, wantErrorInfo, history, utcStartDate, utcEndDate, rowLimit, intSortColumn, intSortOrder, wantJobsQLS: false));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138936u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetStatusOfJobsList failed with exception {0}", ex);
			throw;
		}
	}

	public DataSet GetStatusOfAllJobsForCorrelation(Guid correlationUid)
	{
		DataSet dataSet = null;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetStatusOfAllJobsForCorrelation(prefix, correlationUid));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929130086u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetStatusOfAllJobsForCorrelation failed with exception {0}", ex);
			throw;
		}
	}

	public DataSet GetStatusOfJobsListForCorrelation(Guid[] correlationUIDList)
	{
		DataSet dataSet = null;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetStatusOfJobsListForCorrelation(correlationUIDList.ToSafeSet()));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(959996280u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetStatusOfJobsListForCorrelation failed with exception {0}", ex);
			throw;
		}
	}

	public int GetJobCount(Guid[] correlationUIDs, QueueConstants.GroupState[] groupStates, QueueConstants.QueueMsgType[] msgTypes)
	{
		int num = 0;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetJobCount(correlationUIDs, groupStates, msgTypes));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947138938u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetJobCount failed with exception {0}", ex);
			throw;
		}
	}

	public int GetJobCountPerfMon(out int totalCount, int idMarker, out int newJobCount)
	{
		int newIdMarker = -1;
		totalCount = 0;
		newJobCount = 0;
		try
		{
			int retTotalCount = 0;
			int retNewJobCount = 0;
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				dal.Queue.GetJobCountPerfMon(prefix, out retTotalCount, idMarker, out retNewJobCount, out newIdMarker);
			});
			totalCount = retTotalCount;
			newJobCount = retNewJobCount;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139121u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetJobCountPerfMon failed with exception {0}", ex);
			throw;
		}
		return newIdMarker;
	}

	public int GetJobCountSimple(Guid correlationUID, QueueConstants.GroupState groupState, QueueConstants.QueueMsgType msgType)
	{
		int num = 0;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetJobCountSimple(prefix, correlationUID, (int)groupState, (int)msgType));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(959996282u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetJobCountSimple failed with exception {0}", ex);
			throw;
		}
	}

	public int GetPendingCountForCorrelation(Guid correlationUID)
	{
		int num = 0;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetPendingCountForCorrelation(prefix, correlationUID));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(959996465u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetPendingCountForCorrelation failed with exception {0}", ex);
			throw;
		}
	}

	public bool GetFailedJobForCorrelation(Guid correlationUID, out Guid jobUID, out Guid resUID)
	{
		jobUID = Guid.Empty;
		resUID = Guid.Empty;
		Guid retJobUid = Guid.Empty;
		Guid retResUid = Guid.Empty;
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				dal.Queue.GetFailedJobForCorrelation(prefix, correlationUID, out retJobUid, out retResUid);
			});
			jobUID = retJobUid;
			resUID = retResUid;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(959996467u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] GetFailedJobForCorrelation failed with exception {0}", ex);
			throw;
		}
		return jobUID != Guid.Empty;
	}

	public bool JobExists(Guid correlationUid, QueueConstants.GroupState groupState, QueueConstants.QueueMsgType messageType)
	{
		bool ret = false;
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				ret = dal.Queue.JobExists(correlationUid, groupState, messageType);
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(7144712u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "[QUEUE] JobExists failed with exception {0}", ex);
			throw;
		}
		return ret;
	}

	public void AutoCompleteRendezvous()
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.AutoCompleteRendezvous(prefix, 1);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "AutoCompleteRendezvous failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139123u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] AutoCompleteRendezvous failed with exception {0}", ex);
			throw;
		}
	}

	public void AddRendezvousFilter(Guid rendezvousUID, QueueConstants.QueueMsgType rendezvousMsg, QueueConstants.QueueMsgType filteredMsg)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.AddRendezvousFilter(prefix, rendezvousUID, (int)rendezvousMsg, (int)filteredMsg);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "AddRendezvousFilter failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139125u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] AddRendezvousFilter failed with exception {0}", ex);
			throw;
		}
	}

	public int AutoReleaseRendezvousMessage()
	{
		try
		{
			return ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int unlockedGroupCount;
				int num = dal.Queue.AutoReleaseRendezvousMessage(prefix, out unlockedGroupCount);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "AutoReleaseRendezvousMessage failed with error {0}", new object[1] { num }));
				}
				return unlockedGroupCount;
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139127u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] AutoReleaseRendezvousMessage failed with exception {0}", ex);
			throw;
		}
	}

	public void AutoClearRendezvous()
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				dal.Queue.AutoClearRendezvous(prefix);
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139129u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139169u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] {0}", "AutoClearRendezvous failed");
			throw;
		}
	}

	public int AutoClearRendezvousFilter()
	{
		try
		{
			return ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int currentFilteredGroupCount;
				int num = dal.Queue.AutoClearRendezvousFilter(prefix, out currentFilteredGroupCount);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "AutoClearRendezvousFilter failed with error {0}", new object[1] { num }));
				}
				return currentFilteredGroupCount;
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139170u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] AutoClearRendezvousFilter failed with exception {0}", ex);
			throw;
		}
	}

	public void ActivateRendezvousFilter(Guid rendezvousUID)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.ActivateRendezvousFilter(prefix, rendezvousUID);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "ActivateRendezvousFilter failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139172u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] ActivateRendezvousFilter failed with exception {0}", ex);
			throw;
		}
	}

	public void RecordQueueRendezvous(Guid rendezvousUID, QueueConstants.QueueMsgType msgType, QueueConstants.RendezvousState state)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.RecordQueueRendezvous(prefix, rendezvousUID, (int)msgType, 1, (int)state);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "RecordQueueRendezvous failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139174u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] RecordQueueRendezvous failed with exception {0}", ex);
			throw;
		}
	}

	public void RequestQueueRendezvous(Guid rendezvousUID, QueueConstants.QueueMsgType rendezvousMsg, QueueConstants.QueueMsgType msgType, QueueConstants.RendezvousState state)
	{
		try
		{
			if (rendezvousUID == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(929526118u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidRendezvousUID);
				throw new InvalidUIDException("RendezvousUID cannot be Guid.Empty");
			}
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.RequestQueueRendezvous(prefix, rendezvousUID, (int)rendezvousMsg, (int)msgType, 1, (int)state);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "RequestQueueRendezvous failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139176u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] RequestQueueRendezvous failed with exception {0}", ex);
			throw;
		}
	}

	public void LaunchQueueRendezvous(Guid rendezvousUID)
	{
		try
		{
			if (rendezvousUID == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(929526121u, ULSCat.msoulscat_PS_ProjectServerQueue, "Queue", PSErrorID.GeneralQueueInvalidRendezvousUID);
				throw new InvalidUIDException("RendezvousUID cannot be Guid.Empty");
			}
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.LaunchQueueRendezvous(prefix, rendezvousUID);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "LaunchQueueRendezvous failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139178u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] LaunchQueueRendezvous failed with exception {0}", ex);
			throw;
		}
	}

	public bool ValidateRendezvous(Guid rendezvousUID)
	{
		bool flag = false;
		try
		{
			return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.ValidateRendezvous(prefix, rendezvousUID));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139180u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] ValidateRendezvous failed with exception {0}", ex);
			throw;
		}
	}

	public void LiftOff()
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.LiftOff(prefix);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "LiftOff failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139182u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] LiftOff failed with exception {0}", ex);
			throw;
		}
	}

	public int AlarmClock(Guid groupId)
	{
		try
		{
			return ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int unlockedGroupCount;
				int num = dal.Queue.AlarmClock(prefix, groupId, out unlockedGroupCount);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "AlarmClock failed with error {0}", new object[1] { num }));
				}
				return unlockedGroupCount;
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139184u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] AlarmClock failed with exception {0}", ex);
			throw;
		}
	}

	public void UpdateUnblockAttempt(Group msgGroup, int timeOut)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				int num = dal.Queue.UpdateUnblockAttempt(prefix, msgGroup.GroupId, timeOut);
				if (num != 0)
				{
					throw new QueueException(string.Format(CultureInfo.InvariantCulture, "UpdateUnblockAttempt failed with error {0}", new object[1] { num }));
				}
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1936813153u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] UpdateUnblockAttempt failed with exception {0}", ex);
			throw;
		}
	}

	public void SendMessageGroup(Group msgGroup, JobTicket jobTicket, Guid serverId, int wakeupTimeSeconds, bool forceSend, IEnumerable<Message> messages)
	{
		try
		{
			ExecuteRetryableSqlCall(delegate(DAL dal)
			{
				dal.Queue.SendMessageGroup(prefix, msgGroup, jobTicket, serverId, wakeupTimeSeconds, forceSend, messages);
			});
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(603020u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] SendMessageGroup failed with exception {0}", ex);
			throw;
		}
	}

	public void PostMessageProcessing(Group group, bool autosetPercentComplete, int percentComplete, int popMessageId, out Message message)
	{
		message = null;
		try
		{
			QueueMessageDataSet queueMessageDataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.PostMessageProcessing(autosetPercentComplete, percentComplete, popMessageId, group.GroupId));
			QueueMessageDataSet.MessageRow messageRow = queueMessageDataSet.Message.Rows.OfType<QueueMessageDataSet.MessageRow>().FirstOrDefault();
			if (messageRow != null)
			{
				message = new Message(messageRow.MSG_ID, Type.GetType(messageRow.MSG_QUEUE_BODY_TYPE), messageRow.MSG_QUEUE_BODY);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(2200798u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] PostMessageProcessing failed with exception {0}", ex);
			throw;
		}
	}

	public IEnumerable<Group> GetSleepingGroups()
	{
		Group group = null;
		JobTicket jobTicket = null;
		DataSet sleepingGroupsDataSet = ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetSleepingGroups(prefix));
		foreach (DataRow row in sleepingGroupsDataSet.Tables[0].Rows)
		{
			ConstructGroupAndJobTicket(row, out group, out jobTicket);
			yield return group;
		}
	}

	public void UnlockStaleServerGroups(out int unlockedGroupCount)
	{
		int localUnlockedGroupCount = 0;
		ISet<Guid> onlineQueueServerIds = QueueUtils.GetOnlineServerIds();
		ExecuteRetryableSqlCall(delegate(DAL dal)
		{
			dal.Queue.UnlockStaleServerGroups(out localUnlockedGroupCount, onlineQueueServerIds);
		});
		unlockedGroupCount = localUnlockedGroupCount;
	}

	public QueueStatusDataSet GetStaleServerGroups()
	{
		ISet<Guid> onlineQueueServerIds = QueueUtils.GetOnlineServerIds();
		return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetStaleServerGroups(onlineQueueServerIds));
	}

	public IEnumerable<Guid> GetTimedOutServers()
	{
		return (from dr in ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetTimedOutServers(_queueTimeoutMinutes))?.Tables["Servers"].Rows.OfType<DataRow>()
			select dr.Field<Guid>("SERVER_UID"));
	}

	public int GetProcessingServerCount()
	{
		return ExecuteRetryableSqlCall((DAL dal) => dal.Queue.GetTimedOutServers(0))?.Tables["Servers"].Rows.Count ?? 0;
	}

	public int GetWaitingCorrelationCount()
	{
		int count = 0;
		ExecuteRetryableSqlCall(delegate(DAL dal)
		{
			dal.Queue.GetWaitingCorrelationCount(out count);
		});
		return count;
	}

	internal void TransactWithApplicationLock(DAL dal, string applicationLockName, Action action, Action failAction = null, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
	{
		if (string.IsNullOrEmpty(applicationLockName))
		{
			throw new ArgumentNullException("applicationLockName");
		}
		SqlApplicationLock applicationLock = new SqlApplicationLock(dal, applicationLockName, SqlApplicationLockMode.Exclusive);
		dal.Transact(delegate
		{
			applicationLock.AcquireOrThrow();
			action();
		}, failAction, isolationLevel);
	}

	private T ExecuteRetryableSqlCall<T>(Func<DAL, T> retryableCall)
	{
		SqlException innerException = null;
		for (int i = 0; i < _sqlRetryLimit; i++)
		{
			try
			{
				PerfMon.QueueSqlCall();
				using DAL arg = DAL.GetInstanceWithReadWriteAccess(_context);
				return retryableCall(arg);
			}
			catch (SqlException ex)
			{
				if (ex.IsReadOnlyException())
				{
					_context.Error.SendTraceTag(595729u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "SqlException caught, indicating the database is in read only mode (for SiteId='{0}')", _context.Site.ID);
					throw new QueueSqlException("database readonly mode", ex);
				}
				innerException = ex;
				_context.Error.SendEventTag(73761u, ULSCat.msoulscat_PS_ProjectServerQueue, PSUlsEventID.QueueSystemSqlRetry, ex);
				PerfMon.QueueSqlRetry();
				_context.Error.SendTraceTag(73762u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "[QUEUE] Retrying {0}: retry count {1}", retryableCall.Method.Name, i);
				if (ex.Message == "Queue operations cannot be used from within a transaction." && ex.State == 1)
				{
					ULS.ShipAssertTag(929526130u, ULSCat.msoulscat_PS_ProjectServerQueue, false, "Queue operation attempted with an open transaction");
					break;
				}
			}
			Thread.Sleep(_sqlRetryInterval);
		}
		throw new QueueSqlException(string.Format(CultureInfo.InvariantCulture, "retryable sql call {0} failed", new object[1] { retryableCall.Method.Name }), innerException);
	}

	private static string GetSiteLevelQueueLockName(Guid siteId)
	{
		return string.Format(CultureInfo.InvariantCulture, "QUEUE_GROUP_LOCK_{0}", new object[1] { siteId.ToString("D") });
	}

	private void ExecuteRetryableSqlCall(Action<DAL> retryableCall)
	{
		ExecuteRetryableSqlCall(delegate(DAL dal)
		{
			retryableCall(dal);
			return 0;
		});
	}

	private static Group CreateGroup(DataRow groupRow, bool duplicatesExist, DAL dal)
	{
		Guid? rendezvousId = null;
		if (groupRow["RENDEZVOUS_UID"] is Guid)
		{
			rendezvousId = (Guid)groupRow["RENDEZVOUS_UID"];
		}
		DateTime wakeupTime = DateTime.UtcNow;
		if (groupRow["GRP_QUEUE_WAKEUP"] is DateTime)
		{
			wakeupTime = (DateTime)groupRow["GRP_QUEUE_WAKEUP"];
		}
		DateTime readyForProcessingDate = DateTime.MinValue;
		DateTime processingDate = DateTime.MinValue;
		if (groupRow["READY_FOR_PROCESSING_DATE"] != DBNull.Value)
		{
			readyForProcessingDate = (DateTime)groupRow["READY_FOR_PROCESSING_DATE"];
		}
		if (groupRow["PROCESSING_DATE"] != DBNull.Value)
		{
			processingDate = (DateTime)groupRow["PROCESSING_DATE"];
		}
		return new Group((Guid)groupRow["GRP_UID"], (Guid)groupRow["CORRELATION_UID"], (Guid)groupRow["RES_UID"], rendezvousId, (QueueConstants.QueueMsgType)groupRow["GRP_QUEUE_MESSAGE_TYPE"], (QueueConstants.QueueMsgPriority)groupRow["GRP_QUEUE_PRIORITY"], (QueueConstants.CorrelationPriority)groupRow["CORRELATION_PRIORITY"], new QueueBlobObject((byte[])groupRow["PSCONTEXT_INFO"]), (int)groupRow["LAST_MSG_ID"], duplicatesExist, (DateTime)groupRow["CREATED_DATE"], wakeupTime, readyForProcessingDate, processingDate);
	}
}
