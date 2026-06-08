using System;
using System.Globalization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ConversionServices.Local;

internal struct SharepointSetting
{
	internal OfficeServiceType ServiceType;

	internal object Value;

	internal Type Type;

	internal string Description;

	internal bool IsSettable;

	internal SharepointSetting(OfficeServiceType serviceType, object value, Type type, string description, string isSettableValue)
	{
		ServiceType = serviceType;
		Value = ((IConvertible)value).ToType(type, CultureInfo.InvariantCulture);
		Type = type;
		Description = description;
		IsSettable = bool.Parse(isSettableValue);
	}
}
