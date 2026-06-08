using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface INameValidator
{
	bool IsNameValid(string name, out NameValidationError error);

	bool IsRenameValid(string oldName, string newName, out NameValidationError error);

	string MakeValidName(string baseName, bool considerBaseName);

	string MakeValidRename(string oldName, string baseName, bool considerBaseName);

	void AddInvalidNames(IEnumerable<string> names);
}
