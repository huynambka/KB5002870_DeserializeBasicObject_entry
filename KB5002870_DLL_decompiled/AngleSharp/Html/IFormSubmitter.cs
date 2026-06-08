using System.IO;

namespace AngleSharp.Html;

public interface IFormSubmitter : IFormDataSetVisitor
{
	void Serialize(StreamWriter stream);
}
