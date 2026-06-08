using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Util.Tags;

namespace Microsoft.Office.Server.Search.Analytics;

internal class TagSignalValidator : ISignalValidator
{
	public void ValidateSignal(AnalyticsSignal signal)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		if (signal.Action.ActionType == TagUtils.TagSignalAction)
		{
			TagSignalProperties val2 = default(TagSignalProperties);
			SignalValidationStatus val = TagUtils.TryParseTagSignal(signal.Action.ActionType, (IDictionary<string, string>)signal.Action.Properties, (IDictionary<string, string>)signal.Item.Properties, ref val2);
			if ((int)val.Status == 1)
			{
				throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1739), new object[1] { val.ParameterName }));
			}
			if ((int)val.Status == 2)
			{
				throw new AnalyticsSignalArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)1741), new object[2] { val.ParameterName, val.ValidValues }));
			}
			return;
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "TagSignalValidator: Validator is invoked for incorrect signal type: {0}, expected: {1}", new object[2]
		{
			signal.Action.ActionType,
			TagUtils.TagSignalAction
		}), "signal");
	}
}
