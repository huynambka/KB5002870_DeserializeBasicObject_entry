using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x02002728 RID: 10024
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPScaleOutDatabaseServiceApplicationBase : SPIisWebServiceApplication
	{
		// Token: 0x0601829F RID: 98975 RVA: 0x0091FA64 File Offset: 0x0091DC64
		internal SPScaleOutDatabaseServiceApplicationBase()
		{
		}

		// Token: 0x060182A0 RID: 98976 RVA: 0x0091FA6C File Offset: 0x0091DC6C
		internal SPScaleOutDatabaseServiceApplicationBase(string name, SPIisWebService service, SPIisWebServiceApplicationPool applicationPool)
			: base(name, service, applicationPool)
		{
		}

		// Token: 0x17007475 RID: 29813
		// (get) Token: 0x060182A1 RID: 98977 RVA: 0x0091FA77 File Offset: 0x0091DC77
		protected bool DeferUpgradeActions
		{
			get
			{
				return this.m_deferUpgradeActions;
			}
		}

		// Token: 0x060182A2 RID: 98978
		internal abstract ISPScaleOutDatabaseMapProvider GetMapProvider();

		// Token: 0x060182A3 RID: 98979 RVA: 0x0091FA80 File Offset: 0x0091DC80
		internal IList<SPScaleOutDatabaseMapEntry> GetServiceApplicationScaleOutDatabaseMap()
		{
			List<SPScaleOutDatabaseMapEntry> list = new List<SPScaleOutDatabaseMapEntry>();
			Dictionary<SPScaleOutDataRange, SPScaleOutDatabaseConnectionInformation> dictionary = new Dictionary<SPScaleOutDataRange, SPScaleOutDatabaseConnectionInformation>();
			List<SPScaleOutDataRange> list2 = new List<SPScaleOutDataRange>();
			foreach (SPScaleOutDatabase spscaleOutDatabase in this.GetScaleOutDatabases())
			{
				try
				{
					SPScaleOutDataRange dataRange = spscaleOutDatabase.GetDataRange();
					if (dataRange != null)
					{
						ULS.SendTraceTag(1348633U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The following range is retrieved for database {0} while constructing the database map: {1}.", new object[]
						{
							spscaleOutDatabase.Name,
							dataRange.ToLogString()
						}));
						dataRange.TrimStaleSubRanges();
						int num = SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeStart, dataRange.RangeEnd);
						if (num >= 0)
						{
							if (num > 0)
							{
								ULS.SendTraceTag(890564U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unexpected backwards range detected in database with id {0}.", new object[] { spscaleOutDatabase.Id }));
							}
						}
						else
						{
							SPScaleOutDatabaseConnectionInformation spscaleOutDatabaseConnectionInformation = new SPScaleOutDatabaseConnectionInformation(spscaleOutDatabase.DatabaseConnectionString, spscaleOutDatabase.IsSqlAzure);
							list2.Add(dataRange);
							dictionary.Add(dataRange, spscaleOutDatabaseConnectionInformation);
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(295370U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[] { spscaleOutDatabase.Id, ex.Message }));
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(930456U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[] { spscaleOutDatabase.Id, ex2.Message }));
				}
			}
			List<SPScaleOutDataRange> list3 = SPScaleOutDatabaseServiceApplicationBase.ResolveOverlaps(dictionary, list2);
			foreach (SPScaleOutDataRange spscaleOutDataRange in list3)
			{
				SPScaleOutDatabaseConnectionInformation spscaleOutDatabaseConnectionInformation2 = dictionary[spscaleOutDataRange];
				SPScaleOutDatabaseMapEntry spscaleOutDatabaseMapEntry = new SPScaleOutDatabaseMapEntry(base.Id, spscaleOutDataRange.RangeStart, spscaleOutDataRange.RangeEnd, spscaleOutDatabaseConnectionInformation2);
				list.Add(spscaleOutDatabaseMapEntry);
			}
			return list.ToArray();
		}

		// Token: 0x060182A4 RID: 98980 RVA: 0x0091FD10 File Offset: 0x0091DF10
		internal IEnumerable<SPScaleOutDatabaseInconsistency> GetScaleOutDatabaseInconsistencies()
		{
			List<SPScaleOutDatabaseInconsistency> list = new List<SPScaleOutDatabaseInconsistency>();
			List<SPScaleOutDatabaseDataRange> list2 = new List<SPScaleOutDatabaseDataRange>();
			Dictionary<SPScaleOutDatabaseDataRange, SPDatabase> dictionary = new Dictionary<SPScaleOutDatabaseDataRange, SPDatabase>();
			Dictionary<SPScaleOutDatabaseDataRange, SPScaleOutDatabaseDataRange> dictionary2 = new Dictionary<SPScaleOutDatabaseDataRange, SPScaleOutDatabaseDataRange>();
			foreach (SPScaleOutDatabase spscaleOutDatabase in this.GetScaleOutDatabases())
			{
				try
				{
					SPScaleOutDatabaseDataRange dataRange = spscaleOutDatabase.GetDataRange();
					if (dataRange != null)
					{
						SPScaleOutDatabaseDataRange spscaleOutDatabaseDataRange = dataRange.Clone();
						dictionary2.Add(dataRange, spscaleOutDatabaseDataRange);
						if (dataRange.LowerSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite)
						{
							list.Add(new SPScaleOutDatabaseInconsistency(SPScaleOutDatabaseServiceApplicationBase.ConvertFromSubRangeModeToInconsistency(dataRange.LowerSubRangeMode), SPScaleoutDatabaseInconsistencyLocation.Lower, spscaleOutDatabase, spscaleOutDatabaseDataRange, null, null, dataRange.RangeStart, dataRange.LowerSubRangePoint));
						}
						if (dataRange.UpperSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite)
						{
							list.Add(new SPScaleOutDatabaseInconsistency(SPScaleOutDatabaseServiceApplicationBase.ConvertFromSubRangeModeToInconsistency(dataRange.UpperSubRangeMode), SPScaleoutDatabaseInconsistencyLocation.Upper, spscaleOutDatabase, spscaleOutDatabaseDataRange, null, null, dataRange.UpperSubRangePoint, dataRange.RangeEnd));
						}
						dataRange.TrimStaleSubRanges();
						int num = SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeStart, dataRange.RangeEnd);
						if (num > 0)
						{
							ULS.SendTraceTag(890565U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unexpected backwards range detected in database with id {0}.", new object[] { spscaleOutDatabase.Id }));
						}
						else
						{
							list2.Add(dataRange);
							dictionary.Add(dataRange, spscaleOutDatabase);
						}
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(890566U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[] { spscaleOutDatabase.Id, ex.Message }));
					throw new SPException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseConnectionError", new object[0]), new object[] { spscaleOutDatabase.Name, spscaleOutDatabase.NormalizedDataSource }), ex);
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(930457U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[] { spscaleOutDatabase.Id, ex2.Message }));
					throw new SPException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "ScaleOutDatabaseConnectionError", new object[0]), new object[] { spscaleOutDatabase.Name, spscaleOutDatabase.NormalizedDataSource }), ex2);
				}
			}
			List<SPScaleOutDatabaseInconsistency> list3 = new List<SPScaleOutDatabaseInconsistency>();
			list3.AddRange(SPScaleOutDatabaseServiceApplicationBase.GetScaleOutDatabaseInconsistencies(list2, dictionary, dictionary2));
			list3.AddRange(list);
			return list3;
		}

		// Token: 0x060182A5 RID: 98981 RVA: 0x0091FFF8 File Offset: 0x0091E1F8
		internal SPScaleOutDatabase AddDatabase(SPDatabaseParameters parameters)
		{
			return this.AddDatabase(parameters, false);
		}

		// Token: 0x060182A6 RID: 98982 RVA: 0x00920004 File Offset: 0x0091E204
		internal SPScaleOutDatabase AddDatabase(SPDatabaseParameters parameters, bool deferUpgradeActions)
		{
			this.m_deferUpgradeActions = deferUpgradeActions;
			SPScaleOutDatabase spscaleOutDatabase = this.CreateAndProvisionDatabase(parameters);
			SPScaleOutDatabaseDataRange dataRange = spscaleOutDatabase.GetDataRange();
			if (dataRange != null)
			{
				foreach (SPScaleOutDatabase spscaleOutDatabase2 in this.GetScaleOutDatabases())
				{
					SPScaleOutDatabaseDataRange dataRange2 = spscaleOutDatabase2.GetDataRange();
					if (dataRange2 != null && dataRange2.ScaleOutDatabaseId == dataRange.ScaleOutDatabaseId)
					{
						spscaleOutDatabase.RenewScaleOutDatabaseId();
						break;
					}
				}
			}
			this.AttachDatabase(spscaleOutDatabase);
			return spscaleOutDatabase;
		}

		// Token: 0x060182A7 RID: 98983
		internal abstract void AttachDatabase(SPScaleOutDatabase database);

		// Token: 0x060182A8 RID: 98984
		internal abstract SPScaleOutDatabase CreateAndProvisionDatabase(SPDatabaseParameters parameters);

		// Token: 0x060182A9 RID: 98985 RVA: 0x00920098 File Offset: 0x0091E298
		internal void RemoveDatabase(SPScaleOutDatabase database, bool deleteData)
		{
			this.DetachDatabase(database);
			if (deleteData)
			{
				database.Unprovision();
			}
			database.Delete();
		}

		// Token: 0x060182AA RID: 98986
		internal abstract void DetachDatabase(SPScaleOutDatabase database);

		// Token: 0x060182AB RID: 98987
		internal abstract IList<SPScaleOutDatabase> GetScaleOutDatabases();

		// Token: 0x060182AC RID: 98988 RVA: 0x009200B0 File Offset: 0x0091E2B0
		internal virtual SPScaleOutDatabaseSqlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x060182AD RID: 98989 RVA: 0x009200B3 File Offset: 0x0091E2B3
		internal virtual SqlPartitionKey GetTenantRangeSqlPartitionKey(Guid tenantId)
		{
			return null;
		}

		// Token: 0x060182AE RID: 98990 RVA: 0x009200B6 File Offset: 0x0091E2B6
		internal virtual int GetTenantPartitionDeleteChunkSize()
		{
			return -1;
		}

		// Token: 0x060182AF RID: 98991 RVA: 0x009200B9 File Offset: 0x0091E2B9
		internal virtual int GetTenantIdByteOffsetInPartitionKey()
		{
			return -1;
		}

		// Token: 0x060182B0 RID: 98992 RVA: 0x009200BC File Offset: 0x0091E2BC
		internal virtual Guid TransformTenantId(Guid tenantId)
		{
			return tenantId;
		}

		// Token: 0x060182B1 RID: 98993 RVA: 0x009200C0 File Offset: 0x0091E2C0
		private static List<SPScaleOutDataRange> ResolveOverlaps(Dictionary<SPScaleOutDataRange, SPScaleOutDatabaseConnectionInformation> rangeConnectionInformationPairs, List<SPScaleOutDataRange> ranges)
		{
			ranges.Sort(new Comparison<SPScaleOutDataRange>(SPScaleOutDatabaseServiceApplicationBase.CompareDatabaseRange));
			List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
			int num = 0;
			foreach (SPScaleOutDataRange spscaleOutDataRange in ranges)
			{
				SPScaleOutDataRange spscaleOutDataRange2 = spscaleOutDataRange;
				for (int i = num + 1; i < ranges.Count; i++)
				{
					SPScaleOutDataRange spscaleOutDataRange3 = ranges[i];
					if (SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDataRange2.RangeEnd, spscaleOutDataRange3.RangeStart) <= 0)
					{
						break;
					}
					int num2 = SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDataRange2.RangeEnd, spscaleOutDataRange3.RangeEnd);
					if (num2 > 0)
					{
						SPScaleOutDataRange spscaleOutDataRange4 = spscaleOutDataRange2.TrimInnerSubRange(spscaleOutDataRange3.RangeStart, spscaleOutDataRange3.RangeEnd);
						rangeConnectionInformationPairs.Add(spscaleOutDataRange4, rangeConnectionInformationPairs[spscaleOutDataRange2]);
						list.Add(spscaleOutDataRange2);
						spscaleOutDataRange2 = spscaleOutDataRange4;
					}
					else
					{
						int num3 = SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDataRange2.RangeStart, spscaleOutDataRange3.RangeStart);
						if (!SPScaleOutDatabaseServiceApplicationBase.IsReadOnlyOverlapNoInterference(ranges, spscaleOutDataRange2, i, spscaleOutDataRange3, num3, num2))
						{
							SPScaleOutDataRange spscaleOutDataRange4 = new SPScaleOutDataRange(spscaleOutDataRange2.RangeEnd, spscaleOutDataRange2.RangeEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite);
							if (num3 < 0)
							{
								spscaleOutDataRange2.TrimSubRange(spscaleOutDataRange3.RangeStart, true);
								list.Add(spscaleOutDataRange2);
							}
							spscaleOutDataRange2 = spscaleOutDataRange4;
						}
					}
					spscaleOutDataRange3.TrimSubRange(spscaleOutDataRange2.RangeEnd, false);
				}
				if (SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDataRange2.RangeStart, spscaleOutDataRange2.RangeEnd) != 0)
				{
					list.Add(spscaleOutDataRange2);
				}
				num++;
			}
			return list;
		}

		// Token: 0x060182B2 RID: 98994 RVA: 0x0092024C File Offset: 0x0091E44C
		private static bool IsReadOnlyOverlapNoInterference(List<SPScaleOutDataRange> ranges, SPScaleOutDataRange currentRange, int index, SPScaleOutDataRange comparedRange, int rangeStartsComparison, int rangeEndsComparison)
		{
			return ((rangeStartsComparison == 0 && rangeEndsComparison == 0 && SPScaleOutDatabaseServiceApplicationBase.DoRangesOverlapAsReadOnly(currentRange, comparedRange, true)) || SPScaleOutDatabaseServiceApplicationBase.DoRangesOverlapAsReadOnly(currentRange, comparedRange, false)) && !SPScaleOutDatabaseServiceApplicationBase.DoesRangeOverlapAtIndex(ranges, index + 1, currentRange);
		}

		// Token: 0x060182B3 RID: 98995 RVA: 0x00920279 File Offset: 0x0091E479
		private static bool DoesRangeOverlapAtIndex(List<SPScaleOutDataRange> ranges, int index, SPScaleOutDataRange range)
		{
			return ranges.Count > index && SPScaleOutDatabaseMap.CompareCompositeKey(range.RangeEnd, ranges[index].RangeStart) > 0;
		}

		// Token: 0x060182B4 RID: 98996 RVA: 0x009202A0 File Offset: 0x0091E4A0
		private static bool DoRangesOverlapAsReadOnly(SPScaleOutDataRange range1, SPScaleOutDataRange range2, bool range1IsUpper)
		{
			bool flag;
			if (range1IsUpper)
			{
				flag = range1.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && range2.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && SPScaleOutDatabaseMap.CompareCompositeKey(range1.LowerSubRangePoint, range2.RangeEnd) == 0 && SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.UpperSubRangePoint) == 0;
			}
			else
			{
				flag = range2.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && range1.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && SPScaleOutDatabaseMap.CompareCompositeKey(range2.LowerSubRangePoint, range1.RangeEnd) == 0 && SPScaleOutDatabaseMap.CompareCompositeKey(range2.RangeStart, range1.UpperSubRangePoint) == 0;
			}
			return flag;
		}

		// Token: 0x060182B5 RID: 98997 RVA: 0x00920330 File Offset: 0x0091E530
		private static int CompareDatabaseRange(SPScaleOutDataRange range1, SPScaleOutDataRange range2)
		{
			int num = SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.RangeStart);
			if (num == 0)
			{
				num = SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeEnd, range2.RangeEnd);
			}
			return num;
		}

		// Token: 0x060182B6 RID: 98998 RVA: 0x00920368 File Offset: 0x0091E568
		private static SPScaleoutDatabaseInconsistencyType ConvertFromSubRangeModeToInconsistency(SPScaleOutDatabaseSubRangeMode subRangeMode)
		{
			SPScaleoutDatabaseInconsistencyType spscaleoutDatabaseInconsistencyType = SPScaleoutDatabaseInconsistencyType.ReadOnlySubRange;
			switch (subRangeMode)
			{
			case SPScaleOutDatabaseSubRangeMode.ReadOnly:
				spscaleoutDatabaseInconsistencyType = SPScaleoutDatabaseInconsistencyType.ReadOnlySubRange;
				break;
			case SPScaleOutDatabaseSubRangeMode.Changing:
				spscaleoutDatabaseInconsistencyType = SPScaleoutDatabaseInconsistencyType.ChangingSubRange;
				break;
			case SPScaleOutDatabaseSubRangeMode.Deleted:
				spscaleoutDatabaseInconsistencyType = SPScaleoutDatabaseInconsistencyType.DeletedSubRange;
				break;
			}
			return spscaleoutDatabaseInconsistencyType;
		}

		// Token: 0x060182B7 RID: 98999 RVA: 0x0092039C File Offset: 0x0091E59C
		private static IEnumerable<SPScaleOutDatabaseInconsistency> GetScaleOutDatabaseInconsistencies(List<SPScaleOutDatabaseDataRange> ranges, Dictionary<SPScaleOutDatabaseDataRange, SPDatabase> rangeToDatabaseMapping, Dictionary<SPScaleOutDatabaseDataRange, SPScaleOutDatabaseDataRange> untrimmedRanges)
		{
			List<SPScaleOutDatabaseInconsistency> list = new List<SPScaleOutDatabaseInconsistency>();
			ranges.Sort(new Comparison<SPScaleOutDatabaseDataRange>(SPScaleOutDatabaseServiceApplicationBase.CompareDatabaseRange));
			SPScaleOutDatabaseDataRange spscaleOutDatabaseDataRange = null;
			int num = 0;
			byte[] array = new byte[0];
			foreach (SPScaleOutDatabaseDataRange spscaleOutDatabaseDataRange2 in ranges)
			{
				SPScaleOutDatabaseDataRange spscaleOutDatabaseDataRange3 = spscaleOutDatabaseDataRange2;
				if (SPScaleOutDatabaseMap.CompareCompositeKey(array, spscaleOutDatabaseDataRange3.RangeStart) < 0)
				{
					list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Gap, SPScaleoutDatabaseInconsistencyLocation.Undefined, (spscaleOutDatabaseDataRange == null) ? null : rangeToDatabaseMapping[spscaleOutDatabaseDataRange], (spscaleOutDatabaseDataRange == null) ? null : untrimmedRanges[spscaleOutDatabaseDataRange], rangeToDatabaseMapping[spscaleOutDatabaseDataRange3], untrimmedRanges[spscaleOutDatabaseDataRange3], array, spscaleOutDatabaseDataRange3.RangeStart));
				}
				int num2 = SPScaleOutDatabaseMap.CompareCompositeKey(array, spscaleOutDatabaseDataRange3.RangeEnd);
				if (num2 < 0)
				{
					array = spscaleOutDatabaseDataRange3.RangeEnd;
					spscaleOutDatabaseDataRange = spscaleOutDatabaseDataRange3;
				}
				for (int i = num + 1; i < ranges.Count; i++)
				{
					SPScaleOutDatabaseDataRange spscaleOutDatabaseDataRange4 = ranges[i];
					if (SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDatabaseDataRange3.RangeEnd, spscaleOutDatabaseDataRange4.RangeStart) <= 0)
					{
						break;
					}
					int num3 = SPScaleOutDatabaseMap.CompareCompositeKey(spscaleOutDatabaseDataRange3.RangeEnd, spscaleOutDatabaseDataRange4.RangeEnd);
					if (num3 > 0)
					{
						list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Overlap, SPScaleoutDatabaseInconsistencyLocation.Undefined, rangeToDatabaseMapping[spscaleOutDatabaseDataRange3], untrimmedRanges[spscaleOutDatabaseDataRange3], rangeToDatabaseMapping[spscaleOutDatabaseDataRange4], untrimmedRanges[spscaleOutDatabaseDataRange4], spscaleOutDatabaseDataRange4.RangeStart, spscaleOutDatabaseDataRange4.RangeEnd));
					}
					else
					{
						list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Overlap, SPScaleoutDatabaseInconsistencyLocation.Upper, rangeToDatabaseMapping[spscaleOutDatabaseDataRange3], untrimmedRanges[spscaleOutDatabaseDataRange3], rangeToDatabaseMapping[spscaleOutDatabaseDataRange4], untrimmedRanges[spscaleOutDatabaseDataRange4], spscaleOutDatabaseDataRange4.RangeStart, spscaleOutDatabaseDataRange3.RangeEnd));
					}
				}
				num++;
			}
			if (array != null)
			{
				list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Gap, SPScaleoutDatabaseInconsistencyLocation.Undefined, (spscaleOutDatabaseDataRange == null) ? null : rangeToDatabaseMapping[spscaleOutDatabaseDataRange], (spscaleOutDatabaseDataRange == null) ? null : untrimmedRanges[spscaleOutDatabaseDataRange], null, null, array, null));
			}
			return list;
		}

		// Token: 0x0400F5B6 RID: 62902
		private bool m_deferUpgradeActions;
	}
}
