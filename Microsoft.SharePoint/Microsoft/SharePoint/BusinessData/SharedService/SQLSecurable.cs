using System;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003875 RID: 14453
	internal sealed class SQLSecurable
	{
		// Token: 0x060216F1 RID: 136945 RVA: 0x00BA1DC1 File Offset: 0x00B9FFC1
		public SQLSecurable(SQLSecurable.SecurableType type, SQLSecurable.SecurablePermissions permissions)
		{
			this.Type = type;
			this.Permissions = permissions;
		}

		// Token: 0x0401AFFE RID: 110590
		public readonly SQLSecurable.SecurableType Type;

		// Token: 0x0401AFFF RID: 110591
		public readonly SQLSecurable.SecurablePermissions Permissions;

		// Token: 0x02003876 RID: 14454
		public enum SecurableType
		{
			// Token: 0x0401B001 RID: 110593
			StoredProcedure,
			// Token: 0x0401B002 RID: 110594
			ScalarValuedFunction,
			// Token: 0x0401B003 RID: 110595
			InlineTableValuedFunction,
			// Token: 0x0401B004 RID: 110596
			MultilineTableValuedFunction,
			// Token: 0x0401B005 RID: 110597
			Table,
			// Token: 0x0401B006 RID: 110598
			UserDefinedType
		}

		// Token: 0x02003877 RID: 14455
		public enum SecurablePermissions
		{
			// Token: 0x0401B008 RID: 110600
			NONE,
			// Token: 0x0401B009 RID: 110601
			SELECT,
			// Token: 0x0401B00A RID: 110602
			INSERT,
			// Token: 0x0401B00B RID: 110603
			UPDATE = 4,
			// Token: 0x0401B00C RID: 110604
			DELETE = 8,
			// Token: 0x0401B00D RID: 110605
			EXECUTE = 16
		}
	}
}
