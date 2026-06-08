using System;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017AA RID: 6058
	internal class ListDeletedContentTypes : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB96 RID: 64406 RVA: 0x00632863 File Offset: 0x00630A63
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FB97 RID: 64407 RVA: 0x0063286A File Offset: 0x00630A6A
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

		// Token: 0x0600FB98 RID: 64408 RVA: 0x006328A8 File Offset: 0x00630AA8
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			SPContentTypeId spcontentTypeId = new SPContentTypeId(dataRow.ItemArray[1] as byte[]);
			info.AddValue("ContentTypeId", spcontentTypeId.ToString());
		}
	}
}
