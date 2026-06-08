using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02000188 RID: 392
	internal class ValidationError
	{
		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00198754 File Offset: 0x00196954
		// (set) Token: 0x0600175C RID: 5980 RVA: 0x0019875C File Offset: 0x0019695C
		public string ObjectId { get; private set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00198765 File Offset: 0x00196965
		// (set) Token: 0x0600175E RID: 5982 RVA: 0x0019876D File Offset: 0x0019696D
		public string ErrorId { get; private set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00198776 File Offset: 0x00196976
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x0019877E File Offset: 0x0019697E
		public string ErrorMessage { get; private set; }

		// Token: 0x06001761 RID: 5985 RVA: 0x00198788 File Offset: 0x00196988
		public ValidationError(string objectId, string errorId, string message)
		{
			if (string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("objectId");
			}
			if (string.IsNullOrEmpty(errorId))
			{
				throw new ArgumentNullException("errorId");
			}
			if (string.IsNullOrEmpty(message))
			{
				throw new ArgumentNullException("message");
			}
			this.ObjectId = objectId;
			this.ErrorId = errorId;
			this.ErrorMessage = message;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x001987EC File Offset: 0x001969EC
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[{0}]: {1} => {2}", new object[] { this.ErrorId, this.ObjectId, this.ErrorMessage });
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0019882C File Offset: 0x00196A2C
		public override bool Equals(object obj)
		{
			ValidationError validationError = obj as ValidationError;
			return !object.ReferenceEquals(obj, null) && validationError.ObjectId.Equals(this.ObjectId) && validationError.ErrorId.Equals(this.ErrorId);
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x00198871 File Offset: 0x00196A71
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}
	}
}
