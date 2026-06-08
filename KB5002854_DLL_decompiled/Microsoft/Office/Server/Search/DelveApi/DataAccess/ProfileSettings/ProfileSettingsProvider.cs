using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.ProfileSettings;

internal sealed class ProfileSettingsProvider : IProfileSettingsProvider
{
	private const string TableName = "personprofilesettings";

	private const string ContainerName = "profilebackgrounds";

	private const int MaxPhotoUploadSizeInBytes = 26214400;

	private readonly IDelveApiContext apiContext;

	private readonly SHA512Managed hashManaged = new SHA512Managed();

	private AzureTableHelper azureTable;

	public ProfileSettingsProvider(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
		InitStorage();
	}

	public bool SetPersonProfileSettings(Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings settings)
	{
		if (apiContext == null || string.IsNullOrEmpty(apiContext.UserPrincipalName))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.ContextNotSet, "Context not set for setting profile settings");
		}
		if (settings == null)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "No profile settings found");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Request-ProfileSettingsProvider-SetPersonProfileSettings", TaggingUtilities.ReserveTag(16787150u), TaggingUtilities.ReserveTag(16787151u), TaggingUtilities.ReserveTag(16787152u), (SPLogType)0);
		try
		{
			bool flag = InternalSetPersonProfileSettings(settings);
			if (!flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(16787154u), "Failed to set profile settings for person");
			}
			else
			{
				sPReliabilityMonitor.Success();
			}
			return flag;
		}
		catch (Exception e)
		{
			sPReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787155u), TaggingUtilities.ReserveTag(16787156u));
			throw;
		}
	}

	public Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings GetPersonProfileSettings(string userName)
	{
		if (string.IsNullOrEmpty(userName))
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "No userName found");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Request-ProfileSettingsProvider-GetPersonProfileSettings", TaggingUtilities.ReserveTag(16787157u), TaggingUtilities.ReserveTag(16787158u), TaggingUtilities.ReserveTag(16787159u), (SPLogType)0);
		try
		{
			Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings profileSettings = InternalGetPersonProfileSettings(userName);
			if (profileSettings == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16787161u), "No profile settings for person found");
				Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings profileSettings2 = new Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings();
				profileSettings2.BackgroundPhotoType = "";
				profileSettings2.BackgroundPhotoOffsetX = 0;
				profileSettings2.BackgroundPhotoOffsetY = 0;
				profileSettings = profileSettings2;
			}
			else
			{
				sPReliabilityMonitor.Success();
			}
			return profileSettings;
		}
		catch (Exception e)
		{
			sPReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787162u), TaggingUtilities.ReserveTag(16787163u));
			throw;
		}
	}

	public bool SetPersonProfileBackgroundPhoto(byte[] photo)
	{
		throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "Not supported");
	}

	public byte[] GetPersonProfileBackgroundPhoto(string userName)
	{
		throw new MiddleTierBadRequestException(DelveApiErrorCode.InvalidRequest, "Not supported");
	}

	private string IdStringToHashString(string id)
	{
		byte[] bytes = new UnicodeEncoding().GetBytes(id);
		StringBuilder stringBuilder = new StringBuilder(128);
		byte[] array = hashManaged.ComputeHash(bytes);
		foreach (byte b in array)
		{
			stringBuilder.Append($"{b:x2}");
		}
		return stringBuilder.ToString();
	}

	private void InitStorage()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Data-ProfileSettingsProvider-InitStorage", TaggingUtilities.ReserveTag(16787206u), TaggingUtilities.ReserveTag(16787207u), TaggingUtilities.ReserveTag(16787208u), (SPLogType)0);
		try
		{
			azureTable = new AzureTableHelper();
			List<string> list = azureTable.ListTables();
			bool flag = true;
			if (list != null && list.Any() && !list.Contains("personprofilesettings"))
			{
				flag = false;
			}
			if (flag)
			{
				azureTable.CreateTable("personprofilesettings");
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception e)
		{
			sPReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787209u), TaggingUtilities.ReserveTag(16787210u));
			throw;
		}
	}

	private bool FillOutPartKeyAndRowKey(string input, out string partKey, out string rowKey)
	{
		partKey = string.Empty;
		rowKey = string.Empty;
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		string text = IdStringToHashString(input);
		partKey = "profile_" + text.Substring(0, 5);
		rowKey = text;
		return true;
	}

	private bool InternalSetPersonProfileSettings(Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings settings)
	{
		string text = null;
		Guid userAadObjectId = apiContext.UserAadObjectId;
		if (userAadObjectId.Equals(Guid.Empty))
		{
			return false;
		}
		text = userAadObjectId.ToString();
		if (!FillOutPartKeyAndRowKey(text, out var partKey, out var rowKey))
		{
			return false;
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Data-ProfileSettingsProvider-InternalSetPersonProfileSettings", TaggingUtilities.ReserveTag(16787211u), TaggingUtilities.ReserveTag(16787212u), TaggingUtilities.ReserveTag(16787213u), (SPLogType)0))
		{
			try
			{
				if (!azureTable.ReplaceUpdateEntity("personprofilesettings", partKey, rowKey, settings))
				{
					azureTable.InsertEntity("personprofilesettings", partKey, rowKey, settings);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception e)
			{
				sPReliabilityMonitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787214u), TaggingUtilities.ReserveTag(16787215u));
				throw;
			}
		}
		return true;
	}

	private Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings InternalGetPersonProfileSettings(string userName)
	{
		using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("DelveApi-Data-ProfileSettingsProvider-InternalGetPersonProfileSettings", TaggingUtilities.ReserveTag(16787216u), TaggingUtilities.ReserveTag(16787217u), TaggingUtilities.ReserveTag(16787218u), (SPLogType)0))
		{
			try
			{
				if (FillOutPartKeyAndRowKey(userName, out var partKey, out var rowKey))
				{
					string entity = azureTable.GetEntity("personprofilesettings", partKey, rowKey);
					XNamespace xNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";
					XElement xElement = XElement.Parse(entity, LoadOptions.SetBaseUri);
					string text = (from tableName in xElement.Descendants(xNamespace + "BackgroundPhotoOffsetX")
						select tableName.Value).FirstOrDefault();
					string text2 = (from tableName in xElement.Descendants(xNamespace + "BackgroundPhotoOffsetY")
						select tableName.Value).FirstOrDefault();
					string backgroundPhotoType = (from tableName in xElement.Descendants(xNamespace + "BackgroundPhotoType")
						select tableName.Value).FirstOrDefault();
					Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings profileSettings = new Microsoft.Office.Server.Search.DelveApi.DataModel.ProfileSettings();
					profileSettings.BackgroundPhotoOffsetX = ((text != null) ? int.Parse(text) : 0);
					profileSettings.BackgroundPhotoOffsetY = ((text2 != null) ? int.Parse(text2) : 0);
					profileSettings.BackgroundPhotoType = backgroundPhotoType;
					return profileSettings;
				}
			}
			catch (Exception e)
			{
				monitor.DelveApiFailure(e, TaggingUtilities.ReserveTag(16787219u), TaggingUtilities.ReserveTag(16787220u));
			}
		}
		return null;
	}
}
