namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class UserPropertiesRecord
{
	public string PropName { get; set; }

	public string PropString { get; set; }

	public byte[] PropData { get; set; }

	public string PersistKey { get; set; }
}
