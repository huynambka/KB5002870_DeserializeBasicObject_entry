using System.ServiceModel;
using Microsoft.Office.Web.Conversion.ViewerInterface.TranslationFaults;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class SegmentTooLongException : TranslationServiceException
{
	private int _003Cbacking_store_003EMaxSegmentLength;

	public int MaxSegmentLength
	{
		get
		{
			return _003Cbacking_store_003EMaxSegmentLength;
		}
		set
		{
			_003Cbacking_store_003EMaxSegmentLength = value;
		}
	}

	public SegmentTooLongException(string message, int maxSegmentLength)
		: base(message)
	{
		MaxSegmentLength = maxSegmentLength;
	}

	public SegmentTooLongException(int maxSegmentLength)
	{
		MaxSegmentLength = maxSegmentLength;
	}

	public override FaultException ToFaultException()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		return new FaultException<SegmentTooLongFault>(new SegmentTooLongFault(MaxSegmentLength));
	}
}
