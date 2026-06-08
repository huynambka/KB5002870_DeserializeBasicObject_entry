using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[Serializable]
internal abstract class SPInvalidFieldsInformation
{
	private string m_errorMessage;

	private List<Guid> m_fieldsWithInvalidValues;

	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			m_errorMessage = value;
		}
	}

	public List<Guid> FieldsWithInvalidValues => m_fieldsWithInvalidValues;

	protected static SPInvalidFieldsInformation DeserializeFromSafeArray(SPInvalidFieldsInformation invalidFieldsInfo, SPList parentList, object[,] failureInfo, string resKey)
	{
		if (failureInfo == null || failureInfo.Rank != 2)
		{
			ULS.SendTraceTag(1714972012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPInvalidFieldsInformation:DeserializeFromSafeArray: Failure Info to construct exception information is not a 2-dimensional array");
			return invalidFieldsInfo;
		}
		int length = failureInfo.GetLength(0);
		if (length != 1)
		{
			ULS.SendTraceTag(1714972013u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPInvalidFieldsInformation:DeserializeFromSafeArray: Column Count is not -1");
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
					ULS.SendTraceTag(1681028918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception thrown while accessing fields data to create Invalid Fields error message. Details: " + ex.Message);
					text = guid.ToString("B");
				}
				stringBuilder.Append(text);
			}
			invalidFieldsInfo.ErrorMessage = SPResource.GetString(resKey, stringBuilder.ToString());
		}
		return invalidFieldsInfo;
	}
}
