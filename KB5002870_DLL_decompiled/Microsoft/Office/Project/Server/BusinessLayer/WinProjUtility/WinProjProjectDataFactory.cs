using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjProjectDataFactory
{
	private static IWinProjProjectData _v12WinProjData;

	private static IWinProjProjectData _v14WinProjData;

	internal static IWinProjProjectData GetWinProjProjectData(Version clientVersion)
	{
		switch (clientVersion.Major)
		{
		case 12:
			if (_v12WinProjData == null)
			{
				_v12WinProjData = new WinProjProjectData(clientVersion);
			}
			return _v12WinProjData;
		case 14:
			if (_v14WinProjData == null)
			{
				_v14WinProjData = new WinProjProjectData(clientVersion);
			}
			return _v14WinProjData;
		default:
			return new WinProjProjectData(clientVersion);
		}
	}
}
