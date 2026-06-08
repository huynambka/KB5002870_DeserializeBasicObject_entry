using System.IO;

namespace Microsoft.Office.Web.Common.SmartStream;

public interface ISmartStreamContainer
{
	void AddSmartStream(string name, Stream stream);

	void RemoveSmartStream(string name);
}
