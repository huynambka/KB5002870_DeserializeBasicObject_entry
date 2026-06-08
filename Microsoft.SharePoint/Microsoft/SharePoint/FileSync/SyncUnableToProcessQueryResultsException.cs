using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033BF RID: 13247
	[Serializable]
	internal class SyncUnableToProcessQueryResultsException : SyncServerException
	{
		// Token: 0x0601F015 RID: 126997 RVA: 0x00AAD06A File Offset: 0x00AAB26A
		public SyncUnableToProcessQueryResultsException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x0601F016 RID: 126998 RVA: 0x00AAD073 File Offset: 0x00AAB273
		public SyncUnableToProcessQueryResultsException(int errorCode, Exception innerException)
			: base(errorCode, innerException)
		{
		}

		// Token: 0x0601F017 RID: 126999 RVA: 0x00AAD07D File Offset: 0x00AAB27D
		public SyncUnableToProcessQueryResultsException(int errorCode, string message)
			: base(errorCode, message)
		{
		}

		// Token: 0x0601F018 RID: 127000 RVA: 0x00AAD087 File Offset: 0x00AAB287
		public SyncUnableToProcessQueryResultsException(int errorCode, string message, SecurityResyncReason reason)
			: base(errorCode, message)
		{
			this.SecurityResyncReason = reason;
		}

		// Token: 0x0601F019 RID: 127001 RVA: 0x00AAD098 File Offset: 0x00AAB298
		public SyncUnableToProcessQueryResultsException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601F01A RID: 127002 RVA: 0x00AAD0A3 File Offset: 0x00AAB2A3
		public SyncUnableToProcessQueryResultsException(string message)
			: base(message)
		{
		}

		// Token: 0x0601F01B RID: 127003 RVA: 0x00AAD0AC File Offset: 0x00AAB2AC
		public SyncUnableToProcessQueryResultsException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x0601F01C RID: 127004 RVA: 0x00AAD0B6 File Offset: 0x00AAB2B6
		protected SyncUnableToProcessQueryResultsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x17009FF8 RID: 40952
		// (get) Token: 0x0601F01D RID: 127005 RVA: 0x00AAD0C0 File Offset: 0x00AAB2C0
		public bool IsDeterministic
		{
			get
			{
				int syncError = base.SyncError;
				if (syncError <= 3024)
				{
					if (syncError != 3006)
					{
						switch (syncError)
						{
						case 3021:
						case 3023:
							return false;
						case 3022:
						case 3024:
							break;
						default:
							return true;
						}
					}
				}
				else
				{
					if (syncError == 3042)
					{
						return false;
					}
					if (syncError != 4017)
					{
						return true;
					}
				}
				return true;
			}
		}

		// Token: 0x17009FF9 RID: 40953
		// (get) Token: 0x0601F01E RID: 127006 RVA: 0x00AAD118 File Offset: 0x00AAB318
		internal ResyncNeededType ResyncNeededType
		{
			get
			{
				int syncError = base.SyncError;
				if (syncError <= 3037)
				{
					if (syncError != 3006)
					{
						switch (syncError)
						{
						case 3021:
						case 3022:
							return ResyncNeededType.DifferentialUpload;
						case 3023:
						case 3024:
							break;
						default:
							if (syncError != 3037)
							{
								return ResyncNeededType.Reupload;
							}
							break;
						}
						return ResyncNeededType.Reupload;
					}
				}
				else if (syncError != 3042 && syncError != 4017)
				{
					if (syncError != 4024)
					{
						return ResyncNeededType.Reupload;
					}
					return ResyncNeededType.ResetReupload;
				}
				return ResyncNeededType.DifferentialUpload;
			}
		}

		// Token: 0x17009FFA RID: 40954
		// (get) Token: 0x0601F01F RID: 127007 RVA: 0x00AAD183 File Offset: 0x00AAB383
		// (set) Token: 0x0601F020 RID: 127008 RVA: 0x00AAD18B File Offset: 0x00AAB38B
		internal SecurityResyncReason SecurityResyncReason { get; set; }
	}
}
