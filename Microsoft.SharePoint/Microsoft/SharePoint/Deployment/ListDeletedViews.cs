using System;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A9 RID: 6057
	internal class ListDeletedViews : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FB92 RID: 64402 RVA: 0x006327EF File Offset: 0x006309EF
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FB93 RID: 64403 RVA: 0x006327F6 File Offset: 0x006309F6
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

		// Token: 0x0600FB94 RID: 64404 RVA: 0x00632834 File Offset: 0x00630A34
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			DataRow dataRow = (DataRow)obj;
			info.AddValue("Id", dataRow.ItemArray[1]);
		}
	}
}
