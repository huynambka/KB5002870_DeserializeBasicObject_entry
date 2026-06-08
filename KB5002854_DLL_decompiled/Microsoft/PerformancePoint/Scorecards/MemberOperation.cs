using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(MemberOperationAllDescendants))]
[KnownType(typeof(MemberOperationChildren))]
[KnownType(typeof(MemberOperationDescendants))]
[KnownType(typeof(MemberOperationDrillUp))]
[KnownType(typeof(MemberOperationHide))]
[KnownType(typeof(MemberOperationLeafDescendants))]
[Serializable]
[XmlInclude(typeof(MemberOperationAllDescendants))]
[XmlInclude(typeof(MemberOperationChildren))]
[XmlInclude(typeof(MemberOperationDescendants))]
[XmlInclude(typeof(MemberOperationDrillUp))]
[XmlInclude(typeof(MemberOperationHide))]
[XmlInclude(typeof(MemberOperationLeafDescendants))]
public abstract class MemberOperation : ICloneable, IDiffable
{
	public virtual string GetDisplayName(string memberDisplayName)
	{
		return string.Empty;
	}

	public virtual string GetMdxExpression(string memberUniqueName)
	{
		return string.Empty;
	}

	public abstract object Clone();

	public abstract DiffCollection Diff(object oldValue);
}
