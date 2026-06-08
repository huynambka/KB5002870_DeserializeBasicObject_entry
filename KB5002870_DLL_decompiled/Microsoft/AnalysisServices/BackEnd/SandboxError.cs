using System.Runtime.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

[DataContract]
public class SandboxError
{
	public enum ReferenceType
	{
		Measure,
		CalculatedColumn,
		Role,
		Hierarchy,
		KPI,
		CalculatedTable
	}

	[DataContract]
	public sealed class ErrorLocation
	{
		[DataMember(Name = "StartCharacter", EmitDefaultValue = false)]
		private int startCharacter;

		[DataMember(Name = "TextLength", EmitDefaultValue = false)]
		private int textLength;

		public int StartCharacter => startCharacter;

		public int TextLength => textLength;

		public ErrorLocation(int start, int len)
		{
			startCharacter = start;
			textLength = len;
		}
	}

	[DataContract]
	public sealed class Reference
	{
		[DataMember(Name = "Type", EmitDefaultValue = false)]
		private ReferenceType type;

		[DataMember(Name = "Table", EmitDefaultValue = false)]
		private string table;

		[DataMember(Name = "Name", EmitDefaultValue = false)]
		private string name;

		public ReferenceType Type => type;

		public string Table => table;

		public string Name => name;

		public Reference(ReferenceType refType, string refTable, string refName)
		{
			type = refType;
			table = refTable;
			name = refName;
		}

		public Reference(ReferenceType refType, string refTable)
		{
			type = refType;
			table = refTable;
			name = refTable;
		}
	}

	[DataMember(Name = "Source", EmitDefaultValue = false)]
	private Reference source;

	[DataMember(Name = "Dependency", EmitDefaultValue = false)]
	private Reference dependency;

	[DataMember(Name = "Location", EmitDefaultValue = false)]
	private ErrorLocation location;

	[DataMember(Name = "Description", EmitDefaultValue = false)]
	private string description;

	[DataMember(Name = "RowNumber", EmitDefaultValue = false)]
	private long rowNumber;

	public Reference Source => source;

	public string Description => description;

	public long RowNumber => rowNumber;

	public ErrorLocation Location => location;

	public Reference Dependency => dependency;

	public SandboxError(Reference errSource, Reference errDependency, ErrorLocation errLocation, string errDescription, long row)
	{
		source = errSource;
		dependency = errDependency;
		location = errLocation;
		description = errDescription;
		rowNumber = row;
	}

	public SandboxError(string errDescription)
		: this(null, null, null, errDescription, 0L)
	{
	}

	public SandboxError(SandboxError baseError)
		: this(baseError.source, baseError.dependency, baseError.location, baseError.description, baseError.rowNumber)
	{
	}
}
