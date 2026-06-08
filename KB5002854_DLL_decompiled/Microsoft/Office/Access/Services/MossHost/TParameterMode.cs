using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.MossHost;

[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/ado/2008/09/edm")]
public enum TParameterMode
{
	In,
	Out,
	InOut
}
