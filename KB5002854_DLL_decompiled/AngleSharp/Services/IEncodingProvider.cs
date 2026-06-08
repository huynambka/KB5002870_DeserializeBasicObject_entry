using System.Text;

namespace AngleSharp.Services;

public interface IEncodingProvider
{
	Encoding Suggest(string locale);
}
