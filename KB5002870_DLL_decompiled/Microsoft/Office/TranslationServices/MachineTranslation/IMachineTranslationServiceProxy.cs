using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal interface IMachineTranslationServiceProxy
{
	int MaxSegmentLength { get; }

	void Connect();

	void Disconnect();

	[return: MarshalAs(UnmanagedType.U1)]
	bool CheckConnection();

	string[] GetSupportedLanguages();

	IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object asyncState);

	string EndTranslate(IAsyncResult asyncResult);
}
