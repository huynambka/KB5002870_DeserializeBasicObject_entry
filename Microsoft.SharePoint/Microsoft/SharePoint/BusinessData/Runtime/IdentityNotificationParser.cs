using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200385A RID: 14426
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class IdentityNotificationParser : NotificationParser
	{
		// Token: 0x06021470 RID: 136304 RVA: 0x00B8A63A File Offset: 0x00B8883A
		internal IdentityNotificationParser()
		{
		}

		// Token: 0x1700A84D RID: 43085
		// (get) Token: 0x06021471 RID: 136305 RVA: 0x00B8A642 File Offset: 0x00B88842
		public override Identity ChangedItemIdentity
		{
			get
			{
				if (this.identity == null)
				{
					this.identity = this.ComputeChangedItemIdentity();
				}
				return this.identity;
			}
		}

		// Token: 0x06021472 RID: 136306 RVA: 0x00B8A660 File Offset: 0x00B88860
		private Identity ComputeChangedItemIdentity()
		{
			Identity identity = null;
			byte[] notificationMessage = base.NotificationMessage;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(notificationMessage, 0, notificationMessage.Length, false))
				{
					using (XmlReader xmlReader = XmlReader.Create(memoryStream))
					{
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(xmlReader);
						XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
						xmlNamespaceManager.AddNamespace("a", "http://www.w3.org/2005/Atom");
						xmlNamespaceManager.AddNamespace("m", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
						xmlNamespaceManager.AddNamespace("b", "http://schemas.microsoft.com/bcs/2012/");
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/a:feed/a:entry/a:content/m:properties/b:BcsItemIdentity", xmlNamespaceManager);
						if (xmlNode == null || string.IsNullOrEmpty(xmlNode.InnerXml))
						{
							ULS.SendTraceTag(2381204U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Notification Message in bad format. Could not find the inner entry.");
							throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat", new object[0]));
						}
						identity = this.GetIdentity(base.Entity.GetIdentifiers(), xmlNode.InnerXml);
					}
				}
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(2381205U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Notification Message in bad format." + ex.ToString());
				throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat", new object[0]), ex);
			}
			return identity;
		}

		// Token: 0x06021473 RID: 136307 RVA: 0x00B8A7C0 File Offset: 0x00B889C0
		private Identity GetIdentity(IIdentifierCollection identifiers, string identityXml)
		{
			XmlDocument xmlDocument = new XmlDocument();
			Identity identity;
			using (StringReader stringReader = new StringReader("<ids>" + identityXml + "</ids>"))
			{
				using (XmlReader xmlReader = XmlReader.Create(stringReader))
				{
					try
					{
						xmlDocument.Load(xmlReader);
					}
					catch (XmlException ex)
					{
						ULS.SendTraceTag(2381206U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Notification Message in bad format." + ex.ToString());
						ULS.SendTraceTag(2381207U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BadMessage= {0}" + identityXml);
						throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat", new object[0]));
					}
					object[] array = new object[identifiers.Count];
					Dictionary<string, XmlNode> dictionary = new Dictionary<string, XmlNode>();
					foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						dictionary[xmlNode.Name] = xmlNode;
					}
					int num = 0;
					foreach (IIdentifier identifier in identifiers)
					{
						if (!dictionary.ContainsKey(identifier.Name))
						{
							string text = string.Format(CultureInfo.InvariantCulture, "Identifier '{0}' not set", new object[] { identifier.Name });
							ULS.SendTraceTag(2381208U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, text);
							ULS.SendTraceTag(2381209U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "BadMessage= {0}" + identityXml);
							throw new InvalidOperationException(SPResource.GetString("InvalidNotificationFormat", new object[0]));
						}
						string innerXml = dictionary[identifier.Name].InnerXml;
						array[num] = this.ConvertToIdentifierType(innerXml, identifier);
						num++;
					}
					identity = new Identity(array);
				}
			}
			return identity;
		}

		// Token: 0x06021474 RID: 136308 RVA: 0x00B8AA28 File Offset: 0x00B88C28
		private object ConvertToIdentifierType(string data, IIdentifier identifier)
		{
			Type identifierType = identifier.IdentifierType;
			object obj = null;
			if (identifierType == typeof(short) || identifierType == typeof(int) || identifierType == typeof(long) || identifierType == typeof(ushort) || identifierType == typeof(uint) || identifierType == typeof(ulong) || identifierType == typeof(string) || identifierType == typeof(DateTime) || identifierType == typeof(float) || identifierType == typeof(double) || identifierType == typeof(decimal) || identifierType == typeof(char) || identifierType == typeof(byte) || identifierType == typeof(sbyte) || identifierType == typeof(bool))
			{
				obj = Convert.ChangeType(data, identifierType, CultureInfo.InvariantCulture);
			}
			else if (identifierType == typeof(Guid))
			{
				obj = new Guid(data);
			}
			else if (identifierType == typeof(TimeSpan))
			{
				obj = TimeSpan.Parse(data, CultureInfo.InvariantCulture);
			}
			return obj;
		}

		// Token: 0x0401AF9E RID: 110494
		private Identity identity;
	}
}
