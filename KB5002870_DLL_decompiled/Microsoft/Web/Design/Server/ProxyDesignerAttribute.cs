using System;

namespace Microsoft.Web.Design.Server;

[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
public sealed class ProxyDesignerAttribute : Attribute
{
	private readonly string _designerTypeName;

	private readonly bool _alwaysUseProxy;

	public string DesignerTypeName => _designerTypeName;

	public bool AlwaysUseProxy => _alwaysUseProxy;

	public ProxyDesignerAttribute(string designerTypeName)
	{
		_designerTypeName = designerTypeName;
		_alwaysUseProxy = true;
	}

	public ProxyDesignerAttribute(Type designerType)
	{
		_designerTypeName = designerType.AssemblyQualifiedName;
		_alwaysUseProxy = true;
	}

	public ProxyDesignerAttribute(bool alwaysUseProxy)
	{
		_designerTypeName = null;
		_alwaysUseProxy = alwaysUseProxy;
	}

	public override bool Equals(object obj)
	{
		if (obj == this)
		{
			return true;
		}
		if (!(obj is ProxyDesignerAttribute proxyDesignerAttribute))
		{
			return false;
		}
		if (proxyDesignerAttribute._designerTypeName.Equals(_designerTypeName))
		{
			return proxyDesignerAttribute._alwaysUseProxy == _alwaysUseProxy;
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = 0;
		if (_designerTypeName != null)
		{
			num = _designerTypeName.GetHashCode();
		}
		if (_alwaysUseProxy)
		{
			num++;
		}
		return num;
	}
}
