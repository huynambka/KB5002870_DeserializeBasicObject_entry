using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[DataContract]
public class PresentationSettings : ConversionSettings
{
	[DataMember]
	private bool m_useStrict;

	public PresentationSettings()
		: this(useStrict: false)
	{
	}

	public PresentationSettings(bool useStrict)
	{
		m_useStrict = useStrict;
	}

	internal override Dictionary<string, string> ToDictionary()
	{
		return new Dictionary<string, string> { 
		{
			"UseStrict",
			m_useStrict.ToString(CultureInfo.InvariantCulture)
		} };
	}
}
