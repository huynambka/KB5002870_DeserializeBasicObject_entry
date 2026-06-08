using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
[Obsolete("Use ADSyncERPSettings3 instead")]
[Serializable]
public class ADSyncERPSettings : ADSyncGroupSettings
{
	private Guid _groupGuid;

	private string _groupFQDN;

	public Guid ADGroupGuid
	{
		get
		{
			return _groupGuid;
		}
		set
		{
			_groupGuid = value;
		}
	}

	public string ADGroupFQDN
	{
		get
		{
			return _groupFQDN;
		}
		set
		{
			_groupFQDN = value;
		}
	}
}
