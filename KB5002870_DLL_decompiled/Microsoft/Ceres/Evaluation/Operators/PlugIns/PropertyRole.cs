using System;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

public static class PropertyRole
{
	public const string FileName = "FileName";

	public const string DirectoryName = "DirectoryName";

	public const string Expression = "Expression";

	public const string InputField = "InputField";

	public const string InputFields = "InputFields";

	public const string Multiline = "Multiline";

	public const string Code = "Code";

	public const string TypeName = "TypeName";

	public const string Encoding = "Encoding";

	public const string InputOperatorLabel = "InputOperatorLabel";

	public const string OutputOperatorLabel = "OutputOperatorLabel";

	private static readonly string[] legalRoleValues = new string[11]
	{
		"Encoding", "FileName", "DirectoryName", "Expression", "InputField", "InputFields", "Multiline", "Code", "InputOperatorLabel", "OutputOperatorLabel",
		"TypeName"
	};

	public static bool IsLegalRoleValue(string value)
	{
		return legalRoleValues.Any((string roleValue) => string.Equals(roleValue, value, StringComparison.Ordinal));
	}
}
