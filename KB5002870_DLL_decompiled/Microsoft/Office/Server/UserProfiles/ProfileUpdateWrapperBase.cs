using System.Security.Permissions;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.UserProfiles;

internal abstract class ProfileUpdateWrapperBase
{
	protected internal int m_nPropertyCount;

	protected internal StringBuilder m_strUpdateCommand;

	protected internal XmlTextWriter m_xmlUpdateCommand;

	public bool HasGeneratedString
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string ProfileName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int PropertyCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ProfileUpdateWrapperBase(string profileName)
	{
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal void AddProperty(ProfileValueCollectionBase propValue, Privacy privacy)
	{
	}

	internal string GenerateXml()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
