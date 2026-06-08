namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal class XmlTextValue : XmlElementValue<string>
{
	internal const string ElementName = "<\"Text\">";

	internal static readonly XmlTextValue Missing = new XmlTextValue(null, null);

	internal override bool IsText => true;

	internal override string TextValue => base.Value;

	internal XmlTextValue(CsdlLocation textLocation, string textValue)
		: base("<\"Text\">", textLocation, textValue)
	{
	}
}
