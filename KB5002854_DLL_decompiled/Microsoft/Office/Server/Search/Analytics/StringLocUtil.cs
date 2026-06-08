namespace Microsoft.Office.Server.Search.Analytics;

internal class StringLocUtil
{
	internal static string GetLocalizedString(string s)
	{
		return s switch
		{
			"NotAvailable" => "Not available", 
			"CompletedTasks" => "Completed tasks: ", 
			"UpdatingIndex" => "Updating index", 
			"InBackup" => "In backup", 
			"Analyzing" => "Analyzing", 
			"DiskFull" => "Disk full", 
			"Paused" => "Paused", 
			"Idle" => "Idle", 
			"Restoring" => "Restoring", 
			"Unknown" => "Unknown", 
			_ => "Unknown", 
		};
	}
}
