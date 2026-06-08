using Cobalt.Serialization;
using Cobalt.SerializationElements.GuidTable;
using Cobalt.SerializationElements.IdCompressionInfo;

namespace Cobalt;

public class IdCompressionInfo : ICobaltSerializable, IDiagnosticDumpable
{
	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(GuidTableElement),
		1
	} };

	public GuidTable GuidTable { get; private set; }

	public ExtendedGuidRangeAllocator Primary { get; private set; }

	public ExtendedGuidRangeAllocator Secondary { get; private set; }

	public FormattedString DiagnosticDumpName => "IdCompressionInfo";

	public IdCompressionInfo()
	{
		GuidTable = GuidTable.Empty;
		Primary = ExtendedGuidRangeAllocator.GetNilAllocator();
		Secondary = ExtendedGuidRangeAllocator.GetNilAllocator();
	}

	public IdCompressionInfo(IdCompressionInfoRw idCompressionInfo)
	{
		GuidTable = idCompressionInfo.GuidTable;
		Primary = idCompressionInfo.Primary;
		Secondary = idCompressionInfo.Secondary;
	}

	public static IdCompressionInfo FromSerialization(IdCompressionInfoElement element)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			GuidTableElement guidTableElement = element.FindChild<GuidTableElement>(nullIfNotFound: true);
			GuidTable guidTable = ((guidTableElement != null) ? GuidTable.FromSerialization(guidTableElement) : GuidTable.Empty);
			return checked(new IdCompressionInfo(guidTable, new ExtendedGuidRangeAllocator(element.PrimaryAllocationGuid, (uint)element.PrimaryAllocationInteger), new ExtendedGuidRangeAllocator(element.SecondaryAllocationGuid, (uint)element.SecondaryAllocationInteger)));
		}
	}

	private IdCompressionInfo(GuidTable guidTable, ExtendedGuidRangeAllocator primary, ExtendedGuidRangeAllocator secondary)
	{
		GuidTable = guidTable;
		Primary = primary;
		Secondary = secondary;
	}

	public static IdCompressionInfo Deserialize(SerializationReader reader)
	{
		IdCompressionInfoElement element = IdCompressionInfoElement.Deserialize(reader);
		return FromSerialization(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		IdCompressionInfoElement idCompressionInfoElement = new IdCompressionInfoElement();
		idCompressionInfoElement.PrimaryAllocationGuid = Primary.AllocationGuid;
		idCompressionInfoElement.PrimaryAllocationInteger = Primary.NextFreeInteger;
		idCompressionInfoElement.SecondaryAllocationGuid = Secondary.AllocationGuid;
		idCompressionInfoElement.SecondaryAllocationInteger = Secondary.NextFreeInteger;
		IdCompressionInfoElement element = idCompressionInfoElement;
		writer.WriteStart(element, idOfRootElement);
		using (new PushIdNamespace(IdNamespace))
		{
			GuidTable.Serialize(writer, 1);
		}
		writer.WriteEnd(element);
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Primary", Primary);
		diagnosticDumpTable.AddRow("Secondary", Secondary);
		diagnosticDumpTable.AddRow("Guid Table", GuidTable);
		return diagnosticDumpTable;
	}
}
