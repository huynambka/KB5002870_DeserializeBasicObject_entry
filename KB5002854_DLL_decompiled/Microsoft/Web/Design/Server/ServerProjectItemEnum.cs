using System.Collections;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design.Server;

internal class ServerProjectItemEnum : IFPACWebProjectItemEnum
{
	private ServerWebApplication _webApplication;

	private IServerWebProjectItemEnum _enum;

	private ArrayList _newChildren;

	private int _newChildrenIndex;

	internal ServerProjectItemEnum(ServerWebApplication webApplication, IServerWebProjectItemEnum e, ArrayList newChildren)
	{
		_webApplication = webApplication;
		_enum = e;
		_newChildren = newChildren;
	}

	int IFPACWebProjectItemEnum.Next(int celt, IFPACWebProjectItem[] rgelt)
	{
		int num = 0;
		if (_enum != null)
		{
			_enum.Next(celt, out var items);
			for (int i = 0; i < num; i++)
			{
				rgelt[i] = _webApplication.CreateFPACProjectItem(items[i]);
			}
		}
		if (num < celt && _newChildren != null)
		{
			while (num < celt && _newChildrenIndex < _newChildren.Count)
			{
				rgelt[num] = _newChildren[_newChildrenIndex] as IFPACWebProjectItem;
				num++;
				_newChildrenIndex++;
			}
		}
		return num;
	}

	int IFPACWebProjectItemEnum.Count()
	{
		return ((_enum != null) ? _enum.Count : 0) + ((_newChildren != null) ? _newChildren.Count : 0);
	}

	void IFPACWebProjectItemEnum.Reset()
	{
		_newChildrenIndex = 0;
		_enum.Reset();
	}
}
