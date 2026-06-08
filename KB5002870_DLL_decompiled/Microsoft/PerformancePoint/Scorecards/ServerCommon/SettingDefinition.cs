using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public class SettingDefinition
{
	private readonly string key;

	private readonly SettingType type;

	private readonly string defaultValue;

	private readonly string minimumValue;

	private readonly string maximumValue;

	private readonly int? maximumChars;

	private readonly string invalidChars;

	public string Key => key;

	public SettingType Type => type;

	public string DefaultValue => defaultValue;

	public string MinimumValue => minimumValue;

	public string MaximumValue => maximumValue;

	public int? MaximumChars => maximumChars;

	public string InvalidChars => invalidChars;

	public SettingDefinition(string key, SettingType type, string defaultValue)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.key = key;
		this.type = type;
		this.defaultValue = defaultValue;
	}

	public SettingDefinition(string key, SettingType type, string defaultValue, string invalidChars, int maximumChars)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.key = key;
		this.type = type;
		this.defaultValue = defaultValue;
		this.invalidChars = invalidChars;
		this.maximumChars = maximumChars;
	}

	public SettingDefinition(string key, SettingType type, int defaultValue, int minimumValue, int maximumValue)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.key = key;
		this.type = type;
		this.defaultValue = defaultValue.ToString(CultureInfo.InvariantCulture);
		this.minimumValue = minimumValue.ToString(CultureInfo.InvariantCulture);
		this.maximumValue = maximumValue.ToString(CultureInfo.InvariantCulture);
	}

	public SettingDefinition(string key, SettingType type, bool defaultValue)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		this.key = key;
		this.type = type;
		this.defaultValue = defaultValue.ToString(CultureInfo.InvariantCulture);
	}
}
