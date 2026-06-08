namespace Microsoft.Office.Web.Common;

public class PerfMeasurementFactory : IPerfMeasurementFactory
{
	public IPerfMeasurement Create(PerfMeasurementId id, string rootOperation = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected I4, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Invalid comparison between Unknown and I4
		switch ((int)id)
		{
		default:
			if ((int)id != 112)
			{
				if ((int)id != 141)
				{
					break;
				}
				goto case 0;
			}
			return new PerfMeasurementWithThreshold(id, "PerfLoggingThresholdDocumentSessionServiceExecuteUpdateRequest", 100L, isSuccessfulDefault: true, rootOperation);
		case 0:
		case 3:
		case 4:
		case 5:
		case 6:
		case 8:
		case 9:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
			return new AggregatePerfMeasurement(id, isSuccessfulDefault: true, rootOperation);
		case 1:
		case 2:
		case 16:
			return new NestedAggregatePerfMeasurement(id, isSuccessfulDefault: true, rootOperation);
		case 7:
		case 10:
			break;
		}
		return new PerfMeasurement(id, isSuccessfulDefault: true, rootOperation);
	}

	public static PerfMeasurementScoper StartNew(PerfMeasurementId id, bool isSuccessfulDefault = true, string rootOperation = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new PerfMeasurementScoper(new PerfMeasurement(id, isSuccessfulDefault, rootOperation));
	}

	public static PerfMeasurementScoper StartNew(string operation, bool isSuccessfulDefault = true, string rootOperation = null)
	{
		return new PerfMeasurementScoper(new OperationPerfMeasurement(operation, isSuccessfulDefault, rootOperation));
	}

	public static PerfMeasurementScoper StartNewWithThreshold(PerfMeasurementId id, long threshold, bool isSuccessfulDefault = true, string rootOperation = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new PerfMeasurementScoper(new PerfMeasurementWithThreshold(id, threshold, isSuccessfulDefault, rootOperation));
	}

	public static PerfMeasurementScoper StartNewWithThreshold(PerfMeasurementId id, string thresholdSetting, bool isSuccessfulDefault = true, string rootOperation = null)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		long value;
		bool condition = Config.TryGetValue<long>(thresholdSetting, out value);
		Log.ShipAssertTag(7454986u, (LogCategory)393, condition, "No value defined for '{0}' config setting", thresholdSetting);
		return StartNewWithThreshold(id, value, isSuccessfulDefault, rootOperation);
	}

	public static PerfMeasurementScoper StartNewWithThreshold(PerfMeasurementId id, string thresholdSetting, long defaultThreshold, bool isSuccessfulDefault = true, string rootOperation = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		long value = Config.GetValue(thresholdSetting, defaultThreshold);
		return StartNewWithThreshold(id, value, isSuccessfulDefault, rootOperation);
	}
}
