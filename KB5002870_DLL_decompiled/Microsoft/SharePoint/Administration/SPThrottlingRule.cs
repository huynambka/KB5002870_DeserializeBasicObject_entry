using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("09927821-C61A-45E8-AF8A-E214B0F323F1")]
[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPThrottlingRule : SPRequestManagementRule
{
	[NonSerialized]
	internal const int c_MinThreshold = 0;

	[NonSerialized]
	internal const int c_MaxThreshold = 10;

	private int m_Threshold;

	public int Threshold
	{
		get
		{
			return m_Threshold;
		}
		set
		{
			if (value < 0 || value > 10)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_Threshold = value;
		}
	}

	public SPThrottlingRule()
	{
	}

	public SPThrottlingRule(string displayName)
		: base(displayName)
	{
	}
}
