using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class VersionsImpl : SPBaseImpl, IVersions
{
	private class VersionComparer : IComparer
	{
		int IComparer.Compare(object o1, object o2)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			return ((SPFileVersion)o1).ID.CompareTo(((SPFileVersion)o2).ID);
		}
	}

	private Dictionary<string, string> m_loginToDisplayName = new Dictionary<string, string>();

	private static Guid FileNameKillSwitchId = new Guid("d9d959c1-f9e6-49ae-8583-bca57f65f27a");

	public VersionsImpl(WebService webService)
		: base(webService)
	{
	}

	private SPFile GetFileFromName(string filename, UrlMetadata urlMetadata)
	{
		int num = filename.IndexOf("_vti_history/");
		string text;
		if (num == -1)
		{
			text = filename;
		}
		else
		{
			num = filename.IndexOf('/', num + 13);
			text = filename.Substring(num + 1);
		}
		if (!SPKillSwitch.IsActivated(FileNameKillSwitchId, "9/27/2017", "SNAP_VersionsAsmxFileNameFix"))
		{
			SPResourcePath val = ((urlMetadata != null && urlMetadata.IsResourcePath) ? SPResourcePath.FromDecodedUrl(text) : SPResourcePath.FromLegacyUrl(text));
			return base.Web.GetFile(val);
		}
		SPResourcePath val2 = ((urlMetadata != null && urlMetadata.IsResourcePath) ? SPResourcePath.FromDecodedUrl(filename) : SPResourcePath.FromLegacyUrl(filename));
		return base.Web.GetFile(val2);
	}

	private SPChunkedStringBuffer ResultList(SPFile file)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPList documentLibrary = (SPList)(object)file.DocumentLibrary;
		string text;
		string value;
		string value2;
		if (documentLibrary != null)
		{
			text = documentLibrary.ID.ToString("B").ToUpper();
			value = (documentLibrary.EnableVersioning ? "1" : "0");
			value2 = SPUtility.GetWebLayoutsFolder(base.Web) + "LstSetng.aspx?List=" + text;
		}
		else
		{
			text = Guid.Empty.ToString("B").ToUpper();
			value = "0";
			value2 = SPUtility.GetWebLayoutsFolder(base.Web) + "Error.aspx?ErrorId=VersioningNotSupported";
		}
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("results");
			((XmlWriter)(object)val2).WriteAttributeString("xmlns", "http://schemas.microsoft.com/sharepoint/soap/");
			((XmlWriter)(object)val2).WriteStartElement("list");
			((XmlWriter)(object)val2).WriteAttributeString("id", text);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).WriteStartElement("versioning");
			((XmlWriter)(object)val2).WriteAttributeString("enabled", value);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).WriteStartElement("settings");
			((XmlWriter)(object)val2).WriteAttributeString("url", value2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).WriteStartElement("result");
			((XmlWriter)(object)val2).WriteAttributeString("version", "@" + file.UIVersionLabel);
			((XmlWriter)(object)val2).WriteAttributeString("url", base.Web.Url + "/" + file.Url);
			((XmlWriter)(object)val2).WriteAttributeString("created", SPUtility.FormatDate(base.Web, file.TimeLastModified, (SPDateFormat)0));
			((XmlWriter)(object)val2).WriteAttributeString("createdRaw", SPUtility.CreateISO8601DateTimeFromSystemDateTime(file.TimeLastModified));
			string displayName = null;
			string text2 = (string)file.Properties["vti_modifiedby"];
			((XmlWriter)(object)val2).WriteAttributeString("createdBy", text2);
			if (GetDisplayNameFromFile(file, text2, out displayName))
			{
				((XmlWriter)(object)val2).WriteAttributeString("createdByName", displayName);
			}
			((XmlWriter)(object)val2).WriteAttributeString("size", file.Length.ToString());
			((XmlWriter)(object)val2).WriteAttributeString("comments", file.CheckInComment);
			((XmlWriter)(object)val2).WriteEndElement();
			SPFileVersionCollection versions = file.Versions;
			ArrayList arrayList = new ArrayList();
			foreach (SPFileVersion item in (SPBaseCollection)versions)
			{
				SPFileVersion value3 = item;
				arrayList.Add(value3);
			}
			arrayList.Sort(new VersionComparer());
			foreach (SPFileVersion item2 in arrayList)
			{
				SPFileVersion val3 = item2;
				((XmlWriter)(object)val2).WriteStartElement("result");
				((XmlWriter)(object)val2).WriteAttributeString("version", val3.VersionLabel);
				((XmlWriter)(object)val2).WriteAttributeString("url", base.Web.Url + "/" + val3.Url);
				((XmlWriter)(object)val2).WriteAttributeString("created", SPUtility.FormatDate(base.Web, val3.Created, (SPDateFormat)0));
				((XmlWriter)(object)val2).WriteAttributeString("createdRaw", SPUtility.CreateISO8601DateTimeFromSystemDateTime(val3.Created));
				displayName = null;
				text2 = (string)val3.Properties["vti_modifiedby"];
				((XmlWriter)(object)val2).WriteAttributeString("createdBy", text2);
				if (GetDisplayNameFromVersion(val3, text2, out displayName))
				{
					((XmlWriter)(object)val2).WriteAttributeString("createdByName", displayName);
				}
				((XmlWriter)(object)val2).WriteAttributeString("size", val3.Length.ToString());
				((XmlWriter)(object)val2).WriteAttributeString("comments", val3.CheckInComment);
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private bool GetDisplayNameFromFile(SPFile file, string loginName, out string displayName)
	{
		if (m_loginToDisplayName.TryGetValue(loginName, out displayName))
		{
			return true;
		}
		try
		{
			displayName = ((SPPrincipal)file.ModifiedBy).Name;
		}
		catch
		{
			return false;
		}
		if (!string.IsNullOrEmpty(displayName))
		{
			m_loginToDisplayName[loginName] = displayName;
			return true;
		}
		return false;
	}

	private bool GetDisplayNameFromVersion(SPFileVersion version, string loginName, out string displayName)
	{
		if (m_loginToDisplayName.TryGetValue(loginName, out displayName))
		{
			return true;
		}
		try
		{
			displayName = ((SPPrincipal)version.CreatedBy).Name;
		}
		catch
		{
			return false;
		}
		if (!string.IsNullOrEmpty(displayName))
		{
			m_loginToDisplayName[loginName] = displayName;
			return true;
		}
		return false;
	}

	public SPChunkedStringBuffer GetVersions(string fileName, UrlMetadata urlMetadata)
	{
		SPFile fileFromName = GetFileFromName(fileName, urlMetadata);
		return ResultList(fileFromName);
	}

	public SPChunkedStringBuffer RestoreVersion(string fileName, string fileVersion, UrlMetadata urlMetadata)
	{
		SPFile fileFromName = GetFileFromName(fileName, urlMetadata);
		fileFromName.Versions.RestoreByLabel(fileVersion);
		return ResultList(fileFromName);
	}

	public SPChunkedStringBuffer DeleteVersion(string fileName, string fileVersion, UrlMetadata urlMetadata)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		SPFile fileFromName = GetFileFromName(fileName, urlMetadata);
		SPFileVersion versionFromLabel = fileFromName.Versions.GetVersionFromLabel(fileVersion);
		if (versionFromLabel != null)
		{
			if (base.Site.WebApplication.RecycleBinEnabled)
			{
				versionFromLabel.Recycle();
			}
			else
			{
				versionFromLabel.Delete();
			}
			return ResultList(fileFromName);
		}
		throw new SPException(SPResource.GetString("VersionMissingError", new object[0]));
	}

	public SPChunkedStringBuffer DeleteAllVersions(string fileName, UrlMetadata urlMetadata)
	{
		SPFile fileFromName = GetFileFromName(fileName, urlMetadata);
		if (base.Site.WebApplication.RecycleBinEnabled)
		{
			fileFromName.Versions.RecycleAll();
		}
		else
		{
			fileFromName.Versions.DeleteAll();
		}
		return ResultList(fileFromName);
	}
}
