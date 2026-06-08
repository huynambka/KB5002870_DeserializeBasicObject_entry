using AngleSharp.Dom.Html;
using AngleSharp.Extensions;
using AngleSharp.Network.RequestProcessors;

namespace AngleSharp.Html.InputTypes;

internal class ImageInputType : BaseInputType
{
	private readonly ImageRequestProcessor _request;

	public int Width
	{
		get
		{
			if (_request == null)
			{
				return 0;
			}
			return _request.Width;
		}
	}

	public int Height
	{
		get
		{
			if (_request == null)
			{
				return 0;
			}
			return _request.Height;
		}
	}

	public ImageInputType(IHtmlInputElement input, string name)
		: base(input, name, validate: true)
	{
		HtmlInputElement htmlInputElement = input as HtmlInputElement;
		string source = input.Source;
		if (source != null && htmlInputElement != null)
		{
			Url url = htmlInputElement.HyperReference(source);
			_request = ImageRequestProcessor.Create(htmlInputElement);
			htmlInputElement.Process(_request, url);
		}
	}

	public override bool IsAppendingData(IHtmlElement submitter)
	{
		if (submitter == base.Input)
		{
			return !string.IsNullOrEmpty(base.Input.Name);
		}
		return false;
	}

	public override void ConstructDataSet(FormDataSet dataSet)
	{
		string name = base.Input.Name;
		string value = base.Input.Value;
		dataSet.Append(name + ".x", "0", base.Input.Type);
		dataSet.Append(name + ".y", "0", base.Input.Type);
		if (!string.IsNullOrEmpty(value))
		{
			dataSet.Append(name, value, base.Input.Type);
		}
	}
}
