using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

public class ServiceWarning
{
	[XmlAttribute]
	public string Code { get; set; }

	[XmlAttribute]
	public string Message { get; set; }

	public ServiceWarning()
	{
	}

	public ServiceWarning(string code, string message)
	{
		Code = code;
		Message = message;
	}
}
