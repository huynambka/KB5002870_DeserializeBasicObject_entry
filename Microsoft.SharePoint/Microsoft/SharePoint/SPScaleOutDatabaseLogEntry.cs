using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200271F RID: 10015
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPScaleOutDatabaseLogEntry
	{
		// Token: 0x06018258 RID: 98904 RVA: 0x0091E8DC File Offset: 0x0091CADC
		internal SPScaleOutDatabaseLogEntry(SPScaleOutDatabaseMajorAction majorAction, SPScaleOutDatabaseMinorAction minorAction, Guid correlationId, byte[] subRangePoint, byte[] rangeLimitPoint, DateTime timeStarted, string details, DateTime timeCompleted)
		{
			this.MajorScaleOutAction = majorAction;
			this.MinorScaleOutAction = minorAction;
			this.CorrelationId = correlationId;
			this.SubRangePoint = subRangePoint;
			this.RangeLimitPoint = rangeLimitPoint;
			this.TimeStarted = timeStarted;
			this.Details = details;
			this.TimeCompleted = timeCompleted;
		}

		// Token: 0x17007462 RID: 29794
		// (get) Token: 0x06018259 RID: 98905 RVA: 0x0091E92C File Offset: 0x0091CB2C
		// (set) Token: 0x0601825A RID: 98906 RVA: 0x0091E934 File Offset: 0x0091CB34
		public SPScaleOutDatabaseMajorAction MajorScaleOutAction { get; private set; }

		// Token: 0x17007463 RID: 29795
		// (get) Token: 0x0601825B RID: 98907 RVA: 0x0091E93D File Offset: 0x0091CB3D
		// (set) Token: 0x0601825C RID: 98908 RVA: 0x0091E945 File Offset: 0x0091CB45
		public SPScaleOutDatabaseMinorAction MinorScaleOutAction { get; private set; }

		// Token: 0x17007464 RID: 29796
		// (get) Token: 0x0601825D RID: 98909 RVA: 0x0091E94E File Offset: 0x0091CB4E
		// (set) Token: 0x0601825E RID: 98910 RVA: 0x0091E956 File Offset: 0x0091CB56
		public Guid CorrelationId { get; private set; }

		// Token: 0x17007465 RID: 29797
		// (get) Token: 0x0601825F RID: 98911 RVA: 0x0091E95F File Offset: 0x0091CB5F
		// (set) Token: 0x06018260 RID: 98912 RVA: 0x0091E967 File Offset: 0x0091CB67
		public byte[] SubRangePoint { get; private set; }

		// Token: 0x17007466 RID: 29798
		// (get) Token: 0x06018261 RID: 98913 RVA: 0x0091E970 File Offset: 0x0091CB70
		// (set) Token: 0x06018262 RID: 98914 RVA: 0x0091E978 File Offset: 0x0091CB78
		public byte[] RangeLimitPoint { get; private set; }

		// Token: 0x17007467 RID: 29799
		// (get) Token: 0x06018263 RID: 98915 RVA: 0x0091E981 File Offset: 0x0091CB81
		// (set) Token: 0x06018264 RID: 98916 RVA: 0x0091E989 File Offset: 0x0091CB89
		public DateTime TimeStarted { get; private set; }

		// Token: 0x17007468 RID: 29800
		// (get) Token: 0x06018265 RID: 98917 RVA: 0x0091E992 File Offset: 0x0091CB92
		// (set) Token: 0x06018266 RID: 98918 RVA: 0x0091E99A File Offset: 0x0091CB9A
		public string Details { get; private set; }

		// Token: 0x17007469 RID: 29801
		// (get) Token: 0x06018267 RID: 98919 RVA: 0x0091E9A3 File Offset: 0x0091CBA3
		// (set) Token: 0x06018268 RID: 98920 RVA: 0x0091E9AB File Offset: 0x0091CBAB
		public DateTime TimeCompleted { get; private set; }

		// Token: 0x06018269 RID: 98921 RVA: 0x0091E9B4 File Offset: 0x0091CBB4
		internal static string CreateLogDetails(int step, DateTime majorActionStartTimeOnCurrent, DateTime? majorActionStartTimeOnOther, Guid? scaleOutDatabaseIdOnOther)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[] { "Step", step });
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[]
			{
				"MajorActionStartTimeOnCurrent",
				majorActionStartTimeOnCurrent.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
			});
			if (majorActionStartTimeOnOther != null)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[]
				{
					"MajorActionStartTimeOnOther",
					majorActionStartTimeOnOther.Value.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
				});
			}
			if (scaleOutDatabaseIdOnOther != null)
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[] { "ScaleOutDatabaseIdOnOther", scaleOutDatabaseIdOnOther });
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400F583 RID: 62851
		private const string DetailsStepProperty = "Step";

		// Token: 0x0400F584 RID: 62852
		private const string DetailsSubRangePoint = "SubRangePoint";

		// Token: 0x0400F585 RID: 62853
		private const string DetailsMajorActionStartTimeOnCurrent = "MajorActionStartTimeOnCurrent";

		// Token: 0x0400F586 RID: 62854
		private const string DetailsMajorActionStartTimeOnOther = "MajorActionStartTimeOnOther";

		// Token: 0x0400F587 RID: 62855
		private const string DetailsScaleOutDatabaseIdOnOther = "ScaleOutDatabaseIdOnOther";

		// Token: 0x0400F588 RID: 62856
		private const string DetailsNameValueFormat = "{0}: {1}";

		// Token: 0x0400F589 RID: 62857
		private const string DetailsValueNull = "NULL";

		// Token: 0x0400F58A RID: 62858
		private const string DetailsTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";
	}
}
