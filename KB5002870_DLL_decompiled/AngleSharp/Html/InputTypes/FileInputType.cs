using AngleSharp.Dom.Html;
using AngleSharp.Dom.Io;

namespace AngleSharp.Html.InputTypes;

internal class FileInputType : BaseInputType
{
	private readonly FileList _files;

	public FileList Files => _files;

	public FileInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
		_files = new FileList();
	}

	public override void ConstructDataSet(FormDataSet dataSet)
	{
		if (_files.Length == 0)
		{
			dataSet.Append(base.Input.Name, (IFile)null, base.Input.Type);
		}
		foreach (IFile file in _files)
		{
			dataSet.Append(base.Input.Name, file, base.Input.Type);
		}
	}
}
