using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200300D RID: 12301
	internal class BinaryWebPartSerializedDwpData : IBinaryWebPartDatabaseSerializedData
	{
		// Token: 0x0601DC85 RID: 121989 RVA: 0x00A4A6D9 File Offset: 0x00A488D9
		internal BinaryWebPartSerializedDwpData(SerializationMode serializationMode)
		{
			this.m_serializationMode = serializationMode;
		}

		// Token: 0x0601DC86 RID: 121990 RVA: 0x00A4A6E8 File Offset: 0x00A488E8
		internal void SetSharedData(byte[] sharedData)
		{
			this.m_sharedDataSet = true;
			this.m_sharedData = sharedData;
		}

		// Token: 0x0601DC87 RID: 121991 RVA: 0x00A4A6F8 File Offset: 0x00A488F8
		internal void SetUserData(byte[] userData)
		{
			this.m_userDataSet = true;
			this.m_userData = userData;
		}

		// Token: 0x0601DC88 RID: 121992 RVA: 0x00A4A708 File Offset: 0x00A48908
		internal void SetSharedDataLinks(string[] links)
		{
			this.m_sharedLinkDataSet = true;
			this.m_links = links;
		}

		// Token: 0x0601DC89 RID: 121993 RVA: 0x00A4A718 File Offset: 0x00A48918
		byte[] IBinaryWebPartDatabaseSerializedData.GetSharedData()
		{
			if (!this.m_sharedDataSet || SerializationMode.UserAndShared != this.m_serializationMode)
			{
				throw new InvalidOperationException();
			}
			return this.m_sharedData;
		}

		// Token: 0x0601DC8A RID: 121994 RVA: 0x00A4A737 File Offset: 0x00A48937
		byte[] IBinaryWebPartDatabaseSerializedData.GetUserData()
		{
			if (!this.m_userDataSet)
			{
				throw new InvalidOperationException();
			}
			return this.m_userData;
		}

		// Token: 0x0601DC8B RID: 121995 RVA: 0x00A4A74D File Offset: 0x00A4894D
		string[] IBinaryWebPartDatabaseSerializedData.GetSharedDataLinks()
		{
			if (!this.m_sharedLinkDataSet || SerializationMode.UserAndShared != this.m_serializationMode)
			{
				throw new InvalidOperationException();
			}
			return this.m_links;
		}

		// Token: 0x04018F27 RID: 102183
		private byte[] m_sharedData;

		// Token: 0x04018F28 RID: 102184
		private byte[] m_userData;

		// Token: 0x04018F29 RID: 102185
		private string[] m_links;

		// Token: 0x04018F2A RID: 102186
		private SerializationMode m_serializationMode;

		// Token: 0x04018F2B RID: 102187
		private bool m_sharedDataSet;

		// Token: 0x04018F2C RID: 102188
		private bool m_userDataSet;

		// Token: 0x04018F2D RID: 102189
		private bool m_sharedLinkDataSet;
	}
}
