using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD6 RID: 3286
	[Serializable]
	internal class SqlAzureDeploymentException : AppDeploymentException
	{
		// Token: 0x06008D3C RID: 36156 RVA: 0x003DFD98 File Offset: 0x003DDF98
		public SqlAzureDeploymentException()
		{
		}

		// Token: 0x06008D3D RID: 36157 RVA: 0x003DFDA0 File Offset: 0x003DDFA0
		public SqlAzureDeploymentException(string message)
			: base(message)
		{
		}

		// Token: 0x06008D3E RID: 36158 RVA: 0x003DFDA9 File Offset: 0x003DDFA9
		public SqlAzureDeploymentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06008D3F RID: 36159 RVA: 0x003DFDB3 File Offset: 0x003DDFB3
		protected SqlAzureDeploymentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06008D40 RID: 36160 RVA: 0x003DFDBD File Offset: 0x003DDFBD
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}
	}
}
