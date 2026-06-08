using System;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A8 RID: 6056
	internal class ListDeletedFields : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB8E RID: 64398 RVA: 0x0063277E File Offset: 0x0063097E
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FB8F RID: 64399 RVA: 0x00632785 File Offset: 0x00630985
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

		// Token: 0x0600FB90 RID: 64400 RVA: 0x006327C0 File Offset: 0x006309C0
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			info.AddValue("FieldId", dataRow.ItemArray[1]);
		}
	}
}
