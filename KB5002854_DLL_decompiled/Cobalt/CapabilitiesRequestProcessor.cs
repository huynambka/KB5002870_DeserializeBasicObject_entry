namespace Cobalt;

public class CapabilitiesRequestProcessor : RequestExecutor
{
	private readonly int _majorVersionNumber;

	private readonly int _minorVersionNumber;

	public CapabilitiesRequestProcessor()
	{
		_majorVersionNumber = 1;
		_minorVersionNumber = 5;
	}

	public CapabilitiesRequestProcessor(int majorVersionNumber, int minorVersionNumber)
	{
		_majorVersionNumber = majorVersionNumber;
		_minorVersionNumber = minorVersionNumber;
	}

	public override bool HandlesRequest(Request request)
	{
		return request is CapabilitiesRequest;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request is CapabilitiesRequest capabilitiesRequest)
		{
			capabilitiesRequest.Output = checked(new CapabilitiesRequest.OutputType
			{
				MajorVersion = (uint)_majorVersionNumber,
				MinorVersion = (uint)_minorVersionNumber
			});
			request.SetCompletedSuccessfully();
		}
	}
}
