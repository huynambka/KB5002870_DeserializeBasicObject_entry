using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPScaleOutDatabaseServiceApplicationBase : SPIisWebServiceApplication
{
	private bool m_deferUpgradeActions;

	protected bool DeferUpgradeActions => m_deferUpgradeActions;

	internal SPScaleOutDatabaseServiceApplicationBase()
	{
	}

	internal SPScaleOutDatabaseServiceApplicationBase(string name, SPIisWebService service, SPIisWebServiceApplicationPool applicationPool)
		: base(name, service, applicationPool)
	{
	}

	internal abstract ISPScaleOutDatabaseMapProvider GetMapProvider();

	internal IList<SPScaleOutDatabaseMapEntry> GetServiceApplicationScaleOutDatabaseMap()
	{
		List<SPScaleOutDatabaseMapEntry> list = new List<SPScaleOutDatabaseMapEntry>();
		Dictionary<SPScaleOutDataRange, SPScaleOutDatabaseConnectionInformation> dictionary = new Dictionary<SPScaleOutDataRange, SPScaleOutDatabaseConnectionInformation>();
		List<SPScaleOutDataRange> list2 = new List<SPScaleOutDataRange>();
		foreach (SPScaleOutDatabase scaleOutDatabase in GetScaleOutDatabases())
		{
			try
			{
				SPScaleOutDataRange dataRange = scaleOutDatabase.GetDataRange();
				if (dataRange == null)
				{
					continue;
				}
				ULS.SendTraceTag(1348633u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "The following range is retrieved for database {0} while constructing the database map: {1}.", new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Name,
					dataRange.ToLogString()
				}));
				dataRange.TrimStaleSubRanges();
				int num = SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeStart, dataRange.RangeEnd);
				if (num >= 0)
				{
					if (num > 0)
					{
						ULS.SendTraceTag(890564u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unexpected backwards range detected in database with id {0}.", new object[1] { ((SPPersistedObject)scaleOutDatabase).Id }));
					}
				}
				else
				{
					SPScaleOutDatabaseConnectionInformation value = new SPScaleOutDatabaseConnectionInformation(((SPDatabase)scaleOutDatabase).DatabaseConnectionString, ((SPDatabase)scaleOutDatabase).IsSqlAzure);
					list2.Add(dataRange);
					dictionary.Add(dataRange, value);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(295370u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Id,
					ex.Message
				}));
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(930456u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Id,
					ex2.Message
				}));
			}
		}
		List<SPScaleOutDataRange> list3 = ResolveOverlaps(dictionary, list2);
		foreach (SPScaleOutDataRange item2 in list3)
		{
			SPScaleOutDatabaseConnectionInformation databaseConnectionInformation = dictionary[item2];
			SPScaleOutDatabaseMapEntry item = new SPScaleOutDatabaseMapEntry(((SPPersistedObject)this).Id, item2.RangeStart, item2.RangeEnd, databaseConnectionInformation);
			list.Add(item);
		}
		return list.ToArray();
	}

	internal IEnumerable<SPScaleOutDatabaseInconsistency> GetScaleOutDatabaseInconsistencies()
	{
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		List<SPScaleOutDatabaseInconsistency> list = new List<SPScaleOutDatabaseInconsistency>();
		List<SPScaleOutDatabaseDataRange> list2 = new List<SPScaleOutDatabaseDataRange>();
		Dictionary<SPScaleOutDatabaseDataRange, SPDatabase> dictionary = new Dictionary<SPScaleOutDatabaseDataRange, SPDatabase>();
		Dictionary<SPScaleOutDatabaseDataRange, SPScaleOutDatabaseDataRange> dictionary2 = new Dictionary<SPScaleOutDatabaseDataRange, SPScaleOutDatabaseDataRange>();
		foreach (SPScaleOutDatabase scaleOutDatabase in GetScaleOutDatabases())
		{
			try
			{
				SPScaleOutDatabaseDataRange dataRange = scaleOutDatabase.GetDataRange();
				if (dataRange != null)
				{
					SPScaleOutDatabaseDataRange sPScaleOutDatabaseDataRange = dataRange.Clone();
					dictionary2.Add(dataRange, sPScaleOutDatabaseDataRange);
					if (dataRange.LowerSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite)
					{
						list.Add(new SPScaleOutDatabaseInconsistency(ConvertFromSubRangeModeToInconsistency(dataRange.LowerSubRangeMode), SPScaleoutDatabaseInconsistencyLocation.Lower, (SPDatabase)(object)scaleOutDatabase, sPScaleOutDatabaseDataRange, null, null, dataRange.RangeStart, dataRange.LowerSubRangePoint));
					}
					if (dataRange.UpperSubRangeMode != SPScaleOutDatabaseSubRangeMode.ReadWrite)
					{
						list.Add(new SPScaleOutDatabaseInconsistency(ConvertFromSubRangeModeToInconsistency(dataRange.UpperSubRangeMode), SPScaleoutDatabaseInconsistencyLocation.Upper, (SPDatabase)(object)scaleOutDatabase, sPScaleOutDatabaseDataRange, null, null, dataRange.UpperSubRangePoint, dataRange.RangeEnd));
					}
					dataRange.TrimStaleSubRanges();
					int num = SPScaleOutDatabaseMap.CompareCompositeKey(dataRange.RangeStart, dataRange.RangeEnd);
					if (num > 0)
					{
						ULS.SendTraceTag(890565u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unexpected backwards range detected in database with id {0}.", new object[1] { ((SPPersistedObject)scaleOutDatabase).Id }));
					}
					else
					{
						list2.Add(dataRange);
						dictionary.Add(dataRange, (SPDatabase)(object)scaleOutDatabase);
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(890566u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Id,
					ex.Message
				}));
				throw new SPException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("ScaleOutDatabaseConnectionError"), new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Name,
					((SPDatabase)scaleOutDatabase).NormalizedDataSource
				}), (Exception)ex);
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(930457u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The range mappings cannot be retrieved from the scale out database with id {0}. Details: {1}", new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Id,
					ex2.Message
				}));
				throw new SPException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("ScaleOutDatabaseConnectionError"), new object[2]
				{
					((SPPersistedObject)scaleOutDatabase).Name,
					((SPDatabase)scaleOutDatabase).NormalizedDataSource
				}), (Exception)ex2);
			}
		}
		List<SPScaleOutDatabaseInconsistency> list3 = new List<SPScaleOutDatabaseInconsistency>();
		list3.AddRange(GetScaleOutDatabaseInconsistencies(list2, dictionary, dictionary2));
		list3.AddRange(list);
		return list3;
	}

	internal SPScaleOutDatabase AddDatabase(SPDatabaseParameters parameters)
	{
		return AddDatabase(parameters, deferUpgradeActions: false);
	}

	internal SPScaleOutDatabase AddDatabase(SPDatabaseParameters parameters, bool deferUpgradeActions)
	{
		m_deferUpgradeActions = deferUpgradeActions;
		SPScaleOutDatabase sPScaleOutDatabase = CreateAndProvisionDatabase(parameters);
		SPScaleOutDatabaseDataRange dataRange = sPScaleOutDatabase.GetDataRange();
		if (dataRange != null)
		{
			foreach (SPScaleOutDatabase scaleOutDatabase in GetScaleOutDatabases())
			{
				SPScaleOutDatabaseDataRange dataRange2 = scaleOutDatabase.GetDataRange();
				if (dataRange2 != null && dataRange2.ScaleOutDatabaseId == dataRange.ScaleOutDatabaseId)
				{
					sPScaleOutDatabase.RenewScaleOutDatabaseId();
					break;
				}
			}
		}
		AttachDatabase(sPScaleOutDatabase);
		return sPScaleOutDatabase;
	}

	internal abstract void AttachDatabase(SPScaleOutDatabase database);

	internal abstract SPScaleOutDatabase CreateAndProvisionDatabase(SPDatabaseParameters parameters);

	internal void RemoveDatabase(SPScaleOutDatabase database, bool deleteData)
	{
		DetachDatabase(database);
		if (deleteData)
		{
			((SPPersistedObject)database).Unprovision();
		}
		((SPPersistedObject)database).Delete();
	}

	internal abstract void DetachDatabase(SPScaleOutDatabase database);

	internal abstract IList<SPScaleOutDatabase> GetScaleOutDatabases();

	internal virtual SPScaleOutDatabaseSqlSchema GetSchema()
	{
		return null;
	}

	internal virtual SqlPartitionKey GetTenantRangeSqlPartitionKey(Guid tenantId)
	{
		return null;
	}

	internal virtual int GetTenantPartitionDeleteChunkSize()
	{
		return -1;
	}

	internal virtual int GetTenantIdByteOffsetInPartitionKey()
	{
		return -1;
	}

	internal virtual Guid TransformTenantId(Guid tenantId)
	{
		return tenantId;
	}

	private static List<SPScaleOutDataRange> ResolveOverlaps(Dictionary<SPScaleOutDataRange, SPScaleOutDatabaseConnectionInformation> rangeConnectionInformationPairs, List<SPScaleOutDataRange> ranges)
	{
		ranges.Sort(CompareDatabaseRange);
		List<SPScaleOutDataRange> list = new List<SPScaleOutDataRange>();
		SPScaleOutDataRange sPScaleOutDataRange = null;
		int num = 0;
		checked
		{
			foreach (SPScaleOutDataRange range in ranges)
			{
				sPScaleOutDataRange = range;
				for (int i = num + 1; i < ranges.Count; i++)
				{
					SPScaleOutDataRange sPScaleOutDataRange2 = ranges[i];
					if (SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDataRange.RangeEnd, sPScaleOutDataRange2.RangeStart) <= 0)
					{
						break;
					}
					SPScaleOutDataRange sPScaleOutDataRange3 = null;
					int num2 = SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDataRange.RangeEnd, sPScaleOutDataRange2.RangeEnd);
					if (num2 > 0)
					{
						sPScaleOutDataRange3 = sPScaleOutDataRange.TrimInnerSubRange(sPScaleOutDataRange2.RangeStart, sPScaleOutDataRange2.RangeEnd);
						rangeConnectionInformationPairs.Add(sPScaleOutDataRange3, rangeConnectionInformationPairs[sPScaleOutDataRange]);
						list.Add(sPScaleOutDataRange);
						sPScaleOutDataRange = sPScaleOutDataRange3;
					}
					else
					{
						int num3 = SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDataRange.RangeStart, sPScaleOutDataRange2.RangeStart);
						if (!IsReadOnlyOverlapNoInterference(ranges, sPScaleOutDataRange, i, sPScaleOutDataRange2, num3, num2))
						{
							sPScaleOutDataRange3 = new SPScaleOutDataRange(sPScaleOutDataRange.RangeEnd, sPScaleOutDataRange.RangeEnd, null, SPScaleOutDatabaseSubRangeMode.ReadWrite, null, SPScaleOutDatabaseSubRangeMode.ReadWrite);
							if (num3 < 0)
							{
								sPScaleOutDataRange.TrimSubRange(sPScaleOutDataRange2.RangeStart, upper: true);
								list.Add(sPScaleOutDataRange);
							}
							sPScaleOutDataRange = sPScaleOutDataRange3;
						}
					}
					sPScaleOutDataRange2.TrimSubRange(sPScaleOutDataRange.RangeEnd, upper: false);
				}
				if (SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDataRange.RangeStart, sPScaleOutDataRange.RangeEnd) != 0)
				{
					list.Add(sPScaleOutDataRange);
				}
				num++;
			}
			return list;
		}
	}

	private static bool IsReadOnlyOverlapNoInterference(List<SPScaleOutDataRange> ranges, SPScaleOutDataRange currentRange, int index, SPScaleOutDataRange comparedRange, int rangeStartsComparison, int rangeEndsComparison)
	{
		if ((rangeStartsComparison == 0 && rangeEndsComparison == 0 && DoRangesOverlapAsReadOnly(currentRange, comparedRange, range1IsUpper: true)) || DoRangesOverlapAsReadOnly(currentRange, comparedRange, range1IsUpper: false))
		{
			return !DoesRangeOverlapAtIndex(ranges, checked(index + 1), currentRange);
		}
		return false;
	}

	private static bool DoesRangeOverlapAtIndex(List<SPScaleOutDataRange> ranges, int index, SPScaleOutDataRange range)
	{
		if (ranges.Count > index)
		{
			return SPScaleOutDatabaseMap.CompareCompositeKey(range.RangeEnd, ranges[index].RangeStart) > 0;
		}
		return false;
	}

	private static bool DoRangesOverlapAsReadOnly(SPScaleOutDataRange range1, SPScaleOutDataRange range2, bool range1IsUpper)
	{
		bool flag = false;
		if (range1IsUpper)
		{
			return range1.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && range2.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && SPScaleOutDatabaseMap.CompareCompositeKey(range1.LowerSubRangePoint, range2.RangeEnd) == 0 && SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.UpperSubRangePoint) == 0;
		}
		return range2.LowerSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && range1.UpperSubRangeMode == SPScaleOutDatabaseSubRangeMode.ReadOnly && SPScaleOutDatabaseMap.CompareCompositeKey(range2.LowerSubRangePoint, range1.RangeEnd) == 0 && SPScaleOutDatabaseMap.CompareCompositeKey(range2.RangeStart, range1.UpperSubRangePoint) == 0;
	}

	private static int CompareDatabaseRange(SPScaleOutDataRange range1, SPScaleOutDataRange range2)
	{
		int num = SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeStart, range2.RangeStart);
		if (num == 0)
		{
			num = SPScaleOutDatabaseMap.CompareCompositeKey(range1.RangeEnd, range2.RangeEnd);
		}
		return num;
	}

	private static SPScaleoutDatabaseInconsistencyType ConvertFromSubRangeModeToInconsistency(SPScaleOutDatabaseSubRangeMode subRangeMode)
	{
		SPScaleoutDatabaseInconsistencyType result = SPScaleoutDatabaseInconsistencyType.ReadOnlySubRange;
		switch (subRangeMode)
		{
		case SPScaleOutDatabaseSubRangeMode.ReadOnly:
			result = SPScaleoutDatabaseInconsistencyType.ReadOnlySubRange;
			break;
		case SPScaleOutDatabaseSubRangeMode.Changing:
			result = SPScaleoutDatabaseInconsistencyType.ChangingSubRange;
			break;
		case SPScaleOutDatabaseSubRangeMode.Deleted:
			result = SPScaleoutDatabaseInconsistencyType.DeletedSubRange;
			break;
		}
		return result;
	}

	private static IEnumerable<SPScaleOutDatabaseInconsistency> GetScaleOutDatabaseInconsistencies(List<SPScaleOutDatabaseDataRange> ranges, Dictionary<SPScaleOutDatabaseDataRange, SPDatabase> rangeToDatabaseMapping, Dictionary<SPScaleOutDatabaseDataRange, SPScaleOutDatabaseDataRange> untrimmedRanges)
	{
		List<SPScaleOutDatabaseInconsistency> list = new List<SPScaleOutDatabaseInconsistency>();
		ranges.Sort(CompareDatabaseRange);
		SPScaleOutDatabaseDataRange sPScaleOutDatabaseDataRange = null;
		SPScaleOutDatabaseDataRange sPScaleOutDatabaseDataRange2 = null;
		int num = 0;
		byte[] array = new byte[0];
		checked
		{
			foreach (SPScaleOutDatabaseDataRange range in ranges)
			{
				sPScaleOutDatabaseDataRange = range;
				if (SPScaleOutDatabaseMap.CompareCompositeKey(array, sPScaleOutDatabaseDataRange.RangeStart) < 0)
				{
					list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Gap, SPScaleoutDatabaseInconsistencyLocation.Undefined, (sPScaleOutDatabaseDataRange2 == null) ? null : rangeToDatabaseMapping[sPScaleOutDatabaseDataRange2], (sPScaleOutDatabaseDataRange2 == null) ? null : untrimmedRanges[sPScaleOutDatabaseDataRange2], rangeToDatabaseMapping[sPScaleOutDatabaseDataRange], untrimmedRanges[sPScaleOutDatabaseDataRange], array, sPScaleOutDatabaseDataRange.RangeStart));
				}
				int num2 = SPScaleOutDatabaseMap.CompareCompositeKey(array, sPScaleOutDatabaseDataRange.RangeEnd);
				if (num2 < 0)
				{
					array = sPScaleOutDatabaseDataRange.RangeEnd;
					sPScaleOutDatabaseDataRange2 = sPScaleOutDatabaseDataRange;
				}
				for (int i = num + 1; i < ranges.Count; i++)
				{
					SPScaleOutDatabaseDataRange sPScaleOutDatabaseDataRange3 = ranges[i];
					if (SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDatabaseDataRange.RangeEnd, sPScaleOutDatabaseDataRange3.RangeStart) <= 0)
					{
						break;
					}
					int num3 = SPScaleOutDatabaseMap.CompareCompositeKey(sPScaleOutDatabaseDataRange.RangeEnd, sPScaleOutDatabaseDataRange3.RangeEnd);
					if (num3 > 0)
					{
						list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Overlap, SPScaleoutDatabaseInconsistencyLocation.Undefined, rangeToDatabaseMapping[sPScaleOutDatabaseDataRange], untrimmedRanges[sPScaleOutDatabaseDataRange], rangeToDatabaseMapping[sPScaleOutDatabaseDataRange3], untrimmedRanges[sPScaleOutDatabaseDataRange3], sPScaleOutDatabaseDataRange3.RangeStart, sPScaleOutDatabaseDataRange3.RangeEnd));
					}
					else
					{
						list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Overlap, SPScaleoutDatabaseInconsistencyLocation.Upper, rangeToDatabaseMapping[sPScaleOutDatabaseDataRange], untrimmedRanges[sPScaleOutDatabaseDataRange], rangeToDatabaseMapping[sPScaleOutDatabaseDataRange3], untrimmedRanges[sPScaleOutDatabaseDataRange3], sPScaleOutDatabaseDataRange3.RangeStart, sPScaleOutDatabaseDataRange.RangeEnd));
					}
				}
				num++;
			}
			if (array != null)
			{
				list.Add(new SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType.Gap, SPScaleoutDatabaseInconsistencyLocation.Undefined, (sPScaleOutDatabaseDataRange2 == null) ? null : rangeToDatabaseMapping[sPScaleOutDatabaseDataRange2], (sPScaleOutDatabaseDataRange2 == null) ? null : untrimmedRanges[sPScaleOutDatabaseDataRange2], null, null, array, null));
			}
			return list;
		}
	}
}
