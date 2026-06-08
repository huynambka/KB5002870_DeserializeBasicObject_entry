using System;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

internal abstract class MemberMapping : Mapping
{
	public bool IsReadOnly;

	public Type MemberType;

	public string MemberName;

	public string MemberNamespace;

	public XmlAttributes XmlAttributes;

	public MemberMapping(Type type, string name, string ns, bool isReadOnly)
	{
		MemberName = name;
		MemberNamespace = ns;
		MemberType = type;
		IsReadOnly = isReadOnly;
	}

	public abstract void SetValue(object obj, object value);

	public abstract object GetValue(object obj);
}
