namespace Microsoft.Office.Project.PWA.CommonControls;

public class TreePickerDataModel
{
	public string TargetDivID { get; set; }

	public string Data { get; set; }

	public virtual string TreePickerModelConstructorScript => $"new ProjectServer.TreePicker.TreePickerDataModel({Data})";

	public string ModelClientObj => $"model_{TargetDivID}";

	public TreePickerDataModel(string targetDivId)
	{
		TargetDivID = targetDivId;
	}
}
