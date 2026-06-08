using System.Globalization;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class SolutionUpdateConfiguration : BaseUpdateConfiguration
{
	public SolutionUpdateConfiguration(bool enabled, int maximumAge, IntervalUnit unit)
		: base(enabled, maximumAge, unit)
	{
	}

	public SolutionUpdateConfiguration(bool enabled, int maximumAge, string unit)
		: base(enabled, maximumAge, unit)
	{
	}

	internal void Save(XmlWriter writer)
	{
		writer.WriteStartElement("obav1", "update", "urn:schemas-microsoft-com:oba.v1");
		writer.WriteAttributeString("enabled", base.Enabled.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		if (base.Enabled && base.MaximumAge != 0)
		{
			writer.WriteStartElement("obav1", "expiration", "urn:schemas-microsoft-com:oba.v1");
			writer.WriteAttributeString("maximumAge", base.MaximumAge.ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("unit", base.UnitAsString);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}
}
