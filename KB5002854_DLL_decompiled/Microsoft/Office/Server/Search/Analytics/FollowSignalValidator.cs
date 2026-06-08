using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Util.Tags;

namespace Microsoft.Office.Server.Search.Analytics;

internal class FollowSignalValidator : ISignalValidator
{
	public void ValidateSignal(AnalyticsSignal signal)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		if (signal.Action.ActionType == TagUtils.FollowSignalAction)
		{
			FollowSignalProperties val2 = default(FollowSignalProperties);
			SignalValidationStatus val = TagUtils.TryParseFollowSignal(signal.Action.ActionType, (IDictionary<string, string>)signal.Action.Properties, ref val2);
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
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "FollowSignalValidator: Validator is invoked for incorrect signal type: {0}, expected: {1}", new object[2]
		{
			signal.Action.ActionType,
			TagUtils.FollowSignalAction
		}), "signal");
	}
}
