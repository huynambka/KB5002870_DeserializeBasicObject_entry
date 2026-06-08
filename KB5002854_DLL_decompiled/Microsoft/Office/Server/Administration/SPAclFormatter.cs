using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Administration;

internal sealed class SPAclFormatter
{
	private const string SerializedVersion = "1.0";

	private const string AclElement = "acl";

	private const string VersionAttribute = "version";

	private const string AceElement = "ace";

	private const string IdentityNameAttribute = "identityName";

	private const string DisplayNameAttribute = "displayName";

	private const string SidAttribute = "sid";

	private const string BinaryIdAttribute = "binaryId";

	private const string BinaryIdTypeAttribute = "binaryIdType";

	private const string AllowRightsAttribute = "allowRights";

	private const string DenyRightsAttribute = "denyRights";

	public string Serialize<TRights>(SPAcl<TRights> acl)
	{
		if (acl == null)
		{
			return null;
		}
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		using (XmlWriter xmlWriter = new XmlTextWriter(stringWriter))
		{
			Serialize<TRights>(xmlWriter, acl);
		}
		return stringWriter.ToString();
	}

	private void Serialize<TRights>(XmlWriter xmlWriter, SPAcl<TRights> acl)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected I4, but got Unknown
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if (acl == null)
		{
			return;
		}
		try
		{
			xmlWriter.WriteStartElement("acl");
			xmlWriter.WriteAttributeString("version", "1.0");
			foreach (SPAce<TRights> item in acl)
			{
				xmlWriter.WriteStartElement("ace");
				xmlWriter.WriteAttributeString("identityName", item.PrincipalName);
				xmlWriter.WriteAttributeString("displayName", item.DisplayName);
				xmlWriter.WriteAttributeString("sid", (item.RawSid == null) ? string.Empty : Convert.ToBase64String(item.RawSid));
				xmlWriter.WriteAttributeString("binaryIdType", Convert.ToString((int)item.BinaryIdType, CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("binaryId", Convert.ToBase64String(item.BinaryId, Base64FormattingOptions.None));
				xmlWriter.WriteAttributeString("allowRights", ((ulong)(object)item.GrantRightsMask).ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("denyRights", ((ulong)(object)item.DenyRightsMask).ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1634366520u, ULSCat.msoulscat_OSRV_SharedServices, ex, "An unexpected exception occurred while serializing an SPAcl of type '{0}'.\r\n{1}", (acl == null) ? "(null)" : ((object)acl).GetType().ToString(), ex.ToString());
			throw;
		}
	}

	public SPAcl<TRights> Deserialize<TRights>(string serializedAcl)
	{
		SPAcl<TRights> val = new SPAcl<TRights>();
		if (serializedAcl != null)
		{
			using StringReader input = new StringReader(serializedAcl);
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			Deserialize<TRights>(xmlTextReader, val);
		}
		return val;
	}

	private void Deserialize<TRights>(XmlReader xmlReader, SPAcl<TRights> acl)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		if (acl.Count != 0)
		{
			throw new ArgumentException("SPAcl must be empty.", "acl");
		}
		while (xmlReader.Read())
		{
			if (xmlReader.NodeType != XmlNodeType.Element || xmlReader.Name != "ace")
			{
				continue;
			}
			string attribute = xmlReader.GetAttribute("identityName");
			ulong num = Convert.ToUInt64(xmlReader.GetAttribute("allowRights"), CultureInfo.InvariantCulture);
			ulong num2 = Convert.ToUInt64(xmlReader.GetAttribute("denyRights"), CultureInfo.InvariantCulture);
			string attribute2 = xmlReader.GetAttribute("displayName");
			string attribute3 = xmlReader.GetAttribute("sid");
			string attribute4 = xmlReader.GetAttribute("binaryIdType");
			string attribute5 = xmlReader.GetAttribute("binaryId");
			if (string.IsNullOrEmpty(attribute2) && string.IsNullOrEmpty(attribute3))
			{
				acl.Add(attribute, (TRights)(object)num, (TRights)(object)num2);
				continue;
			}
			if (!string.IsNullOrEmpty(attribute4) && !string.IsNullOrEmpty(attribute5))
			{
				SPIdentifierType val = (SPIdentifierType)Convert.ToInt32(attribute4, CultureInfo.InvariantCulture);
				byte[] array = Convert.FromBase64String(attribute5);
				acl.Add(attribute, attribute2, val, array, (TRights)(object)num, (TRights)(object)num2);
				continue;
			}
			SPIdentifierType val2 = (SPIdentifierType)0;
			byte[] array2 = null;
			if (!string.IsNullOrEmpty(attribute3))
			{
				val2 = (SPIdentifierType)0;
				array2 = Convert.FromBase64String(attribute3);
			}
			else if (SPClaimProviderManager.IsEncodedClaim(attribute))
			{
				val2 = (SPIdentifierType)1;
				try
				{
					array2 = SPUtility.GetBinaryUserId(attribute);
				}
				catch
				{
					ULS.SendTraceTag(898059u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "SPAce {0} is not properly resolved. This policy will not be effective.", attribute);
					continue;
				}
			}
			acl.Add(attribute, attribute2, val2, array2, (TRights)(object)num, (TRights)(object)num2);
		}
	}
}
