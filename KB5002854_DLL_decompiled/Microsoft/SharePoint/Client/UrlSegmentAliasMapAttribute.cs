using System;

namespace Microsoft.SharePoint.Client;

[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class UrlSegmentAliasMapAttribute : Attribute
{
	private string m_alias;

	private string m_target;

	private Type m_requestHandlerType;

	public string Alias => m_alias;

	public string Target => m_target;

	public Type RequestHandlerType => m_requestHandlerType;

	public Type ResourceType { get; set; }

	public bool ExcludedFromServiceDocument { get; set; }

	public UrlSegmentAliasMapAttribute(string alias, string target)
	{
		m_alias = alias;
		m_target = target;
	}

	public UrlSegmentAliasMapAttribute(string alias, Type requestHandlerType)
	{
		m_alias = alias;
		m_requestHandlerType = requestHandlerType;
	}
}
