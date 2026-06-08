using System;

namespace Microsoft.AnalysisServices.Common;

public interface IErrorLogger : IDisposable
{
	void Open();

	void Write(string text);

	void WriteLine(string text);

	void Flush();

	void Close();
}
