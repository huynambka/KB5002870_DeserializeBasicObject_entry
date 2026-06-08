using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class PathToIndexedFieldType : BasePathToElementType
{
	private DictionaryURIType fieldURIField;

	private string fieldIndexField;

	[XmlAttribute]
	public DictionaryURIType FieldURI
	{
		get
		{
			return fieldURIField;
		}
		set
		{
			fieldURIField = value;
		}
	}

	[XmlAttribute]
	public string FieldIndex
	{
		get
		{
			return fieldIndexField;
		}
		set
		{
			fieldIndexField = value;
		}
	}
}
