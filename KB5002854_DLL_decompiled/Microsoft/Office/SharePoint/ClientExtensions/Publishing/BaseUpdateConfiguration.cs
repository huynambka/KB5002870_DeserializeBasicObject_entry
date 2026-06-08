using System;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal class BaseUpdateConfiguration
{
	private bool enabled;

	private int maximumAge;

	private IntervalUnit unit;

	public bool Enabled => enabled;

	public int MaximumAge => maximumAge;

	public IntervalUnit Unit => unit;

	public string UnitAsString => Enum.Format(typeof(IntervalUnit), Unit, "g");

	public BaseUpdateConfiguration(bool enabled, int maximumAge, IntervalUnit unit)
	{
		UpdateConfigurationConstructor(enabled, maximumAge, unit);
	}

	private void UpdateConfigurationConstructor(bool enable, int maxAge, IntervalUnit unt)
	{
		if (maxAge < 0)
		{
			throw new ArgumentOutOfRangeException("maxAge");
		}
		enabled = enable;
		maximumAge = maxAge;
		unit = unt;
	}

	public BaseUpdateConfiguration(bool enable, int maxAge, string unt)
	{
		IntervalUnit unt2 = ConvertToEnum(unt);
		UpdateConfigurationConstructor(enable, maxAge, unt2);
	}

	private static IntervalUnit ConvertToEnum(string units)
	{
		if (!Enum.IsDefined(typeof(IntervalUnit), units.ToLowerInvariant()))
		{
			throw new ArgumentOutOfRangeException("units");
		}
		return (IntervalUnit)Enum.Parse(typeof(IntervalUnit), units, ignoreCase: true);
	}
}
