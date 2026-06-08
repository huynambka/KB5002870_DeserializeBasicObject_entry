using System;
using AngleSharp.Extensions;

namespace AngleSharp.Dom;

public sealed class DomException : Exception, IDomException
{
	public string Name { get; private set; }

	public int Code { get; private set; }

	public DomException(DomError code)
		: base(code.GetMessage())
	{
		Code = (int)code;
		Name = code.ToString();
	}
}
