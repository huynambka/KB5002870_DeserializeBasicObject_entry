using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("409638FB-17B8-4B19-8670-37BFCE9C3DA1")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPWindowsTokenServiceInstance : SPWindowsServiceInstance
{
	public override string Description => SPResource.GetString("SPWindowsTokenServiceDescription");

	public override string TypeName => SPResource.GetString("SPWindowsTokenServiceTypeName");

	public override string DisplayName => SPResource.GetString("SPWindowsTokenServiceDisplayName");

	public SPWindowsTokenServiceInstance()
	{
	}

	public SPWindowsTokenServiceInstance(string name, SPServer server, SPWindowsTokenService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		string text = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\services\\c2wts", "ImagePath", null);
		if (text == null)
		{
			ULS.SendTraceTag(1718891884u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "SPWindowsTokenServiceInstance: could not find c2wtshost.exe.config. Please edit the configuration manually.");
			return;
		}
		text = text.Trim('"');
		text += ".config";
		ULS.SendTraceTag(1718891885u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsTokenServiceInstance.Provision(): Begin updating configuration at '{0}'.", text);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(text);
		XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/windowsTokenService/allowedCallers");
		xmlNode.RemoveAll();
		XmlElement newChild = xmlDocument.CreateElement("clear");
		XmlElement xmlElement = xmlDocument.CreateElement("add");
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("value");
		xmlElement.Attributes.Append(xmlAttribute);
		xmlAttribute.Value = "WSS_WPG";
		xmlNode.AppendChild(newChild);
		xmlNode.AppendChild(xmlElement);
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
					throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", text));
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		ULS.SendTraceTag(1718891886u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWindowsTokenServiceInstance.Provision(): Done updating configuration at '{0}'.", text);
		base.Provision();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole && SPServerRole.WebFrontEnd != serverRole)
		{
			return SPServerRole.Custom == serverRole;
		}
		return true;
	}
}
