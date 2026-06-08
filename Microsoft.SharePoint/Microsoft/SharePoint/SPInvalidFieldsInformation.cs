using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001399 RID: 5017
	[Serializable]
	internal abstract class SPInvalidFieldsInformation
	{
		// Token: 0x0600C8FE RID: 51454 RVA: 0x00506B14 File Offset: 0x00504D14
		protected static SPInvalidFieldsInformation DeserializeFromSafeArray(SPInvalidFieldsInformation invalidFieldsInfo, SPList parentList, object[,] failureInfo, string resKey)
		{
			if (failureInfo == null || failureInfo.Rank != 2)
			{
				ULS.SendTraceTag(1714972012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPInvalidFieldsInformation:DeserializeFromSafeArray: Failure Info to construct exception information is not a 2-dimensional array");
				return invalidFieldsInfo;
			}
			int length = failureInfo.GetLength(0);
			if (length != 1)
			{
				ULS.SendTraceTag(1714972013U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPInvalidFieldsInformation:DeserializeFromSafeArray: Column Count is not -1");
				return invalidFieldsInfo;
			}
			int length2 = failureInfo.GetLength(1);
			if (length2 > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				invalidFieldsInfo.m_fieldsWithInvalidValues = new List<Guid>();
				for (int i = 0; i < length2; i++)
				{
					Guid guid = (Guid)failureInfo[0, i];
					invalidFieldsInfo.m_fieldsWithInvalidValues.Add(guid);
					if (i != 0)
					{
						stringBuilder.Append(", ");
					}
					string text = null;
					try
					{
						text = parentList.Fields[guid].Title;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1681028918U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception thrown while accessing fields data to create Invalid Fields error message. Details: " + ex.Message);
						text = guid.ToString("B");
					}
					stringBuilder.Append(text);
				}
				invalidFieldsInfo.ErrorMessage = SPResource.GetString(resKey, new object[] { stringBuilder.ToString() });
			}
			return invalidFieldsInfo;
		}

		// Token: 0x17003CD8 RID: 15576
		// (get) Token: 0x0600C8FF RID: 51455 RVA: 0x00506C50 File Offset: 0x00504E50
		// (set) Token: 0x0600C900 RID: 51456 RVA: 0x00506C58 File Offset: 0x00504E58
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x17003CD9 RID: 15577
		// (get) Token: 0x0600C901 RID: 51457 RVA: 0x00506C61 File Offset: 0x00504E61
		public List<Guid> FieldsWithInvalidValues
		{
			get
			{
				return this.m_fieldsWithInvalidValues;
			}
		}

		// Token: 0x040081DC RID: 33244
		private string m_errorMessage;

		// Token: 0x040081DD RID: 33245
		private List<Guid> m_fieldsWithInvalidValues;
	}
}
