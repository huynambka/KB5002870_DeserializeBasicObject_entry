using System.Xml.Schema;

namespace Microsoft.SharePoint;

internal class SPListSchemaValidationCallback
{
	private SPListCreationInformation m_parameters;

	public SPListSchemaValidationCallback(SPListCreationInformation parameters)
	{
		m_parameters = parameters;
	}

	internal void XmlValidationCallback(object sender, ValidationEventArgs evtargs)
	{
		string text = null;
		XmlSchemaException exception = evtargs.Exception;
		text = ((exception == null) ? (SPResource.GetString("FeatureFailedValidation", m_parameters.TemplateFeatureId, "(custom schema)") + ":\n" + evtargs.Message) : (SPResource.GetString("FeatureFailedValidationWithDetails", m_parameters.TemplateFeatureId, "(custom schema)", exception.LineNumber, exception.LinePosition) + ":\n" + evtargs.Message));
		throw new XmlSchemaException(text, exception);
	}
}
