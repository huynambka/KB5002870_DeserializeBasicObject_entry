using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.OpcSchema.PackageRoot;

namespace Cobalt.OpcSchema;

public class PackageRoot : RelationshipSource, IDiagnosticDumpable
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(PackageRootSerializationElement),
		1
	} };

	public IList<PartRoot> Parts => new List<PartRoot>(new DepthFirstPartTraverser(this));

	public FormattedString DiagnosticDumpName => "Package Root";

	public PackageRoot()
		: base(ObjectId.New())
	{
	}

	public PackageRoot(ObjectId objectId)
		: base(objectId)
	{
	}

	public PartRoot GetPart(PartUri partUri)
	{
		if (partUri == null)
		{
			throw new ArgumentNullException();
		}
		DepthFirstPartTraverser source = new DepthFirstPartTraverser(this);
		return source.FirstOrDefault((PartRoot p) => p.Uri == partUri);
	}

	public bool PartExists(PartUri partUri)
	{
		return GetPart(partUri) != null;
	}

	public void DeletePart(PartUri partUri)
	{
		PartRoot part = GetPart(partUri);
		if (part == null)
		{
			throw new ErrorExceptionTag(23660416u, ErrorValue.FdaSchemaInvalid);
		}
		foreach (Relationship relationship2 in part.Relationships)
		{
			part.DeleteRelationship(relationship2);
		}
		CellGraphNode[] array = part.Parents.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			Relationship relationship = (Relationship)array[i];
			relationship.DisconnectChild(part);
		}
	}

	public override bool OnIsOkChild(CellGraphNode node)
	{
		return node is Relationship;
	}

	public override void OnClearDirtyState()
	{
	}

	protected override void OnDerivedLoadNodeState(IEnumerable<SerializationElement> elements)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			SerializationElement serializationElement = elements.FirstOrDefault();
			if (serializationElement == null)
			{
				throw new ErrorExceptionTag(23660417u, ErrorValue.FdaSchemaInvalid);
			}
		}
	}

	protected override void OnDerivedSave(SerializationWriter serializationWriter)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			PackageRootSerializationElement element = new PackageRootSerializationElement();
			serializationWriter.Write(element);
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("OPC Type", "PackageRoot");
		diagnosticDumpTable.AddRow("ObjectId", base.ObjectId);
		return diagnosticDumpTable;
	}
}
