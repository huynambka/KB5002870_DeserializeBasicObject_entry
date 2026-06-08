using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.Ceres.Common.Tools.Sandbox;

public sealed class UniqueSidManager
{
	private int _uniqueSidTemplateSubAuthority4Counter;

	private int _subAuthority3;

	private static string _uniqueBaseSidTemplate = "S-1-5-26473-19571-{0}-{1}";

	private static uint _maskToControlTotalNumberOfUniqueSids = 4095u;

	private static UniqueSidManager _uniqueSidManager = new UniqueSidManager();

	public SecurityIdentifier TemporarySid
	{
		get
		{
			uint num = (uint)(Interlocked.Increment(ref _uniqueSidTemplateSubAuthority4Counter) & 0xFFF);
			return new SecurityIdentifier(string.Format(CultureInfo.InvariantCulture, _uniqueBaseSidTemplate, _subAuthority3, num));
		}
	}

	public static UniqueSidManager Instance => _uniqueSidManager;

	private UniqueSidManager()
	{
		Random random = new Random((int)DateTime.Now.Ticks);
		_uniqueSidTemplateSubAuthority4Counter = Math.Abs(random.Next());
		_subAuthority3 = Process.GetCurrentProcess().Id;
	}
}
