using System;
using System.Reflection;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class OutputData : ICobaltSerializable, ICloneable, IDiagnosticDumpable
{
	public FormattedString DiagnosticDumpName => "Output";

	public abstract void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0);

	public abstract object Clone();

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.MemberType == MemberTypes.Property)
			{
				diagnosticDumpTable.AddRow(propertyInfo.Name, propertyInfo.GetValue(this, null));
			}
		}
		return diagnosticDumpTable;
	}
}
