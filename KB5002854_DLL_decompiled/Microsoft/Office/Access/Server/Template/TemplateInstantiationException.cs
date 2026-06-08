namespace Microsoft.Office.Access.Server.Template;

internal class TemplateInstantiationException : AccessServerMessageIdException
{
	internal TemplateInstantiationException(AccessServerMessageId exceptionId, params object[] args)
		: base(exceptionId, args)
	{
	}
}
