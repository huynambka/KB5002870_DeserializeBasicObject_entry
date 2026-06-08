using System;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Vroom.Helpers;

internal interface IFeatureHelper
{
	T ChooseUsingKillSwitch<T>(Guid id, string lastModifiedDate, string label, T notKilled, T killed);

	T ChooseUsingKillSwitch<T>(Guid id, string lastModifiedDate, string label, Func<T> notKilled, Func<T> killed);

	bool IsEnabled(ExpFeatureId id);

	bool IsKilled(Guid id, string lastModifiedDate, string label);
}
