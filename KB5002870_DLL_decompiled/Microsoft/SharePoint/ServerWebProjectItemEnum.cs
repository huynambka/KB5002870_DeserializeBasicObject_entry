using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ServerWebProjectItemEnum : IServerWebProjectItemEnum
{
	private ServerWebFolder _folder;

	private int _currentIndex;

	int IServerWebProjectItemEnum.Count => _folder.SPFolder.SubFolders.Count + _folder.SPFolder.Files.Count;

	internal ServerWebProjectItemEnum(ServerWebFolder folder)
	{
		_folder = folder;
	}

	int IServerWebProjectItemEnum.Next(int count, out IServerWebProjectItem[] items)
	{
		int count2 = ((IServerWebProjectItemEnum)this).Count;
		if (count > count2 - _currentIndex)
		{
			count = count2 - _currentIndex;
		}
		int count3 = _folder.SPFolder.SubFolders.Count;
		items = (IServerWebProjectItem[])(object)new IServerWebProjectItem[count];
		int num = 0;
		while (num < count)
		{
			if (_currentIndex > count3)
			{
				items[num] = (IServerWebProjectItem)(object)new ServerWebFolder(_folder.SPFolder.SubFolders[_currentIndex], _folder);
			}
			else
			{
				items[num] = (IServerWebProjectItem)(object)new ServerWebFile(_folder.SPFolder.Files[_currentIndex - count3], _folder);
			}
			num++;
			_currentIndex++;
		}
		return count;
	}

	void IServerWebProjectItemEnum.Reset()
	{
		_currentIndex = 0;
	}
}
