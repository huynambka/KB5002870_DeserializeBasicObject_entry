using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Data;

public class ConnectivityStatusInformation
{
	[XmlAttribute]
	public ConnectivityPermissionLevel Permission { get; set; }

	[XmlAttribute]
	public bool IsEnabled { get; set; }

	public ConnectivityStatusInformation()
	{
	}

	internal ConnectivityStatusInformation(ConnectivityPermissionLevel permission, bool isEnabled)
	{
		Permission = permission;
		IsEnabled = isEnabled;
	}
}
