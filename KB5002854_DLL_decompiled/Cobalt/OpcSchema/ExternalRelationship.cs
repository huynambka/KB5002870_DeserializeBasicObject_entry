using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;
using Cobalt.SerializationElements.OpcSchema.ExternalRelationship;

namespace Cobalt.OpcSchema;

public class ExternalRelationship : Relationship, IDiagnosticDumpable
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(ExternalRelationshipSerializationElement),
		1
	} };

	private Uri _targetUri;

	public Uri TargetUri
	{
		get
		{
			return _targetUri;
		}
		set
		{
			_targetUri = value;
			SetDirty();
		}
	}

	public FormattedString DiagnosticDumpName => "External Relationship";

	public ExternalRelationship()
	{
	}

	public ExternalRelationship(ObjectId objectId)
		: base(objectId)
	{
	}

	public override bool OnIsOkChild(CellGraphNode node)
	{
		return false;
	}

	protected override void OnDerivedLoadNodeState(IEnumerable<SerializationElement> elements)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			if (!(elements.FirstOrDefault() is ExternalRelationshipSerializationElement externalRelationshipSerializationElement))
			{
				throw new ErrorExceptionTag(23660421u, ErrorValue.FdaSchemaInvalid);
			}
			base.Id = externalRelationshipSerializationElement.Id;
			base.RelationshipType = externalRelationshipSerializationElement.RelationshipType;
			TargetUri = new Uri(externalRelationshipSerializationElement.TargetUri);
		}
	}

	protected override void OnDerivedSave(SerializationWriter serializationWriter)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			ExternalRelationshipSerializationElement externalRelationshipSerializationElement = new ExternalRelationshipSerializationElement();
			externalRelationshipSerializationElement.Id = base.Id;
			externalRelationshipSerializationElement.RelationshipType = base.RelationshipType;
			externalRelationshipSerializationElement.TargetUri = TargetUri.ToString();
			ExternalRelationshipSerializationElement element = externalRelationshipSerializationElement;
			serializationWriter.Write(element);
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("OPC Type", "ExternalRelationship");
		diagnosticDumpTable.AddRow("ObjectId", base.ObjectId);
		diagnosticDumpTable.AddRow("Relationship ID", base.Id);
		diagnosticDumpTable.AddRow("Relationship Type", base.RelationshipType);
		diagnosticDumpTable.AddRow("Target URI", TargetUri.ToString());
		return diagnosticDumpTable;
	}
}
