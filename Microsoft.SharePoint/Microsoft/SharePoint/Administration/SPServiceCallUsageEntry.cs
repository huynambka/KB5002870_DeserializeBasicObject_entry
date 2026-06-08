using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B6A RID: 2922
	[Serializable]
	public sealed class SPServiceCallUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007C85 RID: 31877 RVA: 0x003927D8 File Offset: 0x003909D8
		public static SPServiceCallUsageEntry Create(Message message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			SPServiceCallUsageEntry spserviceCallUsageEntry = new SPServiceCallUsageEntry();
			if (message.Headers != null)
			{
				if (null != message.Headers.MessageId)
				{
					spserviceCallUsageEntry.ID = message.Headers.MessageId.ToString();
				}
				spserviceCallUsageEntry.Action = message.Headers.Action;
			}
			OperationContext operationContext = OperationContext.Current;
			if (operationContext != null && operationContext.IncomingMessageHeaders != null && null != operationContext.IncomingMessageHeaders.MessageId)
			{
				int num = operationContext.IncomingMessageHeaders.FindHeader("ServiceContext", "http://schemas.microsoft.com/sharepoint/servicecontext");
				if (num >= 0)
				{
					spserviceCallUsageEntry.ParentID = operationContext.IncomingMessageHeaders.MessageId.ToString();
				}
			}
			return spserviceCallUsageEntry;
		}

		// Token: 0x06007C86 RID: 31878 RVA: 0x00392890 File Offset: 0x00390A90
		public SPServiceCallUsageEntry()
		{
		}

		// Token: 0x06007C87 RID: 31879 RVA: 0x00392898 File Offset: 0x00390A98
		internal SPServiceCallUsageEntry(SPKeyValuePairSerializationInfo serializationInfo)
			: base(serializationInfo)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.ID.Name, out this.m_ID);
			serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.ParentID.Name, out this.m_ParentID);
			serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.Action.Name, out this.m_Action);
			serializationInfo.TryGetValue<int>(SPServiceCallUsageFields.ClientDuration.Name, out this.m_ClientDuration);
			serializationInfo.TryGetValue<int>(SPServiceCallUsageFields.ServerDuration.Name, out this.m_ServerDuration);
			serializationInfo.TryGetValue<string>(SPServiceCallUsageFields.ServerName.Name, out this.m_ServerName);
		}

		// Token: 0x06007C88 RID: 31880 RVA: 0x00392944 File Offset: 0x00390B44
		public SPServiceCallUsageEntry(object[] value)
			: base(value)
		{
			this.m_ID = (string)value[SPServiceCallUsageFields.ID.ColumnIndex];
			this.m_ParentID = (string)value[SPServiceCallUsageFields.ParentID.ColumnIndex];
			this.m_Action = (string)value[SPServiceCallUsageFields.Action.ColumnIndex];
			this.m_ClientDuration = (int)value[SPServiceCallUsageFields.ClientDuration.ColumnIndex];
			this.m_ServerDuration = (int)value[SPServiceCallUsageFields.ServerDuration.ColumnIndex];
			this.m_ServerName = (string)value[SPServiceCallUsageFields.ServerName.ColumnIndex];
		}

		// Token: 0x1700242B RID: 9259
		// (get) Token: 0x06007C89 RID: 31881 RVA: 0x003929E2 File Offset: 0x00390BE2
		// (set) Token: 0x06007C8A RID: 31882 RVA: 0x003929EA File Offset: 0x00390BEA
		public string ID
		{
			get
			{
				return this.m_ID;
			}
			set
			{
				this.m_ID = value;
			}
		}

		// Token: 0x1700242C RID: 9260
		// (get) Token: 0x06007C8B RID: 31883 RVA: 0x003929F3 File Offset: 0x00390BF3
		// (set) Token: 0x06007C8C RID: 31884 RVA: 0x003929FB File Offset: 0x00390BFB
		public string ParentID
		{
			get
			{
				return this.m_ParentID;
			}
			set
			{
				this.m_ParentID = value;
			}
		}

		// Token: 0x1700242D RID: 9261
		// (get) Token: 0x06007C8D RID: 31885 RVA: 0x00392A04 File Offset: 0x00390C04
		// (set) Token: 0x06007C8E RID: 31886 RVA: 0x00392A0C File Offset: 0x00390C0C
		public string Action
		{
			get
			{
				return this.m_Action;
			}
			set
			{
				this.m_Action = value;
			}
		}

		// Token: 0x1700242E RID: 9262
		// (get) Token: 0x06007C8F RID: 31887 RVA: 0x00392A15 File Offset: 0x00390C15
		// (set) Token: 0x06007C90 RID: 31888 RVA: 0x00392A1D File Offset: 0x00390C1D
		public int ClientDuration
		{
			get
			{
				return this.m_ClientDuration;
			}
			set
			{
				this.m_ClientDuration = value;
			}
		}

		// Token: 0x1700242F RID: 9263
		// (get) Token: 0x06007C91 RID: 31889 RVA: 0x00392A26 File Offset: 0x00390C26
		// (set) Token: 0x06007C92 RID: 31890 RVA: 0x00392A2E File Offset: 0x00390C2E
		public int ServerDuration
		{
			get
			{
				return this.m_ServerDuration;
			}
			set
			{
				this.m_ServerDuration = value;
			}
		}

		// Token: 0x17002430 RID: 9264
		// (get) Token: 0x06007C93 RID: 31891 RVA: 0x00392A37 File Offset: 0x00390C37
		// (set) Token: 0x06007C94 RID: 31892 RVA: 0x00392A3F File Offset: 0x00390C3F
		public string ServerName
		{
			get
			{
				return this.m_ServerName;
			}
			set
			{
				this.m_ServerName = value;
			}
		}

		// Token: 0x17002431 RID: 9265
		// (get) Token: 0x06007C95 RID: 31893 RVA: 0x00392A48 File Offset: 0x00390C48
		public override Type ParentType
		{
			get
			{
				return typeof(SPServiceCallUsageProvider);
			}
		}

		// Token: 0x06007C96 RID: 31894 RVA: 0x00392A54 File Offset: 0x00390C54
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo serializationInfo)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			serializationInfo.AddValue(SPServiceCallUsageFields.ID.Name, this.m_ID);
			serializationInfo.AddValue(SPServiceCallUsageFields.ParentID.Name, this.m_ParentID);
			serializationInfo.AddValue(SPServiceCallUsageFields.Action.Name, this.m_Action);
			serializationInfo.AddValue(SPServiceCallUsageFields.ClientDuration.Name, this.m_ClientDuration);
			serializationInfo.AddValue(SPServiceCallUsageFields.ServerDuration.Name, this.m_ServerDuration);
			serializationInfo.AddValue(SPServiceCallUsageFields.ServerName.Name, this.m_ServerName);
		}

		// Token: 0x0400461B RID: 17947
		private string m_ID;

		// Token: 0x0400461C RID: 17948
		private string m_ParentID;

		// Token: 0x0400461D RID: 17949
		private string m_Action;

		// Token: 0x0400461E RID: 17950
		private int m_ClientDuration;

		// Token: 0x0400461F RID: 17951
		private int m_ServerDuration;

		// Token: 0x04004620 RID: 17952
		private string m_ServerName;
	}
}
