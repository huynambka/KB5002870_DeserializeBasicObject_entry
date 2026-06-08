using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DFC RID: 7676
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPResourceBudgetExceededException : SPException
	{
		// Token: 0x17005B5F RID: 23391
		// (get) Token: 0x06012F1F RID: 77599 RVA: 0x00749348 File Offset: 0x00747548
		// (set) Token: 0x06012F20 RID: 77600 RVA: 0x00749350 File Offset: 0x00747550
		internal SPResourceTallyType TallyType { get; private set; }

		// Token: 0x17005B60 RID: 23392
		// (get) Token: 0x06012F21 RID: 77601 RVA: 0x00749359 File Offset: 0x00747559
		// (set) Token: 0x06012F22 RID: 77602 RVA: 0x00749361 File Offset: 0x00747561
		internal SPResourceKind Kind { get; private set; }

		// Token: 0x17005B61 RID: 23393
		// (get) Token: 0x06012F23 RID: 77603 RVA: 0x0074936A File Offset: 0x0074756A
		// (set) Token: 0x06012F24 RID: 77604 RVA: 0x00749372 File Offset: 0x00747572
		internal int Limit { get; private set; }

		// Token: 0x17005B62 RID: 23394
		// (get) Token: 0x06012F25 RID: 77605 RVA: 0x0074937B File Offset: 0x0074757B
		// (set) Token: 0x06012F26 RID: 77606 RVA: 0x00749383 File Offset: 0x00747583
		internal int Value { get; private set; }

		// Token: 0x17005B63 RID: 23395
		// (get) Token: 0x06012F27 RID: 77607 RVA: 0x0074938C File Offset: 0x0074758C
		// (set) Token: 0x06012F28 RID: 77608 RVA: 0x00749394 File Offset: 0x00747594
		internal bool IsFarmWide { get; private set; }

		// Token: 0x06012F29 RID: 77609 RVA: 0x0074939D File Offset: 0x0074759D
		internal SPResourceBudgetExceededException(SPResourceTallyType tallyType, SPResourceKind kind, int limit, int value, bool isFarmWide)
		{
			this.TallyType = tallyType;
			this.Kind = kind;
			this.Limit = limit;
			this.Value = value;
			this.IsFarmWide = isFarmWide;
		}

		// Token: 0x06012F2A RID: 77610 RVA: 0x007493CC File Offset: 0x007475CC
		private SPResourceBudgetExceededException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
			this.TallyType = (SPResourceTallyType)si.GetInt16("TallyType");
			this.Kind = (SPResourceKind)si.GetInt16("Kind");
			this.Limit = si.GetInt32("Limit");
			this.Value = si.GetInt32("Value");
			this.IsFarmWide = si.GetBoolean("IsFarmWide");
		}

		// Token: 0x06012F2B RID: 77611 RVA: 0x00749438 File Offset: 0x00747638
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			base.GetObjectData(si, context);
			si.AddValue("TallyType", (short)this.TallyType);
			si.AddValue("Kind", (short)this.Kind);
			si.AddValue("Limit", this.Limit);
			si.AddValue("Value", this.Value);
			si.AddValue("IsFarmWide", this.IsFarmWide);
		}

		// Token: 0x17005B64 RID: 23396
		// (get) Token: 0x06012F2C RID: 77612 RVA: 0x007494A4 File Offset: 0x007476A4
		public override string Message
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return string.Format(CultureInfo.CurrentCulture, "ResourceBudgetExceeded", new object[] { this.Kind, this.Limit, this.Value });
			}
		}

		// Token: 0x0400C687 RID: 50823
		private const string ResourceTallyTypeSerializationName = "TallyType";

		// Token: 0x0400C688 RID: 50824
		private const string ResourceKindSerializationName = "Kind";

		// Token: 0x0400C689 RID: 50825
		private const string LimitSerializationName = "Limit";

		// Token: 0x0400C68A RID: 50826
		private const string ValueSerializationName = "Value";

		// Token: 0x0400C68B RID: 50827
		private const string IsFarmWideSerializationName = "IsFarmWide";
	}
}
