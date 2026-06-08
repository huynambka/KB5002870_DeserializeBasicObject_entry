using System.IO;

namespace Microsoft.Office.Access.Services.Design;

internal interface IDacManager
{
	void Install(Stream dacStream);

	void Extract(Stream dacStream);

	void Upgrade(Stream dacStream);

	void ImportBacpac(Stream dacStream);

	void ExportBacpac(Stream dacStream);
}
