using System;
using System.Text;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019DF RID: 6623
	internal class SqlTraceEvent
	{
		// Token: 0x170052C9 RID: 21193
		// (get) Token: 0x06010AEF RID: 68335 RVA: 0x00665EF8 File Offset: 0x006640F8
		internal int EventID
		{
			get
			{
				return this.eventID;
			}
		}

		// Token: 0x170052CA RID: 21194
		// (get) Token: 0x06010AF0 RID: 68336 RVA: 0x00665F00 File Offset: 0x00664100
		// (set) Token: 0x06010AF1 RID: 68337 RVA: 0x00665F08 File Offset: 0x00664108
		internal SqlTraceEvents Type
		{
			get
			{
				return (SqlTraceEvents)this.eventClass;
			}
			set
			{
				this[SqlTraceColumns.EventClass] = value;
			}
		}

		// Token: 0x06010AF2 RID: 68338 RVA: 0x00665F18 File Offset: 0x00664118
		internal SqlTraceEvent()
		{
			this.eventID = -1;
			this.isSet = new bool[49];
			for (int i = 0; i < 48; i++)
			{
				this.isSet[i] = false;
			}
			this.startTime = new DateTime(0L);
			this.endTime = new DateTime(0L);
			this.success = true;
		}

		// Token: 0x06010AF3 RID: 68339 RVA: 0x00665F7D File Offset: 0x0066417D
		internal SqlTraceEvent(SqlTraceEvents eventType)
			: this()
		{
			this.Type = eventType;
			this.isSet[0] = true;
		}

		// Token: 0x170052CB RID: 21195
		internal object this[int idx]
		{
			get
			{
				if (idx < 0 || idx >= this.isSet.Length)
				{
					throw new IndexOutOfRangeException("[SqlTraceEvent]Index out of range");
				}
				if (idx == 0)
				{
					return this.eventClass;
				}
				if (idx == 45)
				{
					return this.depth;
				}
				if (idx == 46)
				{
					return this.roundTripId;
				}
				return this[(SqlTraceColumns)idx];
			}
			set
			{
				try
				{
					if (value == null || value != DBNull.Value)
					{
						if (idx >= 0 && idx < this.isSet.Length)
						{
							this.isSet[idx] = true;
							if (idx == 0)
							{
								this[SqlTraceColumns.EventClass] = value;
								if (this.eventID == -1 && this.eventClass != 119)
								{
									this.eventID = SqlTraceEvent.currentClassInstanceId++;
								}
							}
							else if (idx == 45)
							{
								this.depth = (int)value;
							}
							else if (idx == 46)
							{
								this.roundTripId = (int)value;
							}
							else
							{
								this[(SqlTraceColumns)idx] = value;
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw new IndexOutOfRangeException(string.Concat(new object[]
					{
						"Failure setting:",
						idx,
						"=",
						value,
						"(",
						value.GetType(),
						")"
					}), ex);
				}
			}
		}

		// Token: 0x170052CC RID: 21196
		internal object this[SqlTraceColumns idx]
		{
			get
			{
				switch (idx)
				{
				case SqlTraceColumns.TextData:
					return this.textData;
				case SqlTraceColumns.BinaryData:
					return this.binaryData;
				case SqlTraceColumns.DatabaseID:
					return this.databaseID;
				case SqlTraceColumns.TransactionID:
					return this.transactionID;
				case SqlTraceColumns.LineNumber:
					return this.lineNumber;
				case SqlTraceColumns.NTUserName:
					return this.ntUserName;
				case SqlTraceColumns.NTDomainName:
					return this.ntDomainName;
				case SqlTraceColumns.ClientHostName:
					return this.clientHostName;
				case SqlTraceColumns.ClientProcessID:
					return this.clientProcessID;
				case SqlTraceColumns.ApplicationName:
					return this.applicationName;
				case SqlTraceColumns.SqlSecurityLoginName:
					return this.sqlSecurityLoginName;
				case SqlTraceColumns.SPID:
					return this.spid;
				case SqlTraceColumns.Duration:
					return this.duration;
				case SqlTraceColumns.StartTime:
					return this.startTime;
				case SqlTraceColumns.EndTime:
					return this.endTime;
				case SqlTraceColumns.Reads:
					return this.reads;
				case SqlTraceColumns.Writes:
					return this.writes;
				case SqlTraceColumns.CPU:
					return this.cpu;
				case SqlTraceColumns.Permissions:
					return this.permissions;
				case SqlTraceColumns.Severity:
					return this.severity;
				case SqlTraceColumns.EventSubClass:
					return this.eventSubClass;
				case SqlTraceColumns.ObjectID:
					return this.objectID;
				case SqlTraceColumns.Success:
					return this.success;
				case SqlTraceColumns.IndexID:
					return this.indexID;
				case SqlTraceColumns.IntegerData:
					return this.integerData;
				case SqlTraceColumns.ServerName:
					return this.serverName;
				case SqlTraceColumns.EventClass:
					return this.eventClass;
				case SqlTraceColumns.ObjectType:
					return this.objectType;
				case SqlTraceColumns.NestLevel:
					return this.nestLevel;
				case SqlTraceColumns.State:
					return this.state;
				case SqlTraceColumns.Error:
					return this.error;
				case SqlTraceColumns.Mode:
					return this.mode;
				case SqlTraceColumns.Handle:
					return this.handle;
				case SqlTraceColumns.ObjectName:
					return this.objectName;
				case SqlTraceColumns.DatabaseName:
					return this.databaseName;
				case SqlTraceColumns.Filename:
					return this.filename;
				case SqlTraceColumns.ObjectOwner:
					return this.objectOwner;
				case SqlTraceColumns.TargetRoleName:
					return this.targetRoleName;
				case SqlTraceColumns.TargetUserName:
					return this.targetUserName;
				case SqlTraceColumns.DatabaseUserName:
					return this.databaseUserName;
				case SqlTraceColumns.LoginSID:
					return this.loginSID;
				case SqlTraceColumns.TargetLoginName:
					return this.targetLoginName;
				case SqlTraceColumns.TargetLoginSID:
					return this.targetLoginSID;
				case SqlTraceColumns.ColumnPermissionsSet:
					return this.columnPermissionsSet;
				case SqlTraceColumns.Type:
					return this.type;
				}
				return null;
			}
			set
			{
				try
				{
					if (value == null || value != DBNull.Value)
					{
						bool isArray = value.GetType().IsArray;
						byte[] array = (isArray ? ((byte[])value) : null);
						switch (idx)
						{
						case SqlTraceColumns.TextData:
							if (isArray)
							{
								this.textData = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.textData = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.BinaryData:
							if (!isArray)
							{
								throw new InvalidCastException("Binary Data only for binaryData");
							}
							this.binaryData = array;
							break;
						case SqlTraceColumns.DatabaseID:
							if (isArray)
							{
								this.databaseID = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.databaseID = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.TransactionID:
							if (isArray)
							{
								this.transactionID = SqlTraceEvent.BytesToLong(array);
							}
							else
							{
								this.transactionID = Convert.ToInt64(value);
							}
							break;
						case SqlTraceColumns.LineNumber:
							if (isArray)
							{
								this.lineNumber = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.lineNumber = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.NTUserName:
							if (isArray)
							{
								this.ntUserName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.ntUserName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.NTDomainName:
							if (isArray)
							{
								this.ntDomainName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.ntDomainName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.ClientHostName:
							if (isArray)
							{
								this.clientHostName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.clientHostName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.ClientProcessID:
							if (isArray)
							{
								this.clientProcessID = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.clientProcessID = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.ApplicationName:
							if (isArray)
							{
								this.applicationName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.applicationName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.SqlSecurityLoginName:
							if (isArray)
							{
								this.sqlSecurityLoginName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.sqlSecurityLoginName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.SPID:
							if (isArray)
							{
								this.spid = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.spid = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Duration:
							if (isArray)
							{
								this.duration = SqlTraceEvent.BytesToLong(array);
							}
							else
							{
								this.duration = Convert.ToInt64(value);
							}
							break;
						case SqlTraceColumns.StartTime:
							if (isArray)
							{
								this.startTime = SqlTraceEvent.BytesToDate(array);
							}
							else
							{
								this.startTime = Convert.ToDateTime(value);
							}
							break;
						case SqlTraceColumns.EndTime:
							if (isArray)
							{
								this.endTime = SqlTraceEvent.BytesToDate(array);
							}
							else
							{
								this.endTime = Convert.ToDateTime(value);
							}
							break;
						case SqlTraceColumns.Reads:
							if (isArray)
							{
								this.reads = SqlTraceEvent.BytesToLong(array);
							}
							else
							{
								this.reads = Convert.ToInt64(value);
							}
							break;
						case SqlTraceColumns.Writes:
							if (isArray)
							{
								this.writes = SqlTraceEvent.BytesToLong(array);
							}
							else
							{
								this.writes = Convert.ToInt64(value);
							}
							break;
						case SqlTraceColumns.CPU:
							if (isArray)
							{
								this.cpu = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.cpu = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Permissions:
							if (isArray)
							{
								this.permissions = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.permissions = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Severity:
							if (isArray)
							{
								this.severity = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.severity = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.EventSubClass:
							if (isArray)
							{
								this.eventSubClass = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.eventSubClass = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.ObjectID:
							if (isArray)
							{
								this.objectID = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.objectID = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Success:
							if (isArray)
							{
								this.success = array[0] > 0;
							}
							else
							{
								this.success = Convert.ToBoolean(value);
							}
							break;
						case SqlTraceColumns.IndexID:
							if (isArray)
							{
								this.indexID = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.indexID = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.IntegerData:
							if (isArray)
							{
								this.integerData = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.integerData = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.ServerName:
							if (isArray)
							{
								this.serverName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.serverName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.EventClass:
							if (isArray)
							{
								this.eventClass = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.eventClass = Convert.ToInt32(value);
							}
							if (this.eventID == -1 && this.eventClass != 119)
							{
								this.eventID = SqlTraceEvent.currentClassInstanceId++;
							}
							break;
						case SqlTraceColumns.ObjectType:
							if (isArray)
							{
								this.objectType = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.objectType = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.NestLevel:
							if (isArray)
							{
								this.nestLevel = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.nestLevel = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.State:
							if (isArray)
							{
								this.state = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.state = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.Error:
							if (isArray)
							{
								this.error = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.error = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Mode:
							if (isArray)
							{
								this.mode = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.mode = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Handle:
							if (isArray)
							{
								this.handle = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.handle = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.ObjectName:
							if (isArray)
							{
								this.objectName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.objectName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.DatabaseName:
							if (isArray)
							{
								this.databaseName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.databaseName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.Filename:
							if (isArray)
							{
								this.filename = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.filename = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.ObjectOwner:
							if (isArray)
							{
								this.objectOwner = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.objectOwner = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.TargetRoleName:
							if (isArray)
							{
								this.targetRoleName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.targetRoleName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.TargetUserName:
							if (isArray)
							{
								this.targetUserName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.targetUserName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.DatabaseUserName:
							if (isArray)
							{
								this.databaseUserName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.databaseUserName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.LoginSID:
							if (!isArray)
							{
								throw new InvalidCastException("Binary Data only for loginSID");
							}
							this.loginSID = array;
							break;
						case SqlTraceColumns.TargetLoginName:
							if (isArray)
							{
								this.targetLoginName = Encoding.Unicode.GetString(array);
							}
							else
							{
								this.targetLoginName = Convert.ToString(value);
							}
							break;
						case SqlTraceColumns.TargetLoginSID:
							if (!isArray)
							{
								throw new InvalidCastException("Binary Data only for targetLoginSID");
							}
							this.targetLoginSID = array;
							break;
						case SqlTraceColumns.ColumnPermissionsSet:
							if (isArray)
							{
								this.columnPermissionsSet = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.columnPermissionsSet = Convert.ToInt32(value);
							}
							break;
						case SqlTraceColumns.Type:
							if (isArray)
							{
								this.type = SqlTraceEvent.BytesToInt(array);
							}
							else
							{
								this.type = Convert.ToInt32(value);
							}
							break;
						}
						this.isSet[(int)idx] = true;
					}
				}
				catch (Exception ex)
				{
					throw new Exception(string.Concat(new object[]
					{
						"Failure setting:",
						idx,
						"=",
						value,
						"(",
						value.GetType(),
						")"
					}), ex);
				}
			}
		}

		// Token: 0x170052CD RID: 21197
		internal object this[string idx]
		{
			get
			{
				return this[SqlTraceEvent.ColumnFromName(idx)];
			}
			set
			{
				if (value != null && value == DBNull.Value)
				{
					return;
				}
				this[SqlTraceEvent.ColumnFromName(idx)] = value;
			}
		}

		// Token: 0x06010AFA RID: 68346 RVA: 0x00666C44 File Offset: 0x00664E44
		internal void Merge(SqlTraceEvent valueToAdd)
		{
			for (int i = 0; i < this.isSet.Length; i++)
			{
				if (valueToAdd.isSet[i] && !this.isSet[i])
				{
					this[i] = valueToAdd[i];
				}
			}
			if (this.depth < valueToAdd.depth)
			{
				this.depth = valueToAdd.depth;
			}
		}

		// Token: 0x06010AFB RID: 68347 RVA: 0x00666CA0 File Offset: 0x00664EA0
		internal static int ColumnIdFromColumnName(string columnName)
		{
			string text;
			if ((text = columnName.ToLower()) != null)
			{
				if (text == "depth")
				{
					return 45;
				}
				if (text == "roundtripidindex")
				{
					return 46;
				}
				if (text == "thislength")
				{
					return 48;
				}
			}
			int num;
			try
			{
				num = (int)SqlTraceEvent.ColumnFromName(columnName);
			}
			catch (Exception)
			{
				throw;
			}
			return num;
		}

		// Token: 0x06010AFC RID: 68348 RVA: 0x00666D08 File Offset: 0x00664F08
		internal static string BytesToString(byte[] b)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (b.Length > 0)
			{
				stringBuilder.Append("0x");
				for (int i = 0; i < b.Length; i++)
				{
					stringBuilder.Append(b[i]);
					stringBuilder.Append('.');
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06010AFD RID: 68349 RVA: 0x00666D54 File Offset: 0x00664F54
		internal static DateTime BytesToDate(byte[] b)
		{
			return new DateTime(SqlTraceEvent.BytesToInt(b, 0, 2), SqlTraceEvent.BytesToInt(b, 2, 2), SqlTraceEvent.BytesToInt(b, 6, 2), SqlTraceEvent.BytesToInt(b, 8, 2), SqlTraceEvent.BytesToInt(b, 10, 2), SqlTraceEvent.BytesToInt(b, 12, 2));
		}

		// Token: 0x06010AFE RID: 68350 RVA: 0x00666D8D File Offset: 0x00664F8D
		internal static int BytesToInt(byte[] b)
		{
			return SqlTraceEvent.BytesToInt(b, 0, b.Length);
		}

		// Token: 0x06010AFF RID: 68351 RVA: 0x00666D9C File Offset: 0x00664F9C
		internal static int BytesToInt(byte[] b, int begin, int length)
		{
			int num = (int)b[begin];
			for (int i = 1; i < length; i++)
			{
				num |= (int)b[i + begin] << i * 8;
			}
			return num;
		}

		// Token: 0x06010B00 RID: 68352 RVA: 0x00666DC9 File Offset: 0x00664FC9
		internal static long BytesToLong(byte[] b)
		{
			return SqlTraceEvent.BytesToLong(b, 0, b.Length);
		}

		// Token: 0x06010B01 RID: 68353 RVA: 0x00666DD8 File Offset: 0x00664FD8
		internal static long BytesToLong(byte[] b, int begin, int length)
		{
			long num = (long)((ulong)b[begin]);
			for (int i = 1; i < length; i++)
			{
				num += Convert.ToInt64(b[i + begin]) << i * 8;
			}
			return num;
		}

		// Token: 0x06010B02 RID: 68354 RVA: 0x00666E0C File Offset: 0x0066500C
		internal bool IsStartEvent()
		{
			SqlTraceEvents sqlTraceEvents = this.Type;
			if (sqlTraceEvents <= SqlTraceEvents.SPStmtStarting)
			{
				switch (sqlTraceEvents)
				{
				case SqlTraceEvents.RPCStarting:
				case SqlTraceEvents.SqlBatchStarting:
					break;
				case SqlTraceEvents.SqlBatchCompleted:
					return false;
				default:
					switch (sqlTraceEvents)
					{
					case SqlTraceEvents.SqlStmtStarting:
					case SqlTraceEvents.SPStarting:
					case SqlTraceEvents.SPStmtStarting:
						break;
					case SqlTraceEvents.SqlStmtCompleted:
					case SqlTraceEvents.SPCompleted:
						return false;
					default:
						return false;
					}
					break;
				}
			}
			else
			{
				if (sqlTraceEvents == SqlTraceEvents.SqlTransaction)
				{
					return this.eventSubClass == 0;
				}
				if (sqlTraceEvents != SqlTraceEvents.ExecPreparedSql)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06010B03 RID: 68355 RVA: 0x00666E74 File Offset: 0x00665074
		internal bool HasClosingEvent()
		{
			SqlTraceEvents sqlTraceEvents = this.Type;
			if (sqlTraceEvents <= SqlTraceEvents.HashWarning)
			{
				if (sqlTraceEvents <= SqlTraceEvents.Exception)
				{
					switch (sqlTraceEvents)
					{
					case SqlTraceEvents.LockDeadlock:
					case SqlTraceEvents.LockTimeout:
						break;
					case SqlTraceEvents.LockCancel:
						return true;
					default:
						if (sqlTraceEvents != SqlTraceEvents.Exception)
						{
							return true;
						}
						break;
					}
				}
				else
				{
					if (sqlTraceEvents == SqlTraceEvents.SqlTransaction)
					{
						return this.IsStartEvent();
					}
					if (sqlTraceEvents != SqlTraceEvents.HashWarning)
					{
						return true;
					}
				}
			}
			else if (sqlTraceEvents <= SqlTraceEvents.ExecutionPlan)
			{
				if (sqlTraceEvents != SqlTraceEvents.LockDeadlockChain)
				{
					switch (sqlTraceEvents)
					{
					case SqlTraceEvents.ExecutionWarnings:
					case SqlTraceEvents.ExecutionPlan:
						break;
					default:
						return true;
					}
				}
			}
			else if (sqlTraceEvents != SqlTraceEvents.MissingColumnStatistics && sqlTraceEvents != SqlTraceEvents.ShowPlanAll)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06010B04 RID: 68356 RVA: 0x00666EEC File Offset: 0x006650EC
		internal bool IsEndEvent()
		{
			SqlTraceEvents sqlTraceEvents = this.Type;
			if (sqlTraceEvents <= SqlTraceEvents.SPStmtCompleted)
			{
				switch (sqlTraceEvents)
				{
				case SqlTraceEvents.RPCCompleted:
				case SqlTraceEvents.SqlBatchCompleted:
					break;
				case SqlTraceEvents.RPCStarting:
					return false;
				default:
					switch (sqlTraceEvents)
					{
					case SqlTraceEvents.SqlStmtCompleted:
					case SqlTraceEvents.SPCompleted:
					case SqlTraceEvents.SPStmtCompleted:
						break;
					case SqlTraceEvents.SPStarting:
					case SqlTraceEvents.SPStmtStarting:
						return false;
					default:
						return false;
					}
					break;
				}
			}
			else
			{
				if (sqlTraceEvents == SqlTraceEvents.SqlTransaction)
				{
					return this.eventSubClass == 1 || this.eventSubClass == 2;
				}
				if (sqlTraceEvents != SqlTraceEvents.UnprepareSql)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06010B05 RID: 68357 RVA: 0x00666F5C File Offset: 0x0066515C
		internal SqlTraceEvents GetMatchingEvent()
		{
			SqlTraceEvents sqlTraceEvents = this.Type;
			switch (sqlTraceEvents)
			{
			case SqlTraceEvents.RPCCompleted:
				return SqlTraceEvents.RPCStarting;
			case SqlTraceEvents.RPCStarting:
				return SqlTraceEvents.RPCCompleted;
			case SqlTraceEvents.SqlBatchCompleted:
				return SqlTraceEvents.SqlBatchStarting;
			case SqlTraceEvents.SqlBatchStarting:
				return SqlTraceEvents.SqlBatchCompleted;
			default:
				switch (sqlTraceEvents)
				{
				case SqlTraceEvents.SqlStmtStarting:
					return SqlTraceEvents.SqlStmtCompleted;
				case SqlTraceEvents.SqlStmtCompleted:
					return SqlTraceEvents.SqlStmtStarting;
				case SqlTraceEvents.SPStarting:
					return SqlTraceEvents.SPCompleted;
				case SqlTraceEvents.SPCompleted:
					return SqlTraceEvents.SPStarting;
				case SqlTraceEvents.SPStmtStarting:
					return SqlTraceEvents.SPStmtCompleted;
				case SqlTraceEvents.SPStmtCompleted:
					return SqlTraceEvents.SPStmtStarting;
				case SqlTraceEvents.ObjectCreated:
					return SqlTraceEvents.ObjectDeleted;
				case SqlTraceEvents.ObjectDeleted:
					return SqlTraceEvents.ObjectCreated;
				case (SqlTraceEvents)48:
				case (SqlTraceEvents)49:
					break;
				case SqlTraceEvents.SqlTransaction:
					return SqlTraceEvents.SqlTransaction;
				default:
					if (sqlTraceEvents == SqlTraceEvents.UnprepareSql)
					{
						return SqlTraceEvents.PrepareSql;
					}
					break;
				}
				return this.Type;
			}
		}

		// Token: 0x06010B06 RID: 68358 RVA: 0x00666FF8 File Offset: 0x006651F8
		private static bool IsDefinedColumn(int i)
		{
			if (i == 5)
			{
				return false;
			}
			if (i != 65522)
			{
				switch (i)
				{
				case 65526:
					return true;
				case 65527:
					return true;
				case 65530:
					return true;
				}
				return i >= 1 && i <= 44;
			}
			return true;
		}

		// Token: 0x06010B07 RID: 68359 RVA: 0x0066704C File Offset: 0x0066524C
		internal string GetXml()
		{
			if (this.Type != SqlTraceEvents.NonEvent)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("<{0}>", this.Type);
				for (int i = 1; i < this.isSet.Length; i++)
				{
					if (SqlTraceEvent.IsDefinedColumn(i) && this.isSet[i] && this[i] != null)
					{
						stringBuilder.AppendFormat("<{0} value=\"", Enum.GetName(typeof(SqlTraceColumns), i));
						if (i == 32)
						{
							stringBuilder.Append(this.GetStringFromMode());
						}
						else if (this[i].GetType().ToString() == "System.Byte[]")
						{
							stringBuilder.Append(SqlTraceEvent.Encode(SqlTraceEvent.BytesToString((byte[])this[i])));
						}
						else if (this[i].GetType() == "System.String".GetType())
						{
							stringBuilder.Append(SqlTraceEvent.Encode((string)this[i]));
						}
						else
						{
							stringBuilder.Append(this[i]);
						}
						stringBuilder.Append("\"/>\r\n");
					}
				}
				stringBuilder.Append("<Depth value=\"");
				stringBuilder.Append(this.depth);
				stringBuilder.Append("\"/>\r\n");
				return stringBuilder.ToString();
			}
			return "";
		}

		// Token: 0x06010B08 RID: 68360 RVA: 0x006671B4 File Offset: 0x006653B4
		internal static string Encode(string input)
		{
			if (input == null)
			{
				return "";
			}
			return input.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t")
				.Replace("&", "&amp;")
				.Replace("<", "&lt;")
				.Replace(">", "&gt;")
				.Replace("\"", "&quot;")
				.Replace("'", "&#39;")
				.Replace("    ", " ");
		}

		// Token: 0x06010B09 RID: 68361 RVA: 0x00667254 File Offset: 0x00665454
		internal static string EncodeEx(string input)
		{
			if (input == null)
			{
				return "";
			}
			return input.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;")
				.Replace("\"", "&quot;")
				.Replace("'", "&#39;");
		}

		// Token: 0x06010B0A RID: 68362 RVA: 0x006672B8 File Offset: 0x006654B8
		internal string GetTreeStub()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.depth; i++)
			{
				stringBuilder.Append("    ");
			}
			stringBuilder.Append(string.Concat(new object[] { this.spid, ".", this.Type, "->" }));
			switch (this.Type)
			{
			case SqlTraceEvents.ScanStarted:
				stringBuilder.Append(string.Concat(new object[]
				{
					this.spid,
					",",
					this.GetStringFromMode(),
					",",
					this.applicationName,
					",",
					this.databaseID,
					",",
					this.reads,
					",",
					this.indexID,
					",",
					this.objectID
				}));
				break;
			case SqlTraceEvents.ScanStopped:
				stringBuilder.Append(string.Concat(new object[]
				{
					this.spid,
					",",
					this.GetStringFromMode(),
					",",
					this.applicationName,
					",",
					this.databaseID,
					",",
					this.reads,
					",",
					this.indexID,
					",",
					this.objectID
				}));
				break;
			default:
				if (this.textData != null)
				{
					stringBuilder.Append(this.textData.Substring(0, (this.textData.Length > 400) ? 400 : this.textData.Length).Replace("\n", "\\n").Replace("\r", "\\r")
						.Replace("\t", "\\t")
						.Replace("    ", " "));
				}
				break;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06010B0B RID: 68363 RVA: 0x00667530 File Offset: 0x00665730
		public static SqlTraceEvents EventTypeFromName(string eventName)
		{
			string text;
			switch (text = eventName.ToLower())
			{
			case "nonevent":
				return SqlTraceEvents.NonEvent;
			case "rpccompleted":
				return SqlTraceEvents.RPCCompleted;
			case "rpcstarting":
				return SqlTraceEvents.RPCStarting;
			case "sqlbatchcompleted":
				return SqlTraceEvents.SqlBatchCompleted;
			case "sqlbatchstarting":
				return SqlTraceEvents.SqlBatchStarting;
			case "login":
				return SqlTraceEvents.Login;
			case "logout":
				return SqlTraceEvents.Logout;
			case "attention":
				return SqlTraceEvents.Attention;
			case "existingconnection":
				return SqlTraceEvents.ExistingConnection;
			case "servicecontrol":
				return SqlTraceEvents.ServiceControl;
			case "dtctransaction":
				return SqlTraceEvents.DTCTransaction;
			case "loginfailed":
				return SqlTraceEvents.LoginFailed;
			case "eventlog":
				return SqlTraceEvents.EventLog;
			case "errorlog":
				return SqlTraceEvents.ErrorLog;
			case "lockreleased":
				return SqlTraceEvents.LockReleased;
			case "lockacquired":
				return SqlTraceEvents.LockAcquired;
			case "deadlock":
			case "deadlocks":
			case "lockdeadlock":
				return SqlTraceEvents.LockDeadlock;
			case "lockcancel":
				return SqlTraceEvents.LockCancel;
			case "locktimeout":
				return SqlTraceEvents.LockTimeout;
			case "dopevent":
				return SqlTraceEvents.DOPEvent;
			case "exception":
				return SqlTraceEvents.Exception;
			case "spcachemiss":
				return SqlTraceEvents.SPCacheMiss;
			case "spcacheinsert":
				return SqlTraceEvents.SPCacheInsert;
			case "spcacheremove":
				return SqlTraceEvents.SPCacheRemove;
			case "sprecompile":
				return SqlTraceEvents.SPRecompile;
			case "spcachehit":
				return SqlTraceEvents.SPCacheHit;
			case "spexeccontexthit":
				return SqlTraceEvents.SPExecContextHit;
			case "sqlstmtstarting":
				return SqlTraceEvents.SqlStmtStarting;
			case "sqlstmtcompleted":
				return SqlTraceEvents.SqlStmtCompleted;
			case "spstarting":
				return SqlTraceEvents.SPStarting;
			case "spcompleted":
				return SqlTraceEvents.SPCompleted;
			case "spstmtstarting":
				return SqlTraceEvents.SPStmtStarting;
			case "spstmtcompleted":
				return SqlTraceEvents.SPStmtCompleted;
			case "objectcreated":
				return SqlTraceEvents.ObjectCreated;
			case "objectdeleted":
				return SqlTraceEvents.ObjectDeleted;
			case "sqltransaction":
				return SqlTraceEvents.SqlTransaction;
			case "scanstarted":
				return SqlTraceEvents.ScanStarted;
			case "scanstopped":
				return SqlTraceEvents.ScanStopped;
			case "cursoropen":
				return SqlTraceEvents.CursorOpen;
			case "transactionlog":
				return SqlTraceEvents.TransactionLog;
			case "hashwarning":
				return SqlTraceEvents.HashWarning;
			case "autoupdatestats":
				return SqlTraceEvents.AutoUpdateStats;
			case "lockdeadlockchain":
				return SqlTraceEvents.LockDeadlockChain;
			case "lockescalation":
				return SqlTraceEvents.LockEscalation;
			case "oledberrors":
				return SqlTraceEvents.OleDBErrors;
			case "executionwarnings":
				return SqlTraceEvents.ExecutionWarnings;
			case "executionplan":
				return SqlTraceEvents.ExecutionPlan;
			case "sortwarnings":
				return SqlTraceEvents.SortWarnings;
			case "cursorprepare":
				return SqlTraceEvents.CursorPrepare;
			case "preparesql":
				return SqlTraceEvents.PrepareSql;
			case "execpreparedsql":
				return SqlTraceEvents.ExecPreparedSql;
			case "unpreparesql":
				return SqlTraceEvents.UnprepareSql;
			case "cursorexecute":
				return SqlTraceEvents.CursorExecute;
			case "cursorrecompile":
				return SqlTraceEvents.CursorRecompile;
			case "cursorimplicitconversion":
				return SqlTraceEvents.CursorImplicitConversion;
			case "cursorunprepare":
				return SqlTraceEvents.CursorUnprepare;
			case "cursorclose":
				return SqlTraceEvents.CursorClose;
			case "missingcolumnstatistics":
				return SqlTraceEvents.MissingColumnStatistics;
			case "missingjoinpredicate":
				return SqlTraceEvents.MissingJoinPredicate;
			case "servermemorychange":
				return SqlTraceEvents.ServerMemoryChange;
			case "user82":
				return SqlTraceEvents.User82;
			case "user83":
				return SqlTraceEvents.User83;
			case "user84":
				return SqlTraceEvents.User84;
			case "user85":
				return SqlTraceEvents.User85;
			case "user86":
				return SqlTraceEvents.User86;
			case "user87":
				return SqlTraceEvents.User87;
			case "user88":
				return SqlTraceEvents.User88;
			case "user89":
				return SqlTraceEvents.User89;
			case "user90":
				return SqlTraceEvents.User90;
			case "user91":
				return SqlTraceEvents.User91;
			case "datafileautogrow":
				return SqlTraceEvents.DataFileAutoGrow;
			case "logfileautogrow":
				return SqlTraceEvents.LogFileAutoGrow;
			case "datafileautoshrink":
				return SqlTraceEvents.DataFileAutoShrink;
			case "logfileautoshrink":
				return SqlTraceEvents.LogFileAutoShrink;
			case "showplantext":
				return SqlTraceEvents.ShowPlanText;
			case "showplanxml":
				return SqlTraceEvents.ShowPlanXML;
			case "showplanall":
				return SqlTraceEvents.ShowPlanAll;
			case "showplanstatistics":
				return SqlTraceEvents.ShowPlanStatistics;
			case "rpcoutputparameter":
				return SqlTraceEvents.RPCOutputParameter;
			case "auditstatementgdr":
				return SqlTraceEvents.AuditStatementGDR;
			case "auditobjectgdr":
				return SqlTraceEvents.AuditObjectGDR;
			case "auditadddroplogin":
				return SqlTraceEvents.AuditAddDropLogin;
			case "auditlogingdr":
				return SqlTraceEvents.AuditLoginGDR;
			case "auditloginchangeproperty":
				return SqlTraceEvents.AuditLoginChangeProperty;
			case "auditloginchangepassword":
				return SqlTraceEvents.AuditLoginChangePassword;
			case "auditaddlogintoserverrole":
				return SqlTraceEvents.AuditAddLoginToServerRole;
			case "auditadddbuser":
				return SqlTraceEvents.AuditAddDBUser;
			case "auditaddmembertodb":
				return SqlTraceEvents.AuditAddMemberToDB;
			case "auditadddroprole":
				return SqlTraceEvents.AuditAddDropRole;
			case "approlepasschange":
				return SqlTraceEvents.AppRolePassChange;
			case "auditstatementpermission":
				return SqlTraceEvents.AuditStatementPermission;
			case "auditobjectpermission":
				return SqlTraceEvents.AuditObjectPermission;
			case "auditbackuprestore":
				return SqlTraceEvents.AuditBackupRestore;
			case "auditdbcc":
				return SqlTraceEvents.AuditDBCC;
			case "auditchangeaudit":
				return SqlTraceEvents.AuditChangeAudit;
			case "auditobjectderivedpermission":
				return SqlTraceEvents.AuditObjectDerivedPermission;
			}
			throw new IndexOutOfRangeException("Invalid Event Name:" + eventName);
		}

		// Token: 0x06010B0C RID: 68364 RVA: 0x00667D2C File Offset: 0x00665F2C
		internal static SqlTraceColumns ColumnFromName(string columnName)
		{
			string text;
			switch (text = columnName.ToLower())
			{
			case "textdata":
				return SqlTraceColumns.TextData;
			case "binarydata":
				return SqlTraceColumns.BinaryData;
			case "databaseid":
				return SqlTraceColumns.DatabaseID;
			case "transactionid":
				return SqlTraceColumns.TransactionID;
			case "linenumber":
				return SqlTraceColumns.LineNumber;
			case "ntusername":
				return SqlTraceColumns.NTUserName;
			case "ntdomainname":
				return SqlTraceColumns.NTDomainName;
			case "clienthostname":
				return SqlTraceColumns.ClientHostName;
			case "hostname":
				return SqlTraceColumns.ClientHostName;
			case "clientprocessid":
				return SqlTraceColumns.ClientProcessID;
			case "applicationname":
				return SqlTraceColumns.ApplicationName;
			case "sqlsecurityloginname":
				return SqlTraceColumns.SqlSecurityLoginName;
			case "loginname":
				return SqlTraceColumns.SqlSecurityLoginName;
			case "spid":
				return SqlTraceColumns.SPID;
			case "duration":
				return SqlTraceColumns.Duration;
			case "starttime":
				return SqlTraceColumns.StartTime;
			case "endtime":
				return SqlTraceColumns.EndTime;
			case "reads":
				return SqlTraceColumns.Reads;
			case "writes":
				return SqlTraceColumns.Writes;
			case "cpu":
				return SqlTraceColumns.CPU;
			case "permissions":
				return SqlTraceColumns.Permissions;
			case "severity":
				return SqlTraceColumns.Severity;
			case "eventsubclass":
				return SqlTraceColumns.EventSubClass;
			case "objectid":
				return SqlTraceColumns.ObjectID;
			case "success":
				return SqlTraceColumns.Success;
			case "indexid":
				return SqlTraceColumns.IndexID;
			case "integerdata":
				return SqlTraceColumns.IntegerData;
			case "servername":
				return SqlTraceColumns.ServerName;
			case "eventclass":
				return SqlTraceColumns.EventClass;
			case "objecttype":
				return SqlTraceColumns.ObjectType;
			case "nestlevel":
				return SqlTraceColumns.NestLevel;
			case "state":
				return SqlTraceColumns.State;
			case "error":
				return SqlTraceColumns.Error;
			case "mode":
				return SqlTraceColumns.Mode;
			case "handle":
				return SqlTraceColumns.Handle;
			case "objectname":
				return SqlTraceColumns.ObjectName;
			case "databasename":
				return SqlTraceColumns.DatabaseName;
			case "filename":
				return SqlTraceColumns.Filename;
			case "objectowner":
				return SqlTraceColumns.ObjectOwner;
			case "ownername":
				return SqlTraceColumns.ObjectOwner;
			case "targetrolename":
				return SqlTraceColumns.TargetRoleName;
			case "targetusername":
				return SqlTraceColumns.TargetUserName;
			case "databaseusername":
				return SqlTraceColumns.DatabaseUserName;
			case "dbusername":
				return SqlTraceColumns.DatabaseUserName;
			case "loginsid":
				return SqlTraceColumns.LoginSID;
			case "targetloginname":
				return SqlTraceColumns.TargetLoginName;
			case "targetloginsid":
				return SqlTraceColumns.TargetLoginSID;
			case "columnpermissionsset":
				return SqlTraceColumns.ColumnPermissionsSet;
			case "columnpermissions":
				return SqlTraceColumns.ColumnPermissionsSet;
			case "type":
				return SqlTraceColumns.Type;
			}
			throw new IndexOutOfRangeException("Invalid Column Name:" + columnName);
		}

		// Token: 0x06010B0D RID: 68365 RVA: 0x00668168 File Offset: 0x00666368
		internal static string ReCaseColumnName(string columnName)
		{
			string text;
			switch (text = columnName.ToLower())
			{
			case "textdata":
				return "TextData";
			case "binarydata":
				return "BinaryData";
			case "databaseid":
				return "DatabaseID";
			case "transactionid":
				return "TransactionID";
			case "linenumber":
				return "LineNumber";
			case "ntusername":
				return "NTUserName";
			case "ntdomainname":
				return "NTDomainName";
			case "clienthostname":
				return "ClientHostName";
			case "hostname":
				return "ClientHostName ";
			case "clientprocessid":
				return "ClientProcessID";
			case "applicationname":
				return "ApplicationName";
			case "sqlsecurityloginname":
				return "SqlSecurityLoginName";
			case "loginname":
				return "SqlSecurityLoginName";
			case "spid":
				return "SPID";
			case "duration":
				return "Duration";
			case "starttime":
				return "StartTime";
			case "endtime":
				return "EndTime";
			case "reads":
				return "Reads";
			case "writes":
				return "Writes";
			case "cpu":
				return "CPU";
			case "permissions":
				return "Permissions";
			case "severity":
				return "Severity";
			case "eventsubclass":
				return "EventSubClass";
			case "objectid":
				return "ObjectID";
			case "success":
				return "Success ";
			case "indexid":
				return "IndexID";
			case "integerdata":
				return "IntegerData";
			case "servername":
				return "ServerName";
			case "eventclass":
				return "EventClass";
			case "objecttype":
				return "ObjectType";
			case "nestlevel":
				return "NestLevel";
			case "state":
				return "State";
			case "error":
				return "Error";
			case "mode":
				return "Mode";
			case "handle":
				return "Handle";
			case "objectname":
				return "ObjectName";
			case "databasename":
				return "DatabaseName";
			case "filename":
				return "Filename";
			case "objectowner":
				return "ObjectOwner";
			case "ownername":
				return "ObjectOwner";
			case "targetrolename":
				return "TargetRoleName";
			case "targetusername":
				return "TargetUserName";
			case "databaseusername":
				return "DatabaseUserName";
			case "dbusername":
				return "DatabaseUserName";
			case "loginsid":
				return "LoginSID";
			case "targetloginname":
				return "TargetLoginName";
			case "targetloginsid":
				return "TargetLoginSID";
			case "columnpermissionsset":
				return "ColumnPermissionsSet";
			case "columnpermissions":
				return "ColumnPermissionsSet";
			case "type":
				return "Type";
			}
			return columnName;
		}

		// Token: 0x06010B0E RID: 68366 RVA: 0x00668634 File Offset: 0x00666834
		internal static string GetStringFromLockType(int lockType)
		{
			switch (lockType)
			{
			case 2:
				return "DataBase";
			case 5:
				return "Table";
			case 6:
				return "Page";
			case 7:
				return "IndexKey";
			case 8:
				return "Extent";
			case 9:
				return "Row";
			case 10:
				return "Application";
			}
			return "Undefined Lock Type";
		}

		// Token: 0x06010B0F RID: 68367 RVA: 0x006686A0 File Offset: 0x006668A0
		internal static string GetStringFromLockType(byte[] lockType)
		{
			switch (lockType[1])
			{
			case 2:
				return "DataBase";
			case 5:
				return "Table";
			case 6:
				return "Page";
			case 7:
				return "IndexKey";
			case 8:
				return "Extent";
			case 9:
				return "Row";
			case 10:
				return "Application";
			}
			return "Undefined Lock Type";
		}

		// Token: 0x06010B10 RID: 68368 RVA: 0x00668710 File Offset: 0x00666910
		internal static string GetStringFromLockMode(int mode)
		{
			switch (mode)
			{
			case 2:
				return "Schema_Stability";
			case 3:
				return "Schema_Modification";
			case 4:
				return "Shared";
			case 5:
				return "Update";
			case 6:
				return "Exclusive";
			case 7:
				return "Intent_Shared";
			case 8:
				return "Intent_Update";
			case 9:
				return "Intent_Exclusive";
			case 11:
				return "Shared_With";
			case 13:
				return "Bulk_Update";
			case 14:
				return "RangeS-S";
			case 15:
				return "RangeS-U";
			case 16:
				return "RangeIn-Null";
			case 17:
				return "RangeIn-S";
			case 18:
				return "RangeIn-U";
			case 19:
				return "RangeIn-X";
			case 20:
				return "RangeX-S";
			case 21:
				return "RangeX-U";
			case 22:
				return "RangeX-X";
			}
			return string.Concat(mode);
		}

		// Token: 0x06010B11 RID: 68369 RVA: 0x006687FC File Offset: 0x006669FC
		internal static string GetStringFromScanMode(int mode)
		{
			string text = "";
			string[] array = new string[] { "Normal", "First", "Back", "Unordered", "No_data", "Reserved", "Exlatch", "Index_supplied", "Marker" };
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (((mode >> i) & 1) == 1)
				{
					stringBuilder.AppendFormat("{0}{1}", text, array[i]);
					text = "|";
				}
			}
			if (stringBuilder.ToString() == "")
			{
				return string.Concat(mode);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06010B12 RID: 68370 RVA: 0x006688CC File Offset: 0x00666ACC
		internal static string GetStringFromError(int error)
		{
			if (error <= 7009)
			{
				if (error <= 3301)
				{
					if (error <= 845)
					{
						if (error <= 701)
						{
							if (error <= 570)
							{
								switch (error)
								{
								case 1:
									return "Version date of last upgrade: 10/11/90.";
								case 2:
								case 3:
								case 4:
								case 5:
								case 6:
								case 7:
								case 8:
								case 9:
								case 10:
								case 11:
								case 12:
								case 13:
								case 14:
								case 15:
								case 16:
								case 17:
								case 18:
								case 19:
								case 20:
								case 22:
								case 23:
								case 24:
								case 25:
								case 26:
								case 27:
								case 28:
								case 29:
								case 30:
								case 31:
								case 32:
								case 33:
								case 34:
								case 35:
								case 36:
								case 37:
								case 38:
								case 39:
								case 40:
								case 41:
								case 42:
								case 43:
								case 44:
								case 45:
								case 46:
								case 47:
								case 48:
								case 49:
								case 50:
								case 51:
								case 52:
								case 53:
								case 54:
								case 55:
								case 56:
								case 57:
								case 58:
								case 59:
								case 60:
								case 61:
								case 62:
								case 63:
								case 64:
								case 65:
								case 66:
								case 67:
								case 68:
								case 69:
								case 70:
								case 71:
								case 72:
								case 73:
								case 74:
								case 75:
								case 76:
								case 77:
								case 78:
								case 79:
								case 80:
								case 81:
								case 82:
								case 83:
								case 84:
								case 85:
								case 86:
								case 87:
								case 88:
								case 89:
								case 90:
								case 91:
								case 92:
								case 93:
								case 94:
								case 95:
								case 96:
								case 97:
								case 98:
								case 99:
								case 100:
								case 101:
								case 115:
								case 126:
								case 127:
								case 152:
								case 158:
								case 162:
								case 175:
								case 176:
								case 184:
								case 187:
								case 190:
								case 200:
								case 215:
								case 216:
								case 218:
								case 219:
								case 222:
								case 225:
								case 227:
								case 228:
								case 239:
								case 240:
								case 246:
								case 247:
								case 249:
								case 250:
								case 252:
								case 253:
								case 254:
								case 255:
								case 258:
								case 265:
								case 269:
								case 274:
								case 275:
								case 276:
								case 277:
								case 289:
								case 290:
								case 297:
								case 300:
								case 302:
								case 304:
								case 305:
								case 309:
								case 310:
									break;
								case 21:
									return "Warning: Fatal error %d occurred at %S_DATE. Note the error and time, and contact your system administrator.";
								case 102:
									return "Incorrect syntax near '%.*ls'.";
								case 103:
									return "The %S_MSG that starts with '%.*ls' is too long. Maximum length is %d.";
								case 104:
									return "ORDER BY items must appear in the select list if the statement contains a UNION operator.";
								case 105:
									return "Unclosed quotation mark before the character string '%.*ls'.";
								case 106:
									return "Too many table names in the query. The maximum allowable is %d.";
								case 107:
									return "The column prefix '%.*ls' does not match with a table name or alias name used in the query.";
								case 108:
									return "The ORDER BY position number %ld is out of range of the number of items in the select list.";
								case 109:
									return "There are more columns in the INSERT statement than values specified in the VALUES clause. The number of values in the VALUES clause must match the number of columns specified in the INSERT statement.";
								case 110:
									return "There are fewer columns in the INSERT statement than values specified in the VALUES clause. The number of values in the VALUES clause must match the number of columns specified in the INSERT statement.";
								case 111:
									return "'%ls' must be the first statement in a query batch.";
								case 112:
									return "Variables are not allowed in the %ls statement.";
								case 113:
									return "Missing end comment mark '*/'.";
								case 114:
									return "Browse mode is invalid for a statement that assigns values to a variable.";
								case 116:
									return "Only one expression can be specified in the select list when the subquery is not introduced with EXISTS.";
								case 117:
									return "The %S_MSG name '%.*ls' contains more than the maximum number of prefixes. The maximum is %d.";
								case 118:
									return "Only members of the sysadmin role can specify the %ls option for the %ls statement.";
								case 119:
									return "Must pass parameter number %d and subsequent parameters as '@name = value'. After the form '@name = value' has been used, all subsequent parameters must be passed in the form '@name = value'.";
								case 120:
									return "The select list for the INSERT statement contains fewer items than the insert list. The number of SELECT values must match the number of INSERT columns.";
								case 121:
									return "The select list for the INSERT statement contains more items than the insert list. The number of SELECT values must match the number of INSERT columns.";
								case 122:
									return "The %ls option is allowed only with %ls syntax.";
								case 123:
									return "Batch/procedure exceeds maximum length of %d characters.";
								case 124:
									return "CREATE PROCEDURE contains no statements.";
								case 125:
									return "Case expressions may only be nested to level %d.";
								case 128:
									return "The name '%.*ls' is not permitted in this context. Only constants, expressions, or variables allowed here. Column names are not permitted.";
								case 129:
									return "Fillfactor %d is not a valid percentage; fillfactor must be between 1 and 100.";
								case 130:
									return "Cannot perform an aggregate function on an expression containing an aggregate or a subquery.";
								case 131:
									return "The size (%d) given to the %S_MSG '%.*ls' exceeds the maximum allowed for any data type (%d).";
								case 132:
									return "The label '%.*ls' has already been declared. Label names must be unique within a query batch or stored procedure.";
								case 133:
									return "A GOTO statement references the label '%.*ls' but the label has not been declared.";
								case 134:
									return "The variable name '%.*ls' has already been declared. Variable names must be unique within a query batch or stored procedure.";
								case 135:
									return "Cannot use a BREAK statement outside the scope of a WHILE statement.";
								case 136:
									return "Cannot use a CONTINUE statement outside the scope of a WHILE statement.";
								case 137:
									return "Must declare the variable '%.*ls'.";
								case 138:
									return "Correlation clause in a subquery not permitted.";
								case 139:
									return "Cannot assign a default value to a local variable.";
								case 140:
									return "Can only use IF UPDATE within a CREATE TRIGGER statement.";
								case 141:
									return "A SELECT statement that assigns a value to a variable must not be combined with data-retrieval operations.";
								case 142:
									return "Incorrect syntax for definition of the '%ls' constraint.";
								case 143:
									return "A COMPUTE BY item was not found in the order by list. All expressions in the compute by list must also be present in the order by list.";
								case 144:
									return "Cannot use an aggregate or a subquery in an expression used for the group by list of a GROUP BY clause.";
								case 145:
									return "ORDER BY items must appear in the select list if SELECT DISTINCT is specified.";
								case 146:
									return "Could not allocate ancillary table for a subquery. Maximum number of tables in a query (%d) exceeded.";
								case 147:
									return "An aggregate may not appear in the WHERE clause unless it is in a subquery contained in a HAVING clause or a select list, and the column being aggregated is an outer reference.";
								case 148:
									return "Incorrect time syntax in time string '%.*ls' used with WAITFOR.";
								case 149:
									return "Time value '%.*ls' used with WAITFOR is not a valid value. Check date/time syntax.";
								case 150:
									return "Both terms of an outer join must contain columns.";
								case 151:
									return "'%.*ls' is an invalid money value.";
								case 153:
									return "Invalid usage of the option %.*ls in the %ls statement.";
								case 154:
									return "%S_MSG is not allowed in %S_MSG.";
								case 155:
									return "'%.*ls' is not a recognized %ls option.";
								case 156:
									return "Incorrect syntax near the keyword '%.*ls'.";
								case 157:
									return "An aggregate may not appear in the set list of an UPDATE statement.";
								case 159:
									return "For DROP INDEX, you must give both the table and the index name, in the form tablename.indexname.";
								case 160:
									return "Rule does not contain a variable.";
								case 161:
									return "Rule contains more than one variable.";
								case 163:
									return "The compute by list does not match the order by list.";
								case 164:
									return "GROUP BY expressions must refer to column names that appear in the select list.";
								case 165:
									return "Privilege %ls may not be granted or revoked.";
								case 166:
									return "'%ls' does not allow specifying the database name as a prefix to the object name.";
								case 167:
									return "Cannot create a trigger on a temporary object.";
								case 168:
									return "The %S_MSG '%.*ls' is out of the range of computer representation (%d bytes).";
								case 169:
									return "A column has been specified more than once in the order by list. Columns in the order by list must be unique.";
								case 170:
									return "Line %d: Incorrect syntax near '%.*ls'.";
								case 171:
									return "Cannot use SELECT INTO in browse mode.";
								case 172:
									return "Cannot use HOLDLOCK in browse mode.";
								case 173:
									return "The definition for column '%.*ls' must include a data type.";
								case 174:
									return "The %ls function requires %d arguments.";
								case 177:
									return "The IDENTITY function can only be used when the SELECT statement has an INTO clause.";
								case 178:
									return "A RETURN statement with a return value cannot be used in this context.";
								case 179:
									return "Cannot use the OUTPUT option when passing a constant to a stored procedure.";
								case 180:
									return "There are too many parameters in this %ls statement. The maximum number is %d.";
								case 181:
									return "Cannot use the OUTPUT option in a DECLARE statement.";
								case 182:
									return "Table and column names must be supplied for the READTEXT or WRITETEXT utility.";
								case 183:
									return "The scale (%d) for column '%.*ls' must be within the range %d to %d.";
								case 185:
									return "Data stream is invalid for WRITETEXT statement in bulk form.";
								case 186:
									return "Data stream missing from WRITETEXT statement.";
								case 188:
									return "Cannot specify a log device in a CREATE DATABASE statement without also specifying at least one non-log device.";
								case 189:
									return "The %ls function requires %d to %d arguments.";
								case 191:
									return "Some part of your SQL statement is nested too deeply. Rewrite the query or break it up into smaller queries.";
								case 192:
									return "The scale must be less than or equal to the precision.";
								case 193:
									return "The object or column name starting with '%.*ls' is too long. The maximum length is %d characters.";
								case 194:
									return "A SELECT INTO statement cannot contain a SELECT statement that assigns values to a variable.";
								case 195:
									return "'%.*ls' is not a recognized %S_MSG.";
								case 196:
									return "SELECT INTO must be the first query in an SQL statement containing a UNION operator.";
								case 197:
									return "EXECUTE cannot be used as a source when inserting into a table variable.";
								case 198:
									return "Browse mode is invalid for statements containing a UNION operator.";
								case 199:
									return "An INSERT statement cannot contain a SELECT statement that assigns values to a variable.";
								case 201:
									return "Procedure '%.*ls' expects parameter '%.*ls', which was not supplied.";
								case 202:
									return "Invalid type '%s' for WAITFOR. Supported data types are CHAR/VARCHAR, NCHAR/NVARCHAR, and DATETIME. WAITFOR DELAY supports the INT and SMALLINT data types.";
								case 203:
									return "The name '%.*ls' is not a valid identifier.";
								case 204:
									return "Normalization error in node %ls.";
								case 205:
									return "All queries in an SQL statement containing a UNION operator must have an equal number of expressions in their target lists.";
								case 206:
									return "Operand type clash: %ls is incompatible with %ls";
								case 207:
									return "Invalid column name '%.*ls'.";
								case 208:
									return "Invalid object name '%.*ls'.";
								case 209:
									return "Ambiguous column name '%.*ls'.";
								case 210:
									return "Syntax error converting datetime from binary/varbinary string.";
								case 211:
									return "Possible schema corruption. Run DBCC CHECKCATALOG.";
								case 212:
									return "Expression result length exceeds the maximum. %d max, %d found.";
								case 213:
									return "Insert Error: Column name or number of supplied values does not match table definition.";
								case 214:
									return "Procedure expects parameter '%ls' of type '%ls'.";
								case 217:
									return "Maximum stored procedure, function, trigger, or view nesting level exceeded (limit %d).";
								case 220:
									return "Arithmetic overflow error for data type %ls, value = %ld.";
								case 221:
									return "FIPS Warning: Implicit conversion from %ls to %ls.";
								case 223:
									return "Object ID %ld specified as a default for table ID %ld, column ID %d is missing or not of type default.";
								case 224:
									return "Object ID %ld specified as a rule for table ID %ld, column ID %d is missing or not of type default.";
								case 226:
									return "%ls statement not allowed within multi-statement transaction.";
								case 229:
									return "%ls permission denied on object '%.*ls', database '%.*ls', owner '%.*ls'.";
								case 230:
									return "%ls permission denied on column '%.*ls' of object '%.*ls', database '%.*ls', owner '%.*ls'.";
								case 231:
									return "No such default. ID = %ld, database ID = %d.";
								case 232:
									return "Arithmetic overflow error for type %ls, value = %f.";
								case 233:
									return "The column '%.*ls' in table '%.*ls' cannot be null.";
								case 234:
									return "There is insufficient result space to convert a money value to %ls.";
								case 235:
									return "Cannot convert a char value to money. The char value has incorrect syntax.";
								case 236:
									return "The conversion from char data type to money resulted in a money overflow error.";
								case 237:
									return "There is insufficient result space to convert a money value to %ls.";
								case 238:
									return "There is insufficient result space to convert the %ls value (= %d) to the money data type.";
								case 241:
									return "Syntax error converting datetime from character string.";
								case 242:
									return "The conversion of a char data type to a datetime data type resulted in an out-of-range datetime value.";
								case 243:
									return "Type %.*ls is not a defined system type.";
								case 244:
									return "The conversion of the %ls value '%.*ls' overflowed an %hs column. Use a larger integer column.";
								case 245:
									return "Syntax error converting the %ls value '%.*ls' to a column of data type %ls.";
								case 248:
									return "The conversion of the %ls value '%.*ls' overflowed an int column. Maximum integer value exceeded.";
								case 251:
									return "Could not allocate ancillary table for query optimization. Maximum number of tables in a query (%d) exceeded.";
								case 256:
									return "The data type %ls is invalid for the %ls function. Allowed types are: char/varchar, nchar/nvarchar, and binary/varbinary.";
								case 257:
									return "Implicit conversion from data type %ls to %ls is not allowed. Use the CONVERT function to run this query.";
								case 259:
									return "Ad hoc updates to system catalogs are not enabled. The system administrator must reconfigure SQL Server to allow this.";
								case 260:
									return "Disallowed implicit conversion from data type %ls to data type %ls, table '%.*ls', column '%.*ls'. Use the CONVERT function to run this query.";
								case 261:
									return "'%.*ls' is not a recognized function.";
								case 262:
									return "%ls permission denied in database '%.*ls'.";
								case 263:
									return "Must specify table to select from.";
								case 264:
									return "Column name '%.*ls' appears more than once in the result column list.";
								case 266:
									return "Transaction count after EXECUTE indicates that a COMMIT or ROLLBACK TRANSACTION statement is missing. Previous count = %ld, current count = %ld.";
								case 267:
									return "Object '%.*ls' cannot be found.";
								case 268:
									return "Cannot run SELECT INTO in this database. The database owner must run sp_dboption to enable this option.";
								case 270:
									return "Object '%.*ls' cannot be modified.";
								case 271:
									return "Column '%.*ls' cannot be modified because it is a computed column.";
								case 272:
									return "Cannot update a timestamp column.";
								case 273:
									return "Cannot insert a non-null value into a timestamp column. Use INSERT with a column list or with a default of NULL for the timestamp column.";
								case 278:
									return "The text, ntext, and image data types cannot be used in a GROUP BY clause.";
								case 279:
									return "The text, ntext, and image data types are invalid in this subquery or aggregate expression.";
								case 280:
									return "Only text, ntext, and image columns are valid with the TEXTPTR function.";
								case 281:
									return "%d is not a valid style number when converting from %ls to a character string.";
								case 282:
									return "The '%.*ls' procedure attempted to return a status of NULL, which is not allowed. A status of 0 will be returned instead.";
								case 283:
									return "READTEXT cannot be used on inserted or deleted tables within an INSTEAD OF trigger.";
								case 284:
									return "Rules cannot be bound to text, ntext, or image data types.";
								case 285:
									return "The READTEXT, WRITETEXT, and UPDATETEXT statements cannot be used with views or functions.";
								case 286:
									return "The logical tables INSERTED and DELETED cannot be updated.";
								case 287:
									return "The %ls statement is not allowed within a trigger.";
								case 288:
									return "The PATINDEX function operates on char, nchar, varchar, nvarchar, text, and ntext data types only.";
								case 291:
									return "CAST or CONVERT: invalid attributes specified for type '%.*ls'";
								case 292:
									return "There is insufficient result space to convert a smallmoney value to %ls.";
								case 293:
									return "Cannot convert char value to smallmoney. The char value has incorrect syntax.";
								case 294:
									return "The conversion from char data type to smallmoney data type resulted in a smallmoney overflow error.";
								case 295:
									return "Syntax error converting character string to smalldatetime data type.";
								case 296:
									return "The conversion of char data type to smalldatetime data type resulted in an out-of-range smalldatetime value.";
								case 298:
									return "The conversion from datetime data type to smalldatetime data type resulted in a smalldatetime overflow error.";
								case 299:
									return "The DATEADD function was called with bad type %ls.";
								case 301:
									return "Query contains an outer-join request that is not permitted.";
								case 303:
									return "The table '%.*ls' is an inner member of an outer-join clause. This is not allowed if the table also participates in a regular join clause.";
								case 306:
									return "The text, ntext, and image data types cannot be compared or sorted, except when using IS NULL or LIKE operator.";
								case 307:
									return "Index ID %d on table '%.*ls' (specified in the FROM clause) does not exist.";
								case 308:
									return "Index '%.*ls' on table '%.*ls' (specified in the FROM clause) does not exist.";
								case 311:
									return "Cannot use text, ntext, or image columns in the 'inserted' and 'deleted' tables.";
								case 312:
									return "Cannot reference text, ntext, or image columns in a filter stored procedure.";
								case 313:
									return "An insufficient number of arguments were supplied for the procedure or function %.*ls.";
								case 314:
									return "Cannot use GROUP BY ALL with the special tables INSERTED or DELETED.";
								default:
									switch (error)
									{
									case 401:
										return "Unimplemented statement or expression %ls.";
									case 402:
									case 404:
									case 405:
									case 406:
									case 407:
									case 408:
									case 412:
									case 413:
									case 414:
									case 415:
									case 416:
									case 417:
									case 418:
									case 419:
									case 421:
									case 422:
									case 423:
									case 424:
									case 432:
									case 434:
									case 435:
									case 440:
									case 442:
									case 454:
										break;
									case 403:
										return "Invalid operator for data type. Operator equals %ls, type equals %ls.";
									case 409:
										return "The %ls operation cannot take a %ls data type as an argument.";
									case 410:
										return "COMPUTE clause #%d 'BY' expression #%d is not in the order by list.";
									case 411:
										return "COMPUTE clause #%d, aggregate expression #%d is not in the select list.";
									case 420:
										return "The text, ntext, and image data types cannot be used in an ORDER BY clause.";
									case 425:
										return "Data type %ls of receiving variable is not equal to the data type %ls of column '%.*ls'.";
									case 426:
										return "The length %d of the receiving variable is less than the length %d of the column '%.*ls'.";
									case 427:
										return "Could not load sysprocedures entries for constraint ID %d in database ID %d.";
									case 428:
										return "Could not find row in sysconstraints for constraint ID %d in database ID %d.";
									case 429:
										return "Could not find new constraint ID %d in sysconstraints, database ID %d, at compile time.";
									case 430:
										return "Could not resolve table name for object ID %d, database ID %d, when compiling foreign key.";
									case 431:
										return "Could not bind foreign key constraint. Too many tables involved in the query.";
									case 433:
										return "Could not find CHECK constraint for '%.*ls', although the table is flagged as having one.";
									case 436:
										return "Could not open referenced table ID %d in database ID %d.";
									case 437:
										return "Could not resolve the referenced column name in table ID %d.";
									case 438:
										return "Could not resolve the referencing column name in table ID %d.";
									case 439:
										return "Could not find FOREIGN KEY constraints for table '%.*ls' in database ID %d although the table is flagged as having them.";
									case 441:
										return "Cannot use the '%ls' function on a remote data source.";
									case 443:
										return "Invalid use of '%s' within a function.";
									case 444:
										return "Select statements included within a function cannot return data to a client.";
									case 445:
										return "COLLATE clause cannot be used on expressions containing a COLLATE clause.";
									case 446:
										return "Cannot resolve collation conflict for %ls operation.";
									case 447:
										return "Expression type %ls is invalid for COLLATE clause.";
									case 448:
										return "Invalid collation '%.*ls'.";
									case 449:
										return "Collation conflict caused by collate clauses with different collation '%.*ls' and '%.*ls'.";
									case 450:
										return "Code page translations are not supported for the text data type. From: %d To: %d.";
									case 451:
										return "Cannot resolve collation conflict for column %d in %ls statement.";
									case 452:
										return "COLLATE clause cannot be used on user-defined data types.";
									case 453:
										return "Collation '%.*ls' is supported on Unicode data types only and cannot be set at the database or server level.";
									case 455:
										return "The last statement included within a function must be a return statement.";
									case 456:
										return "Implicit conversion of %ls value to %ls cannot be performed because the resulting collation is unresolved due to collation conflict.";
									case 457:
										return "Implicit conversion of %ls value to %ls cannot be performed because the collation of the value is unresolved due to a collation conflict.";
									default:
										switch (error)
										{
										case 502:
											return "The SQL Debugging Interface (SDI) requires that SQL Server, when started as a service, must not log on as System Account. Reset to log on as user account using Control Panel.";
										case 503:
											return "Unable to send symbol information to debugger on %ls for connection %d. Debugging disabled.";
										case 504:
											return "Unable to connect to debugger on %ls (Error = 0x%08x). Ensure that client-side components, such as SQLDBREG.EXE, are installed and registered on %.*ls. Debugging disabled for connection %d.";
										case 505:
											return "Current user account was invoked with SETUSER. Changing databases is not allowed.";
										case 506:
											return "Invalid escape character '%.*ls' was specified in a LIKE predicate.";
										case 507:
											return "Invalid argument for SET ROWCOUNT. Must be a non-null non-negative integer.";
										case 508:
											return "Unable to connect to debugger on %ls (Error = 0x%08x). Ensure that client-side components, such as SQLLE.DLL, are installed and registered on %.*ls. Debugging disabled for connection %d.";
										case 509:
											return "User name '%.*ls' not found.";
										case 510:
											return "Cannot create a worktable row larger than allowable maximum. Resubmit your query with the ROBUST PLAN hint.";
										case 511:
											return "Cannot create a row of size %d which is greater than the allowable maximum of %d.";
										case 512:
											return "Subquery returned more than 1 value. This is not permitted when the subquery follows =, !=, <, <= , >, >= or when the subquery is used as an expression.";
										case 513:
											return "A column insert or update conflicts with a rule imposed by a previous CREATE RULE statement. The statement was terminated. The conflict occurred in database '%.*ls', table '%.*ls', column '%.*ls'.";
										case 514:
											return "Unable to communicate with debugger on %ls (Error = 0x%08x). Debugging disabled for connection %d.";
										case 515:
											return "Cannot insert the value NULL into column '%.*ls', table '%.*ls'; column does not allow nulls. %ls fails.";
										case 516:
											return "Attempt to initialize OLE library failed. Check for correct versions of OLE DLLs on this machine.";
										case 517:
											return "Adding a value to a '%ls' column caused overflow.";
										case 518:
											return "Cannot convert data type %ls to %ls.";
										case 520:
											return "SQL Server no longer supports version %d of the SQL Debugging Interface (SDI).";
										case 528:
											return "System error detected during attempt to use the 'upsleep' system function.";
										case 529:
											return "Explicit conversion from data type %ls to %ls is not allowed.";
										case 532:
											return "The timestamp (changed to %S_TS) shows that the row has been updated by another user.";
										case 535:
											return "Difference of two datetime columns caused overflow at runtime.";
										case 536:
											return "Invalid length parameter passed to the substring function.";
										case 538:
											return "Cannot find '%.*ls'. This language may have been dropped. Contact your system administrator.";
										case 542:
											return "An invalid datetime value was encountered. Value exceeds the year 9999.";
										case 544:
											return "Cannot insert explicit value for identity column in table '%.*ls' when IDENTITY_INSERT is set to OFF.";
										case 545:
											return "Explicit value must be specified for identity column in table '%.*ls' when IDENTITY_INSERT is set to ON.";
										case 547:
											return "%ls statement conflicted with %ls %ls constraint '%.*ls'. The conflict occurred in database '%.*ls', table '%.*ls'%ls%.*ls%ls.";
										case 548:
											return "The identity range managed by replication is full and must be updated by a replication agent. The %ls conflict occurred in database '%.*ls', table '%.*ls'%ls%.*ls%ls. Sp_adjustpublisheridentityrange can be called to get a new identity range.";
										case 550:
											return "The attempted insert or update failed because the target view either specifies WITH CHECK OPTION or spans a view that specifies WITH CHECK OPTION and one or more rows resulting from the operation did not qualify under the CHECK OPTION constraint.";
										case 551:
											return "The checksum has changed to %d. This shows that the row has been updated by another user.";
										case 552:
											return "CryptoAPI function '%ls' failed. Error 0x%x: %ls";
										case 555:
											return "User-defined functions are not yet enabled.";
										case 556:
											return "INSERT EXEC failed because the stored procedure altered the schema of the target table.";
										case 557:
											return "Only functions and extended stored procedures can be executed from within a function.";
										case 558:
											return "Remote function calls are not allowed within a function.";
										case 561:
											return "Failed to access file '%.*ls'";
										case 562:
											return "Failed to access file '%.*ls'. Files can be accessed only through shares";
										case 563:
											return "The transaction for the INSERT EXEC statement has been rolled back. The INSERT EXEC operation will be terminated.";
										case 564:
											return "Attempted to create a record with a fixed length of '%d'. Maximum allowable fixed length is '%d'.";
										case 565:
											return "The server encountered a stack overflow during compile time.";
										case 566:
											return "Error writing audit trace.  SQL Server is shutting down.";
										case 567:
											return "File '%.*ls' either does not exist or is not a recognizable trace file. Or there was an error opening the file.";
										case 568:
											return "Server encountered an error '%.*ls'.";
										case 569:
											return "The handle passed to fn_get_sql was invalid.";
										case 570:
											return "INSTEAD OF triggers do not support direct recursion. Trigger execution failed.";
										}
										break;
									}
									break;
								}
							}
							else if (error <= 655)
							{
								switch (error)
								{
								case 601:
									return "Could not continue scan with NOLOCK due to data movement.";
								case 602:
									return "Could not find row in sysindexes for database ID %d, object ID %ld, index ID %d. Run DBCC CHECKTABLE on sysindexes.";
								case 603:
								case 606:
								case 608:
								case 609:
								case 610:
								case 611:
								case 612:
								case 613:
								case 614:
								case 616:
								case 619:
								case 620:
								case 621:
									break;
								case 604:
									return "Could not find row in sysobjects for object ID %ld in database '%.*ls'. Run DBCC CHECKTABLE on sysobjects.";
								case 605:
									return "Attempt to fetch logical page %S_PGID in database '%.*ls' belongs to object '%.*ls', not to object '%.*ls'.";
								case 607:
									return "Insufficient room was allocated for search arguments in the session descriptor for object '%.*ls'. Only %d search arguments were anticipated.";
								case 615:
									return "Could not find database table ID %d, name '%.*ls'.";
								case 617:
									return "Descriptor for object ID %ld in database ID %d not found in the hash table during attempt to unhash it.";
								case 618:
									return "A varno of %d was passed to the opentable system function. The largest valid value is %d.";
								case 622:
									return "Filegroup '%.*ls' has no files assigned to it. Tables, indexes, and text, ntext, and image columns cannot be populated on this filegroup until a file is added.";
								case 623:
									return "Could not retrieve row from page by RID because logical page %S_PGID is not a data page. %S_RID. %S_PAGE.";
								case 624:
									return "Could not retrieve row from page by RID because the requested RID has a higher number than the last RID on the page. %S_RID.%S_PAGE, DBID %d.";
								case 625:
									return "Cannot retrieve row from page %S_PGID by RID because the slotid (%d) is not valid.";
								case 626:
									return "Cannot use ROLLBACK with a savepoint within a distributed transaction.";
								case 627:
									return "Cannot use SAVE TRANSACTION within a distributed transaction.";
								case 628:
									return "Cannot issue SAVE TRANSACTION when there is no active transaction.";
								default:
									switch (error)
									{
									case 635:
										return "Process %d tried to remove DES resource lock %S_DES, which it does not hold.";
									case 637:
										return "Index shrink program returned invalid status of 0.";
									case 639:
										return "Could not fetch logical page %S_PGID, database ID %d. The page is not currently allocated.";
									case 644:
										return "Could not find the index entry for RID '%.*hs' in index page %S_PGID, index ID %d, database '%.*ls'.";
									case 649:
										return "Could not find the clustered index entry for page %S_PGID, object ID %ld, status 0x%x. Index page %S_PGID, in database '%.*ls', was searched for this entry.";
									case 650:
										return "You can only specify the READPAST lock in the READ COMMITTED or REPEATABLE READ isolation levels.";
									case 651:
										return "Cannot use %hs granularity hint on table '%.*ls' because locking at the specified granularity is inhibited.";
									case 652:
										return "Index ID %d for table '%.*ls' resides on a read-only filegroup which cannot be modified.";
									case 653:
										return "Two buffers are conflicting for the same keep slot in table '%.*ls'.";
									case 654:
										return "No slots are free to keep buffers for table '%.*ls'.";
									case 655:
										return "Expected to find buffer in keep slot for table '%.*ls'.";
									}
									break;
								}
							}
							else
							{
								switch (error)
								{
								case 666:
									return "Maximum system-generated unique value for a duplicate group exceeded for table ID %d, index ID %d. Dropping and re-creating the index may fix the problem; otherwise use another clustering key.";
								case 667:
									return "Index %d for table '%.*ls' resides on offline filegroup that cannot be accessed.";
								default:
									if (error == 701)
									{
										return "There is insufficient system memory to run this query.";
									}
									break;
								}
							}
						}
						else if (error <= 809)
						{
							if (error == 708)
							{
								return "Warning: Due to low virtual memory, special reserved memory used %d times since startup. Increase virtual memory on server.";
							}
							switch (error)
							{
							case 802:
								return "No more buffers can be stolen.";
							case 803:
								break;
							case 804:
								return "Could not find buffer 0x%lx holding logical page %S_PGID in the SDES 0x%lx kept buffer pool for object '%.*ls'.";
							default:
								if (error == 809)
								{
									return "Buffer 0x%lx, allocation page %S_PGID, in database '%.*ls' is not in allocation buffer pool in PSS (process status structure). Contact Technical Support.";
								}
								break;
							}
						}
						else if (error <= 834)
						{
							switch (error)
							{
							case 813:
								return "Logical page %S_PGID in database ID %d is already hashed.";
							case 814:
							case 815:
							case 817:
							case 819:
							case 820:
								break;
							case 816:
								return "Process ID %d tried to remove a buffer resource lock %S_BUF that it does not hold in SDES %S_SDES. Contact Technical Support.";
							case 818:
								return "There is no room to hold the buffer resource lock %S_BUF in SDES %S_SDES. Contact Technical Support.";
							case 821:
								return "Could not unhash buffer at 0x%lx with a buffer page number of %S_PGID and database ID %d with HASHED status set. The buffer was not found. %S_PAGE.";
							case 822:
								return "Could not start I/O for request %S_BLKIOPTR.";
							case 823:
								return "I/O error %ls detected during %S_MSG at offset %#016I64x in file '%ls'.";
							default:
								if (error == 834)
								{
									return "The bufclean system function was called on dirty buffer (page %S_PGID, stat %#x/%#x, objid %#x, sstat%#x).";
								}
								break;
							}
						}
						else
						{
							if (error == 840)
							{
								return "Device '%.*ls' (physical name '%.*ls', virtual device number %d) is not available. Contact the system administrator for assistance.";
							}
							switch (error)
							{
							case 844:
								return "Time out occurred while waiting for buffer latch type %d, bp %#x, page %S_PGID, stat %#x, object ID %d:%d:%d, waittime %d. Continuing to wait.";
							case 845:
								return "Time-out occurred while waiting for buffer latch type %d for page %S_PGID, database ID %d.";
							}
						}
					}
					else if (error <= 1709)
					{
						if (error <= 1223)
						{
							switch (error)
							{
							case 901:
								return "Could not find descriptor for database ID %d, object ID %ld in hash table after hashing it.";
							case 902:
								return "To change the %ls, the database must be in state in which a checkpoint can be executed.";
							case 903:
								return "Could not find row in sysindexes for clustered index on system catalog %ld in database ID %d. This index should exist in all databases. Run DBCC CHECKTABLE on sysindexes in the database.";
							case 904:
							case 905:
							case 907:
							case 908:
							case 909:
							case 910:
							case 912:
							case 914:
							case 915:
							case 917:
							case 918:
							case 919:
							case 920:
							case 928:
							case 930:
							case 931:
							case 932:
							case 933:
							case 934:
							case 935:
							case 936:
							case 937:
							case 938:
							case 939:
							case 940:
							case 954:
							case 955:
							case 956:
							case 957:
							case 958:
							case 959:
							case 960:
							case 961:
							case 962:
							case 963:
							case 964:
							case 965:
							case 966:
							case 967:
							case 968:
							case 969:
							case 970:
							case 971:
							case 972:
							case 973:
							case 974:
							case 975:
							case 976:
							case 977:
							case 978:
							case 979:
							case 980:
							case 981:
							case 982:
							case 983:
							case 984:
							case 985:
							case 986:
							case 987:
							case 988:
							case 989:
							case 990:
							case 991:
							case 992:
							case 993:
							case 994:
							case 995:
							case 996:
							case 997:
							case 998:
							case 999:
							case 1000:
							case 1009:
							case 1017:
							case 1018:
							case 1026:
							case 1030:
							case 1034:
							case 1080:
							case 1081:
							case 1082:
							case 1083:
							case 1084:
							case 1085:
							case 1086:
							case 1087:
							case 1088:
							case 1089:
							case 1090:
							case 1091:
							case 1092:
							case 1093:
							case 1094:
							case 1095:
							case 1096:
							case 1097:
							case 1098:
							case 1099:
							case 1100:
							case 1104:
							case 1106:
							case 1107:
							case 1108:
								break;
							case 906:
								return "Could not locate row in sysobjects for system catalog '%.*ls' in database '%.*ls'. This system catalog should exist in all databases. Run DBCC CHECKTABLE on sysobjects in this database.";
							case 911:
								return "Could not locate entry in sysdatabases for database '%.*ls'. No entry found with that name. Make sure that the name is entered correctly.";
							case 913:
								return "Could not find database ID %d. Database may not be activated yet or may be in transition.";
							case 916:
								return "Server user '%.*ls' is not a valid user in database '%.*ls'.";
							case 921:
								return "Database '%.*ls' has not been recovered yet. Wait and try again.";
							case 922:
								return "Database '%.*ls' is being recovered. Waiting until recovery is finished.";
							case 923:
								return "Database '%.*ls' is in restricted mode. Only the database owner and members of the dbcreator and sysadmin roles can access it.";
							case 924:
								return "Database '%.*ls' is already open and can only have one user at a time.";
							case 925:
								return "Maximum number of databases used for each query has been exceeded. The maximum allowed is %d.";
							case 926:
								return "Database '%.*ls' cannot be opened. It has been marked SUSPECT by recovery. See the SQL Server errorlog for more information.";
							case 927:
								return "Database '%.*ls' cannot be opened. It is in the middle of a restore.";
							case 929:
								return "Attempting to close a database that is not already open. Contact Technical Support.";
							case 941:
								return "Cannot open database '%.*ls'. It has not been upgraded to the latest format.";
							case 942:
								return "Database '%.*ls' cannot be opened because it is offline.";
							case 943:
								return "Database '%.*ls' cannot be opened because its version (%d) is later than the current server version (%d).";
							case 944:
								return "Converting database '%.*ls' from version %d to the current version %d.";
							case 945:
								return "Database '%.*ls' cannot be opened due to inaccessible files or insufficient memory or disk space.  See the SQL Server errorlog for details.";
							case 946:
								return "Cannot open database '%.*ls' version %d. Upgrade the database to the latest version.";
							case 947:
								return "Error while closing database '%.*ls' cleanly.";
							case 948:
								return "Database '%.*ls' cannot be upgraded. Database is version %d and this server supports version %d.";
							case 949:
								return "tempdb is skipped. You cannot run a query that requires tempdb";
							case 950:
								return "Database '%.*ls' cannot be upgraded  - database has a version (%d) earlier  than SQL Server 7.0(%d).";
							case 951:
								return "Database '%.*ls' running the upgrade step from version %d to version %d.";
							case 952:
								return "Database '%.*ls' is in transition. Try the statement later.";
							case 953:
								return "Warning: Index '%ls' on '%ls' in database '%ls' may be corrupt because of expression evaluation changes in this release. Drop and re-create the index.";
							case 1001:
								return "Line %d: Length or precision specification %d is invalid.";
							case 1002:
								return "Line %d: Specified scale %d is invalid.";
							case 1003:
								return "Line %d: %ls clause allowed only for %ls.";
							case 1004:
								return "Invalid column prefix '%.*ls': No table name specified";
							case 1005:
								return "Line %d: Invalid procedure number (%d). Must be between 1 and 32767.";
							case 1006:
								return "CREATE TRIGGER contains no statements.";
							case 1007:
								return "The %S_MSG '%.*ls' is out of the range for numeric representation (maximum precision 38).";
							case 1008:
								return "The SELECT item identified by the ORDER BY number %d contains a variable as part of the expression identifying a column position. Variables are only allowed when ordering by an expression referencing a column name.";
							case 1010:
								return "Invalid escape character '%.*ls'.";
							case 1011:
								return "The correlation name '%.*ls' is specified multiple times in a FROM clause.";
							case 1012:
								return "The correlation name '%.*ls' has the same exposed name as table '%.*ls'.";
							case 1013:
								return "Tables or functions '%.*ls' and '%.*ls' have the same exposed names. Use correlation names to distinguish them.";
							case 1014:
								return "TOP clause contains an invalid value.";
							case 1015:
								return "An aggregate cannot appear in an ON clause unless it is in a subquery contained in a HAVING clause or select list, and the column being aggregated is an outer reference.";
							case 1016:
								return "Outer join operators cannot be specified in a query containing joined tables.";
							case 1019:
								return "Invalid column list after object name in GRANT/REVOKE statement.";
							case 1020:
								return "Column list cannot be specified for object-level permissions.";
							case 1021:
								return "FIPS Warning: Line %d has the non-ANSI statement '%ls'.";
							case 1022:
								return "FIPS Warning: Line %d has the non-ANSI clause '%ls'.";
							case 1023:
								return "Invalid parameter %d specified for %ls.";
							case 1024:
								return "FIPS Warning: Line %d has the non-ANSI function '%ls'.";
							case 1025:
								return "FIPS Warning: The length of identifier '%.*ls' exceeds 18.";
							case 1027:
								return "Too many expressions are specified in the GROUP BY clause. The maximum number is %d when either CUBE or ROLLUP is specified.";
							case 1028:
								return "The CUBE and ROLLUP options are not allowed in a GROUP BY ALL clause.";
							case 1029:
								return "Browse mode is invalid for subqueries and derived tables.";
							case 1031:
								return "Percent values must be between 0 and 100.";
							case 1032:
								return "Cannot use the column prefix '%.*ls'. This must match the object in the UPDATE clause '%.*ls'.";
							case 1033:
								return "The ORDER BY clause is invalid in views, inline functions, derived tables, and subqueries, unless TOP is also specified.";
							case 1035:
								return "Incorrect syntax near '%.*ls', expected '%.*ls'.";
							case 1036:
								return "File option %hs is required in this CREATE/ALTER DATABASE statement.";
							case 1037:
								return "The CASCADE, WITH GRANT or AS options cannot be specified with statement permissions.";
							case 1038:
								return "Cannot use empty object or column names. Use a single space if necessary.";
							case 1039:
								return "Option '%.*ls' is specified more than once.";
							case 1040:
								return "Mixing old and new syntax in CREATE/ALTER DATABASE statement is not allowed.";
							case 1041:
								return "Option %.*ls is not allowed for a LOG file.";
							case 1042:
								return "Conflicting %ls optimizer hints specified.";
							case 1043:
								return "'%hs' is not yet implemented.";
							case 1044:
								return "Cannot use an existing function name to specify a stored procedure name.";
							case 1045:
								return "Aggregates are not allowed in this context. Only scalar expressions are allowed.";
							case 1046:
								return "Subqueries are not allowed in this context. Only scalar expressions are allowed.";
							case 1047:
								return "Conflicting locking hints specified.";
							case 1048:
								return "Conflicting cursor options %ls and %ls.";
							case 1049:
								return "Mixing old and new syntax to specify cursor options is not allowed.";
							case 1050:
								return "This syntax is only allowed within the stored procedure sp_executesql.";
							case 1051:
								return "Cursor parameters in a stored procedure must be declared with OUTPUT and VARYING options, and they must be specified in the order CURSOR VARYING OUTPUT.";
							case 1052:
								return "Conflicting %ls options %ls and %ls.";
							case 1053:
								return "For DROP STATISTICS, you must give both the table and the column name in the form 'tablename.column'.";
							case 1054:
								return "Syntax '%ls' is not allowed in schema-bound objects.";
							case 1055:
								return "'%.*ls' is an invalid name because it contains a NULL character.";
							case 1056:
								return "The maximum number of elements in the select list is %d and you have supplied %d.";
							case 1057:
								return "The IDENTITY function cannot be used with a SELECT INTO statement containing a UNION operator.";
							case 1058:
								return "Cannot specify both READ_ONLY and FOR READ ONLY on a cursor declaration.";
							case 1059:
								return "Cannot set or reset the %ls option within a procedure.";
							case 1060:
								return "The number of rows in the TOP clause must be an integer.";
							case 1061:
								return "The text/ntext/image constants are not yet implemented.";
							case 1062:
								return "The TOP N WITH TIES clause is not allowed without a corresponding ORDER BY clause.";
							case 1063:
								return "A filegroup cannot be added using ALTER DATABASE ADD FILE. Use ALTER DATABASE ADD FILEGROUP.";
							case 1064:
								return "A filegroup cannot be used with log files.";
							case 1065:
								return "The NOLOCK, READUNCOMMITTED, and READPAST lock hints are only allowed in a SELECT statement.";
							case 1066:
								return "Warning. Line %d: The option '%ls' is obsolete and has no effect.";
							case 1067:
								return "The SET SHOWPLAN statements must be the only statements in the batch.";
							case 1068:
								return "Only one list of index hints per table is allowed.";
							case 1069:
								return "Index hints are only allowed in a FROM clause.";
							case 1070:
								return "CREATE INDEX option '%.*ls' is no longer supported.";
							case 1071:
								return "Cannot specify a JOIN algorithm with a remote JOIN.";
							case 1072:
								return "A REMOTE hint can only be specified with an INNER JOIN clause.";
							case 1073:
								return "'%.*ls' is not a recognized cursor option for cursor %.*ls.";
							case 1074:
								return "Creation of temporary functions is not allowed.";
							case 1075:
								return "RETURN statements in scalar valued functions must include an argument.";
							case 1076:
								return "Function '%s' requires at least %d argument(s).";
							case 1077:
								return "INSERT into an identity column not allowed on table variables.";
							case 1078:
								return "'%.*ls %.*ls' is not a recognized option.";
							case 1079:
								return "A variable cannot be used to specify a search condition in a fulltext predicate when accessed through a cursor.";
							case 1101:
								return "Could not allocate new page for database '%.*ls'. There are no more pages available in filegroup %.*ls. Space can be created by dropping objects, adding additional files, or allowing file growth.";
							case 1102:
								return "IAM page %S_PGID for object ID %ld is incorrect. The %S_MSG ID on page is %ld; should be %ld. The entry in sysindexes may be incorrect or the IAM page may contain an error.";
							case 1103:
								return "Allocation page %S_PGID in database '%.*ls' has different segment ID than that of the object which is being allocated to. Run DBCC CHECKALLOC.";
							case 1105:
								return "Could not allocate space for object '%.*ls' in database '%.*ls' because the '%.*ls' filegroup is full.";
							case 1109:
								return "Could not read allocation page %S_PGID because either the object ID (%ld) is not correct, or the page ID (%S_PGID) is not correct.";
							default:
								switch (error)
								{
								case 1201:
									return "The page_lock system function was called with a mode %d that is not permitted.";
								case 1202:
								case 1207:
								case 1208:
								case 1209:
								case 1210:
									break;
								case 1203:
									return "Process ID %d attempting to unlock unowned resource %.*ls.";
								case 1204:
									return "The SQL Server cannot obtain a LOCK resource at this time. Rerun your statement when there are fewer active users or ask the system administrator to check the SQL Server lock and memory configuration.";
								case 1205:
									return "Transaction (Process ID %d) was deadlocked on %.*ls resources with another process and has been chosen as the deadlock victim. Rerun the transaction.";
								case 1206:
									return "Transaction manager has canceled the distributed transaction.";
								case 1211:
									return "Process ID %d was chosen as the deadlock victim with P_BACKOUT bit set.";
								default:
									switch (error)
									{
									case 1220:
										return "No more lock classes available from transaction.";
									case 1221:
										return "Invalid lock class for release call.";
									case 1222:
										return "Lock request time out period exceeded.";
									case 1223:
										return "Attempting to release application lock '%.*ls' that is not currently held.";
									}
									break;
								}
								break;
							}
						}
						else if (error <= 1540)
						{
							if (error == 1229)
							{
								return "Process ID %d:%d owns resources that are blocking processes on Scheduler %d.";
							}
							switch (error)
							{
							case 1501:
								return "Sort failure.";
							case 1505:
								return "CREATE UNIQUE INDEX terminated because a duplicate key was found for index ID %d. Most significant primary key is '%S_KEY'.";
							case 1507:
								return "Warning: Deleted duplicate row. Primary key is '%S_KEY'.";
							case 1508:
								return "CREATE INDEX terminated because a duplicate row was found. Primary key is '%S_KEY'.";
							case 1509:
								return "Row compare failure.";
							case 1510:
								return "Sort failed. Out of space or locks in database '%.*ls'.";
							case 1511:
								return "Sort cannot be reconciled with transaction log.";
							case 1522:
								return "Sort failure. Prevented overwriting of allocation page in database '%.*ls' by terminating sort.";
							case 1523:
								return "Sort failure. Prevented incorrect extent deallocation by aborting sort.";
							case 1528:
								return "Character data comparison failure. An unrecognized Sort-Map-Element type (%d) was found in the server-wide default sort table at SMEL entry [%d].";
							case 1529:
								return "Character data comparison failure. A list of Sort-Map-Elements from the server-wide default sort table does not end properly. This list begins at SMEL entry [%d].";
							case 1530:
								return "CREATE INDEX with DROP_EXISTING was aborted because a row was out of order. Most significant offending primary key is '%S_KEY'. Explicitly drop and create the index instead.";
							case 1531:
								return "The SORTED_DATA_REORG option cannot be used for a nonclustered index if the keys are not unique within the table. CREATE INDEX was aborted because of duplicate keys. Primary key is '%S_KEY'.";
							case 1532:
								return "New sort run starting on page %S_PGID found extent not marked as shared.";
							case 1533:
								return "Cannot share extent %S_PGID among more than eight sort runs.";
							case 1534:
								return "Extent %S_PGID not found in shared extent directory.";
							case 1535:
								return "Cannot share extent %S_PGID with shared extent directory full.";
							case 1536:
								return "Cannot build a nonclustered index on a memory-only work table.";
							case 1537:
								return "Cannot suspend a sort not in row input phase.";
							case 1538:
								return "Cannot insert into a sort not in row input phase.";
							case 1540:
								return "Cannot sort a row of size %d, which is greater than the allowable maximum of %d.";
							}
						}
						else
						{
							if (error == 1619)
							{
								return "Could not open tempdb. Cannot continue.";
							}
							switch (error)
							{
							case 1701:
								return "Creation of table '%.*ls' failed because the row size would be %d, including internal overhead. This exceeds the maximum allowable table row size, %d.";
							case 1702:
								return "CREATE TABLE failed because column '%.*ls' in table '%.*ls' exceeds the maximum of %d columns.";
							case 1703:
								return "Could not allocate disk space for a work table in database '%.*ls'. You may be able to free up space by using BACKUP LOG, or you may want to extend the size of the database by using ALTER DATABASE.";
							case 1704:
								return "Only members of the sysadmin role can create the system table '%.*ls'.";
							case 1705:
								return "You must create system table '%.*ls' in the master database.";
							case 1706:
								return "System table '%.*ls' was not created, because ad hoc updates to system catalogs are not enabled.";
							case 1708:
								return "Warning: The table '%.*ls' has been created but its maximum row size (%d) exceeds the maximum number of bytes per row (%d). INSERT or UPDATE of a row in this table will fail if the resulting row length exceeds %d bytes.";
							case 1709:
								return "Cannot use TEXTIMAGE_ON when a table has no text, ntext, or image columns.";
							}
						}
					}
					else if (error <= 2114)
					{
						switch (error)
						{
						case 1750:
							return "Could not create constraint. See previous errors.";
						case 1751:
						case 1758:
						case 1761:
						case 1762:
						case 1764:
						case 1765:
						case 1771:
						case 1775:
						case 1782:
						case 1783:
						case 1790:
						case 1791:
						case 1792:
						case 1793:
						case 1794:
						case 1795:
						case 1796:
						case 1797:
						case 1798:
						case 1799:
						case 1800:
						case 1810:
						case 1815:
						case 1816:
						case 1817:
						case 1821:
						case 1822:
						case 1823:
						case 1824:
						case 1825:
						case 1831:
						case 1837:
						case 1838:
						case 1839:
						case 1840:
						case 1841:
						case 1842:
						case 1843:
						case 1844:
						case 1845:
						case 1846:
						case 1847:
						case 1848:
						case 1849:
						case 1850:
						case 1851:
						case 1852:
						case 1853:
						case 1854:
						case 1855:
						case 1856:
						case 1857:
						case 1858:
						case 1859:
						case 1860:
						case 1861:
						case 1862:
						case 1863:
						case 1864:
						case 1865:
						case 1866:
						case 1867:
						case 1868:
						case 1869:
						case 1870:
						case 1871:
						case 1872:
						case 1873:
						case 1874:
						case 1875:
						case 1876:
						case 1877:
						case 1878:
						case 1879:
						case 1880:
						case 1881:
						case 1882:
						case 1883:
						case 1884:
						case 1885:
						case 1886:
						case 1887:
						case 1888:
						case 1889:
						case 1890:
						case 1891:
						case 1892:
						case 1893:
						case 1894:
						case 1895:
						case 1896:
						case 1897:
						case 1898:
						case 1899:
						case 1900:
						case 1908:
						case 1912:
						case 1915:
						case 1917:
						case 1930:
							break;
						case 1752:
							return "Could not create DEFAULT for column '%.*ls' as it is not a valid column in the table '%.*ls'.";
						case 1753:
							return "Column '%.*ls.%.*ls' is not the same length as referencing column '%.*ls.%.*ls' in foreign key '%.*ls'.";
						case 1754:
							return "Defaults cannot be created on columns with an IDENTITY attribute. Table '%.*ls', column '%.*ls'.";
						case 1755:
							return "Defaults cannot be created on columns of data type timestamp. Table '%.*ls', column '%.*ls'.";
						case 1756:
							return "Skipping FOREIGN KEY constraint '%.*ls' definition for temporary table.";
						case 1757:
							return "Column '%.*ls.%.*ls' is not of same collation as referencing column '%.*ls.%.*ls' in foreign key '%.*ls'.";
						case 1759:
							return "Invalid column '%.*ls' is specified in a constraint or computed-column definition.";
						case 1760:
							return "Constraints of type %ls cannot be created on columns of type %ls.";
						case 1763:
							return "Cross-database foreign key references are not supported. Foreign key '%.*ls'.";
						case 1766:
							return "Foreign key references to temporary tables are not supported. Foreign key '%.*ls'.";
						case 1767:
							return "Foreign key '%.*ls' references invalid table '%.*ls'.";
						case 1768:
							return "Foreign key '%.*ls' references object '%.*ls' which is not a user table.";
						case 1769:
							return "Foreign key '%.*ls' references invalid column '%.*ls' in referencing table '%.*ls'.";
						case 1770:
							return "Foreign key '%.*ls' references invalid column '%.*ls' in referenced table '%.*ls'.";
						case 1772:
							return "Foreign key '%.*ls' defines an invalid relationship between a user table and system table.";
						case 1773:
							return "Foreign key '%.*ls' has implicit reference to object '%.*ls' which does not have a primary key defined on it.";
						case 1774:
							return "The number of columns in the referencing column list for foreign key '%.*ls' does not match those of the primary key in the referenced table '%.*ls'.";
						case 1776:
							return "There are no primary or candidate keys in the referenced table '%.*ls' that match the referencing column list in the foreign key '%.*ls'.";
						case 1777:
							return "User does not have correct permissions on referenced table '%.*ls' to create foreign key '%.*ls'.";
						case 1778:
							return "Column '%.*ls.%.*ls' is not the same data type as referencing column '%.*ls.%.*ls' in foreign key '%.*ls'.";
						case 1779:
							return "Table '%.*ls' already has a primary key defined on it.";
						case 1780:
							return "Could not find column ID %d in syscolumns for object ID %d in database ID %d.";
						case 1781:
							return "Column already has a DEFAULT bound to it.";
						case 1784:
							return "Cannot create the foreign key '%.*ls' because the referenced column '%.*ls.%.*ls' is a computed column.";
						case 1785:
							return "Introducing FOREIGN KEY constraint '%.*ls' on table '%.*ls' may cause cycles or multiple cascade paths. Specify ON DELETE NO ACTION or ON UPDATE NO ACTION, or modify other FOREIGN KEY constraints.";
						case 1786:
							return "Either column '%.*ls.%.*ls' or referencing column '%.*ls.%.*ls' in foreign key '%.*ls' is a timestamp column. This data type cannot be used with cascading referential integrity constraints.";
						case 1787:
							return "Cannot define foreign key constraint '%.*ls' with cascaded DELETE or UPDATE on table '%.*ls' because the table has an INSTEAD OF DELETE or UPDATE TRIGGER defined on it.";
						case 1788:
							return "Cascading foreign key '%.*ls' cannot be created where the referencing column '%.*ls.%.*ls' is an identity column.";
						case 1789:
							return "Cannot use CHECKSUM(*) in a computed column definition.";
						case 1801:
							return "Database '%.*ls' already exists.";
						case 1802:
							return "CREATE DATABASE failed. Some file names listed could not be created. Check previous errors.";
						case 1803:
							return "CREATE DATABASE failed. Could not allocate enough disk space for a new database on the named disks. Total space allocated must be at least %d MB to accommodate a copy of the model database.";
						case 1804:
							return "There is no disk named '%.*ls'. Checking other disk names.";
						case 1805:
							return "The CREATE DATABASE process is allocating %.2f MB on disk '%.*ls'.";
						case 1806:
							return "CREATE DATABASE failed. The default collation of database '%.*ls' cannot be set to '%.*ls'.";
						case 1807:
							return "Could not obtain exclusive lock on database '%.*ls'. Retry the operation later.";
						case 1808:
							return "Default devices are not supported.";
						case 1809:
							return "To achieve optimal performance, update all statistics on the '%.*ls' database by running sp_updatestats.";
						case 1811:
							return "'%.*ls' is the wrong type of device for CREATE DATABASE or ALTER DATABASE. Check sysdevices. The statement is aborted.";
						case 1812:
							return "CREATE DATABASE failed. COLLATE clause cannot be used with the FOR ATTACH option.";
						case 1813:
							return "Could not open new database '%.*ls'. CREATE DATABASE is aborted.";
						case 1814:
							return "Could not create tempdb. If space is low, extend the amount of space and restart.";
						case 1818:
							return "Primary log file '%ls' is missing and the database was not cleanly shut down so it cannot be rebuilt.";
						case 1819:
							return "Could not create default log file because the name was too long.";
						case 1820:
							return "Disk '%.*ls' is already completely used by other databases. It can be expanded with DISK RESIZE.";
						case 1826:
							return "User-defined filegroups are not allowed on '%hs'.";
						case 1827:
							return "CREATE/ALTER DATABASE failed because the resulting cumulative database size would exceed your licensed limit of %d MB per %S_MSG.";
						case 1828:
							return "The file named '%.*ls' is already in use. Choose another name.";
						case 1829:
							return "The FOR ATTACH option requires that at least the primary file be specified.";
						case 1830:
							return "The files '%.*ls' and '%.*ls' are both primary files. A database can only have one primary file.";
						case 1832:
							return "Could not attach database '%.*ls' to file '%.*ls'.";
						case 1833:
							return "File '%ls' cannot be reused until after the next BACKUP LOG operation.";
						case 1834:
							return "The file '%ls' cannot be overwritten.  It is being used by database '%.*ls'.";
						case 1835:
							return "Unable to create/attach any new database because the number of existing databases has reached the maximum number allowed: %d.";
						case 1836:
							return "Could not create default data file because the name was too long.";
						case 1901:
							return "Column '%.*ls'. Cannot create index on a column of bit data type.";
						case 1902:
							return "Cannot create more than one clustered index on table '%.*ls'. Drop the existing clustered index '%.*ls' before creating another.";
						case 1903:
							return "Index keys are too large. The %d bytes needed to represent the keys for index %d exceeds the size limit of %d bytes.";
						case 1904:
							return "Cannot specify more than %d column names for statistics or index key list. %d specified.";
						case 1905:
							return "Could not find 'zero' row for index '%.*ls' the table in sysindexes.";
						case 1906:
							return "Cannot create an index on '%.*ls', because this table does not exist in database '%.*ls'.";
						case 1907:
							return "Cannot re-create index '%.*ls'. The new index definition does not match the constraint being enforced by the existing index.";
						case 1909:
							return "Cannot use duplicate column names in index key list. Column name '%.*ls' listed more than once.";
						case 1910:
							return "Cannot create more than %d nonclustered indices or column statistics on one table.";
						case 1911:
							return "Column name '%.*ls' does not exist in the target table.";
						case 1913:
							return "There is already an index on table '%.*ls' named '%.*ls'.";
						case 1914:
							return "Index cannot be created on object '%.*ls' because the object is not a user table or view.";
						case 1916:
							return "CREATE INDEX options %ls and %ls are mutually exclusive.";
						case 1918:
							return "Index (ID = %d) is being rebuilt.";
						case 1919:
							return "Column '%.*ls'. Cannot create index on a column of text, ntext, or image data type.";
						case 1920:
							return "Skipping rebuild of index ID %d, which is on a read-only filegroup.";
						case 1921:
							return "Invalid filegroup '%.*ls' specified.";
						case 1922:
							return "Filegroup '%.*ls' has no files assigned to it. Tables, indexes, and text, ntext, and image columns cannot be created on this filegroup.";
						case 1923:
							return "The clustered index has been dropped.";
						case 1924:
							return "Filegroup '%.*ls' is read-only.";
						case 1925:
							return "Cannot convert a clustered index to a nonclustered index using the DROP_EXISTING option.";
						case 1926:
							return "Cannot create a clustered index because nonclustered index ID %d is on a read-only filegroup.";
						case 1927:
							return "There are already statistics on table '%.*ls' named '%.*ls'.";
						case 1928:
							return "Cannot create statistics on table '%.*ls' because this table does not exist in database '%.*ls'.";
						case 1929:
							return "Statistics cannot be created on object '%.*ls' because the object is not a user table or view.";
						case 1931:
							return "Filegroup '%.*ls' is offline.";
						case 1932:
							return "Cannot create a clustered index because nonclustered index ID %d is on an offline filegroup.";
						case 1933:
							return "Cannot create index because the key column '%.*ls' is non-deterministic or imprecise.";
						case 1934:
							return "%ls failed because the following SET options have incorrect settings: '%.*ls'.";
						case 1935:
							return "Cannot create index. Object '%.*ls' was created with the following SET options off: '%.*ls'.";
						case 1936:
							return "Cannot %ls the %S_MSG '%.*ls'. It contains one or more disallowed constructs.";
						case 1937:
							return "Cannot index the view '%.*ls'. It references another view or function '%.*ls'.";
						case 1938:
							return "Index cannot be created on %S_MSG '%.*ls' because the underlying object '%.*ls' has a different owner.";
						case 1939:
							return "Cannot create %S_MSG on view '%.*ls' because the view is not schema bound.";
						case 1940:
							return "Cannot create %S_MSG on view '%.*ls'. It does not have a unique clustered index.";
						case 1941:
							return "Nonunique clustered index cannot be created on view '%.*ls' because only unique clustered indexes are allowed.";
						case 1942:
							return "Index cannot be created on view '%.*ls' because the view contains text, ntext or image columns.";
						case 1943:
							return "Index cannot be created on view '%.*ls' because the view has one or more nondeterministic expressions.";
						case 1944:
							return "Index '%.*ls' was not created. This index has a key length of at least %d bytes. The maximum permissible key length is %d bytes.";
						case 1945:
							return "Warning! The maximum key length is %d bytes. The index '%.*ls' has maximum length of %d bytes. For some combination of large values, the insert/update operation will fail.";
						case 1946:
							return "Operation failed. The index entry of length %d bytes for the index '%.*ls' exceeds the maximum length of %d bytes.";
						case 1947:
							return "Index cannot be created on view '%.*ls' because the view contains a self-join on '%.*ls'.";
						case 1948:
							return "Duplicate index names '%.*ls' and '%.*ls' detected on table '%.*ls'.";
						case 1949:
							return "Index on view '%.*ls' cannot be created because function '%s' yields nondeterministic results.";
						case 1950:
							return "Index on view '%.*ls' cannot be created because the view contains an imprecise expression in a GROUP BY clause";
						case 1951:
							return "Index on view '%.*ls' cannot be created because the view contains an imprecise expression in the WHERE clause.";
						case 1952:
							return "Index on view '%.*ls' cannot be created because the view contains an imprecise expression in a join.";
						case 1953:
							return "Index on view '%.*ls' cannot be created because some arguments are missing in a built-in function.";
						case 1954:
							return "Index on view '%.*ls' cannot be created because the view uses a column bound to a rule.";
						case 1955:
							return "Index on view '%.*ls' cannot be created because the view contains a nondeterministic computed column.";
						case 1956:
							return "Index on view '%.*ls' cannot be created because the view uses a nondeterministic user-defined function.";
						case 1957:
							return "Index on view '%.*ls' cannot be created because the view requires a conversion involving dates or variants.";
						case 1958:
							return "This edition of SQL Server does not support indexed views.";
						case 1959:
							return "Cannot create an index on a view or computed column because the compatibility level of this database is less than 80.";
						case 1960:
							return "Cannot create a non-unique clustered index on a table after it is published for transactional replication. Drop all publications that include this table before creating the index.";
						default:
							switch (error)
							{
							case 2001:
								return "Cannot use duplicate parameter names. Parameter name '%.*ls' listed more than once.";
							case 2002:
							case 2003:
							case 2005:
							case 2006:
								break;
							case 2004:
								return "Procedure '%.*ls' has already been created with group number %d. Create procedure with an unused group number.";
							case 2007:
								return "Cannot add rows to sysdepends for the current stored procedure because it depends on the missing object '%.*ls'. The stored procedure will still be created.";
							case 2008:
								return "The object '%.*ls' is not a procedure so you cannot create another procedure under that group name.";
							case 2009:
								return "Procedure '%.*ls' was created despite delayed name resolution warnings (if any).";
							case 2010:
								return "Cannot perform alter on %.*ls because it is an incompatible object type.";
							case 2011:
								return "Index hints cannot be specified within a schema-bound object.";
							case 2012:
								return "User-defined variables cannot be declared within a schema-bound object.";
							default:
								switch (error)
								{
								case 2106:
									return "Cannot create a trigger on table '%.*ls', because this table does not exist in database '%.*ls'.";
								case 2108:
									return "Cannot create a trigger on table '%.*ls' because you can only create a trigger on a table in the current database.";
								case 2110:
									return "Cannot alter trigger '%.*ls' for table '%.*ls' because this trigger does not belong to this table.";
								case 2111:
									return "Cannot %s trigger '%.*ls' for %S_MSG '%.*ls' because an INSTEAD OF %s trigger already exists.";
								case 2112:
									return "Cannot %s trigger '%.*ls' for view '%.*ls' because it is defined with the CHECK OPTION.";
								case 2113:
									return "Cannot %s INSTEAD OF DELETE or UPDATE TRIGGER '%.*ls' on table '%.*ls' because the table has a FOREIGN KEY with cascaded DELETE or UPDATE.";
								case 2114:
									return "Column '%.*ls' cannot be used in an IF UPDATE clause because it is a computed column.";
								}
								break;
							}
							break;
						}
					}
					else if (error <= 2812)
					{
						switch (error)
						{
						case 2501:
							return "Could not find a table or object named '%.*ls'. Check sysobjects.";
						case 2502:
							return "Could not start transaction.";
						case 2503:
							return "Successfully deleted the physical file '%ls'.";
						case 2504:
							return "Could not delete the physical file '%ls'. The DeleteFile system function returned error %ls.";
						case 2505:
							return "The device '%.*ls' does not exist. Use sp_helpdevice to show available devices.";
						case 2506:
							return "Could not find a table or object name '%.*ls' in database '%.*ls'.";
						case 2507:
						case 2508:
						case 2509:
						case 2510:
						case 2518:
						case 2550:
						case 2551:
						case 2552:
						case 2553:
						case 2554:
						case 2555:
						case 2556:
						case 2558:
						case 2561:
						case 2563:
						case 2564:
						case 2565:
						case 2569:
						case 2581:
						case 2582:
						case 2584:
						case 2585:
						case 2586:
						case 2587:
						case 2589:
						case 2596:
						case 2599:
						case 2600:
						case 2602:
						case 2604:
						case 2605:
						case 2606:
						case 2607:
						case 2608:
						case 2609:
						case 2610:
						case 2611:
						case 2612:
						case 2613:
						case 2614:
						case 2615:
						case 2616:
						case 2618:
						case 2619:
						case 2620:
						case 2621:
						case 2622:
						case 2623:
						case 2625:
						case 2626:
							break;
						case 2511:
							return "Table error: Object ID %d, Index ID %d. Keys out of order on page %S_PGID, slots %d and %d.";
						case 2512:
							return "Table error: Object ID %d, Index ID %d. Duplicate keys on page %S_PGID slot %d and page %S_PGID slot %d.";
						case 2513:
							return "Table error: Object ID %ld (object '%.*ls') does not match between '%.*ls' and '%.*ls'.";
						case 2514:
							return "Table error: Data type %ld (type '%.*ls') does not match between '%.*ls' and '%.*ls'.";
						case 2515:
							return "Page %S_PGID, object ID %d, index ID %d has been modified but is not marked modified in the differential backup bitmap.";
						case 2516:
							return "The differential bitmap was invalidated for database %.*ls. A full database backup is required before a differential backup can be performed.";
						case 2517:
							return "The minimally logged operation status has been turned on for database %.*ls. Rerun backup log operations to ensure that all data has been secured.";
						case 2519:
							return "Unable to process table %.*ls because filegroup %.*ls is invalid.";
						case 2520:
							return "Could not find database '%.*ls'. Check sysdatabases.";
						case 2521:
							return "Could not find database ID %d. Check sysdatabases.";
						case 2522:
							return "Unable to process index %.*ls of table %.*ls because filegroup %.*ls is invalid.";
						case 2523:
							return "Filegroup %.*ls is invalid.";
						case 2524:
							return "Unable to process table %.*ls because filegroup %.*ls is offline.";
						case 2525:
							return "Database file %.*ls is offline.";
						case 2526:
							return "Incorrect DBCC statement. Check the documentation for the correct DBCC syntax and options.";
						case 2527:
							return "Unable to process index %.*ls of table %.*ls because filegroup %.*ls is offline.";
						case 2528:
							return "DBCC execution completed. If DBCC printed error messages, contact your system administrator.";
						case 2529:
							return "Filegroup %.*ls is offline.";
						case 2530:
							return "Secondary index entries were missing or did not match the data in the table.  Use the WITH TABLOCK option and run the command again to display the failing records.";
						case 2531:
							return "Table error: Object ID %d, index ID %d B-tree level mismatch, page %S_PGID. Level %d does not match level %d from previous %S_PGID.";
						case 2532:
							return "DBCC SHRINKFILE could not shrink file %ls. Log files are not supported.";
						case 2533:
							return "Table error: Page %S_PGID allocated to object ID %d, index ID %d was not seen.  Page may be invalid or have incorrect object ID information in its header.";
						case 2534:
							return "Table error: Page %S_PGID with object ID %d, index ID %d in its header is allocated by another object.";
						case 2535:
							return "Table error: Page %S_PGID is allocated to object ID %d, index ID %d, not to object ID %d, index ID %d found in page header.";
						case 2536:
							return "DBCC results for '%.*ls'.";
						case 2537:
							return "Table error: Object ID %d, index ID %d, page %S_PGID, row %d. Record check (%hs) failed. Values are %ld and %ld.";
						case 2538:
							return "File %d. Number of extents = %ld, used pages = %ld, reserved pages = %ld.";
						case 2539:
							return "Total number of extents = %ld, used pages = %ld, reserved pages = %ld in this database.";
						case 2540:
							return "The system cannot self repair this error.";
						case 2541:
							return "DBCC UPDATEUSAGE: sysindexes row updated for table '%.*ls' (index ID %ld):";
						case 2542:
							return "DATA pages: Changed from (%ld) to (%ld) pages.";
						case 2543:
							return "USED pages: Changed from (%ld) to (%ld) pages.";
						case 2544:
							return "RSVD pages: Changed from (%ld) to (%ld) pages.";
						case 2545:
							return "ROWS count: Changed from (%I64d) to (%I64d) rows.";
						case 2546:
							return "Index '%.*ls' on table '%.*ls' is marked offline. Rebuild the index to bring it online.";
						case 2547:
							return "Performing second pass of index checks.";
						case 2548:
							return "DBCC: Compaction phase of index '%.*ls' is %d%% complete.";
						case 2549:
							return "DBCC: Defrag phase of index '%.*ls' is %d%% complete.";
						case 2557:
							return "User '%.*ls' does not have permission to run DBCC %ls for object '%.*ls'.";
						case 2559:
							return "The '%ls' and '%ls' options are not allowed on the same statement.";
						case 2560:
							return "Parameter %d is incorrect for this DBCC statement.";
						case 2562:
							return "'%ls' cannot access object '%.*ls' because it is not a table.";
						case 2566:
							return "DBCC DBREINDEX cannot be used on system tables.";
						case 2567:
							return "DBCC INDEXDEFRAG cannot be used on system table indexes";
						case 2568:
							return "Page %S_PGID is out of range for this database or is in a log file.";
						case 2570:
							return "Warning: Page %S_PGID, slot %d in Object %d Index %d Column %.*ls value %.*ls is out of range for data type \"%.*ls\".  Update column to a legal value.";
						case 2571:
							return "User '%.*ls' does not have permission to run DBCC %.*ls.";
						case 2572:
							return "DBCC cannot free DLL '%.*ls'. The DLL is in use.";
						case 2573:
							return "Database '%.*ls' is not marked suspect. You cannot drop it with DBCC.";
						case 2574:
							return "Object ID %d, index ID %d: Page %S_PGID is empty. This is not permitted at level %d of the B-tree.";
						case 2575:
							return "IAM page %S_PGID is pointed to by the next pointer of IAM page %S_PGID object ID %d index ID %d but was not detected in the scan.";
						case 2576:
							return "IAM page %S_PGID is pointed to by the previous pointer of IAM page %S_PGID object ID %d index ID %d but was not detected in the scan.";
						case 2577:
							return "Chain sequence numbers are out of order in IAM chain for object ID %d, index ID %d. Page %S_PGID sequence number %d points to page %S_PGID sequence number %d.";
						case 2578:
							return "Minimally logged extents were found in GAM interval starting at page %S_PGID but the minimally logged flag is not set in the database table.";
						case 2579:
							return "Table error: Extent %S_PGID object ID %d, index ID %d is beyond the range of this database.";
						case 2580:
							return "Table '%.*ls' is either a system or temporary table. DBCC CLEANTABLE cannot be applied to a system or temporary table.";
						case 2583:
							return "An incorrect number of parameters was given to the DBCC statement.";
						case 2588:
							return "Page %S_PGID was expected to be the first page of a text, ntext, or image value.";
						case 2590:
							return "User '%.*ls' is modifying bytes %d to %d of page %S_PGID in database '%.*ls'.";
						case 2591:
							return "Could not find row in sysindexes with index ID %d for table '%.*ls'.";
						case 2592:
							return "%ls index successfully restored for object '%.*ls' in database '%.*ls'.";
						case 2593:
							return "There are %I64d rows in %ld pages for object '%.*ls'.";
						case 2594:
							return "Invalid index ID (%d) specified.";
						case 2595:
							return "Database '%.*ls' must be set to single user mode before executing this statement.";
						case 2597:
							return "The database is not open. Execute a 'USE %.*ls' statement and rerun the DBCC statement.";
						case 2598:
							return "Clustered indexes on sysobjects and sysindexes cannot be re-created.";
						case 2601:
							return "Cannot insert duplicate key row in object '%.*ls' with unique index '%.*ls'.";
						case 2603:
							return "No space left on logical page %S_PGID of index ID %d for object '%.*ls' when inserting row on an index page. This situation should have been handled while traversing the index.";
						case 2617:
							return "Buffer holding logical page %S_PGID not found in keep pool in SDES for object '%.*ls'. Contact Technical Support.";
						case 2624:
							return "Could not insert into table %S_DES because row length %d is less than the minimum length %d.";
						case 2627:
							return "Violation of %ls constraint '%.*ls'. Cannot insert duplicate key in object '%.*ls'.";
						default:
							switch (error)
							{
							case 2701:
								return "Database name '%.*ls' ignored, referencing object in tempdb.";
							case 2702:
								return "Database '%.*ls' does not exist.";
							case 2705:
								return "Column names in each table must be unique. Column name '%.*ls' in table '%.*ls' is specified more than once.";
							case 2706:
								return "Table '%.*ls' does not exist.";
							case 2710:
								return "You are not the owner specified for the object '%.*ls' in this statement (CREATE, ALTER, TRUNCATE, UPDATE STATISTICS or BULK INSERT).";
							case 2714:
								return "There is already an object named '%.*ls' in the database.";
							case 2715:
								return "Column or parameter #%d: Cannot find data type %.*ls.";
							case 2716:
								return "Column or parameter #%d: Cannot specify a column width on data type %.*ls.";
							case 2717:
								return "The size (%d) given to the %S_MSG '%.*ls' exceeds the maximum allowed (%d).";
							case 2718:
								return "Column or parameter #%d: Cannot specify null values on a column of data type bit.";
							case 2721:
								return "Could not find a default segment to create the table on. Ask your system administrator to specify a default segment in syssegments.";
							case 2724:
								return "Parameter '%.*ls' has an invalid data type.";
							case 2727:
								return "Cannot find index '%.*ls'.";
							case 2730:
								return "Cannot create procedure '%.*ls' with a group number of %d because a procedure with the same name and a group number of 1 does not currently exist in the database. Must execute CREATE PROCEDURE '%.*ls';1 first.";
							case 2731:
								return "Column '%.*ls' has invalid width: %d.";
							case 2732:
								return "Error number %ld is invalid. The number must be from %ld through %ld";
							case 2734:
								return "The user name '%.*ls' does not exist in sysusers.";
							case 2736:
								return "Owner name specified is a group name. Objects cannot be owned by groups.";
							case 2737:
								return "Message passed to %hs must be of type char, varchar, nchar, or nvarchar.";
							case 2738:
								return "A table can only have one timestamp column. Because table '%.*ls' already has one, the column '%.*ls' cannot be added.";
							case 2739:
								return "The text, ntext, and image data types are invalid for local variables.";
							case 2740:
								return "SET LANGUAGE failed because '%.*ls' is not an official language name or a language alias on this SQL Server.";
							case 2741:
								return "SET DATEFORMAT date order '%.*ls' is invalid.";
							case 2742:
								return "SET DATEFIRST %d is out of range.";
							case 2743:
								return "%ls statement requires %S_MSG parameter.";
							case 2744:
								return "Multiple identity columns specified for table '%.*ls'. Only one identity column per table is allowed.";
							case 2745:
								return "Process ID %d has raised user error %d, severity %d. SQL Server is terminating this process.";
							case 2746:
								return "Cannot specify user error format string with a length exceeding %d bytes.";
							case 2747:
								return "Too many substitution parameters for RAISERROR. Cannot exceed %d substitution parameters.";
							case 2748:
								return "Cannot specify %ls data type (RAISERROR parameter %d) as a substitution parameter for RAISERRROR.";
							case 2749:
								return "Identity column '%.*ls' must be of data type int, bigint, smallint, tinyint, or decimal or numeric with a scale of 0, and constrained to be nonnullable.";
							case 2750:
								return "Column or parameter #%d: Specified column precision %d is greater than the maximum precision of %d.";
							case 2751:
								return "Column or parameter #%d: Specified column scale %d is greater than the specified precision of %d.";
							case 2752:
								return "Identity column '%.*ls' contains invalid SEED.";
							case 2753:
								return "Identity column '%.*ls' contains invalid INCREMENT.";
							case 2754:
								return "Error severity levels greater than %d can only be specified by members of the sysadmin role, using the WITH LOG option.";
							case 2755:
								return "SET DEADLOCK_PRIORITY option '%.*ls' is invalid.";
							case 2756:
								return "Invalid value %d for state. Valid range is from %d to %d.";
							case 2757:
								return "RAISERROR failed due to invalid parameter substitution(s) for error %d, severity %d, state %d.";
							case 2758:
								return "%hs could not locate entry for error %d in sysmessages.";
							case 2759:
								return "CREATE SCHEMA failed due to previous errors.";
							case 2760:
								return "Specified owner name '%.*ls' either does not exist or you do not have permission to use it.";
							case 2761:
								return "The ROWGUIDCOL property can only be specified on the uniqueidentifier data type.";
							case 2762:
								return "sp_setapprole was not invoked correctly. Refer to the documentation for more information.";
							case 2763:
								return "Could not find application role '%.*ls'.";
							case 2764:
								return "Incorrect password supplied for application role '%.*ls'.";
							case 2765:
								return "Could not locate statistics for column '%.*ls' in the system catalogs.";
							case 2766:
								return "The definition for user-defined data type '%.*ls' has changed.";
							case 2767:
								return "Could not locate statistics '%.*ls' in the system catalogs.";
							case 2768:
								return "Statistics for %ls '%.*ls'.";
							case 2769:
								return "Column '%.*ls'. Cannot create statistics on a column of data type %ls.";
							case 2770:
								return "The SELECT INTO statement cannot have same source and destination tables.";
							case 2771:
								return "Cannot create statistics on table '%.*ls'. This table is a virtual system table.";
							case 2772:
								return "Cannot access temporary tables from within a function.";
							case 2773:
								return "Sort order ID %d is invalid.";
							case 2774:
								return "Collation ID %d is invalid.";
							case 2775:
								return "Code page %d is not supported by the operating system.";
							case 2777:
								return "Database '%.*ls' contains columns or parameters with the following code page(s) not supported by the operating system: %ls.";
							case 2801:
								return "The definition of object '%.*ls' has changed since it was compiled.";
							case 2809:
								return "The request for %S_MSG '%.*ls' failed because '%.*ls' is a %S_MSG object.";
							case 2812:
								return "Could not find stored procedure '%.*ls'.";
							}
							break;
						}
					}
					else
					{
						switch (error)
						{
						case 3009:
							return "Could not insert a backup or restore history/detail record in the msdb database. This may indicate a problem with the msdb database. The backup/restore operation was still successful.";
						case 3010:
						case 3012:
						case 3022:
						case 3029:
						case 3030:
						case 3042:
						case 3043:
						case 3044:
						case 3045:
						case 3046:
						case 3047:
						case 3048:
						case 3049:
						case 3050:
						case 3051:
						case 3052:
						case 3053:
						case 3054:
						case 3055:
						case 3056:
						case 3057:
						case 3058:
						case 3059:
						case 3060:
						case 3061:
						case 3062:
						case 3063:
						case 3064:
						case 3065:
						case 3066:
						case 3067:
						case 3068:
						case 3069:
						case 3070:
						case 3071:
						case 3072:
						case 3073:
						case 3074:
						case 3075:
						case 3076:
						case 3077:
						case 3078:
						case 3079:
						case 3080:
						case 3081:
						case 3082:
						case 3083:
						case 3084:
						case 3085:
						case 3086:
						case 3087:
						case 3088:
						case 3089:
						case 3090:
						case 3091:
						case 3092:
						case 3093:
						case 3094:
						case 3095:
						case 3096:
						case 3097:
						case 3098:
						case 3099:
						case 3100:
						case 3102:
						case 3103:
						case 3104:
						case 3105:
						case 3106:
						case 3107:
						case 3109:
						case 3111:
						case 3115:
						case 3116:
						case 3117:
						case 3118:
						case 3119:
						case 3120:
						case 3121:
						case 3122:
						case 3125:
						case 3126:
						case 3130:
						case 3131:
						case 3134:
						case 3137:
						case 3139:
						case 3149:
						case 3173:
						case 3181:
						case 3182:
						case 3183:
						case 3184:
						case 3185:
						case 3186:
						case 3187:
						case 3188:
						case 3189:
						case 3190:
						case 3191:
						case 3192:
						case 3193:
						case 3194:
						case 3195:
						case 3196:
						case 3197:
						case 3198:
						case 3199:
						case 3200:
						case 3210:
						case 3212:
						case 3213:
						case 3214:
						case 3215:
						case 3216:
						case 3218:
						case 3219:
						case 3220:
						case 3223:
						case 3225:
						case 3226:
						case 3228:
						case 3231:
						case 3232:
						case 3233:
						case 3236:
						case 3238:
						case 3240:
						case 3252:
							break;
						case 3011:
							return "All backup devices must be of the same general class (for example, DISK and TAPE).";
						case 3013:
							return "%hs is terminating abnormally.";
						case 3014:
							return "%hs successfully processed %d pages in %d.%03d seconds (%d.%03d MB/sec).";
						case 3015:
							return "%hs is not yet implemented.";
						case 3016:
							return "File '%ls' of database '%ls' has been removed or shrunk since this backup or restore operation was interrupted. The operation cannot be restarted.";
						case 3017:
							return "Could not resume interrupted backup or restore operation. See the SQL Server error log for more information.";
						case 3018:
							return "There is no interrupted backup or restore operation to restart. Reissue the statement without the RESTART clause.";
						case 3019:
							return "The checkpoint file was for a different backup or restore operation. Reissue the statement without the RESTART clause.";
						case 3020:
							return "The backup operation cannot be restarted as the log has been truncated. Reissue the statement without the RESTART clause.";
						case 3021:
							return "Cannot perform a backup or restore operation within a transaction.";
						case 3023:
							return "Backup and file manipulation operations (such as ALTER DATABASE ADD FILE) on a database must be serialized. Reissue the statement after the current backup or file manipulation operation is completed.";
						case 3024:
							return "You can only perform a full backup of the master database. Use BACKUP DATABASE to back up the entire master database.";
						case 3025:
							return "Missing database name. Reissue the statement specifying a valid database name.";
						case 3026:
							return "Could not find filegroup ID %d in sysfilegroups for database '%ls'.";
						case 3027:
							return "Could not find filegroup '%.*ls' in sysfilegroups for database '%.*ls'.";
						case 3028:
							return "Operation checkpoint file is invalid. Could not restart operation. Reissue the statement without the RESTART option.";
						case 3031:
							return "Option '%ls' conflicts with option(s) '%ls'. Remove the conflicting option and reissue the statement.";
						case 3032:
							return "One or more of the options (%ls) are not supported for this statement. Review the documentation for supported options.";
						case 3033:
							return "BACKUP DATABASE cannot be used on a database opened in emergency mode.";
						case 3034:
							return "No files were selected to be processed. You may have selected one or more filegroups that have no members.";
						case 3035:
							return "Cannot perform a differential backup for database '%ls', because a current database backup does not exist. Perform a full database backup by reissuing BACKUP DATABASE, omitting the WITH DIFFERENTIAL option.";
						case 3036:
							return "Database '%ls' is in warm-standby state (set by executing RESTORE WITH STANDBY) and cannot be backed up until the entire load sequence is completed.";
						case 3037:
							return "Minimally logged operations have occurred prior to this WITH RESTART command. Reissue the BACKUP statement without WITH RESTART.";
						case 3038:
							return "The filename '%ls' is invalid as a backup device name.  Reissue the BACKUP statement with a valid filename.";
						case 3039:
							return "Cannot perform a differential backup for file '%ls' because a current file backup does not exist. Reissue BACKUP DATABASE omitting the WITH DIFFERENTIAL option.";
						case 3040:
							return "An error occurred while informing replication of the backup. The backup will continue, but the replication environment should be inspected.";
						case 3041:
							return "BACKUP failed to complete the command %.*ls";
						case 3101:
							return "Exclusive access could not be obtained because the database is in use.";
						case 3108:
							return "RESTORE DATABASE must be used in single user mode when trying to restore the master database.";
						case 3110:
							return "User does not have permission to RESTORE database '%.*ls'.";
						case 3112:
							return "Cannot restore any database other than master when the server is in single user mode.";
						case 3113:
							return "The database owner (DBO) does not have an entry in sysusers in database '%.*ls'.";
						case 3114:
							return "Database '%.*ls' does not have an entry in sysdatabases.";
						case 3123:
							return "Invalid database name '%.*ls' specified for backup or restore operation.";
						case 3124:
							return "Must be a System Administrator to perform LOAD with CONVERT65.";
						case 3127:
							return "Temporary Message: The backup set does not contain pages for file '%ls'.";
						case 3128:
							return "File '%ls' has an unsupported page size (%d).";
						case 3129:
							return "Temporary Message: File '%ls' has changed size from %d to %d bytes.";
						case 3132:
							return "The media set for database '%ls' has %d family members but only %d are provided.  All members must be provided.";
						case 3133:
							return "The volume on device '%ls' is not a member of the media family.";
						case 3135:
							return "The backup set in file '%ls' was created by %hs and cannot be used for this restore operation.";
						case 3136:
							return "Cannot apply the backup on device '%ls' to database '%ls'.";
						case 3138:
							return "One or more files in the backup set are no longer part of database '%ls'.";
						case 3140:
							return "Could not adjust the space allocation for file '%ls'.";
						case 3141:
							return "The database to be restored was named '%ls'. Reissue the statement using the WITH REPLACE option to overwrite the '%ls' database.";
						case 3142:
							return "File '%ls' cannot be restored over the existing '%ls'. Reissue the RESTORE statement using WITH REPLACE to overwrite pre-existing files.";
						case 3143:
							return "The data set on device '%ls' is not a SQL Server backup set.";
						case 3144:
							return "File '%.*ls' was not backed up in file %d on device '%ls'. The file cannot be restored from this backup set.";
						case 3145:
							return "The STOPAT option is not supported for RESTORE DATABASE. You can use the STOPAT option with RESTORE LOG.";
						case 3146:
							return "None of the newly-restored files had been modified after the backup was taken, so no further recovery actions are required. The database is now available for use.";
						case 3147:
							return "Backup and restore operations are not allowed on database tempdb.";
						case 3148:
							return "Media recovery for ALTER DATABASE is not yet implemented. The database cannot be rolled forward.";
						case 3150:
							return "The master database has been successfully restored. Shutting down SQL Server.";
						case 3151:
							return "The master database failed to restore. Use the rebuildm utility to rebuild the master database. Shutting down SQL Server.";
						case 3152:
							return "Cannot overwrite file '%ls' because it is marked as read-only.";
						case 3153:
							return "The database is already fully recovered.";
						case 3154:
							return "The backup set holds a backup of a database other than the existing '%ls' database.";
						case 3155:
							return "The RESTORE operation cannot proceed because one or more files have been added or dropped from the database since the backup set was created.";
						case 3156:
							return "File '%ls' cannot be restored to '%ls'. Use WITH MOVE to identify a valid location for the file.";
						case 3157:
							return "The logical file (%d) is named '%ls'. RESTORE will not overwrite it from '%ls'.";
						case 3158:
							return "Could not create one or more files. Consider using the WITH MOVE option to identify valid locations.";
						case 3159:
							return "The tail of the log for database '%ls' has not been backed up. Back up the log and rerun the RESTORE statement specifying the FILE clause.";
						case 3160:
							return "Could not update primary file information in sysdatabases.";
						case 3161:
							return "The primary file is unavailable. It must be restored or otherwise made available.";
						case 3162:
							return "The database has on-disk structure version %d. The server supports version %d and can only restore such a database that was inactive when it was backed up. This database was not inactive.";
						case 3163:
							return "The transaction log was damaged. All data files must be restored before RESTORE LOG can be attempted.";
						case 3164:
							return "Cannot roll forward the database with on-disk structure version %d. The server supports version %d. Reissue the RESTORE statement WITH RECOVERY.";
						case 3165:
							return "Could not adjust the replication state of database '%ls'. The database was successfully restored, however its replication state is indeterminate. See the Troubleshooting Replication section in SQL Server Books Online.";
						case 3166:
							return "RESTORE DATABASE could not drop database '%ls'. Drop the database and then reissue the RESTORE DATABASE statement.";
						case 3167:
							return "RESTORE could not start database '%ls'.";
						case 3168:
							return "The backup of the system database on device %ls cannot be restored because it was created by a different version of the server (%u) than this server (%u).";
						case 3169:
							return "The backed-up database has on-disk structure version %d. The server supports version %d and cannot restore or upgrade this database.";
						case 3170:
							return "The STANDBY filename is invalid.";
						case 3171:
							return "Cannot restore file %ls because the file is offline.";
						case 3172:
							return "Cannot restore filegroup %ls because the filegroup is offline.";
						case 3174:
							return "The file '%ls' cannot be moved by this RESTORE operation.";
						case 3175:
							return "The filegroup '%ls' cannot be restored because all of the files are not present in the backup set. File '%ls' is missing.";
						case 3176:
							return "File '%ls' is claimed by '%ls'(%d) and '%ls'(%d). The WITH MOVE clause can be used to relocate one or more files.";
						case 3177:
							return "Only members of the dbcreator and sysadmin roles can execute the %ls statement.";
						case 3178:
							return "File %ls is not in the correct state to have this differential backup applied to it.";
						case 3179:
							return "The system database cannot be moved by RESTORE.";
						case 3180:
							return "This backup cannot be restored  using WITH STANDBY because a database upgrade is needed. Reissue the RESTORE without WITH STANDBY.";
						case 3201:
							return "Cannot open backup device '%ls'. Device error or device off-line. See the SQL Server error log for more details.";
						case 3202:
							return "Write on '%ls' failed, status = %ld. See the SQL Server error log for more details.";
						case 3203:
							return "Read on '%ls' failed, status = %ld. See the SQL Server error log for more details.";
						case 3204:
							return "Operator aborted backup or restore. See the error messages returned to the console for more details.";
						case 3205:
							return "Too many backup devices specified for backup or restore; only %d are allowed.";
						case 3206:
							return "No entry in sysdevices for backup device '%.*ls'. Update sysdevices and rerun statement.";
						case 3207:
							return "Backup or restore requires at least one backup device. Rerun your statement specifying a backup device.";
						case 3208:
							return "Unexpected end of file while reading beginning of backup set. Confirm that the media contains a valid SQL Server backup set, and see the console error log for more details.";
						case 3209:
							return "'%.*ls' is not a backup device. Check sysdevices.";
						case 3211:
							return "%d percent %hs.";
						case 3217:
							return "Invalid value specified for %ls parameter.";
						case 3221:
							return "The ReadFileEx system function executed on file '%ls' only read %d bytes, expected %d.";
						case 3222:
							return "The WriteFileEx system function executed on file '%ls' only wrote %d bytes, expected %d.";
						case 3224:
							return "Cannot create worker thread.";
						case 3227:
							return "The volume on device '%ls' is a duplicate of stripe set member %d.";
						case 3229:
							return "Request for device '%ls' timed out.";
						case 3230:
							return "Operation on device '%ls' exceeded retry count.";
						case 3234:
							return "Logical file '%.*ls' is not part of database '%ls'. Use RESTORE FILELISTONLY to list the logical file names.";
						case 3235:
							return "File '%ls' is not part of database '%ls'. You can only list files that are members of this database.";
						case 3237:
							return "Option not supported for Named Pipe-based backup sets.";
						case 3239:
							return "The backup set on device '%ls' uses a feature of the Microsoft Tape Format not supported by SQL Server.";
						case 3241:
							return "The media family on device '%ls' is incorrectly formed. SQL Server cannot process this media family.";
						case 3242:
							return "The file on device '%ls' is not a valid Microsoft Tape Format backup set.";
						case 3243:
							return "The media family on device '%ls' was created using Microsoft Tape Format version %d.%d. SQL Server supports version %d.%d.";
						case 3244:
							return "Descriptor block size exceeds %d bytes. Use a shorter name and/or description string and retry the operation.";
						case 3245:
							return "Could not convert a string to or from Unicode, %ls.";
						case 3246:
							return "The media family on device '%ls' is marked as nonappendable. Reissue the statement using the INIT option to overwrite the media.";
						case 3247:
							return "The volume on device '%ls' has the wrong media sequence number (%d). Remove it and insert volume %d.";
						case 3248:
							return ">>> VOLUME SWITCH <<< (not for output!)";
						case 3249:
							return "The volume on device '%ls' is a continuation volume for the backup set. Remove it and insert the volume holding the start of the backup set.";
						case 3250:
							return "The value '%d' is not within range for the %ls parameter.";
						case 3251:
							return "The media family on device '%ls' is complete. The device is now being reused for one of the remaining families.";
						case 3253:
							return "The block size parameter must supply a value that is a power of 2.";
						case 3254:
							return "The volume on device '%ls' is empty.";
						case 3255:
							return "The data set on device '%ls' is a SQL Server backup set not compatible with this version of SQL Server.";
						case 3256:
							return "The backup set on device '%ls' was terminated while it was being created and is incomplete. RESTORE sequence is terminated abnormally.";
						case 3257:
							return "There is insufficient free space on disk volume '%ls' to create the database. The database requires %I64u additional free bytes, while only %I64u bytes are available.";
						case 3258:
							return "The volume on device '%ls' belongs to a different media set.";
						case 3259:
							return "The volume on device '%ls' is not part of a multiple family media set. BACKUP WITH FORMAT can be used to form a new media set.";
						case 3260:
							return "An internal buffer has become full.";
						case 3261:
							return "SQL Server cannot use the virtual device configuration.";
						case 3262:
							return "The backup set is valid.";
						case 3263:
							return "Cannot use the volume on device '%ls' as a continuation volume. It is sequence number %d of family %d for the current media set. Insert a new volume, or sequence number %d of family %d for the current set.";
						case 3264:
							return "The operation did not proceed far enough to allow RESTART. Reissue the statement without the RESTART qualifier.";
						case 3265:
							return "The login has insufficient authority. Membership of the sysadmin role is required to use VIRTUAL_DEVICE with BACKUP or RESTORE.";
						case 3266:
							return "The backup data in '%ls' is incorrectly formatted. Backups cannot be appended, but existing backup sets may still be usable.";
						case 3267:
							return "Insufficient resources to create UMS scheduler.";
						case 3268:
							return "Cannot use the backup file '%ls' because it was originally formatted with sector size %d and is now on a device with sector size %d.";
						case 3269:
							return "Cannot restore the file '%ls' because it was originally written with sector size %d; '%ls' is now on a device with sector size %d.";
						case 3270:
							return "An internal consistency error occurred. Contact Technical Support for assistance.";
						case 3271:
							return "Nonrecoverable I/O error occurred on file '%ls'.";
						case 3272:
							return "The '%ls' device has a hardware sector size of %d, but the block size parameter specifies an incompatible override value of %d. Reissue the statement using a compatible block size.";
						case 3273:
							return "The BUFFERCOUNT parameter must supply a value that allows at least one buffer per backup device.";
						case 3274:
							return "Incorrect checksum computed for the backup set on device %ls. The backup set cannot be restored.";
						case 3275:
							return "I/O request 0x%08x failed I/O verification. See the error log for a description.";
						case 3276:
							return "WITH SNAPSHOT can be used only if the backup set was created WITH SNAPSHOT.";
						case 3277:
							return "WITH SNAPSHOT must be used with only one virtual device.";
						case 3278:
							return "Failed to encrypt string %ls";
						case 3279:
							return "Access is denied due to a password failure";
						case 3280:
							return "Backups on raw devices are not supported. '%ls' is a raw device.";
						case 3281:
							return "Released and initiated rewind on '%ls'.";
						default:
							if (error == 3301)
							{
								return "Invalid log record found in the transaction log (logop %d).";
							}
							break;
						}
					}
				}
				else if (error <= 4516)
				{
					if (error <= 3929)
					{
						if (error <= 3501)
						{
							switch (error)
							{
							case 3313:
								return "Error while redoing logged operation in database '%.*ls'. Error at log record ID %S_LSN.";
							case 3314:
								return "Error while undoing logged operation in database '%.*ls'. Error at log record ID %S_LSN.";
							case 3315:
								return "During rollback, process %d was expected to hold mode %d lock at level %d for row %S_RID in database '%.*ls' under transaction %S_XID.";
							default:
								switch (error)
								{
								case 3405:
									return "Recovering database '%.*ls'.";
								case 3406:
									return "%d transactions rolled forward in database '%.*ls' (%d).";
								case 3407:
									return "%d transactions rolled back in database '%.*ls' (%d).";
								case 3408:
									return "Recovery complete.";
								case 3409:
								case 3410:
								case 3411:
								case 3412:
								case 3416:
								case 3418:
								case 3419:
								case 3420:
								case 3421:
								case 3422:
								case 3423:
								case 3424:
								case 3425:
								case 3426:
								case 3427:
								case 3428:
								case 3444:
									break;
								case 3413:
									return "Database ID %d. Could not mark database as suspect. Getnext NC scan on sysdatabases.dbid failed.";
								case 3414:
									return "Database '%.*ls' (database ID %d) could not recover. Contact Technical Support.";
								case 3415:
									return "Database '%.*ls' is read-only or has read-only files and must be made writable before it can be upgraded.";
								case 3417:
									return "Cannot recover the master database. Exiting.";
								case 3429:
									return "Warning: The outcome of transaction %S_XID, named '%.*ls' in database '%.*ls' (database ID %d), could not be determined because the coordinating database (database ID %d) could not be opened. The transaction was assumed to be committed.";
								case 3430:
									return "Warning: Could not determine the outcome of transaction %S_XID, named '%.*ls' in database '%.*ls' (with ID %d) because the coordinating database (ID %d) did not contain the outcome. The transaction was assumed to be committed.";
								case 3431:
									return "Could not recover database '%.*ls' (database ID %d) due to unresolved transaction outcomes.";
								case 3432:
									return "Warning: syslanguages is missing.";
								case 3433:
									return "Name is truncated to '%.*ls'. The maximum name length is %d.";
								case 3434:
									return "Cannot change sort order or locale. Server shutting down. Restart SQL Server to continue with sort order unchanged.";
								case 3435:
									return "Sort order or locale cannot be changed because user objects or user databases exist.";
								case 3436:
									return "Cannot rebuild index for the '%.*ls' table in the '%.*ls' database.";
								case 3437:
									return "Error recovering database '%.*ls'. Could not connect to MSDTC to check the completion status of transaction %S_XID.";
								case 3438:
									return "Database '%.*ls' (database ID %d) failed to recover because transaction first LSN is not equal to LSN in checkpoint. Contact Technical Support.";
								case 3439:
									return "Database '%.*ls' (database ID %d). The DBCC RECOVERDB statement failed due to previous errors.";
								case 3440:
									return "Database '%.*ls' (database ID %d). The DBCC RECOVERDB statement can only be run after a RESTORE statement that used the WITH NORECOVERY option.";
								case 3441:
									return "Database '%.*ls' (database ID %d). The RESTORE statement could not access file '%ls'. Error was '%ls'.";
								case 3442:
									return "Database '%.*ls' (database ID %d). The size of the undo file is insufficient.";
								case 3443:
									return "Database '%.*ls' (database ID %d) was marked for standby or read-only use, but has been modified. The RESTORE LOG statement cannot be performed.";
								case 3445:
									return "File '%ls' is not a valid undo file for database '%.*ls', database ID %d.";
								case 3446:
									return "Primary log file is not available for database '%.*ls'.  The log cannot be backed up.";
								case 3447:
									return "Could not activate or scan all of the log files for database '%.*ls'.";
								case 3448:
									return "Could not undo log record %S_LSN, for transaction ID %S_XID, on page %S_PGID, database '%.*ls' (database ID %d). Page information: LSN = %S_LSN, type = %ld. Log information: OpCode = %ld, context %ld.";
								case 3449:
									return "An error has occurred that requires SQL Server to shut down so that recovery can be performed on database ID %d.";
								case 3450:
									return "Recovery of database '%.*ls' (%d) is %d%% complete (approximately %d more seconds) (Phase %d of 3).";
								case 3451:
									return "Recovery has failed because reexecution of CREATE INDEX found inconsistencies between target filegroup '%ls' (%d) and source filegroup '%ls' (%d). Restore both filegroups before attempting further RESTORE LOG operations.";
								case 3452:
									return "Recovery of database '%.*ls' (%d) detected possible identity value inconsistency in table ID %d. Run DBCC CHECKIDENT ('%.*ls').";
								case 3453:
									return "This version cannot redo any index creation or non-logged operation done by SQL Server 7.0.  Further roll forward is not possible.";
								case 3454:
									return "Recovery is checkpointing database '%.*ls' (%d)";
								case 3455:
									return "Analysis of database '%.*ls' (%d) is %d%% complete (approximately %d more seconds)";
								case 3456:
									return "Could not redo log record %S_LSN, for transaction ID %S_XID, on page %S_PGID, database '%.*ls' (%d). Page: LSN = %S_LSN, type = %ld. Log: OpCode = %ld, context %ld, PrevPageLSN: %S_LSN.";
								default:
									if (error == 3501)
									{
										return "Could not find row in sysdatabases for database ID %d at checkpoint time.";
									}
									break;
								}
								break;
							}
						}
						else if (error <= 3632)
						{
							switch (error)
							{
							case 3505:
								return "Only the owner of database '%.*ls' can run the CHECKPOINT statement.";
							case 3506:
							case 3507:
								break;
							case 3508:
								return "Could not get an exclusive lock on the database '%.*ls'. Make sure that no other users are currently using this database, and rerun the CHECKPOINT statement.";
							case 3509:
								return "Could not set database '%.*ls' %ls read-only user mode because you could not exclusively lock the database.";
							case 3510:
								return "Database '%.*ls' cannot be changed from read-only because the primary and/or log file(s) are not writable.";
							default:
								switch (error)
								{
								case 3604:
									return "Duplicate key was ignored.";
								case 3605:
									return "Duplicate row was ignored.";
								case 3606:
									return "Arithmetic overflow occurred.";
								case 3607:
									return "Division by zero occurred.";
								case 3608:
									return "Cannot allocate a GUID for the token.";
								case 3612:
									return "%hsSQL Server Execution Times:%hs   CPU time = %lu ms,  elapsed time = %lu ms.";
								case 3613:
									return "SQL Server parse and compile time: %hs   CPU time = %lu ms, elapsed time = %lu ms.";
								case 3615:
									return "Table '%.*ls'. Scan count %d, logical reads %d, physical reads %d, read-ahead reads %d.";
								case 3618:
									return "The transaction has been terminated.";
								case 3619:
									return "Could not write a CHECKPOINT record in database ID %d because the log is out of space.";
								case 3620:
									return "Automatic checkpointing is disabled in database '%.*ls' because the log is out of space. It will continue when the database owner successfully checkpoints the database. Free up some space or extend the database and then run the CHECKPOINT statement.";
								case 3621:
									return "The statement has been terminated.";
								case 3622:
									return "A domain error occurred.";
								case 3625:
									return "'%hs' is not yet implemented.";
								case 3627:
									return "Could not create worker thread.";
								case 3628:
									return "A floating point exception occurred in the user process. Current transaction is canceled.";
								case 3629:
									return "This SQL Server has been optimized for %d concurrent queries. This limit has been exceeded by %d queries and performance may be adversely affected.";
								case 3630:
									return "Concurrency violations since %ls%s     1     2     3     4     5     6     7     8     9  10-100  >100%s%6u%6u%6u%6u%6u%6u%6u%6u%6u%8u%6u";
								case 3631:
									return "Concurrency violations will be written to the SQL Server error log.";
								case 3632:
									return "Concurrency violations will not be written to the SQL Server error log.";
								}
								break;
							}
						}
						else
						{
							switch (error)
							{
							case 3701:
								return "Cannot %S_MSG the %S_MSG '%.*ls', because it does not exist in the system catalog.";
							case 3702:
								return "Cannot drop the %S_MSG '%.*ls' because it is currently in use.";
							case 3703:
								return "Cannot detach the %S_MSG '%.*ls' because it is currently in use.";
							case 3704:
								return "User does not have permission to perform this operation on %S_MSG '%.*ls'.";
							case 3705:
								return "Cannot use DROP %ls with '%.*ls' because '%.*ls' is a %S_MSG. Use DROP %ls.";
							case 3706:
							case 3707:
							case 3709:
							case 3710:
							case 3711:
							case 3712:
							case 3713:
							case 3714:
							case 3715:
							case 3717:
							case 3719:
							case 3720:
							case 3721:
							case 3722:
							case 3730:
							case 3731:
							case 3732:
							case 3734:
							case 3735:
								break;
							case 3708:
								return "Cannot %S_MSG the %S_MSG '%.*ls' because it is a system %S_MSG.";
							case 3716:
								return "The %S_MSG '%.*ls' cannot be dropped because it is bound to one or more %S_MSG.";
							case 3718:
								return "Could not drop index '%.*ls' because the table or clustered index entry cannot be found in the sysindexes system table.";
							case 3723:
								return "An explicit DROP INDEX is not allowed on index '%.*ls'. It is being used for %ls constraint enforcement.";
							case 3724:
								return "Cannot %S_MSG the %S_MSG '%.*ls' because it is being used for replication.";
							case 3725:
								return "The constraint '%.*ls' is being referenced by table '%.*ls', foreign key constraint '%.*ls'.";
							case 3726:
								return "Could not drop object '%.*ls' because it is referenced by a FOREIGN KEY constraint.";
							case 3727:
								return "Could not drop constraint. See previous errors.";
							case 3728:
								return "'%.*ls' is not a constraint.";
							case 3729:
								return "Cannot %ls '%.*ls' because it is being referenced by object '%.*ls'.";
							case 3733:
								return "Constraint '%.*ls' does not belong to table '%.*ls'.";
							case 3736:
								return "Cannot drop the %S_MSG '%.*ls' because it is being used for distribution.";
							case 3737:
								return "Could not delete file '%ls'. See the SQL Server error log for more information.";
							case 3738:
								return "Deleting database file '%ls'.";
							case 3739:
								return "Cannot %ls the index '%.*ls' because it is not a statistics collection.";
							case 3740:
								return "Cannot drop the %S_MSG '%.*ls' because at least part of the table resides on a read-only filegroup.";
							case 3741:
								return "Cannot drop the %S_MSG '%.*ls' because at least part of the table resides on an offline filegroup.";
							default:
								switch (error)
								{
								case 3902:
									return "The COMMIT TRANSACTION request has no corresponding BEGIN TRANSACTION.";
								case 3903:
									return "The ROLLBACK TRANSACTION request has no corresponding BEGIN TRANSACTION.";
								case 3904:
									return "Cannot unsplit logical page %S_PGID in object '%.*ls', in database '%.*ls'. Both pages together contain more data than will fit on one page.";
								case 3906:
									return "Could not run BEGIN TRANSACTION in database '%.*ls' because the database is read-only.";
								case 3908:
									return "Could not run BEGIN TRANSACTION in database '%.*ls' because the database is in bypass recovery mode.";
								case 3909:
									return "Session binding token is invalid.";
								case 3910:
									return "Transaction context in use by another session.";
								case 3912:
									return "Cannot bind using an XP token while the server is not in an XP call.";
								case 3914:
									return "The data type '%s' is invalid for transaction names or savepoint names. Allowed data types are char, varchar, nchar, or nvarchar.";
								case 3915:
									return "Cannot use the ROLLBACK statement within an INSERT-EXEC statement.";
								case 3916:
									return "Cannot use the COMMIT statement within an INSERT-EXEC statement unless BEGIN TRANSACTION is used first.";
								case 3917:
									return "Session is bound to a transaction context that is in use. Other statements in the batch were ignored.";
								case 3918:
									return "Statement must be executed in the context of a user transaction.";
								case 3919:
									return "Cannot enlist in the transaction because the transaction has already been committed or rolled back.";
								case 3920:
									return "The WITH MARK option only applies to the first BEGIN TRAN WITH MARK statement. The option is ignored.";
								case 3921:
									return "Cannot get a transaction token if there is no transaction active. Reissue the statement after a transaction has been started";
								case 3922:
									return "Cannot enlist in the transaction because the transaction does not exist.";
								case 3923:
									return "Cannot use transaction marks on database '%.*ls' with bulk-logged operations that have not been backed up. The mark is ignored.";
								case 3924:
									return "The session was enlisted in an active user transaction while trying to bind to a new transaction. The session has defected from the previous user transaction.";
								case 3925:
									return "Invalid transaction mark name. The 'LSN:' prefix is reserved.";
								case 3926:
									return "The transaction active in this session has been committed or aborted by another session.";
								case 3927:
									return "The session had an active transaction when it tried to enlist in a Distributed Transaction Coordinator transaction.";
								case 3928:
									return "The marked transaction '%.*ls' failed. A Deadlock was encountered while attempting to place the mark in the log.";
								case 3929:
									return "No distributed or bound transaction is allowed in single user database.";
								}
								break;
							}
						}
					}
					else if (error <= 4038)
					{
						switch (error)
						{
						case 4003:
							return "ODS error. Server is terminating this connection.";
						case 4004:
							return "Unicode data in a Unicode-only collation or ntext data cannot be sent to clients using DB-Library (such as ISQL) or ODBC version 3.7 or earlier.";
						default:
							switch (error)
							{
							case 4015:
								return "Language requested in login '%.*ls' is not an official name on this SQL Server. Using server-wide default %.*ls instead.";
							case 4016:
								return "Language requested in 'login %.*ls' is not an official name on this SQL Server. Using user default %.*ls instead.";
							case 4017:
								return "Neither the language requested in 'login %.*ls' nor user default language %.*ls is an official language name on this SQL Server. Using server-wide default %.*ls instead.";
							case 4018:
								return "User default language %.*ls is not an official language name on this SQL Server. Using server-wide default %.*ls instead.";
							case 4019:
								return "Language requested in login '%.*ls' is not an official language name on this SQL Server. Login fails.";
							case 4020:
								return "Default date order '%.*ls' for language %.*ls is invalid. Using mdy instead.";
							case 4021:
							case 4022:
							case 4023:
							case 4024:
							case 4025:
							case 4026:
							case 4029:
								break;
							case 4027:
								return "Mount tape for %hs of database '%ls'.";
							case 4028:
								return "End of tape has been reached. Remove tape '%ls' and mount next tape for %hs of database '%ls'.";
							case 4030:
								return "The medium on device '%ls' expires on %hs and cannot be overwritten.";
							default:
								switch (error)
								{
								case 4035:
									return "Processed %d pages for database '%ls', file '%ls' on file %d.";
								case 4037:
									return "User-specified volume ID '%ls' does not match the volume ID '%ls' of the device '%ls'.";
								case 4038:
									return "Cannot find file ID %d on device '%ls'.";
								}
								break;
							}
							break;
						}
					}
					else if (error <= 4217)
					{
						switch (error)
						{
						case 4060:
							return "Cannot open database requested in login '%.*ls'. Login fails.";
						case 4061:
							return "Cannot open either database requested in login (%.*ls) or user default database. Using master database instead.";
						case 4062:
							return "Cannot open user default database. Using master database instead.";
						case 4063:
							return "Cannot open database requested in login (%.*ls). Using user default '%.*ls' instead.";
						case 4064:
							return "Cannot open user default database. Login failed.";
						default:
							switch (error)
							{
							case 4208:
								return "The statement %hs is not allowed while the recovery model is SIMPLE. Use BACKUP DATABASE or change the recovery model using ALTER DATABASE.";
							case 4212:
								return "Cannot back up the log of the master database. Use BACKUP DATABASE instead.";
							case 4214:
								return "There is no current database backup. This log backup cannot be used to roll forward a preceding database backup.";
							case 4215:
								return "The log was not truncated because records at the beginning of the log are pending replication. Ensure the Log Reader Agent is running or use sp_repldone to mark transactions as distributed.";
							case 4216:
								return "Minimally logged operations cannot be backed up when the database is unavailable.";
							case 4217:
								return "BACKUP LOG cannot modify the database because database is read-only. The backup will continue,although subsequent backups will duplicate the work of this backup.";
							}
							break;
						}
					}
					else
					{
						switch (error)
						{
						case 4301:
							return "Database in use. The system administrator must have exclusive use of the database to restore the log.";
						case 4302:
						case 4303:
						case 4307:
						case 4308:
						case 4309:
						case 4310:
						case 4311:
						case 4312:
						case 4313:
						case 4314:
						case 4315:
						case 4317:
						case 4319:
						case 4321:
							break;
						case 4304:
							return "A USER ATTENTION signal raised during RESTORE LOG is being ignored until the current restore completes.";
						case 4305:
							return "The log in this backup set begins at LSN %.*ls, which is too late to apply to the database. An earlier log backup that includes LSN %.*ls can be restored.";
						case 4306:
							return "The preceding restore operation did not specify WITH NORECOVERY or WITH STANDBY. Restart the restore sequence, specifying WITH NORECOVERY or WITH STANDBY for all but the final step.";
						case 4316:
							return "Can only RESTORE LOG in the master database if SQL Server is in single user mode.";
						case 4318:
							return "File '%ls' has been rolled forward to LSN %.*ls. This log terminates at LSN %.*ls, which is too early to apply the WITH RECOVERY option. Reissue the RESTORE LOG statement WITH NORECOVERY.";
						case 4320:
							return "File '%ls' was only partially restored by a database or file restore. The entire file must be successfully restored before applying the log.";
						case 4322:
							return "This log file contains records logged before the designated point-in-time. The database is being left in load state so you can apply another log file.";
						case 4323:
							return "The database is marked suspect. Transaction logs cannot be restored. Use RESTORE DATABASE to recover the database.";
						case 4324:
							return "Backup history older than %ls has been deleted.";
						case 4325:
							return "Could not delete entries for backup set ID '%ls'.";
						case 4326:
							return "The log in this backup set terminates at LSN %.*ls, which is too early to apply to the database. A more recent log backup that includes LSN %.*ls can be restored.";
						case 4327:
							return "The log in this backup set contains minimally logged changes. Point-in-time recovery is inhibited. RESTORE will roll forward to end of logs without recovering the database.";
						case 4328:
							return "File '%ls' is missing. Rollforward stops at log sequence number %.*ls. File is created at LSN %.*ls, dropped at LSN %.*ls. Restore transaction log beyond beyond point in time when file was dropped or restore data to be consistent with rest of database.";
						case 4329:
							return "This log file contains records logged before the designated mark. The database is being left in load state so you can apply another log file.";
						case 4330:
							return "The log in this backup set cannot be applied because it is on a recovery path inconsistent with the database.";
						case 4331:
							return "The database cannot be recovered because the files have been restored to inconsistent points in time.";
						case 4332:
							return "RESTORE LOG has been halted. To use the database in its current state, run RESTORE DATABASE %ls WITH RECOVERY.";
						case 4333:
							return "The database cannot be recovered because the log was not restored.";
						case 4334:
							return "The named mark does not identify a valid LSN.";
						default:
							switch (error)
							{
							case 4403:
								return "View or function '%.*ls' is not updatable because it contains aggregates.";
							case 4404:
								return "View or function '%.*ls' is not updatable because the definition contains the DISTINCT clause.";
							case 4405:
								return "View or function '%.*ls' is not updatable because the modification affects multiple base tables.";
							case 4406:
								return "Update or insert of view or function '%.*ls' failed because it contains a derived or constant field.";
							case 4408:
								return "The query and the views or functions in it exceed the limit of %d tables.";
							case 4413:
								return "Could not use view or function '%.*ls' because of binding errors.";
							case 4414:
								return "Could not allocate ancillary table for view or function resolution. The maximum number of tables in a query (%d) was exceeded.";
							case 4415:
								return "View '%.*ls' is not updatable because either it was created WITH CHECK OPTION or it spans a view created WITH CHECK OPTION and the target table is referenced multiple times in the resulting query.";
							case 4416:
								return "UNION ALL view '%.*ls' is not updatable because the definition contains a disallowed construct.";
							case 4417:
								return "Derived table '%.*ls' is not updatable because the definition contains a UNION operator.";
							case 4418:
								return "Derived table '%.*ls' is not updatable because it contains aggregates.";
							case 4419:
								return "Derived table '%.*ls' is not updatable because the definition contains the DISTINCT clause.";
							case 4420:
								return "Derived table '%.*ls' is not updatable because the modification affects multiple base tables.";
							case 4421:
								return "Derived table '%.*ls' is not updatable because a column of the derived table is derived or constant.";
							case 4422:
								return "View '%.*ls' has an INSTEAD OF UPDATE trigger and cannot be a target of an UPDATE FROM statement.";
							case 4423:
								return "View '%.*ls' has an INSTEAD OF DELETE trigger and cannot be a target of a DELETE FROM statement.";
							case 4424:
								return "Joined tables cannot be specified in a query containing outer join operators. View or function '%.*ls' contains joined tables.";
							case 4425:
								return "Cannot specify outer join operators in a query containing joined tables. View or function '%.*ls' contains outer join operators.";
							case 4427:
								return "The view or function '%.*ls' is not updatable because the definition contains the TOP clause.";
							case 4428:
								return "The derived table '%.*ls' is not updatable because the definition contains the TOP clause.";
							case 4429:
								return "View or function '%.*ls' contains a self-reference. Views or functions cannot reference themselves directly or indirectly.";
							case 4430:
								return "Warning: Index hints supplied for view '%.*ls' will be ignored.";
							case 4431:
								return "Partitioned view '%.*ls' is not updatable because table '%.*ls' has a timestamp column.";
							case 4432:
								return "Partitioned view '%.*ls' is not updatable because table '%.*ls' has a DEFAULT constraint.";
							case 4433:
								return "Cannot INSERT into partitioned view '%.*ls' because table '%.*ls' has an IDENTITY constraint.";
							case 4434:
								return "Partitioned view '%.*ls' is not updatable because table '%.*ls' has an INSTEAD OF trigger.";
							case 4435:
								return "Partitioned view '%.*ls' is not updatable because a value was not specified for partitioning column '%.*ls'.";
							case 4436:
								return "UNION ALL view '%.*ls' is not updatable because a partitioning column was not found.";
							case 4437:
								return "Partitioned view '%.*ls' is not updatable as the target of a bulk operation.";
							case 4438:
								return "Partitioned view '%.*ls' is not updatable because it does not deliver all columns from its member tables.";
							case 4439:
								return "Partitioned view '%.*ls' is not updatable because the source query contains references to partition table '%.*ls'.";
							case 4440:
								return "UNION ALL view '%.*ls' is not updatable because a primary key was not found on table '%.*ls'.";
							case 4441:
								return "Partitioned view '%.*ls' is not updatable because the table '%.*ls' has an index on a computed column.";
							case 4442:
								return "UNION ALL view '%.*ls' is not updatable because base table '%.*ls' is used multiple times.";
							case 4443:
								return "UNION ALL view '%.*ls' is not updatable because column '%.*ls' of base table '%.*ls' is used multiple times.";
							case 4444:
								return "UNION ALL view '%.*ls' is not updatable because the primary key of table '%.*ls' is not included in the union result.";
							case 4445:
								return "UNION ALL view '%.*ls' is not updatable because the primary key of table '%.*ls' is not unioned with primary keys of preceding tables.";
							case 4446:
								return "UNION ALL view '%.*ls' is not updatable because the definiton of column '%.*ls' of view '%.*ls' is used by another view column.";
							case 4447:
								return "View '%.*ls' is not updatable because the definition contains a set operator.";
							case 4448:
								return "Cannot INSERT into partitioned view '%.*ls' because values were not supplied for all columns.";
							case 4449:
								return "Using defaults is not allowed in views that contain a set operator.";
							case 4450:
								return "Cannot update partitioned view '%.*ls' because the definition of the view column '%.*ls' in table '%.*ls' has a IDENTITY constraint.";
							case 4451:
								return "Views referencing tables on multiple servers are not updatable on this SKU of SQL Server.";
							case 4452:
								return "Cannot UPDATE partitioning column '%.*ls' of view '%.*ls' because the table '%.*ls' has a CASCADE DELETE or CASCADE UPDATE constraint.";
							case 4453:
								return "Cannot UPDATE partitioning column '%.*ls' of view '%.*ls' because the table '%.*ls' has a INSERT, UPDATE or DELETE trigger.";
							case 4454:
								return "View '%.*ls' is not updatable because the %s statement contains a GROUP BY ALL clause.";
							case 4455:
								return "Derived table '%.*ls' is not updatable because the %s statement contains a GROUP BY ALL clause.";
							case 4501:
								return "View or function '%.*ls' has more columns defined than column names given.";
							case 4502:
								return "View or function '%.*ls' has more column names specified than columns defined.";
							case 4505:
								return "CREATE VIEW failed because column '%.*ls' in view '%.*ls' exceeds the maximum of %d columns.";
							case 4506:
								return "Column names in each view or function must be unique. Column name '%.*ls' in view or function '%.*ls' is specified more than once.";
							case 4508:
								return "Views or functions are not allowed on temporary tables. Table names that begin with '#' denote temporary tables.";
							case 4509:
								return "Could not perform CREATE VIEW because WITH %ls was specified and the view contains set operators.";
							case 4510:
								return "Could not perform CREATE VIEW because WITH %ls was specified and the view is not updatable.";
							case 4511:
								return "Create View or Function failed because no column name was specified for column %d.";
							case 4512:
								return "Cannot schema bind %S_MSG '%.*ls' because name '%.*ls' is invalid for schema binding. Names must be in two-part format and an object cannot reference itself.";
							case 4513:
								return "Cannot schema bind %S_MSG '%.*ls'. '%.*ls' is not schema bound.";
							case 4514:
								return "CREATE FUNCTION failed because a column name is not specified for column %d.";
							case 4515:
								return "CREATE FUNCTION failed because column '%.*ls' in function '%.*ls' exceeds the maximum of %d columns.";
							case 4516:
								return "Cannot schema bind function '%.*ls' because it contains an EXECUTE statement.";
							}
							break;
						}
					}
				}
				else if (error <= 5831)
				{
					if (error <= 5184)
					{
						switch (error)
						{
						case 4602:
							return "Only members of the sysadmin role can grant or revoke the CREATE DATABASE permission.";
						case 4603:
						case 4605:
						case 4607:
						case 4608:
						case 4609:
						case 4612:
						case 4614:
						case 4616:
							break;
						case 4604:
							return "There is no such user or group '%.*ls'.";
						case 4606:
							return "Granted or revoked privilege %ls is not compatible with object.";
						case 4610:
							return "You can only grant or revoke permissions on objects in the current database.";
						case 4611:
							return "To revoke grantable privileges, specify the CASCADE option with REVOKE.";
						case 4613:
							return "Grantor does not have GRANT permission.";
						case 4615:
							return "Invalid column name '%.*ls'.";
						case 4617:
							return "Cannot grant, deny or revoke permissions to or from special roles.";
						case 4618:
							return "You do not have permission to use %.*ls in the AS clause.";
						case 4619:
							return "CREATE DATABASE permission can only be granted in the master database.";
						default:
							switch (error)
							{
							case 4701:
								return "Could not truncate table '%.*ls' because this table does not exist in database '%.*ls'.";
							case 4702:
							case 4703:
							case 4704:
							case 4705:
							case 4710:
								break;
							case 4706:
								return "Could not truncate table '%.*ls' because there is not enough room in the log to record the deallocation of all the index and data pages.";
							case 4707:
								return "Could not truncate object '%.*ls' because it or one of its indexes resides on a READONLY filegroup.";
							case 4708:
								return "Could not truncate object '%.*ls' because it is not a table.";
							case 4709:
								return "You are not allowed to truncate the system table '%.*ls'.";
							case 4711:
								return "Cannot truncate table '%.*ls' because it is published for replication.";
							case 4712:
								return "Cannot truncate table '%.*ls' because it is being referenced by a FOREIGN KEY constraint.";
							default:
								switch (error)
								{
								case 4803:
									return "Received invalid row length %d from bcp client. Maximum row size is %d.";
								case 4804:
									return "Premature end-of-message while reading current row from host. Host program may have terminated.";
								case 4805:
									return "The front-end tool you are using does not support the feature of bulk insert from host. Use the proper tools for this command.";
								case 4807:
									return "Received invalid row length %d from bcp client. Minimum row size is %d.";
								case 4808:
									return "Bulk copy operations cannot trigger BULK INSERT statements.";
								case 4810:
									return "Expected the TEXT token in data stream for bulk copy of text or image data.";
								case 4811:
									return "Expected the column offset in data stream for bulk copy of text or image data.";
								case 4812:
									return "Expected the row offset in data stream for bulk copy of text or image data.";
								case 4813:
									return "Expected the text length in data stream for bulk copy of text, ntext, or image data.";
								case 4815:
									return "Received invalid column length from bcp client.";
								case 4817:
									return "Could not bulk insert. Invalid sorted column '%.*ls'. Assuming data stream is not sorted.";
								case 4818:
									return "Could not bulk insert. Sorted column '%.*ls' was specified more than once. Assuming data stream is not sorted.";
								case 4819:
									return "Could not bulk insert. Bulk data stream was incorrectly specified as sorted.";
								case 4820:
									return "Could not bulk insert. Unknown version of format file '%s'.";
								case 4821:
									return "Could not bulk insert. Error reading the number of columns from format file '%s'.";
								case 4822:
									return "Could not bulk insert. Invalid number of columns in format file '%s'.";
								case 4823:
									return "Could not bulk insert. Invalid column number in format file '%s'.";
								case 4824:
									return "Could not bulk insert. Invalid data type for column number %d in format file '%s'.";
								case 4825:
									return "Could not bulk insert. Invalid prefix for column number %d in format file '%s'.";
								case 4826:
									return "Could not bulk insert. Invalid column length for column number %d in format file '%s'.";
								case 4827:
									return "Could not bulk insert. Invalid column terminator for column number %d in format file '%s'.";
								case 4828:
									return "Could not bulk insert. Invalid destination table column number for source column %d in format file '%s'.";
								case 4829:
									return "Could not bulk insert. Error reading destination table column name for source column %d in format file '%s'.";
								case 4830:
									return "Bulk Insert: DataFileType was incorrectly specified as char. DataFileType will be assumed to be widechar because the data file has a Unicode signature.";
								case 4831:
									return "Bulk Insert: DataFileType was incorrectly specified as widechar. DataFileType will be assumed to be char because the data file does not have a Unicode signature.";
								case 4832:
									return "Bulk Insert: Unexpected end-of-file (EOF) encountered in data file.";
								case 4833:
									return "Bulk Insert: Version mismatch between the provider dynamic link library and the server executable.";
								case 4834:
									return "You do not have permission to use the BULK INSERT statement.";
								case 4835:
									return "Bulk copying into a table with computed columns is not supported for downlevel clients.";
								case 4837:
									return "Error: Cannot bulk copy into a table '%s' enabled for immediate-updating subscriptions";
								case 4838:
									return "The bulk data source does not support the SQLNUMERIC or SQLDECIMAL data types.";
								case 4839:
									return "Cannot perform bulk insert. Invalid collation name for source column %d in format file '%s'.";
								case 4840:
									return "The bulk data source provider string has an invalid %ls property value %ls.";
								case 4841:
									return "The data source name is not a simple object name.";
								case 4842:
									return "The required FormatFile property is missing from the provider string of the server.";
								case 4843:
									return "The bulk data source provider string has a syntax error ('%lc') near character position %d.";
								case 4844:
									return "The bulk data source provider string has an unsupported property name (%ls).";
								case 4845:
									return "The bulk data source provider string has a syntax error near character position %d. Expected '%lc', but found '%lc'.";
								case 4846:
									return "The bulk data provider failed to allocate memory.";
								case 4847:
									return "Bulk copying into a table with bigint columns is not supported for versions earlier than SQL Server 2000.";
								case 4848:
									return "Bulk copying into a table with sql_variant columns is not supported for versions earlier than SQL Server 2000.";
								case 4849:
									return "Could not import table '%ls'. Error %d.";
								case 4850:
									return "Data import: Table '%ls' is already locked by another user.";
								case 4851:
									return "Data import: Table '%ls' already has data. Skipping to next table.";
								case 4852:
									return "Data import: Table '%ls' does not exist or it is not a user table.";
								case 4853:
									return "%hs";
								case 4854:
									return "%hs";
								case 4860:
									return "Could not bulk insert. File '%ls' does not exist.";
								case 4861:
									return "Could not bulk insert because file '%ls' could not be opened. Operating system error code %ls.";
								case 4862:
									return "Could not bulk insert because file '%ls' could not be read. Operating system error code %ls.";
								case 4863:
									return "Bulk insert data conversion error (truncation) for row %d, column %d (%ls).";
								case 4864:
									return "Bulk insert data conversion error (type mismatch) for row %d, column %d (%ls).";
								case 4865:
									return "Could not bulk insert because the maximum number of errors (%d) was exceeded.";
								case 4866:
									return "Bulk Insert fails. Column is too long in the data file for row %d, column %d. Make sure the field terminator and row terminator are specified correctly.";
								case 4867:
									return "Bulk insert data conversion error (overflow) for row %d, column %d (%ls).";
								case 4868:
									return "Bulk Insert fails. Codepage '%d' is not installed. Install the codepage and run the command again.";
								case 4869:
									return "Bulk Insert failed. Unexpected NULL value in data file row %d, column %d. Destination column (%ls) is defined NOT NULL.";
								case 4880:
									return "Could not bulk insert. When using the FIRSTROW and LASTROW parameters, the value for FIRSTROW cannot be greater than the value for LASTROW.";
								case 4881:
									return "Note: Bulk Insert through a view may result in base table default values being ignored for NULL columns in the data file.";
								case 4882:
									return "Could not bulk insert. Prefix length, field length, or terminator required for source column %d in format file '%s'.";
								case 4901:
									return "ALTER TABLE only allows columns to be added that can contain nulls or have a DEFAULT definition specified. Column '%.*ls' cannot be added to table '%.*ls' because it does not allow nulls and does not specify a DEFAULT definition.";
								case 4902:
									return "Cannot alter table '%.*ls' because this table does not exist in database '%.*ls'.";
								case 4909:
									return "Cannot alter '%.*ls' because it is not a table.";
								case 4910:
									return "Only the owner or members of the sysadmin role can alter table '%.*ls'.";
								case 4916:
									return "Could not enable or disable the constraint. See previous errors.";
								case 4917:
									return "Constraint '%.*ls' does not exist.";
								case 4920:
									return "ALTER TABLE failed because trigger '%.*ls' on table '%.*ls' does not exist.";
								case 4921:
									return "ALTER TABLE failed because trigger '%.*ls' does not belong to table '%.*ls'.";
								case 4922:
									return "%ls %.*ls failed because one or more objects access this column.";
								case 4923:
									return "ALTER TABLE DROP COLUMN failed because '%.*ls' is the only data column in table '%.*ls'. A table must have at least one data column.";
								case 4924:
									return "%ls failed because column '%.*ls' does not exist in table '%.*ls'.";
								case 4925:
									return "ALTER TABLE ALTER COLUMN ADD ROWGUIDCOL failed because a column already exists in table '%.*ls' with ROWGUIDCOL property.";
								case 4926:
									return "ALTER TABLE ALTER COLUMN DROP ROWGUIDCOL failed because a column does not exist in table '%.*ls' with ROWGUIDCOL property.";
								case 4927:
									return "Cannot alter column '%.*ls' to be data type %.*ls.";
								case 4928:
									return "Cannot alter column '%.*ls' because it is '%ls'.";
								case 4929:
									return "Cannot alter the %S_MSG '%.*ls' because it is being published for replication.";
								case 4930:
									return "Warning: Columns added to the replicated table %S_MSG '%.*ls' will be ignored by existing articles.";
								case 4931:
									return "Cannot add columns to %S_MSG '%.*ls' because it is being published for merge replication.";
								case 4932:
									return "ALTER TABLE DROP COLUMN failed because '%.*ls' is currently replicated.";
								case 5001:
									return "User must be in the master database.";
								case 5002:
									return "Database '%.*ls' does not exist. Check sysdatabases.";
								case 5004:
									return "To use ALTER DATABASE, the database must be in a writable state in which a checkpoint can be executed.";
								case 5005:
									return "Extending database by %.2f MB on disk '%.*ls'.";
								case 5006:
									return "Could not get exclusive use of %S_MSG '%.*ls' to perform the requested operation.";
								case 5008:
									return "This ALTER DATABASE statement is not supported.";
								case 5009:
									return "ALTER DATABASE failed. Some disk names listed in the statement were not found. Check that the names exist and are spelled correctly before rerunning the statement.";
								case 5010:
									return "Log file name cannot be generated from a raw device. The log file name and path must be specified.";
								case 5011:
									return "User does not have permission to alter database '%.*ls'.";
								case 5012:
									return "The name of the primary filegroup cannot be changed.";
								case 5013:
									return "The master and model databases cannot have files added to them. ALTER DATABASE was aborted.";
								case 5014:
									return "The %S_MSG '%.*ls' does not exist in database '%.*ls'.";
								case 5015:
									return "ALTER DATABASE failed. The total size specified must be 1 MB or greater.";
								case 5016:
									return "System databases master, model, and tempdb cannot have their names changed.";
								case 5017:
									return "ALTER DATABASE failed.  Database '%.*ls' was not created with 'FOR LOAD' option.";
								case 5018:
									return "File '%.*ls' modified in sysaltfiles. Delete old file after restarting SQL Server.";
								case 5019:
									return "Cannot find entry in sysaltfiles for file '%.*ls'.";
								case 5020:
									return "The primary data or log file cannot be removed from a database.";
								case 5021:
									return "The %S_MSG name '%.*ls' has been set.";
								case 5022:
									return "Log file '%ls' for this database is already active.";
								case 5023:
									return "Database must be put in bypass recovery mode to rebuild the log.";
								case 5024:
									return "No entry found for the primary log file in sysfiles1.  Could not rebuild the log.";
								case 5025:
									return "The file '%ls' already exists. It should be renamed or deleted so that a new log file can be created.";
								case 5026:
									return "Could not create a new log file with file '%.*ls'. See previous errors.";
								case 5027:
									return "System databases master, model, and tempdb cannot have their logs rebuilt.";
								case 5028:
									return "The system could not activate enough of the database to rebuild the log.";
								case 5029:
									return "Warning: The log for database '%.*ls' has been rebuilt. Transactional consistency has been lost. DBCC CHECKDB should be run to validate physical consistency. Database options will have to be reset, and extra log files may need to be deleted.";
								case 5030:
									return "The database could not be exclusively locked to perform the operation.";
								case 5031:
									return "Cannot remove the file '%.*ls' because it is the only file in the DEFAULT filegroup.";
								case 5032:
									return "The file cannot be shrunk below page %ud until the log is backed up because it contains bulk logged pages.";
								case 5035:
									return "Filegroup '%.*ls' already exists in this database.";
								case 5036:
									return "MODIFY FILE failed. Specify logical name.";
								case 5037:
									return "MODIFY FILE failed. Do not specify physical name.";
								case 5038:
									return "MODIFY FILE failed for file \"%.*ls\". At least one property per file must be specified.";
								case 5039:
									return "MODIFY FILE failed. Specified size is less than current size.";
								case 5040:
									return "MODIFY FILE failed. Size is greater than MAXSIZE.";
								case 5041:
									return "MODIFY FILE failed. File '%.*ls' does not exist.";
								case 5042:
									return "The %S_MSG '%.*ls' cannot be removed because it is not empty.";
								case 5043:
									return "The %S_MSG '%.*ls' cannot be found in %ls.";
								case 5044:
									return "The %S_MSG '%.*ls' has been removed.";
								case 5045:
									return "The %S_MSG already has the '%ls' property set.";
								case 5046:
									return "The %S_MSG property '%ls' has been set.";
								case 5047:
									return "Cannot change the READONLY property of the PRIMARY filegroup.";
								case 5048:
									return "Cannot add, remove, or modify files in filegroup '%.*ls'. The filegroup is read-only.";
								case 5049:
									return "Cannot extend file '%ls' using this syntax as it was not created with DISK INIT. Use ALTER DATABASE MODIFY FILE.";
								case 5050:
									return "Cannot change the properties of empty filegroup '%.*ls'. The filegroup must contain at least one file.";
								case 5051:
									return "Cannot have a filegroup with the name 'DEFAULT'.";
								case 5053:
									return "The maximum of %ld filegroups per database has been exceeded.";
								case 5054:
									return "Could not cleanup worktable IAM chains to allow shrink or remove file operation.  Please try again when tempdb is idle.";
								case 5055:
									return "Cannot add, remove, or modify file '%.*ls'. The file is read-only.";
								case 5056:
									return "Cannot add, remove, or modify a file in filegroup '%.*ls' because the filegroup is offline.";
								case 5057:
									return "Cannot add, remove, or modify file '%.*ls' because it is offline.";
								case 5058:
									return "Option '%.*ls' cannot be set in database '%.*ls'.";
								case 5059:
									return "Database '%.*ls' is in transition. Try the ALTER DATABASE statement later.";
								case 5060:
									return "Nonqualified transactions are being rolled back. Estimated rollback completion: %d%%.";
								case 5061:
									return "ALTER DATABASE failed because a lock could not be placed on database '%.*ls'. Try again later.";
								case 5062:
									return "Option '%.*ls' cannot be set at the same time as another option setting.";
								case 5063:
									return "Database '%.*ls' is in warm standby. A warm-standby database is read-only.";
								case 5064:
									return "Changes to the state or options of database '%.*ls' cannot be made at this time. The database is in single-user mode, and a user is currently connected to it.";
								case 5065:
									return "Database '%.*ls' cannot be opened.";
								case 5066:
									return "Database options single user and dbo use only cannot be set at the same time.";
								case 5068:
									return "Failed to restart the current database. The current database is switched to master.";
								case 5069:
									return "ALTER DATABASE statement failed.";
								case 5070:
									return "Database state cannot be changed while other users are using the database '%.*ls'";
								case 5072:
									return "ALTER DATABASE failed. The default collation of database '%.*ls' cannot be set to %.*ls.";
								case 5073:
									return "Cannot alter collation for database '%ls' because it is READONLY, OFFLINE, or marked SUSPECT.";
								case 5074:
									return "The %S_MSG '%.*ls' is dependent on %S_MSG '%.*ls'.";
								case 5075:
									return "The %S_MSG '%.*ls' is dependent on %S_MSG.";
								case 5076:
									return "Warning: Changing default collation for database '%.*ls', which is used in replication. It is recommend that all replication database have the same default collation.";
								case 5101:
									return "You must supply parameters for the DISK %hs statement. Usage: %hs.";
								case 5102:
									return "No such statement DISK %.*ls.";
								case 5103:
									return "MAXSIZE cannot be less than SIZE for file '%ls'.";
								case 5104:
									return "File '%.*ls' already used.";
								case 5105:
									return "Device activation error. The physical file name '%.*ls' may be incorrect.";
								case 5106:
									return "Parameter '%hs' requires value of data type '%hs'.";
								case 5107:
									return "Value is wrong data type for parameter '%hs' (requires data type '%hs').";
								case 5108:
									return "Log file '%.*ls' does not match the primary file.  It may be from a different database or the log may have been rebuilt previously.";
								case 5109:
									return "No such parameter '%.*ls'.";
								case 5110:
									return "File '%.*ls' is on a network device not supported for database files.";
								case 5116:
									return "You do not have permission to run DISK statements.";
								case 5117:
									return "Could not run DISK statement. You must be in the master database to run this statement.";
								case 5122:
									return "Each disk file size must be greater than or equal to 1 MB.";
								case 5123:
									return "CREATE FILE encountered operating system error %ls while attempting to open or create the physical file '%.*ls'.";
								case 5126:
									return "The logical device '%.*ls' does not exist in sysdevices.";
								case 5146:
									return "The %hs of %d is out of range. It must be between %d and %d.";
								case 5148:
									return "Could not set the file size to the desired amount. The operating system file size limit may have been reached.";
								case 5149:
									return "MODIFY FILE encountered operating system error %ls while attempting to expand the physical file.";
								case 5150:
									return "The size of a single log file must not be greater than 2 TB.";
								case 5151:
									return "The %hs statement is obsolete and no longer supported.";
								case 5157:
									return "I/O error encountered in the writelog system function during backout.";
								case 5158:
									return "Warning: Media in device '%.*ls' may have been changed.";
								case 5159:
									return "Operating system error %.*ls on device '%.*ls' during %ls.";
								case 5160:
									return "Cannot take '%.*ls' offline because the database is in use.";
								case 5162:
									return "Cannot find '%.*ls' in sysdatabases.";
								case 5163:
									return "Cannot open '%.*ls' to take offline.";
								case 5164:
									return "Usage: DBCC DBCONTROL(dbname,ONLINE|OFFLINE)";
								case 5165:
									return "Cannot explicitly open or close master database.";
								case 5167:
									return "Database '%.*ls' is already offline.";
								case 5168:
									return "File '%.*ls' is on a network drive, which is not allowed.";
								case 5169:
									return "FILEGROWTH cannot be greater than MAXSIZE for file '%.*ls'.";
								case 5170:
									return "Cannot create file '%ls' because it already exists.";
								case 5171:
									return "%.*ls is not a primary database file.";
								case 5172:
									return "The header for file '%ls' is not a valid database file header. The %ls property is incorrect.";
								case 5173:
									return "Cannot associate files with different databases.";
								case 5174:
									return "Each file size must be greater than or equal to 512 KB.";
								case 5175:
									return "The file '%.*ls' has been expanded to prevent recovery from failing. Contact the system administrator for further assistance.";
								case 5176:
									return "The file '%.*ls' has been expanded beyond its maximum size to prevent recovery from failing. Contact the system administrator for further assistance.";
								case 5177:
									return "Encountered an unexpected error while checking the sector size for file '%.*ls'. Check the SQL Server error log for more information.";
								case 5178:
									return "Cannot use file '%.*ls' because it was originally formatted with sector size %d and is now on a device with sector size %d.";
								case 5179:
									return "Cannot use file '%.*ls', which is on a device with sector size %d. SQL Server supports a maximum sector size of 4096 bytes.";
								case 5180:
									return "Could not open FCB for invalid file ID %d in database '%.*ls'.";
								case 5181:
									return "Could not restart database '%.*ls'. Reverting back to old status.";
								case 5182:
									return "New log file '%.*ls' was created.";
								case 5183:
									return "File '%ls' cannot be created. Use WITH MOVE to specify a usable physical file name.";
								case 5184:
									return "Cannot use file '%.*ls' for clustered server. Only formatted files on which the cluster resource of the server has a dependency can be used.";
								}
								break;
							}
							break;
						}
					}
					else if (error <= 5703)
					{
						if (error == 5600)
						{
							return "The Cross Database Chaining option cannot be set to the specified value on the specified database.";
						}
						switch (error)
						{
						case 5701:
							return "Changed database context to '%.*ls'.";
						case 5702:
							return "SQL Server is terminating this process.";
						case 5703:
							return "Changed language setting to %.*ls.";
						}
					}
					else
					{
						switch (error)
						{
						case 5803:
							return "Unknown config number (%d) in sysconfigures.";
						case 5804:
							return "Character set, sort order, or collation cannot be changed because at least one database is not writable.";
						case 5805:
							return "Too few locks specified. Minimum %d.";
						case 5806:
						case 5811:
							break;
						case 5807:
							return "Recovery intervals above %d minutes not recommended. Use the RECONFIGURE WITH OVERRIDE statement to force this configuration.";
						case 5808:
							return "Ad hoc updates to system catalogs not recommended. Use the RECONFIGURE WITH OVERRIDE statement to force this configuration.";
						case 5809:
							return "Average time slices above %d milliseconds not recommended. Use the RECONFIGURE WITH OVERRIDE statement to force this configuration.";
						case 5810:
							return "Valid values for the fill factor are 0 to 100.";
						case 5812:
							return "You do not have permission to run the RECONFIGURE statement.";
						default:
							switch (error)
							{
							case 5823:
								return "Cannot reconfigure SQL Server to use sort order ID %d, because the row for that sort order does not exist in syscharsets.";
							case 5828:
								return "User connections are limited to %d.";
							case 5829:
								return "The specified user options value is invalid.";
							case 5830:
								return "The default collation for SQL Server has been reconfigured. Restart SQL Server to rebuild the table indexes on columns of character data types.";
							case 5831:
								return "Minimum server memory value (%d) must be less than or equal to the maximum value (%d).";
							}
							break;
						}
					}
				}
				else if (error <= 6121)
				{
					if (error == 5904)
					{
						return "Background checkpoint process suspended until locks are available.";
					}
					switch (error)
					{
					case 6001:
						return "SHUTDOWN is waiting for %d process(es) to complete.";
					case 6002:
						return "SHUTDOWN is in progress. Log off.";
					case 6003:
						break;
					case 6004:
						return "User does not have permission to perform this action.";
					case 6005:
						return "SHUTDOWN is in progress.";
					case 6006:
						return "Server shut down by request.";
					case 6007:
						return "The SHUTDOWN statement cannot be executed within a transaction or by a stored procedure.";
					default:
						switch (error)
						{
						case 6101:
							return "Process ID %d is not a valid process ID. Choose a number between 1 and %d.";
						case 6102:
							return "User does not have permission to use the KILL statement.";
						case 6103:
							return "Could not do cleanup for the killed process. Received message %d.";
						case 6104:
							return "Cannot use KILL to kill your own process.";
						case 6106:
							return "Process ID %d is not an active process ID.";
						case 6107:
							return "Only user processes can be killed.";
						case 6108:
							return "KILL SPID WITH COMMIT/ABORT is not supported by Microsoft SQL Server 2000. Use Microsoft Distributed Transaction Coordinator to resolve distributed transactions.";
						case 6109:
							return "SPID %d: transaction rollback in progress. Estimated rollback completion: %d%%. Estimated time remaining: %d seconds.";
						case 6110:
							return "The distributed transaction with UOW %s does not exist.";
						case 6111:
							return "Another user has decided a different outcome for the distributed transaction associated with UOW %s.";
						case 6112:
							return "Distributed transaction with UOW %s is in prepared state. Only Microsoft Distributed Transaction Coordinator can resolve this transaction. KILL command failed.";
						case 6113:
							return "The distributed transaction associated with UOW %s is in PREPARE state. Use KILL UOW WITH COMMIT/ABORT syntax to kill the transaction instead.";
						case 6114:
							return "Distributed transaction with UOW %s is being used by another user. KILL command failed.";
						case 6115:
							return "KILL command cannot be used inside user transactions.";
						case 6116:
							return "KILL command failed.";
						case 6117:
							return "There is a connection associated with the distributed transaction with UOW %s. First, kill the connection using KILL SPID syntax.";
						case 6118:
							return "The distributed transaction associated with UOW %s is not in PREPARED state. Use KILL UOW to kill the transaction instead.";
						case 6119:
							return "Distributed transaction with UOW %s is rolling back: estimated rollback completion: %d%%, estimated time left %d seconds.";
						case 6120:
							return "Status report cannot be obtained. Rollback operation for Process ID %d is not in progress.";
						case 6121:
							return "Status report cannot be obtained. Rollback operation for UOW %s is not in progress.";
						}
						break;
					}
				}
				else if (error <= 6625)
				{
					if (error == 6401)
					{
						return "Cannot roll back %.*ls. No transaction or savepoint of that name was found.";
					}
					switch (error)
					{
					case 6600:
						return "XML error: %.*ls";
					case 6601:
						return "XML parser returned the error code %d from line number %d, source '%.*ls'.";
					case 6602:
						return "The error description is '%.*ls'.";
					case 6603:
						return "XML parsing error: %.*ls";
					case 6604:
						return "XML stored procedures are not supported in fibers mode.";
					case 6605:
						return "%.*ls: Failed to obtain an IPersistStream interface on the XML text.";
					case 6606:
						return "%.*ls: Failed to save the XML text stream. The server resources may be too low.";
					case 6607:
						return "%.*ls: The value supplied for parameter number %d is invalid.";
					case 6608:
						return "Failed to instantiate class '%ls'. Make sure Msxml2.dll exists in the SQL Server installation.";
					case 6609:
						return "Column '%ls' contains an invalid data type. Valid data types are char, varchar, nchar, nvarchar, text, and ntext.";
					case 6610:
						return "Failed to load Msxml2.dll.";
					case 6612:
						return "Invalid data type for the column indicated by the parameter '%ls'. Valid data types are int, bigint, smallint, and tinyint.";
					case 6613:
						return "Specified value '%ls' already exists.";
					case 6614:
						return "Value specified for column '%ls' is the same for column '%ls'. An element cannot be its own parent.";
					case 6615:
						return "Invalid data type is specified for column '%ls'. Valid data types are int, bigint, smallint, and tinyint.";
					case 6616:
						return "Parameter '%ls' is required when the parent of the element to be added is missing and must be inserted.";
					case 6617:
						return "The specified edge table has an invalid format. Column '%ls' is missing or has an invalid data type.";
					case 6618:
						return "Column '%ls' in the specified edge table has an invalid or null value.";
					case 6619:
						return "XML node of type %d named '%ls' cannot be created .";
					case 6620:
						return "XML attribute or element cannot be created for column '%ls'.";
					case 6621:
						return "XML encoding or decoding error occurred with object name '%.*ls'.";
					case 6622:
						return "Invalid data type for column '%ls'. Data type cannot be text, ntext, image, or binary.";
					case 6623:
						return "Column '%ls' contains an invalid data type. Valid data types are char, varchar, nchar, and nvarchar.";
					case 6624:
						return "XML document could not be created because server memory is low. Use sp_xml_removedocument to release XML documents.";
					case 6625:
						return "Could not convert the value for OPENXML column '%ls' to sql_variant data type. The value is too long. Change the data type of this column to text, ntext or image.";
					}
				}
				else
				{
					switch (error)
					{
					case 6800:
						return "FOR XML AUTO requires at least one table for generating XML tags. Use FOR XML RAW or add a FROM clause with a table name.";
					case 6801:
						return "FOR XML EXPLICIT requires at least three columns, including the tag column, the parent column, and at least one data column.";
					case 6802:
						return "FOR XML EXPLICIT query contains the invalid column name '%.*ls'. Use the TAGNAME!TAGID!ATTRIBUTENAME[!..] format where TAGID is a positive integer.";
					case 6803:
						return "FOR XML EXPLICIT requires the first column to hold positive integers that represent XML tag IDs.";
					case 6804:
						return "FOR XML EXPLICIT requires the second column to hold NULL or nonnegative integers that represent XML parent tag IDs.";
					case 6805:
						return "FOR XML EXPLICIT stack overflow occurred. Circular parent tag relationships are not allowed.";
					case 6806:
						return "Undeclared tag ID %d is used in a FOR XML EXPLICIT query.";
					case 6807:
						return "Undeclared parent tag ID %d is used in a FOR XML EXPLICIT query.";
					case 6808:
						return "XML tag ID %d could not be added. The server memory resources may be low.";
					case 6809:
						return "Unnamed column or table names cannot be used as XML identifiers. Name unnamed columns using AS in the SELECT statement.";
					case 6810:
						return "Column name '%.*ls' is repeated. The same attribute cannot be generated more than once on the same XML tag.";
					case 6811:
						return "FOR XML is incompatible with COMPUTE expressions.  Remove the COMPUTE expression.";
					case 6812:
						return "XML tag ID %d that was originally declared as '%.*ls' is being redeclared as '%.*ls'.";
					case 6813:
						return "FOR XML EXPLICIT cannot combine multiple occurrences of ID, IDREF, IDREFS, NMTOKEN, and/or NMTOKENS in column name '%.*ls'.";
					case 6814:
						return "In the FOR XML EXPLICIT clause, ID, IDREF, IDREFS, NMTOKEN, and NMTOKENS require attribute names in '%.*ls'.";
					case 6815:
						return "In the FOR XML EXPLICIT clause, ID, IDREF, IDREFS, NMTOKEN, and NMTOKENS attributes cannot be hidden in '%.*ls'.";
					case 6816:
						return "In the FOR XML EXPLICIT clause, ID, IDREF, IDREFS, NMTOKEN, and NMTOKENS attributes cannot be generated as CDATA, XML, or XMLTEXT in '%.*ls'.";
					case 6817:
						return "FOR XML EXPLICIT cannot combine multiple occurrences of ELEMENT, XML, XMLTEXT, and CDATA in column name '%.*ls'.";
					case 6818:
						return "In the FOR XML EXPLICIT clause, CDATA attributes must be unnamed in '%.*ls'.";
					case 6819:
						return "The FOR XML clause is not allowed in a %ls statement.";
					case 6820:
						return "FOR XML EXPLICIT requires column %d to be named '%ls' instead of '%.*ls'.";
					case 6821:
						return "GROUP BY and aggregate functions are currently not supported with FOR XML AUTO.";
					case 6822:
					case 6823:
						break;
					case 6824:
						return "In the FOR XML EXPLICIT clause, mode '%.*ls' in a column name is invalid.";
					case 6825:
						return "ELEMENTS mode requires FOR XML AUTO.";
					case 6826:
						return "Every IDREFS or NMTOKENS column in a FOR XML EXPLICIT query must appear in a separate SELECT clause, and the instances must be ordered directly after the element to which they belong.";
					case 6827:
						return "FOR XML EXPLICIT queries allow only one XMLTEXT column per tag. Column '%.*ls' declares another XMLTEXT column that is not permitted.";
					case 6828:
						return "XMLTEXT column '%.*ls' must be of a string data type.";
					case 6829:
						return "FOR XML EXPLICIT and RAW modes currently do not support addressing binary data as URLs in column '%.*ls'. Remove the column, or use the BINARY BASE64 mode, or create the URL directly using the 'dbobject/TABLE[@PK1=\"V1\"]/@COLUMN' syntax.";
					case 6830:
						return "FOR XML AUTO could not find the table owning the following column '%.*ls' to create a URL address for it. Remove the column, or use the BINARY BASE64 mode, or create the URL directly using the 'dbobject/TABLE[@PK1=\"V1\"]/@COLUMN' syntax.";
					case 6831:
						return "FOR XML AUTO requires primary keys to create references for '%.*ls'. Select primary keys, or use BINARY BASE64 to obtain binary data in encoded form if no primary keys exist.";
					case 6832:
						return "FOR XML AUTO cannot generate a URL address for binary data if a primary key is also binary.";
					case 6833:
						return "Parent tag ID %d is not among the open tags. FOR XML EXPLICIT requires parent tags to be opened first. Check the ordering of the result set.";
					case 6834:
						return "XMLTEXT field '%.*ls' contains an invalid XML document. Check the root tag and its attributes.";
					case 6835:
						return "FOR XML EXPLICIT field '%.*ls' can specify the directive HIDE only once.";
					case 6836:
						return "FOR XML EXPLICIT requires attribute-centric IDREFS or NMTOKENS field '%.*ls' to precede element-centric IDREFS/NMTOKEN fields.";
					case 6837:
						return "The XMLTEXT document attribute that starts with '%.*ls' is too long. Maximum length is %d.";
					case 6838:
						return "Attribute-centric IDREFS or NMTOKENS field not supported on tags having element-centric field '%.*ls' of type TEXT/NTEXT or IMAGE.  Either specify ELEMENT on IDREFS/NMTOKENS field or remove the ELEMENT directive.";
					case 6839:
						return "FOR XML EXPLICIT does not support XMLTEXT field on tag '%.*ls' that has IDREFS or NMTOKENS fields.";
					case 6840:
						return "XMLDATA does not support namespace elements or attributes such as '%.*ls'. Run the SELECT FOR XML statement without XMLDATA or remove the namespace prefix declaration.";
					default:
						switch (error)
						{
						case 7000:
							return "OPENXML document handle parameter must be of data type int.";
						case 7001:
							return "OPENXML flags parameter must be of data type int.";
						case 7002:
							return "OPENXML XPath must be of a string data type, such as nvarchar.";
						case 7003:
							return "Only one OPENXML column can be of type %ls.";
						case 7004:
							return "OPENXML does not support retrieving schema from remote tables, as in '%.*ls'.";
						case 7005:
							return "OPENXML requires a metaproperty namespace to be declared if 'mp' is used for another namespace in sp_xml_preparedocument.";
						case 7006:
							return "OPENXML encountered a problem identifying the metaproperty namespace prefix. Consider removing the namespace parameter from the corresponding sp_xml_preparedocument statement.";
						case 7007:
							return "OPENXML encountered unknown metaproperty '%.*ls'.";
						case 7008:
							return "The OPENXML EDGETABLE is incompatible with the XMLTEXT OVERFLOW flag.";
						case 7009:
							return "OPENXML allows only one metaproperty namespace prefix declaration in sp_xml_preparedocument.";
						}
						break;
					}
				}
			}
			else if (error <= 17561)
			{
				if (error <= 11109)
				{
					if (error <= 8199)
					{
						if (error <= 7214)
						{
							switch (error)
							{
							case 7101:
								return "You cannot use a text pointer for a table with option 'text in row' set to ON.";
							case 7102:
								return "SQL Server Internal Error. Text manager cannot continue with current statement.";
							case 7103:
								return "You cannot set option 'text in row' for table %s.";
							case 7104:
								return "Offset or size type is invalid. Must be int or smallint data type.";
							case 7105:
								return "Page %S_PGID, slot %d for text, ntext, or image node does not exist.";
							case 7106:
								return "You cannot update a blob with a read-only text pointer";
							case 7107:
								return "You can have only 1,024 in-row text pointers in one transaction";
							case 7108:
							case 7109:
							case 7110:
							case 7111:
							case 7112:
							case 7113:
							case 7114:
							case 7115:
							case 7117:
							case 7118:
							case 7119:
							case 7120:
							case 7121:
							case 7129:
							case 7131:
							case 7132:
							case 7134:
							case 7136:
							case 7140:
								break;
							case 7116:
								return "Offset %d is not in the range of available text, ntext, or image data.";
							case 7122:
								return "Invalid text, ntext, or image pointer type. Must be binary(16).";
							case 7123:
								return "Invalid text, ntext, or image pointer value %hs.";
							case 7124:
								return "The offset and length specified in the READTEXT statement is greater than the actual data length of %ld.";
							case 7125:
								return "The text, ntext, or image pointer value conflicts with the column name specified.";
							case 7126:
								return "The text, ntext, or image pointer value references a data page with an invalid text, ntext, or image status.";
							case 7127:
								return "The text, ntext, or image pointer value references a data page with an invalid timestamp.";
							case 7128:
								return "The text, ntext, or image pointer value references a data page that is no longer allocated.";
							case 7130:
								return "%ls WITH NO LOG is not valid at this time. Use sp_dboption to set the 'select into/bulkcopy' option on for database '%.*ls'.";
							case 7133:
								return "NULL textptr (text, ntext, or image pointer) passed to %ls function.";
							case 7135:
								return "Deletion length %ld is not in the range of available text, ntext, or image data.";
							case 7137:
								return "%s is not allowed because the column is being processed by a concurrent snapshot and is being replicated to a non-SQL Server Subscriber or Published in a publication allowing Data Transformation Services (DTS).";
							case 7138:
								return "The WRITETEXT statement is not allowed because the column is being replicated with Data Transformation Services (DTS).";
							case 7139:
								return "Length of text, ntext, or image data (%ld) to be replicated exceeds configured maximum %ld.";
							case 7141:
								return "Must create orphaned text inside a user transaction.";
							case 7142:
								return "Must drop orphaned text before committing the transaction.";
							case 7143:
								return "Invalid locator de-referenced.";
							default:
								switch (error)
								{
								case 7201:
									return "Could not execute procedure on remote server '%.*ls' because SQL Server is not configured for remote access. Ask your system administrator to reconfigure SQL Server to allow remote access.";
								case 7202:
									return "Could not find server '%.*ls' in sysservers. Execute sp_addlinkedserver to add the server to sysservers.";
								default:
									switch (error)
									{
									case 7212:
										return "Could not execute procedure '%.*ls' on remote server '%.*ls'.";
									case 7213:
										return "Could not set up parameter for remote server '%.*ls'.";
									case 7214:
										return "Remote procedure time out of %d seconds exceeded. Remote procedure '%.*ls' is canceled.";
									}
									break;
								}
								break;
							}
						}
						else if (error <= 7419)
						{
							if (error == 7221)
							{
								return "Could not relay results of procedure '%.*ls' from remote server '%.*ls'.";
							}
							switch (error)
							{
							case 7300:
								return "OLE DB error trace [%ls].";
							case 7301:
								return "Could not obtain a required interface from OLE DB provider '%ls'.";
							case 7302:
								return "Could not create an instance of OLE DB provider '%ls'.";
							case 7303:
								return "Could not initialize data source object of OLE DB provider '%ls'. %ls";
							case 7304:
								return "Could not create a new session on OLE DB provider '%ls'.";
							case 7305:
								return "Could not create a statement object using OLE DB provider '%ls'.";
							case 7306:
								return "Could not open table '%ls' from OLE DB provider '%ls'. %ls";
							case 7307:
								return "Could not obtain the data source of a session from OLE DB provider '%ls'. This action must be supported by the provider.";
							case 7310:
								return "Could not obtain the schema options for OLE DB provider '%ls'. The provider supports the interface, but returns a failure code when it is used.";
							case 7311:
								return "Could not obtain the schema rowset for OLE DB provider '%ls'. The provider supports the interface, but returns a failure code when it is used.";
							case 7312:
								return "Invalid use of schema and/or catalog for OLE DB provider '%ls'. A four-part name was supplied, but the provider does not expose the necessary interfaces to use a catalog and/or schema.";
							case 7313:
								return "Invalid schema or catalog specified for provider '%ls'.";
							case 7314:
								return "OLE DB provider '%ls' does not contain table '%ls'.  The table either does not exist or the current user does not have permissions on that table.";
							case 7315:
								return "OLE DB provider '%ls' contains multiple tables that match the name '%ls'.";
							case 7316:
								return "Could not use qualified table names (schema or catalog) with OLE DB provider '%ls' because it does not implement required functionality.";
							case 7317:
								return "OLE DB provider '%ls' returned an invalid schema definition.";
							case 7318:
								return "OLE DB provider '%ls' returned an invalid column definition.";
							case 7319:
								return "OLE DB provider '%ls' returned a '%ls' index '%ls' with incorrect bookmark ordinal %d.";
							case 7320:
								return "Could not execute query against OLE DB provider '%ls'. %ls";
							case 7321:
								return "An error occurred while preparing a query for execution against OLE DB provider '%ls'. %ls";
							case 7322:
								return "A failure occurred while giving parameter information to OLE DB provider '%ls'. %ls";
							case 7323:
								return "An error occurred while submitting the query text to OLE DB provider '%ls'. %ls";
							case 7330:
								return "Could not fetch a row from OLE DB provider '%ls'. %ls";
							case 7331:
								return "Rows from OLE DB provider '%ls' cannot be released. %ls";
							case 7332:
								return "Could not rescan the result set from OLE DB provider '%ls'. %ls";
							case 7333:
								return "Could not fetch a row using a bookmark from OLE DB provider '%ls'. %ls";
							case 7340:
								return "Could not create a column accessor for OLE DB provider '%ls'. %ls";
							case 7341:
								return "Could not get the current row value of column '%ls.%ls' from the OLE DB provider '%ls'. %ls";
							case 7342:
								return "Unexpected NULL value returned for column '%ls.%ls' from the OLE DB provider '%ls'. This column cannot be NULL.";
							case 7343:
								return "OLE DB provider '%ls' could not %ls table '%ls'. %ls";
							case 7344:
								return "OLE DB provider '%ls' could not %ls table '%ls' because of column '%ls'. %ls";
							case 7345:
								return "OLE DB provider '%ls' could not delete from table '%ls'. %ls";
							case 7346:
								return "Could not get the data of the row from the OLE DB provider '%ls'. %ls";
							case 7347:
								return "OLE DB provider '%ls' returned an unexpected data length for the fixed-length column '%ls.%ls'. The expected data length is %ls, while the returned data length is %ls.";
							case 7348:
								return "OLE DB provider '%ls' could not set range for table '%ls'.%ls";
							case 7349:
								return "OLE DB provider '%ls' could not set range for table '%ls' because of column '%ls'.%ls";
							case 7350:
								return "Could not get the column information from the OLE DB provider '%ls'.";
							case 7351:
								return "OLE DB provider '%ls' could not map ordinals for one or more columns of object '%ls'.";
							case 7352:
								return "OLE DB provider '%ls' supplied inconsistent metadata. The object '%ls' was missing expected column '%ls'.";
							case 7353:
								return "OLE DB provider '%ls' supplied inconsistent metadata. An extra column was supplied during execution that was not found at compile time.";
							case 7354:
								return "OLE DB provider '%ls' supplied invalid metadata for column '%ls'. %ls";
							case 7355:
								return "OLE DB provider '%ls' supplied inconsistent metadata for a column. The name was changed at execution time.";
							case 7356:
								return "OLE DB provider '%ls' supplied inconsistent metadata for a column. Metadata information was changed at execution time.";
							case 7357:
								return "Could not process object '%ls'. The OLE DB provider '%ls' indicates that the object has no columns.";
							case 7358:
								return "Could not execute query. The OLE DB provider '%ls' did not provide an appropriate interface to access the text, ntext, or image column '%ls.%ls'.";
							case 7359:
								return "The OLE DB provider '%ls' reported a schema version for table '%ls' that changed between compilation and execution.";
							case 7360:
								return "Could not get the length of a storage object from the OLE DB provider '%ls' for table '%ls', column '%ls'.";
							case 7361:
								return "Could not read a storage object from the OLE DB provider '%ls', for table '%ls', column '%ls'.";
							case 7362:
								return "The OLE DB provider '%ls' reported different meta data at run time for table '%ls' column '%ls'.";
							case 7365:
								return "Could not obtain optional metadata columns of columns rowset from the OLE DB provider '%ls'.";
							case 7366:
								return "Could not obtain columns rowset from OLE DB provider '%ls'. The provider supports the interface, but returns a failure code when used.";
							case 7367:
								return "The OLE DB provider '%ls' supports column-level collation, but failed to provide metadata column '%ls' at run time.";
							case 7368:
								return "The OLE DB provider '%ls' supports column-level collation, but failed to provide collation data for column '%ls'.";
							case 7369:
								return "The OLE DB provider '%ls' provided invalid collation. %ls.";
							case 7370:
								return "One or more properties could not be set on the query for OLE DB provider '%ls'. %ls";
							case 7371:
								return "One or more properties could not be set on the table for OLE DB provider '%ls'.";
							case 7372:
								return "Cannot get properties from OLE DB provider '%ls'.";
							case 7373:
								return "Could not set the initialization properties for the OLE DB provider '%ls'.";
							case 7374:
								return "Could not set the session properties for the OLE DB provider '%ls'.";
							case 7375:
								return "Could not open index '%ls' on table '%ls' from OLE DB provider '%ls'. %ls";
							case 7376:
								return "Could not enforce the remote join hint for this query.";
							case 7377:
								return "Cannot specify an index or locking hint for a remote data source.";
							case 7378:
								return "The update/delete operation requires a unique key or a clustered index on the remote table.";
							case 7379:
								return "OLE DB provider '%ls' returned an unexpected '%ls' for the decimal/numeric column '%ls.%ls'. The expected data length is '%ls', while the returned data length is '%ls'.";
							case 7390:
								return "The requested operation could not be performed because the OLE DB provider '%ls' does not support the required transaction interface.";
							case 7391:
								return "The operation could not be performed because the OLE DB provider '%ls' was unable to begin a distributed transaction.";
							case 7392:
								return "Could not start a transaction for OLE DB provider '%ls'.";
							case 7393:
								return "OLE DB provider '%ls' reported an error aborting the current transaction.";
							case 7394:
								return "OLE DB provider '%ls' reported an error committing the current transaction.";
							case 7395:
								return "Unable to start a nested transaction for OLE DB provider '%ls'.  A nested transaction was required because the XACT_ABORT option was set to OFF.";
							case 7399:
								return "OLE DB provider '%ls' reported an error. %ls";
							case 7401:
								return "Cannot create OLE DB provider enumeration object installed with SQL Server. Verify installation.";
							case 7403:
								return "Could not locate registry entry for OLE DB provider '%ls'.";
							case 7404:
								return "The server could not load DCOM.";
							case 7405:
								return "Heterogeneous queries require the ANSI_NULLS and ANSI_WARNINGS options to be set for the connection. This ensures consistent query semantics. Enable these options and then reissue your query.";
							case 7410:
								return "Remote access not allowed for Windows NT user activated by SETUSER.";
							case 7411:
								return "Server '%.*ls' is not configured for %ls.";
							case 7413:
								return "Could not perform a Windows NT authenticated login because delegation is not available.";
							case 7414:
								return "Invalid number of parameters. Rowset '%ls' expects %d parameter(s).";
							case 7415:
								return "Ad hoc access to OLE DB provider '%ls' has been denied. You must access this provider through a linked server.";
							case 7416:
								return "Access to the remote server is denied because no login-mapping exists.";
							case 7417:
								return "GROUP BY ALL is not supported in queries that access remote tables if there is also a WHERE clause in the query.";
							case 7418:
								return "Text, image, or ntext column was too large to send to the remote data source due to the storage interface used by the provider.";
							case 7419:
								return "Lazy schema validation error. Linked server schema version has changed. Re-run the query.";
							}
						}
						else
						{
							switch (error)
							{
							case 7601:
								return "Cannot use a CONTAINS or FREETEXT predicate on %S_MSG '%.*ls' because it is not full-text indexed.";
							case 7602:
								return "The Full-Text Service (Microsoft Search) is not available. The system administrator must start this service.";
							case 7603:
								return "Syntax error in search condition, or empty or null search condition '%ls'.";
							case 7604:
								return "Full-text operation failed due to a time out.";
							case 7605:
								return "Full-text catalog '%ls' has been lost. Use sp_fulltext_catalog to rebuild and to repopulate this full-text catalog.";
							case 7606:
								return "Could not find full-text index for database ID %d, table ID %d. Use sp_fulltext_table to deactivate then activate this index.";
							case 7607:
								return "Search on full-text catalog '%ls' for database ID %d, table ID %d with search condition '%ls' failed with unknown result (%x).";
							case 7608:
								return "An unknown full-text failure (%x) occurred in function %hs on full-text catalog '%ls'.";
							case 7609:
								return "Full-Text Search is not installed, or a full-text component cannot be loaded.";
							case 7610:
								return "Access is denied to '%ls', or the path is invalid. Full-text search was not installed properly.";
							case 7611:
								return "Warning: Request to start a population in full-text catalog '%ls' ignored because a population is currently active for this full-text catalog.";
							case 7612:
								return "%d is not a valid value for full-text system resource usage.";
							case 7613:
								return "Cannot drop index '%.*ls' because it enforces the full-text key for table '%.*ls'.";
							case 7614:
								return "Cannot alter or drop column '%.*ls' because it is enabled for Full-Text Search.";
							case 7615:
								return "A CONTAINS or FREETEXT predicate can only operate on one table. Qualify the use of * with a table name.";
							case 7616:
								return "Full-Text Search is not enabled for the current database. Use sp_fulltext_database to enable full-text search for the database.";
							case 7617:
								return "Query does not reference the full-text indexed table.";
							case 7618:
								return "%d is not a valid value for a full-text connection time out.";
							case 7619:
								return "Execution of a full-text operation failed. %ls";
							case 7620:
								return "Conversion to data type %ls failed for full-text search key value 0x%ls.";
							case 7621:
								return "Invalid use of full-text predicate in the HAVING clause.";
							case 7622:
								return "Full-text catalog '%ls' lacks sufficient disk space to complete this operation.";
							case 7623:
								return "Full-text query failed because full-text catalog '%ls' is not yet ready for queries.";
							case 7624:
								return "Full-text catalog '%ls' is in a unusable state. Drop and re-create this full-text catalog.";
							case 7625:
								return "Full-text table has more than one LCID among its full-text indexed columns.";
							case 7626:
								return "The top_n_by_rank argument ('%d') must be greater than zero.";
							case 7627:
								return "Full-text catalog in directory '%ls' for clustered server cannot be created. Only directories on a disk in the cluster group of the server can be used.";
							case 7628:
								return "Cannot copy Schema.txt to '%.*ls' because access is denied or the path is invalid. Full-text search was not installed properly.";
							case 7629:
								return "Cannot open or query registry key '%.*ls'.";
							case 7630:
								return "Syntax error occurred near '%.*ls' in search condition '%.*ls'.";
							case 7631:
								return "Syntax error occurred near '%.*ls'. Expected '%.*ls' in search condition '%.*ls'.";
							case 7632:
								return "The value of the Weight argument must be between 0.0 and 1.0.";
							case 7633:
								return "The syntax <content search condition> OR NOT <content boolean term> is not allowed.";
							case 7634:
								return "Stack overflow occurred in parsing search condition '%.*ls'.";
							case 7635:
								return "The Microsoft Search service cannot be administered under the present user account";
							case 7636:
								return "Warning: Request to start a full-text index population on table '%ls' is ignored because a population is currently active for this table.";
							case 7637:
								return "Value %d is not valid for full-text data time-out.";
							case 7638:
								return "Warning: Request to stop change tracking has deleted all changes tracked on table '%ls'.";
							case 7639:
								return "Cannot use a full-text predicate on %S_MSG '%.*ls' because it is not located on the local server.";
							case 7640:
								return "Warning: Request to stop tracking changes on table '%ls' will not stop population currently in progress on the table.";
							case 7641:
								return "Full-Text catalog '%ls' does not exist.";
							case 7642:
								return "A full-text catalog named '%ls' already exists in this database.";
							case 7643:
								return "Your search generated too many results. Please perform a more specific search.";
							default:
								switch (error)
								{
								case 7905:
									return "The object specified is neither a table nor a constraint";
								case 7908:
									return "The table '%.*ls' was created with the NO_LOG option.";
								case 7910:
									return "Repair: Page %S_PGID has been allocated to object ID %d, index ID %d.";
								case 7911:
									return "Repair: Page %S_PGID has been deallocated from object ID %d, index ID %d.";
								case 7912:
									return "Repair: Extent %S_PGID has been allocated to object ID %d, index ID %d.";
								case 7913:
									return "Repair: Extent %S_PGID has been deallocated from object ID %d, index ID %d.";
								case 7914:
									return "Repair: %ls page at %S_PGID has been rebuilt.";
								case 7915:
									return "Repair: IAM chain for object ID %d, index ID %d, has been truncated before page %S_PGID and will be rebuilt.";
								case 7916:
									return "Repair: Deleted record for object ID %d, index ID %d, on page %S_PGID, slot %d. Indexes will be rebuilt.";
								case 7917:
									return "Repair: Converted forwarded record for object ID %d, index ID %d, at page %S_PGID, slot %d to a data row.";
								case 7918:
									return "Repair: Page %S_PGID next and %S_PGID previous pointers have been set to match each other in object ID %d, index ID %d.";
								case 7919:
									return "Repair statement not processed. Database needs to be in single user mode.";
								case 7920:
									return "Processed %ld entries in sysindexes for database ID %d.";
								case 7922:
									return "***************************************************************";
								case 7923:
									return "Table %.*ls                Object ID %ld.";
								case 7924:
									return "Index ID %ld. FirstIAM %S_PGID. Root %S_PGID. Dpages %ld.";
								case 7925:
									return "Index ID %d. %ld pages used in %ld dedicated extents.";
								case 7927:
									return "Total number of extents is %ld.";
								case 7932:
									return "The indexes for '%.*ls' are already correct. They will not be rebuilt.";
								case 7933:
									return "One or more indexes contain errors. They will be rebuilt.";
								case 7934:
									return "The table '%.*ls' has no indexes.";
								case 7935:
									return "REINDEX received an exception. Statement terminated.";
								case 7937:
									return "The data in table '%.*ls' is possibly inconsistent. REINDEX terminated. Run DBCC CHECKTABLE and report errors to your system administrator.";
								case 7939:
									return "Cannot detach database '%.*ls' because it does not exist.";
								case 7940:
									return "System databases master, model, msdb, and tempdb cannot be detached.";
								case 7941:
									return "Trace option(s) not enabled for this connection. Use 'DBCC TRACEON()'.";
								case 7942:
									return "DBCC %ls scanning '%.*ls' table...";
								case 7943:
									return "Table: '%.*ls' (%d); index ID: %d, database ID: %d";
								case 7944:
									return "%ls level scan performed.";
								case 7945:
									return "- Pages Scanned................................: %lu";
								case 7946:
									return "- Extents Scanned..............................: %lu";
								case 7947:
									return "- Extent Switches..............................: %lu";
								case 7948:
									return "- Avg. Pages per Extent........................: %3.1f";
								case 7949:
									return "- Scan Density [Best Count:Actual Count].......: %4.2f%ls [%lu:%lu]";
								case 7950:
									return "- Logical Scan Fragmentation ..................: %4.2f%ls";
								case 7951:
									return "- Physical Scan Fragmentation .................: %4.2f%ls";
								case 7952:
									return "- Extent Scan Fragmentation ...................: %4.2f%ls";
								case 7953:
									return "- Avg. Bytes Free per Page.....................: %3.1f";
								case 7954:
									return "- Avg. Page Density (full).....................: %4.2f%ls";
								case 7955:
									return "Invalid SPID %d specified.";
								case 7956:
									return "Permission to execute DBCC %ls denied.";
								case 7957:
									return "Cannot display the specified SPID's buffer; in transition.";
								case 7958:
									return "The specified SPID does not process input/output data streams.";
								case 7959:
									return "The DBCC statement is not supported in this release.";
								case 7961:
									return "Object ID %d, index ID %d, page ID %S_PGID, row ID %d. Column '%.*ls' is a var column with a NULL value and non-zero data length.";
								case 7962:
									return "Upgrade requires SQL Server to be started in single user mode. Restart SQL Server with the -m flag.";
								case 7963:
									return "Upgrade encountered a fatal error. See the SQL Server errorlog for more information.";
								case 7965:
									return "Table error: Could not check object ID %d, index ID %d due to invalid allocation (IAM) page(s).";
								case 7966:
									return "Warning: NO_INDEX option of %ls being used. Checks on non-system indexes will be skipped.";
								case 7968:
									return "Transaction information for database '%.*ls'.";
								case 7969:
									return "No active open transactions.";
								case 7970:
									return "%hsOldest active transaction:";
								case 7971:
									return "SPID (server process ID) : %d";
								case 7972:
									return "UID (user ID) : %d";
								case 7974:
									return "Name          : %.*ls";
								case 7975:
									return "LSN           : (%d:%d:%d)";
								case 7977:
									return "Start time    : %.*ls";
								case 7979:
									return "%hsReplicated Transaction Information:";
								case 7980:
									return "Oldest distributed LSN     : (%d:%d:%d)";
								case 7982:
									return "Oldest non-distributed LSN : (%d:%d:%d)";
								case 7983:
									return "User '%.*ls' does not have permission to run DBCC %ls for database '%.*ls'.";
								case 7984:
									return "Invalid object name '%.*ls'.";
								case 7985:
									return "The object name '%.*ls' contains more than the maximum number of prefixes. The maximum is %d.";
								case 7986:
									return "Warning: Pinning tables should be carefully considered. If a pinned table is larger, or grows larger, than the available data cache, the server may need to be restarted and the table unpinned.";
								case 7991:
									return "System table mismatch: Table '%.*ls', object ID %d has index ID 1 in sysindexes but the status in sysobjects does not have the clustered bit set. The table will be checked as a heap.";
								case 7992:
									return "Cannot shrink 'read only' database '%.*ls'.";
								case 7993:
									return "Cannot shrink file '%d' in database '%.*ls' to %d pages as it only contains %d pages.";
								case 7994:
									return "Object ID %d, index ID %d: FirstIAM field in sysindexes is %S_PGID. FirstIAM for statistics only and dummy index entries should be (0:0).";
								case 7995:
									return "Database '%ls' consistency errors in sysobjects, sysindexes, syscolumns, or systypes prevent further %ls processing.";
								case 7996:
									return "Extended stored procedures can only be created in the master database.";
								case 7997:
									return "'%.*ls' does not contain an identity column.";
								case 7998:
									return "Checking identity information: current identity value '%.*hs', current column value '%.*hs'.";
								case 7999:
									return "Could not find any index named '%.*ls' for table '%.*ls'.";
								case 8101:
									return "An explicit value for the identity column in table '%.*ls' can only be specified when a column list is used and IDENTITY_INSERT is ON.";
								case 8102:
									return "Cannot update identity column '%.*ls'.";
								case 8103:
									return "Table '%.*ls' does not exist or cannot be opened for SET operation.";
								case 8104:
									return "The current user is not the database or object owner of table '%.*ls'. Cannot perform SET operation.";
								case 8105:
									return "'%.*ls' is not a user table. Cannot perform SET operation.";
								case 8106:
									return "Table '%.*ls' does not have the identity property. Cannot perform SET operation.";
								case 8107:
									return "IDENTITY_INSERT is already ON for table '%.*ls.%.*ls.%.*ls'. Cannot perform SET operation for table '%.*ls'.";
								case 8108:
									return "Cannot add identity column, using the SELECT INTO statement, to table '%.*ls', which already has column '%.*ls' that inherits the identity property.";
								case 8109:
									return "Attempting to add multiple identity columns to table '%.*ls' using the SELECT INTO statement.";
								case 8110:
									return "Cannot add multiple PRIMARY KEY constraints to table '%.*ls'.";
								case 8111:
									return "Cannot define PRIMARY KEY constraint on nullable column in table '%.*ls'.";
								case 8112:
									return "Cannot add more than one clustered index for constraints on table '%.*ls'.";
								case 8114:
									return "Error converting data type %ls to %ls.";
								case 8115:
									return "Arithmetic overflow error converting %ls to data type %ls.";
								case 8116:
									return "Argument data type %ls is invalid for argument %d of %ls function.";
								case 8117:
									return "Operand data type %ls is invalid for %ls operator.";
								case 8118:
									return "Column '%.*ls.%.*ls' is invalid in the select list because it is not contained in an aggregate function and there is no GROUP BY clause.";
								case 8119:
									return "Column '%.*ls.%.*ls' is invalid in the HAVING clause because it is not contained in an aggregate function and there is no GROUP BY clause.";
								case 8120:
									return "Column '%.*ls.%.*ls' is invalid in the select list because it is not contained in either an aggregate function or the GROUP BY clause.";
								case 8121:
									return "Column '%.*ls.%.*ls' is invalid in the HAVING clause because it is not contained in either an aggregate function or the GROUP BY clause.";
								case 8122:
									return "Only the first query in a UNION statement can have a SELECT with an assignment.";
								case 8123:
									return "A correlated expression is invalid because it is not in a GROUP BY clause.";
								case 8124:
									return "Multiple columns are specified in an aggregated expression containing an outer reference. If an expression being aggregated contains an outer reference, then that outer reference must be the only column referenced in the expression.";
								case 8125:
									return "An aggregated expression containing an outer reference must be contained in either the select list, or a HAVING clause subquery in the query whose FROM clause contains the table with the column being aggregated.";
								case 8126:
									return "Column name '%.*ls.%.*ls' is invalid in the ORDER BY clause because it is not contained in an aggregate function and there is no GROUP BY clause.";
								case 8127:
									return "Column name '%.*ls.%.*ls' is invalid in the ORDER BY clause because it is not contained in either an aggregate function or the GROUP BY clause.";
								case 8128:
									return "Using '%s' version '%s' to execute extended stored procedure '%s'.";
								case 8129:
									return "The new disk size must be greater than %d. Consider using DBCC SHRINKDB.";
								case 8130:
									return "The device is not a database device. Only database devices can be expanded.";
								case 8131:
									return "Extended stored procedure DLL '%s' does not export __GetXpVersion(). Refer to the topic \"Backward Compatibility Details (Level 1) - Open Data Services\" in the documentation for more information.";
								case 8132:
									return "Extended stored procedure DLL '%s' reports its version is %d.%d. Server expects version %d.%d.";
								case 8133:
									return "None of the result expressions in a CASE specification can be NULL.";
								case 8134:
									return "Divide by zero error encountered.";
								case 8135:
									return "Table level constraint does not specify column list, table '%.*ls'.";
								case 8136:
									return "Duplicate columns specified in %ls constraint key list, table '%.*ls'.";
								case 8138:
									return "More than 16 columns specified in foreign key column list, table '%.*ls'.";
								case 8139:
									return "Number of referencing columns in foreign key differs from number of referenced columns, table '%.*ls'.";
								case 8140:
									return "More than one key specified in column level %ls constraint, table '%.*ls'.";
								case 8141:
									return "Column %ls constraint for column '%.*ls' references another column, table '%.*ls'.";
								case 8142:
									return "Subqueries are not supported in %ls constraints, table '%.*ls'.";
								case 8143:
									return "Parameter '%.*ls' was supplied multiple times.";
								case 8144:
									return "Procedure or function %.*ls has too many arguments specified.";
								case 8145:
									return "%.*ls is not a parameter for procedure %.*ls.";
								case 8146:
									return "Procedure %.*ls has no parameters and arguments were supplied.";
								case 8147:
									return "Could not create IDENTITY attribute on nullable column '%.*ls', table '%.*ls'.";
								case 8148:
									return "More than one column %ls constraint specified for column '%.*ls', table '%.*ls'.";
								case 8149:
									return "OLE Automation objects are not supported in fiber mode.";
								case 8150:
									return "Multiple NULL constraints were specified for column '%.*ls', table '%.*ls'.";
								case 8151:
									return "Both a PRIMARY KEY and UNIQUE constraint have been defined for column '%.*ls', table '%.*ls'. Only one is allowed.";
								case 8152:
									return "String or binary data would be truncated.";
								case 8153:
									return "Warning: Null value is eliminated by an aggregate or other SET operation.";
								case 8154:
									return "The table '%.*ls' is ambiguous.";
								case 8155:
									return "No column was specified for column %d of '%.*ls'.";
								case 8156:
									return "The column '%.*ls' was specified multiple times for '%.*ls'.";
								case 8157:
									return "All the queries in a query expression containing a UNION operator must have the same number of expressions in their select lists.";
								case 8158:
									return "'%.*ls' has more columns than were specified in the column list.";
								case 8159:
									return "'%.*ls' has fewer columns than were specified in the column list.";
								case 8160:
									return "A grouping function can only be specified when either CUBE or ROLLUP is specified in the GROUP BY clause.";
								case 8161:
									return "A grouping function argument does not match any of the expressions in the GROUP BY clause.";
								case 8162:
									return "Formal parameter '%.*ls' was defined as OUTPUT but the actual parameter not declared OUTPUT.";
								case 8163:
									return "The text, ntext, or image data type cannot be selected as DISTINCT.";
								case 8164:
									return "An INSERT EXEC statement cannot be nested.";
								case 8165:
									return "Invalid subcommand value %d. Legal range from %d to %d.";
								case 8166:
									return "Constraint name '%.*ls' not permitted. Constraint names cannot begin with a number sign (#).";
								case 8168:
									return "Cannot create two constraints named '%.*ls'. Duplicate constraint names are not allowed.";
								case 8169:
									return "Syntax error converting from a character string to uniqueidentifier.";
								case 8170:
									return "Insufficient result space to convert uniqueidentifier value to char.";
								case 8171:
									return "Hint '%ls' on object '%.*ls' is invalid.";
								case 8175:
									return "Could not find table %.*ls. Will try to resolve this table name later.";
								case 8176:
									return "Resync procedure expects value of key '%.*ls', which was not supplied.";
								case 8177:
									return "Cannot use a column in the %hs clause unless it is contained in either an aggregate function or the GROUP BY clause.";
								case 8178:
									return "Prepared statement '%.*ls' expects parameter %.*ls, which was not supplied.";
								case 8179:
									return "Could not find prepared statement with handle %d.";
								case 8180:
									return "Statement(s) could not be prepared.";
								case 8181:
									return "Text for '%.*ls' is missing from syscomments. The object must be dropped and re-created before it can be used.";
								case 8183:
									return "Only UNIQUE or PRIMARY KEY constraints are allowed on computed columns.";
								case 8184:
									return "Error expanding '*': all columns incomparable, '*' expanded to zero columns.";
								case 8185:
									return "Error expanding '*':  An uncomparable column has been found in an underlying table or view.";
								case 8186:
									return "Function '%.*ls' can be used only on user and system tables.";
								case 8190:
									return "Cannot compile replication filter procedure without defining table being filtered.";
								case 8191:
									return "Replication filter procedures can only contain SELECT, GOTO, IF, WHILE, RETURN, and DECLARE statements.";
								case 8192:
									return "Replication filter procedures cannot have parameters.";
								case 8193:
									return "Cannot execute a procedure marked FOR REPLICATION.";
								case 8194:
									return "Cannot execute a USE statement while an application role is active.";
								case 8196:
									return "Duplicate column specified as ROWGUIDCOL.";
								case 8197:
									return "Windows NT user '%.*ls' does not have server access.";
								case 8198:
									return "Could not obtain information about Windows NT group/user '%ls'.";
								case 8199:
									return "In EXECUTE <procname>, procname can only be a literal or variable of type char, varchar, nchar, or nvarchar.";
								}
								break;
							}
						}
					}
					else if (error <= 8680)
					{
						switch (error)
						{
						case 8501:
							return "MSDTC on server '%.*ls' is unavailable.";
						case 8502:
							return "Unknown MSDTC token '0x%x' received.";
						case 8503:
						case 8505:
						case 8507:
						case 8516:
							break;
						case 8504:
							return "Invalid transaction import buffer.";
						case 8506:
							return "Invalid transaction state change requested from %hs to %hs.";
						case 8508:
							return "QueryInterface failed for '%hs': %hs.";
						case 8509:
							return "Import of MSDTC transaction failed: %hs.";
						case 8510:
							return "Enlist of MSDTC transaction failed: %hs.";
						case 8511:
							return "Unknown isolation level %d requested from MSDTC.";
						case 8512:
							return "MSDTC Commit acknowledgement failed: %hs.";
						case 8513:
							return "MSDTC Abort acknowledgement failed: %hs.";
						case 8514:
							return "MSDTC PREPARE acknowledgement failed: %hs.";
						case 8515:
							return "MSDTC Global state is invalid.";
						case 8517:
							return "Failed to get MSDTC PREPARE information: %hs.";
						case 8518:
							return "MSDTC BEGIN TRANSACTION failed: %hs.";
						case 8519:
							return "Current MSDTC transaction must be committed by remote client.";
						case 8520:
							return "Commit of internal MSDTC transaction failed: %hs.";
						case 8521:
							return "Invalid awakening state. Slept in %hs; awoke in %hs.";
						case 8522:
							return "Distributed transaction aborted by MSDTC.";
						case 8523:
							return "PREPARE TRAN statement not allowed on MSDTC transaction.";
						case 8524:
							return "The current transaction could not be exported to the remote provider. It has been rolled back.";
						case 8525:
							return "Distributed transaction completed. Either enlist this session in a new transaction or the NULL transaction.";
						case 8526:
							return "Cannot go remote while the session is enlisted in a distributed transaction that has an active savepoint.";
						default:
							switch (error)
							{
							case 8601:
								return "Internal Query Processor Error: The query processor could not obtain access to a required interface.";
							case 8602:
								return "Indexes used in hints must be explicitly included by the index tuning wizard.";
							case 8603:
							case 8604:
							case 8605:
							case 8606:
							case 8607:
							case 8608:
							case 8609:
							case 8610:
							case 8611:
							case 8612:
							case 8613:
							case 8614:
							case 8615:
							case 8631:
							case 8632:
							case 8633:
							case 8634:
							case 8635:
							case 8636:
							case 8637:
							case 8638:
							case 8639:
							case 8641:
							case 8643:
							case 8652:
							case 8655:
							case 8656:
							case 8657:
							case 8658:
							case 8659:
								break;
							case 8616:
								return "The index hints for table '%.*ls' were ignored because the table was considered a fact table in the star join.";
							case 8617:
								return "Invalid Query: CUBE and ROLLUP cannot compute distinct aggregates.";
							case 8618:
								return "Warning: The query processor could not produce a query plan from the optimizer because the total length of all the columns in the GROUP BY or ORDER BY clause exceeds 8000 bytes.";
							case 8619:
								return "Warning: The query processor could not produce a query plan from the optimizer because the total length of all the columns in the GROUP BY or ORDER BY clause exceeds 8000 bytes.  Resubmit your query without the ROBUST PLAN hint.";
							case 8620:
								return "Internal Query Processor Error: The query processor encountered an internal limit overflow.";
							case 8621:
								return "Internal Query Processor Error: The query processor ran out of stack space during query optimization.";
							case 8622:
								return "Query processor could not produce a query plan because of the hints defined in this query. Resubmit the query without specifying any hints and without using SET FORCEPLAN.";
							case 8623:
								return "Internal Query Processor Error: The query processor could not produce a query plan.  Contact your primary support provider for more information.";
							case 8624:
								return "Internal SQL Server error.";
							case 8625:
								return "Warning: The join order has been enforced because a local join hint is used.";
							case 8626:
								return "Only text pointers are allowed in work tables, never text, ntext, or image columns. The query processor produced a query plan that required a text, ntext, or image column in a work table.";
							case 8627:
								return "The query processor could not produce a query plan because of the combination of hints and text, ntext, or image data passing through operators using work tables.";
							case 8628:
								return "A time out occurred while waiting to optimize the query. Rerun the query.";
							case 8629:
								return "The query processor could not produce a query plan from the optimizer because a query cannot update a text, ntext, or image column and a clustering key at the same time.";
							case 8630:
								return "Internal Query Processor Error: The query processor encountered an unexpected error during execution.";
							case 8640:
								return "Internal Query Processor Error: The query processor encountered an unexpected work table error during execution.";
							case 8642:
								return "The query processor could not start the necessary thread resources for parallel query execution.";
							case 8644:
								return "Internal Query Processor Error: The plan selected for execution does not support the invoked given execution routine.";
							case 8645:
								return "A time out occurred while waiting for memory resources to execute the query. Rerun the query.";
							case 8646:
								return "The index entry for row ID %.*hs was not found in index ID %d, of table %d, in database '%.*ls'.";
							case 8647:
								return "Scan on sysindexes for database ID %d, object ID %ld, returned a duplicate index ID %d. Run DBCC CHECKTABLE on sysindexes.";
							case 8648:
								return "Could not insert a row larger than the page size into a hash table. Resubmit the query with the ROBUST PLAN hint.";
							case 8649:
								return "The query has been canceled because the estimated cost of this query (%d) exceeds the configured threshold of %d. Contact the system administrator.";
							case 8650:
								return "Intra-query parallelism caused your server command (process ID #%d) to deadlock. Rerun the query without intra-query parallelism by using the query hint option (maxdop 1).";
							case 8651:
								return "Could not perform the requested operation because the minimum query memory is not available. Decrease the configured value for the 'min memory per query' server configuration option.";
							case 8653:
								return "Warning: The query processor is unable to produce a plan because the table '%.*ls' is marked OFFLINE.";
							case 8654:
								return "A cursor plan could not be generated for the given statement because it contains textptr ( inrow lob ).";
							case 8660:
								return "An index cannot be created on the view '%.*ls' because the view definition does not include all the columns in the GROUP BY clause.";
							case 8661:
								return "A clustered index cannot be created on the view '%.*ls' because the index key includes columns which are not in the GROUP BY clause.";
							case 8662:
								return "An index cannot be created on the view '%.*ls' because the view definition includes an unknown value (the sum of a nullable expression).";
							case 8663:
								return "An index cannot be created on the view '%.*ls' because the view definition does not include count_big(*).";
							case 8664:
								return "An index cannot be created on the view '%.*ls' because the view definition includes duplicate column names.";
							case 8665:
								return "An index cannot be created on the view '%.*ls' because no row can satisfy the view definition.";
							case 8666:
								return "Warning: The optimizer cannot use the index because the select list of the view contains a non-aggregate expression.";
							case 8667:
								return "Warning: The optimizer cannot use the index because the group-by list in the view forms a key and is redundant.";
							case 8668:
								return "An index cannot be created on the view '%.*ls' because the select list of the view contains a non-aggregate expression.";
							case 8669:
								return "The indexed view '%.*ls' is not updatable.";
							default:
								if (error == 8680)
								{
									return "Internal Query Processor Error: The query processor encountered an unexpected error during the processing of a remote query phase.";
								}
								break;
							}
							break;
						}
					}
					else if (error <= 10088)
					{
						switch (error)
						{
						case 8901:
							return "Deadlock detected during DBCC. Complete the transaction in progress and retry this statement.";
						case 8902:
							return "Memory allocation error during DBCC processing.";
						case 8903:
							return "Extent %S_PGID in database ID %d is allocated in both GAM %S_PGID and SGAM %S_PGID.";
						case 8904:
							return "Extent %S_PGID in database ID %d is allocated by more than one allocation object.";
						case 8905:
							return "Extent %S_PGID in database ID %d is marked allocated in the GAM, but no SGAM or IAM has allocated it.";
						case 8906:
							return "Page %S_PGID in database ID %d is allocated in the SGAM %S_PGID and PFS %S_PGID, but was not allocated in any IAM. PFS flags '%hs'.";
						case 8907:
						case 9000:
							break;
						case 8908:
							return "Table error: Database ID %d, object ID %d, index ID %d. Chain linkage mismatch. %S_PGID->next = %S_PGID, but %S_PGID->prev = %S_PGID.";
						case 8909:
							return "Table error: Object ID %d, index ID %d, page ID %S_PGID. The PageId in the page header = %S_PGID.";
						case 8910:
							return "Page %S_PGID in database ID %d is allocated to both object ID %d, index ID %d, and object ID %d, index ID %d.";
						case 8911:
							return "The error has been repaired.";
						case 8912:
							return "%.*ls fixed %d allocation errors and %d consistency errors in database '%ls'.";
						case 8913:
							return "Extent %S_PGID is allocated to '%ls' and at least one other object.";
						case 8914:
							return "Incorrect PFS free space information for page %S_PGID, object ID %d, index ID %d, in database ID %d. Expected value %hs, actual value %hs.";
						case 8915:
							return "File %d (number of mixed extents = %ld, mixed pages = %ld).";
						case 8916:
							return "Object ID %ld, Index ID %ld, data extents %ld, pages %ld, mixed extent pages %ld.";
						case 8917:
							return "Object ID %ld, Index ID %ld, index extents %ld, pages %ld, mixed extent pages %ld.";
						case 8918:
							return "(number of mixed extents = %ld, mixed pages = %ld) in this database.";
						case 8919:
							return "Single page allocation %S_PGID in table %ls, object ID %d, index ID %d is not allocated in PFS page ID %S_PGID.";
						case 8920:
							return "Cannot perform a %ls operation inside a user transaction. Terminate the transaction and reissue the statement.";
						case 8921:
							return "CHECKTABLE terminated. A failure was detected while collecting facts. Possibly tempdb out of space or a system table is inconsistent. Check previous errors.";
						case 8922:
							return "Could not repair this error.";
						case 8923:
							return "The repair level on the DBCC statement caused this repair to be bypassed.";
						case 8924:
							return "Repairing this error requires other errors to be corrected first.";
						case 8925:
							return "Table error: Cross object linkage: Page %S_PGID, slot %d, in object ID %d, index ID %d, refers to page %S_PGID, slot %d, in object ID %d, index ID %d.";
						case 8926:
							return "Table error: Cross object linkage: Parent page %S_PGID, slot %d, in object ID %d, index ID %d, and page %S_PGID, slot %d, in object ID %d, index ID %d, next refer to page %S_PGID but are not in the same object.";
						case 8927:
							return "Object ID %d, index ID %d: The ghosted record count (%d) in the header does not match the number of ghosted records (%d) found on page %S_PGID.";
						case 8928:
							return "Object ID %d, index ID %d: Page %S_PGID could not be processed. See other errors for details.";
						case 8929:
							return "Object ID %d: Errors found in text ID %I64d owned by data record identified by %.*ls.";
						case 8930:
							return "Table error: Object ID %d, index ID %d cross-object chain linkage. Page %S_PGID points to %S_PGID in object ID %d, index ID %d.";
						case 8931:
							return "Table error: Object ID %d, index ID %d B-tree level mismatch, page %S_PGID. Level %d does not match level %d from parent %S_PGID.";
						case 8932:
							return "Table error: Object ID %d, index ID %d, column '%.*ls'. The column ID %d is not valid for this table. The valid range is from 1 to %d.";
						case 8933:
							return "Table error: Object ID %d, index ID %d. The low key value on page %S_PGID (level %d) is not %ls the key value in the parent %S_PGID slot %d.";
						case 8934:
							return "Table error: Object ID %d, index ID %d. The high key value on page %S_PGID (level %d) is not less than the low key value in the parent %S_PGID, slot %d of the next page %S_PGID.";
						case 8935:
							return "Table error: Object ID %d, index ID %d. The previous link %S_PGID on page %S_PGID does not match the previous page %S_PGID that the parent %S_PGID, slot %d expects for this page.";
						case 8936:
							return "Table error: Object ID %d, index ID %d. B-tree chain linkage mismatch. %S_PGID->next = %S_PGID, but %S_PGID->Prev = %S_PGID.";
						case 8937:
							return "Table error: Object ID %d, index ID %d. B-tree page %S_PGID has two parent nodes %S_PGID, slot %d and %S_PGID, slot %d.";
						case 8938:
							return "Table error: Page %S_PGID, Object ID %d, index ID %d. Unexpected page type %d.";
						case 8939:
							return "Table error: Object ID %d, index ID %d, page %S_PGID. Test (%hs) failed. Values are %ld and %ld.";
						case 8940:
							return "Table error: Object ID %d, index ID %d, page %S_PGID. Test (%hs) failed. Address 0x%x is not aligned.";
						case 8941:
							return "Table error: Object ID %d, index ID %d, page %S_PGID. Test (%hs) failed. Slot %d, offset 0x%x is invalid.";
						case 8942:
							return "Table error: Object ID %d, index ID %d, page %S_PGID. Test (%hs) failed. Slot %d, offset 0x%x overlaps with the prior row.";
						case 8943:
							return "Table error: Object ID %d, index ID %d, page %S_PGID. Test (%hs) failed. Slot %d, row extends into free space at 0x%x.";
						case 8944:
							return "Table error: Object ID %d, index ID %d, page %S_PGID, row %d. Test (%hs) failed. Values are %ld and %ld.";
						case 8945:
							return "Table error: Object ID %d, index ID %d will be rebuilt.";
						case 8946:
							return "Table error: Allocation page %S_PGID has invalid %ls page header values. Type is %d. Check type, object ID and page ID on the page.";
						case 8947:
							return "Table error: Multiple IAM pages for object ID %d, index ID %d contain allocations for the same interval. IAM pages %S_PGID and %S_PGID.";
						case 8948:
							return "Database error: Page %S_PGID is marked with the wrong type in PFS page %S_PGID. PFS status 0x%x expected 0x%x.";
						case 8949:
							return "%.*ls fixed %d allocation errors and %d consistency errors in table '%ls' (object ID %d).";
						case 8950:
							return "%.*ls fixed %d allocation errors and %d consistency errors not associated with any single object.";
						case 8951:
							return "Table error: Table '%ls' (ID %d). Missing or invalid key in index '%ls' (ID %d) for the row:";
						case 8952:
							return "Table error: Database '%ls', index '%ls.%ls' (ID %d) (index ID %d). Extra or invalid key for the keys:";
						case 8953:
							return "Repair: Deleted text column, text ID %I64d, for object ID %d on page %S_PGID, slot %d.";
						case 8954:
							return "%.*ls found %d allocation errors and %d consistency errors not associated with any single object.";
						case 8955:
							return "Data row (%d:%d:%d) identified by (%ls) has index values (%ls).";
						case 8956:
							return "Index row (%d:%d:%d) with values (%ls) points to the data row identified by (%ls).";
						case 8957:
							return "DBCC %ls (%ls%ls%ls) executed by %ls found %d errors and repaired %d errors.";
						case 8958:
							return "%ls is the minimum repair level for the errors found by DBCC %ls (%ls %ls).";
						case 8959:
							return "Table error: IAM page %S_PGID for object ID %d, index ID %d is linked in the IAM chain for object ID %d, index ID %d by page %S_PGID.";
						case 8960:
							return "Table error: Page %S_PGID, slot %d, column %d is not a valid complex column.";
						case 8961:
							return "Table error: Object ID %d. The text, ntext, or image node at page %S_PGID, slot %d, text ID %I64d does not match its reference from page %S_PGID, slot %d.";
						case 8962:
							return "Table error: The text, ntext, or image node at page %S_PGID, slot %d, text ID %I64d has incorrect node type %d.";
						case 8963:
							return "Table error: The text, ntext, or image node at page %S_PGID, slot %d, text ID %I64d has type %d. It cannot be placed on a page of type %d.";
						case 8964:
							return "Table error: Object ID %d. The text, ntext, or image node at page %S_PGID, slot %d, text ID %I64d is not referenced.";
						case 8965:
							return "Table error: Object ID %d. The text, ntext, or image node at page %S_PGID, slot %d, text ID %I64d is referenced by page %S_PGID, slot %d, but was not seen in the scan.";
						case 8966:
							return "Could not read and latch page %S_PGID with latch type %ls. %ls failed.";
						case 8967:
							return "Table error: Invalid value detected in %ls for Object ID %d, index ID %d. Row skipped.";
						case 8968:
							return "Table error: %ls page %S_PGID (object ID %d, index ID %d) is out of the range of this database.";
						case 8969:
							return "Table error: IAM chain linkage error: Object ID %d, index ID %d. The next page for IAM page %S_PGID is %S_PGID, but the previous link for page %S_PGID is %S_PGID.";
						case 8970:
							return "Row error: Object ID %d, index ID %d, page ID %S_PGID, row ID %d. Column '%.*ls' was created NOT NULL, but is NULL in the row.";
						case 8971:
							return "Forwarded row mismatch: Object ID %d, page %S_PGID, slot %d points to forwarded row page %S_PGID, slot %d; the forwarded row points back to page %S_PGID, slot %d.";
						case 8972:
							return "Forwarded row referenced by more than one row. Object ID %d, page %S_PGID, slot %d incorrectly points to forwarded row page %S_PGID, slot %d; the forwarded row correctly refers back to page %S_PGID, slot %d.";
						case 8973:
							return "CHECKTABLE processing of object ID %d, index ID %d encountered page %S_PGID, slot %d twice. Possible internal error or allocation fault.";
						case 8974:
							return "Text node referenced by more than one node. Object ID %d, text, ntext, or image node page %S_PGID, slot %d, text ID %I64d is pointed to by page %S_PGID, slot %d and by page %S_PGID, slot %d.";
						case 8975:
							return "Table error: Object ID %d, index ID %d.  The child page pointer %S_PGID on PageId %S_PGID, slot %d is not a valid page for this database.";
						case 8976:
							return "Table error: Object ID %d, index ID %d. Page %S_PGID was not seen in the scan although its parent %S_PGID and previous %S_PGID refer to it. Check any previous errors.";
						case 8977:
							return "Table error: Object ID %d, index ID %d. Parent node for page %S_PGID was not encountered.";
						case 8978:
							return "Table error: Object ID %d, index ID %d. Page %S_PGID is missing a reference from previous page %S_PGID. Possible chain linkage problem.";
						case 8979:
							return "Table error: Object ID %d, index ID %d. Page %S_PGID is missing references from parent (unknown) and previous (page %S_PGID) nodes. Possible bad root entry in sysindexes.";
						case 8980:
							return "Table error: Object ID %d, index ID %d. Index node page %S_PGID, slot %d refers to child page %S_PGID and previous child %S_PGID, but they were not encountered.";
						case 8981:
							return "Table error: Object ID %d, index ID %d. The next pointer of %S_PGID refers to page %S_PGID. Neither %S_PGID nor its parent were encountered. Possible bad chain linkage.";
						case 8982:
							return "Table error: Cross object linkage. Page %S_PGID->next in object ID %d, index ID %d refers to page %S_PGID in object ID %d, index ID %d but is not in the same index.";
						case 8983:
							return "File %d. Extents %d, used pages %d, reserved pages %d, mixed extents %d, mixed pages %d.";
						case 8984:
							return "Object ID %d, index ID %d. Allocations for %S_PGID. IAM %S_PGID, extents %d, used pages %d, mixed pages %d.";
						case 8985:
							return "Could not locate file '%.*ls' in sysfiles.";
						case 8986:
							return "Too many errors found (%d) for object ID %d. To see all error messages rerun the statement using \"WITH ALL_ERRORMSGS\".";
						case 8987:
							return "No help available for DBCC statement '%.*ls'.";
						case 8988:
							return "The schema for database '%ls' is changing. May find spurious allocation problems due to schema changes in progress.";
						case 8989:
							return "%.*ls found %d allocation errors and %d consistency errors in database '%ls'.";
						case 8990:
							return "%.*ls found %d allocation errors and %d consistency errors in table '%ls' (object ID %d).";
						case 8991:
							return "0x%.8x + 0x%.8x bytes is not a valid address range.";
						case 8992:
							return "Database ID %d, object '%ls' (ID %d). Loop in data chain detected at %S_PGID.";
						case 8993:
							return "Object ID %d, forwarding row page %S_PGID, slot %d points to page %S_PGID, slot %d. Did not encounter forwarded row. Possible allocation error.";
						case 8994:
							return "Object ID %d, forwarded row page %S_PGID, slot %d should be pointed to by forwarding row page %S_PGID, slot %d. Did not encounter forwarding row. Possible allocation error.";
						case 8995:
							return "System table '%.*ls' (object ID %d, index ID %d) is in filegroup %d. All system tables must be in filegroup %d.";
						case 8996:
							return "IAM page %S_PGID for object ID %d, index ID %d controls pages in filegroup %d, that should be in filegroup %d.";
						case 8997:
							return "Single page allocation %S_PGID for object ID %d, index ID %d is in filegroup %d; it should be in filegroup %d.";
						case 8998:
							return "Page errors on the GAM, SGAM, or PFS pages do not allow CHECKALLOC to verify database ID %d pages from %S_PGID to %S_PGID. See other errors for cause.";
						case 8999:
							return "Database tempdb allocation errors prevent further %ls processing.";
						case 9001:
							return "The log for database '%.*ls' is not available.";
						case 9002:
							return "The log file for database '%.*ls' is full. Back up the transaction log for the database to free up some log space.";
						case 9003:
							return "The LSN %S_LSN passed to log scan in database '%.*ls' is invalid.";
						case 9004:
							return "An error occurred while processing the log for database '%.*ls'.";
						case 9005:
							return "Either start LSN or end LSN specified in OpenRowset(DBLog, ...) is invalid.";
						case 9006:
							return "Cannot shrink log file %d (%s) because total number of logical log files cannot be fewer than %d.";
						case 9007:
							return "Cannot shrink log file %d (%s) because requested size (%dKB) is larger than the start of the last logical log file.";
						case 9008:
							return "Cannot shrink log file %d (%s) because all logical log files are in use.";
						case 9009:
							return "Cannot shrink log file %d (%s) because of minimum log space required.";
						case 9010:
							return "User does not have permission to query the virtual table, DBLog. Only members of the sysadmin fixed server role and the db_owner fixed database role have this permission";
						default:
							switch (error)
							{
							case 10000:
								return "Unknown provider error.";
							case 10001:
								return "The provider reported an unexpected catastrophic failure.";
							case 10002:
								return "The provider did not implement the functionality.";
							case 10003:
								return "The provider ran out of memory.";
							case 10004:
								return "One or more arguments were reported invalid by the provider.";
							case 10005:
								return "The provider did not support an interface.";
							case 10006:
								return "The provider indicated an invalid pointer was used.";
							case 10007:
								return "The provider indicated an invalid handle was used.";
							case 10008:
								return "The provider terminated the operation.";
							case 10009:
								return "The provider did not give any information about the error.";
							case 10010:
								return "The data necessary to complete this operation was not yet available to the provider.";
							case 10011:
								return "Access denied.";
							case 10021:
								return "Execution terminated by the provider because a resource limit was reached.";
							case 10022:
								return "The provider called a method from IRowsetNotify in the consumer, and the method has not yet returned.";
							case 10023:
								return "The provider does not support the necessary method.";
							case 10024:
								return "The provider indicates that the user did not have the permission to perform the operation.";
							case 10025:
								return "Provider caused a server fault in an external process.";
							case 10026:
								return "No command text was set.";
							case 10027:
								return "Command was not prepared.";
							case 10028:
								return "Authentication failed.";
							case 10031:
								return "An error occurred because one or more properties could not be set.";
							case 10032:
								return "Cannot return multiple result sets (not supported by the provider).";
							case 10033:
								return "The specified index does not exist or the provider does not support an index scan on this data source.";
							case 10034:
								return "The specified table does not exist.";
							case 10035:
								return "No value was given for one or more of the required parameters.";
							case 10041:
								return "Could not set any property values.";
							case 10042:
								return "Cannot set any properties while there is an open rowset.";
							case 10051:
								return "An error occurred while setting the data.";
							case 10052:
								return "The insertion was canceled by the provider during notification.";
							case 10053:
								return "Could not convert the data value due to reasons other than sign mismatch or overflow.";
							case 10054:
								return "The data value for one or more columns overflowed the type used by the provider.";
							case 10055:
								return "The data violated the integrity constraints for one or more columns.";
							case 10056:
								return "The number of rows that have pending changes has exceeded the limit specified by the DBPROP_MAXPENDINGROWS property.";
							case 10057:
								return "Cannot create the row. Would exceed the total number of active rows supported by the rowset.";
							case 10058:
								return "The consumer cannot insert a new row before releasing previously-retrieved row handles.";
							case 10061:
								return "An error occurred while setting data for one or more columns.";
							case 10062:
								return "The change was canceled by the provider during notification.";
							case 10063:
								return "Could not convert the data value due to reasons other than sign mismatch or overflow.";
							case 10064:
								return "The data value for one or more columns overflowed the type used by the provider.";
							case 10065:
								return "The data violated the integrity constraints for one or more columns.";
							case 10066:
								return "The number of rows that have pending changes has exceeded the limit specified by the DBPROP_MAXPENDINGROWS property.";
							case 10067:
								return "The rowset was using optimistic concurrency and the value of a column has been changed after the containing row was last fetched or resynchronized.";
							case 10068:
								return "The consumer could not delete the row. A deletion is pending or has already been transmitted to the data source.";
							case 10069:
								return "The consumer could not delete the row. The insertion has been transmitted to the data source.";
							case 10075:
								return "An error occurred while deleting the row.";
							case 10081:
								return "The rowset uses integrated indexes and there is no current index.";
							case 10085:
								return "RestartPosition on the table was canceled during notification.";
							case 10086:
								return "The table was built over a live data stream and the position cannot be restarted.";
							case 10087:
								return "The provider did not release some of the existing rows.";
							case 10088:
								return "The order of the columns was not specified in the object that created the rowset. The provider had to reexecute the command to reposition the next fetch position to its initial position, and the order of the columns changed.";
							}
							break;
						}
					}
					else
					{
						switch (error)
						{
						case 11000:
							return "Unknown status code for this column.";
						case 11001:
							return "Non-NULL value successfully returned.";
						case 11002:
							return "Deferred accessor validation occurred. Invalid binding for this column.";
						case 11003:
							return "Could not convert the data value due to reasons other than sign mismatch or overflow.";
						case 11004:
							return "Successfully returned a NULL value.";
						case 11005:
							return "Successfully returned a truncated value.";
						case 11006:
							return "Could not convert the data type because of a sign mismatch.";
						case 11007:
							return "Conversion failed because the data value overflowed the data type used by the provider.";
						case 11008:
							return "The provider cannot allocate memory or open another storage object on this column.";
						case 11009:
							return "The provider cannot determine the value for this column.";
						case 11010:
							return "The user did not have permission to write to the column.";
						case 11011:
							return "The data value violated the integrity constraints for the column.";
						case 11012:
							return "The data value violated the schema for the column.";
						case 11013:
							return "The column had a bad status.";
						case 11014:
							return "The column used the default value.";
						case 11015:
							return "The column was skipped when setting data.";
						case 11016:
						case 11017:
						case 11018:
						case 11019:
						case 11020:
						case 11021:
						case 11022:
						case 11023:
						case 11024:
						case 11025:
						case 11026:
						case 11027:
						case 11028:
						case 11029:
						case 11030:
						case 11035:
							break;
						case 11031:
							return "The row was successfully deleted.";
						case 11032:
							return "The table was in immediate-update mode, and deleting a single row caused more than one row to be deleted in the data source.";
						case 11033:
							return "The row was released even though it had a pending change.";
						case 11034:
							return "Deletion of the row was canceled during notification.";
						case 11036:
							return "The rowset was using optimistic concurrency and the value of a column has been changed after the containing row was last fetched or resynchronized.";
						case 11037:
							return "The row has a pending delete or the deletion had been transmitted to the data source.";
						case 11038:
							return "The row is a pending insert row.";
						case 11039:
							return "DBPROP_CHANGEINSERTEDROWS was VARIANT_FALSE and the insertion for the row has been transmitted to the data source.";
						case 11040:
							return "Deleting the row violated the integrity constraints for the column or table.";
						case 11041:
							return "The row handle was invalid or was a row handle to which the current thread does not have access rights.";
						case 11042:
							return "Deleting the row would exceed the limit for pending changes specified by the rowset property DBPROP_MAXPENDINGROWS.";
						case 11043:
							return "The row has a storage object open.";
						case 11044:
							return "The provider ran out of memory and could not fetch the row.";
						case 11045:
							return "User did not have sufficient permission to delete the row.";
						case 11046:
							return "The table was in immediate-update mode and the row was not deleted due to reaching a limit on the server, such as query execution timing out.";
						case 11047:
							return "Updating did not meet the schema requirements.";
						case 11048:
							return "There was a recoverable, provider-specific error, such as an RPC failure.";
						default:
							switch (error)
							{
							case 11100:
								return "The provider indicates that conflicts occurred with other properties or requirements.";
							case 11101:
								return "Could not obtain an interface required for text, ntext, or image access.";
							case 11102:
								return "The provider could not support a required row lookup interface.";
							case 11103:
								return "The provider could not support an interface required for the UPDATE/DELETE/INSERT statements.";
							case 11104:
								return "The provider could not support insertion on this table.";
							case 11105:
								return "The provider could not support updates on this table.";
							case 11106:
								return "The provider could not support deletion on this table.";
							case 11107:
								return "The provider could not support a row lookup position.";
							case 11108:
								return "The provider could not support a required property.";
							case 11109:
								return "The provider does not support an index scan on this data source.";
							}
							break;
						}
					}
				}
				else if (error <= 17208)
				{
					if (error <= 15647)
					{
						switch (error)
						{
						case 13001:
							return "data page";
						case 13002:
							return "index page";
						case 13003:
							return "leaf page";
						case 13004:
							return "last";
						case 13005:
							return "root";
						case 13006:
							return "read from";
						case 13007:
							return "send to";
						case 13008:
							return "receive";
						case 13009:
							return "send";
						case 13010:
							return "read";
						case 13011:
							return "wait";
						case 13012:
							return "a USE database statement";
						case 13013:
							return "a procedure or trigger";
						case 13014:
							return "a DISTINCT clause";
						case 13015:
							return "a view";
						case 13016:
							return "an INTO clause";
						case 13017:
							return "an ORDER BY clause";
						case 13018:
							return "a COMPUTE clause";
						case 13019:
							return "a SELECT INTO statement";
						case 13020:
							return "option";
						case 13021:
							return "offset option";
						case 13022:
							return "statistics option";
						case 13023:
							return "parameter option";
						case 13024:
							return "function name";
						case 13025:
							return "varbinary (128) NOT NULL";
						case 13026:
							return "parameter";
						case 13027:
							return "convert specification";
						case 13028:
							return "index";
						case 13029:
							return "table";
						case 13030:
							return "database";
						case 13031:
							return "procedure";
						case 13032:
							return "trigger";
						case 13033:
							return "view";
						case 13034:
							return "default";
						case 13035:
							return "rule";
						case 13036:
							return "system table";
						case 13037:
							return "unknown type";
						case 13038:
							return "SET statement";
						case 13039:
							return "column";
						case 13040:
							return "type";
						case 13041:
							return "character string";
						case 13042:
							return "integer";
						case 13043:
							return "identifier";
						case 13044:
							return "number";
						case 13045:
							return "integer value";
						case 13046:
							return "floating point value";
						case 13047:
							return "object";
						case 13048:
							return "column heading";
						case 13049:
						case 13050:
						case 13051:
						case 13052:
						case 13053:
						case 13054:
						case 13055:
						case 13056:
						case 13057:
						case 13058:
						case 13059:
						case 13060:
						case 13061:
						case 13062:
						case 13063:
						case 13064:
						case 13065:
						case 13066:
						case 13067:
						case 13068:
						case 13069:
						case 13070:
						case 13071:
						case 13072:
						case 13073:
						case 13074:
						case 13075:
							break;
						case 13076:
							return "an assignment";
						case 13077:
							return "a cursor declaration";
						case 13078:
							return "replication filter";
						case 13079:
							return "variable assignment";
						case 13080:
							return "statistics";
						case 13081:
							return "file";
						case 13082:
							return "filegroup";
						case 13083:
							return "server";
						case 13084:
							return "write";
						case 13085:
							return "function";
						case 13086:
							return "database collation";
						case 13087:
							return "drop";
						case 13088:
							return "alter";
						case 13089:
							return "lock";
						case 13090:
							return "thread";
						case 13091:
							return "communication buffer";
						default:
							switch (error)
							{
							case 14002:
								return "Could not find the 'Sync' subsystem with the task ID %ld.";
							case 14003:
								return "You must supply a publication name.";
							case 14004:
								return "%s must be in the current database.";
							case 14005:
								return "Could not drop publication. A subscription exists to it.";
							case 14006:
								return "Could not drop the publication.";
							case 14007:
							case 14011:
							case 14024:
							case 14026:
							case 14041:
							case 14044:
							case 14045:
							case 14060:
							case 14064:
							case 14072:
							case 14073:
							case 14079:
							case 14081:
							case 14082:
							case 14083:
							case 14084:
							case 14086:
							case 14087:
							case 14103:
							case 14104:
							case 14116:
							case 14125:
							case 14127:
							case 14130:
							case 14131:
							case 14132:
							case 14133:
							case 14134:
							case 14140:
							case 14141:
							case 14142:
							case 14145:
							case 14160:
							case 14161:
							case 14162:
							case 14163:
							case 14164:
							case 14165:
							case 14166:
							case 14167:
							case 14168:
							case 14169:
							case 14170:
							case 14171:
							case 14172:
							case 14173:
							case 14174:
							case 14175:
							case 14176:
							case 14177:
							case 14178:
							case 14179:
							case 14180:
							case 14181:
							case 14182:
							case 14183:
							case 14184:
							case 14185:
							case 14186:
							case 14187:
							case 14188:
							case 14189:
							case 14190:
							case 14191:
							case 14192:
							case 14193:
							case 14194:
							case 14195:
							case 14196:
							case 14197:
							case 14198:
							case 14305:
							case 14306:
							case 14307:
							case 14308:
							case 14309:
							case 14310:
							case 14311:
							case 14312:
							case 14313:
							case 14314:
							case 14315:
							case 14316:
							case 14317:
							case 14318:
							case 14319:
							case 14320:
							case 14321:
							case 14322:
							case 14323:
							case 14324:
							case 14325:
							case 14326:
							case 14327:
							case 14328:
							case 14329:
							case 14330:
							case 14331:
							case 14332:
							case 14333:
							case 14334:
							case 14335:
							case 14336:
							case 14337:
							case 14338:
							case 14339:
							case 14340:
							case 14341:
							case 14342:
							case 14343:
							case 14344:
							case 14345:
							case 14346:
							case 14347:
							case 14348:
							case 14349:
							case 14365:
							case 14366:
							case 14367:
							case 14368:
							case 14369:
							case 14370:
							case 14371:
							case 14372:
							case 14373:
							case 14374:
							case 14375:
							case 14376:
							case 14377:
							case 14378:
							case 14379:
							case 14380:
							case 14381:
							case 14382:
							case 14383:
							case 14384:
							case 14385:
							case 14386:
							case 14387:
							case 14388:
							case 14389:
							case 14390:
							case 14391:
							case 14392:
							case 14393:
							case 14394:
							case 14395:
							case 14396:
							case 14397:
							case 14398:
							case 14399:
							case 14400:
							case 14401:
							case 14402:
							case 14403:
							case 14404:
							case 14405:
							case 14406:
							case 14407:
							case 14408:
							case 14409:
							case 14431:
							case 14432:
							case 14433:
							case 14434:
							case 14435:
							case 14436:
							case 14437:
							case 14438:
							case 14439:
							case 14443:
							case 14444:
							case 14445:
							case 14446:
							case 14447:
							case 14448:
							case 14449:
							case 14452:
							case 14453:
							case 14454:
							case 14455:
							case 14456:
							case 14457:
							case 14458:
							case 14459:
							case 14460:
							case 14461:
							case 14462:
							case 14463:
							case 14464:
							case 14465:
							case 14466:
							case 14467:
							case 14468:
							case 14469:
							case 14470:
							case 14471:
							case 14472:
							case 14473:
							case 14474:
							case 14475:
							case 14476:
							case 14477:
							case 14478:
							case 14479:
							case 14480:
							case 14481:
							case 14482:
							case 14483:
							case 14484:
							case 14485:
							case 14486:
							case 14487:
							case 14488:
							case 14489:
							case 14490:
							case 14491:
							case 14492:
							case 14493:
							case 14494:
							case 14495:
							case 14496:
							case 14497:
							case 14498:
							case 14499:
							case 14508:
							case 14509:
							case 14510:
							case 14511:
							case 14512:
							case 14513:
							case 14514:
							case 14515:
							case 14516:
							case 14517:
							case 14518:
							case 14519:
							case 14520:
							case 14521:
							case 14522:
							case 14523:
							case 14524:
							case 14525:
							case 14526:
							case 14527:
							case 14528:
							case 14529:
							case 14530:
							case 14531:
							case 14532:
							case 14533:
							case 14534:
							case 14535:
							case 14536:
							case 14537:
							case 14538:
							case 14582:
							case 14583:
							case 14584:
								break;
							case 14008:
								return "There are no publications.";
							case 14009:
								return "There are no articles for publication '%s'.";
							case 14010:
								return "The remote server is not defined as a subscription server.";
							case 14012:
								return "The @status parameter value must be either 'active' or 'inactive'.";
							case 14013:
								return "This database is not enabled for publication.";
							case 14014:
								return "The synchronization method (@sync_method) must be '[bcp] native', '[bcp] character', 'concurrent' or 'concurrent_c'.";
							case 14015:
								return "The replication frequency (@repl_freq) must be either 'continuous' or 'snapshot'.";
							case 14016:
								return "The publication '%s' already exists.";
							case 14017:
								return "Invalid @restricted parameter value. Valid options are 'true' or 'false'.";
							case 14018:
								return "Could not create the publication.";
							case 14019:
								return "The @operation parameter value must be either 'add' or 'drop'.";
							case 14020:
								return "Could not obtain the column ID for the specified column. Schema replication failed.";
							case 14021:
								return "The column was not added correctly to the article.";
							case 14022:
								return "The @property parameter value must be either  'description', 'sync_object', 'type', 'ins_cmd', 'del_cmd', 'upd_cmd', 'filter', 'dest_table', 'dest_object', 'creation_script', 'pre_creation_cmd', 'status', 'schema_option', or 'destination_owner'.";
							case 14023:
								return "The type must be '[indexed view] logbased', '[indexed view] logbased manualfilter', '[indexed view] logbased manualview', '[indexed view] logbased manualboth',  or '( view | indexed view | proc | func ) schema only'.";
							case 14025:
								return "Article update successful.";
							case 14027:
								return "%s does not exist in the current database.";
							case 14028:
								return "Only user tables, materialized views, and stored procedures can be published as 'logbased' articles.";
							case 14029:
								return "The vertical partition switch must be either 'true' or 'false'.";
							case 14030:
								return "The article '%s' exists in publication '%s'.";
							case 14031:
								return "User tables and views are the only valid synchronization objects.";
							case 14032:
								return "The value of parameter %s cannot be 'all'. It is reserved by replication stored procedures.";
							case 14033:
								return "Could not change replication frequency because there are active subscriptions on the publication.";
							case 14034:
								return "The publication name (@publication) cannot be the keyword 'all'.";
							case 14035:
								return "The replication option '%s' of database '%s' has already been set to true.";
							case 14036:
								return "Could not enable database for publishing.";
							case 14037:
								return "The replication option '%s' of database '%s' has been set to false.";
							case 14038:
								return "Could not disable database for publishing.";
							case 14039:
								return "Could not construct column clause for article view. Reduce the number of columns or create the view manually.";
							case 14040:
								return "The server '%s' is already a Subscriber.";
							case 14042:
								return "Could not create Subscriber.";
							case 14043:
								return "The parameter %s cannot be NULL.";
							case 14046:
								return "Could not drop article. A subscription exists on it.";
							case 14047:
								return "Could not drop %s.";
							case 14048:
								return "The server '%s' is not a Subscriber.";
							case 14049:
								return "Stored procedures for replication are the only objects that can be used as a filter.";
							case 14050:
								return "No subscription is on this publication or article.";
							case 14051:
								return "The parameter value must be 'sync_type' or 'dest_db'.";
							case 14052:
								return "The @sync_type parameter value must be 'automatic' or 'none'.";
							case 14053:
								return "The subscription could not be updated at this time.";
							case 14054:
								return "The subscription was updated successfully.";
							case 14055:
								return "The subscription does not exist.";
							case 14056:
								return "The subscription could not be dropped at this time.";
							case 14057:
								return "The subscription could not be created.";
							case 14058:
								return "The subscription already exists.";
							case 14059:
								return "Materialized view articles cannot be created for publications with the properties allow_sync_tran, allow_queued_tran, or allow_dts.";
							case 14061:
								return "The @pre_creation_cmd parameter value must be 'none', 'drop', 'delete', or 'truncate'.";
							case 14062:
								return "The Subscriber was dropped.";
							case 14063:
								return "The remote server does not exist or has not been designated as a valid Subscriber.";
							case 14065:
								return "The @status parameter value must be 'initiated', 'active', 'inactive', or 'subscribed'.";
							case 14066:
								return "The previous status must be 'active', 'inactive', or 'subscribed'.";
							case 14067:
								return "The status value is the same as the previous status value.";
							case 14068:
								return "Could not update sysobjects. The subscription status could not be changed.";
							case 14069:
								return "Could not update sysarticles. The subscription status could not be changed.";
							case 14070:
								return "Could not update the distribution database subscription table. The subscription status could not be changed.";
							case 14071:
								return "Could not find the Distributor or the distribution database for the local server. The Distributor may not be installed, or the local server may not be configured as a Publisher at the Distributor.";
							case 14074:
								return "The server '%s' is already listed as a Publisher.";
							case 14075:
								return "The Publisher could not be created at this time.";
							case 14076:
								return "Could not grant replication login permission to '%s'.";
							case 14077:
								return "The publication was updated successfully.";
							case 14078:
								return "The parameter must be 'description', 'taskid', 'sync_method', 'status', 'repl_freq', 'restricted', 'retention', 'immediate_sync', 'enabled_for_internet', 'allow_push', 'allow_pull', 'allow_anonymous', or 'retention'.";
							case 14080:
								return "The remote server does not exist or has not been designated as a valid Publisher.";
							case 14085:
								return "The Subscriber information could not be obtained from the Distributor.";
							case 14088:
								return "The table '%s' must have a primary key to be published using the transaction-based method.";
							case 14089:
								return "The clustered index on materialized view '%s' may not contain nullable columns if it is to be published using the transaction-based method.";
							case 14090:
								return "Error evaluating article synchronization object after column drop. The filter clause for article '%s' must not reference the dropped column.";
							case 14091:
								return "The @type parameter passed to sp_helpreplicationdb must be either 'pub' or 'sub'.";
							case 14092:
								return "Could not change article because there is an existing subscription to the article.";
							case 14093:
								return "Cannot grant or revoke access directly on publication '%s' because it uses the default publication access list.";
							case 14094:
								return "Could not subscribe to article '%s' because heterogeneous Subscriber '%s' does not support the @pre_creation_cmd parameter value 'truncate'.";
							case 14095:
								return "Could not subscribe to publication '%s' because heterogeneous Subscriber '%s' only supports the @sync_method parameter value 'bcp character' .";
							case 14096:
								return "The path and name of the table creation script must be specified if the @pre_creation_cmd parameter value is 'drop'.";
							case 14097:
								return "The 'status' value must be 'no column names', 'include column names', 'string literals', 'parameters', 'DTS horizontal partitions' or 'no DTS horizontal partitions'.";
							case 14098:
								return "Cannot drop Distribution Publisher '%s'. The remote Publisher is using '%s' as Distributor.";
							case 14099:
								return "The server '%s' is already defined as a Distributor.";
							case 14100:
								return "Specify all articles when subscribing to a publication using concurrent snapshot processing.";
							case 14101:
								return "The publication '%s' already has a Snapshot Agent defined.";
							case 14102:
								return "Specify all articles when unsubscribing from a publication using concurrent snapshot processing.";
							case 14105:
								return "You have updated the distribution database property '%s' successfully.";
							case 14106:
								return "Distribution retention periods must be greater than 0.";
							case 14107:
								return "The @max_distretention value must be larger than the @min_distretention value.";
							case 14108:
								return "Removed %ld history records from %s.";
							case 14109:
								return "The @security_mode parameter value must be 0 (SQL Server Authentication) or 1 (Windows Authentication).";
							case 14110:
								return "For stored procedure articles, the @property parameter value must be 'description', 'dest_table', 'dest_object', 'creation_script', 'pre_creation_cmd', 'schema_option', or 'destination_owner'.";
							case 14111:
								return "The @pre_creation_cmd parameter value must be 'none' or 'drop'.";
							case 14112:
								return "This procedure can be executed only against table-based articles.";
							case 14113:
								return "Could not execute '%s'. Check '%s' in the install directory.";
							case 14114:
								return "'%s' is not configured as a Distributor.";
							case 14115:
								return "The property parameter value must be %s.";
							case 14117:
								return "'%s' is not configured as a distribution database.";
							case 14118:
								return "A stored procedure can be published only as a 'serializable proc exec' article, a 'proc exec' article, or a 'proc schema only' article.";
							case 14119:
								return "Could not add the distribution database '%s'. This distribution database already exists.";
							case 14120:
								return "Could not drop the distribution database '%s'. This distributor database is associated with a Publisher.";
							case 14121:
								return "Could not drop the Distributor '%s'. This Distributor has associated distribution databases.";
							case 14122:
								return "The @article parameter value must be 'all' for immediate_sync publications.";
							case 14123:
								return "The subscription @sync_type parameter value 'manual' is no longer supported.";
							case 14124:
								return "A publication must have at least one article before a subscription to it can be created.";
							case 14126:
								return "You do not have the required permissions to complete the operation.";
							case 14128:
								return "Invalid @subscription_type parameter value. Valid options are 'push' or 'pull'.";
							case 14129:
								return "The @status parameter value must be NULL for 'automatic' sync_type when you add subscriptions to an immediate_sync publication.";
							case 14135:
								return "There is no subscription on Publisher '%s', publisher database '%s', publication '%s'.";
							case 14136:
								return "The keyword 'all' is reserved by replication stored procedures.";
							case 14137:
								return "The @value parameter value must be either 'true' or 'false'.";
							case 14138:
								return "Invalid option name '%s'.";
							case 14139:
								return "The replication system table '%s' already exists.";
							case 14143:
								return "Cannot drop Distributor Publisher '%s'. There are Subscribers associated with it in the distribution database '%s'.";
							case 14144:
								return "Cannot drop Subscriber '%s'. There are subscriptions from it in the publication database '%s'.";
							case 14146:
								return "The article parameter '@schema_option' cannot be NULL.";
							case 14147:
								return "Restricted publications are no longer supported.";
							case 14148:
								return "Invalid '%s' value. Valid values are 'true' or 'false'.";
							case 14149:
								return "Removed %ld replication history records in %s seconds (%ld row/secs).";
							case 14150:
								return "Replication-%s: agent %s succeeded. %s";
							case 14151:
								return "Replication-%s: agent %s failed. %s";
							case 14152:
								return "Replication-%s: agent %s scheduled for retry. %s";
							case 14153:
								return "Replication-%s: agent %s warning. %s";
							case 14154:
								return "The Distributor parameter must be '@heartbeat_interval'.";
							case 14155:
								return "Invalid article ID specified for procedure script generation.";
							case 14156:
								return "The custom stored procedure was not specified in the article definition.";
							case 14157:
								return "The subscription created by Subscriber '%s' to publication '%s' has expired and has been dropped.";
							case 14158:
								return "Replication-%s: agent %s: %s.";
							case 14159:
								return "Could not change property '%s' for article '%s' because there is an existing subscription to the article.";
							case 14199:
								return "The specified job \"%s\" is not created for maintenance plans.";
							case 14200:
								return "The specified '%s' is invalid.";
							case 14201:
								return "0 (all steps) ..";
							case 14202:
								return "before or after @active_start_time";
							case 14203:
								return "sp_helplogins [excluding Windows NT groups]";
							case 14204:
								return "0 (non-idle), 1 (executing), 2 (waiting for thread), 3 (between retries), 4 (idle),  5 (suspended), 7 (performing completion actions)";
							case 14205:
								return "(unknown)";
							case 14206:
								return "0..n seconds";
							case 14207:
								return "-1 [no maximum], 0..n";
							case 14208:
								return "1..7 [1 = E-mail, 2 = Pager, 4 = NetSend]";
							case 14209:
								return "0..127 [1 = Sunday .. 64 = Saturday]";
							case 14210:
								return "notification";
							case 14211:
								return "server";
							case 14212:
								return "(all jobs)";
							case 14213:
								return "Core Job Details:";
							case 14214:
								return "Job Steps:";
							case 14215:
								return "Job Schedules:";
							case 14216:
								return "Job Target Servers:";
							case 14217:
								return "SQL Server Warning: '%s' has performed a forced defection of TSX server '%s'. Run sp_delete_targetserver at the MSX in order to complete the defection.";
							case 14218:
								return "hour";
							case 14219:
								return "minute";
							case 14220:
								return "second";
							case 14221:
								return "This job has one or more notifications to operators other than '%s'. The job cannot be targeted at remote servers as currently defined.";
							case 14222:
								return "Cannot rename the '%s' operator.";
							case 14223:
								return "Cannot modify or delete operator '%s' while this server is a %s.";
							case 14224:
								return "Warning: The server name given is not the current MSX server ('%s').";
							case 14225:
								return "Warning: Could not determine local machine name. This prevents MSX operations from being posted.";
							case 14226:
								return "%ld history entries purged.";
							case 14227:
								return "Server defected from MSX '%s'. %ld job(s) deleted.";
							case 14228:
								return "Server MSX enlistment changed from '%s' to '%s'.";
							case 14229:
								return "Server enlisted into MSX '%s'.";
							case 14230:
								return "SP_POST_MSX_OPERATION: %ld %s download instruction(s) posted.";
							case 14231:
								return "SP_POST_MSX_OPERATION Warning: The specified %s ('%s') is not involved in a multiserver job.";
							case 14232:
								return "Specify either a job_name, job_id, or an originating_server.";
							case 14233:
								return "Specify a valid job_id (or 0x00 for all jobs).";
							case 14234:
								return "The specified '%s' is invalid (valid values are returned by %s).";
							case 14235:
								return "The specified '%s' is invalid (valid values are greater than 0 but excluding %ld).";
							case 14236:
								return "Warning: Non-existent step referenced by %s.";
							case 14237:
								return "When an action of 'REASSIGN' is specified, the New Login parameter must also be supplied.";
							case 14238:
								return "%ld jobs deleted.";
							case 14239:
								return "%ld jobs reassigned to %s.";
							case 14240:
								return "Job applied to %ld new servers.";
							case 14241:
								return "Job removed from %ld servers.";
							case 14242:
								return "Only a system administrator can reassign ownership of a job.";
							case 14243:
								return "Job '%s' started successfully.";
							case 14244:
								return "Only a system administrator can reassign tasks.";
							case 14245:
								return "Specify either the @name, @id, or @loginname of the task(s) to be deleted.";
							case 14246:
								return "Specify either the @currentname or @id of the task to be updated.";
							case 14247:
								return "Only a system administrator can view tasks owned by others.";
							case 14248:
								return "This login is the owner of %ld job(s). You must delete or reassign these jobs before the login can be dropped.";
							case 14249:
								return "Specify either @taskname or @oldloginname when reassigning a task.";
							case 14250:
								return "The specified %s is too long. It must contain no more than %ld characters.";
							case 14251:
								return "Cannot specify '%s' as the operator to be notified.";
							case 14252:
								return "Cannot perform this action on a job you do not own.";
							case 14253:
								return "%ld (of %ld) job(s) stopped successfully.";
							case 14254:
								return "Job '%s' stopped successfully.";
							case 14255:
								return "The owner ('%s') of this job is either an invalid login, or is not a valid user of database '%s'.";
							case 14256:
								return "Cannot start job '%s' (ID %s) because it does not have any job server(s) defined.";
							case 14257:
								return "Cannot stop job '%s' (ID %s) because it does not have any job server(s) defined.";
							case 14258:
								return "Cannot perform this operation while SQLServerAgent is starting. Try again later.";
							case 14259:
								return "A schedule (ID %ld, '%s') for this job with this definition already exists.";
							case 14260:
								return "You do not have sufficient permission to run this command.";
							case 14261:
								return "The specified %s ('%s') already exists.";
							case 14262:
								return "The specified %s ('%s') does not exist.";
							case 14263:
								return "Target server '%s' is already a member of group '%s'.";
							case 14264:
								return "Target server '%s' is not a member of group '%s'.";
							case 14265:
								return "The MSSQLServer service terminated unexpectedly.";
							case 14266:
								return "The specified '%s' is invalid (valid values are: %s).";
							case 14267:
								return "Cannot add a job to the '%s' job category.";
							case 14268:
								return "There are no jobs at this server that originated from server '%s'.";
							case 14269:
								return "Job '%s' is already targeted at server '%s'.";
							case 14270:
								return "Job '%s' is not currently targeted at server '%s'.";
							case 14271:
								return "A target server cannot be named '%s'.";
							case 14272:
								return "Object-type and object-name must be supplied as a pair.";
							case 14273:
								return "You must provide either @job_id or @job_name (and, optionally, @schedule_name), or @schedule_id.";
							case 14274:
								return "Cannot add, update, or delete a job (or its steps or schedules) that originated from an MSX server.";
							case 14275:
								return "The originating server must be either '(local)' or '%s'.";
							case 14276:
								return "'%s' is a permanent %s category and cannot be deleted.";
							case 14277:
								return "The command script does not destroy all the objects that it creates. Revise the command script.";
							case 14278:
								return "The schedule for this job is invalid (reason: %s).";
							case 14279:
								return "Supply either @job_name or @originating_server.";
							case 14280:
								return "Supply either a job name (and job aspect), or one or more job filter parameters.";
							case 14281:
								return "Warning: The @new_owner_login_name parameter is not necessary when specifying a 'DELETE' action.";
							case 14282:
								return "Supply either a date (created or last modified) and a data comparator, or no date parameters at all.";
							case 14283:
								return "Supply @target_server_groups or @target_servers, or both.";
							case 14284:
								return "Cannot specify a job ID for a new job. An ID will be assigned by the procedure.";
							case 14285:
								return "Cannot add a local job to a multiserver job category.";
							case 14286:
								return "Cannot add a multiserver job to a local job category.";
							case 14287:
								return "The '%s' supplied has an invalid %s.";
							case 14288:
								return "%s cannot be before %s.";
							case 14289:
								return "%s cannot contain '%s' characters.";
							case 14290:
								return "This job is currently targeted at the local server so cannot also be targeted at a remote server.";
							case 14291:
								return "This job is currently targeted at a remote server so cannot also be targeted at the local server.";
							case 14292:
								return "There are two or more tasks named '%s'. Specify %s instead of %s to uniquely identify the task.";
							case 14293:
								return "There are two or more jobs named '%s'. Specify %s instead of %s to uniquely identify the job.";
							case 14294:
								return "Supply either %s or %s to identify the job.";
							case 14295:
								return "Frequency Type 0x2 (OnDemand) is no longer supported.";
							case 14296:
								return "This server is already enlisted into MSX '%s'.";
							case 14297:
								return "Cannot enlist into the local machine.";
							case 14298:
								return "This server is not currently enlisted into an MSX.";
							case 14299:
								return "Server '%s' is an MSX. Cannot enlist one MSX into another MSX.";
							case 14300:
								return "Circular dependencies exist. Dependency evaluation cannot continue.";
							case 14301:
								return "Logins other than the current user can only be seen by members of the sysadmin role.";
							case 14302:
								return "You must upgrade your client to version 6.5 of SQL-DMO and SQL Server Enterprise Manager to connect to this server. The upgraded versions will administer both SQL Server version 6.5 and 6.0 (if sqlole65.sql is run).";
							case 14303:
								return "Stored procedure '%s' failed to access registry key.";
							case 14304:
								return "Stored procedure '%s' can run only on Windows 2000 servers.";
							case 14350:
								return "Cannot initialize COM library because CoInitialize failed.";
							case 14351:
								return "Cannot complete this operation because an unexpected error occurred.";
							case 14352:
								return "Cannot find Active Directory information in the registry for this SQL Server instance. Run sp_ActiveDirectory_SCP again.";
							case 14353:
								return "Cannot determine the service account for this SQL Server instance.";
							case 14354:
								return "Cannot start the MSSQLServerADHelper service. Verify that the service account for this SQL Server instance has the necessary permissions to start the MSSQLServerADHelper service.";
							case 14355:
								return "The MSSQLServerADHelper service is busy. Retry this operation later.";
							case 14356:
								return "The Windows Active Directory client is not installed properly on the computer where this SQL Server instance is running. LoadLibrary failed to load ACTIVEDS.DLL.";
							case 14357:
								return "Cannot list '%s' in Active Directory because the name is too long. Active Directory common names cannot exceed 64 characters.";
							case 14358:
								return "Cannot determine the SQL Server Agent proxy account for this SQL Server instance or the account is not a domain user account. Use xp_sqlagent_proxy_account to configure SQL Server Agent to use a domain user account as the proxy account.";
							case 14359:
								return "Active Directory is either not enabled on the network or not supported by the operating system.";
							case 14360:
								return "%s is already configured as TSX machine";
							case 14361:
								return "MSX server does not support mixed security mode";
							case 14362:
								return "The MSX server must be running the Standard or Enterprise edition of SQL Server";
							case 14363:
								return "The MSX server is not prepared for enlistments [there must be an operator named 'MSXOperator' defined at the MSX]";
							case 14364:
								return "The TSX server is not currently enlisted";
							case 14410:
								return "You must supply either a plan_name or a plan_id.";
							case 14411:
								return "Cannot delete this plan. The plan contains enlisted databases.";
							case 14412:
								return "The destination database is already part of a log shipping plan.";
							case 14413:
								return "This database is already log shipping.";
							case 14414:
								return "A log shipping monitor is already defined.";
							case 14415:
								return "The user name cannot be null when using SQL Server authentication.";
							case 14416:
								return "This stored procedure must be run in msdb.";
							case 14417:
								return "Cannot delete the monitor server while databases are participating in log shipping.";
							case 14418:
								return "The specified @backup_file_name was not created from database '%s'.";
							case 14419:
								return "The specified @backup_file_name is not a database backup.";
							case 14420:
								return "The log shipping source %s.%s has not backed up for %s minutes.";
							case 14421:
								return "The log shipping destination %s.%s is out of sync by %s minutes.";
							case 14422:
								return "Supply either @plan_id or @plan_name.";
							case 14423:
								return "Other databases are enlisted on this plan and must be removed before the plan can be deleted.";
							case 14424:
								return "The database '%s' is already involved in log shipping.";
							case 14425:
								return "The database '%s' does not seem to be involved in log shipping.";
							case 14426:
								return "A log shipping monitor is already defined. Call sp_define_log_shipping_monitor with @delete_existing = 1.";
							case 14427:
								return "A user name is necessary for SQL Server security.";
							case 14428:
								return "Could not remove the monitor as there are still databases involved in log shipping.";
							case 14429:
								return "There are still secondary servers attached to this primary.";
							case 14430:
								return "Invalid destination path %s.";
							case 14440:
								return "Could not set single user mode.";
							case 14441:
								return "Role change succeeded.";
							case 14442:
								return "Role change failed.";
							case 14450:
								return "The specified @backup_file_name was not taken from database '%s'.";
							case 14451:
								return "The specified @backup_file_name is not a database backup.";
							case 14500:
								return "Supply either a non-zero message ID, non-zero severity, or non-null performance condition.";
							case 14501:
								return "An alert ('%s') has already been defined on this condition.";
							case 14502:
								return "The @target_name parameter must be supplied when specifying an @enum_type of 'TARGET'.";
							case 14503:
								return "The @target_name parameter should not be supplied when specifying an @enum_type of 'ALL' or 'ACTUAL'.";
							case 14504:
								return "'%s' is the fail-safe operator. You must make another operator the fail-safe operator before '%s' can be dropped.";
							case 14505:
								return "Specify a null %s when supplying a performance condition.";
							case 14506:
								return "Cannot set alerts on message ID %ld.";
							case 14507:
								return "A performance condition must be formatted as: 'object_name|counter_name|instance_name|comparator(> or < or =)|numeric value'.";
							case 14539:
								return "Only a Standard or Enterprise edition of SQL Server can be enlisted into an MSX.";
							case 14540:
								return "Only a SQL Server running on Microsoft Windows NT can be enlisted into an MSX.";
							case 14541:
								return "The version of the MSX (%s) is not recent enough to support this TSX.  Version %s or later is required at the MSX.";
							case 14542:
								return "It is invalid for any TSQL step of a multiserver job to have a non-null %s value.";
							case 14543:
								return "Login '%s' owns one or more multiserver jobs. Ownership of these jobs can only be assigned to members of the %s role.";
							case 14544:
								return "This job is owned by '%s'. Only a job owned by a member of the %s role can be a multiserver job.";
							case 14545:
								return "The %s parameter is not valid for a job step of type '%s'.";
							case 14546:
								return "The %s parameter is not supported on Windows 95/98 platforms.";
							case 14547:
								return "Warning: This change will not be downloaded by the target server(s) until an %s for the job is posted using %s.";
							case 14548:
								return "Target server '%s' does not have any jobs assigned to it.";
							case 14549:
								return "(Description not requested.)";
							case 14550:
								return "Command-Line Subsystem";
							case 14551:
								return "Replication Snapshot Subsystem";
							case 14552:
								return "Replication Transaction-Log Reader Subsystem";
							case 14553:
								return "Replication Distribution Subsystem";
							case 14554:
								return "Replication Merge Subsystem";
							case 14555:
								return "Active Scripting Subsystem";
							case 14556:
								return "Transact-SQL Subsystem";
							case 14557:
								return "[Internal]";
							case 14558:
								return "(encrypted command)";
							case 14559:
								return "(append output file)";
							case 14560:
								return "(include results in history)";
							case 14561:
								return "(normal)";
							case 14562:
								return "(quit with success)";
							case 14563:
								return "(quit with failure)";
							case 14564:
								return "(goto next step)";
							case 14565:
								return "(goto step)";
							case 14566:
								return "(idle)";
							case 14567:
								return "(below normal)";
							case 14568:
								return "(above normal)";
							case 14569:
								return "(time critical)";
							case 14570:
								return "(Job outcome)";
							case 14571:
								return "No description available.";
							case 14572:
								return "@freq_interval must be at least 1 for a daily job.";
							case 14573:
								return "@freq_interval must be a valid day of the week bitmask [Sunday = 1 .. Saturday = 64] for a weekly job.";
							case 14574:
								return "@freq_interval must be between 1 and 31 for a monthly job.";
							case 14575:
								return "@freq_relative_interval must be one of 1st (0x1), 2nd (0x2), 3rd [0x4], 4th (0x8) or Last (0x10).";
							case 14576:
								return "@freq_interval must be between 1 and 10 (1 = Sunday .. 7 = Saturday, 8 = Day, 9 = Weekday, 10 = Weekend-day) for a monthly-relative job.";
							case 14577:
								return "@freq_recurrence_factor must be at least 1.";
							case 14578:
								return "Starts whenever the CPU usage has remained below %ld percent for %ld seconds.";
							case 14579:
								return "Automatically starts when SQLServerAgent starts.";
							case 14580:
								return "job";
							case 14581:
								return "Replication Transaction Queue Reader Subsystem";
							case 14585:
								return "Only the owner of DTS Package '%s' or a member of the sysadmin role may reassign its ownership.";
							case 14586:
								return "Only the owner of DTS Package '%s' or a member of the sysadmin role may create new versions of it.";
							case 14587:
								return "Only the owner of DTS Package '%s' or a member of the sysadmin role may drop it or any of its versions.";
							case 14588:
								return "ID.VersionID =";
							case 14589:
								return "[not specified]";
							case 14590:
								return "DTS Package '%s' already exists with a different ID in this category.";
							case 14591:
								return "DTS Category '%s' already exists in the specified parent category.";
							case 14592:
								return "DTS Category '%s' was found in multiple parent categories. You must uniquely specify the category to be dropped.";
							case 14593:
								return "DTS Category '%s' contains packages and/or other categories. You must drop these first, or specify a recursive drop.";
							case 14594:
								return "DTS Package";
							case 14595:
								return "DTS Package '%s' exists in different categories. You must uniquely specify the package.";
							case 14596:
								return "DTS Package '%s' exists in another category.";
							case 14597:
								return "DTS Package ID '%s' already exists with a different name.";
							case 14598:
								return "Cannot drop the Local, Repository, or LocalDefault DTS categories.";
							case 14599:
								return "Name";
							default:
								switch (error)
								{
								case 15001:
									return "Object '%ls' does not exist or is not a valid object for this operation.";
								case 15002:
									return "The procedure '%s' cannot be executed within a transaction.";
								case 15003:
									return "Only members of the %s role can execute this stored procedure.";
								case 15004:
									return "Name cannot be NULL.";
								case 15005:
									return "Statistics for all tables have been updated.";
								case 15006:
									return "'%s' is not a valid name because it contains invalid characters.";
								case 15007:
									return "The login '%s' does not exist.";
								case 15008:
									return "User '%s' does not exist in the current database.";
								case 15009:
									return "The object '%s' does not exist in database '%s'.";
								case 15010:
									return "The database '%s' does not exist. Use sp_helpdb to show available databases.";
								case 15011:
									return "Database option '%s' does not exist.";
								case 15012:
									return "The device '%s' does not exist. Use sp_helpdevice to show available devices.";
								case 15013:
									return "Table '%s': No columns without statistics found.";
								case 15014:
									return "The role '%s' does not exist in the current database.";
								case 15015:
									return "The server '%s' does not exist. Use sp_helpserver to show available servers.";
								case 15016:
									return "The default '%s' does not exist.";
								case 15017:
									return "The rule '%s' does not exist.";
								case 15018:
									return "Table '%s': Creating statistics for the following columns:";
								case 15019:
									return "The extended stored procedure '%s' does not exist.";
								case 15020:
									return "Statistics have been created for the %d listed columns of the above tables.";
								case 15021:
									return "There are no remote users mapped to any local user from remote server '%s'.";
								case 15022:
									return "The specified user name is already aliased.";
								case 15023:
									return "User or role '%s' already exists in the current database.";
								case 15024:
									return "The group '%s' already exists in the current database.";
								case 15025:
									return "The login '%s' already exists.";
								case 15026:
									return "Logical device '%s' already exists.";
								case 15027:
									return "There are no remote users mapped to local user '%s' from remote server '%s'.";
								case 15028:
									return "The server '%s' already exists.";
								case 15029:
									return "The data type '%s' already exists in the current database.";
								case 15030:
									return "The read-only bit cannot be turned off because the database is in standby mode.";
								case 15031:
									return "'Virtual_device' device added.";
								case 15032:
									return "The database '%s' already exists.";
								case 15033:
									return "'%s' is not a valid official language name.";
								case 15034:
									return "The application role password must not be NULL.";
								case 15035:
									return "'%s' is not a database device.";
								case 15036:
									return "The data type '%s' does not exist.";
								case 15037:
									return "The physical data type '%s' does not allow nulls.";
								case 15038:
									return "User-defined data types based on timestamp are not allowed.";
								case 15039:
									return "The language %s already exists in syslanguages.";
								case 15040:
									return "User-defined error messages must have an ID greater than 50000.";
								case 15041:
									return "User-defined error messages must have a severity level between 1 and 25.";
								case 15043:
									return "You must specify 'REPLACE' to overwrite an existing message.";
								case 15044:
									return "'%s' is an unknown device type. Use 'disk', 'tape', or 'pipe'.";
								case 15045:
									return "The logical name cannot be NULL.";
								case 15046:
									return "The physical name cannot be NULL.";
								case 15047:
									return "The only permitted options for a tape device are 'skip' and 'noskip'.";
								case 15048:
									return "Valid values of database compatibility level are %d, %d, %d, or %d.";
								case 15049:
									return "Cannot unbind from '%s'. Use ALTER TABLE DROP CONSTRAINT.";
								case 15050:
									return "Cannot bind default '%s'. The default must be created using the CREATE DEFAULT statement.";
								case 15051:
									return "Cannot rename the table because it is published for replication.";
								case 15052:
									return "Prior to updating sysdatabases entry for database '%s', mode = %d and status = %d (status suspect_bit = %d).";
								case 15053:
									return "Objects exist which are not owned by the database owner.";
								case 15054:
									return "The current compatibility level is %d.";
								case 15055:
									return "Error. Updating sysdatabases returned @@error <> 0.";
								case 15056:
									return "No row in sysdatabases was updated because mode and status are already correctly reset. No error and no changes made.";
								case 15057:
									return "List of %s name contains spaces, which are not allowed.";
								case 15058:
									return "List of %s has too few names.";
								case 15059:
									return "List of %s has too many names.";
								case 15060:
									return "List of %s names contains name(s) which have '%s' non-alphabetic characters.";
								case 15061:
									return "Add device request denied. A physical device named '%s' already exists.";
								case 15062:
									return "The guest user cannot be mapped to a login name.";
								case 15063:
									return "The login already has an account under a different user name.";
								case 15064:
									return "PRIMARY KEY and UNIQUE KEY constraints do not have space allocated.";
								case 15065:
									return "All user IDs have been assigned.";
								case 15066:
									return "A default-name mapping of a remote login from remote server '%s' already exists.";
								case 15067:
									return "'%s' is not a local user. Remote login denied.";
								case 15068:
									return "A remote user '%s' already exists for remote server '%s'.";
								case 15069:
									return "One or more users are using the database. The requested operation cannot be completed.";
								case 15070:
									return "Object '%s' was successfully marked for recompilation.";
								case 15071:
									return "Usage: sp_addmessage <msgnum>,<severity>,<msgtext> [,<language> [,FALSE | TRUE [,REPLACE]]]";
								case 15072:
									return "Usage: sp_addremotelogin remoteserver [, loginame [,remotename]]";
								case 15073:
									return "For row in sysdatabases for database '%s', the status bit %d was forced off and mode was forced to 0.";
								case 15074:
									return "Warning: You must recover this database prior to access.";
								case 15075:
									return "The data type '%s' is reserved for future use.";
								case 15076:
									return "Default, table, and user data types must be in the current database.";
								case 15077:
									return "Rule, table, and user data type must be in the current database.";
								case 15078:
									return "The table or view must be in the current database.";
								case 15079:
									return "Queries processed: %d.";
								case 15081:
									return "Membership of the public role cannot be changed.";
								case 15082:
									return "NULL is not an acceptable parameter value for this procedure. Use a percent sign instead.";
								case 15083:
									return "Physical data type '%s' does not accept a collation";
								case 15084:
									return "The column or user data type must be in the current database.";
								case 15085:
									return "Usage: sp_addtype name, 'data type' [,'NULL' | 'NOT NULL']";
								case 15086:
									return "Invalid precision specified. Precision must be between 1 and 38.";
								case 15087:
									return "Invalid scale specified. Scale must be less than precision and positive.";
								case 15088:
									return "The physical data type is fixed length. You cannot specify the length.";
								case 15089:
									return "Cannot change the '%s' option of a database while another user is in the database.";
								case 15090:
									return "There is already a local server.";
								case 15091:
									return "You must specify a length with this physical data type.";
								case 15092:
									return "Invalid length specified. Length must be between 1 and 8000 bytes.";
								case 15093:
									return "'%s' is not a valid date order.";
								case 15094:
									return "'%s' is not a valid first day.";
								case 15095:
									return "Insert into syslanguages failed. Language not added.";
								case 15097:
									return "The size associated with an extended property cannot be more than 7,500 bytes.";
								case 15100:
									return "Usage: sp_bindefault defaultname, objectname [, 'futureonly']";
								case 15101:
									return "Cannot bind a default to a column of data type timestamp.";
								case 15102:
									return "Cannot bind a default to an identity column.";
								case 15103:
									return "Cannot bind a default to a column created with or altered to have a default value.";
								case 15104:
									return "You do not own a table named '%s' that has a column named '%s'.";
								case 15105:
									return "You do not own a data type with that name.";
								case 15106:
									return "Usage: sp_bindrule rulename, objectname [, 'futureonly']";
								case 15107:
									return "Cannot bind a rule to a column of data type text, ntext, image, or timestamp.";
								case 15109:
									return "Cannot change the owner of the master database.";
								case 15110:
									return "The proposed new database owner is already a user in the database.";
								case 15111:
									return "The proposed new database owner is already aliased in the database.";
								case 15112:
									return "The third parameter for table option 'text in row' is invalid. It should be 'on', 'off', '0', or a number from 24 through 7000.";
								case 15123:
									return "The configuration option '%s' does not exist, or it may be an advanced option.";
								case 15124:
									return "The configuration option '%s' is not unique.";
								case 15125:
									return "Trigger '%s' is not a trigger for '%s'.";
								case 15126:
									return "Trigger '%s' was not found.";
								case 15127:
									return "Cannot set the default language to a language ID not defined in syslanguages.";
								case 15129:
									return "'%d' is not a valid value for configuration option '%s'.";
								case 15130:
									return "Table '%s' already has a '%s' trigger for '%s'.";
								case 15131:
									return "Usage: sp_dbremove <dbname> [,dropdev]";
								case 15132:
									return "Cannot change default database belonging to someone else.";
								case 15133:
									return "INSTEAD OF trigger '%s' cannot be associated with an order.";
								case 15134:
									return "No alias exists for the specified user.";
								case 15135:
									return "Object is invalid. Extended properties are not permitted on '%s', or the object does not exist.";
								case 15139:
									return "The device is a RAM disk and cannot be used as a default device.";
								case 15140:
									return "Usage: sp_diskdefault logicalname {defaulton | defaultoff}";
								case 15142:
									return "Cannot drop the role '%s'.";
								case 15143:
									return "'%s' is not a valid option for the @updateusage parameter. Enter either 'true' or 'false'.";
								case 15144:
									return "The role has members. It must be empty before it can be dropped.";
								case 15174:
									return "Login '%s' owns one or more database(s). Change the owner of the following database(s) before dropping login:";
								case 15175:
									return "Login '%s' is aliased or mapped to a user in one or more database(s). Drop the user or alias before dropping the login.";
								case 15176:
									return "The only valid @parameter value is 'WITH_LOG'.";
								case 15177:
									return "Usage: sp_dropmessage <msg number> [,<language> | 'ALL']";
								case 15178:
									return "Cannot drop a message with an ID less than 50000.";
								case 15179:
									return "Message number %u does not exist.";
								case 15180:
									return "Cannot drop. The data type is being used.";
								case 15181:
									return "Cannot drop the database owner.";
								case 15182:
									return "Cannot drop the guest user from master or tempdb.";
								case 15183:
									return "The user owns objects in the database and cannot be dropped.";
								case 15184:
									return "The user owns data types in the database and cannot be dropped.";
								case 15185:
									return "There is no remote user '%s' mapped to local user '%s' from the remote server '%s'.";
								case 15190:
									return "There are still remote logins for the server '%s'.";
								case 15191:
									return "Usage: sp_dropserver server [, droplogins]";
								case 15193:
									return "This procedure can only be used on system tables.";
								case 15194:
									return "Cannot re-create index on this table.";
								case 15197:
									return "There is no text for object '%s'.";
								case 15198:
									return "The name supplied (%s) is not a user, role, or aliased login.";
								case 15200:
									return "There are no remote servers defined.";
								case 15201:
									return "There are no remote logins for the remote server '%s'.";
								case 15202:
									return "There are no remote logins defined.";
								case 15203:
									return "There are no remote logins for '%s'.";
								case 15204:
									return "There are no remote logins for '%s' on remote server '%s'.";
								case 15205:
									return "There are no servers defined.";
								case 15206:
									return "Invalid Remote Server Option: '%s'.";
								case 15210:
									return "Only members of the sysadmin role can use the loginame option. The password was not changed.";
								case 15211:
									return "Old (current) password incorrect for user. The password was not changed.";
								case 15216:
									return "'%s' is not a valid option for the @delfile parameter.";
								case 15217:
									return "Property cannot be updated or deleted. Property '%s' does not exist for '%s'.";
								case 15218:
									return "Object '%s' is not a table.";
								case 15220:
									return "Usage: sp_remoteoption [remoteserver, loginame, remotename, optname, {true | false}]";
								case 15221:
									return "Remote login option does not exist or cannot be set by user. Run sp_remoteoption with no parameters to see options.";
								case 15222:
									return "Remote login option '%s' is not unique.";
								case 15223:
									return "Error: The input parameter '%s' is not allowed to be null.";
								case 15224:
									return "Error: The value for the @newname parameter contains invalid characters or violates a basic restriction (%s).";
								case 15225:
									return "No item by the name of '%s' could be found in the current database '%s', given that @itemtype was input as '%s'.";
								case 15227:
									return "The database '%s' cannot be renamed.";
								case 15228:
									return "A member of the sysadmin role must set database '%s' to single user mode with sp_dboption before it can be renamed.";
								case 15233:
									return "Property cannot be added. Property '%s' already exists for '%s'.";
								case 15234:
									return "Object is stored in sysprocedures and has no space allocated directly.";
								case 15235:
									return "Views do not have space allocated.";
								case 15236:
									return "Column '%s' has no default.";
								case 15237:
									return "User data type '%s' has no default.";
								case 15238:
									return "Column '%s' has no rule.";
								case 15239:
									return "User data type '%s' has no rule.";
								case 15241:
									return "Usage: sp_dboption [dbname [,optname [,'true' | 'false']]]";
								case 15242:
									return "Database option '%s' is not unique.";
								case 15243:
									return "The option '%s' cannot be changed for the master database.";
								case 15244:
									return "Only members of the sysadmin role or the database owner may set database options.";
								case 15245:
									return "DBCC DBCONTROL error. Database was not placed offline.";
								case 15247:
									return "User does not have permission to perform this action.";
								case 15248:
									return "Either the parameter @objname is ambiguous or the claimed @objtype (%s) is wrong.";
								case 15249:
									return "Error: Explicit @itemtype '%s' is unrecognized (%d).";
								case 15250:
									return "The database name component of the object qualifier must be the name of the current database.";
								case 15251:
									return "Invalid '%s' specified. It must be %s.";
								case 15252:
									return "The primary or foreign key table name must be given.";
								case 15253:
									return "Syntax error parsing SQL identifier '%s'.";
								case 15254:
									return "Users other than the database owner or guest exist in the database. Drop them before removing the database.";
								case 15255:
									return "'%s' is not a valid value for @autofix. The only valid value is 'auto'.";
								case 15256:
									return "Usage: sp_certify_removable <dbname> [,'auto']";
								case 15257:
									return "The database that you are attempting to certify cannot be in use at the same time.";
								case 15258:
									return "The database must be owned by a member of the sysadmin role before it can be removed.";
								case 15261:
									return "Usage: sp_create_removable <dbname>,<syslogical>,<sysphysical>,<syssize>,<loglogical>,<logphysical>,<logsize>,<datalogical1>,<dataphysical1>,<datasize1> [,<datalogical2>,<dataphysical2>,<datasize2>...<datalogical16>,<dataphysical16>,<datasize16>]";
								case 15262:
									return "Invalid file size entered. All files must be at least 1 MB.";
								case 15264:
									return "Could not create the '%s' portion of the database.";
								case 15266:
									return "Cannot make '%s' database removable.";
								case 15269:
									return "Logical data device '%s' not created.";
								case 15270:
									return "You cannot specify a length for user data types based on sysname.";
								case 15271:
									return "Invalid @with_log parameter value. Valid values are 'true' or 'false'.";
								case 15275:
									return "FOREIGN KEY constraints do not have space allocated.";
								case 15277:
									return "The only valid @parameter_value values are 'true' or 'false'.";
								case 15278:
									return "Login '%s' is already mapped to user '%s' in database '%s'.";
								case 15279:
									return "You must add the us_english version of this message before you can add the '%s' version.";
								case 15280:
									return "All localized versions of this message must be dropped before the us_english version can be dropped.";
								case 15283:
									return "The name '%s' contains too many characters.";
								case 15284:
									return "The user has granted or revoked privileges to the following in the database and cannot be dropped.";
								case 15285:
									return "The special word '%s' cannot be used for a logical device name.";
								case 15286:
									return "Terminating this procedure. The @action '%s' is unrecognized. Try 'REPORT', 'UPDATE_ONE', or 'AUTO_FIX'.";
								case 15287:
									return "Terminating this procedure. '%s' is a forbidden value for the login name parameter in this procedure.";
								case 15289:
									return "Terminating this procedure. Cannot have an open transaction when this is run.";
								case 15290:
									return "Terminating this procedure. The Action '%s' is incompatible with the other parameter values ('%s', '%s').";
								case 15291:
									return "Terminating this procedure. The %s name '%s' is absent or invalid.";
								case 15292:
									return "The row for user '%s' will be fixed by updating its login link to a login already in existence.";
								case 15293:
									return "Barring a conflict, the row for user '%s' will be fixed by updating its link to a new login. Consider changing the new password from null.";
								case 15294:
									return "The number of orphaned users fixed by adding new logins and then updating users was %d.";
								case 15295:
									return "The number of orphaned users fixed by updating users was %d.";
								case 15298:
									return "New login created.";
								case 15300:
									return "No recognized letter is contained in the parameter value for General Permission Type (%s). Valid letters are in this set: %s .";
								case 15301:
									return "Collation '%s' is supported for Unicode data types only and cannot be set at either the database or server level.";
								case 15302:
									return "Database_Name should not be used to qualify owner.object for the parameter into this procedure.";
								case 15303:
									return "The \"user options\" config value (%d) was rejected because it would set incompatible options.";
								case 15304:
									return "The severity level of the '%s' version of this message must be the same as the severity level (%ld) of the us_english version.";
								case 15305:
									return "The @TriggerType parameter value must be 'insert', 'update', or 'delete'.";
								case 15306:
									return "Cannot change the compatibility level of replicated or distributed databases.";
								case 15307:
									return "Could not change the merge publish option because the server is not set up for replication.";
								case 15308:
									return "You must set database '%s' to single user mode with sp_dboption before fixing indexes on system tables.";
								case 15311:
									return "The file named '%s' does not exist.";
								case 15312:
									return "The file named '%s' is a primary file and cannot be removed.";
								case 15318:
									return "All fragments for database '%s' on device '%s' are now dedicated for log usage only.";
								case 15319:
									return "Error: DBCC DBREPAIR REMAP failed for database '%s' (device '%s').";
								case 15321:
									return "There was some problem removing '%s' from sysaltfiles.";
								case 15322:
									return "File '%s' was removed from tempdb, and will take effect upon server restart.";
								case 15323:
									return "The selected index does not exist on table '%s'.";
								case 15324:
									return "The option %s cannot be changed for the '%s' database.";
								case 15325:
									return "The current database does not contain a %s named '%ls'.";
								case 15326:
									return "No extended stored procedures exist.";
								case 15327:
									return "The database is now offline.";
								case 15328:
									return "The database is offline already.";
								case 15330:
									return "There are no matching rows on which to report.";
								case 15331:
									return "The user '%s' cannot take the action auto_fix due to duplicate SID.";
								case 15333:
									return "Error: The qualified @oldname references a database (%s) other than the current database.";
								case 15335:
									return "Error: The @newname value '%s' is already in use as a %s name and would cause a duplicate that is not permitted.";
								case 15336:
									return "Object '%s' cannot be renamed because the object participates in enforced dependencies.";
								case 15337:
									return "Caution: sysdepends shows that other objects (views, procedures and so on) are referencing this object by its old name. These objects will become invalid, and should be dropped and re-created promptly.";
								case 15338:
									return "The %s was renamed to '%s'.";
								case 15339:
									return "Creating '%s'.";
								case 15340:
									return "Alias user added.";
								case 15341:
									return "Granted database access to '%s'.";
								case 15354:
									return "Usage: sp_detach_db <dbname>, [TRUE|FALSE]";
								case 15355:
									return "'sys' will be a reserved user or role name in next version of SQL Server.";
								case 15358:
									return "User-defined filegroups should be made read-only.";
								case 15363:
									return "The role '%s' already exists in the current database.";
								case 15379:
									return "The server option value '%s' supplied is unrecognized.";
								case 15387:
									return "If the qualified object name specifies a database, that database must be the current database.";
								case 15388:
									return "There is no user table matching the input name '%s' in the current database.";
								case 15390:
									return "Input name '%s' does not have a matching user table or indexed view in the current database.";
								case 15394:
									return "Collation '%s' is not supported by the operating system";
								case 15395:
									return "The qualified old name could not be found for item type '%s'.";
								case 15398:
									return "Only objects in the master database owned by dbo can have the startup setting changed.";
								case 15399:
									return "Could not change startup option because this option is restricted to objects that have no parameters.";
								case 15401:
									return "Windows NT user or group '%s' not found. Check the name again.";
								case 15402:
									return "'%s' is not a fixed server role.";
								case 15405:
									return "Cannot use the reserved user or role name '%s'.";
								case 15407:
									return "'%s' is not a valid Windows NT name. Give the complete name: <domain\\username>.";
								case 15409:
									return "'%s' is not a role.";
								case 15410:
									return "User or role '%s' does not exist in this database.";
								case 15412:
									return "'%s' is not a known fixed role.";
								case 15413:
									return "Cannot make a role a member of itself.";
								case 15414:
									return "Cannot set compatibility level because database has a view or computed column that is indexed. These indexes require a SQL Server compatible database.";
								case 15415:
									return "User is a member of more than one group. sp_changegroup is set up for backward compatibility and expects membership in one group at most.";
								case 15416:
									return "Usage: sp_dbcmptlevel [dbname [, compatibilitylevel]]";
								case 15417:
									return "Cannot change the compatibility level of the '%s' database.";
								case 15418:
									return "Only members of the sysadmin role or the database owner may set the database compatibility level.";
								case 15419:
									return "Supplied parameter @sid should be binary(16).";
								case 15420:
									return "The group '%s' does not exist in this database.";
								case 15421:
									return "The user owns role(s) in the database and cannot be dropped.";
								case 15422:
									return "Application roles can only be activated at the ad hoc level.";
								case 15423:
									return "The password for application role '%s' has been changed.";
								case 15424:
									return "New role added.";
								case 15425:
									return "New application role added.";
								case 15426:
									return "You must specify a provider name with this set of properties.";
								case 15427:
									return "You must specify a provider name for unknown product '%ls'.";
								case 15428:
									return "You cannot specify a provider or any properties for product '%ls'.";
								case 15429:
									return "'%ls' is an invalid product name.";
								case 15430:
									return "Limit exceeded for number of servers.";
								case 15431:
									return "You must specify the @rolename parameter.";
								case 15432:
									return "Stored procedure '%s' can only be executed at the ad hoc level.";
								case 15433:
									return "Supplied parameter @sid is in use.";
								case 15434:
									return "Could not drop login '%s' as the user is currently logged in.";
								case 15435:
									return "Database successfully published.";
								case 15436:
									return "Database successfully enabled for subscriptions.";
								case 15437:
									return "Database successfully published using merge replication.";
								case 15438:
									return "Database is already online.";
								case 15439:
									return "Database is now online.";
								case 15440:
									return "Database is no longer published.";
								case 15441:
									return "Database is no longer enabled for subscriptions.";
								case 15442:
									return "Database is no longer enabled for merge publications.";
								case 15443:
									return "Checkpointing database that was changed.";
								case 15444:
									return "'Disk' device added.";
								case 15445:
									return "'Diskette' device added.";
								case 15446:
									return "'Tape' device added.";
								case 15447:
									return "'Pipe' device added.";
								case 15449:
									return "Type added.";
								case 15450:
									return "New language inserted.";
								case 15452:
									return "No alternate languages are available.";
								case 15453:
									return "us_english is always available, even though it is not in syslanguages.";
								case 15454:
									return "Language deleted.";
								case 15456:
									return "Valid configuration options are:";
								case 15457:
									return "Configuration option '%ls' changed from %ld to %ld. Run the RECONFIGURE statement to install.";
								case 15458:
									return "Database removed.";
								case 15459:
									return "In the current database, the specified object references the following:";
								case 15460:
									return "In the current database, the specified object is referenced by the following:";
								case 15461:
									return "Object does not reference any object, and no objects reference it.";
								case 15462:
									return "File '%s' closed.";
								case 15463:
									return "Device dropped.";
								case 15467:
									return "Type has been dropped.";
								case 15469:
									return "No constraints have been defined for this object.";
								case 15470:
									return "No foreign keys reference this table.";
								case 15471:
									return "The object comments have been encrypted.";
								case 15472:
									return "The object does not have any indexes.";
								case 15473:
									return "Settable remote login options.";
								case 15475:
									return "The database is renamed and in single user mode.";
								case 15476:
									return "A member of the sysadmin role must reset the database to multiuser mode with sp_dboption.";
								case 15477:
									return "Caution: Changing any part of an object name could break scripts and stored procedures.";
								case 15478:
									return "Password changed.";
								case 15479:
									return "Login dropped.";
								case 15480:
									return "Could not grant login access to '%s'.";
								case 15481:
									return "Granted login access to '%s'.";
								case 15482:
									return "Could not deny login access to '%s'.";
								case 15483:
									return "Denied login access to '%s'.";
								case 15484:
									return "Could not revoke login access from '%s'.";
								case 15485:
									return "Revoked login access from '%s'.";
								case 15486:
									return "Default database changed.";
								case 15487:
									return "%s's default language is changed to %s.";
								case 15488:
									return "'%s' added to role '%s'.";
								case 15489:
									return "'%s' dropped from role '%s'.";
								case 15490:
									return "The dependent aliases were also dropped.";
								case 15491:
									return "User has been dropped from current database.";
								case 15492:
									return "Alias user dropped.";
								case 15493:
									return "Role dropped.";
								case 15494:
									return "The application role '%s' is now active.";
								case 15495:
									return "Application role dropped.";
								case 15496:
									return "Group changed.";
								case 15497:
									return "Could not add login using sp_addlogin (user = %s). Terminating this procedure.";
								case 15498:
									return "Inside txn_1a_, update failed. Will roll back (1a1).";
								case 15499:
									return "The dependent aliases were mapped to the new database owner.";
								case 15500:
									return "The dependent aliases were dropped.";
								case 15501:
									return "Database owner changed.";
								case 15502:
									return "Setting database owner to SA.";
								case 15503:
									return "Giving ownership of all objects to the database owner.";
								case 15504:
									return "Deleting users except guest and the database owner from sysusers.";
								case 15505:
									return "Cannot change owner of object '%ls' or one of its child objects because the new owner '%ls' already has an object with the same name.";
								case 15511:
									return "Default bound to column.";
								case 15512:
									return "Default bound to data type.";
								case 15513:
									return "The new default has been bound to columns(s) of the specified user data type.";
								case 15514:
									return "Rule bound to table column.";
								case 15515:
									return "Rule bound to data type.";
								case 15516:
									return "The new rule has been bound to column(s) of the specified user data type.";
								case 15519:
									return "Default unbound from table column.";
								case 15520:
									return "Default unbound from data type.";
								case 15521:
									return "Columns of the specified user data type had their defaults unbound.";
								case 15522:
									return "Rule unbound from table column.";
								case 15523:
									return "Rule unbound from data type.";
								case 15524:
									return "Columns of the specified user data type had their rules unbound.";
								case 15525:
									return "sp_checknames is used to search for non 7-bit ASCII characters.";
								case 15526:
									return "in several important columns of system tables. The following";
								case 15527:
									return "columns are searched:";
								case 15528:
									return "In master:";
								case 15536:
									return "In all databases:";
								case 15543:
									return "Looking for non 7-bit ASCII characters in the system tables of database '%s'.";
								case 15544:
									return "Table.column '%s'";
								case 15545:
									return "The following database names contain non 7-bit ASCII characters.";
								case 15546:
									return "If you wish to change these names, use '%s'.";
								case 15547:
									return "The following logins have default database names that contain";
								case 15548:
									return "non 7-bit ASCII characters. If you wish to change these names use";
								case 15549:
									return "sp_defaultdb.";
								case 15550:
									return "The following servers have 'initialization file' names that contain";
								case 15551:
									return "non 7-bit ASCII characters. If you wish to change these names,";
								case 15552:
									return "use UPDATE.";
								case 15553:
									return "Database '%s' has no object, user, and so on";
								case 15554:
									return "names that contain non 7-bit ASCII characters.";
								case 15555:
									return "The database name provided '%s' must be the current database when executing this stored procedure.";
								case 15564:
									return "The following device names contain non 7-bit ASCII characters.";
								case 15565:
									return "The following login names contain non 7-bit ASCII characters.";
								case 15566:
									return "The following remote login names contain non 7-bit ASCII characters.";
								case 15567:
									return "The following server names contain non 7-bit ASCII characters.";
								case 15568:
									return "The following column and parameter names contain non 7-bit ASCII characters.";
								case 15569:
									return "The following index names contain non 7-bit ASCII characters.";
								case 15570:
									return "The following object names contain non 7-bit ASCII characters.";
								case 15571:
									return "The following segment names contain non 7-bit ASCII characters.";
								case 15572:
									return "The following data type names contain non 7-bit ASCII characters.";
								case 15573:
									return "The following user or role names contain non 7-bit ASCII characters.";
								case 15574:
									return "This object does not have any statistics.";
								case 15575:
									return "This object does not have any statistics or indexes.";
								case 15576:
									return "You cannot set network name on server '%ls' because it is not a linked SQL Server.";
								case 15577:
									return "Warning: A linked server that refers to the originating server is not a supported scenario.  If you wish to use a four-part name to reference a local table, please use the actual server name rather than an alias.";
								case 15600:
									return "An invalid parameter or option was specified for procedure '%s'.";
								case 15601:
									return "Full-Text Search is not enabled for the current database. Use sp_fulltext_database to enable Full-Text Search.";
								case 15604:
									return "Cannot drop full-text catalog '%ls' because it contains a full-text index.";
								case 15605:
									return "A full-text index for table '%ls' has already been created.";
								case 15606:
									return "You must first create a full-text index on table '%ls'.";
								case 15607:
									return "'%ls' is not a valid index to enforce a full-text search key. You must specify a unique, non-nullable, single-column index.";
								case 15608:
									return "Full-text search has already been activated for table '%ls'.";
								case 15609:
									return "Cannot activate full-text search for table '%ls' because no columns have been enabled for full-text search.";
								case 15610:
									return "You must deactivate full-text search on table '%ls' before adding columns to or removing columns from the full-text index.";
								case 15611:
									return "Column '%ls' of table '%ls' cannot be used for full-text search because it is not a character-based column.";
								case 15612:
									return "DBCC DBCONTROL error. Database was not made read-only.";
								case 15613:
									return "The database is now read-only.";
								case 15614:
									return "The database already is read-only.";
								case 15615:
									return "DBCC DBCONTROL error. Database was not made single user.";
								case 15616:
									return "The database is now single user.";
								case 15617:
									return "The database already is single user.";
								case 15618:
									return "The database is now read/write.";
								case 15619:
									return "The database already is read/write.";
								case 15620:
									return "The database is now multiuser.";
								case 15621:
									return "The database already is multiuser.";
								case 15622:
									return "No permission to access database '%s'.";
								case 15623:
									return "Enabling %ls option for database '%ls'.";
								case 15624:
									return "Disabling %ls option for database '%ls'.";
								case 15625:
									return "Option '%ls' not recognized for '%ls' parameter.";
								case 15626:
									return "You attempted to acquire a transactional application lock without an active transaction.";
								case 15627:
									return "sp_dboption command failed.";
								case 15630:
									return "Full-text search must be activated on table '%ls' before this operation can be performed.";
								case 15631:
									return "Full-text change tracking is currently enabled for table '%ls'.";
								case 15632:
									return "Full-text change tracking must be started on table '%ls' before full-text auto propagation can begin.";
								case 15633:
									return "Full-text auto propagation is currently enabled for table '%ls'.";
								case 15634:
									return "Full-text change tracking must be started on table '%ls' before the changes can be flushed.";
								case 15635:
									return "Cannot execute '%ls' because the database is in read-only access mode.";
								case 15636:
									return "Full-text catalog '%ls' cannot be populated because the database is in single-user access mode.";
								case 15637:
									return "Full-text index for table '%ls' cannot be populated because the database is in single-user access mode.";
								case 15638:
									return "Warning: Full-text index for table '%ls' cannot be populated because the database is in single-user access mode. Change tracking is stopped for this table. Use sp_fulltext_table to start change tracking.";
								case 15639:
									return "Warning: Table '%s' does not have the option 'text in row' enabled and has full-text indexed columns that are of type image, text, or ntext. Full-text change tracking cannot track WRITETEXT or UPDATETEXT operations performed on these columns.";
								case 15640:
									return "sp_fulltext_table 'start_full' must be executed on table '%ls'. Columns affecting the index have been added or dropped since the last index full population.";
								case 15642:
									return "The ongoing population is necessary to ensure an up-to-date index. If needed, stop change tracking, and then deactivate the full-text index population.";
								case 15643:
									return "Warning: This operation did not succeed on one or more tables. A table may be inactive, or a full-text index population may already be active.";
								case 15644:
									return "Full-text index population failed to start on this table. Execute sp_fulltext_table '%ls', '%ls' to update the index.";
								case 15645:
									return "Column '%ls' does not exist.";
								case 15646:
									return "Column '%ls' is not a computed column.";
								case 15647:
									return "No views with schema binding reference this table.";
								}
								break;
							}
							break;
						}
					}
					else if (error <= 17168)
					{
						switch (error)
						{
						case 16801:
							return "sp_dropwebtask requires at least one defined parameter @outputfile or @procname.";
						case 16802:
							return "sp_dropwebtask cannot find the specified task.";
						case 16803:
							return "sp_runwebtask requires at least one defined parameter @outputfile or @procname.";
						case 16804:
							return "SQL Web Assistant: Could not establish a local connection to SQL Server.";
						case 16805:
							return "SQL Web Assistant: Could not execute the SQL statement.";
						case 16806:
							return "SQL Web Assistant: Could not bind the parameter to the SQL statement.";
						case 16807:
							return "SQL Web Assistant: Could not obtain a bind token.";
						case 16808:
							return "SQL Web Assistant: Could not find the existing trigger. This could be due to encryption.";
						case 16809:
							return "SQL Web Assistant failed on the call to SQLGetData.";
						case 16810:
							return "SQL Web Assistant failed on the call to SQLFetch.";
						case 16811:
							return "SQL Web Assistant failed to bind a results column.";
						case 16812:
							return "SQL Web Assistant: The @query parameter must be specified.";
						case 16813:
							return "SQL Web Assistant: Parameters can be passed either by name or position.";
						case 16814:
							return "SQL Web Assistant: Invalid parameter.";
						case 16815:
							return "SQL Web Assistant: @procname is not valid.";
						case 16816:
							return "SQL Web Assistant: @outputfile is not valid.";
						case 16817:
							return "SQL Web Assistant: Could not read the given file.";
						case 16818:
						case 16819:
						case 16835:
						case 16836:
						case 16837:
						case 16840:
						case 16872:
						case 16891:
						case 16892:
						case 16893:
						case 16894:
						case 16895:
						case 16896:
						case 16897:
						case 16898:
						case 16899:
						case 16900:
						case 16906:
						case 16908:
						case 16910:
						case 16912:
						case 16913:
						case 16918:
						case 16919:
						case 16920:
						case 16921:
						case 16923:
						case 16928:
						case 16939:
						case 16964:
						case 16965:
						case 16966:
						case 16967:
						case 16968:
						case 16969:
						case 16970:
						case 16971:
						case 16972:
						case 16973:
						case 16974:
						case 16975:
						case 16976:
						case 16977:
						case 16978:
						case 16979:
						case 16980:
						case 16981:
						case 16982:
						case 16983:
						case 16984:
						case 16985:
						case 16986:
						case 16987:
						case 16988:
						case 16989:
						case 16990:
						case 16991:
						case 16992:
						case 16993:
						case 16994:
						case 16995:
						case 16997:
						case 17001:
						case 17002:
						case 17003:
						case 17004:
						case 17005:
						case 17006:
						case 17007:
						case 17008:
						case 17009:
						case 17010:
						case 17011:
						case 17012:
						case 17013:
						case 17014:
						case 17015:
						case 17016:
						case 17017:
						case 17018:
						case 17019:
						case 17020:
						case 17021:
						case 17022:
						case 17023:
						case 17024:
						case 17025:
						case 17026:
						case 17027:
						case 17028:
						case 17029:
						case 17030:
						case 17031:
						case 17032:
						case 17033:
						case 17034:
						case 17035:
						case 17036:
						case 17037:
						case 17038:
						case 17039:
						case 17040:
						case 17041:
						case 17042:
						case 17043:
						case 17044:
						case 17045:
						case 17046:
						case 17047:
						case 17048:
						case 17049:
						case 17051:
						case 17056:
						case 17057:
						case 17058:
						case 17060:
						case 17061:
						case 17062:
						case 17063:
						case 17064:
						case 17069:
						case 17070:
						case 17071:
						case 17072:
						case 17073:
						case 17074:
						case 17075:
						case 17076:
						case 17077:
						case 17078:
						case 17079:
						case 17080:
						case 17081:
						case 17082:
						case 17083:
						case 17084:
						case 17085:
						case 17086:
						case 17087:
						case 17088:
						case 17089:
						case 17090:
						case 17091:
						case 17092:
						case 17093:
						case 17094:
						case 17095:
						case 17096:
						case 17097:
						case 17098:
						case 17099:
						case 17100:
						case 17101:
						case 17102:
						case 17103:
						case 17105:
						case 17106:
						case 17107:
						case 17108:
						case 17109:
						case 17110:
						case 17111:
						case 17115:
						case 17116:
						case 17121:
						case 17123:
						case 17129:
						case 17133:
						case 17135:
						case 17136:
						case 17137:
						case 17139:
						case 17149:
						case 17150:
						case 17152:
						case 17153:
						case 17155:
						case 17158:
						case 17159:
							break;
						case 16820:
							return "SQL Web Assistant failed because the state of the Web task in msdb..MSwebtasks is invalid.";
						case 16821:
							return "SQL Web Assistant: Could not open the output file.";
						case 16822:
							return "SQL Web Assistant: Could not open the template file.";
						case 16823:
							return "SQL Web Assistant: Could not allocate enough memory to satisfy this request.";
						case 16824:
							return "SQL Web Assistant: The template file specified in the Web task has a bad size.";
						case 16825:
							return "SQL Web Assistant: Could not read the template file.";
						case 16826:
							return "SQL Web Assistant: Could not find the specified marker for data insertion in the template file.";
						case 16827:
							return "SQL Web Assistant: Could not write to the output file.";
						case 16828:
							return "SQL Web Assistant: @tabborder must be tinyint.";
						case 16829:
							return "SQL Web Assistant: @singlerow must be 0 or 1. Cannot specify this parameter with @nrowsperpage.";
						case 16830:
							return "SQL Web Assistant: The @blobfmt parameter specification is invalid.";
						case 16831:
							return "SQL Web Assistant: The output file name is mandatory for every column specified in the @blobfmt parameter.";
						case 16832:
							return "SQL Web Assistant: Procedure called with too many parameters.";
						case 16833:
							return "SQL Web Assistant: @nrowsperpage must be a positive number and it cannot be used with @singlerow.";
						case 16834:
							return "SQL Web Assistant: Read/write operation on text, ntext, or image column failed.";
						case 16838:
							return "SQL Web Assistant: Could not find the table in the HTML file.";
						case 16839:
							return "SQL Web Assistant: Could not find the matching end table tag in the HTML file.";
						case 16841:
							return "SQL Web Assistant: The @datachg parameter cannot be specified with the given @whentype value.";
						case 16842:
							return "SQL Web Assistant: Could not find and drop the necessary trigger for updating the Web page.";
						case 16843:
							return "SQL Web Assistant: Could not add the necessary trigger for the @datachg parameter. There could be an existing trigger on the table with missing or encrypted text.";
						case 16844:
							return "SQL Web Assistant: Incorrect syntax for the @datachg parameter.";
						case 16845:
							return "SQL Web Assistant: @datachg must be specified for the given @whentype option.";
						case 16846:
							return "SQL Web Assistant: @unittype and/or @numunits must be specified for the given @whentype option.";
						case 16847:
							return "SQL Web Assistant: @fixedfont must be 0 or 1.";
						case 16848:
							return "SQL Web Assistant: @bold must be 0 or 1.";
						case 16849:
							return "SQL Web Assistant: @italic must be 0 or 1.";
						case 16850:
							return "SQL Web Assistant: @colheaders must be 0 or 1.";
						case 16851:
							return "SQL Web Assistant: @lastupdated must be 0 or 1.";
						case 16852:
							return "SQL Web Assistant: @HTMLheader must be in the range 1 to 6.";
						case 16853:
							return "SQL Web Assistant: @username is not valid.";
						case 16854:
							return "SQL Web Assistant: @dbname is not valid.";
						case 16855:
							return "SQL Web Assistant: @whentype must be in the range 1 to 9.";
						case 16856:
							return "SQL Web Assistant: @unittype must be in the range 1 to 4.";
						case 16857:
							return "SQL Web Assistant: @targetdate is invalid. It must be a valid date after 1900-01-01.";
						case 16858:
							return "SQL Web Assistant: The @targettime parameter must be between 0 and 240000.";
						case 16859:
							return "SQL Web Assistant: @dayflags must be 1, 2, 4, 8, 16, 32, or 64.";
						case 16860:
							return "SQL Web Assistant: @numunits must be greater than 0.";
						case 16861:
							return "SQL Web Assistant: @targetdate must be specified for the given @whentype option.";
						case 16862:
							return "SQL Web Assistant: @dayflags must be specified for the given @whentype option.";
						case 16863:
							return "SQL Web Assistant: URL specification is invalid.";
						case 16864:
							return "SQL Web Assistant: @blobfmt is invalid. The file must include the full path to the output_file location.";
						case 16865:
							return "SQL Web Assistant: URL hyperlink text column must not be of the image data type.";
						case 16866:
							return "SQL Web Assistant: Could not obtain the number of columns in @query.";
						case 16867:
							return "SQL Web Assistant: URL hyperlink text column is missing in @query.";
						case 16868:
							return "SQL Web Assistant failed on the call to SQLColAttribute.";
						case 16869:
							return "SQL Web Assistant: Columns of data type image cannot have a template.";
						case 16870:
							return "SQL Web Assistant: Internal error. Could not read @ parameters.";
						case 16871:
							return "SQL Web Assistant: Invalid @charset. Execute sp_enumcodepages for a list of character sets.";
						case 16873:
							return "SQL Web Assistant: Invalid @codepage. Execute sp_enumcodepages for a list of code pages.";
						case 16874:
							return "SQL Web Assistant: Internal error. Cannot translate to the specified code page.";
						case 16875:
							return "SQL Web Assistant: Translation to the desired code page is unavailable on this system.";
						case 16876:
							return "SQL Web Assistant: Internal error. Could not obtain COM interface ID.";
						case 16877:
							return "SQL Web Assistant: Internal error. Could not obtain COM language ID.";
						case 16878:
							return "SQL Web Assistant: Internal error. Could not initialize COM library.";
						case 16879:
							return "SQL Web Assistant: Internal error. Could not translate from Unicode to the specified code page.";
						case 16880:
							return "SQL Web Assistant: Internal error. Could not create translation object. Make sure that the file MLang.dll is in your system directory.";
						case 16881:
							return "SQL Web Assistant: This version is not supported on Win32s of Windows 3.1.";
						case 16882:
							return "SQL Web Assistant: Web task not found. Verify the name of the task for possible errors.";
						case 16883:
							return "SQL Web Assistant: Could not list Web task parameters. xp_readwebtask requires @procname.";
						case 16884:
							return "SQL Web Assistant: Procedure name is required to convert Web tasks.";
						case 16885:
							return "SQL Web Assistant: Could not upgrade the Web task to 7.0. The Web task will remain in 6.5 format and will need to be re-created.";
						case 16886:
							return "SQL Web Assistant: Could not update Web tasks system table. The Web task remains in 6.5 format.";
						case 16887:
							return "SQL Web Assistant: @procname parameter is missing. The parameter is required to upgrade a Web task to 7.0.";
						case 16888:
							return "SQL Web Assistant: Source code page is not supported on the system.  Ensure @charset and @codepage language files are installed on your system.";
						case 16889:
							return "SQL Web Assistant: Could not send Web task row to the client.";
						case 16890:
							return "SQL Web Assistant: ODS error occurred. Could not send Web task parameters.";
						case 16901:
							return "%hs: This feature has not been implemented yet.";
						case 16902:
							return "%hs: The value of parameter %hs is invalid.";
						case 16903:
							return "%hs procedure called with incorrect number of parameters.";
						case 16904:
							return "sp_cursor: optype: You can only specify ABSOLUTE in conjunction with DELETE or UPDATE.";
						case 16905:
							return "The cursor is already open.";
						case 16907:
							return "%hs is not allowed in cursor statements.";
						case 16909:
							return "%hs: The cursor identifier value provided (%x) is not valid.";
						case 16911:
							return "%hs: The fetch type %hs cannot be used with forward only cursors.";
						case 16914:
							return "%hs procedure called with too many parameters.";
						case 16915:
							return "A cursor with the name '%.*ls' already exists.";
						case 16916:
							return "A cursor with the name '%.*ls' does not exist.";
						case 16917:
							return "Cursor is not open.";
						case 16922:
							return "Cursor Fetch: Implicit conversion from data type %s to %s is not allowed.";
						case 16924:
							return "Cursorfetch: The number of variables declared in the INTO list must match that of selected columns.";
						case 16925:
							return "The fetch type %hs cannot be used with dynamic cursors.";
						case 16926:
							return "sp_cursoroption: The column ID (%d) does not correspond to a text, ntext, or image column.";
						case 16927:
							return "Cannot fetch into text, ntext, and image variables.";
						case 16929:
							return "The cursor is READ ONLY.";
						case 16930:
							return "The requested row is not in the fetch buffer.";
						case 16931:
							return "There are no rows in the current fetch buffer.";
						case 16932:
							return "The cursor has a FOR UPDATE list and the requested column to be updated is not in this list.";
						case 16933:
							return "The cursor does not include the table being modified or the table is not updatable through the cursor.";
						case 16934:
							return "Optimistic concurrency check failed. The row was modified outside of this cursor.";
						case 16935:
							return "No parameter values were specified for the sp_cursor-%hs statement.";
						case 16936:
							return "sp_cursor: One or more values parameters were invalid.";
						case 16937:
							return "A server cursor is not allowed on a remote stored procedure or stored procedure with more than one SELECT statement. Use a default result set or client cursor.";
						case 16938:
							return "sp_cursoropen/sp_cursorprepare: The statement parameter can only be a single select or a single stored procedure.";
						case 16940:
							return "Cannot specify UPDLOCK or TABLOCKX with READ ONLY or INSENSITIVE cursors.";
						case 16941:
							return "Cursor updates are not allowed on tables opened with the NOLOCK option.";
						case 16942:
							return "Could not generate asynchronous keyset. The cursor has been deallocated.";
						case 16943:
							return "Could not complete cursor operation because the table schema changed after the cursor was declared.";
						case 16944:
							return "Cannot specify UPDLOCK or TABLOCKX on a read-only table in a cursor.";
						case 16945:
							return "The cursor was not declared.";
						case 16946:
							return "Could not open the cursor because one or more of its tables have gone out of scope.";
						case 16947:
							return "No rows were updated or deleted.";
						case 16948:
							return "The variable '%.*ls' is not a cursor variable, but it is used in a place where a cursor variable is expected.";
						case 16949:
							return "The variable '%.*ls' is a cursor variable, but it is used in a place where a cursor variable is not valid.";
						case 16950:
							return "The variable '%.*ls' does not currently have a cursor allocated to it.";
						case 16951:
							return "The variable '%.*ls' cannot be used as a parameter because a CURSOR OUTPUT parameter must not have a cursor allocated to it before execution of the procedure.";
						case 16952:
							return "A cursor variable cannot be used as a parameter to a remote procedure call.";
						case 16953:
							return "Remote tables are not updatable. Updatable keyset-driven cursors on remote tables require a transaction with the REPEATABLE_READ or SERIALIZABLE isolation level spanning the cursor.";
						case 16954:
							return "Executing SQL directly; no cursor.";
						case 16955:
							return "Could not create an acceptable cursor.";
						case 16956:
							return "Cursor created was not of the requested type.";
						case 16957:
							return "FOR UPDATE cannot be specified on a READ ONLY cursor.";
						case 16958:
							return "Could not complete cursor operation because the set options have changed since the cursor was declared.";
						case 16959:
							return "Unique table computation failed.";
						case 16960:
							return "You have reached the maximum number of cursors allowed.";
						case 16961:
							return "One or more FOR UPDATE columns have been adjusted to the first instance of their table in the query.";
						case 16962:
							return "The target object type is not updatable through a cursor.";
						case 16963:
							return "You cannot specify scroll locking on a cursor that contains a remote table.";
						case 16996:
							return "%hs cannot take output parameters.";
						case 16998:
							return "Internal Cursor Error: A cursor work table operation failed.";
						case 16999:
							return "Internal Cursor Error: The cursor is in an invalid state.";
						case 17000:
							return "Usage: sp_autostats <table_name> [, {ON|OFF} [, <index_name>] ]";
						case 17050:
							return "The '%ls' option is ignored in this edition of SQL Server.";
						case 17052:
							return "%1";
						case 17053:
							return "%1: Operating system error %2 encountered.";
						case 17054:
							return "LogEvent: Failed to report the current event. Operating system error = %1.";
						case 17055:
							return "%1 :%n%2";
						case 17059:
							return "Operating system error %1!d!: %2!hs!.";
						case 17065:
							return "SQL Server Assertion: File: <%1>, line = %2!d! %nFailed Assertion = '%3' %4.";
						case 17066:
							return "SQL Server Assertion: File: <%1>, line=%2!d! %nFailed Assertion = '%3'.";
						case 17067:
							return "SQL Server Assertion: File: <%1>, line = %2!d! %n%3.";
						case 17068:
							return "PrintStack Request";
						case 17104:
							return "Server Process ID is %1!ld!.";
						case 17112:
							return "Invalid command option %1!c!.";
						case 17113:
							return "initconfig: Error %2 opening '%1' for configuration information.";
						case 17114:
							return "initconfig: Error %2 reading configuration information from '%1'.";
						case 17117:
							return "initconfig: Number of user connections reduced to %1!ld!.";
						case 17118:
							return "upinit: Warning: Could not raise priority of %1 thread.";
						case 17119:
							return "initconfig: Number of server processes reduced to %1!ld!.";
						case 17120:
							return "SQL Server could not spawn %1 thread.";
						case 17122:
							return "initdata: Warning: Could not set working set size to %1!d! KB.";
						case 17124:
							return "SQL Server configured for %1 mode processing.";
						case 17125:
							return "Using %1 lock allocation. [%2!d!] Lock Blocks, [%3!d!] Lock Owner Blocks.";
						case 17126:
							return "SQL Server is ready for client connections";
						case 17127:
							return "initdata: No memory for kernel buffer hash table.";
						case 17128:
							return "initdata: No memory for kernel buffers.";
						case 17130:
							return "initdata: No memory for kernel locks.";
						case 17131:
							return "initdata: Not enough memory for descriptor hash tables.";
						case 17132:
							return "initdata: Not enough memory for descriptors.";
						case 17134:
							return "initmaster: Could not allocate process status structure (PSS).";
						case 17138:
							return "Could not allocate enough memory to initialize '%1'.";
						case 17140:
							return "Could not dispatch SQL Server by Service Control Manager. Operating system error = %1.";
						case 17141:
							return "Could not register Service Control Handler. Operating system error = %1.";
						case 17142:
							return "SQL Server has been paused. No new connections will be allowed.";
						case 17143:
							return "%1: Could not set Service Control Status. Operating system error = %2.";
						case 17144:
							return "SQL Server is disallowing new connections due to 'pause' request from Service Control Manager.";
						case 17145:
							return "Service Control Handler received an invalid control code = %1!d!.";
						case 17146:
							return "SQL Server is allowing new connections due to 'continue' request from Service Control Manager.";
						case 17147:
							return "SQL Server terminating because of system shutdown.";
						case 17148:
							return "SQL Server is terminating due to 'stop' request from Service Control Manager.";
						case 17151:
							return "Maximum number of pages in batch I/O is limited to %1!ld!.";
						case 17154:
							return "initdata: Not enough memory for procedure cache/hash table.";
						case 17156:
							return "initeventlog: Could not initiate the EventLog Service for the key '%1'.";
						case 17157:
							return "%1: Could not initialize Communication Layer.";
						case 17160:
							return "Could not use SQLEVN70.DLL version '%1'. SQLEVN70.DLL version '%2' was expected.";
						case 17161:
							return "Master device sector size is %1!d!. SQL Server cannot use the NO_BUFFERING option during I/O.";
						case 17162:
							return "SQL Server is starting at priority class '%1'(%2!d! %3 detected).";
						default:
							if (error == 17168)
							{
								return "SQL Server shut down because configured codepage %1!d! is not supported by the";
							}
							break;
						}
					}
					else
					{
						switch (error)
						{
						case 17176:
							return "This instance of SQL Server last reported using a process id of %1 at %2 (local) %3 (UTC).";
						case 17177:
							return "This instance of SQL Server has been using a process id of %1 since %2 (local) %3 (UTC).";
						default:
							switch (error)
							{
							case 17204:
								return "%1: Could not open device %2 for virtual device number (VDN) %3!d!.";
							case 17207:
								return "%1: Operating system error %3 during the creation/opening of physical device %2.";
							case 17208:
								return "%1: File '%2' has an incorrect size (%3!d! MB, should be %4!d! MB).";
							}
							break;
						}
					}
				}
				else if (error <= 17311)
				{
					if (error == 17218)
					{
						return "%1: Operating system error %2 on device '%3' (virtual page %4).";
					}
					switch (error)
					{
					case 17249:
						return "%1: Negative outstanding I/O count in process ID = %2!d!.";
					case 17250:
					case 17251:
						break;
					case 17252:
						return "%1: Actual bytes transferred (%2!d!) does not match requested amount (%3!d!) on device '%4' (virtual page %5).";
					case 17253:
						return "The sector size for device %1 is %2!d!. SQL Server cannot use the NO_BUFFERING option during I/O on this device.";
					case 17254:
						return "Warning: Cannot use NO_BUFFERING option on '%1'. Operating system error %2.";
					default:
						switch (error)
						{
						case 17300:
							return "Not enough memory for process status structure (PSS) allocation.";
						case 17302:
							return "The maximum limit for connections has been reached.";
						case 17303:
							return "freepss: Bad process status structure (PSS) value.";
						case 17304:
							return "Warning: Clean_process system function called from another thread. Outstanding I/O may not complete.";
						case 17308:
							return "%1: Process %2!d! generated an access violation. SQL Server is terminating this process.";
						case 17309:
							return "The current contents of process' input buffer are '%1'.";
						case 17310:
							return "%1: Process %2!d! generated fatal exception %3!lx! %4. SQL Server is terminating this process.";
						case 17311:
							return "SQL Server is aborting. Fatal exception %1!lx! caught.";
						}
						break;
					}
				}
				else if (error <= 17430)
				{
					if (error == 17402)
					{
						return "Database '%1' set to single user mode.";
					}
					switch (error)
					{
					case 17422:
						return "closetable: Called with null session descriptor (SDES), server process ID (SPID) %1!d!.";
					case 17423:
						return "closetable: Table already closed for session descriptor (SDES) %1!08lx!.";
					case 17424:
						return "Warning: OPEN OBJECTS parameter may be too low.";
					case 17426:
						return "Run sp_configure to increase the parameter value.";
					case 17429:
						return "The srchindex system function failed for index ID = %1!d!, sridoff = %2!d!.";
					case 17430:
						return "Database '%1' set to read only mode.";
					}
				}
				else
				{
					switch (error)
					{
					case 17550:
						return "DBCC TRACEON %d, server process ID (SPID) %d.";
					case 17551:
						return "DBCC TRACEOFF %d, server process ID (SPID) %d.";
					default:
						switch (error)
						{
						case 17557:
							return "DBCC DBRECOVER failed for database ID %d.";
						case 17558:
							return "*** Bypassing recovery for database ID %d.";
						case 17560:
							return "DBCC DBREPAIR: '%ls' index restored for '%ls.%ls'.";
						case 17561:
							return "%ls index restored for %ls.%ls.";
						}
						break;
					}
				}
			}
			else if (error <= 18400)
			{
				if (error <= 18002)
				{
					if (error <= 17669)
					{
						switch (error)
						{
						case 17569:
							return "DBCC cannot find the library initialization function %ls.";
						case 17570:
							return "DBCC cannot find the function %ls in the library %ls.";
						case 17571:
							return "DBCC function %ls in the library %ls generated an access violation. SQL Server is terminating process %d.";
						case 17572:
							return "DBCC cannot free DLL %ls. SQL Server depends on this DLL to function properly.";
						default:
							switch (error)
							{
							case 17654:
								return "Warning: Process status structure (PSS) found with open session descriptor (SDES). PSPID %1!d!, PSUID %2!d!, PCURDB %3!d!, range entry %4!d!, SDESP 0x%5!lx!, object ID %6!ld!.";
							case 17655:
							case 17656:
							case 17659:
								break;
							case 17657:
								return "Attempting to change default collation to %1.";
							case 17658:
								return "SQL Server started in single user mode. Updates allowed to system catalogs.";
							case 17660:
								return "Starting without recovery.";
							case 17661:
								return "Recovering all databases but not clearing tempdb.";
							default:
								if (error == 17669)
								{
									return "Table still open. Database ID %1!d!, table ID %2!ld!.";
								}
								break;
							}
							break;
						}
					}
					else if (error <= 17753)
					{
						switch (error)
						{
						case 17674:
							return "Login: %1 %2, server process ID (SPID): %3!d!, kernel process ID (KPID): %4!d!.";
						case 17675:
							break;
						case 17676:
							return "SQL Server shutdown due to Ctrl-C or Ctrl-Break signal.";
						default:
							switch (error)
							{
							case 17750:
								return "Cannot load the DLL %ls, or one of the DLLs it references. Reason: %ls.";
							case 17751:
								return "Cannot find the function %ls in the library %ls. Reason: %ls.";
							case 17752:
								return "Extended procedure memory allocation failed for '%ls'.";
							case 17753:
								return "%.*ls can only be executed in the master database.";
							}
							break;
						}
					}
					else
					{
						switch (error)
						{
						case 17801:
							return "Unknown internal error value.";
						case 17802:
						case 17806:
						case 17810:
						case 17811:
						case 17812:
						case 17813:
						case 17816:
						case 17817:
						case 17818:
						case 17819:
						case 17821:
						case 17823:
						case 17827:
						case 17828:
						case 17829:
						case 17830:
						case 17835:
						case 17836:
						case 17860:
						case 17861:
						case 17862:
						case 17863:
						case 17864:
						case 17865:
						case 17866:
						case 17867:
							break;
						case 17803:
							return "Insufficient memory available.";
						case 17804:
							return "Invalid 'nbytes' value.";
						case 17805:
							return "Invalid buffer received from client.";
						case 17807:
							return "Invalid event '%1!ld!'.";
						case 17808:
							return "Invalid starting position specified.";
						case 17809:
							return "Could not connect. The maximum number of '%1!ld!' configured user connections are already connected. The system administrator can change the maximum to a higher value using sp_configure.";
						case 17814:
							return "Invalid function parameter.";
						case 17815:
							return "No longer waiting for client connections using Net-Library'%1!hs!'.";
						case 17820:
							return "Invalid data type parameter.";
						case 17822:
							return "Could not load Net-Library '%1!hs!'.";
						case 17824:
							return "Could not write to Net-Library '%1!hs!', loginname '%2!ls!', hostname '%3!ls!'. Connection closed.";
						case 17825:
							return "Could not close Net-Library '%1!hs!'.";
						case 17826:
							return "Could not set up Net-Library '%1!hs!'.";
						case 17831:
							return "Could not load Net-Library '%1!hs!' version '%2!hs!'. Need Net-Library version '%3!hs!' or greater.";
						case 17832:
							return "Connection opened but invalid login packet(s) sent.  Connection closed.";
						case 17833:
							return "Net-Library %1!hs!' is already in use.";
						case 17834:
							return "Using '%1!hs!' version '%2!hs!'.";
						case 17837:
							return "char data type%0";
						case 17838:
							return "variable-length char data type%0";
						case 17839:
							return "binary data type%0";
						case 17840:
							return "variable-length binary data type%0";
						case 17841:
							return "1-byte integer data type%0";
						case 17842:
							return "2-byte integer data type%0";
						case 17843:
							return "4-byte integer data type%0";
						case 17844:
							return "bit data type%0";
						case 17845:
							return "datetime data type%0";
						case 17846:
							return "datetime data type, nulls allowed%0";
						case 17847:
							return "money data type%0";
						case 17848:
							return "money data type, nulls allowed%0";
						case 17849:
							return "4-byte float data type, nulls allowed%0";
						case 17850:
							return "8-byte float data type%0";
						case 17851:
							return "8-byte float data type, nulls allowed%0";
						case 17852:
							return "4-byte datetime data type, nulls allowed%0";
						case 17853:
							return "4-byte money data type%0";
						case 17854:
							return "event type%0";
						case 17855:
							return "done packet status field%0";
						case 17856:
							return "error severity type%0";
						case 17857:
							return "4-byte integer data type, nulls allowed%0";
						case 17858:
							return "image data type%0";
						case 17859:
							return "text data type%0";
						case 17868:
							return "numeric data type%0";
						case 17869:
							return "numeric data type, nulls allowed%0";
						case 17870:
							return "decimal data type%0";
						case 17871:
							return "decimal data type, nulls allowed%0";
						case 17872:
							return "bit data type, nulls allowed%0";
						case 17873:
							return "8000-byte variable-length binary data type%0";
						case 17874:
							return "8000-byte variable-length character data type%0";
						case 17875:
							return "8000-byte binary data type%0";
						case 17876:
							return "8000-byte character data type%0";
						case 17877:
							return "8000-byte Unicode character data type%0";
						case 17878:
							return "8000-byte Unicode variable-length character data type%0";
						case 17879:
							return "Unicode text data type%0";
						case 17880:
							return "uniqueidentifier data type%0";
						case 17881:
							return "'%1!ls!' is an unsupported Open Data Services API.";
						case 17882:
							return "Error accepting connection request via Net-Library '%1!hs!'. Execution continuing.";
						case 17883:
							return "The Scheduler %1!ld! appears to be hung. SPID %2!ld!, ECID %3!ld!, UMS Context 0x%4!p!";
						case 17884:
							return "Potential deadlocks exist on all the schedulers";
						default:
							if (error == 18002)
							{
								return "Stored function '%.*ls' in the library '%.*ls' generated an access violation. SQL Server is terminating process %d.";
							}
							break;
						}
					}
				}
				else if (error <= 18113)
				{
					switch (error)
					{
					case 18052:
						return "Error: %1!d!, Severity: %2!d!, State: %3!d!.";
					case 18053:
						return "Error: %1!d!, Severity: %2!d!, State: %3!d!%n%4%5.";
					default:
						if (error == 18100)
						{
							return "Process ID %d killed by hostname %.*ls, host process ID %d.";
						}
						if (error == 18113)
						{
							return "SQL Server shutdown after verifying system indexes.";
						}
						break;
					}
				}
				else if (error <= 18227)
				{
					if (error == 18124)
					{
						return "Default collation successfully changed.";
					}
					switch (error)
					{
					case 18200:
						return "%1: Backup device ID %2!d! out of range.";
					case 18201:
						return "ksconsole: Cannot create ConsBufMutex: %1.";
					case 18203:
						return "ksconsole: Cannot create %1 : %2.";
					case 18204:
						return "%1: Backup device '%2' failed to %3. Operating system error = %4.";
					case 18205:
						return "%1: Could not initialize console operation.";
					case 18207:
						return "%1: Null request packet.";
					case 18208:
						return "%1: Backup device ID %2!d! is not active.";
					case 18209:
						return "ksconsole: Could not send request to console client.";
					case 18210:
						return "%1: %2 failure on backup device '%3'. Operating system error %4.";
					case 18211:
						return "ksconsole: Could not receive request from console client.";
					case 18213:
						return "ksconsole: Console input request for type 0x%1!x!, ID 0x%2!x! failed.";
					case 18214:
						return "%1: Server console thread not running.";
					case 18215:
						return "%1: Response type 0x%2!x!, ID 0x%3!x! not found in request.";
					case 18216:
						return "%1: Could not access console mutex. Operating system error %2.";
					case 18217:
						return "%1: Type 0x%2!x! not implemented.";
					case 18218:
						return "%1: Incorrect number of parameters: %2!d!.";
					case 18219:
						return "ksconsole: Could not close console connection.";
					case 18221:
						return "ksconsole: Reinitializing the console.";
					case 18223:
						return "%1: No console client connected. Start CONSOLE.EXE.";
					case 18225:
						return "Tape '%1' (Family ID: %2, sequence %3) mounted on tape drive '%4'.";
					case 18227:
						return "Unnamed tape (Family ID: %1, sequence %2) mounted on tape drive '%3'.";
					}
				}
				else
				{
					switch (error)
					{
					case 18257:
						return "%1: Device or media does not support %2.";
					case 18258:
					case 18259:
					case 18260:
					case 18261:
					case 18262:
					case 18263:
						break;
					case 18264:
						return "Database backed up: Database: %1, creation date(time): %2(%3), pages dumped: %4!d!, first LSN: %5, last LSN: %6, number of dump devices: %9!d!, device information: (%10).";
					case 18265:
						return "Log backed up: Database: %1, creation date(time): %2(%3), first LSN: %4, last LSN: %5, number of dump devices: %7!d!, device information: (%8).";
					case 18266:
						return "Database file backed up: Database: %1, creation date(time): %2(%3), file list: (%4), pages dumped: %5!d!, number of dump devices: %8!d!, device information: (%9).";
					case 18267:
						return "Database restored: Database: %1, creation date(time): %2(%3), first LSN: %4, last LSN: %5, number of dump devices: %7!d!, device information: (%8).";
					case 18268:
						return "Log restored: Database: %1, creation date(time): %2(%3), first LSN: %4, last LSN: %5, number of dump devices: %7!d!, device information: (%8).";
					case 18269:
						return "Database file restored: Database: %1, creation date(time): %2(%3), file list: (%4), number of dump devices: %6!d!, device information: (%7).";
					case 18270:
						return "Database differential changes backed up: Database: %1, creation date(time): %2(%3), pages dumped: %4!d!, first LSN: %5, last LSN: %6, full backup LSN: %7, number of dump devices: %10!d!, device information: (%11).";
					case 18271:
						return "Database  changes restored: Database: %1, creation date(time): %2(%3), first LSN: %4, last LSN: %5, number of dump devices: %7!d!, device information: (%8).";
					case 18272:
						return "I/O error on backup or restore restart-checkpoint file '%1'. Operating system error %2. The statement is proceeding but is non-restartable.";
					case 18273:
						return "Could not clear '%1' bitmap in database '%2' due to error %3!d!.  A subsequent backup operation may be slower/larger than normal.";
					case 18274:
						return "Tape '%1' (Family ID: %2, sequence %3) dismounted from tape drive '%4'.";
					case 18275:
						return "Unnamed tape (Family ID: %1, sequence %2) dismounted from tape drive '%3'.";
					case 18276:
						return "Database file differential changes backed up: Database: %1, creation date(time): %2(%3), file list: (%4), pages dumped: %5!d!, number of dump devices: %8!d!, device information: (%9).";
					case 18277:
						return "Database file changes restored: Database: %1, creation date(time): %2(%3), file list: (%4), number of dump devices: %6!d!, device information: (%7).";
					case 18278:
						return "Database log truncated: Database: %1.";
					default:
						if (error == 18400)
						{
							return "Checkpoint process is terminating due to a fatal exception.";
						}
						break;
					}
				}
			}
			else if (error <= 18836)
			{
				if (error <= 18502)
				{
					switch (error)
					{
					case 18450:
						return "Login failed for user '%ls'. Reason: Not defined as a valid user of a trusted SQL Server connection.";
					case 18451:
						return "Login failed for user '%ls'. Only administrators may connect at this time.";
					case 18452:
						return "Login failed for user '%ls'. Reason: Not associated with a trusted SQL Server connection. If you are using Kerberos authentication, confirm that the Service Principal Name is set properly.";
					case 18453:
						return "Login succeeded for user '%ls'. Connection: Trusted.";
					case 18454:
						return "Login succeeded for user '%ls'. Connection: Non-Trusted.";
					case 18455:
						return "Login succeeded for user '%ls'.";
					case 18456:
						return "Login failed for user '%ls'.";
					case 18457:
						return "Login failed for user '%ls'. Reason: User name contains a mapping character or is longer than 30 characters.";
					case 18458:
						return "Login failed. The maximum simultaneous user count of %d licenses for this server has been exceeded. Additional licenses should be obtained and registered through the Licensing application in the Windows NT Control Panel.";
					case 18459:
						return "Login failed. The maximum workstation licensing limit for SQL Server access has been exceeded.";
					case 18460:
						return "Login failed. The maximum simultaneous user count of %d licenses for this '%ls' server has been exceeded. Additional licenses should be obtained and installed or you should upgrade to a full version.";
					case 18461:
						return "Login failed for user '%ls'. Reason: Server is in single user mode. Only one administrator can connect at this time.";
					default:
						switch (error)
						{
						case 18482:
							return "Could not connect to server '%ls' because '%ls' is not defined as a remote server.";
						case 18483:
							return "Could not connect to server '%ls' because '%ls' is not defined as a remote login at the server.";
						case 18484:
						case 18486:
						case 18487:
						case 18488:
						case 18489:
							break;
						case 18485:
							return "Could not connect to server '%ls' because it is not configured for remote access.";
						case 18490:
							return "Maximum number of processors supported is '%1!ld!'.";
						case 18491:
							return "Could not start due to invalid serial number.";
						case 18492:
							return "The license agreement has been violated for this '%1' version of SQL Server. Cannot start.";
						default:
							switch (error)
							{
							case 18500:
								return "Could not load startup handler DLL '%1'.";
							case 18501:
								return "Could not load startup handler function '%1'.";
							case 18502:
								return "Could not add startup handler '%1'.";
							}
							break;
						}
						break;
					}
				}
				else if (error <= 18800)
				{
					if (error == 18666)
					{
						return "Could not free up descriptor in rel_desclosed() system function.";
					}
					switch (error)
					{
					case 18750:
						return "%ls: The parameter '%ls' is invalid.";
					case 18751:
						return "%ls procedure called with incorrect number of parameters.";
					case 18752:
						return "Another log reader is replicating the database.";
					case 18754:
						return "Could not open table %d.";
					case 18755:
						return "Could not allocate memory for replication.";
					case 18756:
						return "Could not get replication information for table %d.";
					case 18757:
						return "The database is not published.";
					case 18759:
						return "Replication failure. File '%ls', line %d.";
					case 18760:
						return "Invalid %ls statement for article %d.";
					case 18761:
						return "Commit record at (%ls) has already been distributed. Check DBTABLE.";
					case 18762:
						return "Invalid begin LSN (%ls) for commit record (%ls). Check DBTABLE.";
					case 18763:
						return "Commit record (%ls) reports oldest active LSN as (0:0:0).";
					case 18764:
						return "Execution of filter stored procedure %d failed. See the SQL Server errorlog for more information.";
					case 18765:
						return "Begin LSN specified for replication log scan is invalid.";
					case 18766:
						return "The replbeginlsn field in the DBTABLE is invalid.";
					case 18767:
						return "The specified begin LSN (%ls) for replication log scan occurs before replbeginlsn (%ls).";
					case 18768:
						return "The specified LSN (%ls) for repldone log scan occurs before the current start of replication in the log (%ls).";
					case 18769:
						return "The specified LSN (%ls) for repldone log scan is not a replicated commit record.";
					case 18770:
						return "The specified LSN (%ls) for repldone log scan is not present in the transaction log.";
					case 18771:
						return "Invalid storage type %d specified writing variant of type %d.";
					case 18772:
						return "Invalid server data type (%d) specified in repl type lookup.";
					case 18773:
						return "Could not locate text information records for column %d during command construction.";
					case 18774:
						return "The stored procedure sp_replsetoriginator must be executed within a transaction.";
					case 18775:
						return "The Log Reader Agent encountered an unexpected log record of type %u encountered while processing DML operation.";
					case 18776:
						return "An error occurred while waiting on the article cache access event.";
					case 18777:
						return "%s: Error initializing MSMQ components";
					case 18778:
						return "%s: Error opening Microsoft Message Queue %s";
					case 18779:
						return "%s: Number of delete and insert log records mismatch in bounded update, insert:%d, delete:%d, beginLSN:(%ls), endLSN(%ls)";
					case 18800:
						return "Warning: Index '%1' on '%2' in database '%3' may be corrupt because of expression evaluation changes in this release. Drop and re-create the index.";
					}
				}
				else
				{
					switch (error)
					{
					case 18831:
						return ";// Database ID %d. Could not find object descriptor for object ID %ld.";
					case 18832:
						break;
					case 18833:
						return "Database ID %d. Could not find clustered index on system table ID %ld. This index should exist in all databases. Run DBCC CHECKTABLE on sysindexes in the database.";
					default:
						if (error == 18836)
						{
							return "Database ID %d. Could not find object ID %ld in sysobjects. This system catalog should exist in all databases. Run DBCC CHECKTABLE on sysobjects in this database.";
						}
						break;
					}
				}
			}
			else if (error <= 19015)
			{
				if (error <= 18895)
				{
					switch (error)
					{
					case 18841:
						return "Could not locate entry in sysdatabases for database '%.*ls'. No entry found with that name.";
					case 18842:
						break;
					case 18843:
						return "Could not find database ID %d in sysdatabases.";
					default:
						switch (error)
						{
						case 18872:
							return "Rec_finish: getnext SCAN_NOINDEX on sysdatabases.dbid=%d failed.";
						case 18874:
							return "Rec_complete: Could not open controlling database (ID %d) of controlling database in multi-database transaction";
						case 18875:
							return "Recovering database '%.*s'.";
						case 18876:
							return "%d transactions rolled forward in database '%.*ls' (%d).";
						case 18877:
							return "%d transactions rolled back in database '%.*ls' (%d).";
						case 18883:
							return ";//Database ID %d: Attempt to mark database SUSPECT. Getnext NC scan on sysobjects.dbid failed.";
						case 18884:
							return ";//Database '%.*s' (ID %d). Recovery failed. Run DBCC.";
						case 18885:
							return "Page #%lx from table ID #%ld, database ID #%d, not found in cache.";
						case 18886:
							return "Page #%lx from sysindexes in database ID #%X not in cache after reading it into cache.";
						case 18887:
							return "Cannot recover the master database. Exiting.";
						case 18892:
							return "Extent ID %ld which should belong to syslogs belongs to object ID %ld.";
						case 18894:
							return "No more room in the transaction table.";
						case 18895:
							return "Transaction (%d, %d) not found in the transaction table.";
						}
						break;
					}
				}
				else
				{
					if (error == 18901)
					{
						return "Could not build an allocation map for the database '%.*s'. Database does not have a DBINFO structure.";
					}
					switch (error)
					{
					case 19000:
						return "ODBC error encountered, State = %1, native error = %2, error message = %3.";
					case 19001:
						return "Windows NT Error encountered, %1.";
					case 19002:
						return "MS SQL SNMP Extension Agent starting, %1, version %2.";
					case 19003:
						return "MS SQL SNMP Extension Agent reconnecting.";
					case 19004:
						return "MS SQL SNMP Extension Agent stopping.";
					case 19010:
						return "RPC Net-Library listening on: %1.";
					case 19011:
						return "SuperSocket info: %1.";
					case 19012:
						return "SuperSocket Info: Bind failed on TCP port %1.";
					case 19013:
						return "SQL server listening on %1.";
					case 19014:
						return "Invalid Protocol specified for a %1 instance: %2.";
					case 19015:
						return "Encryption requested but no valid certificate was found. SQL Server terminating.";
					}
				}
			}
			else if (error <= 20100)
			{
				switch (error)
				{
				case 19030:
					return "SQL Trace started.";
				case 19031:
					return "SQL Trace stopped.";
				case 19032:
					return "SQL Trace stopped due to server shutdown.";
				case 19033:
					return "Server started with '-f'. Auditing will not be started.";
				case 19034:
					return "Cannot start C2 audit trace. SQL Server is shutting down.";
				default:
					switch (error)
					{
					case 20001:
						return "There is no nickname for article '%s' in publication '%s'.";
					case 20002:
						return "The filter '%s' already exists for article '%s' in publication '%s'.";
					case 20003:
						return "Could not generate nickname for '%s'.";
					case 20007:
						return "The system tables for merge replication could not be dropped successfully.";
					case 20008:
						return "The system tables for merge replication could not be created successfully.";
					case 20009:
						return "The article '%s' could not be added to the publication '%s'.";
					case 20010:
						return "The Snapshot Agent corresponding to the publication '%s' could not be dropped.";
					case 20011:
						return "Cannot set incompatible publication properties. The 'allow_anonymous' property of a publication depends on the 'immediate_sync' property.";
					case 20012:
						return "The subscription type '%s' is not allowed on publication '%s'.";
					case 20013:
						return "The publication property '%s' cannot be changed when there are subscriptions on it.";
					case 20014:
						return "Invalid @schema_option value.";
					case 20015:
						return "Could not remove directory '%ls'. Check the security context of xp_cmdshell and close other processes that may be accessing the directory.";
					case 20016:
						return "Invalid @subscription_type value. Valid values are 'pull' or 'anonymous'.";
					case 20017:
						return "The subscription on the Subscriber does not exist.";
					case 20018:
						return "The @optional_command_line is too long. Use an agent definition file.";
					case 20019:
						return "Replication database option '%s' cannot be set unless the database is a publishing database or a distribution database.";
					case 20020:
						return "The article resolver supplied is either invalid or nonexistent.";
					case 20021:
						return "The subscription could not be found.";
					case 20023:
						return "Invalid @subscriber_type value. Valid options are 'local', 'global', 'anonymous', or 'repub'.";
					case 20025:
						return "The publication name must be unique. The specified publication name '%s' has already been used.";
					case 20026:
						return "The publication '%s' does not exist.";
					case 20027:
						return "The article '%s' does not exist.";
					case 20028:
						return "The Distributor has not been installed correctly. Could not enable database for publishing.";
					case 20029:
						return "The Distributor has not been installed correctly. Could not disable database for publishing.";
					case 20030:
						return "The article '%s' already exists on another publication with a different column tracking option.";
					case 20031:
						return "Could not delete the row because it does not exist.";
					case 20032:
						return "'%s' is not defined as a Subscriber for '%s'.";
					case 20033:
						return "Invalid publication type.";
					case 20034:
						return "Publication '%s' does not support '%s' subscriptions.";
					case 20036:
						return "The Distributor has not been installed correctly.";
					case 20037:
						return "The article '%s' already exists in another publication with a different article resolver.";
					case 20038:
						return "The article filter could not be added to the article '%s' in the publication '%s'.";
					case 20039:
						return "The article filter could not be dropped from the article '%s' in the publication '%s'.";
					case 20040:
						return "Could not drop the article(s) from the publication '%s'.";
					case 20041:
						return "Transaction rolled back. Could not execute trigger. Retry your transaction.";
					case 20043:
						return "Could not change the article '%s' because the publication has already been activated.";
					case 20044:
						return "The priority property is invalid for local subscribers.";
					case 20045:
						return "You must supply an article name.";
					case 20046:
						return "The article does not exist.";
					case 20047:
						return "You are not authorized to perform this operation.";
					case 20049:
						return "The priority value should not be larger than 100.0.";
					case 20050:
						return "The retention period must be greater than or equal to %d.";
					case 20051:
						return "The Subscriber is not registered.";
					case 20054:
						return "Current database is not enabled for publishing.";
					case 20055:
						return "Table '%s' cannot be published for merge replication because it has a timestamp column.";
					case 20056:
						return "Table '%s' cannot be republished.";
					case 20057:
						return "The profile name '%s' already exists for the specified agent type.";
					case 20058:
						return "The @agent_type must be 1 (Snapshot), 2 (Logreader), 3 (Distribution), or 4 (Merge)";
					case 20059:
						return "The @profile_type must be 0 (System) or 1 (Custom)";
					case 20060:
						return "Compatibility level cannot be smaller than 60.";
					case 20061:
						return "The compatibility level of this database must be set to 70 or higher to be enabled for merge publishing.";
					case 20062:
						return "Updating columns with the rowguidcol property is not allowed.";
					case 20064:
						return "Cannot drop profile. Either it is not defined or it is defined as the default profile.";
					case 20065:
						return "Cannot drop profile because it is in use.";
					case 20066:
						return "Profile not defined.";
					case 20067:
						return "The parameter name '%s' already exists for the specified profile.";
					case 20068:
						return "The article cannot be created on table '%s' because it has more than %d columns.";
					case 20069:
						return "Cannot validate a merge article that uses looping join filters.";
					case 20070:
						return "Cannot update subscription row.";
					case 20072:
						return "Cannot update Subscriber information row.";
					case 20073:
						return "Articles can be added or changed only at the Publisher.";
					case 20074:
						return "Only a table object can be published as a \"table\" article for merge replication.";
					case 20075:
						return "The 'status' parameter value must be either 'active' or 'unsynced'.";
					case 20076:
						return "The @sync_mode parameter value must be 'native' or 'character'.";
					case 20077:
						return "Problem encountered generating replica nickname.";
					case 20078:
						return "The @property parameter value must be 'sync_type', 'priority', or 'description'.";
					case 20079:
						return "Invalid @subscription_type parameter value. Valid options are 'push', 'pull', or 'both'.";
					case 20081:
						return "Publication property '%s' cannot be NULL.";
					case 20084:
						return "Publication '%s' cannot be subscribed to by Subscriber database '%s'.";
					case 20086:
						return "Publication '%s' does not support the nosync type because it contains a table that does not have a rowguidcol column.";
					case 20087:
						return "You cannot push an anonymous subscription.";
					case 20088:
						return "Only assign priorities that are greater than or equal to 0 and less than 100.";
					case 20089:
						return "Could not get license information correctly.";
					case 20090:
						return "Could not get version information correctly.";
					case 20091:
						return "sp_mergesubscription_cleanup is used to clean up push subscriptions. Use sp_dropmergepullsubscription to clean up pull or anonymous subscriptions.";
					case 20100:
						return "Cannot drop Subscriber '%s'. There are existing subscriptions.";
					}
					break;
				}
			}
			else
			{
				switch (error)
				{
				case 20500:
					return "The updatable Subscriber stored procedure '%s' does not exist in sysobjects.";
				case 20501:
					return "Could not insert into sysarticleupdates using sp_articlecolumn.";
				case 20502:
					return "Invalid '%s' value. Valid values are 'read only', 'sync tran', 'queued tran', or 'failover'.";
				case 20503:
					return "Invalid '%s' value in '%s'. The publication is not enabled for '%s' updatable subscriptions.";
				case 20504:
				case 20513:
				case 20514:
				case 20539:
				case 20544:
				case 20615:
				case 20626:
				case 20627:
				case 20628:
				case 20629:
				case 20630:
				case 20631:
				case 20632:
				case 20633:
				case 20634:
				case 20635:
				case 20636:
				case 20637:
				case 20638:
				case 20639:
				case 20640:
				case 20641:
				case 20642:
				case 20643:
				case 20644:
				case 20645:
				case 20646:
				case 20647:
				case 20648:
				case 20649:
				case 20650:
				case 20651:
				case 20652:
				case 20653:
				case 20654:
				case 20655:
				case 20656:
				case 20657:
				case 20658:
				case 20659:
				case 20660:
				case 20661:
				case 20662:
				case 20663:
				case 20664:
				case 20665:
				case 20666:
				case 20667:
				case 20668:
				case 20669:
				case 20670:
				case 20671:
				case 20672:
				case 20673:
				case 20674:
				case 20675:
				case 20676:
				case 20677:
				case 20678:
				case 20679:
				case 20680:
				case 20681:
				case 20682:
				case 20683:
				case 20684:
				case 20685:
				case 20686:
				case 20687:
				case 20688:
				case 20689:
				case 20690:
				case 20691:
				case 20692:
				case 20693:
				case 20694:
				case 20695:
				case 20696:
				case 20697:
				case 20698:
				case 20699:
				case 20700:
				case 20701:
				case 20702:
				case 20703:
				case 20704:
				case 20705:
				case 20706:
				case 20707:
				case 20708:
				case 20709:
				case 20710:
				case 20711:
				case 20712:
				case 20713:
				case 20714:
				case 20715:
				case 20716:
				case 20717:
				case 20718:
				case 20719:
				case 20720:
				case 20721:
				case 20722:
				case 20723:
				case 20724:
				case 20725:
				case 20726:
				case 20727:
				case 20728:
				case 20729:
				case 20730:
				case 20731:
				case 20732:
				case 20733:
				case 20734:
				case 20735:
				case 20736:
				case 20737:
				case 20738:
				case 20739:
				case 20740:
				case 20741:
				case 20742:
				case 20743:
				case 20744:
				case 20745:
				case 20746:
				case 20747:
				case 20748:
				case 20749:
				case 20750:
				case 20751:
				case 20752:
				case 20753:
				case 20754:
				case 20755:
				case 20756:
				case 20757:
				case 20758:
				case 20759:
				case 20760:
				case 20761:
				case 20762:
				case 20763:
				case 20764:
				case 20765:
				case 20766:
				case 20767:
				case 20768:
				case 20769:
				case 20770:
				case 20771:
				case 20772:
				case 20773:
				case 20774:
				case 20775:
				case 20776:
				case 20777:
				case 20778:
				case 20779:
				case 20780:
				case 20781:
				case 20782:
				case 20783:
				case 20784:
				case 20785:
				case 20786:
				case 20787:
				case 20788:
				case 20789:
				case 20790:
				case 20791:
				case 20792:
				case 20793:
				case 20794:
				case 20795:
				case 20796:
				case 20797:
				case 20798:
				case 20799:
				case 20800:
				case 20801:
				case 20802:
				case 20803:
				case 20804:
				case 20805:
				case 20806:
				case 20807:
				case 20808:
				case 20809:
				case 20810:
				case 20811:
				case 20812:
				case 20813:
				case 20814:
				case 20815:
				case 20816:
				case 20817:
				case 20818:
				case 20819:
				case 20820:
				case 20821:
				case 20822:
				case 20823:
				case 20824:
				case 20825:
				case 20826:
				case 20827:
				case 20828:
				case 20829:
				case 20830:
				case 20831:
				case 20832:
				case 20833:
				case 20834:
				case 20835:
				case 20836:
				case 20837:
				case 20838:
				case 20839:
				case 20840:
				case 20841:
				case 20842:
				case 20843:
				case 20844:
				case 20845:
				case 20846:
				case 20847:
				case 20848:
				case 20849:
				case 20850:
				case 20851:
				case 20852:
				case 20853:
				case 20854:
				case 20855:
				case 20856:
				case 20857:
				case 20858:
				case 20859:
				case 20860:
				case 20861:
				case 20862:
				case 20863:
				case 20864:
				case 20865:
				case 20866:
				case 20867:
				case 20868:
				case 20869:
				case 20870:
				case 20871:
				case 20872:
				case 20873:
				case 20874:
				case 20875:
				case 20876:
				case 20877:
				case 20878:
				case 20879:
				case 20880:
				case 20881:
				case 20882:
				case 20883:
				case 20884:
				case 20885:
				case 20886:
				case 20887:
				case 20888:
				case 20889:
				case 20890:
				case 20891:
				case 20892:
				case 20893:
				case 20894:
				case 20895:
				case 20896:
				case 20897:
				case 20898:
				case 20899:
				case 20900:
				case 20901:
				case 20902:
				case 20903:
				case 20904:
				case 20905:
				case 20906:
				case 20907:
				case 20908:
				case 20909:
				case 20910:
				case 20911:
				case 20912:
				case 20913:
				case 20914:
				case 20915:
				case 20916:
				case 20917:
				case 20918:
				case 20919:
				case 20920:
				case 20921:
				case 20922:
				case 20923:
				case 20924:
				case 20925:
				case 20926:
				case 20927:
				case 20928:
				case 20929:
				case 20930:
				case 20931:
				case 20932:
				case 20933:
				case 20934:
				case 20935:
				case 20936:
				case 20937:
				case 20938:
				case 20939:
				case 20940:
				case 20941:
				case 20942:
				case 20943:
				case 20944:
				case 20945:
				case 20946:
				case 20947:
				case 20948:
				case 20949:
				case 20950:
				case 20951:
				case 20952:
				case 20953:
				case 20954:
				case 20955:
				case 20956:
				case 20957:
				case 20958:
				case 20959:
				case 20960:
				case 20961:
				case 20962:
				case 20963:
				case 20964:
				case 20965:
				case 20966:
				case 20967:
				case 20968:
				case 20969:
				case 20970:
				case 20971:
				case 20972:
				case 20973:
				case 20974:
				case 20975:
				case 20976:
				case 20977:
				case 20978:
				case 20979:
				case 20980:
				case 20981:
				case 20982:
				case 20983:
				case 20984:
				case 20985:
				case 20986:
				case 20987:
				case 20988:
				case 20989:
				case 20990:
				case 20991:
				case 20992:
				case 20993:
				case 20994:
				case 20995:
				case 20996:
				case 20997:
				case 20998:
				case 20999:
				case 21019:
				case 21020:
				case 21065:
				case 21066:
				case 21067:
				case 21068:
				case 21069:
				case 21089:
				case 21090:
				case 21091:
				case 21092:
				case 21093:
				case 21094:
				case 21095:
				case 21096:
				case 21097:
				case 21098:
				case 21099:
				case 21100:
				case 21101:
				case 21102:
				case 21103:
				case 21104:
				case 21105:
				case 21106:
				case 21155:
				case 21271:
				case 21322:
				case 21396:
				case 21397:
				case 21398:
				case 21399:
				case 21407:
				case 21408:
				case 21409:
				case 21423:
				case 21424:
				case 21425:
				case 21426:
				case 21427:
				case 21428:
				case 21429:
				case 21430:
				case 21431:
				case 21432:
				case 21433:
				case 21434:
				case 21435:
				case 21436:
				case 21437:
				case 21438:
				case 21439:
				case 21440:
				case 21441:
				case 21442:
				case 21443:
				case 21444:
				case 21445:
				case 21446:
				case 21447:
				case 21448:
				case 21449:
				case 21450:
				case 21451:
				case 21452:
				case 21453:
				case 21454:
				case 21455:
				case 21456:
				case 21457:
				case 21458:
				case 21459:
				case 21460:
				case 21461:
				case 21462:
				case 21463:
				case 21464:
				case 21465:
				case 21466:
				case 21467:
				case 21468:
				case 21469:
				case 21470:
				case 21471:
				case 21472:
				case 21473:
				case 21474:
				case 21475:
				case 21476:
				case 21477:
				case 21478:
				case 21479:
				case 21480:
				case 21481:
				case 21482:
				case 21483:
				case 21484:
				case 21485:
				case 21486:
				case 21487:
				case 21488:
				case 21489:
				case 21490:
				case 21491:
				case 21492:
				case 21493:
				case 21494:
				case 21495:
				case 21496:
				case 21497:
				case 21498:
				case 21499:
				case 21514:
					break;
				case 20505:
					return "Could not drop synchronous update stored procedure '%s' in '%s'.";
				case 20506:
					return "Source table '%s' not found in '%s'.";
				case 20507:
					return "Table '%s' not found in '%s'.";
				case 20508:
					return "Updatable Subscriptions: The text/ntext/image values inserted at Subscriber will be NULL.";
				case 20509:
					return "Updatable Subscriptions: The text/ntext/image values cannot be updated at Subscriber.";
				case 20510:
					return "Updatable Subscriptions: Cannot update identity columns.";
				case 20511:
					return "Updatable Subscriptions: Cannot update timestamp columns.";
				case 20512:
					return "Updatable Subscriptions: Rolling back transaction.";
				case 20515:
					return "Updatable Subscriptions: Rows do not match between Publisher and Subscriber. Run the Distribution Agent to refresh rows at the Subscriber.";
				case 20516:
					return "Updatable Subscriptions: Replicated data is not updatable.";
				case 20517:
					return "Updatable Subscriptions: Update of replica's primary key is not allowed unless published table has a timestamp column.";
				case 20518:
					return "Updatable Subscriptions: INSERT and DELETE operations are not supported unless published table has a timestamp column.";
				case 20519:
					return "Updatable Subscriptions: INSERT operations on tables with identity or timestamp columns are not allowed unless a primary key is defined at the Subscriber.";
				case 20520:
					return "Updatable Subscriptions: UPDATE operations on tables with identity or timestamp columns are not allowed unless a primary key is defined at the Subscriber.";
				case 20521:
					return "sp_MSmark_proc_norepl: must be a member of the db_owner or sysadmin roles.";
				case 20522:
					return "sp_MSmark_proc_norepl: invalid object name '%s'.";
				case 20523:
					return "Could not validate the article '%s'. It is not activated.";
				case 20524:
					return "Table '%s' may be out of synchronization. Rowcounts (actual: %s, expected: %s). Rowcount method %d used (0 = Full, 1 = Fast).";
				case 20525:
					return "Table '%s' might be out of synchronization. Rowcounts (actual: %s, expected %s). Checksum values (actual: %s, expected: %s).";
				case 20526:
					return "Table '%s' passed rowcount (%s) validation. Rowcount method %d used (0 = Full, 1 = Fast).";
				case 20527:
					return "Table '%s' passed rowcount (%s) and checksum validation. Checksum is not compared for any text or image columns.";
				case 20528:
					return "Log Reader Agent startup message.";
				case 20529:
					return "Starting agent.";
				case 20530:
					return "Run agent.";
				case 20531:
					return "Detect nonlogged agent shutdown.";
				case 20532:
					return "Replication agent schedule.";
				case 20533:
					return "Replication agents checkup";
				case 20534:
					return "Detects replication agents that are not logging history actively.";
				case 20535:
					return "Removes replication agent history from the distribution database.";
				case 20536:
					return "Replication: agent failure";
				case 20537:
					return "Replication: agent retry";
				case 20538:
					return "Replication: expired subscription dropped";
				case 20540:
					return "Replication: agent success";
				case 20541:
					return "Removes replicated transactions from the distribution database.";
				case 20542:
					return "Detects and removes expired subscriptions from published databases.";
				case 20543:
					return "@rowcount_only parameter must be the value 0,1, or 2. 0=7.0 compatible checksum. 1=only check rowcounts. 2=new checksum functionality introduced in version 8.0.";
				case 20545:
					return "Default agent profile";
				case 20546:
					return "Verbose history agent profile.";
				case 20547:
					return "Agent profile for detailed history logging.";
				case 20548:
					return "Slow link agent profile.";
				case 20549:
					return "Agent profile for low bandwidth connections.";
				case 20550:
					return "Windows Synchronization Manager profile";
				case 20551:
					return "Profile used by the Windows Synchronization Manager.";
				case 20552:
					return "Could not clean up the distribution transaction tables.";
				case 20553:
					return "Could not clean up the distribution history tables.";
				case 20554:
					return "The agent is suspect. No response within last %ld minutes.";
				case 20555:
					return "6.x publication.";
				case 20556:
					return "Heartbeats detected for all running replication agents.";
				case 20557:
					return "Agent shutdown. For more information, see the SQL Server Agent job history for job '%s'.";
				case 20558:
					return "Table '%s' passed full rowcount validation after failing the fast check. DBCC UPDATEUSAGE will be initiated automatically.";
				case 20559:
					return "Conditional Fast Rowcount method requested without specifying an expected count. Fast method will be used.";
				case 20560:
					return "An expected checksum value was passed, but checksums will not be compared because rowcount-only checking was requested.";
				case 20561:
					return "Generated expected rowcount value of %s for %s.";
				case 20562:
					return "User delete.";
				case 20563:
					return "No longer belongs in this partial.";
				case 20564:
					return "System delete.";
				case 20565:
					return "Replication: Subscriber has failed data validation";
				case 20566:
					return "Replication: Subscriber has passed data validation";
				case 20567:
					return "Agent history clean up: %s";
				case 20568:
					return "Distribution clean up: %s";
				case 20569:
					return "Expired subscription clean up";
				case 20570:
					return "Reinitialize subscriptions having data validation failures";
				case 20571:
					return "Reinitializes all subscriptions that have data validation failures.";
				case 20572:
					return "Subscriber '%s' subscription to article '%s' in publication '%s' has been reinitialized after a validation failure.";
				case 20573:
					return "Replication: Subscription reinitialized after validation failure";
				case 20574:
					return "Subscriber '%s' subscription to article '%s' in publication '%s' failed data validation.";
				case 20575:
					return "Subscriber '%s' subscription to article '%s' in publication '%s' passed data validation.";
				case 20576:
					return "Subscriber '%s' subscription to article '%s' in publication '%s' has been reinitialized after a synchronization failure.";
				case 20577:
					return "No entries were found in msdb..sysreplicationalerts.";
				case 20578:
					return "Replication: agent custom shutdown";
				case 20579:
					return "Generated expected rowcount value of %s and expected checksum value of %s for %s.";
				case 20580:
					return "Heartbeats not detected for some replication agents. The status of these agents have been changed to 'Failed'.";
				case 20581:
					return "Cannot drop server '%s' because it is used as a Distributor in replication.";
				case 20582:
					return "Cannot drop server '%s' because it is used as a Publisher in replication.";
				case 20583:
					return "Cannot drop server '%s' because it is used as a Subscriber in replication.";
				case 20584:
					return "Cannot drop server '%s' because it is used as a Subscriber to remote Publisher '%s' in replication.";
				case 20585:
					return "Validation Failure. Object '%s' does not exist.";
				case 20586:
					return "(default destination)";
				case 20587:
					return "Invalid '%s' value for stored procedure '%s'.";
				case 20588:
					return "The subscription is not initialized. Run the Distribution Agent first.";
				case 20589:
					return "Agent profile for replicated queued transaction reader.";
				case 20590:
					return "The article property 'status' cannot include bit 64, 'DTS horizontal partitions' because the publication does not allow data transformations.";
				case 20591:
					return "Only 'DTS horizontal partitions' and 'no DTS horizontal partitions' are valid 'status' values because the publication allows data transformations.";
				case 20592:
					return "'dts horizontal partitions' and 'no dts horizontal partitions' are not valid 'status' values because the publication does not allow data transformations.";
				case 20593:
					return "Cannot modify publication '%s'.  The sync_method cannot be changed to 'native', 'concurrent' or 'concurrent_c' because the publication has subscriptions from ODBC or OLE DB Subscribers.";
				case 20594:
					return "A push subscription to the publication exists. Use sp_subscription_cleanup to drop defunct push subscriptions.";
				case 20595:
					return "Skipping error signaled.";
				case 20596:
					return "Only '%s' or members of db_owner can drop the anonymous agent.";
				case 20597:
					return "Dropped %d anonymous subscription(s).";
				case 20598:
					return "The row was not found at the Subscriber when applying the replicated command.";
				case 20599:
					return "Continue on data consistency errors.";
				case 20600:
					return "Agent profile for skipping data consistency errors. It can be used only by SQL Server Subscribers.";
				case 20601:
					return "Invalid value specified for agent parameter 'SkipErrors'.";
				case 20602:
					return "The value specified for agent parameter 'SkipErrors' is too long.";
				case 20603:
					return "The agent profile cannot be used by heterogeneous Subscribers.";
				case 20604:
					return "You do not have permissions to run agents for push subscriptions. Make sure that you specify the agent parameter 'SubscriptionType'.";
				case 20605:
					return "Invalidated the existing snapshot of the publication. Run the Snapshot Agent again to generate a new snapshot.";
				case 20606:
					return "Reinitialized subscription(s).";
				case 20607:
					return "Cannot make the change because a snapshot is already generated. Set @force_invalidate_snapshot to 1 to force the change and invalidate the existing snapshot.";
				case 20608:
					return "Cannot make the change because there are active subscriptions. Set @force_reinit_subscription to 1 to force the change and reinitialize the active subscriptions.";
				case 20609:
					return "Cannot attach subscription file '%s'. Make sure that it is a valid subscription copy file.";
				case 20610:
					return "Cannot run '%s' when the Log Reader Agent is replicating the database.";
				case 20611:
					return "Only table or indexed view to table articles are allowed in publications that allow DTS.";
				case 20612:
					return "Checksum validation is not supported because the publication allows DTS. Use row count only validation.";
				case 20613:
					return "Validation is not supported for articles that are set up for DTS horizontal partitions.";
				case 20614:
					return "Validation is not supported for heterogeneous Subscribers.";
				case 20616:
					return "High Volume Server-to-Server Profile";
				case 20617:
					return "Merge agent profile optimized for the high volume server-to-server synchronization scenario.";
				case 20618:
					return "You must have CREATE DATABASE permission to attach a subscription database.";
				case 20619:
					return "Server user '%s' is not a valid user in database '%s'. Add the user account or 'guest' user account into the database first.";
				case 20620:
					return "The security mode specified requires the server '%s' in sysservers. Use sp_addlinkedserver to add the server.";
				case 20621:
					return "Cannot copy a subscription database to an existing database.";
				case 20622:
					return "Replication database option 'sync with backup' cannot be set on the publishing database because the database is in Simple Recovery mode.";
				case 20623:
					return "You cannot validate article '%s' unless you have 'SELECT ALL' permission on table '%s'.";
				case 20624:
					return "Server user '%s' is not a valid user in database '%s'. Add the user account into the database first.";
				case 20625:
					return "Could not create the merge replication PAL database role for publication '%s'.";
				case 21000:
					return "Cannot subscribe to an inactive publication.";
				case 21001:
					return "Cannot add a Distribution Agent at the Subscriber for a push subscription.";
				case 21002:
					return "The Distribution Agent for this subscription already exists (%s).";
				case 21003:
					return "Changing publication names is no longer supported.";
				case 21004:
					return "Cannot publish the database object '%s' because it is encrypted.";
				case 21005:
					return "For backward compatibility, sp_addpublisher can be used to add a Publisher for this Distributor. However, sp_adddistpublisher is more flexible.";
				case 21006:
					return "Cannot use sp_addpublisher to add a Publisher. Use sp_adddistpublisher.";
				case 21007:
					return "Cannot add the remote Distributor. Make sure that the local server is configured as a Publisher at the Distributor.";
				case 21008:
					return "Cannot uninstall the Distributor because there are Subscribers defined.";
				case 21009:
					return "The specified filter procedure is already associated with a table.";
				case 21010:
					return "Removed %ld replicated transactions consisting of %ld statements in %ld seconds (%ld rows/sec).";
				case 21011:
					return "Deactivated subscriptions.";
				case 21012:
					return "Cannot change the 'allow_push' property of the publication to \"false\". There are push subscriptions on the publication.";
				case 21013:
					return "Cannot change the 'allow_pull' property of the publication to \"false\". There are pull subscriptions on the publication.";
				case 21014:
					return "The @optname parameter value must be 'transactional' or 'merge'.";
				case 21015:
					return "The replication option '%s' has been set to TRUE already.";
				case 21016:
					return "The replication option '%s' has been set to FALSE already.";
				case 21017:
					return "Cannot perform SQL Server 7.0 compatible checksum operation on a merge article that has a vertical or horizontal partition. Rowcount validation and SQL Server 2000 compatible binary checksum operation can be performed on this article.";
				case 21018:
					return "There are too many consecutive snapshot transactions in the distribution database.  Run the Log Reader Agent again or clean up the distribution database.";
				case 21021:
					return "Drop the Distributor before you uninstall replication.";
				case 21022:
					return "Cannot set incompatible publication properties. The 'immediate_sync' property of a publication is dependent on the 'independent agent' property of a publication.";
				case 21023:
					return "'%s' is no longer supported.";
				case 21024:
					return "The stored procedure '%s' is already published as an incompatible type.";
				case 21025:
					return "The string being encrypted cannot have null characters.";
				case 21026:
					return "Cannot have an anonymous subscription on a publication that does not have an independent agent.";
				case 21027:
					return "'%s' replication stored procedures are not installed. Use sp_replicationoption to install them.";
				case 21028:
					return "Replication components are not installed on this server. Run SQL Server Setup again and select the option to install replication.";
				case 21029:
					return "Cannot drop a push subscription entry at the Subscriber unless @drop_push is 'true'.";
				case 21030:
					return "Names of SQL Server replication agents cannot be changed.";
				case 21031:
					return "'post_script' is not supported for stored procedure articles.";
				case 21032:
					return "Could not subscribe because non-SQL Server Subscriber '%s' does not support 'sync tran' update mode.";
				case 21033:
					return "Cannot drop server '%s' as Distribution Publisher because there are databases enabled for replication on that server.";
				case 21034:
					return "Rows inserted or updated at the Subscriber cannot be outside the article partition.";
				case 21035:
					return "You have updated the Publisher property '%s' successfully.";
				case 21036:
					return "Another %s agent for the subscription(s) is running.";
				case 21037:
					return "Invalid working directory '%s'.";
				case 21038:
					return "Windows Authentication is not supported by the server.";
				case 21039:
					return "The destination owner name is not supported for publications that can have heterogeneous Subscribers. Use native mode bcp for this functionality.";
				case 21040:
					return "Publication '%s' does not exist.";
				case 21041:
					return "A remote distribution Publisher is not allowed on this server version.";
				case 21042:
					return "The distribution Publisher property, 'distributor_password', has no usage and is not supported for a Distributor running on Windows NT 4.0.";
				case 21043:
					return "The Distributor is not installed.";
				case 21044:
					return "Cannot ignore the remote Distributor (@ignore_remote_distributor cannot be 1) when enabling the database for publishing or merge publishing.";
				case 21045:
					return "Cannot uninstall the Distributor because there are databases enabled for publishing or merge publishing.";
				case 21046:
					return "Cannot change distribution Publisher property 'distribution_db' because the remote Publisher is using the current distribution database.";
				case 21047:
					return "Cannot drop the local distribution Publisher because there are Subscribers defined.";
				case 21048:
					return "Cannot add login '%s' to the publication access list because it does not have access to the distribution server '%s'.";
				case 21049:
					return "The login '%s' does not have access permission on publication '%s' because it is not in the publication access list.";
				case 21050:
					return "Only members of the sysadmin or db_owner roles can perform this operation.";
				case 21051:
					return "Could not subscribe because non-SQL Server Subscriber '%s' does not support custom stored procedures.";
				case 21052:
					return "Queued Updating Subscriptions: write to message queue failed.";
				case 21053:
					return "The parameter must be one of the following: 'description', 'status', 'retention', 'sync_mode', 'allow_push', 'allow_pull', 'allow_anonymous', 'enabled_for_internet', 'centralized_conflicts', 'conflict_retention', or 'snapshot_ready'.";
				case 21054:
					return "Updatable Subscribers: RPC to Publisher failed.";
				case 21055:
					return "Invalid parameter %s specified for %s.";
				case 21056:
					return "The subscription to publication '%s' has expired and does not exist.";
				case 21057:
					return "Anonymous Subscribers cannot have updatable subscriptions.";
				case 21058:
					return "An updatable subscription to publication '%s' on Subscriber '%s' already exists.";
				case 21059:
					return "Cannot reinitialize subscriptions of non-immediate_sync publications.";
				case 21060:
					return "Could not subscribe because non-SQL Server Subscriber '%s' does not support parameterized statements.";
				case 21061:
					return "Invalid article status %d specified when adding article '%s'.";
				case 21062:
					return "The row size of table '%s' exceeds the replication limit of 6,000 bytes.";
				case 21063:
					return "Table '%s' cannot participate in updatable subscriptions because it is published for merge replication.";
				case 21064:
					return "The subscription is uninitialized or unavailable for immediate updating as it is marked for reinitialization. If using queued failover option, run Queue Reader Agent for subscription initialization. Try again after the (re)initialization completes.";
				case 21070:
					return "This subscription does not support automatic reinitialization (subscribed with the 'no sync' option). To reinitialize this subscription, you must drop and re-create the subscription.";
				case 21071:
					return "Cannot reinitialize article '%s' in subscription '%s:%s' to publication '%s' (subscribed with the 'no sync' option).";
				case 21072:
					return "The subscription has not been synchronized within the maximum retention period or it has been dropped at the Publisher. You must reinitialize the subscription to receive data.";
				case 21073:
					return "The publication specified does not exist.";
				case 21074:
					return "The subscription(s) have been marked inactive and must be reinitialized. NoSync subscriptions will need to be dropped and recreated.";
				case 21075:
					return "The initial snapshot for publication '%s' is not yet available.";
				case 21076:
					return "The initial snapshot for article '%s' is not yet available.";
				case 21077:
					return "Deactivated initial snapshot for anonymous publication(s). New subscriptions must wait for the next scheduled snapshot.";
				case 21078:
					return "Table '%s' does not exist in the Subscriber database.";
				case 21079:
					return "The RPC security information for the Publisher is missing or invalid. Use sp_link_publication to specify it.";
				case 21080:
					return "The 'msrepl_tran_version' column must be in the vertical partition of the article that is enabled for updatable subscriptions; it cannot be dropped.";
				case 21081:
					return "Server setting 'Allow triggers to be fired which fire other triggers (nested triggers)' must exist on updatable Subscribers.";
				case 21082:
					return "Database property 'IsRecursiveTriggersEnabled' has to be false for subscription databases at Subscribers that allow updatable subscriptions.";
				case 21083:
					return "Database compatibility level at immediate updating Subscribers cannot be less than 70.";
				case 21084:
					return "Publication '%s' does not allow anonymous subscriptions.";
				case 21085:
					return "The retention period must be less than the retention period for the distribution database.";
				case 21086:
					return "The retention period for the distribution database must be greater than the retention period of any existing non-merge publications.";
				case 21087:
					return "Anonymous Subscribers or Subscribers at this server are not allowed to create merge publications.";
				case 21088:
					return "The initial snapshot for the publication is not yet available.";
				case 21107:
					return "'%ls' is not a table or view.";
				case 21108:
					return "This edition of SQL Server does not support transactional publications.";
				case 21109:
					return "The parameters @xact_seqno_start and @xact_seqno_end must be identical if @command_id is specified.";
				case 21110:
					return "@xact_seqno_start and @publisher_database_id must be specified if @command_id is specified.";
				case 21111:
					return "'%s' is not a valid parameter for the Snapshot Agent.";
				case 21112:
					return "'%s' is not a valid parameter for the Log Reader Agent.";
				case 21113:
					return "'%s' is not a valid parameter for the Distribution Agent.";
				case 21114:
					return "'%s' is not a valid parameter for the Merge Agent.";
				case 21115:
					return "'%s' is not a valid value for the '%s' parameter. The value must be a positive integer.";
				case 21116:
					return "'%s' is not a valid value for the '%s' parameter. The value must be 1, 2, or 3.";
				case 21117:
					return "'%s' is not a valid value for the '%s' parameter. The value must be 0, 1, or 2.";
				case 21118:
					return "'%s' is not a valid value for the '%s' parameter. The value must be greater than or equal to 0 and less than or equal to 10,000.";
				case 21119:
					return "'%s' is not a valid value for the '%s' parameter. The value must be a non-negative integer.";
				case 21120:
					return "Only members of the sysadmin fixed server role and db_owner fixed database role can drop subscription '%s' to publication '%s'.";
				case 21121:
					return "Only members of the sysadmin fixed server role and '%s' can drop the pull subscription to the publication '%s'.";
				case 21122:
					return "Cannot drop the distribution database '%s' because it is currently in use.";
				case 21123:
					return "The agent profile '%s' could not be found at the Distributor.";
				case 21124:
					return "Cannot find the table name or the table owner corresponding to the alternative table ID(nickname) '%d' in sysmergearticles.";
				case 21125:
					return "A table used in merge replication must have at least one non-computed column.";
				case 21126:
					return "Pull subscriptions cannot be created in the same database as the publication.";
				case 21127:
					return "Only global merge subscriptions can be added to database '%s'.";
				case 21128:
					return "Terminating immediate updating or queued updating INSERT trigger because it is not the first trigger to fire. Use sp_settriggerorder procedure to set the firing order for trigger '%s' to first.";
				case 21129:
					return "Terminating  immediate updating or queued updating UPDATE trigger because it is not the first trigger to fire.  Use sp_settriggerorder procedure to set the  firing order for trigger '%s' to first.";
				case 21130:
					return "Terminating immediate updating or queued updating DELETE trigger  because it is not the first trigger to fire. Use sp_settriggerorder procedure to set the  firing order for trigger '%s' to first.";
				case 21131:
					return "There are existing subscriptions to heterogeneous publication '%s'. To add new articles, first drop the existing subscriptions to the publication.";
				case 21132:
					return "Cannot create transactional subscription to merge publication '%s'. The publication type should be either transactional(0) or snapshot(1) for this operation.";
				case 21133:
					return "Publication '%s' is not enabled to use an independent agent.";
				case 21134:
					return "The specified job ID must identify a Distribution Agent or a Merge Agent job.";
				case 21135:
					return "Detected inconsistencies in the replication agent table. The specified job ID does not correspond to an entry in '%ls'.";
				case 21136:
					return "Detected inconsistencies in the replication agent table. The specified job ID corresponds to multiple entries in '%ls'.";
				case 21137:
					return "This procedure supports only remote execution of push subscription agents.";
				case 21138:
					return "The 'offload_server' property cannot be the same as the Distributor name.";
				case 21139:
					return "Could not determine the Subscriber name for distributed agent execution.";
				case 21140:
					return "Agent execution cannot be distributed to a Subscriber that resides on the same server as the Distributor.";
				case 21141:
					return "The @change_active flag may not be specified for articles with manual filters or views.";
				case 21142:
					return "The SQL Server '%s' could not obtain Windows group membership information for login '%s'. Verify that the Windows account has access to the domain of the login.";
				case 21143:
					return "The custom stored procedure schema option is invalid for a snapshot publication article.";
				case 21144:
					return "Cannot subscribe to publication of sync_type 'dump database' because the Subscriber has subscriptions to other publications.";
				case 21145:
					return "Cannot subscribe to publication %s because the Subscriber has a subscription to a publication of sync_type 'dump database'.";
				case 21146:
					return "@use_ftp cannot be 'true' while @alt_snapshot_folder is neither NULL nor empty.";
				case 21147:
					return "The '%s' database is not published for merge replication.";
				case 21148:
					return "Both @subscriber and @subscriberdb must be specified with non-null values simultaneously, or both must be left unspecified.";
				case 21149:
					return "The '%s' database is not published for transactional or snapshot replication.";
				case 21150:
					return "Unable to determine the snapshot folder for the specified subscription because the specified Subscriber is not known to the Distributor.";
				case 21151:
					return "Pre- and post-snapshot commands are not supported for a publication that may support non-SQL Server Subscribers by using the character-mode bcp as the synchronization method.";
				case 21152:
					return "Cannot create a subscription of sync_type 'none' to a publication using the 'concurrent' or 'concurrent_c' synchronization method.";
				case 21153:
					return "Cannot create article '%s'. All articles that are part of a concurrent synchronization publication must use stored procedures to apply changes to the Subscriber.";
				case 21154:
					return "Cannot change article '%s'.  All articles that are part of a concurrent synchronization publication must use stored procedures to apply changes to the Subscriber.";
				case 21156:
					return "The @status  parameter value must be 'initiated' or 'active'.";
				case 21157:
					return "The snapshot compression option can be enabled only for a publication having an alternate snapshot generation folder defined.";
				case 21158:
					return "For a publication to be enabled for the Internet, the 'ftp_address' property must not be null.";
				case 21159:
					return "If a publication is enabled for the Internet, the 'alt_snapshot_folder' property must be non-empty.";
				case 21160:
					return "The @ftp_port parameter cannot be NULL.";
				case 21161:
					return "Could not change the Publisher because the subscription has been dropped. Use sp_subscription_cleanup to clean up the triggers.";
				case 21162:
					return "It is invalid to exclude the rowguid column for the table from the partition.";
				case 21163:
					return "It is not possible to add column '%s' to article '%s' because the snapshot for publication '%s' has been run.";
				case 21164:
					return "Column '%s' cannot be included in a vertical partition because it is neither nullable nor defined with a default value.";
				case 21165:
					return "Column '%s' cannot be excluded from a vertical partition because it is neither nullable nor defined with a default value.";
				case 21166:
					return "Column '%s' does not exist.";
				case 21167:
					return "The specified job ID does not represent a %s agent job for any push subscription in this database.";
				case 21168:
					return "Only members of the sysadmin fixed server role, members of the db_owner fixed database role, and owners of subscriptions served by the specified replication agent job can modify the agent offload settings.";
				case 21169:
					return "Could not identify the Publisher '%s' at the Distributor '%s'. Make sure that '%s' is registered in the sysservers table at the Distributor.";
				case 21170:
					return "Only a SQL Server 2000 or OLE DB Subscriber can use DTS.";
				case 21171:
					return "Could not find package '%s' in msdb at server '%s'.";
				case 21172:
					return "The publication has to be in 'character' or 'concurrent_c' bcp mode to allow DTS.";
				case 21173:
					return "The publication has to be 'independent_agent type' to allow DTS.";
				case 21174:
					return "You must use default values for @ins_cmd,  @upd_cmd,  and @del_cmd, and @status can be only 16 or 80 because the publication allows DTS.";
				case 21175:
					return "You cannot change 'ins_cmd','upd_cmd', or 'del_cmd' article properties because the publication allows DTS or queued updating option.";
				case 21176:
					return "Only members of the sysadmin fixed server role, db_owner fixed database role, or the creator of the subscription can change the subscription properties.";
				case 21177:
					return "Could not create column list because it is too long. Create the list manually.";
				case 21178:
					return "DTS properties cannot be set because the publication does not allow for data transformation.";
				case 21179:
					return "Invalid @dts_package_location parameter value. Valid options are 'Distributor' or 'Subscriber'.";
				case 21180:
					return "A publication that allows DTS cannot be enabled for updatable subscriptions.";
				case 21181:
					return "@dts_package_name can be set for push subscriptions only.";
				case 21182:
					return "The @agent_type parameter must be one of 'distribution', 'merge', or NULL.";
				case 21183:
					return "Invalid property name '%s'.";
				case 21184:
					return "%s parameter is incorrect: it should be '%s', '%s' or '%s'.";
				case 21185:
					return "The subscription is not initialized or not created for failover mode operations.";
				case 21186:
					return "Subscription for Publisher '%s' does not have a valid queue_id.";
				case 21187:
					return "The current mode is the same as the requested mode.";
				case 21188:
					return "Changed update mode from [%s] to [%s].";
				case 21189:
					return "The queue for this subscription with queue_id = '%s' is not empty. Run the Queue Reader Agent to make sure the queue is empty before setting mode from [queued] to [immediate].";
				case 21190:
					return "Overriding queue check for setting mode from [%s] to [%s].";
				case 21191:
					return "Values for @ins_cmd, @upd_cmd, and @del_cmd can be only [%s], [%s] and [%s] respectively because the publication allows queued transactions.";
				case 21192:
					return "MSrepl_tran_version column is a predefined column used for replication and can be only of data type uniqueidentifier";
				case 21193:
					return "@identity_range, @pub_identity_range, or @threshold cannot be NULL when @auto_identity_support is set to TRUE.";
				case 21194:
					return "Cannot support identity_range_control because this table does not have an identity column.";
				case 21195:
					return "A valid identity range is not available. Check the data type of the identity column.";
				case 21196:
					return "Identity automation failed.";
				case 21197:
					return "Failed to allocate new identity range.";
				case 21198:
					return "Schema replication failed.";
				case 21199:
					return "This change cannot take effect until you run the snapshot again.";
				case 21200:
					return "Publication '%s' does not exist.";
				case 21201:
					return "Dropping a column that is being used by a merge filter clause is not allowed.";
				case 21202:
					return "It is not possible to drop column '%s' to article '%s' because the snapshot for publication '%s' has already been run.";
				case 21203:
					return "Duplicate rows found in %s. Unique index not created.";
				case 21204:
					return "The publication '%s' does not allow subscription copy or its subscription has not been synchronized.";
				case 21205:
					return "The subscription cannot be attached because the publication does not allow subscription copies to synchronize changes.";
				case 21206:
					return "Cannot resolve load hint for object %d because the object is not a user table.";
				case 21207:
					return "Cannot find source object ID information for article %d.";
				case 21208:
					return "This step failed because column '%s' exists in the vertical partition.";
				case 21209:
					return "This step failed because column '%s' does not exist in the vertical partition.";
				case 21210:
					return "The publication must be immediate_sync type to allow subscription copy.";
				case 21211:
					return "The database is attached from a subscription copy file without using sp_attach_subscription. Drop the database and reattach it using sp_attach_subscription.";
				case 21212:
					return "Cannot copy subscription. Only single file subscription databases are supported for this operation.";
				case 21213:
					return "Non-SQL Server Subscribers cannot subscribe to publications that allow DTS without using a DTS package.";
				case 21214:
					return "Cannot create file '%s' because it already exists.";
				case 21215:
					return "An alternate synchronization partner can be configured only at the Publisher.";
				case 21216:
					return "Publisher '%s', publisher database '%s', and publication '%s' are not valid synchronization partners.";
				case 21217:
					return "Publication of '%s' data from Publisher '%s'.";
				case 21218:
					return "The creation_script property cannot be NULL if a schema option of 0x0000000000000000 is specified for the article.";
				case 21219:
					return "The specified source object must be a stored procedure object if it is published as a 'proc schema only' type article.";
				case 21220:
					return "Unable to add the article '%s' because a snapshot has been generated for the publication '%s'.";
				case 21221:
					return "The specified source object must be a view object if it is going to be as a 'view schema only' type article.";
				case 21222:
					return "The @schema_option parameter for a procedure or function schema article can include only the options 0x0000000000000001 or 0x0000000000002000.";
				case 21223:
					return "The @pre_creation_command parameter for a schema only article must be either 'none' or 'drop'.";
				case 21224:
					return "'%s' is not a valid property for a schema only article.";
				case 21225:
					return "The 'offload_server' property cannot be NULL or empty if the pull subscription agent is to be enabled for remote activation.";
				case 21226:
					return "The database '%s' does not have a pull subscription to the specified publication.";
				case 21227:
					return "The 'offload_server' property cannot be the same as the Subscriber server name.";
				case 21228:
					return "The specified source object must be a user-defined function object if it is going to be published as a 'func schema only' type article.";
				case 21229:
					return "The only schema options available for a view schema article are: 0x0000000000000001, 0x0000000000000010, 0x0000000000000040, 0x0000000000000100, and 0x0000000000002000.";
				case 21230:
					return "Do not call this stored procedure for schema change because the current database is not enabled for replication.";
				case 21231:
					return "Automatic identity range support is useful only for publications that allow queued updating.";
				case 21232:
					return "Identity range values must be positive numbers that are greater than 1.";
				case 21233:
					return "Threshold value must be from 1 through 100.";
				case 21234:
					return "Cannot use the INSERT command because the table has an identity column. The insert custom stored procedure must be used to set 'identity_insert' settings at the Subscriber.";
				case 21235:
					return "Article property '%s' can be set only when the article uses automatic identity range management.";
				case 21236:
					return "The subscription(s) to Publisher '%s' does not allow subscription copy or it has not been synchronized.";
				case 21237:
					return "There is a push subscription to Publisher '%s'. Only pull and anonymous subscriptions can be copied.";
				case 21238:
					return "There is a push subscription to publication '%s'. Only pull and anonymous subscriptions can be copied.";
				case 21239:
					return "Cannot copy subscriptions because there is no synchronized subscription found in the database.";
				case 21240:
					return "The table '%s' is already published as another article with a different automatic identity support option.";
				case 21241:
					return "The threshold value should be from 0 through 99.";
				case 21242:
					return "Conflict table for article '%s' could not be created successfully.";
				case 21243:
					return "Publisher '%s', publication database '%s', and publication '%s' could not be added to the list of synchronization partners.";
				case 21244:
					return "Character mode publication does not support vertical filtering when the base table does not support column-level tracking.";
				case 21245:
					return "Table '%s' is not part of publication '%s'.";
				case 21246:
					return "This step failed because table '%s' is not part of any publication.";
				case 21247:
					return "Cannot create file at '%s'. Ensure the file path is valid.";
				case 21248:
					return "Cannot attach subscription file '%s'. Ensure the file path is valid and the file is updatable.";
				case 21249:
					return "OLE DB or ODBC Subscribers cannot subscribe to article '%s' in publication '%s' because the article has a timestamp column and the publication is 'allow_queued_tran' (allows queued updating subscriptions).";
				case 21250:
					return "Primary key column '%s' cannot be excluded from a vertical partition.";
				case 21251:
					return "Publisher '%s', publisher database '%s', publication '%s' could not be removed from the list of synchronization partners.";
				case 21252:
					return "It is invalid to remove the default Publisher '%s', publication database '%s', and publication '%s' from the list of synchronization partners";
				case 21253:
					return "Parameter '@add_to_active_directory' cannot be set to TRUE because Active Directory client package is not installed properly on the machine where SQL Server is running.";
				case 21254:
					return "The Active Directory operation on publication '%s' could not be completed bacause Active Directory client package is not installed properly on the machine where SQL Server is running.";
				case 21255:
					return "Column '%s' already exists in table '%s'.";
				case 21256:
					return "A column used in filter clause '%s' either does not exist in the table '%s' or cannot be excluded from the current partition.";
				case 21257:
					return "Invalid property '%s' for article '%s'.";
				case 21258:
					return "You must first drop all existing merge publications to add an anonymous or local subscription to database '%s'.";
				case 21259:
					return "Invalid property value '%s'.";
				case 21260:
					return "Schema replication failed because database '%s' on server '%s' is not the original Publisher of table '%s'.";
				case 21261:
					return "The offload server must be specified if the agent for this subscription is to be offloaded for remote execution.";
				case 21262:
					return "Failed to drop column '%s' from the partition because a computed column is accessing it.";
				case 21263:
					return "Parameter '%s' cannot be NULL or an empty string.";
				case 21264:
					return "Column '%s' cannot be dropped from table '%s' because it is a primary key column.";
				case 21265:
					return "Column '%s' cannot be dropped from table '%s' because there is a unique index accessing this column.";
				case 21266:
					return "Cannot publish table '%s' for both a merge publication and a publication with the queued updating option .";
				case 21267:
					return "Invalid value for queue type was specified. Valid values = (%s).";
				case 21268:
					return "Cannot change queue type while there are subscriptions to the publication.";
				case 21269:
					return "Cannot add a computed column or a timestamp column to a vertical partition for a character mode publication.";
				case 21270:
					return "Queued snapshot publication property '%s' cannot have the value '%s'.";
				case 21272:
					return "Cannot clean up the meta data for publication '%s' because other publications are using one or more articles in this publication.";
				case 21273:
					return "You must upgrade the Subscriber to SQL Server 2000 to create updatable subscriptions to SQL Server 2000 Publishers.";
				case 21274:
					return "Invalid publication name '%s'.";
				case 21275:
					return "The schema-bound view '%ls'  can be published only as 'indexed view schema only'  or a log-based indexed view (transactional only) article.";
				case 21276:
					return "The type must be 'table' or '( view | indexed view | proc | func ) schema only'.";
				case 21277:
					return "The source object '%ls' must be a schema-bound view to be published as 'indexed view schema only' or a log-based indexed view article.";
				case 21278:
					return "The source object '%ls' must be a schema-bound view with at least a clustered index to be published as a log-based indexed view article.";
				case 21279:
					return "The 'schema_option' property for a merge article cannot be changed after a snapshot is generated for the publication. To change the 'schema_option' property of this article the corresponding merge publication must be dropped and re-created.";
				case 21280:
					return "Publication '%s' cannot be subscribed to by Subscriber database '%s' because it contains one or more articles that have been subscribed to by the same Subscriber database at transaction level.";
				case 21281:
					return "Publication '%s' cannot be subscribed to by Subscriber database '%s' because it contains one or more articles that have been subscribed to by the same Subscriber database at merge level.";
				case 21282:
					return "@identity_range, @pub_identity_range, and @threshold must be NULL when @auto_identity_support is set to FALSE.";
				case 21283:
					return "Column '%s' of table '%s' cannot be excluded from a vertical partition because there is a computed column that depends on it.";
				case 21284:
					return "Failed to drop column '%s' from table '%s'.";
				case 21285:
					return "Failed to add column '%s' to table '%s'.";
				case 21286:
					return "Conflict table '%s' does not exist.";
				case 21287:
					return "The specified @destination_folder is not a valid path of an existing folder.";
				case 21288:
					return "Could not create the snapshot directory structure in the specified @destination_folder.";
				case 21289:
					return "Either the snapshot files have not been generated or they have been cleaned up.";
				case 21290:
					return "Identity range value is too large for the data type of the identity column.";
				case 21291:
					return "The specified automatic identity support parameters conflict with the settings in another article.";
				case 21292:
					return "Object '%s' cannot be published twice in the same publication.";
				case 21293:
					return "Warning: adding updatable subscription for article '%s' may cause data inconsistency as the source table is already subscribed to '%s'";
				case 21294:
					return "Either @publisher (and @publisher_db) or @subscriber (and @subscriber_db) must be specified, but both cannot be specified.";
				case 21295:
					return "Publication '%s' does not contain any article that uses automatic identity range management.";
				case 21296:
					return "Parameter @resync_type must be either 0, 1, 2.";
				case 21297:
					return "Invalid resync type. No validation has been performed for this subscription.";
				case 21298:
					return "Failed to resynchronize this subscription.";
				case 21299:
					return "Invalid Subscriber partition validation expression '%s'.";
				case 21300:
					return "The resolver information was specified without specifying the resolver to be used for article '%s'. The default resolver will be used.";
				case 21301:
					return "The resolver information should be specified while using the '%s' resolver.";
				case 21302:
					return "The resolver information should specify a column with data type, datetime, or smalldatetime while using the '%s' resolver.";
				case 21303:
					return "The article '%s' should enable column tracking to use the '%s' resolver. The default resolver will be used to resolve conflicts on this article.";
				case 21304:
					return "The merge triggers could not be created on the table '%s'.";
				case 21305:
					return "The schema change information could not be updated at the subscription database.";
				case 21306:
					return "The copy of the subscription could not be made because the subscription to publication '%s' has expired.";
				case 21307:
					return "The subscription could not be attached because the subscription to publication '%s' has expired.";
				case 21308:
					return "Rowcount validation profile.";
				case 21309:
					return "Profile used by the Merge Agent to perform rowcount validation.";
				case 21310:
					return "Rowcount and checksum validation profile.";
				case 21311:
					return "Profile used by the Merge Agent to perform rowcount and checksum validation.";
				case 21312:
					return "Cannot change this publication property because there are active subscriptions to this publication.";
				case 21313:
					return "Subscriber partition validation expression must be NULL for static publications.";
				case 21314:
					return "There must be one and only one of '%s' and '%s' that is not NULL.";
				case 21315:
					return "Failed to adjust Publisher identity range for table '%s'.";
				case 21316:
					return "Failed to adjust Publisher identity range for publication '%s'.";
				case 21317:
					return "A push subscription to the publication '%s' already exists. Use sp_mergesubscription_cleanup to drop defunct push subscriptions.";
				case 21318:
					return "Table '%s' must have at least one column that is included in the vertical partition.";
				case 21319:
					return "Could not find the Snapshot Agent command line for the specified publication.";
				case 21320:
					return "This version of the Publisher cannot use a SQL Server 7.0 Distributor.";
				case 21321:
					return "The parameter @dynamic_snapshot_location cannot be an empty string.";
				case 21323:
					return "A dynamic snapshot job can be scheduled only for a publication with dynamic filtering enabled.";
				case 21324:
					return "A Snapshot Agent must be added for the specified publication before a dynamic snapshot job can be scheduled.";
				case 21325:
					return "Could not find the Snapshot Agent ID for the specified publication.";
				case 21326:
					return "Could not find the dynamic snapshot job with a '%ls' of '%ls' for the specified publication.";
				case 21327:
					return "'%ls' is not a valid dynamic snapshot job name.";
				case 21328:
					return "The specified dynamic snapshot job name '%ls' is already in use. Try the operation again with a different job name.";
				case 21329:
					return "Only one of the parameters, @dynamic_snapshot_jobid or @dynamic_snapshot_jobname, can be specified with a nondefault value.";
				case 21330:
					return "Failed to create a sub-directory under the replication working directory.(%ls)";
				case 21331:
					return "Failed to copy user script file to the Distributor.(%ls)";
				case 21332:
					return "Failed to retrieve information about the publication : %ls. Check the name again.";
				case 21333:
					return "Protocol error. Message indicates a generation has disappeared.";
				case 21334:
					return "Cannot initialize Message Queuing-based subscription because the platform is not Message Queuing %s compliant";
				case 21335:
					return "Warning: column '%s' already exists in the vertical partition already.";
				case 21336:
					return "Warning: column '%s' does not exist in the vertical partition.";
				case 21337:
					return "Invalid @subscriber_type value. Valid options are 'local' and 'global'.";
				case 21338:
					return "Cannot drop article '%s' from publication '%s' because its snapshot has been run and this publication could have active subscriptions.";
				case 21339:
					return "Warning: the publication uses a feature that is only supported only by Ssubscribers running '%s' or higher.";
				case 21340:
					return "On Demand user script cannot be applied to the snapshot publication.";
				case 21341:
					return "@dynamic_snapshot_location cannot be a non-empty string while @alt_snapshot_folder is neither empty nor null.";
				case 21342:
					return "@dynamic_snapshot_location cannot be a non-empty string while @use_ftp is 'true'.";
				case 21343:
					return "Could not find stored procedure '%s'.";
				case 21344:
					return "Invalid value specified for %ls parameter.";
				case 21345:
					return "Excluding the last column in the partition is not allowed.";
				case 21346:
					return "Failed to change the owner of '%s' to '%s'.";
				case 21347:
					return "Column '%s' cannot be excluded from the vertical partitioning because there is a unique index accessing this column.";
				case 21348:
					return "Invalid property name '%s'.";
				case 21349:
					return "Warning: only Subscribers running SQL Server 7.0 Service Pack 2 or later can synchronize with publication '%s' because decentralized conflict logging is designated.";
				case 21350:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because a compressed snapshot is used.";
				case 21351:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because vertical filters are being used.";
				case 21352:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because schema replication is performed.";
				case 21353:
					return "Warning: only Subscribers running SQL Server 7.0 Service Pack 2 or later can synchronize with publication '%s' because publication wide reinitialization is performed.";
				case 21354:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because publication wide reinitialization is performed.";
				case 21355:
					return "Warning: only Subscribers running SQL Server 7.0 Service Pack 2 or later can synchronize with publication '%s' because merge metadata cleanup task is performed.";
				case 21356:
					return "Warning: only Subscribers running SQL Server 7.0 Service Pack 2 or later can synchronize with publication '%s' because publication wide validation task is performed.";
				case 21357:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because data types new in SQL Server 2000 exist in one of its articles.";
				case 21358:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because at least one timestamp column exists in one of its articles..";
				case 21359:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because automatic identity ranges are being used.";
				case 21360:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because a new article has been added to the publication after its snapshot has been generated.";
				case 21361:
					return "The specified @agent_jobid is not a valid job id for a '%s' agent job.";
				case 21362:
					return "Merge filter '%s' does not exist.";
				case 21363:
					return "Failed to add publication '%s' to Active Directory. %s";
				case 21364:
					return "Could not add article '%s' because a snapshot is already generated. Set @force_invalidate_snapshot to 1 to force this and invalidate the existing snapshot.";
				case 21365:
					return "Could not add article '%s' because there are active subscriptions. Set @force_reinit_subscription to 1 to force this and reintialize the active subscriptions.";
				case 21366:
					return "Could not add filter '%s' because a snapshot is already generated. Set @force_invalidate_snapshot to 1 to force this and invalidate the existing snapshot.";
				case 21367:
					return "Could not add filter '%s' because there are active subscriptions. Set @force_reinit_subscription to 1 to force this and reintialize the active subscriptions.";
				case 21368:
					return "The specified offload server name contains the invalid character '%s'.";
				case 21369:
					return "Could not remove publication '%s' from Active Directory.";
				case 21370:
					return "The resync date specified '%s' is not a valid date.";
				case 21371:
					return "Could not propagate the change on publication '%s' to Active Directory.";
				case 21372:
					return "Cannot drop filter '%s' from publication '%s' because its snapshot has been run and this publication could have active subscriptions.";
				case 21373:
					return "Could not open database %s. Replication settings and system objects could not be upgraded. If the database is used for replication, run sp_vupgrade_replication in the [master] database when the database is available.";
				case 21374:
					return "Upgrading distribution settings and system objects in database %s.";
				case 21375:
					return "Upgrading publication settings and system objects in database %s.";
				case 21376:
					return "Could not open database %s. Replication settings and system objects could not be upgraded. If the database is used for replication, run sp_vupgrade_replication in the [master] database when the database is available.";
				case 21377:
					return "Upgrading subscription settings and system objects in database %s.";
				case 21378:
					return "Could not open distribution database %s because it is offline or being recovered. Replication settings and system objects could not be upgraded. Be sure this database is available and run sp_vupgrade_replication again.";
				case 21379:
					return "Cannot drop article '%s' from publication '%s' because a snapshot is already generated. Set @force_invalidate_snapshot to 1 to force this and invalidate the existing snapshot.";
				case 21380:
					return "Cannot add identity column without forcing reinitialization. Set @force_reinit_subscription to 1 to force reinitialization.";
				case 21381:
					return "Cannot add (drop) column to table '%s' because the table belongs to publication(s) with an active updatable subscription. Set @force_reinit_subscription to 1 to force reinitialization.";
				case 21382:
					return "Cannot drop filter '%s' because a snapshot is already generated. Set @force_invalidate_snapshot to 1 to force this and invalidate the existing snapshot.";
				case 21383:
					return "Cannot enable a merge publication on this server because the working directory of its Distributors is not using a UNC path.";
				case 21384:
					return "The specified subscription does not exist or has not been synchronized yet.";
				case 21385:
					return "Snapshot failed to process publication '%s'. Possibly due to active schema change activity.";
				case 21386:
					return "Schema change failed on publication '%s'. Possibly due to active snapshot or other schema change activity.";
				case 21387:
					return "The expanded dynamic snapshot view definition of one of the articles exceeds the system limit of 3499 characters. Consider using the default mechanism instead of the dynamic snapshot for initializing the specified subscription.";
				case 21388:
					return "The concurrent snapshot for publication '%s' has not been activated by the Log Reader Agent.";
				case 21389:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because column-level collation is scripted out with the article schema creation script.";
				case 21390:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because extended properties are scripted out with the article schema creation script.";
				case 21391:
					return "Warning: only Subscribers running SQL Server 2000 can synchronize with publication '%s' because it contains schema-only articles.";
				case 21392:
					return "Row filter(%s) is invalid for column partition(%s) for article '%s' in publication '%s'.";
				case 21393:
					return "Dropping row filter(%s) for article '%s' in '%s'. Reissue sp_articlefilter and sp_articleview to create a row filter.";
				case 21394:
					return "Invalid schema option specified for Queued updating publication. Need to set the schema option to include DRI constraints.";
				case 21395:
					return "This column cannot be included in a transactional publication because the column ID is greater than 255.";
				case 21400:
					return "Article property must be changed at the original Publisher of article '%s'.";
				case 21401:
					return "Article name cannot be 'all'.";
				case 21402:
					return "Incorrect value for parameter '%s'.";
				case 21403:
					return "The 'max_concurrent_dynamic_snapshots' publication property must be greater than or equal to zero.";
				case 21404:
					return "'%s' is not a valid value for the '%s' parameter. The value must be a positive integer greater than 300 or 0.";
				case 21405:
					return "'%s' is not a valid value for the '%s' parameter. The value must be an integer greater than or equal to %d.";
				case 21406:
					return "'%s' is not a valid value for the '%s' parameter. The value must be 0 or 1.";
				case 21410:
					return "Snapshot Agent startup message.";
				case 21411:
					return "Distribution Agent startup message.";
				case 21412:
					return "Merge Agent startup message.";
				case 21413:
					return "Failed to acquire the application lock indicating the front of the queue.";
				case 21414:
					return "Unexpected failure acquiring application lock.";
				case 21415:
					return "Unexpected failure releasing application lock.";
				case 21416:
					return "Property '%s' of article '%s' cannot be changed.";
				case 21417:
					return "Having a queue timeout value of over 12 hours is not allowed.";
				case 21418:
					return "Failed to add column '%s' to table '%s' because of metadata overflow.";
				case 21419:
					return "Filter '%s' of article '%s' cannot be changed.";
				case 21420:
					return "Subscription property '%s' cannot be changed.";
				case 21421:
					return "Article '%s' cannot be dropped because there are other articles using it as a join article.";
				case 21422:
					return "Queue Reader Agent startup message.";
				case 21500:
					return "Invalid subscription type is specified. A subscription to publication '%s' already exists in the database with a different subscription type.";
				case 21501:
					return "The supplied resolver information does not specify a valid column name to be used for conflict resolution by '%s'.";
				case 21502:
					return "The publication '%s' does not allow the subscription to synchronize to an alternate synchronization partner.";
				case 21503:
					return "Cleanup of merge meta data cannot be performed while merge processes are running. Retry this operation after the merge processes have completed.";
				case 21504:
					return "Cleanup of merge meta data at republisher '%s'.'%s' could not be performed because merge processes are propagating changes to the republisher. All subscriptions to this republisher must be reinitialized.";
				case 21505:
					return "Changes to publication '%s' cannot be merged because it has been marked inactive.";
				case 21506:
					return "sp_mergecompletecleanup cannot be executed before sp_mergepreparecleanup is executed. Use sp_mergepreparecleanup to initiate the first phase of merge meta data cleanup.";
				case 21507:
					return "All prerequisites for cleaning up merge meta data have been completed. Execute sp_mergecompletecleanup to initiate the final phase of merge meta data cleanup.";
				case 21508:
					return "Cleanup of merge meta data cannot be performed while merge processes are running. Cleanup will proceed after the merge processes have completed.";
				case 21509:
					return "Cleanup of merge meta data cannot be performed because some republishers have not quiesced their changes. Cleanup will proceed after all republishers have quiesced their changes.";
				case 21510:
					return "Data changes are not allowed while cleanup of merge meta data is in progress.";
				case 21511:
					return "Neither MSmerge_contents nor MSmerge_tombstone contain meta data for this row.";
				case 21512:
					return "%ls: The %ls parameter is shorter than the minimum required size.";
				case 21513:
					return "Foreign key column '%s' cannot be excluded from a vertical partition.";
				case 21515:
					return "Replication custom procedures will not be scripted because the specified publication '%s' is a snapshot publication.";
				case 21516:
					return "Transactional replication custom procedures for publication '%s' from database '%s':";
				case 21517:
					return "Replication custom procedures will not be scripted for article '%s' because the auto-generate custom procedures schema option is not enabled.";
				case 21518:
					return "Replication custom procedures for article '%s':";
				case 21519:
					return "Custom procedures will not be scripted for article update commands based on direct INSERT, UPDATE, or DELETE statements.";
				case 21520:
					return "Custom procedure will not be scripted because '%s' is not a recognized article update command syntax.";
				default:
					if (error == 21695)
					{
						return "The job name '%s' was not generated for this replication agent, delete the job manually when it is no longer in use.";
					}
					break;
				}
			}
			return string.Concat(error);
		}

		// Token: 0x06010B13 RID: 68371 RVA: 0x00674EEC File Offset: 0x006730EC
		internal string GetStringFromMode()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.Type == SqlTraceEvents.ScanStarted || this.Type == SqlTraceEvents.ScanStopped)
			{
				return SqlTraceEvent.GetStringFromScanMode(this.mode);
			}
			if (this.Type == SqlTraceEvents.LockAcquired || this.Type == SqlTraceEvents.LockCancel || this.Type == SqlTraceEvents.LockDeadlock || this.Type == SqlTraceEvents.LockDeadlockChain || this.Type == SqlTraceEvents.LockEscalation || this.Type == SqlTraceEvents.LockTimeout)
			{
				return SqlTraceEvent.GetStringFromLockMode(this.mode);
			}
			stringBuilder.Append(this.mode);
			return stringBuilder.ToString();
		}

		// Token: 0x0400AB2B RID: 43819
		private const int DepthIndex = 45;

		// Token: 0x0400AB2C RID: 43820
		private const int RoundTripIdIndex = 46;

		// Token: 0x0400AB2D RID: 43821
		internal const int ThisLength = 48;

		// Token: 0x0400AB2E RID: 43822
		private static int currentClassInstanceId = 1;

		// Token: 0x0400AB2F RID: 43823
		private int eventID = -1;

		// Token: 0x0400AB30 RID: 43824
		internal string textData;

		// Token: 0x0400AB31 RID: 43825
		internal byte[] binaryData;

		// Token: 0x0400AB32 RID: 43826
		internal int databaseID;

		// Token: 0x0400AB33 RID: 43827
		internal long transactionID;

		// Token: 0x0400AB34 RID: 43828
		internal int lineNumber;

		// Token: 0x0400AB35 RID: 43829
		internal string ntUserName;

		// Token: 0x0400AB36 RID: 43830
		internal string ntDomainName;

		// Token: 0x0400AB37 RID: 43831
		internal string clientHostName;

		// Token: 0x0400AB38 RID: 43832
		internal int clientProcessID;

		// Token: 0x0400AB39 RID: 43833
		internal string applicationName;

		// Token: 0x0400AB3A RID: 43834
		internal string sqlSecurityLoginName;

		// Token: 0x0400AB3B RID: 43835
		internal int spid;

		// Token: 0x0400AB3C RID: 43836
		internal long duration;

		// Token: 0x0400AB3D RID: 43837
		internal DateTime startTime;

		// Token: 0x0400AB3E RID: 43838
		internal DateTime endTime;

		// Token: 0x0400AB3F RID: 43839
		internal long reads;

		// Token: 0x0400AB40 RID: 43840
		internal long writes;

		// Token: 0x0400AB41 RID: 43841
		internal int cpu;

		// Token: 0x0400AB42 RID: 43842
		internal int permissions;

		// Token: 0x0400AB43 RID: 43843
		internal int severity;

		// Token: 0x0400AB44 RID: 43844
		internal int eventSubClass;

		// Token: 0x0400AB45 RID: 43845
		internal int objectID;

		// Token: 0x0400AB46 RID: 43846
		internal bool success;

		// Token: 0x0400AB47 RID: 43847
		internal int indexID;

		// Token: 0x0400AB48 RID: 43848
		internal int integerData;

		// Token: 0x0400AB49 RID: 43849
		internal string serverName;

		// Token: 0x0400AB4A RID: 43850
		internal int eventClass;

		// Token: 0x0400AB4B RID: 43851
		internal int objectType;

		// Token: 0x0400AB4C RID: 43852
		internal int nestLevel;

		// Token: 0x0400AB4D RID: 43853
		internal string state;

		// Token: 0x0400AB4E RID: 43854
		internal int error;

		// Token: 0x0400AB4F RID: 43855
		internal int mode;

		// Token: 0x0400AB50 RID: 43856
		internal int handle;

		// Token: 0x0400AB51 RID: 43857
		internal string objectName;

		// Token: 0x0400AB52 RID: 43858
		internal string databaseName;

		// Token: 0x0400AB53 RID: 43859
		internal string filename;

		// Token: 0x0400AB54 RID: 43860
		internal string objectOwner;

		// Token: 0x0400AB55 RID: 43861
		internal string targetRoleName;

		// Token: 0x0400AB56 RID: 43862
		internal string targetUserName;

		// Token: 0x0400AB57 RID: 43863
		internal string databaseUserName;

		// Token: 0x0400AB58 RID: 43864
		internal byte[] loginSID;

		// Token: 0x0400AB59 RID: 43865
		internal string targetLoginName;

		// Token: 0x0400AB5A RID: 43866
		internal byte[] targetLoginSID;

		// Token: 0x0400AB5B RID: 43867
		internal int columnPermissionsSet;

		// Token: 0x0400AB5C RID: 43868
		internal int type;

		// Token: 0x0400AB5D RID: 43869
		internal bool[] isSet;

		// Token: 0x0400AB5E RID: 43870
		internal int depth;

		// Token: 0x0400AB5F RID: 43871
		internal int roundTripId;
	}
}
