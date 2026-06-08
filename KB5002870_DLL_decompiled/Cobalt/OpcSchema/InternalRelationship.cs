using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.OpcSchema.InternalRelationship;

namespace Cobalt.OpcSchema;

public class InternalRelationship : Relationship, IDiagnosticDumpable
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(InternalRelationshipSerializationElement),
		1
	} };

	public PartRoot TargetPart
	{
		get
		{
			return base.Children.SingleOrDefault() as PartRoot;
		}
		set
		{
			PartRoot targetPart = TargetPart;
			if (targetPart != null)
			{
				DisconnectChild(targetPart);
			}
			if (value != null)
			{
				AddChild(value, 0uL);
			}
		}
	}

	public FormattedString DiagnosticDumpName => "Internal Relationship";

	public InternalRelationship()
	{
	}

	public InternalRelationship(ObjectId objectId)
		: base(objectId)
	{
	}

	public override bool OnIsOkChild(CellGraphNode node)
	{
		if (base.Children.Count == 0)
		{
			return node is PartRoot;
		}
		return false;
	}

	protected override void OnDerivedLoadNodeState(IEnumerable<SerializationElement> elements)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			if (!(elements.FirstOrDefault() is InternalRelationshipSerializationElement internalRelationshipSerializationElement))
			{
				throw new ErrorExceptionTag(23660420u, ErrorValue.FdaSchemaInvalid);
			}
			base.Id = internalRelationshipSerializationElement.Id;
			base.RelationshipType = internalRelationshipSerializationElement.RelationshipType;
		}
	}

	protected override void OnDerivedSave(SerializationWriter serializationWriter)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			InternalRelationshipSerializationElement internalRelationshipSerializationElement = new InternalRelationshipSerializationElement();
			internalRelationshipSerializationElement.Id = base.Id;
			internalRelationshipSerializationElement.RelationshipType = base.RelationshipType;
			InternalRelationshipSerializationElement element = internalRelationshipSerializationElement;
			serializationWriter.Write(element);
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("OPC Type", "InternalRelationship");
		diagnosticDumpTable.AddRow("ObjectId", base.ObjectId);
		diagnosticDumpTable.AddRow("Relationship ID", base.Id);
		diagnosticDumpTable.AddRow("Relationship Type", base.RelationshipType);
		return diagnosticDumpTable;
	}
}
