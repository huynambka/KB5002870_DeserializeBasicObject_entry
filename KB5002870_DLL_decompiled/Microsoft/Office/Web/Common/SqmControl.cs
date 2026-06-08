using System.Text;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class SqmControl
{
	public static void DisableSqmThisSession()
	{
		HostEnvironment.SqmAdapter.DisableSqmThisSession();
	}

	public static bool GetCvrFile(StringBuilder cvrFilename)
	{
		return HostEnvironment.SqmAdapter.GetCvrFile(cvrFilename);
	}

	public static bool AreThereFilesToUpload()
	{
		return HostEnvironment.SqmAdapter.AreThereFilesToUpload();
	}

	public static void UploadAllFiles()
	{
		HostEnvironment.SqmAdapter.UploadAllFiles();
	}

	public static void DeleteSqmDatafiles()
	{
		HostEnvironment.SqmAdapter.DeleteSqmDatafiles();
	}

	public static bool IsSqmEnabled()
	{
		return HostEnvironment.SqmAdapter.IsSqmEnabled();
	}

	public static bool IsSqmThrottled(uint officeAppId, int userSampleId)
	{
		return HostEnvironment.SqmAdapter.IsSqmThrottled(officeAppId, userSampleId);
	}

	public static uint GetInstalledAppBitfield()
	{
		return HostEnvironment.SqmAdapter.GetInstalledAppBitfield();
	}

	public static uint GetStudyId()
	{
		return HostEnvironment.SqmAdapter.GetStudyId();
	}

	public static string GetSqmLogLocation()
	{
		return HostEnvironment.SqmAdapter.GetSqmLogLocation();
	}
}
