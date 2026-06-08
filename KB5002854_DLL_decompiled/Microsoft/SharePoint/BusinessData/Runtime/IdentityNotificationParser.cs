using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class IdentityNotificationParser : NotificationParser
{
	private Identity identity;

	public override Identity ChangedItemIdentity
	{
		get
		{
			if (identity == null)
			{
				identity = ComputeChangedItemIdentity();
			}
			return identity;
		}
	}

	internal IdentityNotificationParser()
	{
	}

	private Identity ComputeChangedItemIdentity()
	{
		Identity val = null;
		byte[] notificationMessage = ((NotificationParser)this).NotificationMessage;
		try
		{
			using MemoryStream input = new MemoryStream(notificationMessage, 0, notificationMessage.Length, writable: false);
			using XmlReader reader = XmlReader.Create(input);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(reader);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("a", "http://www.w3.org/2005/Atom");
			xmlNamespaceManager.AddNamespace("m", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			xmlNamespaceManager.AddNamespace("b", "http://schemas.microsoft.com/bcs/2012/");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/a:feed/a:entry/a:content/m:properties/b:BcsItemIdentity", xmlNamespaceManager);
			if (xmlNode == null || string.IsNullOrEmpty(xmlNode.InnerXml))
			{
				ULS.SendTraceTag(2381204u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Notification Message in bad format. Could not find the inner entry.");
				throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat"));
			}
			return GetIdentity(((NotificationParser)this).Entity.GetIdentifiers(), xmlNode.InnerXml);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(2381205u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Notification Message in bad format." + ex.ToString());
			throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat"), ex);
		}
	}

	private Identity GetIdentity(IIdentifierCollection identifiers, string identityXml)
	{
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected O, but got Unknown
		XmlDocument xmlDocument = new XmlDocument();
		using StringReader input = new StringReader("<ids>" + identityXml + "</ids>");
		using XmlReader reader = XmlReader.Create(input);
		try
		{
			xmlDocument.Load(reader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(2381206u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Notification Message in bad format." + ex.ToString());
			ULS.SendTraceTag(2381207u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BadMessage= {0}" + identityXml);
			throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat"));
		}
		object[] array = new object[((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count];
		Dictionary<string, XmlNode> dictionary = new Dictionary<string, XmlNode>();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			dictionary[childNode.Name] = childNode;
		}
		int num = 0;
		foreach (IIdentifier item in (IEnumerable<IIdentifier>)identifiers)
		{
			if (!dictionary.ContainsKey(((IMetadataStruct)item).Name))
			{
				string output = string.Format(CultureInfo.InvariantCulture, "Identifier '{0}' not set", new object[1] { ((IMetadataStruct)item).Name });
				ULS.SendTraceTag(2381208u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, output);
				ULS.SendTraceTag(2381209u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BadMessage= {0}" + identityXml);
				throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat"));
			}
			string innerXml = dictionary[((IMetadataStruct)item).Name].InnerXml;
			array[num] = ConvertToIdentifierType(innerXml, item);
			num++;
		}
		return new Identity(array);
	}

	private object ConvertToIdentifierType(string data, IIdentifier identifier)
	{
		Type identifierType = identifier.IdentifierType;
		object result = null;
		if (identifierType == typeof(short) || identifierType == typeof(int) || identifierType == typeof(long) || identifierType == typeof(ushort) || identifierType == typeof(uint) || identifierType == typeof(ulong) || identifierType == typeof(string) || identifierType == typeof(DateTime) || identifierType == typeof(float) || identifierType == typeof(double) || identifierType == typeof(decimal) || identifierType == typeof(char) || identifierType == typeof(byte) || identifierType == typeof(sbyte) || identifierType == typeof(bool))
		{
			result = Convert.ChangeType(data, identifierType, CultureInfo.InvariantCulture);
		}
		else if (identifierType == typeof(Guid))
		{
			result = new Guid(data);
		}
		else if (identifierType == typeof(TimeSpan))
		{
			result = TimeSpan.Parse(data, CultureInfo.InvariantCulture);
		}
		return result;
	}
}
