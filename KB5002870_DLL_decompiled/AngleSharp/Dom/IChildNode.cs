using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("ChildNode")]
[DomNoInterfaceObject]
public interface IChildNode
{
	[DomName("before")]
	void Before(params INode[] nodes);

	[DomName("after")]
	void After(params INode[] nodes);

	[DomName("replace")]
	void Replace(params INode[] nodes);

	[DomName("remove")]
	void Remove();
}
