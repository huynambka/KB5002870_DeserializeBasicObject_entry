using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA6 RID: 7078
	[Guid("409638FB-17B8-4B19-8670-37BFCE9C3DA1")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPWindowsTokenServiceInstance : SPWindowsServiceInstance
	{
		// Token: 0x0601197E RID: 72062 RVA: 0x006D2BBA File Offset: 0x006D0DBA
		public SPWindowsTokenServiceInstance()
		{
		}

		// Token: 0x0601197F RID: 72063 RVA: 0x006D2BC2 File Offset: 0x006D0DC2
		public SPWindowsTokenServiceInstance(string name, SPServer server, SPWindowsTokenService service)
			: base(name, server, service)
		{
		}

		// Token: 0x1700560F RID: 22031
		// (get) Token: 0x06011980 RID: 72064 RVA: 0x006D2BCD File Offset: 0x006D0DCD
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPWindowsTokenServiceDescription", new object[0]);
			}
		}

		// Token: 0x17005610 RID: 22032
		// (get) Token: 0x06011981 RID: 72065 RVA: 0x006D2BDF File Offset: 0x006D0DDF
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPWindowsTokenServiceTypeName", new object[0]);
			}
		}

		// Token: 0x17005611 RID: 22033
		// (get) Token: 0x06011982 RID: 72066 RVA: 0x006D2BF1 File Offset: 0x006D0DF1
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPWindowsTokenServiceDisplayName", new object[0]);
			}
		}

		// Token: 0x06011983 RID: 72067 RVA: 0x006D2C04 File Offset: 0x006D0E04
		public override void Provision()
		{
			string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\services\\c2wts", "ImagePath", null);
			if (text == null)
			{
				ULS.SendTraceTag(1718891884U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenServiceInstance: could not find c2wtshost.exe.config. Please edit the configuration manually.");
				return;
			}
			text = text.Trim(new char[] { '"' });
			text += ".config";
			ULS.SendTraceTag(1718891885U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsTokenServiceInstance.Provision(): Begin updating configuration at '{0}'.", new object[] { text });
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(text);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/windowsTokenService/allowedCallers");
			xmlNode.RemoveAll();
			XmlElement xmlElement = xmlDocument.CreateElement("clear");
			XmlElement xmlElement2 = xmlDocument.CreateElement("add");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("value");
			xmlElement2.Attributes.Append(xmlAttribute);
			xmlAttribute.Value = "WSS_WPG";
			xmlNode.AppendChild(xmlElement);
			xmlNode.AppendChild(xmlElement2);
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				xmlDocument.Save(text);
			}
			else
			{
				try
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					if (!administrationOperation.DoSaveXmlDocument(xmlDocument.InnerXml, text))
					{
						throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", new object[] { text }));
					}
				}
				catch (RemotingException)
				{
					throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
				}
			}
			ULS.SendTraceTag(1718891886U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsTokenServiceInstance.Provision(): Done updating configuration at '{0}'.", new object[] { text });
			base.Provision();
		}

		// Token: 0x06011984 RID: 72068 RVA: 0x006D2D94 File Offset: 0x006D0F94
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.Custom == serverRole;
		}
	}
}
