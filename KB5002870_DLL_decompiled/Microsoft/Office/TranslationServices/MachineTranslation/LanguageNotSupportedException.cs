using System.Runtime.InteropServices;
using System.ServiceModel;
using Microsoft.Office.Web.Conversion.ViewerInterface.TranslationFaults;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class LanguageNotSupportedException : TranslationServiceException
{
	private bool _003Cbacking_store_003ESourceLanguageNotSupported;

	private bool _003Cbacking_store_003ETargetLanguageNotSupported;

	public bool TargetLanguageNotSupported
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ETargetLanguageNotSupported;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ETargetLanguageNotSupported = value;
		}
	}

	public bool SourceLanguageNotSupported
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ESourceLanguageNotSupported;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ESourceLanguageNotSupported = value;
		}
	}

	public LanguageNotSupportedException(string message, [MarshalAs(UnmanagedType.U1)] bool sourceLanguageNotSupported, [MarshalAs(UnmanagedType.U1)] bool targetLanguageNotSupported)
		: base(message)
	{
		SourceLanguageNotSupported = sourceLanguageNotSupported;
		TargetLanguageNotSupported = targetLanguageNotSupported;
	}

	public LanguageNotSupportedException([MarshalAs(UnmanagedType.U1)] bool sourceLanguageNotSupported, [MarshalAs(UnmanagedType.U1)] bool targetLanguageNotSupported)
	{
		SourceLanguageNotSupported = sourceLanguageNotSupported;
		TargetLanguageNotSupported = targetLanguageNotSupported;
	}

	public override FaultException ToFaultException()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		return new FaultException<LanguageNotSupportedFault>(new LanguageNotSupportedFault(SourceLanguageNotSupported, TargetLanguageNotSupported));
	}
}
