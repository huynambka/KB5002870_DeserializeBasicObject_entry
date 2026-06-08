using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200175D RID: 5981
	internal class SPUserIdentityHelper
	{
		// Token: 0x0600F7D8 RID: 63448 RVA: 0x0060BCD8 File Offset: 0x00609ED8
		internal SPUserIdentityHelper(SPUserCollection userCollection)
		{
			if (userCollection == null)
			{
				new ArgumentException("UserCollecion is empty");
			}
			this.m_userCollection = userCollection;
		}

		// Token: 0x0600F7D9 RID: 63449 RVA: 0x0060BD08 File Offset: 0x00609F08
		internal int GetUserByEmailID(string emailId)
		{
			int num = -1;
			if (string.IsNullOrWhiteSpace(emailId))
			{
				return num;
			}
			emailId = emailId.Trim();
			if (!this.m_emailIdToUserIdMap.TryGetValue(emailId, out num))
			{
				num = -1;
				try
				{
					SPUser byEmail = this.m_userCollection.GetByEmail(emailId);
					num = byEmail.ID;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36233539U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetUserByEmailID: UserNotFound {0}, Exc:{1}", new object[]
					{
						emailId,
						ex.ToString()
					});
				}
				this.m_emailIdToUserIdMap[emailId] = num;
			}
			return num;
		}

		// Token: 0x040099EC RID: 39404
		private SPUserCollection m_userCollection;

		// Token: 0x040099ED RID: 39405
		private Dictionary<string, int> m_emailIdToUserIdMap = new Dictionary<string, int>(100, StringComparer.OrdinalIgnoreCase);
	}
}
