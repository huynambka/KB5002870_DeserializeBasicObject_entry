using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class CheckValidWssUrlMessage
{
	private Guid _projectUID;

	private string _wssUrl;

	public Guid ProjectUID => _projectUID;

	public string WssURL => _wssUrl;

	public CheckValidWssUrlMessage(Guid projectUid, string wssUrl)
	{
		_projectUID = projectUid;
		_wssUrl = wssUrl;
	}

	public override string ToString()
	{
		return GetType().ToString() + ": projectUid = " + _projectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " : wssUrl = " + _wssUrl;
	}
}
