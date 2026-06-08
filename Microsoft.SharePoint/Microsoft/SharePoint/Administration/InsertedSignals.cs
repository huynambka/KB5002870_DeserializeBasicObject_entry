using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000077 RID: 119
	public class InsertedSignals : SPSimpleUsageEvent
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x0007AEF8 File Offset: 0x000790F8
		public InsertedSignals(string pInsertionPoint, int pNumberOfSignals, long pNumberOfCharactersInBatch, string pException, int pNumberOfWrittenSignals, DateTime pInsertionTime, long pDurationInMilliseconds, bool pIsClientError, string pSignalsSource, int pNumberOfDifferentUsers)
		{
			this.InsertionPoint = pInsertionPoint;
			this.NumberOfSignals = pNumberOfSignals;
			this.NumberOfCharactersInBatch = pNumberOfCharactersInBatch;
			this.Exception = pException;
			this.NumberOfWrittenSignals = pNumberOfWrittenSignals;
			this.InsertionTime = pInsertionTime;
			this.DurationInMilliseconds = pDurationInMilliseconds;
			this.IsClientError = pIsClientError;
			this.SignalsSource = pSignalsSource;
			this.NumberOfDifferentUsers = pNumberOfDifferentUsers;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0007AF58 File Offset: 0x00079158
		internal InsertedSignals()
		{
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0007AF60 File Offset: 0x00079160
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "InsertionPoint", this.InsertionPoint },
					{ "NumberOfSignals", this.NumberOfSignals },
					{ "NumberOfCharactersInBatch", this.NumberOfCharactersInBatch },
					{ "Exception", this.Exception },
					{ "NumberOfWrittenSignals", this.NumberOfWrittenSignals },
					{ "InsertionTime", this.InsertionTime },
					{ "DurationInMilliseconds", this.DurationInMilliseconds },
					{ "IsClientError", this.IsClientError },
					{ "SignalsSource", this.SignalsSource },
					{ "NumberOfDifferentUsers", this.NumberOfDifferentUsers }
				};
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0007B041 File Offset: 0x00079241
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("InsertedSignals", this.PropertyDictionary);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0007B054 File Offset: 0x00079254
		public static void WriteLog(string pInsertionPoint, int pNumberOfSignals, long pNumberOfCharactersInBatch, string pException, int pNumberOfWrittenSignals, DateTime pInsertionTime, long pDurationInMilliseconds, bool pIsClientError, string pSignalsSource, int pNumberOfDifferentUsers)
		{
			SPSimpleUsageEventLog.WriteLog("InsertedSignals", new Dictionary<string, object>
			{
				{ "InsertionPoint", pInsertionPoint },
				{ "NumberOfSignals", pNumberOfSignals },
				{ "NumberOfCharactersInBatch", pNumberOfCharactersInBatch },
				{ "Exception", pException },
				{ "NumberOfWrittenSignals", pNumberOfWrittenSignals },
				{ "InsertionTime", pInsertionTime },
				{ "DurationInMilliseconds", pDurationInMilliseconds },
				{ "IsClientError", pIsClientError },
				{ "SignalsSource", pSignalsSource },
				{ "NumberOfDifferentUsers", pNumberOfDifferentUsers }
			});
		}

		// Token: 0x040002A9 RID: 681
		internal string InsertionPoint;

		// Token: 0x040002AA RID: 682
		internal int NumberOfSignals;

		// Token: 0x040002AB RID: 683
		internal long NumberOfCharactersInBatch;

		// Token: 0x040002AC RID: 684
		internal string Exception;

		// Token: 0x040002AD RID: 685
		internal int NumberOfWrittenSignals;

		// Token: 0x040002AE RID: 686
		internal DateTime InsertionTime;

		// Token: 0x040002AF RID: 687
		internal long DurationInMilliseconds;

		// Token: 0x040002B0 RID: 688
		internal bool IsClientError;

		// Token: 0x040002B1 RID: 689
		internal string SignalsSource;

		// Token: 0x040002B2 RID: 690
		internal int NumberOfDifferentUsers;
	}
}
