using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[XmlRoot("i")]
public sealed class SearcherInfo
{
	private Guid profileID = Guid.Empty;

	private byte[] hashSignature;

	private Guid partitionID = Guid.Empty;

	private Guid profileServiceApplicationID = Guid.Empty;

	[NonSerialized]
	private SPUser user;

	private byte[] userID;

	private string userName;

	private string cacheKey = string.Empty;

	[NonSerialized]
	private XmlSerializer serializer;

	[XmlAttribute("p")]
	public Guid ProfileID
	{
		get
		{
			return profileID;
		}
		set
		{
			profileID = value;
		}
	}

	[XmlAttribute("m")]
	public byte[] HashSignature
	{
		get
		{
			return hashSignature;
		}
		set
		{
			hashSignature = value;
		}
	}

	private Guid PartitionID
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (partitionID == Guid.Empty)
			{
				SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.PartitionID");
				try
				{
					if (SPServiceContext.Current != (SPServiceContext)null)
					{
						partitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return partitionID;
		}
	}

	private Guid ProfileServiceApplicationID
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (profileServiceApplicationID == Guid.Empty)
			{
				SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.ProfileServiceApplicationID");
				try
				{
					UserProfileApplicationProxy userProfileApplicationProxy = SearchCommon.GetUserProfileApplicationProxy(null);
					if ((SPPersistedObject)(object)userProfileApplicationProxy != (SPPersistedObject)null)
					{
						profileServiceApplicationID = userProfileApplicationProxy.AppID;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return profileServiceApplicationID;
		}
	}

	private SPUser User
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (user == null)
			{
				SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.UserID");
				try
				{
					if (SPContext.Current != null)
					{
						SPWeb web = SPContext.Current.Web;
						if (web != null)
						{
							user = web.CurrentUser;
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return user;
		}
	}

	private byte[] UserID
	{
		get
		{
			if (userID == null && User != null)
			{
				userID = User.GetBinaryId();
			}
			return userID;
		}
	}

	private string UserName
	{
		get
		{
			if (string.IsNullOrEmpty(userName) && User != null)
			{
				userName = ((SPPrincipal)User).LoginName;
			}
			return userName;
		}
	}

	private string CacheKey
	{
		get
		{
			if (string.IsNullOrEmpty(cacheKey))
			{
				if (PartitionID != Guid.Empty && ProfileServiceApplicationID != Guid.Empty)
				{
					cacheKey = PartitionID.ToString("N", CultureInfo.InvariantCulture) + ProfileServiceApplicationID.ToString("N", CultureInfo.InvariantCulture);
				}
				else
				{
					ULS.SendTraceTag(1719154551u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::CacheKey - Invalid ID: partition ID is '{0}' and profile service ID is '{1}'.", PartitionID, ProfileServiceApplicationID);
				}
			}
			return cacheKey;
		}
	}

	private XmlSerializer Serializer
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (serializer == null)
			{
				SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.Create XmlSerializer");
				try
				{
					serializer = new XmlSerializer(typeof(SearcherInfo));
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return serializer;
		}
	}

	private static HMACSHA256 GetKeyedSHAHash()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (WebConfigurationManager.GetSection("system.web/machineKey") is MachineKeySection { ValidationKey: var validationKey } && !string.IsNullOrEmpty(validationKey))
		{
			byte[] array = HexStringToByteArray(validationKey);
			if (array != null && array.Length > 0)
			{
				SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.Hash Constructor");
				try
				{
					return new HMACSHA256(array);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		ULS.SendTraceTag(1719154552u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::GetKeyedSHAHash - Retrieving keyed hash API failed.");
		return null;
	}

	private SearcherInfo()
	{
	}

	internal static SearcherInfo GetSearcherInfo()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.GetSearcherInfo");
		try
		{
			return GetSearcherInfo(null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static SearcherInfo GetSearcherInfo(ProfileBase userProfile)
	{
		try
		{
			SearcherInfo searcherInfo = new SearcherInfo();
			if (userProfile != null)
			{
				searcherInfo.ProfileID = userProfile.ID;
				return searcherInfo;
			}
			if (SearchCommon.IsUserAnonymousOrGuest)
			{
				ULS.SendTraceTag(1719154553u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Current user is anonymous.");
				return null;
			}
			HMACSHA256 hMACSHA = null;
			try
			{
				HttpContext current = HttpContext.Current;
				try
				{
					if (current != null && !string.IsNullOrEmpty(searcherInfo.CacheKey))
					{
						if (current.Items[searcherInfo.cacheKey] is SearcherInfo result)
						{
							ULS.SendTraceTag(1719154554u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Found searcher info for user '{0}' in HttpContext cache.", searcherInfo.UserName);
							return result;
						}
						hMACSHA = GetKeyedSHAHash();
						HttpCookie httpCookie = current.Request.Cookies[searcherInfo.cacheKey];
						if (httpCookie != null)
						{
							ULS.SendTraceTag(1719154736u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Found a cookie for user '<name>{0}</name>'.", searcherInfo.UserName);
							if (searcherInfo.Deserialize(SPHttpUtility.UrlKeyValueDecode(httpCookie.Value), hMACSHA))
							{
								ULS.SendTraceTag(1719154737u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Found a valid cookie for user '<name>{0}</name>'.", searcherInfo.UserName);
								current.Items[searcherInfo.cacheKey] = searcherInfo;
								return searcherInfo;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1719154738u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Fetching SearcherInfo object from cache failed: {0}.", Logs.ExceptionInfo(ex));
				}
				ULS.SendTraceTag(1719154739u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Fetching user profile object for user '<name>{0}</name>'.", searcherInfo.UserName);
				userProfile = SearchCommon.CurrentUserProfile;
				if (userProfile != null)
				{
					searcherInfo.ProfileID = userProfile.ID;
					try
					{
						if (current != null && !string.IsNullOrEmpty(searcherInfo.CacheKey))
						{
							current.Items[searcherInfo.cacheKey] = searcherInfo;
							string text = searcherInfo.Serialize(hMACSHA);
							if (!string.IsNullOrEmpty(text))
							{
								ULS.SendTraceTag(1719154740u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Setting HTTP cookie for user '<name>{0}</name>'.", searcherInfo.UserName);
								HttpCookie httpCookie2 = new HttpCookie(searcherInfo.cacheKey, SPHttpUtility.UrlKeyValueEncode(text));
								httpCookie2.HttpOnly = true;
								httpCookie2.Expires = DateTime.Now.AddDays(7.0);
								current.Response.Cookies.Set(httpCookie2);
								current.Request.Cookies.Set(httpCookie2);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1719154741u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::GetSearcherInfo - Saving SearcherInfo object to cache failed: {0}.", Logs.ExceptionInfo(ex2));
					}
					return searcherInfo;
				}
			}
			finally
			{
				if (hMACSHA != null)
				{
					hMACSHA.Clear();
					hMACSHA = null;
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1719154742u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearcherInfo::GetSearcherInfo - Fetching SearcherInfo object failed: {0}.", Logs.ExceptionInfo(ex3));
		}
		return null;
	}

	private string Serialize(HMACSHA256 hmac)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
		xmlSerializerNamespaces.Add(string.Empty, string.Empty);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		HashSignature = GenerateHash(ProfileID, hmac);
		if (HashSignature == null || HashSignature.Length < 1)
		{
			ULS.SendTraceTag(1719154743u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::Serialize - Serialization failed due to invalid hash value.");
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.Serialize");
		try
		{
			Serializer.Serialize(xmlWriter, this, xmlSerializerNamespaces);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return stringBuilder.ToString();
	}

	private bool Deserialize(string xml, HMACSHA256 hmac)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		if (string.IsNullOrEmpty(xml))
		{
			ULS.SendTraceTag(1719154744u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::Deserialize - Deserialization failed because serialized value is null or empty.");
			return false;
		}
		using XmlReader xmlReader = XmlReader.Create(new StringReader(xml));
		SearcherInfo searcherInfo = null;
		SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.Deserialize");
		try
		{
			searcherInfo = Serializer.Deserialize(xmlReader) as SearcherInfo;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(1719154745u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearcherInfo::Deserialize - Deserialization failed: {0}", Logs.ExceptionInfo((Exception)ex));
			return false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (!ArrayCompare(searcherInfo.HashSignature, GenerateHash(searcherInfo.ProfileID, hmac)))
		{
			ULS.SendTraceTag(1719154785u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearcherInfo::Deserialize - Deserialization failed because hash values don't match.");
			return false;
		}
		ProfileID = searcherInfo.ProfileID;
		return true;
	}

	private byte[] GenerateHash(Guid ID, HMACSHA256 hmac)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		if (UserID == null || UserID.Length < 1)
		{
			ULS.SendTraceTag(1719154786u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::GenerateHash - Could not get valid user binary ID.");
			return null;
		}
		if (PartitionID == Guid.Empty)
		{
			ULS.SendTraceTag(1719154787u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::GenerateHash - Could not get valid partition ID.");
			return null;
		}
		if (ProfileServiceApplicationID == Guid.Empty)
		{
			ULS.SendTraceTag(1719154788u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearcherInfo::GenerateHash - Could not get valid user profile service application ID.");
			return null;
		}
		if (hmac != null)
		{
			byte[] buffer = CombineByteArrays(new byte[4][]
			{
				ID.ToByteArray(),
				PartitionID.ToByteArray(),
				ProfileServiceApplicationID.ToByteArray(),
				UserID
			});
			SPMonitoredScope val = new SPMonitoredScope("SearcherInfo.ComputeHash");
			try
			{
				return hmac.ComputeHash(buffer);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return null;
	}

	private static byte[] HexStringToByteArray(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(1719154789u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::StringToByteArray - value passed is null or empty.");
			return new byte[0];
		}
		if (value.Length % 2 != 0)
		{
			ULS.SendTraceTag(1719154790u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearcherInfo::StringToByteArray - value '{0}' passed in does not have even number of characters.", value);
			return new byte[0];
		}
		byte[] array = new byte[value.Length / 2];
		for (int i = 0; i < value.Length; i += 2)
		{
			array[i / 2] = byte.Parse(value.Substring(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
		}
		return array;
	}

	private static byte[] CombineByteArrays(byte[][] arraysToCombine)
	{
		if (arraysToCombine == null || arraysToCombine.Length < 1)
		{
			return new byte[0];
		}
		int num = 0;
		foreach (byte[] array in arraysToCombine)
		{
			if (array != null && array.Length > 0)
			{
				num += array.Length;
			}
		}
		int num2 = 0;
		byte[] array2 = new byte[num];
		foreach (byte[] array3 in arraysToCombine)
		{
			if (array3 != null && array3.Length > 0)
			{
				Array.Copy(array3, 0, array2, num2, array3.Length);
				num2 += array3.Length;
			}
		}
		return array2;
	}

	private static bool ArrayCompare(byte[] arrayA, byte[] arrayB)
	{
		bool result;
		if (arrayA != null && arrayB != null)
		{
			if (arrayA.Length == arrayB.Length)
			{
				result = true;
				for (int i = 0; i < arrayA.Length; i++)
				{
					if (arrayA[i] != arrayB[i])
					{
						result = false;
						break;
					}
				}
			}
			else
			{
				result = false;
			}
		}
		else
		{
			result = false;
		}
		return result;
	}
}
