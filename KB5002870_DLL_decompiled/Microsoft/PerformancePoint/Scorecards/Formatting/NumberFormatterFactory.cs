using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards.Formatting;

public class NumberFormatterFactory
{
	private static Dictionary<FormatType, NumberFormattingAlgorithm> dictionary;

	private static NumberFormatterFactory instance;

	private static readonly object SyncObject = new object();

	private NumberFormatterFactory()
	{
		dictionary = new Dictionary<FormatType, NumberFormattingAlgorithm>
		{
			{
				FormatType.Default,
				new DefaultFormattingAlgorithm()
			},
			{
				FormatType.Number,
				new NumericFormattingAlgorithm()
			},
			{
				FormatType.Currency,
				new CurrencyFormattingAlgorithm()
			},
			{
				FormatType.Percentage,
				new PercentFormattingAlgorithm()
			}
		};
	}

	public static NumberFormatterFactory GetInstance()
	{
		if (instance == null)
		{
			lock (SyncObject)
			{
				if (instance == null)
				{
					instance = new NumberFormatterFactory();
				}
			}
		}
		return instance;
	}

	public NumberFormattingAlgorithm GetNumberFormatAlgorithm(FormatType type)
	{
		if (!dictionary.ContainsKey(type))
		{
			throw new ArgumentOutOfRangeException("type");
		}
		return dictionary[type];
	}

	public string FormatValue(decimal rawValue, KpiNumberFormatProperties properties, CultureInfo currentCulture)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (currentCulture == null)
		{
			throw new ArgumentNullException("currentCulture");
		}
		NumberFormattingAlgorithm numberFormatAlgorithm = GetNumberFormatAlgorithm(properties.FormatType);
		return numberFormatAlgorithm.FormatValue(rawValue, properties, currentCulture);
	}
}
