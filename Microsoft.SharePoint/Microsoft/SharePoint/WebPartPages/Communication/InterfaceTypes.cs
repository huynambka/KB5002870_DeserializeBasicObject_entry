using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E05 RID: 11781
	[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
	public sealed class InterfaceTypes
	{
		// Token: 0x04017C92 RID: 97426
		public const string IRowConsumer = "IRowConsumer";

		// Token: 0x04017C93 RID: 97427
		public const string IRowProvider = "IRowProvider";

		// Token: 0x04017C94 RID: 97428
		public const string ICellConsumer = "ICellConsumer";

		// Token: 0x04017C95 RID: 97429
		public const string ICellProvider = "ICellProvider";

		// Token: 0x04017C96 RID: 97430
		public const string IFilterConsumer = "IFilterConsumer";

		// Token: 0x04017C97 RID: 97431
		public const string IFilterProvider = "IFilterProvider";

		// Token: 0x04017C98 RID: 97432
		public const string IListConsumer = "IListConsumer";

		// Token: 0x04017C99 RID: 97433
		public const string IListProvider = "IListProvider";

		// Token: 0x04017C9A RID: 97434
		public const string IParametersInConsumer = "IParametersInConsumer";

		// Token: 0x04017C9B RID: 97435
		public const string IParametersInProvider = "IParametersInProvider";

		// Token: 0x04017C9C RID: 97436
		public const string IParametersOutConsumer = "IParametersOutConsumer";

		// Token: 0x04017C9D RID: 97437
		public const string IParametersOutProvider = "IParametersOutProvider";
	}
}
