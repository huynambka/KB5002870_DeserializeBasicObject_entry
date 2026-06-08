using System;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment;

internal class FormSerializer : DeploymentSerializationSurrogate
{
	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (context.Context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		throw new NotImplementedException();
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
		DataRow dataRow = (DataRow)obj;
		if ((int)dataRow.ItemArray[19] != 0)
		{
			Guid guid = new Guid(dataRow.ItemArray[0].ToString());
			exportStreamingContext.ViewForms.AddViewOrForms(guid, WebPartType.Forms);
			info.AddValue("Name", guid);
			PAGETYPE pAGETYPE = (PAGETYPE)Convert.ToInt32((byte)dataRow.ItemArray[2]);
			string value = string.Empty;
			switch (pAGETYPE)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				value = "DisplayForm";
				break;
			case PAGETYPE.PAGE_EDITFORM:
				value = "EditForm";
				break;
			case PAGETYPE.PAGE_NEWFORM:
				value = "NewForm";
				break;
			}
			info.AddValue("Type", value);
			info.AddValue("Url", dataRow.ItemArray[15]);
			info.AddValue("Flags", dataRow.ItemArray[3]);
			info.AddValue("FileId", dataRow.ItemArray[26]);
			if (!(dataRow.ItemArray[20] is DBNull))
			{
				info.AddValue("WebPartIdProperty", dataRow.ItemArray[20]);
			}
			info.AddValue("WebPartTypeId", dataRow.ItemArray[25]);
			if (dataRow.ItemArray[38] != DBNull.Value)
			{
				info.AddValue("AllUsersProperties", dataRow.ItemArray[38]);
			}
			if (dataRow.ItemArray[39] != DBNull.Value)
			{
				info.AddValue("PerUserProperties", dataRow.ItemArray[39]);
			}
		}
	}
}
