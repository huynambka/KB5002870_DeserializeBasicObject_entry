using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint;

internal sealed class SPSiteUpgradeSessionInfo
{
	public Guid SiteId { get; internal set; }

	public Guid SessionId { get; internal set; }

	public string SessionXML { get; internal set; }

	public SPSiteUpgradeStatus Status { get; internal set; }

	public SPSiteUpgradeType UpgradeType { get; internal set; }

	public int Errors { get; internal set; }

	public int Warnings { get; internal set; }

	public DateTime RequestDate { get; internal set; }

	public DateTime StartTime { get; internal set; }

	public DateTime LastUpdated { get; internal set; }

	public int RetryCount { get; internal set; }

	public string LogFile { get; internal set; }

	public string ErrorFile { get; internal set; }

	public bool SendEmail { get; internal set; }

	internal int UserId { get; set; }

	public SPUser RequestedUser
	{
		get
		{
			SPUser result = null;
			if (UserId > 0)
			{
				using SPSite sPSite = new SPSite(SiteId);
				result = sPSite.RootWeb.SiteUsers.GetByIDNoThrow(UserId);
			}
			return result;
		}
	}

	internal SPSiteUpgradeInfo UpgradeInfo { get; set; }

	public SPSiteUpgradeSessionInfo()
	{
	}

	internal SPSiteUpgradeSessionInfo(SqlDataReader dr)
	{
		SiteId = dr.GetGuid(0);
		SessionId = dr.GetGuid(1);
		SessionXML = dr.GetString(2);
		Status = (SPSiteUpgradeStatus)Enum.ToObject(typeof(SPSiteUpgradeStatus), dr.GetInt32(3));
		UpgradeType = (SPSiteUpgradeType)dr.GetInt32(4);
		Errors = dr.GetInt32(5);
		Warnings = dr.GetInt32(6);
		RequestDate = dr.GetDateTime(7);
		StartTime = dr.GetDateTime(8);
		LastUpdated = dr.GetDateTime(9);
		RetryCount = dr.GetInt32(10);
		LogFile = dr.GetString(11);
		SendEmail = dr.GetBoolean(12);
		if (dr.FieldCount >= 14 && !dr.IsDBNull(13))
		{
			UserId = dr.GetInt32(13);
		}
		else
		{
			UserId = 0;
		}
		if (!string.IsNullOrEmpty(LogFile))
		{
			string extension = Path.GetExtension(LogFile);
			string pattern = "\\" + extension + "$";
			string text = "-error";
			string replacement = text + extension;
			Regex regex = new Regex(pattern);
			ErrorFile = regex.Replace(LogFile, replacement);
		}
		else
		{
			ErrorFile = string.Empty;
		}
		UpgradeInfo = new SPSiteUpgradeInfo(this);
	}
}
