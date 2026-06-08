namespace Microsoft.Web.Design.Utility;

internal class XmlRootTagContext : XmlInterpretterContext
{
	private string _startElement;

	private bool _foundStartElement;

	protected bool FoundStartElement => _foundStartElement;

	internal XmlRootTagContext(string rootElement)
		: base(rootElement)
	{
		_startElement = rootElement;
	}

	protected void Reset()
	{
		_foundStartElement = false;
	}

	internal override bool HandleStartElement(string elementName)
	{
		if (!_foundStartElement)
		{
			if (elementName == _startElement)
			{
				_foundStartElement = true;
				return true;
			}
			UnexpectedTag(elementName);
		}
		return false;
	}

	internal override bool HandleEndElement(string elementName)
	{
		if (!_foundStartElement)
		{
			MismatchedTag(elementName);
		}
		return base.HandleEndElement(elementName);
	}
}
