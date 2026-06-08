using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards;

public class ODCData
{
	public const string CredentialIntegrated = "Integrated";

	public const string CredentialNone = "None";

	public const string CredentialStored = "Stored";

	private string connectionString = string.Empty;

	private string cube = string.Empty;

	private string credentialsMethod = string.Empty;

	private string sSOID = string.Empty;

	public string ConnectionString
	{
		get
		{
			return connectionString;
		}
		set
		{
			connectionString = value;
		}
	}

	public string Cube
	{
		get
		{
			return cube;
		}
		set
		{
			cube = value;
		}
	}

	public string CredentialsMethod
	{
		get
		{
			return credentialsMethod;
		}
		set
		{
			credentialsMethod = value;
		}
	}

	public string SSOID
	{
		get
		{
			return sSOID;
		}
		set
		{
			sSOID = value;
		}
	}

	public static int Compare(ODCData data1, ODCData data2)
	{
		int num = 0;
		if (data1 == null && data2 == null)
		{
			return 0;
		}
		if (data1 == null && data2 != null)
		{
			return 1;
		}
		if (data1 != null && data2 == null)
		{
			return -1;
		}
		return string.Compare(data1.ConnectionString, data2.ConnectionString, StringComparison.OrdinalIgnoreCase);
	}

	internal static ODCData GetODCData(string filename)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		string fileContent = null;
		try
		{
			string asAbsoluteUrl = SPSHelper.GetAsAbsoluteUrl(SPHttpUtility.UrlPathDecode(filename, false));
			if (!SPSHelper.CheckDomainCompatability(asAbsoluteUrl))
			{
				string text = ((SPContext.Current == null) ? ClientResources.GetString("EmptyValue") : SPContext.Current.Site.Url);
				string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_DomainCompatabilityFailed"), new object[2] { asAbsoluteUrl, text });
				throw new BpmException(msg, ErrorCode.IncompatibleSiteDomain);
			}
			SPSite val = new SPSite(asAbsoluteUrl);
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					object obj = val2.GetObject(filename);
					SPListItem val3 = (SPListItem)((obj is SPListItem) ? obj : null);
					SPFile val4 = (SPFile)((val3 != null) ? val3.File : ((obj is SPFile) ? obj : null));
					if (val4 == null || val4.Length > 1000000)
					{
						throw new ArgumentException(ClientResources.GetString("ODCNotValid_Error_Text"));
					}
					fileContent = val2.GetFileAsString(filename);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (SPException)
		{
			throw new ArgumentException(ClientResources.GetString("ODCNotExist_Error_Text"));
		}
		catch (FileNotFoundException)
		{
			throw new ArgumentException(ClientResources.GetString("ODCNotExist_Error_Text"));
		}
		catch (UriFormatException)
		{
			throw new ArgumentException(ClientResources.GetString("ODCNotExist_Error_Text"));
		}
		return GetODCDataFromString(fileContent, filename);
	}

	public static ODCData GetODCDataFromString(string fileContent, string filename)
	{
		if (string.IsNullOrEmpty(fileContent))
		{
			throw new ArgumentNullException("fileContent");
		}
		ODCData oDCData = new ODCData();
		int num = fileContent.IndexOf("<xml id=msodc>", StringComparison.Ordinal);
		int num2 = 14;
		if (num < 0)
		{
			num = fileContent.IndexOf("<xml id=\"msodc\">", StringComparison.Ordinal);
			if (num < 0)
			{
				num = fileContent.IndexOf("<xml id='msodc'>", StringComparison.Ordinal);
			}
			num2 = 16;
			if (num < 0)
			{
				throw new ArgumentException(ClientResources.GetString("ODCNotValid_Error_Text"));
			}
		}
		int num3 = fileContent.IndexOf("</xml>", num, StringComparison.Ordinal);
		if (num3 < 0)
		{
			throw new ArgumentException(ClientResources.GetString("ODCNotValid_Error_Text"));
		}
		string s = fileContent.Substring(num + num2, num3 - (num + num2));
		try
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.Element)
				{
					continue;
				}
				if (string.Compare(xmlTextReader.Name, "odc:ConnectionString", StringComparison.OrdinalIgnoreCase) == 0)
				{
					oDCData.ConnectionString = readValue(xmlTextReader);
				}
				else if (string.Compare(xmlTextReader.Name, "odc:CommandType", StringComparison.OrdinalIgnoreCase) == 0)
				{
					string text = readValue(xmlTextReader);
					if (text != "Cube")
					{
						throw new ArgumentException(ClientResources.GetString("ODCNoCubeSpecified_Error_Text"));
					}
				}
				else if (string.Compare(xmlTextReader.Name, "odc:CommandText", StringComparison.OrdinalIgnoreCase) == 0)
				{
					oDCData.Cube = readValue(xmlTextReader);
				}
				else if (string.Compare(xmlTextReader.Name, "odc:CredentialsMethod", StringComparison.OrdinalIgnoreCase) == 0)
				{
					oDCData.CredentialsMethod = readValue(xmlTextReader);
					if (oDCData.CredentialsMethod != "None" && oDCData.CredentialsMethod != "Integrated" && oDCData.CredentialsMethod != "Stored")
					{
						throw new ArgumentException(ClientResources.GetString("ODCCredentialsMethodNotSupported_Error_Text"));
					}
				}
				else if (string.Compare(xmlTextReader.Name, "odc:SSOApplicationID", StringComparison.OrdinalIgnoreCase) == 0)
				{
					oDCData.SSOID = readValue(xmlTextReader);
				}
			}
		}
		catch (XmlException ex)
		{
			throw new ArgumentException(ex.Message);
		}
		if (string.IsNullOrEmpty(oDCData.CredentialsMethod))
		{
			oDCData.CredentialsMethod = "Integrated";
		}
		else if (oDCData.CredentialsMethod == "Stored" && string.IsNullOrEmpty(oDCData.SSOID))
		{
			throw new ArgumentException(ClientResources.GetString("ODCSSOIDMissing_Error_Text"));
		}
		return oDCData;
	}

	private static string readValue(XmlTextReader xmlReader)
	{
		if (xmlReader.Read() && xmlReader.NodeType == XmlNodeType.Text)
		{
			return xmlReader.Value;
		}
		return null;
	}

	public static DataSource CreatePPSDataSourceFromODC(string filepath)
	{
		ODCData oDCData = GetODCData(filepath);
		DataSource dataSource = new DataSource();
		dataSource.SourceName = "ADOMD.NET";
		dataSource.ConnectionString = oDCData.ConnectionString;
		dataSource.UseConnectionString = true;
		dataSource.CubeName = oDCData.Cube;
		return dataSource;
	}
}
