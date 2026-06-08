using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Library.FilterSchema;

[GeneratedCode("xsd", "4.0.30319.17929")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/ProjectServer/FilterSchema.xsd")]
public enum FieldOperationType
{
	Equal,
	NotEqual,
	GreaterThan,
	LessThan,
	GreaterThanEqual,
	LessThanEqual,
	Within,
	NotWithin,
	Like,
	NotLike,
	Contain,
	NotContain,
	IsNull,
	IsNotNull
}
