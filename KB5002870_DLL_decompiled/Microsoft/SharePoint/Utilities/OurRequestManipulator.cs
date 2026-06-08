using Cobalt;

namespace Microsoft.SharePoint.Utilities;

internal class OurRequestManipulator : RequestManipulator
{
	private bool? _isBitsStub;

	private readonly SPFile _file;

	public OurRequestManipulator(RequestProcessor next, SPFile file)
		: base(next)
	{
		_file = file;
	}

	public override void OnBeforeExecuteRequest(Request request)
	{
		base.OnBeforeExecuteRequest(request);
		if (request.FailOnFileNotFound && _file.Exists)
		{
			if (!_isBitsStub.HasValue)
			{
				_isBitsStub = _file.Properties.ContainsKey("vti_bitsstubfile");
			}
			if (_isBitsStub.Value)
			{
				throw new ErrorException(new Error(ErrorValue.FileNotFound));
			}
		}
	}
}
