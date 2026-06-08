using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TypeMetadata
{
	private readonly Func<Entry, MetaObject> objectConstructor;

	private readonly Func<MetaType, MetaProperty, string, ValueNode> nodeConstructor;

	internal Func<Entry, MetaObject> ObjectConstructor => objectConstructor;

	internal Func<MetaType, MetaProperty, string, ValueNode> NodeConstructor => nodeConstructor;

	public TypeMetadata(Func<Entry, MetaObject> objectConstructor = null, Func<MetaType, MetaProperty, string, ValueNode> nodeConstructor = null)
	{
		this.objectConstructor = objectConstructor;
		this.nodeConstructor = nodeConstructor;
	}
}
