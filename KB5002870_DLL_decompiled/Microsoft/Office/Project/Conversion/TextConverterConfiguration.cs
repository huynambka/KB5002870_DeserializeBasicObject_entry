using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Conversion;

[Serializable]
public sealed class TextConverterConfiguration : ISerializable
{
	private string _currencyCode;

	private long? _utcOffsetTicks;

	private static readonly TextConverterConfiguration Defaults = new TextConverterConfiguration();

	private static readonly IEnumerable<Type> _knownSerializationTypes = new Type[8]
	{
		typeof(DateFormatType),
		typeof(DurationFormatType),
		typeof(WorkFormatType),
		typeof(WorkRateFormatType),
		typeof(double),
		typeof(string),
		typeof(bool),
		typeof(int)
	};

	public bool LossOfPrecisionIsError { get; set; }

	public int MinutesPerDay { get; set; }

	public int MinutesPerWeek { get; set; }

	public int DaysPerMonth { get; set; }

	public string CurrencyCode
	{
		get
		{
			return _currencyCode;
		}
		set
		{
			if (_currencyCode != value)
			{
				_currencyCode = value;
				if (this.CurrencyChanged != null)
				{
					this.CurrencyChanged();
				}
			}
		}
	}

	public bool CostMultiplierEnabled { get; set; }

	public WorkFormatType CostRateDefaultFormat { get; set; }

	public bool CostRateMultiplierEnabled { get; set; }

	public bool DateConstrainToProjectRange { get; set; }

	public double DateDefaultStartSecs { get; set; }

	public double DateDefaultFinishSecs { get; set; }

	public DateFormatType DateDefaultFormat { get; set; }

	public bool DateRoundToMinute { get; set; }

	public long UtcOffsetTicks
	{
		get
		{
			if (_utcOffsetTicks.HasValue)
			{
				return _utcOffsetTicks.Value;
			}
			ULS.SendTraceWithCallStackTag(17926346u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Performing a UTC date-time conversion without setting the offset.  Using offset value of 0.");
			return 0L;
		}
		set
		{
			long num = ((value > 0) ? (value + 300000000) : (value - 300000000));
			_utcOffsetTicks = num - num % 600000000;
		}
	}

	public int DurationDecimalDigits { get; set; }

	public DurationFormatType DurationDefaultFormat { get; set; }

	public int NumberDecimalDigits { get; set; }

	public bool PercentValidateRange { get; set; }

	public bool UnitsApplyMultiplierOnParse { get; set; }

	public DurationFormatType UnitsDefaultFormat { get; set; }

	public int UnitsDecimalDigits { get; set; }

	public WorkFormatType WorkDefaultFormat { get; set; }

	public int WorkDecimalDigits { get; set; }

	public WorkRateFormatType WorkRateDefaultFormat { get; set; }

	internal event Action CurrencyChanged;

	public TextConverterConfiguration()
	{
		LossOfPrecisionIsError = false;
		MinutesPerDay = 480;
		MinutesPerWeek = 2400;
		DaysPerMonth = 20;
		_currencyCode = string.Empty;
		CostMultiplierEnabled = true;
		CostRateDefaultFormat = WorkFormatType.Hours;
		CostRateMultiplierEnabled = true;
		DateConstrainToProjectRange = true;
		DateDefaultStartSecs = 28800.0;
		DateDefaultFinishSecs = 61200.0;
		DateDefaultFormat = DateFormatType.ShortDateTime;
		DateRoundToMinute = true;
		DurationDecimalDigits = 2;
		DurationDefaultFormat = DurationFormatType.Days;
		NumberDecimalDigits = 2;
		PercentValidateRange = false;
		UnitsApplyMultiplierOnParse = true;
		UnitsDefaultFormat = DurationFormatType.Percent;
		UnitsDecimalDigits = 2;
		WorkDefaultFormat = WorkFormatType.Hours;
		WorkDecimalDigits = 2;
		WorkRateDefaultFormat = WorkRateFormatType.HoursPerDay;
	}

	public TextConverterConfiguration Clone()
	{
		return (TextConverterConfiguration)MemberwiseClone();
	}

	public string Serialize()
	{
		return PSUtility.SerializeObjectToJson(this, _knownSerializationTypes);
	}

	public void ApplySerialized(string serializedConfig)
	{
		if (string.IsNullOrEmpty(serializedConfig))
		{
			return;
		}
		if (PSUtility.DeserializeObjectFromJson<TextConverterConfiguration>(serializedConfig, _knownSerializationTypes, out var config) && config != null)
		{
			(from prop in GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
				where prop.CanRead && prop.CanWrite && !prop.IsDefined(typeof(NonSerializedAttribute), inherit: true) && !prop.GetValue(this, null).Equals(prop.GetValue(config, null))
				select prop).Apply(delegate(PropertyInfo prop)
			{
				prop.SetValue(this, prop.GetValue(config, null), null);
			});
		}
	}

	private TextConverterConfiguration(SerializationInfo info, StreamingContext context)
		: this()
	{
		PSUtility.DeserializeProperties(this, info, context);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		PSUtility.SerializeProperties(this, info, context, Defaults);
	}
}
