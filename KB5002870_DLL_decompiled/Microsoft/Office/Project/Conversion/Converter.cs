using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Conversion;

public abstract class Converter<T> : IConverter
{
	protected TextConverter TextConv { get; set; }

	protected ResourceCache ResourceCache { get; set; }

	public object Parse(string s)
	{
		T created;
		TextConversionStatus status = TryParseReturnStatus(s, out created);
		TextConv.SetStatus(status, throwOnFatalError: true);
		return created;
	}

	public Converter(TextConverter conv)
	{
		TextConv = conv;
	}

	public Converter(TextConverter conv, ResourceCache cache)
		: this(conv)
	{
		ResourceCache = cache;
	}

	public TextConversionStatus TryParseReturnStatus(string s, out object createdObject)
	{
		T created;
		TextConversionStatus result = TryParseReturnStatus(s, out created);
		createdObject = created;
		return result;
	}

	public string Format(object o, int formatType)
	{
		T created = default(T);
		if (!PSUtility.TryGetObjectAsType<T>(o, out created))
		{
			TextConv.SetStatus(TextConversionStatus.ParseFailure, throwOnFatalError: true);
			return null;
		}
		return Format(created, formatType);
	}

	public abstract TextConversionStatus TryParseReturnStatus(string s, out T created);

	public abstract string Format(T o, int formatType);
}
