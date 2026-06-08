using System.Globalization;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class AddInUpdateConfiguration : BaseUpdateConfiguration
{
	public AddInUpdateConfiguration(bool enabled, int maximumAge, IntervalUnit unit)
		: base(enabled, maximumAge, unit)
	{
	}

	public AddInUpdateConfiguration(bool enabled, int maximumAge, string unit)
		: base(enabled, maximumAge, unit)
	{
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstav3", "update", "urn:schemas-microsoft-com:vsta.v3");
		writer.WriteAttributeString("enabled", base.Enabled.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		if (base.Enabled && base.MaximumAge != 0)
		{
			writer.WriteStartElement("vstav3", "expiration", "urn:schemas-microsoft-com:vsta.v3");
			writer.WriteAttributeString("maximumAge", base.MaximumAge.ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("unit", base.UnitAsString);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}
}
