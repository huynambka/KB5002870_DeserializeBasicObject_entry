using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.SharePoint.WorkflowActions;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class Contact
{
	private string m_loginName;

	private string m_displayName;

	private string m_emailAddress;

	private SPPrincipalType m_principalType;

	private int m_principalId;

	[NonSerialized]
	private SPPrincipal m_principal;

	public string LoginName => m_loginName;

	public string DisplayName => m_displayName;

	public string EmailAddress => m_emailAddress;

	public SPPrincipalType PrincipalType => m_principalType;

	public int PrincipalID => m_principalId;

	public bool IsCollection => (m_principalType & 0xE) != 0;

	public bool IsSPUser => PrincipalTypeIsSPUser(m_principalType);

	public string Xml => ToPersonXml(this, usePartnerControlsNamespace: false);

	private Contact()
	{
		m_principalId = -1;
	}

	public bool Equals(Contact c)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (c == null)
		{
			return false;
		}
		if (IsSPUser == c.IsSPUser && IsCollection == c.IsCollection && PrincipalID == c.PrincipalID && PrincipalType == c.PrincipalType)
		{
			if (!string.IsNullOrEmpty(LoginName))
			{
				return LoginName == c.LoginName;
			}
			return EmailAddress == c.EmailAddress;
		}
		return false;
	}

	public static Contact FromName(string name, SPWeb web)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPPrincipalInfo val = SPUtility.ResolvePrincipal(web, name, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
		if (val != null)
		{
			Contact contact = new Contact();
			contact.InitFromPrincipalInfo(val);
			if (contact.m_principalId == -1 && ((int)val.PrincipalType == 1 || (int)val.PrincipalType == 4))
			{
				web.SiteUsers.Add(contact.m_loginName, contact.m_emailAddress, contact.m_displayName, (string)null);
				SPUser val2 = web.SiteUsers[contact.m_loginName];
				contact.m_principalId = ((SPMember)val2).ID;
			}
			return contact;
		}
		if (name.IndexOf('@') >= 0)
		{
			Contact contact = new Contact();
			contact.m_displayName = name;
			contact.m_emailAddress = name;
			contact.m_principalType = (SPPrincipalType)0;
			return contact;
		}
		return null;
	}

	public static Contact FromPrincipalInfo(SPPrincipalInfo pi)
	{
		Contact contact = new Contact();
		contact.InitFromPrincipalInfo(pi);
		return contact;
	}

	public static Contact FromPrincipal(SPPrincipal principal)
	{
		Contact contact = new Contact();
		contact.InitFromPrincipal(principal);
		return contact;
	}

	public static Contact FromPrincipalID(int id, SPWeb web)
	{
		try
		{
			SPUser byID = web.SiteUsers.GetByID(id);
			return FromPrincipal((SPPrincipal)(object)byID);
		}
		catch
		{
		}
		try
		{
			SPGroup byID2 = web.SiteGroups.GetByID(id);
			return FromPrincipal((SPPrincipal)(object)byID2);
		}
		catch
		{
		}
		return null;
	}

	public static Contact FromSharePointUserString(string strId, SPWeb web)
	{
		int num = strId.IndexOf(";#");
		if (num >= 0)
		{
			strId = strId.Remove(num);
		}
		int id = Convert.ToInt32(strId, CultureInfo.InvariantCulture);
		return FromPrincipalID(id, web);
	}

	public static Contact FromDisplayNameAndEmailAddress(string name, string email)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Contact contact = new Contact();
		contact.m_displayName = name;
		contact.m_emailAddress = email;
		contact.m_principalType = (SPPrincipalType)0;
		return contact;
	}

	private void InitFromPrincipalInfo(SPPrincipalInfo pi)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (pi == null)
		{
			throw new ArgumentNullException();
		}
		m_loginName = pi.LoginName;
		m_displayName = pi.DisplayName;
		m_emailAddress = pi.Email;
		m_principalType = pi.PrincipalType;
		m_principalId = pi.PrincipalId;
		if (string.IsNullOrEmpty(m_displayName))
		{
			m_displayName = m_loginName;
		}
	}

	private void InitFromPrincipal(SPPrincipal principal)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (principal == null)
		{
			throw new ArgumentNullException();
		}
		if (principal is SPUser)
		{
			SPUser val = (SPUser)principal;
			m_loginName = ((SPPrincipal)val).LoginName;
			m_displayName = ((SPPrincipal)val).Name;
			m_emailAddress = val.Email;
			m_principalType = (SPPrincipalType)((!val.IsDomainGroup) ? 1 : 4);
		}
		else
		{
			SPGroup val2 = (SPGroup)principal;
			m_loginName = ((SPPrincipal)val2).Name;
			m_displayName = ((SPPrincipal)val2).Name;
			m_emailAddress = val2.DistributionGroupEmail;
			m_principalType = (SPPrincipalType)8;
		}
		m_principal = principal;
		m_principalId = ((SPMember)principal).ID;
		if (string.IsNullOrEmpty(m_displayName))
		{
			m_displayName = m_loginName;
		}
	}

	public SPPrincipal GetPrincipal(SPWeb web)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (m_principal != null)
		{
			return m_principal;
		}
		if (m_principalId != -1)
		{
			if ((int)m_principalType == 8)
			{
				m_principal = (SPPrincipal)(object)web.SiteGroups.GetByID(m_principalId);
			}
			else
			{
				m_principal = (SPPrincipal)(object)web.SiteUsers.GetByID(m_principalId);
			}
			return m_principal;
		}
		if (!CanCreatePrincipal(m_principalType))
		{
			return null;
		}
		web.SiteUsers.Add(m_loginName, m_emailAddress, m_displayName, (string)null);
		InitFromPrincipal((SPPrincipal)(object)web.SiteUsers[m_loginName]);
		return m_principal;
	}

	public static string ToPersonXml(Contact contact)
	{
		return ToPersonXml(contact, usePartnerControlsNamespace: true);
	}

	internal static string ToPersonXml(Contact contact, bool usePartnerControlsNamespace)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected I4, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		if (contact == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string arg;
		string value;
		if (usePartnerControlsNamespace)
		{
			arg = "pc";
			value = "<pc:Person xmlns:pc=\"http://schemas.microsoft.com/office/infopath/2007/PartnerControls\">";
		}
		else
		{
			arg = "my";
			value = "<my:Person xmlns:my=\"http://schemas.microsoft.com/office/infopath/2003/myXSD\">";
		}
		stringBuilder.Append(value);
		stringBuilder.AppendFormat("<{0}:DisplayName>", arg);
		stringBuilder.Append(XmlUtil.XmlValueEncode(contact.DisplayName));
		stringBuilder.AppendFormat("</{0}:DisplayName>", arg);
		if ((int)contact.PrincipalType != 0)
		{
			stringBuilder.AppendFormat("<{0}:AccountId>", arg);
			stringBuilder.Append(XmlUtil.XmlValueEncode(contact.LoginName));
			stringBuilder.AppendFormat("</{0}:AccountId>", arg);
			stringBuilder.AppendFormat("<{0}:AccountType>", arg);
			SPPrincipalType principalType = contact.PrincipalType;
			switch (principalType - 1)
			{
			default:
				if ((int)principalType == 8)
				{
					stringBuilder.Append("SharePointGroup");
				}
				break;
			case 0:
				stringBuilder.Append("User");
				break;
			case 1:
				stringBuilder.Append("DistributionList");
				break;
			case 3:
				stringBuilder.Append("SecurityGroup");
				break;
			case 2:
				break;
			}
			stringBuilder.AppendFormat("</{0}:AccountType>", arg);
		}
		else
		{
			stringBuilder.AppendFormat("<{0}:AccountId>", arg);
			stringBuilder.Append(XmlUtil.XmlValueEncode(contact.EmailAddress));
			stringBuilder.AppendFormat("</{0}:AccountId>", arg);
			stringBuilder.AppendFormat("<{0}:AccountType>SmtpAddress</{0}:AccountType>", arg);
		}
		stringBuilder.AppendFormat("</{0}:Person>", arg);
		return stringBuilder.ToString();
	}

	private static bool CanCreatePrincipal(SPPrincipalType principalType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PrincipalTypeIsSPUser(principalType);
	}

	public static bool PrincipalTypeIsSPUser(SPPrincipalType principalType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		return (principalType & 5) != 0;
	}

	public static Contact[] ToContacts(string inputXml, SPWeb web)
	{
		List<Contact> list = new List<Contact>();
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<DummyRoot>" + inputXml + "</DummyRoot>"));
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
		xmlTextReader.Read();
		while (!xmlTextReader.EOF)
		{
			xmlTextReader.Read();
			if (!xmlTextReader.IsStartElement())
			{
				continue;
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			XmlReader xmlReader = xmlTextReader.ReadSubtree();
			xmlReader.Read();
			while (!xmlReader.EOF)
			{
				if (xmlReader.IsStartElement() && xmlReader.LocalName == "DisplayName")
				{
					text2 = xmlReader.ReadString();
				}
				else if (xmlReader.IsStartElement() && xmlReader.LocalName == "AccountId")
				{
					text = xmlReader.ReadString();
				}
				else if (xmlReader.IsStartElement() && xmlReader.LocalName == "AccountType")
				{
					text3 = xmlReader.ReadString();
				}
				xmlReader.Read();
			}
			if (!string.IsNullOrEmpty(text))
			{
				text2 = (string.IsNullOrEmpty(text2) ? text : text2.Trim());
				text3 = (string.IsNullOrEmpty(text3) ? string.Empty : text3.Trim());
				if (text3.Equals("SmtpAddress") || web == null)
				{
					list.Add(FromDisplayNameAndEmailAddress(text2, text));
				}
				else
				{
					list.Add(FromName(text, web));
				}
			}
		}
		return list.ToArray();
	}

	public static Contact[] ExpandGroups(SPWeb web, Contact[] reviewers, int maxCount, out bool reachedMaxCount)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		if (maxCount < 0)
		{
			reachedMaxCount = true;
			return null;
		}
		List<Contact> list = new List<Contact>();
		Dictionary<string, SPPrincipalInfo> dictionary = new Dictionary<string, SPPrincipalInfo>();
		reachedMaxCount = false;
		foreach (Contact contact in reviewers)
		{
			if (contact.IsCollection)
			{
				if ((int)contact.PrincipalType == 8)
				{
					SPGroup byID = web.SiteGroups.GetByID(contact.PrincipalID);
					foreach (SPPrincipal item in (SPBaseCollection)byID.Users)
					{
						SPPrincipal principal = item;
						list.Add(FromPrincipal(principal));
					}
				}
				else
				{
					dictionary.Clear();
					ExpandGroupRecursively(web, contact.LoginName, dictionary, maxCount - list.Count, out reachedMaxCount);
					foreach (SPPrincipalInfo value in dictionary.Values)
					{
						list.Add(FromPrincipalInfo(value));
					}
				}
			}
			else
			{
				list.Add(contact);
			}
			if (list.Count > maxCount)
			{
				reachedMaxCount = true;
				break;
			}
		}
		return list.ToArray();
	}

	private static void ExpandGroupRecursively(SPWeb web, string groupName, Dictionary<string, SPPrincipalInfo> dict, int maxCount, out bool reachedMaxCount)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		reachedMaxCount = false;
		SPPrincipalInfo[] principalsInGroup = SPUtility.GetPrincipalsInGroup(web, groupName, maxCount, ref reachedMaxCount);
		if (principalsInGroup == null)
		{
			return;
		}
		SPPrincipalInfo[] array = principalsInGroup;
		foreach (SPPrincipalInfo val in array)
		{
			if ((int)val.PrincipalType == 4 || (int)val.PrincipalType == 2)
			{
				ExpandGroupRecursively(web, val.LoginName, dict, maxCount, out reachedMaxCount);
			}
			else
			{
				dict[val.LoginName] = val;
			}
			if (dict.Count > maxCount)
			{
				reachedMaxCount = true;
				break;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool IsPersonXml(object val)
	{
		string text = val as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim();
			if (text.StartsWith("<pc:Person", StringComparison.Ordinal) || text.StartsWith("<my:Person", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	internal static int GetPrincipalIdFromPersonXml(string val, SPWeb web)
	{
		if (string.IsNullOrEmpty(val))
		{
			throw new ArgumentException("val");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		Contact[] array = ToContacts(val, web);
		if (array.Length > 0 && array[0] != null)
		{
			return array[0].PrincipalID;
		}
		return -1;
	}

	internal static string GetSharePointUserStringFromPersonXml(string personXml, SPWeb web)
	{
		if (string.IsNullOrEmpty(personXml))
		{
			return string.Empty;
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		Contact[] array = ToContacts(personXml, web);
		Contact[] array2 = array;
		foreach (Contact contact in array2)
		{
			if (contact != null && contact.PrincipalID > 0)
			{
				if (flag)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(contact.PrincipalID + ";#" + contact.DisplayName.Replace(";", ";;"));
				flag = true;
			}
		}
		return stringBuilder.ToString();
	}
}
