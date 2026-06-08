using System.ServiceModel;
using Microsoft.Office.Web.Conversion.ViewerInterface.TranslationFaults;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class UntranslatableTextException : TranslationServiceException
{
	public UntranslatableTextException(string message)
		: base(message)
	{
	}

	public UntranslatableTextException()
	{
	}

	public override FaultException ToFaultException()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		return new FaultException<UntranslatableTextFault>(new UntranslatableTextFault());
	}
}
