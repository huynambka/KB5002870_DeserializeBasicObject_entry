using AngleSharp.Dom.Io;

namespace AngleSharp.Html;

public interface IFormDataSetVisitor
{
	void Text(FormDataSetEntry entry, string value);

	void File(FormDataSetEntry entry, string fileName, string contentType, IFile content);
}
