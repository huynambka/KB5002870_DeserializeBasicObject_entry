using System.Globalization;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public class ParsingContext
{
	public bool ImplicitAndBehavior { get; set; }

	public CultureInfo CultureInfo { get; set; }

	public CultureInfo FallbackCultureInfo { get; set; }

	public ITimeZoneConverter TimeZoneConverter { get; set; }

	public IPropertyLookup PropertyLookup { get; set; }

	public ISpecialPropertyHandler SpecialPropertyHandler { get; set; }
}
