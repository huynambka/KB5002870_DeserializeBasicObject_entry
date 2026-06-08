using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE1 RID: 3297
	[Serializable]
	internal class AntaresDeploymentException : InvalidOperationException
	{
		// Token: 0x06008D86 RID: 36230 RVA: 0x003E146C File Offset: 0x003DF66C
		public AntaresDeploymentException()
		{
		}

		// Token: 0x06008D87 RID: 36231 RVA: 0x003E1474 File Offset: 0x003DF674
		public AntaresDeploymentException(string message)
			: base(message)
		{
		}

		// Token: 0x06008D88 RID: 36232 RVA: 0x003E147D File Offset: 0x003DF67D
		public AntaresDeploymentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06008D89 RID: 36233 RVA: 0x003E1487 File Offset: 0x003DF687
		public AntaresDeploymentException(string message, Exception innerException, bool recoverable)
			: base(message, innerException)
		{
			this.Recoverable = recoverable;
		}

		// Token: 0x06008D8A RID: 36234 RVA: 0x003E1498 File Offset: 0x003DF698
		protected AntaresDeploymentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.Recoverable = info.GetBoolean("Recoverable");
		}

		// Token: 0x06008D8B RID: 36235 RVA: 0x003E14B3 File Offset: 0x003DF6B3
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("Recoverable", this.Recoverable);
		}

		// Token: 0x17002A59 RID: 10841
		// (get) Token: 0x06008D8C RID: 36236 RVA: 0x003E14CE File Offset: 0x003DF6CE
		// (set) Token: 0x06008D8D RID: 36237 RVA: 0x003E14D6 File Offset: 0x003DF6D6
		public bool Recoverable { get; set; }

		// Token: 0x17002A5A RID: 10842
		// (get) Token: 0x06008D8E RID: 36238 RVA: 0x003E14DF File Offset: 0x003DF6DF
		// (set) Token: 0x06008D8F RID: 36239 RVA: 0x003E14E7 File Offset: 0x003DF6E7
		public int ExtendedErrorCode { get; set; }
	}
}
