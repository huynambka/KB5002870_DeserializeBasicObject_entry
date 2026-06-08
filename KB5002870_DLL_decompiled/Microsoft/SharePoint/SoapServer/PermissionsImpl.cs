using System;
using System.Globalization;
using System.IO;
using System.Web.Services;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal class PermissionsImpl : SPBaseImpl, IPermissions
{
	private const int iMaxNumIdentifiers = 100;

	public PermissionsImpl(WebService webService)
		: base(webService)
	{
	}

	public string GetPermissionCollection(string strObjectName, string strObjectType)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		Globals.FilterNull(strObjectName);
		Globals.FilterBlank(strObjectType);
		SPWeb web = base.Web;
		string text = null;
		switch (strObjectType.ToLower(CultureInfo.InvariantCulture))
		{
		case "web":
			return "<GetPermissionCollection>" + web.Permissions.Xml + "</GetPermissionCollection>";
		case "list":
		{
			SPList sPList = GetSPList(web, strObjectName, bGetMetaData: false);
			if (sPList == null)
			{
				throw new ArgumentException();
			}
			return "<GetPermissionCollection>" + sPList.Permissions.Xml + "</GetPermissionCollection>";
		}
		default:
			throw new SPException(SPResource.GetString("SoapXmlObjectTypeError", new object[1] { "objectType" }));
		}
	}

	public void AddPermission(string strObjectName, string strObjectType, string strPermissionIdentifier, string strPermissionType, int permissionMask)
	{
		Globals.FilterNull(strObjectName);
		Globals.FilterBlank(strObjectType);
		Globals.FilterBlank(strPermissionType);
		SPWeb web = base.Web;
		SPPermissionCollection val = null;
		SPMember val2 = null;
		val = GetPerms(web, strObjectName, strObjectType);
		SPSite site = base.Site;
		val2 = GetMember(site, web, strPermissionIdentifier, strPermissionType);
		val.Add(val2, (SPRights)permissionMask);
	}

	public void AddPermissionCollection(string strObjectName, string strObjectType, string xePermissionsInfoXml)
	{
		Globals.FilterNull(strObjectName);
		Globals.FilterBlank(strObjectType);
		Globals.FilterBlank(xePermissionsInfoXml);
		SPWeb web = base.Web;
		SPPermissionCollection val = null;
		val = GetPerms(web, strObjectName, strObjectType);
		int iArraySize = 100;
		StringReader input = new StringReader(xePermissionsInfoXml);
		XmlTextReader reader = new XmlTextReader(input);
		reader.DtdProcessing = DtdProcessing.Prohibit;
		reader.WhitespaceHandling = WhitespaceHandling.Significant;
		bool flag = false;
		int num = 0;
		SPUserInfo[] Array = null;
		string[] Array2 = null;
		string[] Array3 = null;
		SPUserInfo[] array = null;
		string[] array2 = null;
		string[] array3 = null;
		int[] Array4 = null;
		int[] Array5 = null;
		int[] Array6 = null;
		SPRights[] array4 = null;
		SPRights[] array5 = null;
		SPRights[] array6 = null;
		while (!flag && reader.Read() && num < 1000)
		{
			num++;
			if (reader.NodeType == XmlNodeType.Element)
			{
				if (string.Compare(reader.Name, "Permissions", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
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
			if (reader.NodeType == XmlNodeType.Element)
			{
				flag = true;
			}
		}
		if (num >= 1000)
		{
			throw new ArgumentException();
		}
		if (string.Compare(reader.Name, "Users", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Globals.GetUserInfoArrayFromXML(ref reader, xePermissionsInfoXml, "Users", "User", ref iArraySize, out Array);
			array = (SPUserInfo[])(object)new SPUserInfo[iArraySize];
			System.Array.Copy(Array, array, iArraySize);
		}
		iArraySize = 100;
		if (string.Compare(reader.Name, "Groups", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Globals.GetStringArrayFromXML(ref reader, xePermissionsInfoXml, "Groups", "Group", "GroupName", ref iArraySize, out Array2);
			array2 = new string[iArraySize];
			System.Array.Copy(Array2, array2, iArraySize);
		}
		iArraySize = 100;
		if (string.Compare(reader.Name, "Roles", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Globals.GetStringArrayFromXML(ref reader, xePermissionsInfoXml, "Roles", "Role", "RoleName", ref iArraySize, out Array3);
			array3 = new string[iArraySize];
			System.Array.Copy(Array3, array3, iArraySize);
		}
		reader.Close();
		StringReader input2 = new StringReader(xePermissionsInfoXml);
		XmlTextReader reader2 = new XmlTextReader(input2);
		reader2.DtdProcessing = DtdProcessing.Prohibit;
		reader2.WhitespaceHandling = WhitespaceHandling.Significant;
		flag = false;
		while (!flag && reader2.Read() && num < 1000)
		{
			num++;
			if (reader2.NodeType == XmlNodeType.Element)
			{
				if (string.Compare(reader2.Name, "Permissions", ignoreCase: true, CultureInfo.InvariantCulture) != 0)
				{
					throw new ArgumentException();
				}
				flag = true;
			}
		}
		flag = false;
		while (!flag && reader2.Read() && num < 1000)
		{
			num++;
			if (reader2.NodeType == XmlNodeType.Element)
			{
				flag = true;
			}
		}
		if (num >= 1000)
		{
			throw new ArgumentException();
		}
		iArraySize = 100;
		if (string.Compare(reader2.Name, "Users", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Globals.GetIntArrayFromXML(ref reader2, xePermissionsInfoXml, "Users", "User", "PermissionMask", ref iArraySize, out Array4);
			array4 = ConvertIntToSPRights(Array4, iArraySize);
		}
		iArraySize = 100;
		if (string.Compare(reader2.Name, "Groups", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Globals.GetIntArrayFromXML(ref reader2, xePermissionsInfoXml, "Groups", "Group", "PermissionMask", ref iArraySize, out Array5);
			array5 = ConvertIntToSPRights(Array5, iArraySize);
		}
		iArraySize = 100;
		if (string.Compare(reader2.Name, "Roles", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			Globals.GetIntArrayFromXML(ref reader2, xePermissionsInfoXml, "Roles", "Role", "PermissionMask", ref iArraySize, out Array6);
			array6 = ConvertIntToSPRights(Array6, iArraySize);
		}
		reader2.Close();
		val.AddCollection(array, array4, array2, array5, array3, array6);
	}

	public void UpdatePermission(string strObjectName, string strObjectType, string strPermissionIdentifier, string strPermissionType, int permissionMask)
	{
		Globals.FilterNull(strObjectName);
		Globals.FilterBlank(strObjectType);
		Globals.FilterBlank(strPermissionType);
		SPWeb web = base.Web;
		SPPermissionCollection val = null;
		SPMember val2 = null;
		val = GetPerms(web, strObjectName, strObjectType);
		SPSite site = base.Site;
		val2 = GetMember(site, web, strPermissionIdentifier, strPermissionType);
		val[val2].PermissionMask = (SPRights)permissionMask;
	}

	public void RemovePermission(string strObjectName, string strObjectType, string strPermissionIdentifier, string strPermissionType)
	{
		Globals.FilterNull(strObjectName);
		Globals.FilterBlank(strObjectType);
		Globals.FilterBlank(strPermissionType);
		SPWeb web = base.Web;
		SPPermissionCollection val = null;
		SPMember val2 = null;
		val = GetPerms(web, strObjectName, strObjectType);
		SPSite site = base.Site;
		val2 = GetMember(site, web, strPermissionIdentifier, strPermissionType);
		val.Remove(val2);
	}

	public void RemovePermissionCollection(string strObjectName, string strObjectType, string xeMemberIdsXml)
	{
		Globals.FilterNull(strObjectName);
		Globals.FilterBlank(strObjectType);
		Globals.FilterBlank(xeMemberIdsXml);
		SPWeb web = base.Web;
		SPPermissionCollection val = null;
		val = GetPerms(web, strObjectName, strObjectType);
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetIntArrayFromXML(ref reader, xeMemberIdsXml, "Members", "Member", "ID", ref iArraySize, out var Array);
		int[] array = new int[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		val.RemoveCollection(array);
	}

	private SPPermissionCollection GetPerms(SPWeb myWeb, string strObjectName, string strObjectType)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SPPermissionCollection val = null;
		SPList val2 = null;
		switch (strObjectType.ToLower(CultureInfo.InvariantCulture))
		{
		case "web":
			return myWeb.Permissions;
		case "list":
			val2 = GetSPList(myWeb, strObjectName, bGetMetaData: false);
			if (val2 != null)
			{
				return val2.Permissions;
			}
			throw new ArgumentException();
		default:
			throw new SPException(SPResource.GetString("SoapXmlObjectTypeError", new object[1] { "objectType" }));
		}
	}

	private SPMember GetMember(SPSite mySite, SPWeb myWeb, string strPermissionIdentifier, string strPermissionType)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		SPMember val = null;
		return (SPMember)(strPermissionType.ToLower(CultureInfo.InvariantCulture) switch
		{
			"user" => myWeb.SiteUsers[strPermissionIdentifier], 
			"group" => myWeb.SiteGroups[strPermissionIdentifier], 
			"role" => myWeb.Roles[strPermissionIdentifier], 
			_ => throw new SPException(SPResource.GetString("SoapXmlOwnerTypeError", new object[1] { "permissionType" })), 
		});
	}

	private SPBasePermissions[] ConvertIntToSPBasePermissions(int[] iInput, int iSize)
	{
		SPBasePermissions[] array = (SPBasePermissions[])(object)new SPBasePermissions[iSize];
		for (int i = 0; i < iSize; i++)
		{
			array[i] = (SPBasePermissions)iInput[i];
		}
		return array;
	}

	private SPRights[] ConvertIntToSPRights(int[] iInput, int iSize)
	{
		SPRights[] array = (SPRights[])(object)new SPRights[iSize];
		for (int i = 0; i < iSize; i++)
		{
			array[i] = (SPRights)iInput[i];
		}
		return array;
	}
}
