using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD2 RID: 3282
	[Serializable]
	internal class AppDeploymentException : Exception
	{
		// Token: 0x06008D18 RID: 36120 RVA: 0x003DF500 File Offset: 0x003DD700
		public AppDeploymentException()
		{
		}

		// Token: 0x06008D19 RID: 36121 RVA: 0x003DF508 File Offset: 0x003DD708
		public AppDeploymentException(string message)
			: base(message)
		{
		}

		// Token: 0x06008D1A RID: 36122 RVA: 0x003DF511 File Offset: 0x003DD711
		public AppDeploymentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06008D1B RID: 36123 RVA: 0x003DF51B File Offset: 0x003DD71B
		protected AppDeploymentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06008D1C RID: 36124 RVA: 0x003DF525 File Offset: 0x003DD725
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}
	}
}
