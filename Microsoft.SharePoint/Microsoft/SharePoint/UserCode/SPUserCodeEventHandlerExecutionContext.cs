using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F56 RID: 8022
	[Serializable]
	internal class SPUserCodeEventHandlerExecutionContext : SPUserCodeRemoteExecutionContext
	{
		// Token: 0x06013D89 RID: 81289 RVA: 0x007B0E4C File Offset: 0x007AF04C
		public SPEventPropertiesBase GetEventProperties()
		{
			SPEventPropertiesBase speventPropertiesBase;
			using (MemoryStream memoryStream = new MemoryStream(this.eventPropertiesBuffer))
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				object obj = binaryFormatter.Deserialize(memoryStream);
				speventPropertiesBase = obj as SPEventPropertiesBase;
			}
			return speventPropertiesBase;
		}

		// Token: 0x06013D8A RID: 81290 RVA: 0x007B0E98 File Offset: 0x007AF098
		public void SetEventProperties(SPEventPropertiesBase eventPropertiesBase)
		{
			if (eventPropertiesBase is SPItemEventProperties)
			{
				this.eventScope = SPUserCodeEventHandlerExecutionContext.EventScope.Item;
			}
			else if (eventPropertiesBase is SPListEventProperties)
			{
				this.eventScope = SPUserCodeEventHandlerExecutionContext.EventScope.List;
			}
			else if (eventPropertiesBase is SPWebEventProperties)
			{
				this.eventScope = SPUserCodeEventHandlerExecutionContext.EventScope.Web;
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				binaryFormatter.Serialize(memoryStream, eventPropertiesBase);
				this.eventPropertiesBuffer = memoryStream.GetBuffer();
			}
		}

		// Token: 0x17005FB9 RID: 24505
		// (get) Token: 0x06013D8B RID: 81291 RVA: 0x007B0F14 File Offset: 0x007AF114
		internal SPUserCodeEventHandlerExecutionContext.EventScope Scope
		{
			get
			{
				return this.eventScope;
			}
		}

		// Token: 0x17005FBA RID: 24506
		// (get) Token: 0x06013D8C RID: 81292 RVA: 0x007B0F1C File Offset: 0x007AF11C
		// (set) Token: 0x06013D8D RID: 81293 RVA: 0x007B0F24 File Offset: 0x007AF124
		public Guid TranLockId
		{
			get
			{
				return this.tranLockId;
			}
			set
			{
				this.tranLockId = value;
			}
		}

		// Token: 0x0400CF9E RID: 53150
		private byte[] eventPropertiesBuffer;

		// Token: 0x0400CF9F RID: 53151
		private Guid tranLockId;

		// Token: 0x0400CFA0 RID: 53152
		private SPUserCodeEventHandlerExecutionContext.EventScope eventScope;

		// Token: 0x02001F57 RID: 8023
		internal enum EventScope
		{
			// Token: 0x0400CFA2 RID: 53154
			Unknown,
			// Token: 0x0400CFA3 RID: 53155
			Item,
			// Token: 0x0400CFA4 RID: 53156
			List,
			// Token: 0x0400CFA5 RID: 53157
			Web
		}
	}
}
