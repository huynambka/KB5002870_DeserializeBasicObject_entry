using System;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200178B RID: 6027
	internal class FormSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FA0C RID: 64012 RVA: 0x00622ACC File Offset: 0x00620CCC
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
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600FA0D RID: 64013 RVA: 0x00622B07 File Offset: 0x00620D07
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FA0E RID: 64014 RVA: 0x00622B10 File Offset: 0x00620D10
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportStreamingContext exportStreamingContext = (ExportStreamingContext)context.Context;
			DataRow dataRow = (DataRow)obj;
			if ((int)dataRow.ItemArray[19] == 0)
			{
				return;
			}
			Guid guid = new Guid(dataRow.ItemArray[0].ToString());
			exportStreamingContext.ViewForms.AddViewOrForms(guid, WebPartType.Forms);
			info.AddValue("Name", guid);
			PAGETYPE pagetype = (PAGETYPE)Convert.ToInt32((byte)dataRow.ItemArray[2]);
			string text = string.Empty;
			switch (pagetype)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				text = "DisplayForm";
				break;
			case PAGETYPE.PAGE_EDITFORM:
				text = "EditForm";
				break;
			case PAGETYPE.PAGE_NEWFORM:
				text = "NewForm";
				break;
			}
			info.AddValue("Type", text);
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
