namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStorePermissionElement
{
	private readonly string _objectName;

	private readonly string _roleName;

	private readonly string _controlType;

	private readonly string _id;

	public string ObjectName => _objectName;

	public string RoleName => _roleName;

	public string ControlType => _controlType;

	public string Id => _id;

	public SignalStorePermissionElement(string objectName, string roleName, string controlType, string id)
	{
		_objectName = objectName.ToLowerInvariant();
		_roleName = roleName.ToLowerInvariant();
		_controlType = controlType.ToLowerInvariant();
		_id = id.ToLowerInvariant();
	}
}
