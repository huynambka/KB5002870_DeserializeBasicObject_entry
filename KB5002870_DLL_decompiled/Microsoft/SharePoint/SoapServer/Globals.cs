using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.SoapServer;

internal class Globals
{
	internal const string ListNamespace = "http://schemas.microsoft.com/sharepoint/soap/";

	internal const string DirectoryNamespace = "http://schemas.microsoft.com/sharepoint/soap/directory/";

	internal const string strHandlerWebKey = "HttpHandlerSPWeb";

	internal const string strHandlerSiteKey = "HttpHandlerSPSite";

	internal const int iMaxNumReads = 1000;

	internal const string strUser = "User";

	internal const string strUsers = "Users";

	internal const string strGroup = "Group";

	internal const string strGroups = "Groups";

	internal const string strRole = "Role";

	internal const string strRoles = "Roles";

	internal const string strPermissions = "Permissions";

	internal const string strLoginName = "LoginName";

	internal const string strGroupName = "GroupName";

	internal const string strRoleName = "RoleName";

	internal const string strEmail = "Email";

	internal const string strPermissionMask = "PermissionMask";

	internal const string strMembers = "Members";

	internal const string strMember = "Member";

	internal const string strID = "ID";

	internal const string strOwnerType = "ownerType";

	internal const string strObjectType = "objectType";

	internal const string strPermissionType = "permissionType";

	public static void DebugWrite2Log(string msg)
	{
		ULS.SendTraceTag(964195191u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "SOAP exception: {0}", new object[1] { msg });
	}

	public static void DebugWrite2Log(Exception e)
	{
		DebugWrite2Log(e.ToString());
	}

	public static void GetStringArrayFromXML(ref XmlTextReader reader, string strXml, string strMainElementName, string strElementName, string strPropertyName, ref int iArraySize, out string[] Array)
	{
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = false;
		int num2 = 0;
		FilterBlank(strXml);
		FilterBlank(strMainElementName);
		FilterBlank(strElementName);
		FilterBlank(strPropertyName);
		if (iArraySize <= 0)
		{
			iArraySize = 100;
		}
		Array = new string[iArraySize];
		if (reader == null)
		{
			StringReader input = new StringReader(strXml);
			reader = new XmlTextReader(input);
			reader.DtdProcessing = DtdProcessing.Prohibit;
			reader.WhitespaceHandling = WhitespaceHandling.Significant;
		}
		else if (reader.NodeType == XmlNodeType.Element)
		{
			if (string.Compare(reader.Name, strMainElementName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				throw new ArgumentException();
			}
			flag = true;
		}
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType == XmlNodeType.Element)
			{
				if (string.Compare(reader.Name, strMainElementName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					throw new ArgumentException();
				}
				flag = true;
			}
		}
		flag = false;
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			if (string.Compare(reader.Name, strElementName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				if (num2 >= iArraySize)
				{
					break;
				}
				if (reader.HasAttributes)
				{
					while (reader.MoveToNextAttribute())
					{
						if (string.Compare(reader.Name, strPropertyName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							Array[num2] = reader.Value;
						}
					}
				}
				num2++;
			}
			else
			{
				flag = true;
			}
		}
		if ((num >= 1000 || num2 >= iArraySize) && !reader.EOF)
		{
			throw new SPException(SPResource.GetString("RequestTooLarge", new object[1] { iArraySize }));
		}
		iArraySize = num2;
	}

	public static void GetUserInfoArrayFromXML(ref XmlTextReader reader, string strXml, string strMainElementName, string strElementName, ref int iArraySize, out SPUserInfo[] Array)
	{
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = false;
		int num2 = 0;
		FilterBlank(strXml);
		FilterBlank(strMainElementName);
		FilterBlank(strElementName);
		if (iArraySize <= 0)
		{
			iArraySize = 100;
		}
		Array = (SPUserInfo[])(object)new SPUserInfo[iArraySize];
		if (reader == null)
		{
			StringReader input = new StringReader(strXml);
			reader = new XmlTextReader(input);
			reader.DtdProcessing = DtdProcessing.Prohibit;
			reader.WhitespaceHandling = WhitespaceHandling.Significant;
		}
		else if (reader.NodeType == XmlNodeType.Element)
		{
			if (string.Compare(reader.Name, strMainElementName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				throw new ArgumentException();
			}
			flag = true;
		}
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType == XmlNodeType.Element)
			{
				if (string.Compare(reader.Name, strMainElementName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					throw new ArgumentException();
				}
				flag = true;
			}
		}
		flag = false;
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			if (string.Compare(reader.Name, strElementName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				if (num2 >= iArraySize)
				{
					break;
				}
				if (reader.HasAttributes)
				{
					while (reader.MoveToNextAttribute())
					{
						switch (reader.Name.ToLower(CultureInfo.InvariantCulture))
						{
						case "loginname":
							Array[num2].LoginName = reader.Value;
							break;
						case "name":
							Array[num2].Name = reader.Value;
							break;
						case "email":
							Array[num2].Email = reader.Value;
							break;
						case "notes":
							Array[num2].Notes = reader.Value;
							break;
						}
					}
				}
				num2++;
			}
			else
			{
				flag = true;
			}
		}
		if ((num >= 1000 || num2 >= iArraySize) && !reader.EOF)
		{
			throw new SPException(SPResource.GetString("RequestTooLarge", new object[1] { iArraySize }));
		}
		iArraySize = num2;
	}

	public static void GetIntArrayFromXML(ref XmlTextReader reader, string strXml, string strMainElementName, string strElementName, string strPropertyName, ref int iArraySize, out int[] Array)
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		bool flag = false;
		int num2 = 0;
		FilterBlank(strXml);
		FilterBlank(strMainElementName);
		FilterBlank(strElementName);
		FilterBlank(strPropertyName);
		if (iArraySize <= 0)
		{
			iArraySize = 100;
		}
		Array = new int[iArraySize];
		if (reader == null)
		{
			StringReader input = new StringReader(strXml);
			reader = new XmlTextReader(input);
			reader.DtdProcessing = DtdProcessing.Prohibit;
			reader.WhitespaceHandling = WhitespaceHandling.Significant;
		}
		else if (reader.NodeType == XmlNodeType.Element)
		{
			if (string.Compare(reader.Name, strMainElementName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
			{
				throw new ArgumentException();
			}
			flag = true;
		}
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType == XmlNodeType.Element)
			{
				if (string.Compare(reader.Name, strMainElementName, ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					throw new ArgumentException();
				}
				flag = true;
			}
		}
		flag = false;
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			if (string.Compare(reader.Name, strElementName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				if (num2 >= iArraySize)
				{
					break;
				}
				if (reader.HasAttributes)
				{
					while (reader.MoveToNextAttribute())
					{
						if (string.Compare(reader.Name, strPropertyName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
						{
							Array[num2] = Convert.ToInt32(reader.Value);
						}
					}
				}
				num2++;
			}
			else
			{
				flag = true;
			}
		}
		if ((num >= 1000 || num2 >= iArraySize) && !reader.EOF)
		{
			throw new SPException(SPResource.GetString("RequestTooLarge", new object[1] { iArraySize }));
		}
		iArraySize = num2;
	}

	internal static void FilterNull(object InputObject)
	{
		if (InputObject == null)
		{
			throw new ArgumentException();
		}
	}

	internal static void FilterBlank(string InputString)
	{
		if (string.IsNullOrEmpty(InputString) || InputString.Trim() == "")
		{
			throw new ArgumentException();
		}
	}
}
