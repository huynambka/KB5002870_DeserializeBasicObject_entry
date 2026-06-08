using System;
using System.Globalization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public struct SharepointSetting
{
	public OfficeServiceType ServiceType;

	public object Value;

	public Type Type;

	public string Description;

	public bool IsSettable;

	public SharepointSetting(OfficeServiceType serviceType, object value, Type type, string description, string isSettableValue)
	{
		ServiceType = serviceType;
		Value = ((IConvertible)value).ToType(type, CultureInfo.InvariantCulture);
		Type = type;
		Description = description;
		IsSettable = bool.Parse(isSettableValue);
	}
}
