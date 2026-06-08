using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.ServiceInfrastructure.Runtime;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public class OsiUlsCategory
{
	private static ConcurrentDictionary<LogCategory, OsiUlsCategory> CategoryCache = new ConcurrentDictionary<LogCategory, OsiUlsCategory>();

	public string Symbol { get; }

	public string FriendlyName { get; }

	public OsiUlsProduct Product { get; }

	public uint CategoryNumber { get; }

	public LogCategory LogCategory { get; }

	public OsiBrsSetting<string> TraceThresholdSetting { get; }

	public OsiBrsSetting<string> EventThresholdSetting { get; }

	public OsiUlsTraceThresholdOverride TraceThresholdOverride { get; set; }

	public OsiUlsEventThresholdOverride EventThresholdOverride { get; set; }

	public static event EventHandler<OsiUlsCategoriesEventArgs> CategoriesCreated;

	public OsiUlsCategory(string symbol, string friendlyName, OsiUlsProduct product, uint categoryNumber, string traceThreshold = null, string eventThreshold = null)
		: this(symbol, friendlyName, product, categoryNumber, null, traceThreshold, eventThreshold)
	{
	}

	internal OsiUlsCategory(string symbol, string friendlyName, OsiUlsProduct product, uint categoryNumber, LogCategory? legacyLogCategory, string traceThreshold = null, string eventThreshold = null)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		if (symbol == null)
		{
			throw new ArgumentNullException("symbol");
		}
		if (friendlyName == null)
		{
			throw new ArgumentNullException("friendlyName");
		}
		if (product == null)
		{
			throw new ArgumentNullException("product");
		}
		if (categoryNumber < 1 || categoryNumber > 4095)
		{
			throw new ArgumentOutOfRangeException("categoryNumber", "Category must be between 0x001 and0xFFF.");
		}
		Symbol = symbol;
		FriendlyName = friendlyName;
		Product = product;
		CategoryNumber = categoryNumber;
		LogCategory = OsiUlsHelpers.CreateLogCategory(Product.ProductGuid, CategoryNumber);
		string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_TraceThreshold", new object[2] { Product.Symbol, Symbol });
		string text2 = traceThreshold ?? OsiUlsTraceThresholdOverride.Default.ToString();
		TraceThresholdSetting = new OsiBrsSetting<string>("UlsCategory_" + text, text, string.Format(CultureInfo.InvariantCulture, "Setting to change the tracing threshold for the ULS category {0}.", new object[1] { Symbol }), text2, text2);
		TraceThresholdOverride = OsiUlsHelpers.ParseOsiUlsTraceThresholdOverride(text2);
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_EventThreshold", new object[2] { Product.Symbol, Symbol });
		string text4 = eventThreshold ?? OsiUlsEventThresholdOverride.Default.ToString();
		EventThresholdSetting = new OsiBrsSetting<string>("UlsCategory_" + text3, text3, string.Format(CultureInfo.InvariantCulture, "Setting to change the eventing threshold for the ULS category {0}.", new object[1] { Symbol }), text4, text4);
		EventThresholdOverride = OsiUlsHelpers.ParseOsiUlsEventThresholdOverride(text4);
		CategoryCache[LogCategory] = this;
		if (legacyLogCategory.HasValue)
		{
			CategoryCache[legacyLogCategory.Value] = this;
		}
		OsiUlsCategory.CategoriesCreated?.Invoke(null, new OsiUlsCategoriesEventArgs
		{
			Categories = Enumerable.Repeat(this, 1)
		});
	}

	public override int GetHashCode()
	{
		return Symbol.GetHashCode();
	}

	public override bool Equals(object other)
	{
		if (!(other is OsiUlsCategory osiUlsCategory))
		{
			return false;
		}
		return Symbol.Equals(osiUlsCategory.Symbol);
	}

	public static implicit operator LogCategory(OsiUlsCategory category)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return (LogCategory)(((_003F?)category?.LogCategory) ?? 500);
	}

	public static OsiUlsCategory LookupCategory(LogCategory category)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (!CategoryCache.TryGetValue(category, out var value))
		{
			return null;
		}
		return value;
	}

	public static IEnumerable<OsiUlsCategory> ConstructedCategories()
	{
		return CategoryCache.Values.Distinct();
	}
}
