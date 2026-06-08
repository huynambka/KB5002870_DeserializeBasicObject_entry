namespace Microsoft.Office.InfoPath.Server.Controls;

internal class CustomControlManifest
{
	private string _controlName;

	private string _classid;

	private string _assemblyName;

	private string _className;

	private string _viewControlObjectBindingProperty;

	private string _viewControlObjectBindingType;

	private string _viewControlObjectServer;

	private string _schema;

	private string _inputName;

	internal string ControlName => _controlName;

	internal string ClassId => _classid;

	internal string AssemblyName => _assemblyName;

	internal string ClassName => _className;

	internal string ViewControlObjectBindingProperty => _viewControlObjectBindingProperty;

	internal string ViewControlObjectBindingType => _viewControlObjectBindingType;

	internal string ViewControlObjectServer => _viewControlObjectServer;

	internal string Schema => _schema;

	internal string InputName => _inputName;

	public CustomControlManifest(string controlName, string classId, string assemblyName, string className, string viewControlObjectBindingProperty, string viewControlObjectBindingType, string viewControlObjectServer, string schema, string inputName)
	{
		_controlName = controlName;
		_classid = classId;
		_assemblyName = assemblyName;
		_className = className;
		_viewControlObjectBindingProperty = viewControlObjectBindingProperty;
		_viewControlObjectBindingType = viewControlObjectBindingType;
		_viewControlObjectServer = viewControlObjectServer;
		_schema = schema;
		_inputName = inputName;
	}

	internal static CustomControlManifest GetControlManifest(string controlName)
	{
		foreach (CustomControlManifest customControls in CustomControlsManifest.CustomControlsList)
		{
			if (customControls.ControlName == controlName)
			{
				return customControls;
			}
		}
		return null;
	}
}
