namespace Microsoft.AnalysisServices.Xmla;

internal abstract class TransportCapabilitiesAwareXmlaStream : XmlaStream
{
	private DataType desiredRequestType;

	private DataType desiredResponseType;

	private TransportCapabilities transportCapabilities;

	private bool finalRequestTypeCalculated;

	private DataType finalRequestType;

	protected bool NegotiatedOptions => transportCapabilities.ContentTypeNegotiated;

	protected TransportCapabilitiesAwareXmlaStream(DataType desiredRequestType, DataType desiredResponseType)
	{
		this.desiredRequestType = desiredRequestType;
		this.desiredResponseType = desiredResponseType;
		InitTransportCapabilities();
	}

	protected TransportCapabilitiesAwareXmlaStream(TransportCapabilitiesAwareXmlaStream originalStream)
	{
		desiredRequestType = originalStream.desiredRequestType;
		desiredResponseType = originalStream.desiredResponseType;
		transportCapabilities = originalStream.transportCapabilities.Clone();
	}

	protected void SetTransportCapabilities(TransportCapabilities capabilities)
	{
		if (capabilities != null)
		{
			transportCapabilities = capabilities.Clone();
		}
	}

	internal TransportCapabilities GetTransportCapabilities()
	{
		return transportCapabilities.Clone();
	}

	internal string GetTransportCapabilitiesString()
	{
		return transportCapabilities.GetString();
	}

	internal void SetTransportCapabilities(string str)
	{
		transportCapabilities.FromString(str);
	}

	internal void SetRequestDataType(DataType value)
	{
		finalRequestTypeCalculated = true;
		finalRequestType = value;
	}

	private void InitTransportCapabilities()
	{
		transportCapabilities = new TransportCapabilities();
		transportCapabilities.ContentTypeNegotiated = false;
		transportCapabilities.ResponseBinary = desiredResponseType == DataType.CompressedBinaryXml || desiredResponseType == DataType.BinaryXml;
		transportCapabilities.ResponseCompression = desiredResponseType == DataType.CompressedBinaryXml || desiredResponseType == DataType.CompressedXml;
	}

	protected abstract void DetermineNegotiatedOptions();

	public override DataType GetRequestDataType()
	{
		if (!finalRequestTypeCalculated)
		{
			finalRequestType = DataType.TextXml;
			switch (desiredRequestType)
			{
			case DataType.BinaryXml:
				if (transportCapabilities.RequestType == DataType.BinaryXml || transportCapabilities.RequestType == DataType.CompressedBinaryXml)
				{
					finalRequestType = DataType.BinaryXml;
				}
				break;
			case DataType.CompressedXml:
				if (transportCapabilities.RequestType == DataType.CompressedXml || transportCapabilities.RequestType == DataType.CompressedBinaryXml)
				{
					finalRequestType = DataType.CompressedXml;
				}
				break;
			case DataType.CompressedBinaryXml:
				if (transportCapabilities.RequestType == DataType.CompressedBinaryXml)
				{
					finalRequestType = DataType.CompressedBinaryXml;
				}
				else if (transportCapabilities.RequestType == DataType.CompressedXml)
				{
					finalRequestType = DataType.CompressedXml;
				}
				else if (transportCapabilities.RequestType == DataType.BinaryXml)
				{
					finalRequestType = DataType.BinaryXml;
				}
				break;
			}
			if (NegotiatedOptions)
			{
				finalRequestTypeCalculated = true;
			}
		}
		return finalRequestType;
	}
}
